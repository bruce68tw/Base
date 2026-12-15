using BaseAI.Interfaces;

namespace BaseAI.Services
{
    /// <summary>
    /// Gemini 3.1 Flash Live Preview 的 Live API 實作。
    /// 沿用基底的自動 VAD 與工具宣告格式（不附加 blocking 行為）。
    /// </summary>
    /// <param name="llmUrl">建構時傳入的 WebSocket 端點。</param>
    /// <param name="llmSvc">用於缺少可用逐字稿時補做語音辨識的服務。</param>
    public class GeminiLive31Svc(string llmUrl, AbLlmSvc llmSvc)
        : GeminiLiveBaseSvc(llmUrl, llmSvc)
    {
    }
}
