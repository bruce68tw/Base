# BaseAI 實例服務

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [AudioTurnBufferSvc](../Services/AudioTurnBufferSvc.cs) | 暫存單一語音回合的輸入音訊、逐字稿、用量與歷史快照，處理完成及中斷狀態。 |
| [BasicCompressor](../Services/CengSvc.cs) | 依估算的字元上限截斷文件文字。 宣告於 `CengSvc.cs`。 |
| [ContextEnginePipeline](../Services/CengSvc.cs) | 依序協調檢索、重排、記憶、壓縮與預算控制。 宣告於 `CengSvc.cs`。 |
| [InMemoryStore](../Services/CengSvc.cs) | 使用執行個體內的清單保存短期文字記憶。 宣告於 `CengSvc.cs`。 |
| [MockRetriever](../Services/CengSvc.cs) | 用記憶體資料與關鍵字子字串比對模擬文件檢索。 宣告於 `CengSvc.cs`。 |
| [SimpleReRanker](../Services/CengSvc.cs) | 以字串包含判斷模擬文件評分及重排。 宣告於 `CengSvc.cs`。 |
| [TokenBudgetManager](../Services/CengSvc.cs) | 估算文字權杖數，並依文件順序套用總預算。 宣告於 `CengSvc.cs`。 |
| [CengSvcTest](../Services/CengSvcTest.cs) | 示範上下文處理流程的範例類別。 |
| [ChatGptSvc](../Services/ChatGptSvc.cs) | 透過 OpenAI HTTP API 送出文字請求與完整 WAV 轉錄；文字嵌入目前回傳 null。 |
| [ChromaSvc](../Services/ChromaSvc.cs) | 透過 Chroma HTTP API 讀寫向量集合。 |
| [GeminiLiveBaseSvc](../Services/GeminiLiveBaseSvc.cs) | Gemini Live API 的共用基底類別，處理 setup、音訊／文字／工具收送與事件解析，提供模型差異 hook。 |
| [GeminiLive31Svc](../Services/GeminiLive31Svc.cs) | Gemini 3.1 Flash Live Preview 的 Live API 實作，沿用基底設定。 |
| [GeminiLive38Svc](../Services/GeminiLive38Svc.cs) | Gemini 3.8 Live 的 Live API 實作，將工具呼叫宣告為 BLOCKING；不含 Extended Thinking。 |
| [GeminiLive40Svc](../Services/GeminiLive40Svc.cs) | Gemini 4 Live 的 Live API 實作，將工具呼叫宣告為 BLOCKING。 |
| [GeminiSvc](../Services/GeminiSvc.cs) | 透過 Gemini HTTP API 處理文字問答、音訊轉錄與文字嵌入。 |
| [QwenLiveSvc](../Services/QwenLiveSvc.cs) | Qwen Omni Realtime API 的 WebSocket 即時語音服務。 負責將共用 Live LLM DTO 轉換為 Qwen Realtime 事件，並將回應事件轉回 DTO。 |

- 上下文範例採字串比對與估算權杖數，不等同正式向量檢索或模型 tokenizer。
- 各 provider 的支援能力依實作核對；ChatGptSvc 的文字嵌入尚未實作。
