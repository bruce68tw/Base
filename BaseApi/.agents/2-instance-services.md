# BaseApi 實例服務

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [XgLoginAttribute](../Attributes/XgLoginAttribute.cs) | 在 MVC Action 執行前檢查登入狀態。未登入時導向 Home/Login，並帶入原請求路徑與查詢字串。 |
| [XgProgAuthAttribute](../Attributes/XgProgAuthAttribute.cs) | 在 MVC Action 執行前檢查目前使用者是否具有指定作業與 CRUD 操作的權限。拒絕時依 Action 回傳型別選擇回應。 |
| [XgReqAttribute](../Attributes/XgReqAttribute.cs) | 沿用 RequiredAttribute 驗證必填值，並在驗證時依現有錯誤訊息設定調整成員名稱提示。 |
| [XgServerAttribute](../Attributes/XgServerAttribute.cs) | 在 MVC Action 執行前依設定檢查用戶端 IP。拒絕時記錄來源並依 Action 回傳型別選擇錯誤回應。 |
| [XgStrLenAttribute](../Attributes/XgStrLenAttribute.cs) | 驗證字串長度上限，並在錯誤訊息中顯示設定的上限。 |
| [BaseCtrl](../Controllers/BaseCtrl.cs) | 提供 MVC 控制器共用的 JSON、錯誤及檔案回應轉換方法。 |
| [CacheMemSvc](../Services/CacheMemSvc.cs) | 以 userId_鍵 存取 IMemoryCache 的實作。 |
| [WebSocketSvc](../Services/WebSocketSvc.cs) | 管理單一伺服端或用戶端 WebSocket，提供完整訊息接收及序列化傳送；使用後需釋放。 |

- 本表一併列出 Controller 基底與驗證 Attribute，方便查找 MVC 擴充入口。
- `CacheMemSvc.ResetDbA` 清除整個 MemoryCache；WebSocket 服務使用後需釋放。
