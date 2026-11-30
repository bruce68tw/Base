# Base 介面與抽象契約

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [IBaseUserSvc](../Interfaces/IBaseUserSvc.cs) | 提供 Base 共用服務所需的目前使用者資料。 |
| [ICacheSvc](../Interfaces/ICacheSvc.cs) | 定義依使用者識別與鍵讀寫、刪除字串快取，以及重設資料庫快取的契約。 |
| [IPdfSvc](../Interfaces/IPdfSvc.cs) | 定義授權設定、Word 位元組轉 PDF，以及在 PDF 加入圖片的契約。 |
| [ISmsSvc](../Interfaces/ISmsSvc.cs) | 定義依電話號碼與訊息內容非同步傳送簡訊的契約。 |

- 包含 BaseApi、BaseWeb 使用的目前使用者與快取契約，以及 PDF、簡訊契約。
- 實作及應用接線由使用端提供；簡訊傳送回傳成功不代表手機已收到訊息。
