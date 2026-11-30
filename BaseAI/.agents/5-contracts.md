# BaseAI 介面與抽象契約

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [AbEmbedDbSvc](../Interfaces/AbEmbedDbSvc.cs) | 定義向量新增、更新、讀取、依識別碼或來源文件刪除，以及相似文件識別碼查詢的抽象契約。 |
| [AbLiveLlmSvc](../Interfaces/AbLiveLlmSvc.cs) | 定義即時模型連線、音訊與文字收送、工具結果回傳，提供用戶端 WebSocket 橋接流程。 |
| [AbLlmSvc](../Interfaces/AbLlmSvc.cs) | 定義文字問答、音訊轉錄與文字嵌入契約，管理供實作使用的 HTTP 用戶端。 |
| [AbSttSvc](../Interfaces/AbSttSvc.cs) | 定義獨立的語音轉文字抽象契約，不依賴聊天或即時對話工作階段。 |
| [ICompressor](../Services/CengSvc.cs) | 依權杖預算縮減文件內容的契約。 宣告於 `CengSvc.cs`。 |
| [IMemory](../Services/CengSvc.cs) | 保存與讀取短期記憶的契約。 宣告於 `CengSvc.cs`。 |
| [IReRanker](../Services/CengSvc.cs) | 依查詢重新排列候選文件的契約。 宣告於 `CengSvc.cs`。 |
| [IRetriever](../Services/CengSvc.cs) | 依查詢文字找出候選文件的契約。 宣告於 `CengSvc.cs`。 |
| [ITokenBudget](../Services/CengSvc.cs) | 估算用量並依預算選取文件的契約。 宣告於 `CengSvc.cs`。 |

- 上下文處理的五個介面宣告於 `Services/CengSvc.cs`，命名空間為 `BaseAI.Services`。
