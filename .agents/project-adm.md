# 後台管理

先讀取 `project-types.md` 的[使用方式與主題界線](project-types.md#使用方式與主題界線)，再依本檔採用對應種類的已確認資訊；共同規則與持續更新原則仍以總覽為準。

## 1. 專案定位

- **專案說明**：已確認，供內部人員依權限操作。

## 2. 技術棧

- **開發環境**：已確認，.NET 8 以上、C#、TypeScript、jQuery、Bootstrap 5；ASP.NET Core MVC。
- **頁面或執行方式**：已確認，Razor View 產生頁面。

## 3. 標準專案範本

- **標準專案範本**：已確認，TplMvc；目前本機範本位置為 `C:/_project/TplMvc`，不代表其他開發者須使用相同固定路徑。

## 4. 目錄結構

- **目錄結構**：見下方「後台目錄約定」；不由共用類別庫目錄推導應用結構。

### 後台目錄約定

以下為使用者已確認的約定，僅適用後台管理：

- `Controllers/`、`Services/`、`Views/`、`wwwroot/`：按 ASP.NET Core 專案常用目錄理解，不重複框架基本用途；其中 `Services/` 是專案慣用目錄，並非框架強制建立。
- `Enums/`：檔名結尾 `Enum` 表示數字，`Estr` 表示字串；不據此推論字串列舉的語言實作方式。
- `Models/`：放 model 資料，其中 `MyConfigDto.cs`（對應 appsettings 的 `MyConfig` 區段）。
- `Services/_Xp.cs`：該專案的共用程式，包含該專案商業規則；不等同 Base 共用模組。
- `Services/_XpCode.cs`：處理下拉式欄位。
- `wwwroot/`：`base.min.js`、`lib.min.js`、`jsView/*` 都是建置產物。
- `_data/`：匯入與建表用的 SQL、Python 小工具；新增資料表或權限登錄的 SQL 放這裡。
- `_log/`：SQL 與錯誤紀錄（已被 `.gitignore` 排除）。
- `_src/`：前端 TypeScript 原始程式。
- `_src/tsBase/`：前端共用程式，此目錄在每個專案的內容都相同；`dto/` 放 model、`enum/` 放列舉、`svc/` 放服務。
- `_src/tsView/`：各功能的 TypeScript 程式，檔名同功能名稱。
- `_upload/`：放使用者上傳檔案

## 5. 共用模組與相依服務

- **共用模組與相依服務**：已確認共用模組為 Base、BaseApi、BaseWeb；相依服務待確認。實際參照與初始化契約仍需核對目標專案及模組來源。

## 6. 待確認

- **待確認事項**：精確版本；範本版本與取得／使用方式；其他頁面互動細節。「建立與執行方式」、「登入與權限機制」、「基本驗證方式」為原先建議增列項目，其內容及是否納入仍待確認，不得填入推測流程或視為驗收要求。

本輪指定討論但用途尚待確認的項目：`Models/MyConfigDto.cs`、`Properties/` 與 `Properties/launchSettings.json`、`Services/MyBaseUserSvc.cs`、`_src/tsView/XpVo.ts`、`_template/`、`_upload/`。其中 `_upload/` 僅為使用者指定，尚未核實存在，不推定其用途或要求建立。
