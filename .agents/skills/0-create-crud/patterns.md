# 產生 CRUD 的程式樣式

依 `DbAdm/Column`、`DbAdm/Project` 與 GenCrud 現況整理，可直接套用，不必再讀來源檔。與原始碼不一致時以原始碼為準，並回頭修正本檔。`<Xxx>` 換成功能名稱，命名空間換成目標專案。

最後核對：2026-12-10。

## Controller

```csharp
using Base.Enums;
using Base.Models;
using Base.Services;
using BaseApi.Attributes;
using BaseApi.Controllers;
using <專案>.Services;
using Microsoft.AspNetCore.Mvc;

namespace <專案>.Controllers
{
    [XgLogin]
    public class <Xxx>Controller : BaseCtrl
    {
        //[XgProgAuth(CrudEnum.Read)]   //XpProg 尚未建立此作業權限時先註解
        public ActionResult Read()
        {
            return View();
        }

        [HttpPost]
        public async Task<ContentResult> GetPage(DtDto dt)
        {
            return JsonToCnt(await new <Xxx>Read().GetPageA(dt));
        }

        private <Xxx>Edit EditSvc()
        {
            return new <Xxx>Edit(Ctrl);
        }

        [HttpPost]
        public async Task<JsonResult> Create(string json)
        {
            return Json(await EditSvc().CreateA(_Str.ToJson(json)!));
        }

        [HttpPost]
        public async Task<JsonResult> Update(string key, string json)
        {
            return Json(await EditSvc().UpdateA(key, _Str.ToJson(json)!));
        }

        [HttpPost]
        public async Task<ContentResult> GetUpdJson(string key)
        {
            return JsonToCnt(await EditSvc().GetUpdJsonA(key));
        }

        [HttpPost]
        public async Task<ContentResult> GetViewJson(string key)
        {
            return JsonToCnt(await EditSvc().GetViewJsonA(key));
        }
    }
}
```

- 需要有「刪除」時才加 `Delete(string key)`，回傳 `Json(await EditSvc().DeleteA(key))`。
- `[XgProgAuth]` 需要 XpProg 的作業權限資料；未建立前註解，並在回報中說明。
- Controller 繼承 `BaseCtrl` 才有 `Ctrl`（建構時取類別名稱去掉 `Controller`）與 `JsonToCnt`。

## 查詢 Service

```csharp
using Base.Enums;
using Base.Models;
using BaseWeb.Models;
using BaseWeb.Services;
using Newtonsoft.Json.Linq;

namespace <專案>.Services
{
    public class <Xxx>Read
    {
        private readonly ReadDto dto = new()
        {
            ReadSql = @"
Select p.*
From dbo.<Xxx> p
Order by p.<排序欄位>
",
            TableAs = "p",
            Items = [
                new() { Fid = "<文字欄位>", Op = QitemOpEstr.Like2 },
            ],
        };

        public async Task<JObject?> GetPageA(DtDto dt)
        {
            return await new CrudReadSvc().GetPageA(dto, dt);
        }
    }
}
```

- `Items` 的 `Fid` 必須與查詢畫面欄位一致；文字欄位用 `QitemOpEstr.Like2`（前後模糊）。
- 不傳 `GetPageA` 的第 3 個 `ctrl` 參數：傳了才會啟用資料權限條件，沒有權限設定時不要傳。
- 沒有查詢欄位時 `Items` 可省略；排序只靠 `ReadSql` 或 DataTables 點欄位。

## 編輯 Service

```csharp
using Base.Services;
using BaseWeb.Models;
using BaseWeb.Services;

namespace <專案>.Services
{
    public class <Xxx>Edit(string ctrl) : BaseEditSvc(ctrl)
    {
        override public EditDto GetDto()
        {
            return new EditDto()
            {
                Table = "dbo.<Xxx>",
                PkeyFid = "Id",
                //[Creator, Created, Reviser, Revised]，空字串表示不寫入該欄位
                Col4 = ["", "Created", "", ""],

                //需要唯讀顯示欄位時才自訂；否則可省略
                ReadSql = "select p.* from dbo.<Xxx> p where p.Id=@Id",
                Items = [
                    new() { Fid = "Id" },
                    new() { Fid = "<維護欄位>", Required = true },
                    new() { Fid = "Created", Read = true },
                ],
            };
        }
    }
}
```

- `Items` 要含主鍵與所有寫入欄位；唯讀顯示欄位加 `Read = true`，不會被寫入。
- 表沒有建檔人員／修改人員／修改時間時，用 `Col4 = ["", "Created", "", ""]` 只寫建檔時間。

## View 元件

| 用途 | 寫法 |
|---|---|
| 文字欄位 | `<vc:xi-text dto='new() { Title = "作業名稱", Fid = "ProgName", MaxLen = 30, Required = true }' />` |
| 唯讀欄位 | `<vc:xi-read dto='new() { Title = "建檔日期", Fid = "Created", Format = BrFormatEstr.Dt }' />` |
| 隱藏主鍵 | `<vc:xi-hide-id />` |
| 查詢工具列 | `<vc:xg-find-tbar dto='new() { HasReset = true }' />`（用進階查詢時再加 `HasFind2 = true`） |
| 新增鈕 | `<vc:xg-create />`，外層用 `<div class='x-btns-box'>` |
| 返回＋儲存 | `<vc:xg-save2 />` |
| 作業路徑 | `<vc:xg-prog-path />` |
| 載入頁面腳本 | `<script @_Fun2.Script("<Xxx>")></script>` |

- `xi-text` 的 `Pattern` 預設是 `InputPatternEstr.EngNumExt`（只允許英數、括號、`-`、`/`、空白）；要輸入中文時明確設 `Pattern = InputPatternEstr.None`。
- 第一個查詢欄位與 `xg-find-tbar` 要放在同一個 `<div class="row">`，且該欄位設 `InRow = true`。

## 查詢 View 骨架

```cshtml
@* 使用 esm, 否則 class 重複載入時會失敗 !! *@
<script @_Fun2.Script("<Xxx>")></script>
<vc:xg-prog-path />
<div class="x-prog">
    <div id="divRead">
        <form id='formRead' class='x-form mb-0'>
            <div class="row">
                <vc:xi-text dto='new() { Title = "第1個查詢欄位", Fid = "Fid1", InRow = true, MaxLen = 30 }' />
                <vc:xg-find-tbar dto='new() { HasReset = true }' />
            </div>
        </form>

        <div class='x-btns-box'>
            <vc:xg-create />
        </div>
        <table id="tableRead" class="table table-bordered x-table" cellspacing="0">
            <thead>
                <tr>
                    <th>結果欄位1</th>
                    <th width='150px'>日期欄位</th>
                    <th width='90px'>維護</th>
                </tr>
            </thead>
            <tbody></tbody>
        </table>
    </div>

    <div id="divEdit" class="d-none">
        <partial name="Edit" />
    </div>
</div>
```

- `<th>` 數量必須等於 TypeScript `columns[]` 的數量，含最後的「維護」欄。
- 進階查詢表單另建 `<form id='formRead2'>`，放在 `formRead` 之後。

## 編輯 View 骨架

```cshtml
<form id='eform' class='x-form mb-2'>
    <vc:xi-hide-id />
    <vc:xi-text dto='new() { Title = "名稱", Fid = "Name", MaxLen = 30, Required = true }' />
    <vc:xi-read dto='new() { Title = "建檔日期", Fid = "Created", Format = BrFormatEstr.Dt }' />
</form>
<vc:xg-save2 />
```

## TypeScript

```ts
$(function () {
    _me.init();
});

_me = {
    init() {
        var config = {
            columns: [
                { data: 'Fid1', orderable: true },
                { data: 'Created', orderable: true },
                { data: '_Fun' },
            ],
            columnDefs: [
                { targets: [1], render(data) {
                    return _Date.dsToUiDate(data);
                }},
                { targets: [2], render(data, type, full) {
                    return _me.crudR.dtCrudFun(full.Id, full.<名稱欄位>, 'UV');
                }},
            ],
        };

        new CrudR(config);
    },
};
```

- `dtCrudFun(key, rowName, funs)`：`funs` 用 `'*'` 全開，或組合 `U` 修改、`D` 刪除、`V` 檢視；`exts` 另加 `C` Copy、`W` Word、`P` Pdf。畫面有哪個功能就只在 `funs` 加對應字元，並確認 Controller 有對應 action。
- 日期欄位用 `_Date.dsToUiDate(data)`；狀態欄位用 `_me.crudR.dtStatusName(data)`。
- 沒有子表時 `new CrudR(config)` 不必傳第二個參數。
- 每個 `_src/tsView/*.ts` 會各自編譯成 `wwwroot/jsView/*.js`，不需要改 `vite.config.mjs`。

## 維護方式

- 本檔是產生 CRUD 的樣式基準。只在使用樣式過時時更新，單一功能的 CRUD 需求變動不要改這裡。
- 需要更新本檔的情況：`Base`／`BaseWeb` 的元件或方法簽章改變、`DbAdm` 範例改寫、目標專案更換慣例（命名、命名空間、編碼、建置方式）。
- 更新步驟：
  1. 先讀實際來源（對應的 Controller、Service、ViewComponent、`.ts`），確認新寫法確實存在且可編譯，不要憑印象改。
  2. 只改受影響的樣式區塊，其餘章節與標題結構不動。
  3. 在下方變更紀錄加一列：日期、改了什麼、依據哪個檔案。
  4. 用改後的樣式實際產生一支最小 CRUD，執行 `dotnet build` 與 `npm run build:views` 確認可用。
  5. 同步檢查 `table-main.md`、`table-many.md`、`table-urm.md`、`table-custom.md` 與 `0-create-crud-auth` 是否還寫著舊寫法。

## 變更紀錄

| 日期 | 變更 | 依據 |
|---|---|---|
| 2026-12-10 | 建立：Controller、查詢與編輯 Service、View 元件表、查詢與編輯 View、TypeScript 樣式 | `DbAdm/Column`、`DbAdm/Project` 與 GenCrud 現況；以 `dotnet build`、`npm run build:views` 驗證 |