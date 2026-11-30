# MsOffice 實例服務

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [ExcelImportSvc&lt;T&gt;](../Services/ExcelImportSvc.cs) | 依欄位對應將 Excel 資料轉為模型、驗證並儲存，回報匯入筆數與逐列錯誤。 |
| [WordImageSvc](../Services/WordImageSvc.cs) | 讀取 Word 嵌入圖片，保留原始位元組並將指定尺寸轉成 EMU。 |
| [WordSetSvc](../Services/WordSetSvc.cs) | 以 Open XML 對 Word 範本填入主從資料及圖片。 |

- Excel 匯入依設定提供欄位對應、驗證與儲存回呼；每次匯入使用新的服務實例。
