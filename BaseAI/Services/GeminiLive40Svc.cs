using BaseAI.Interfaces;

namespace BaseAI.Services
{
    /// <summary>
    /// Gemini 4 Live 的 Live API 實作。
    /// Gemini 4 預設非同步工具呼叫（NON_BLOCKING），與現有 bridge 同步等待工具結果的契約不符，
    /// 因此明確將工具宣告為 BLOCKING。
    /// </summary>
    /// <param name="llmUrl">建構時傳入的 WebSocket 端點。</param>
    /// <param name="llmSvc">用於缺少可用逐字稿時補做語音辨識的服務。</param>
    public class GeminiLive40Svc(string llmUrl, AbLlmSvc llmSvc)
        : GeminiLiveBaseSvc(llmUrl, llmSvc)
    {
        protected override bool BlockingTools => true;
    }
}
