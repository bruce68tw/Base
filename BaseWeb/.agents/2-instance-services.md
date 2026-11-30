# BaseWeb 實例服務

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [CrudEditGetSvc](../Services/CrudEditGetSvc.cs) | CRUD 單筆及主從資料讀取基底，依 EditDto 組成 _rows 與 _childs JSON。 |
| [CrudEditSvc](../Services/CrudEditSvc.cs) | 依 EditDto 驗證並異動 _rows、_childs 主從資料；自動交易僅在 AutoTrans 且有子表時啟用。 |
| [CrudGetSvc](../Services/CrudGetSvc.cs) | 依 EditDto 讀取編輯、檢視及草稿資料。 |
| [CrudReadSvc](../Services/CrudReadSvc.cs) | 依 ReadDto 組合條件、分頁與資料範圍查詢；SQL 結構及排序欄位須由可信設定提供。 |
| [GenImageSvc](../Services/GenImageSvc.cs) | 使用 SkiaSharp 在記憶體繪圖並輸出 PNG；尺寸以像素表示。 |
| [XgEasyRptEdit](../Services/XgEasyRptEdit.cs) | 定義簡易報表資料表 XpEasyRpt 的 CRUD 維護設定。 |
| [XgEasyRptRead](../Services/XgEasyRptRead.cs) | 查詢 XpEasyRpt 的簡易報表設定並回傳分頁結果。 |
| [XgImportRead](../Services/XgImportRead.cs) | 依建構時指定的匯入類型查詢 XpImportLog，並回傳分頁結果。 |
| [XgOtpSvc](../Services/XgOtpSvc.cs) | 處理電子郵件與簡訊的一次性驗證碼、驗證器註冊 QR Code 及驗證器代碼檢查。 |
| [XgProgEdit](../Services/XgProgEdit.cs) | 定義系統作業及其角色權限關聯的 CRUD 維護設定。 |
| [XgProgRead](../Services/XgProgRead.cs) | 查詢 XpProg 的系統作業定義並回傳分頁結果。 |
| [XgRoleEdit](../Services/XgRoleEdit.cs) | 定義角色、角色成員與作業權限關聯的 CRUD 維護設定。 |
| [XgRoleRead](../Services/XgRoleRead.cs) | 查詢 XpRole 的角色資料並回傳分頁結果。 |
| [XgTranLogRead](../Services/XgTranLogRead.cs) | 依查詢條件讀取 XpTranLog 的資料異動紀錄並回傳分頁結果。 |
| [XgUserEdit](../Services/XgUserEdit.cs) | 定義使用者及其角色關聯的 CRUD 維護設定。 |
| [XgUserRead](../Services/XgUserRead.cs) | 透過共用 CRUD 服務查詢使用者列表，支援帳號與姓名條件。 |
| [XgUserSvc](../Services/XgUserSvc.cs) | 依帳號與姓名的前綴查詢 XpUser，回傳符合的使用者資料。 |
| [XgAddRowViewComponent](../ViewComponents/XgAddRowViewComponent.cs) | 呈現新增資料列按鈕的 MVC ViewComponent。 |
| [XgCol4ViewComponent](../ViewComponents/XgCol4ViewComponent.cs) | 呈現建立人、修改人及其時間的唯讀欄位的 MVC ViewComponent。 |
| [XgCreateViewComponent](../ViewComponents/XgCreateViewComponent.cs) | 呈現新增作業按鈕的 MVC ViewComponent。 |
| [XgCrudFunViewComponent](../ViewComponents/XgCrudFunViewComponent.cs) | 呈現單列資料的修改、刪除與檢視按鈕的 MVC ViewComponent。 |
| [XgDeleteRowViewComponent](../ViewComponents/XgDeleteRowViewComponent.cs) | 呈現刪除編輯列的按鈕的 MVC ViewComponent。 |
| [XgDeleteUpDownViewComponent](../ViewComponents/XgDeleteUpDownViewComponent.cs) | 呈現資料列刪除與上移、下移按鈕的 MVC ViewComponent。 |
| [XgExportViewComponent](../ViewComponents/XgExportViewComponent.cs) | 呈現資料匯出按鈕的 MVC ViewComponent。 |
| [XgFindTbarViewComponent](../ViewComponents/XgFindTbarViewComponent.cs) | 呈現包含查詢及選用操作的查詢工具列的 MVC ViewComponent。 |
| [XgGroupViewComponent](../ViewComponents/XgGroupViewComponent.cs) | 呈現表單群組標題的 MVC ViewComponent。 |
| [XgHideLinkViewComponent](../ViewComponents/XgHideLinkViewComponent.cs) | 呈現供程式觸發的隱藏 PJAX 連結的 MVC ViewComponent。 |
| [XgHrViewComponent](../ViewComponents/XgHrViewComponent.cs) | 呈現共用樣式的水平分隔線的 MVC ViewComponent。 |
| [XgLeftMenuViewComponent](../ViewComponents/XgLeftMenuViewComponent.cs) | 呈現最多兩層的左側導覽選單的 MVC ViewComponent。 |
| [XgOpenModalViewComponent](../ViewComponents/XgOpenModalViewComponent.cs) | 呈現開啟欄位編輯對話框的連結的 MVC ViewComponent。 |
| [XgProgPathViewComponent](../ViewComponents/XgProgPathViewComponent.cs) | 呈現作業路徑文字的 MVC ViewComponent。 |
| [XgReqViewComponent](../ViewComponents/XgReqViewComponent.cs) | 呈現必填星號的 MVC ViewComponent。 |
| [XgSave2ViewComponent](../ViewComponents/XgSave2ViewComponent.cs) | 呈現返回與儲存按鈕組的 MVC ViewComponent。 |
| [XgSave3ViewComponent](../ViewComponents/XgSave3ViewComponent.cs) | 呈現返回、儲存草稿與送出按鈕組的 MVC ViewComponent。 |
| [XgSaveViewComponent](../ViewComponents/XgSaveViewComponent.cs) | 呈現單一儲存按鈕的 MVC ViewComponent。 |
| [XgThViewComponent](../ViewComponents/XgThViewComponent.cs) | 呈現可附提示及必填標記的表頭的 MVC ViewComponent。 |
| [XgToolViewComponent](../ViewComponents/XgToolViewComponent.cs) | 呈現共用訊息、確認、警示及等候介面的 MVC ViewComponent。 |
| [XgToReadViewComponent](../ViewComponents/XgToReadViewComponent.cs) | 呈現返回列表的按鈕的 MVC ViewComponent。 |
| [XiCheckTextViewComponent](../ViewComponents/XiCheckTextViewComponent.cs) | 呈現附文字輸入的核取欄位的 MVC ViewComponent。 |
| [XiCheckViewComponent](../ViewComponents/XiCheckViewComponent.cs) | 呈現核取欄位的 MVC ViewComponent。 |
| [XiDateViewComponent](../ViewComponents/XiDateViewComponent.cs) | 呈現日期輸入欄位的 MVC ViewComponent。 命名空間為 `BaseWeb.Helpers`。 |
| [XiDecViewComponent](../ViewComponents/XiDecViewComponent.cs) | 呈現小數輸入欄位的 MVC ViewComponent。 |
| [XiDtViewComponent](../ViewComponents/XiDtViewComponent.cs) | 呈現日期與時間輸入欄位的 MVC ViewComponent。 命名空間為 `BaseWeb.Helpers`。 |
| [XiFileViewComponent](../ViewComponents/XiFileViewComponent.cs) | 呈現檔案上傳欄位的 MVC ViewComponent。 |
| [XiHideIdViewComponent](../ViewComponents/XiHideIdViewComponent.cs) | 呈現主鍵隱藏欄位的 MVC ViewComponent。 |
| [XiHideViewComponent](../ViewComponents/XiHideViewComponent.cs) | 呈現隱藏輸入欄位的 MVC ViewComponent。 |
| [XiHtmlViewComponent](../ViewComponents/XiHtmlViewComponent.cs) | 呈現HTML 編輯欄位的 MVC ViewComponent。 |
| [XiIntViewComponent](../ViewComponents/XiIntViewComponent.cs) | 呈現整數輸入欄位的 MVC ViewComponent。 |
| [XiLinkViewComponent](../ViewComponents/XiLinkViewComponent.cs) | 呈現連結欄位的 MVC ViewComponent。 |
| [XiRadio0ViewComponent](../ViewComponents/XiRadio0ViewComponent.cs) | 呈現單一單選項目的 MVC ViewComponent。 |
| [XiRadioTextViewComponent](../ViewComponents/XiRadioTextViewComponent.cs) | 呈現附文字輸入的單選欄位的 MVC ViewComponent。 |
| [XiRadioViewComponent](../ViewComponents/XiRadioViewComponent.cs) | 呈現單選選項群組的 MVC ViewComponent。 |
| [XiReadViewComponent](../ViewComponents/XiReadViewComponent.cs) | 呈現唯讀顯示欄位的 MVC ViewComponent。 |
| [XiSelectViewComponent](../ViewComponents/XiSelectViewComponent.cs) | 呈現下拉選擇欄位的 MVC ViewComponent。 |
| [XiTextareaViewComponent](../ViewComponents/XiTextareaViewComponent.cs) | 呈現多行文字欄位的 MVC ViewComponent。 |
| [XiTextViewComponent](../ViewComponents/XiTextViewComponent.cs) | 呈現單行文字欄位的 MVC ViewComponent。 |

- 本表包含 MVC ViewComponents 與 Xp 資料表專用服務。
- CRUD SQL、欄位與主從關係由設定提供；專用服務使用的 Xp 資料表需在應用中備妥。
