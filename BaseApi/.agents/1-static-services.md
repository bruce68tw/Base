# BaseApi 靜態服務

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [SessionExt](../Extensions/SessionExt.cs) | 以 JSON 字串讀寫 ASP.NET Core Session 中的型別化資料。鍵不存在時讀取結果為型別的預設值。 |
| [WebAppExt](../Extensions/WebAppExt.cs) | 提供 ASP.NET Core builder 與 app 的 MVC、靜態檔案及中介軟體設定擴充方法。 命名空間為 `BaseApi.Services`。 |
| [_Auth](../Services/_Auth.cs) | 作業權限字串、個人範圍與功能表組合；依賴目前使用者、設定與 Xp 系列表格。 |
| [_AuthFB](../Services/_AuthFB.cs) | 提供 Facebook OAuth 授權網址、授權碼換取存取權杖及使用者資料查詢。 |
| [_AuthGoogle](../Services/_AuthGoogle.cs) | 提供 Google OAuth 授權網址、授權碼換取存取權杖及使用者資料查詢。 |
| [_Cache](../Services/_Cache.cs) | 透過 _Fun.DiBox 取得 ICacheSvc 的靜態快取入口；須先註冊服務。 |
| [_Chart](../Services/_Chart.cs) | 查詢資料庫整數統計值，組成 Chart.js 一般圖表與分組圖表資料。 |
| [_Device](../Services/_Device.cs) | 裝置相關類別，目前沒有有效成員。行動裝置判斷保留於註解中。 |
| [_Fun2](../Services/_Fun2.cs) | 取得網站範本路徑，產生 script 標籤，定義網站目錄與 CRUD 上傳欄位共用名稱。 |
| [_Html](../Services/_Html.cs) | 提供 HTML 字元編碼、解碼與標籤移除工具。 |
| [_Http](../Services/_Http.cs) | 提供目前 HTTP 請求與回應的存取、對外 HTTP 呼叫及使用者資料讀取。JWT 讀取方法只解析權杖內容。 |
| [_HttpFile](../Services/_HttpFile.cs) | 處理表單上傳檔案的讀取、檢查與儲存，並從既有檔案建立 MVC 檔案回應。 |
| [_HttpSafe](../Services/_HttpSafe.cs) | 將 JSON 物件轉成經 HTML 編碼的字串。 |
| [_Ldap](../Services/_Ldap.cs) | 透過 LDAP 驗證 AD 帳號密碼，讀取使用者姓名與電子郵件。 |
| [_Locale](../Services/_Locale.cs) | 取得 Web 語系、設定 UI 文化特性，並載入 Base 共用語系資源。 |
| [_Login](../Services/_Login.cs) | 處理帳密登入與登入紀錄，並提供 JWT 簽發及驗證參數。 |
| [_Page](../Services/_Page.cs) | 建立簡易分頁輸入、限制每頁筆數，設定分頁錯誤結果。 |
| [_Seo](../Services/_Seo.cs) | 依網址資料產生 sitemap XML 的 UTF-8 位元組內容。 命名空間為 `Base`。 |
| [_Sql](../Services/_Sql.cs) | SQL 區段、分頁與資料範圍條件組合；不是通用 SQL 解析器。 |
| [_Valid](../Services/_Valid.cs) | 檢查電子郵件、數字、文字、JSON 與表單輸入，整理欄位驗證錯誤。 |

- HTTP 工具需有效的 HttpContext；讀取 JWT 內容不等於驗證權杖。
- `_Device` 目前沒有有效成員，不提供可呼叫的裝置判斷功能。
