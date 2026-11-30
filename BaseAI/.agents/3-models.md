# BaseAI 資料模型

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [EmbedFindResultDto](../Models/EmbedFindResultDto.cs) | 保存向量檢索命中的識別碼、文字、分數與附加資料。 |
| [EmbedRowDto](../Models/EmbedRowDto.cs) | 保存向量資料庫讀回的識別碼、文件文字、向量與附加資料。 |
| [LiveLlmOptDto](../Models/LiveLlmOptDto.cs) | 建立 Live LLM 工作階段時使用的連線、生成與對話設定。 |
| [LlmAskDto](../Models/LlmAskDto.cs) | 可由 JSON 載入的 LLM 提問內容。 |
| [LlmHistoryDto](../Models/LlmHistoryDto.cs) | 即時對話歷史中的一則文字訊息。 |
| [LlmRespDto](../Models/LlmRespDto.cs) | 上游即時模型事件的共用資料，依 Type 填入相應欄位。 |
| [LlmToolCallDto](../Models/LlmToolsDto.cs) | 模型提出的單筆工具呼叫。 宣告於 `LlmToolsDto.cs`。 |
| [LlmToolDto](../Models/LlmToolsDto.cs) | 提供給即時模型的工具宣告。 宣告於 `LlmToolsDto.cs`。 |
| [LlmToolRespDto](../Models/LlmToolsDto.cs) | 應用程式執行工具後回送模型的結果。 宣告於 `LlmToolsDto.cs`。 |
| [LlmTurnResultDto](../Models/LlmTurnResultDto.cs) | 提供應用處理或保存的即時對話回合快照。 |
| [RagChunkDto](../Models/RagChunkDto.cs) | RAG 問答片段資料，短屬性名配合來源 JSON。 |
| [SttOptDto](../Models/SttOptDto.cs) | 單次轉錄提示；只提供辨識背景，不包含功能執行規則。 |
| [VoiceProgArgDto](../Models/VoiceProgArgDto.cs) | 舊版語音查詢條件模型，保留原始文字和值，供分階段對應畫面欄位。 |
| [VoiceProgArgVo](../Models/VoiceProgArgVo.cs) | 由前端傳入的第二階段欄位語意對應請求。 |
| [VoiceProgDto](../Models/VoiceProgDto.cs) | 第一階段語音辨識結果，包含逐字稿、動作與功能名稱。 |
| [ContextPacket](../Services/CengSvc.cs) | 包含入選文件與估算用量的上下文結果。 宣告於 `CengSvc.cs`。 |
| [Document](../Services/CengSvc.cs) | 供上下文處理流程檢索、評分及選入的文件。 宣告於 `CengSvc.cs`。 |

- `Document`、`ContextPacket` 宣告於 `Services/CengSvc.cs`，命名空間為 `BaseAI.Services`。
