# CRUD 檔案寫入與驗證規則

- 寫入前在對話列出目標專案、功能設定與預計產生或複製的檔案；權限 CRUD 另列出版本，標準版加列 DeptId 必填設定。
- 新檔編碼沿用目標專案既有檔案；同一專案內可能 Big5 與 UTF-8 混用，寫入前先確認相鄰檔案的編碼。
- 目標檔案已存在時，先將舊檔改名為 `原檔名-x`，其中 `x` 為不重複的序號，再寫入新檔，例如 `XpUserController.cs-2`。
- 直接複製來源程式時，確認內容僅有該 Skill 允許的修改；權限 CRUD 僅允許 namespace 替換及標準版 ReadA 第 2 個參數修改。
- 依目標專案既有方式驗證受影響的 C#、Razor 與 TypeScript，且集中在全部檔案寫入後執行一次。

## 驗證

- C#：在目標專案根目錄執行 `dotnet build`；Razor 檢視會編譯進輸出組件，建置成功即代表 `.cshtml` 語法已通過。
- TypeScript：有 `node_modules` 時執行 `npm run build:views`；沒有時先執行 `npm ci`，或只做語法檢查並在回報中說明未打包。
- 目標專案不一定是 git repository（例如 GenCrud），不要用 `git status` 判斷是否有未提交變更。
- 建置產物（`bin/`、`obj/`、`wwwroot/jsView/`）依 `.gitignore` 排除，不列為產出檔案。
- 目標資料表不存在時，在回報中提醒需要建表 SQL，不要假設資料表已建立。
- 完成時列出產出與備份檔案、實際驗證結果及未執行項目。
