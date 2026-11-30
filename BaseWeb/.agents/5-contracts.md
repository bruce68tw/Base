# BaseWeb 介面與抽象契約

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [BaseEditSvc](../Services/BaseEditSvc.cs) | 以 GetDto 提供設定，延遲建立讀取與異動服務的 CRUD 包裝基底。 |
| [FnAfterSaveA](../Services/FnDelegate.cs) | 儲存後、可能的交易提交前回呼；使用傳入 Db，空字串代表無錯誤。 宣告於 `FnDelegate.cs`。 |
| [FnAfterSignRowA](../Services/FnDelegate.cs) | 簽核完成或退回後，以流程狀態與共用 Db 執行回呼，成功回傳空字串。 宣告於 `FnDelegate.cs`。 |
| [FnCheckImportRow&lt;T&gt;](../Services/FnDelegate.cs) | 檢查單筆匯入資料，回傳錯誤文字或空字串。 宣告於 `FnDelegate.cs`。 |
| [FnGetNewKeyA](../Services/FnDelegate.cs) | 非同步產生新主鍵字串。 宣告於 `FnDelegate.cs`。 |
| [FnSaveImportRows&lt;T&gt;](../Services/FnDelegate.cs) | 儲存通過檢查的匯入列，回傳各筆錯誤文字，空字串項目表示成功。 宣告於 `FnDelegate.cs`。 |
| [FnSaveImportRowsA&lt;T&gt;](../Services/FnDelegate.cs) | 非同步儲存匯入列，回傳各筆錯誤文字，空字串項目表示成功。 宣告於 `FnDelegate.cs`。 |
| [FnSetNewKeyJsonA](../Services/FnDelegate.cs) | 自訂主鍵與 JSON 設定流程，成功回傳空字串。 宣告於 `FnDelegate.cs`。 |
| [FnValidateA](../Services/FnDelegate.cs) | 非同步檢查輸入 JSON，isNew 表示新增；無欄位錯誤可回傳 null 或空清單。 宣告於 `FnDelegate.cs`。 |
| [FnWhenSaveA](../Services/FnDelegate.cs) | 儲存前且交易啟動前回呼；isNew 表示新增，空字串代表無錯誤。 宣告於 `FnDelegate.cs`。 |

- 本表包含抽象 CRUD 基底及回呼委派；委派集中宣告於 `Services/FnDelegate.cs`。
