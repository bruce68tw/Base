using Base.Services;
using BaseAI.Enums;
using BaseAI.Interfaces;
using BaseAI.Models;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;

namespace BaseAI.Services
{
    /// <summary>
    /// Gemini Live API 的 WebSocket 即時語音服務基底類別。
    /// 共用 setup、音訊／文字／歷史／工具收送與事件解析；各模型版本的 setup 差異由子類別覆寫對應 hook。
    /// </summary>
    /// <param name="llmUrl">建構時傳入的 WebSocket 端點，現行實作以此值連線。</param>
    /// <param name="llmSvc">用於缺少可用逐字稿時補做語音辨識的服務。</param>
    public abstract class GeminiLiveBaseSvc(string llmUrl, AbLlmSvc llmSvc)
        : AbLiveLlmSvc(llmUrl, llmSvc)
    {
        private bool _audioSentInTurn;
        // 診斷用：只累計本回合 PCM 長度與峰值音量，不保留或輸出音訊內容。
        private long _audioBytesInTurn;
        private int _audioPeakInTurn;

        /// <summary>實際使用的子類別名稱，用於 Log 分辨目前模型實作。</summary>
        protected string SvcName => GetType().Name;

        /// <summary>
        /// 是否在工具宣告加上 BLOCKING。Gemini 3.8 與 4 預設非同步（NON_BLOCKING），
        /// 與現有 bridge 同步等待工具結果的契約不符，由子類別覆寫為 true。
        /// </summary>
        protected virtual bool BlockingTools => false;

        /// <summary>
        /// 建立 realtimeInputConfig；目前各版本相同，若模型版本有差異由子類別覆寫。
        /// </summary>
        protected virtual object CreateRealtimeInputConfig()
        {
            // 保留 Gemini 的自動語音偵測；實測關閉（activityStart/activityEnd）時，
            // 真實麥克風的正常音量語音不會產生 inputTranscription，只有合成／假麥克風可用。
            // 因此前端結束收音時以 audioStreamEnd 結束本次音訊串流。
            return new
            {
                // 真實麥克風音量與底噪差異大，預設偵測門檻會把較輕的短句當成背景雜訊，
                // 結果音訊送了卻完全沒有 inputTranscription。這裡明確提高起始敏感度並放寬結束判定。
                automaticActivityDetection = new
                {
                    startOfSpeechSensitivity = "START_SENSITIVITY_HIGH",
                    endOfSpeechSensitivity = "END_SENSITIVITY_LOW",
                    prefixPaddingMs = 300,
                    silenceDurationMs = 800
                },
                activityHandling = "START_OF_ACTIVITY_INTERRUPTS",
                // 收音期間整段音訊都應算進輸入，不能因為 VAD 沒判定成語音就被丟掉。
                turnCoverage = "TURN_INCLUDES_ALL_INPUT"
            };
        }

        /// <summary>建立單一工具宣告；依模型版本決定是否加上 blocking 行為。</summary>
        /// <param name="tool">應用層提供的工具名稱、描述與參數結構。</param>
        protected virtual Dictionary<string, object> CreateToolDeclaration(LlmToolDto tool)
        {
            var declaration = new Dictionary<string, object>
            {
                ["name"] = tool.Name,
                ["description"] = tool.Description,
                ["parameters"] = tool.Parameters
            };
            // 未指定 thinkingLevel 時為 MINIMAL，支援 BLOCKING；其他模型不新增此欄位。
            if (BlockingTools)
                declaration["behavior"] = "BLOCKING";
            return declaration;
        }

        /// <summary>
        /// 建立 Gemini Live WebSocket，送出模型設定、系統提示詞與工具宣告，並等待 setupComplete。
        /// </summary>
        /// <param name="optDto">todo:待確認 端點來源的預期契約。現行方法從此設定讀取模型及對話設定，檢查 EndPoint 是否空白，但實際使用建構時傳入的端點連線。</param>
        /// <param name="ct">取消連線和工作階段初始化的權杖。</param>
        public override async Task ConnectLlmA(LiveLlmOptDto optDto, CancellationToken ct = default)
        {
            _Log.Debug($"{SvcName} ConnectLlmA model={optDto.Model}, blockingTools={BlockingTools}");

            if (string.IsNullOrWhiteSpace(optDto.EndPoint))
                throw new ArgumentException("Gemini Live endpoint is required.", nameof(optDto));

            ResetAudioStats();

            // WebSocketSvc 負責建立及替換 provider 的上游 ClientWebSocket。
            await _llmSocketSvc.ConnectRemoteA(new Uri(_liveLlmUrl), ct: ct);

            // setup 必須是連線建立後送出的第一個 Gemini Live 訊息。
            await WebToLlmDataA(new
            {
                setup = new
                {
                    // Gemini 需要 models/ 前綴，設定檔可省略。
                    model = optDto.Model.StartsWith("models/", StringComparison.Ordinal)
                        ? optDto.Model : $"models/{optDto.Model}",
                    generationConfig = new
                    {
                        // 原生音訊模型只支援 AUDIO；文字回應改由 outputAudioTranscription 取得。
                        responseModalities = optDto.AudioResponse ? new[] { "AUDIO" } : new[] { "TEXT" },
                        speechConfig = new
                        {
                            voiceConfig = new { prebuiltVoiceConfig = new { voiceName = optDto.VoiceName } }
                        }
                    },
                    inputAudioTranscription = new { },
                    outputAudioTranscription = new { },
                    realtimeInputConfig = CreateRealtimeInputConfig(),
                    tools = optDto.Tools.Select(tool => new
                    {
                        functionDeclarations = new[] { CreateToolDeclaration(tool) }
                    }).ToArray(),
                    systemInstruction = new
                    {
                        parts = new[] { new { text = optDto.SystemPrompt } }
                    }
                }
            }, ct);

            await WaitSetupCompleteA(ct);

            // 重連後用 clientContent 求回歷史對話，讓模型延續前文。
            if (optDto.Histories.Count > 0)
                await WebToLlmHistoryA(optDto.Histories.ToList(), ct);
        }

        private void ResetAudioStats()
        {
            _audioSentInTurn = false;
            _audioBytesInTurn = 0;
            _audioPeakInTurn = 0;
        }

        // 等待 Gemini 確認 setup，完成前不可傳送音訊或文字。
        private async Task WaitSetupCompleteA(CancellationToken ct)
        {
            var resp = await LlmToWebDataA(256 * 1024, ct);
            if (resp is null)
                throw new InvalidOperationException($"Gemini Live 在 setup 後關閉連線。代碼：{_llmSocketSvc.CloseStatus} ({(int?)_llmSocketSvc.CloseStatus})；原因：{_llmSocketSvc.CloseStatusDescription ?? "未提供"}");

            var json = JObject.Parse(resp);
            if (json["error"] != null)
                throw new InvalidOperationException(json["error"]?["message"]?.ToString() ?? "Gemini Live setup 失敗。");
            if (json["setupComplete"] == null)
                throw new InvalidOperationException("Gemini Live 未回傳 setupComplete。");
        }

        /// <summary>
        /// 取 16-bit 小端 PCM 的峰值振幅；僅用於診斷音量，不保留音訊內容。
        /// </summary>
        private static int GetPcmPeak(ReadOnlySpan<byte> pcm)
        {
            var peak = 0;
            for (var i = 0; i + 1 < pcm.Length; i += 2)
            {
                var sample = (short)(pcm[i] | (pcm[i + 1] << 8));
                var abs = sample == short.MinValue ? short.MaxValue : Math.Abs((int)sample);
                if (abs > peak) peak = abs;
            }
            return peak;
        }

        /// <summary>
        /// 傳送 16 kHz PCM 音訊資料。音訊內容會先以 Base64 放入 realtimeInput.audio。
        /// </summary>
        /// <param name="audioMem">要傳送的 16 kHz PCM 音訊片段。</param>
        /// <param name="ct">取消音訊傳送的權杖。</param>
        public override async Task WebToLlmAudioA(ReadOnlyMemory<byte> audioMem, CancellationToken ct = default)
        {
            // 先算峰值再等待傳送；只保留音量統計，不保留內容。
            var peak = GetPcmPeak(audioMem.Span);
            if (peak > _audioPeakInTurn) _audioPeakInTurn = peak;
            _audioBytesInTurn += audioMem.Length;

            await WebToLlmDataA(new
            {
                realtimeInput = new
                {
                    audio = new
                    {
                        mimeType = "audio/pcm;rate=16000",
                        data = Convert.ToBase64String(audioMem.Span)
                    }
                }
            }, ct);
            _audioSentInTurn = true;
        }

        /// <summary>通知 Gemini Live 目前的音訊回合已結束。</summary>
        /// <param name="ct">取消送出音訊回合結束訊息的權杖。</param>
        public override async Task WebToLlmAudioEndA(CancellationToken ct = default)
        {
            _Log.Debug($"{SvcName} WebToLlmAudioEndA");

            if (!_audioSentInTurn)
            {
                _Log.Debug($"{SvcName} audio end skipped: no PCM received.");
                return;
            }

            await WebToLlmDataA(new
            {
                realtimeInput = new { audioStreamEnd = true }
            }, ct);
            _Log.Debug($"{SvcName} audioStreamEnd sent.");
            _Log.Debug($"{SvcName} audio turn: bytes={_audioBytesInTurn}, " +
                $"seconds={_audioBytesInTurn / 32000.0:0.00}, peak={_audioPeakInTurn / 32768.0:0.0000}");
            ResetAudioStats();
        }

        /// <summary>以已完成的使用者回合傳送文字訊息。</summary>
        /// <param name="text">要交給模型的使用者文字。</param>
        /// <param name="ct">取消傳送文字的權杖。</param>
        public override async Task WebToLlmTextA(string text, CancellationToken ct = default)
        {
            _Log.Debug($"{SvcName} WebToLlmTextA: " + text);

            await WebToLlmDataA(new
            {
                clientContent = new
                {
                    turns = new[] { new { role = "user", parts = new[] { new { text } } } },
                    // true 表示使用者輸入完整，模型可立即回覆。
                    turnComplete = true
                }
            }, ct);
        }

        /// <summary>將既有對話紀錄轉換為Gemini即時協定並送至上游。</summary>
        /// <param name="histories">要提供給上游模型的對話歷史。</param>
        /// <param name="ct">取消傳送對話歷史的權杖。</param>
        public override Task WebToLlmHistoryA(
            List<LlmHistoryDto> histories, CancellationToken ct = default)
        {
            var turns = histories
                .Where(message => message.Role is "user" or "assistant" && !string.IsNullOrWhiteSpace(message.Text))
                .Select(message => new
                {
                    role = message.Role == "assistant" ? "model" : "user",
                    parts = new[] { new { text = message.Text } }
                })
                .ToArray();

            if (turns.Length == 0) return Task.CompletedTask;

            return WebToLlmDataA(new
            {
                clientContent = new
                {
                    turns,
                    turnComplete = false
                }
            }, ct);
        }

        /// <summary>將工具執行結果回送Gemini即時模型。</summary>
        /// <param name="respDtos">要回送的工具呼叫 ID、名稱及執行結果集合。</param>
        /// <param name="ct">取消傳送工具結果的權杖。</param>
        public override Task WebToLlmToolRespA(IEnumerable<LlmToolRespDto> respDtos, CancellationToken ct = default)
        {
            _Log.Debug($"{SvcName} WebToLlmToolRespA");

            // id 必須與 toolCall 的 id 相符，Gemini 才能對應結果。
            var functionResponses = respDtos.Select(response => new
            {
                id = response.Id,
                name = response.Name,
                response = response.Response
            }).ToArray();

            return WebToLlmDataA(new
            {
                toolResponse = new { functionResponses }
            }, ct);
        }

        /// <summary>
        /// 持續接收 Gemini Live 訊息，並依訊息內容產生錯誤、工具呼叫、音訊、逐字稿或回合完成事件。
        /// </summary>
        /// <param name="ct">取消接收上游事件及列舉結果的權杖。</param>
        public override async IAsyncEnumerable<LlmRespDto> OnLlmToWebTurnA(
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            _Log.Debug($"{SvcName} Start OnLlmToWebTurnA");

            while (IsOpen)
            {
                var respText = await LlmToWebDataA(256 * 1024, ct);
                if (respText is null)
                    yield break;   // 上游已關閉連線

                // 訊息可能不是 JSON，解析失敗以 null 表示。
                JObject? respJson = null;
                try { respJson = JObject.Parse(respText); }
                catch { }

                //無資料
                if (respJson == null)
                {
                    // 保留接收迴圈，讓後續訊息仍可繼續處理。
                    yield return new LlmRespDto
                    {
                        Type = LlmRespTypeEnum.Error,
                        Text = "Gemini Live 回傳無法解析的訊息。"
                    };
                    continue;
                }

                //Error
                if (respJson["error"] != null)
                {
                    // provider 端錯誤只回報，不中斷接收。
                    yield return new LlmRespDto
                    {
                        Type = LlmRespTypeEnum.Error,
                        Text = respJson["error"]?["message"]?.ToString() ?? "Gemini Live 回傳錯誤。"
                    };
                    continue;
                }

                //Function Call
                var funCalls = respJson["toolCall"]?["functionCalls"] as JArray;
                if (funCalls != null)
                {
                    _Log.Debug($"{SvcName} Tool Call received: count={funCalls.Count}.");

                    // 工具呼叫需要由上層執行後，再透過 SendToolRespA 回傳結果。
                    yield return new LlmRespDto
                    {
                        Type = LlmRespTypeEnum.ToolCall,
                        ToolCalls = funCalls.Select(call => new LlmToolCallDto
                        {
                            Id = call["id"]?.ToString() ?? "",
                            Name = call["name"]?.ToString() ?? "",
                            ArgumentsJson = call["args"]?.ToString(Newtonsoft.Json.Formatting.None) ?? "{}"
                        }).ToList()
                    };
                    continue;
                }

                //中斷 or Turn完成
                var content = respJson["serverContent"];
                var isBreak = content?["interrupted"]?.Value<bool>() == true;
                var isTurnFinish = content?["turnComplete"]?.Value<bool>() == true;
                if (isBreak || isTurnFinish)
                {
                    _Log.Debug(
                        $"{SvcName} OnLlmToWebTurnA serverContent: interrupted={isBreak}, " +
                        $"turnComplete={isTurnFinish}, inputTranscription={content?["inputTranscription"] != null}, " +
                        $"outputTranscription={content?["outputTranscription"] != null}.");
                }

                //case 中斷
                if (isBreak)
                    yield return new LlmRespDto { Type = LlmRespTypeEnum.Interrupted };

                // 音訊在 modelTurn.parts[].inlineData，預設輸出為 24 kHz PCM。
                var turnParts = content?["modelTurn"]?["parts"] as JArray;
                if (turnParts != null)
                {
                    // 一個 modelTurn 可能同時包含多個音訊片段，因此逐一產生事件。
                    foreach (var part in turnParts)
                    {
                        var inlineData = part["inlineData"];
                        var audioData = inlineData?["data"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(audioData))
                        {
                            var audioBytes = Convert.FromBase64String(audioData);
                            // 單一 PCM 樣本是 provider 佔位封包，不算助理正在回答。
                            if (audioBytes.Length <= 2) continue;
                            yield return new LlmRespDto
                            {
                                Type = LlmRespTypeEnum.Audio,
                                Audio = audioBytes,
                                MimeType = inlineData?["mimeType"]?.ToString()
                                    ?? "audio/pcm;rate=24000"
                            };
                        }
                    }
                }

                //回答的語音轉譯文字(多次, 片斷)
                var outputTS = content?["outputTranscription"]?["text"]?.ToString();
                if (!string.IsNullOrWhiteSpace(outputTS))
                {
                    // outputAudioTranscription 會將模型語音轉成文字事件。
                    yield return new LlmRespDto
                    {
                        Type = LlmRespTypeEnum.OutputTranScript,
                        Text = outputTS
                    };
                }

                //輸入的語音轉譯文字(多次, 片斷)
                var inputTS = content?["inputTranscription"]?["text"]?.ToString();
                if (!string.IsNullOrWhiteSpace(inputTS))
                {
                    _Log.Debug($"{SvcName} inputTranscription: " + inputTS);
                    yield return new LlmRespDto
                    {
                        Type = LlmRespTypeEnum.InputTranScript,
                        Text = inputTS
                    };
                }

                //token用量
                var totalTokens = respJson["usageMetadata"]?["totalTokenCount"]?.Value<int>() ?? 0;
                if (totalTokens > 0)
                    yield return new LlmRespDto { Type = LlmRespTypeEnum.Usage, TotalTokens = totalTokens };

                // turnComplete 可能與音訊、逐字稿同封訊息出現，因此最後才產生。
                if (isTurnFinish)
                    yield return new LlmRespDto { Type = LlmRespTypeEnum.Completed };
            }
        }

    }
}
