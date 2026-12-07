using Base.Enums;
using Base.Models;
using Base.Services;
using BaseApi.Services;
using BaseWeb.Models;
using System.Collections.Generic;

/**
 * 自訂元件的回傳 html 字串不能包含另一個自訂元件, 例如: <vc:xxx 
 */
namespace BaseWeb.Services
{

    //_Helper -> _Input
    /// <summary>產生 Xi 欄位及共用表單元件的 HTML 和屬性。</summary>
    public static class _Input
    {
        //public const string XgRequired = "x-required";     //for label
        //public const string XdRequired = "required";     //for input ??

        /*
        //for helper binding
        public static void GetMetaValue<TParameter, TValue>(out string fid, out string value, Expression<Func<TParameter, TValue>> expression, ViewDataDictionary<TParameter> viewData)
        {
            var metadata = ModelMetadata.FromLambdaExpression(expression, viewData);
            fid = metadata.PropertyName;
            value = metadata.Model == null ? "" : metadata.Model.ToString();
            //return metadata.Model != null ? metadata.Model.ToString() : "";
        }
        */

        /// <summary>在必填時產生星號標記，其他情況回傳空字串。</summary>
        /// <param name="required">是否標為必填</param>
        /// <returns></returns>
        public static string GetReqSpan(bool required)
        {
            return required ? "<span class='x-required'>*</span>" : "";
        }

        private static string GetInitAttr(string value)
        {
            return string.IsNullOrEmpty(value) 
                ? "" : $" data-init='{value}'";
        }

        /// <summary>回傳資訊提示圖示的 HTML。</summary>
        public static string GetIconTip()
        {
            return "<i class='ico-info'></i>";
        }

        #region get attribute
        /// <summary>依欄位設定組合名稱、編輯標記、必填及額外屬性。</summary>
        /// <param name="fid">欄位識別值，空字串時省略 name 與 data-fid。</param>
        /// <param name="edit">前端使用的 data-edit 屬性值</param>
        /// <param name="inputAttr">附加到生成標記的 HTML 屬性片段</param>
        /// <param name="required">是否標為必填</param>
        /// <returns></returns>
        public static string GetInputAttr(string fid,
            string edit = "", bool required = false, string inputAttr = "")
        {
            //set data-fid, name
            var attr = _Str.IsEmpty(fid)
                ? " " : $" data-fid='{fid}' name='{fid}'";
            //if (!edit)
            //    attr += " readonly";
            attr += " " + GetDataEdit(edit);
            if (required)
                attr += " required";
            if (inputAttr != "")
                attr += " " + inputAttr;
            return attr;
        }

        //get data-edit attribute string
        /// <summary>組合前端辨識編輯欄位用的 data-edit 屬性。</summary>
        /// <param name="edit">前端使用的 data-edit 屬性值</param>
        public static string GetDataEdit(string edit)
        {
            if (_Str.IsEmpty(edit)) edit = "";
            return $" data-edit='{edit}'";
        }

        //add placeholder attribute
        //placeholder could have quota, use escape
        /// <summary>提示文字非空時組合 placeholder 屬性。</summary>
        /// <param name="inputTip">輸入欄位未填值時顯示的提示</param>
        public static string GetPlaceHolder(string inputTip)
        {
            return (inputTip == "")
                ? ""
                : " placeholder='" + inputTip + "'";
        }

        //GetRequired -> GetReqAttr
        //get required attribute ??
        /// <summary>依必填旗標回傳 required 屬性或空字串。</summary>
        /// <param name="required">是否標為必填</param>
        public static string GetReqAttr(bool required)
        {
            return required ? " required" : "";
        }

        //get maxlength attribute
        /// <summary>長度為正數時回傳 maxlength 屬性。</summary>
        /// <param name="maxLen">文字長度上限</param>
        public static string GetMaxLength(int maxLen)
        {
            return (maxLen > 0) 
                ? " maxlength='" + maxLen + "'" 
                : "";
        }

        /// <summary>有有效規則時組合 HTML pattern 屬性。</summary>
        /// <param name="pattern">瀏覽器使用的 HTML pattern 規則</param>
        public static string GetPattern(string pattern)
        {
            return (string.IsNullOrEmpty(pattern) || pattern == InputPatternEstr.None)
                ? ""
                : " pattern='" + pattern + "'";
        }

        /// <summary>
        /// return ext class for 輸入欄位
        /// </summary>
        /// <param name="clsNow">目前css class</param>
        /// <param name="clsExt">額外css class</param>
        /// <param name="width">指定固定寬度樣式，正數時加入對應的 x-w CSS 類別。 (??, 暫不使用)</param>
        /// <returns></returns>
        public static string GetCssClass(string clsNow, string clsExt, int width)
        {
            if (clsExt != "")
                clsNow += " " + clsExt;
            if (width > 0)
            {
                //clsNow += $" x-inline x-w{width}";
                clsNow += $" x-w{width}";
            }
            return clsNow;
        }

        /// <summary>組合前端事件的 data 屬性與選用參數。</summary>
        /// <param name="fnName">事件名稱，例如 onclick 或 onchange</param>
        /// <param name="fnValue">要寫入前端事件屬性的處理函式名稱</param>
        /// <param name="args">傳給前端事件處理函式的參數字串。</param>
        /// <returns></returns>
        public static string GetEventAttr(string fnName, string fnValue, string args = "")
        {
            if (string.IsNullOrEmpty(fnValue))
                return "";

            var attr = $"data-{fnName}='{fnValue}'";
            if (!string.IsNullOrEmpty(args))
                attr += $" data-args='{args}'";
            return attr;
        }
        #endregion

        #region get html string
        /// <summary>建立日期選擇器及其文字輸入的 HTML。</summary>
        /// <param name="fid">要處理的欄位識別值</param>
        /// <param name="value">用於初始化欄位或選項的值</param>
        /// <param name="type">輸入型別標記，空字串時產生沒有獨立欄位名稱的子元件。</param>
        /// <param name="required">是否標為必填</param>
        /// <param name="edit">前端使用的 data-edit 屬性值</param>
        /// <param name="inputTip">輸入欄位未填值時顯示的提示</param>
        /// <param name="inputAttr">附加到生成標記的 HTML 屬性片段</param>
        /// <param name="clsBox">加在元件容器上的 CSS 類別</param>
        /// <returns></returns>
        public static string GetDateHtml(string fid, string value, string type, 
            bool required = false, string edit = "", string inputTip = "",             
            string inputAttr = "", string clsBox = "")
        {
            //input field attribute
            string attr;
            if (_Str.IsEmpty(type))
            {
                //no fid, name
                attr = GetInputAttr("", edit, required);
            }
            else
            {
                //only fid
                attr = GetInputAttr(fid, edit, required) + $" data-type='{type}'";
                clsBox += " xi-box";
            }
            attr += GetPlaceHolder(inputTip);

            //value -> date format
            value = _Date.GetDateStr(value);
            //var dataEdit = GetDataEdit(edit);

            //.date會設定css width=180px, /*同時 xidate 無條件加上 x-inline*/
            //使用 .date 執行 _iDate 初始化, 因為包含多個元素, 所以必須將box對應datepicker !!
            //input-group & input-group-addon are need for datepicker !!
            return $@"
<div class='input-group date {clsBox}' data-provide='datepicker' {inputAttr}>
    <input{attr} value='{value}' data-init='{value}' type='text' class='form-control'>
    <div class='input-group-addon'></div>
    <span>
        <i class='ico-delete' data-onclick='_iDate.onReset'></i>
        <i class='ico-date' data-onclick='_iDate.onToggle'></i>
    </span>
</div>";
        }

        //get link function string
        /// <summary>組合取消連結預設動作並執行指定指令的事件內容。</summary>
        /// <param name="fn">要在連結事件中執行的指令字串</param>
        public static string GetLinkFn(string fn)
        {
            return $"event.preventDefault();{fn};return false;";
        }

        /// <summary>產生下拉欄位、選項及選用的變更事件屬性。</summary>
        /// <param name="fid">要處理的欄位識別值</param>
        /// <param name="value">用於初始化欄位或選項的值</param>
        /// <param name="type">輸入型別標記，空字串時產生沒有獨立欄位名稱的子元件。</param>
        /// <param name="rows">下拉選項，使用各項的 Id 作為值及 Str 作為顯示文字。</param>
        /// <param name="required">是否標為必填</param>
        /// <param name="edit">前端使用的 data-edit 屬性值</param>
        /// <param name="addEmptyRow">是否在下拉選項首位加入空值選項</param>
        /// <param name="inputTip">輸入欄位未填值時顯示的提示</param>
        /// <param name="inputAttr">附加到生成標記的 HTML 屬性片段</param>
        /// <param name="clsBox">加在元件容器上的 CSS 類別</param>
        /// <param name="fnOnChange">選項變更時要呼叫的前端函式</param>
        /// <param name="eventArgs">傳給前端事件處理函式的參數字串</param>
        /// <returns></returns>
        public static string GetSelectHtml(string fid, string value, 
            string type, List<IdStrDto> rows,
            bool required = false, string edit = "", bool addEmptyRow = true, 
            string inputTip = "", string inputAttr = "", string clsBox = "",
            string fnOnChange = "", string eventArgs = "")
        {
            var hasType = _Str.NotEmpty(type);
            string attr = hasType
                ? GetInputAttr(fid, edit, required, inputAttr) + $" data-type='{type}' data-init='{value}'"
                : GetInputAttr("", edit, required, inputAttr);
            attr += GetPlaceHolder(inputTip);
            if (_Str.NotEmpty(fnOnChange))
                attr += " " + GetEventAttr("onchange", fnOnChange, eventArgs);

            //ext class
            if (hasType)
                clsBox += " xi-box";

            //option item
            var optList = "";
            var tplOpt = "<option value='{0}'{2}>{1}</option>";

            //add first empty row & set its title='' to show placeHolder !!
            if (addEmptyRow)
                optList += string.Format(tplOpt, "", _Locale.GetBaseRes().PlsSelect, "title=''");

            var len = (rows == null) ? 0 : rows.Count;
            for (var i = 0; i < len; i++)
            {
                var selected = (value == rows![i].Id) ? " selected" : "";
                optList += string.Format(tplOpt, rows[i].Id, rows[i].Str, selected);
            }

            //set data-width='100%' for RWD !!
            //use class for multi columns !!
            //x-select-col for dropdown inner width=100%, x-select-colX for RWD width
            return $@"
<select{attr} class='form-select {clsBox}'>
    {optList}
</select>";            
        }

        #endregion

        /// <summary>
        /// get input field html
        /// </summary>
        /// <param name="html"></param>
        /// <param name="title"></param>
        /// <param name="required"></param>
        /// <param name="labelTip"></param>
        /// <param name="inRow">如果false則會在外面包一層row class</param>
        /// <param name="cols">ary0(是否含 row div), ary1,2(for 水平), ary1(for 垂直)</param>
        /// <param name="labelHideRwd">RWD(phone) hide label</param>
        /// <returns></returns>
        //private static string InputAddLayout(string html, string title, bool required, 
        //    string labelTip, bool inRow, string cols, bool labelHideRwd = false)
        private static string InputAddLayout(string html, bool required, XiBaseDto dto, bool labelHideRwd = false)
        {
            //加上 label tip(title)
            //cols = cols ?? _Fun.DefHCols;
            var colList = GetCols(dto.Cols);
            var labelTip2 = "";
            var iconTip = "";
            if (_Str.NotEmpty(dto.TitleTip))
            {
                labelTip2 = " title='" + dto.TitleTip + "'";
                iconTip = GetIconTip();
            }

            //加上 required, label內容順序固定為 req、title、tip(前端按照此順序處理!!)
            var reqSpan = GetReqSpan(required);
            var clsLabel = labelHideRwd ? _Fun.ClsHideRwd : "";
            string result;
            var colLen = colList.Count;
            if (colLen > 1)
            {
                //horizontal
                //加上 input tail for 水平label,input only
                //如果有 inputNote 則外層加上 x-hbox
                var inputNote = "";
                var cssHbox = "";
                if (!string.IsNullOrEmpty(dto.InputNote))
                {
                    inputNote = $"<span class='x-input-note'>{dto.InputNote}</span>";
                    cssHbox = "x-hbox";
                }

                //get html
                clsLabel += " x-label";
                result = string.Format(@"
<div class='col-md-{0} {5}'{2}>{3}</div>
<div class='col-md-{1} x-input {7}'>
    {4}
    {6}
</div>
", colList[0], colList[1], labelTip2, (reqSpan + dto.Title + iconTip), html, _Str.KeepOneSpace(clsLabel), inputNote, cssHbox);
            }
            else
            {
                //vertical
                clsLabel += " x-vlabel";
                result = string.Format(@"
<div class='col-md-{0} zz_x-row'>
    <div class='{4}'{1}>{2}</div>
    <div class='x-input'>
        {3}
    </div>
</div>
", colList[0], labelTip2, (reqSpan + dto.Title + iconTip), html, _Str.KeepOneSpace(clsLabel));
            }

            //if not in row, add row container
            if (!dto.InRow)
                result = "<div class='row'>" + result + "</div>";
            return result;
        }

        private static List<int> GetCols(string? cols)
        {
            var values = _Str.ToIntList(cols);
            return (values.Count == 0) ? _Fun.DefHoriColList : values;
        }

        #region 傳回各種輸入欄位 html 字串, 其他程式會用到
        /// <summary>依欄位設定產生核取欄位的 HTML。</summary>
        /// <param name="dto">用於產生核取欄位的欄位設定。</param>
        public static string XiCheck(XiCheckDto dto)
        {
            //prop ??= new PropCheckDto();
            //if (label == "")
            //    label = "&nbsp;";   //add space, or position will wrong

            //set default 
            dto.Value = _Str.EmptyToValue(dto.Value, "1");

            //get attr
            var attr = GetInputAttr(dto.Fid, dto.Edit, false, dto.InputAttr);
            if (dto.IsCheck)
                attr += " checked data-init=1";
            if (_Str.NotEmpty(dto.FnOnChange))
                attr += $" data-onclick='{dto.FnOnChange}'";

            //ext class
            if (string.IsNullOrEmpty(dto.Label))
                dto.ClsBox += " x-no-label";

            //get html (span for checkbox checked sign)
            //value attr will disappear, use data-value instead for 存入DB, 不使用 data-init(意義不同) !!
            var css = GetCssClass("xi-check", dto.ClsBox, dto.Width);
            var html = $@"
<label class='{css}'>
    <input{attr} type='checkbox' data-type='{InputTypeEstr.Check}' data-value='{dto.Value}'>{dto.Label}
    <span class='xi-cspan'></span>
</label>";

            //add title
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto, true);
            return html;
        }
        //old args: string fid, string label, int maxLen, string clsBox
        /// <summary>依欄位設定產生附文字輸入的核取欄位的 HTML。</summary>
        /// <param name="dto">用於產生附文字輸入的核取欄位的欄位設定。</param>
        public static string XiCheckText(XiCheckTextDto dto)
        {
            return $@"
<div class='x-hbox'>
    {XiCheck(dto)}
    {XiText(new() { Fid = dto.Fid + "Desc", MaxLen = dto.TextMaxLen, ClsBox = dto.TextClsBox})}
</div>
";
        }

        /// <summary>依欄位設定產生日期輸入欄位的 HTML。</summary>
        /// <param name="dto">用於產生日期輸入欄位的欄位設定。</param>
        public static string XiDate(XiDateDto dto)
        {
            var html = GetDateHtml(dto.Fid, dto.Value, InputTypeEstr.Date, dto.Required,
                dto.Edit, dto.InputTip, dto.InputAttr, dto.ClsBox);
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto);
            return html;

            /* 
            //使用 bootstrap-datepicker-mobile 無法寫入初始值, 先不開啟此功能 !!
            if (_Device.IsMobile())
            {
                html = @"
<input type='text' class='date-picker form-control' id='{0}' name='{0}' value='{1}' placeholder=""{2}""
    data-date-format='{5}' data-date='{1}' />
<span id='{3}' class='{4}'></span>
";

            }
            else
            {

            html = @"
<div class='input-group date datepicker' data-date-format='{5}'>
    <input type='text' id='{0}' name='{0}' value='{1}' class='form-control' placeholder=""{2}"">
    <div class='input-group-addon'>
        <i class='fa fa-calendar' aria-hidden='true'></i>
    </div>
</div>
<span id='{3}' class='{4}'></span>
";
            //}
            //暫解
            if (value.Length > 10)
                value = value.Substring(0, 10).TrimEnd();

            //把日期轉換成為所需要的格式
            html = String.Format(html, fid, value, placeHolder, fid + _WebFun.Error, _WebFun.ErrorLabelClass, _Locale.DateFormatFront);
            return new HtmlString(html);
            */
        }
        /// <summary>依欄位設定產生小數輸入欄位的 HTML。</summary>
        /// <param name="dto">用於產生小數輸入欄位的欄位設定。</param>
        public static string XiDec(XiDecDto dto)
        {
            //attr, both digits/number should be type=number for validate(digits not work !!)
            var attr = GetInputAttr(dto.Fid, dto.Edit, dto.Required, dto.InputAttr) +
                $" type='number' data-type='{InputTypeEstr.Decimal}' data-init='{dto.Value}'" +
                GetEventAttr("onchange", dto.FnOnChange, dto.EventArgs) +
                GetEventAttr("onblur", dto.FnOnBlur, dto.EventArgs) +
                //GetRequired(dto.Required) +
                GetPlaceHolder(dto.InputTip);
            //attr += " digits='true'";   //for digital only, decimal remark !!

            if (dto.Min > 0)
                attr += " min='" + dto.Min + "'";
            if (dto.Max > 0)
                attr += " max='" + dto.Max + "'";

            //html
            var css = GetCssClass("form-control xi-box", dto.ClsBox, dto.Width);
            var html = $"<input{attr} class='{css}'>";

            //add title
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto);
            return html;
        }
        /// <summary>依欄位設定產生日期與時間輸入欄位的 HTML。</summary>
        /// <param name="dto">用於產生日期與時間輸入欄位的欄位設定。</param>
        public static string XiDt(XiDtDto dto)
        {
            //fids:0(date),1(hour),2(minute)
            string date = "", hour = "", min = "";
            if (_Str.NotEmpty(dto.Value))
            {
                var dt = _Date.CsToDt(dto.Value)!.Value;
                date = dt.Date.ToString();
                hour = dt.Hour.ToString();
                min = dt.Minute.ToString();
            }

            var html = string.Format(@"
<div data-fid='{0}' data-type='{6}' class='xi-box {1}' {2}>
    {3}
    {4}
    <span>:</span>
    {5}
</div>",
dto.Fid, dto.ClsBox, dto.InputAttr,
GetDateHtml("", date, "", dto.Required, dto.Edit, dto.InputTip),
GetSelectHtml("", hour, "", _Date.GetHourList(), false, dto.Edit, false, clsBox: "xi-dt-hour", fnOnChange: dto.FnOnChange, eventArgs: dto.EventArgs),
GetSelectHtml("", min, "", _Date.GetMinuteList(dto.MinuteStep), false, dto.Edit, false, clsBox: "xi-dt-min", fnOnChange: dto.FnOnChange, eventArgs: dto.EventArgs),
InputTypeEstr.DateTime);

            if (_Str.NotEmpty(dto.Title))
            {
                dto.Cols ??= "2,5";
                html = InputAddLayout(html, dto.Required, dto);
            }
            return html;
        }
        /// <summary>依欄位設定產生檔案上傳欄位的 HTML。</summary>
        /// <param name="dto">用於產生檔案上傳欄位的欄位設定。</param>
        public static string XiFile(XiFileDto dto)
        {
            /*
            if (_Str.IsEmpty(dto.FnOnViewFile))
                dto.FnOnViewFile = $"_me.onViewFile(\"{dto.Table}\", \"{dto.Fid}\", this)";
            dto.FnOnViewFile = GetLinkFn(dto.FnOnViewFile);
            */

            //attr, add data-table for onViewFile()
            var attr = GetInputAttr(dto.Fid, dto.Edit, dto.Required, dto.InputAttr);

            if (dto.MaxSize <= 0)
                dto.MaxSize = _Fun.Config.UploadFileMax;

            //fileType to file Ext list
            var exts = _File.TypeToExts(dto.FileType, dto.FileTypeExts);
            var dataEdit = GetDataEdit(dto.Edit);

            //if container is label, inside element onclick will trigger when click inside !!
            //hidden input text for validate msg placement
            //data-max/exts for checking so put in input file, others for input hide !!
            //button open/delete will be handled by status, but link(view) is on.
            var html = $@"
<div class='form-control xi-box xi-box-file {dto.ClsBox}'>
    <input type='file' data-max='{dto.MaxSize}' data-exts='{exts}' data-onchange='_iFile.onChangeFile' class='d-none'>
    <input{attr} data-type='{InputTypeEstr.File}' type='hidden' class='xd-valid'>

    <button type='button' class='btn btn-link' data-onclick='_iFile.onOpenFile' {dataEdit}>
        <i class='ico-open'></i>
    </button>
    <button type='button' class='btn btn-link' data-onclick='_iFile.onDeleteFile' {dataEdit}>
        <i class='ico-delete'></i>
    </button>
    <a href='#' class='btn btn-link' data-onclick='_me.fnViewFileA' data-args='{dto.Table},{dto.Fid}'>{dto.Value}</a>
</div>";

            //add label if need
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto);
            return html;
        }
        /// <summary>依欄位設定產生隱藏輸入欄位的 HTML。</summary>
        /// <param name="dto">用於產生隱藏輸入欄位的欄位設定。</param>
        public static string XiHide(XiHideDto dto)
        {
            var attr = GetInputAttr(dto.Fid, "", false, dto.InputAttr);
            //if (_Str.NotEmpty(dto.ClsBox))
            //    attr += $" class='{dto.ClsBox}'";

            var html = $"<input{attr} data-type='{InputTypeEstr.Text}' type='hidden' data-init='{dto.Value}' value='{dto.Value}'>";
            return html;
        }
        /// <summary>產生供維護表單使用的隱藏主鍵欄位。</summary>
        public static string XiHideId()
        {
            var attr = GetInputAttr("Id");
            var html = $"<input{attr} data-type='{InputTypeEstr.Text}' type='hidden'>";
            return html;
        }
        /// <summary>依欄位設定產生HTML 編輯欄位的 HTML。</summary>
        /// <param name="dto">用於產生HTML 編輯欄位的欄位設定。</param>
        public static string XiHtml(XiHtmlDto dto)
        {
            var attr = GetInputAttr(dto.Fid, dto.Edit, dto.Required, dto.InputAttr) +
                $" data-init='{dto.Value}'" +
                GetPlaceHolder(dto.InputTip) +
                //GetRequired(dto.Required) +
                GetMaxLength(dto.MaxLen);

            //summernote will add div below textarea, so add div outside for validate msg
            var css = GetCssClass("form-control xd-valid", dto.ClsBox, dto.Width);
            var html = $@"
<div class='xi-box'>
    <textarea{attr} data-type='{InputTypeEstr.Html}' class='{css}'></textarea>
</div>";
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto);
            return html;
        }
        /// <summary>依欄位設定產生整數輸入欄位的 HTML。</summary>
        /// <param name="dto">用於產生整數輸入欄位的欄位設定。</param>
        public static string XiInt(XiIntDto dto)
        {
            //attr, both digits/number should be type=number for validate(digits not work !!)
            var attr = GetInputAttr(dto.Fid, dto.Edit, dto.Required, dto.InputAttr) +
                $" type='number' data-type='{InputTypeEstr.Integer}' data-init='{dto.Value}' value='{dto.Value}'" +
            //GetRequired(dto.Required) +
            GetEventAttr("onchange", dto.FnOnChange, dto.EventArgs) +
            GetEventAttr("onblur", dto.FnOnBlur, dto.EventArgs) +
            GetPlaceHolder(dto.InputTip);
            attr += " digits='true'";   //for digital only, decimal remark !!

            if (dto.Min > 0)
                attr += " min='" + dto.Min + "'";
            if (dto.Max > 0)
                attr += " max='" + dto.Max + "'";

            //html
            var css = GetCssClass("form-control xi-box", dto.ClsBox, dto.Width);
            var html = $"<input{attr} class='{css}'>";

            //add title
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto);
            return html;
        }
        /// <summary>依欄位設定產生連結欄位的 HTML。</summary>
        /// <param name="dto">用於產生連結欄位的欄位設定。</param>
        public static string XiLink(XiLinkDto dto)
        {
            //add class xi-unsave for not save Db !!
            var attr = GetInputAttr(dto.Fid, "", false, dto.InputAttr) +
                $" data-type='{InputTypeEstr.Link}' data-onclick='_me.fnViewFileA' data-args='{dto.Table},{dto.Fid}'";

            var css = GetCssClass("xi-unsave", dto.ClsBox, dto.Width);
            var html = $"<a href='#' {attr} class='{css}'>{dto.Value}</a>";

            //add title if need
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, false, dto);
            return html;
        }
        /// <summary>依欄位設定產生單選選項群組的 HTML。</summary>
        /// <param name="dto">用於產生單選選項群組的欄位設定。</param>
        public static string XiRadio(XiRadioDto dto)
        {
            if (dto.Rows == null || dto.Rows.Count == 0)
            {
                dto.Rows = [
                    new IdStrDto(){ Id = "1", Str = "" },
                    //new IdStrDto(){ Id = "1", Str = "Radio1" },
                    //new IdStrDto(){ Id = "2", Str = "Radio2" },
                ];
            }

            //box & ext class
            //var boxClass = "xi-box"; 
            if (dto.IsHori)
                dto.ClsBox += " x-inline";
            //if (extClass != "")
            //    extClass = " " + extClass;

            //default input this
            //prop.FnOnChange = GetFnOnChange("onclick", prop, "this");

            //one radio (span for radio sign)
            var tplItem = @"
<label class='xi-check'>
	<input type='radio'{0}>{1}
	<span class='xi-rspan'></span>
</label>
";
            var list = "";
            for (var i = 0; i < dto.Rows.Count; i++)
            {
                //change empty to nbsp, or radio will be wrong !!
                var row = dto.Rows[i];
                //if (row.Str == "")
                //    row.Str = "&nbsp;";

                //get attr, value attr will disappear, use data-value instead !!
                var attr = GetInputAttr(dto.Fid, dto.Edit, false, dto.InputAttr) +
                    $" name='{dto.Fid}' data-value='{row.Id}' data-type='{InputTypeEstr.Radio}'" +
                    (_Str.IsEmpty(dto.FnOnChange) ? "" : $" data-onclick='{dto.FnOnChange}'") +
                    (row.Id == dto.Value ? " checked" : "");
                list += string.Format(tplItem, attr, row.Str);
            }

            //get html, todo: 加上 data-init
            var html = $"<div class='xi-box {dto.ClsBox}'>{list}</div>";

            //add title outside
            //consider this field could in datatable(no title) !!
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto, true);
            return html;
        }

        //單個radio button
        /// <summary>以指定欄位名稱、值與標籤產生單一單選項目。</summary>
        /// <param name="fid">要處理的欄位識別值</param>
        /// <param name="value">用於初始化欄位或選項的值</param>
        /// <param name="label">畫面顯示的標籤文字</param>
        public static string XiRadio0(string fid, string value, string label)
        {
            var attr = GetInputAttr(fid) +
                $" name='{fid}' data-value='{value}' data-type='{InputTypeEstr.Radio}'";

            //one radio (span for radio sign)
            return $@"
<label class='xi-check'>
	<input type='radio' {attr}>{label}
	<span class='xi-rspan'></span>
</label>
";
        }

        /// <summary>依欄位設定產生附文字輸入的單選欄位的 HTML。</summary>
        /// <param name="dto">用於產生附文字輸入的單選欄位的欄位設定。</param>
        public static string XiRadioText(XiRadioTextDto dto)
        {
            return $@"
<div class='x-hbox'>
    {XiRadio(dto)}
    {XiText(new() { Fid = dto.Fid + "Desc", MaxLen = dto.TextMaxLen, ClsBox = dto.TextClsBox })}
</div>
";
        }

        /// <summary>依欄位設定產生唯讀顯示欄位的 HTML。</summary>
        /// <param name="dto">用於產生唯讀顯示欄位的欄位設定。</param>
        public static string XiRead(XiReadDto dto)
        {
            var attr = GetInputAttr(dto.Fid, "", false, dto.InputAttr);
            if (_Str.NotEmpty(dto.Format))
                attr += $" data-format='{dto.Format}'";

            //xiRead 無條件加上 x-inline
            //xi-read2 表示 edit style
            var css = "x-inline" + (dto.Border ? " xi-read2" : " xi-read");
            if (dto.Width > 0)
                css += $" x-w{dto.Width}";
            if (dto.ClsBox != "")
                css += " " + dto.ClsBox;
            //add class xi-unsave for not save DB, _form.js toJson() will filter out it !!
            if (!dto.SaveDb)
                css += " xi-unsave";
            var html = $"<label{attr} data-type='{InputTypeEstr.Read}' data-init='{dto.Value}' class='form-control {css}'>{dto.Value}</label>";

            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, false, dto);
            return html;
        }
        /// <summary>依欄位設定產生下拉選擇欄位的 HTML。</summary>
        /// <param name="dto">用於產生下拉選擇欄位的欄位設定。</param>
        public static string XiSelect(XiSelectDto dto)
        {
            var html = GetSelectHtml(dto.Fid, dto.Value, InputTypeEstr.Select, dto.Rows!,
                dto.Required, dto.Edit, dto.AddEmpty,
                dto.InputTip, dto.InputAttr, dto.ClsBox, dto.FnOnChange, dto.EventArgs);

            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto);
            return html;
        }

        //可以在裡面右側加上 find icon
        /// <summary>依欄位設定產生單行文字欄位的 HTML。</summary>
        /// <param name="dto">用於產生單行文字欄位的欄位設定。</param>
        public static string XiText(XiTextDto dto)
        {
            //base attr: fid,name,readonly,ext attr
            var type = dto.IsPwd ? "password" : "text";
            var attr = GetInputAttr(dto.Fid, dto.Edit, dto.Required, dto.InputAttr) +
                $" type='{type}' data-init='{dto.Value}' value='{dto.Value}'" +
                GetEventAttr("onchange", dto.FnOnChange, dto.EventArgs) +
                GetEventAttr("onblur", dto.FnOnBlur, dto.EventArgs) +
                GetPlaceHolder(dto.InputTip) +
                GetMaxLength(dto.MaxLen) +
                GetPattern(dto.Pattern);


            //get input html, xi-box for 控制 validate error 位置
            //加上 find icon if need
            string css;
            string html;
            if (_Str.IsEmpty(dto.FnOnFind))
            {
                css = GetCssClass("form-control xi-box", dto.ClsBox, dto.Width);
                html = $"<input{attr} data-type='{InputTypeEstr.Text}' class='{css}'>";
            }
            else
            {
                css = GetCssClass("position-relative xi-box", dto.ClsBox, dto.Width);
                html = $"<input{attr} data-type='{InputTypeEstr.Text}' class='form-control'>";

                //裡面使用bootstrap 5 css class, 放 data-edit 受編輯狀態空制
                html = $@"
<div class='{css}'>
    {html}
    <button type='button' data-onclick='{dto.FnOnFind}' data-edit class='btn position-absolute top-50 end-0 translate-middle-y me-1'>
        <i class='ico-find'></i>
    </button>
</div>
";
            }

            //add title,required,tip,cols for single form
            //consider this field could in datatable(no title) !!
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto);
            return html;
        }
        /// <summary>依欄位設定產生多行文字欄位的 HTML。</summary>
        /// <param name="dto">用於產生多行文字欄位的欄位設定。</param>
        public static string XiTextarea(XiTextareaDto dto)
        {
            //attr
            var attr = GetInputAttr(dto.Fid, dto.Edit, dto.Required, dto.InputAttr) +
                $" data-init='{dto.Value}' value='{dto.Value}' rows='{dto.RowsCount}'" +
                GetEventAttr("onchange", dto.FnOnChange, dto.EventArgs) +
                GetEventAttr("onblur", dto.FnOnBlur, dto.EventArgs) +
                GetPlaceHolder(dto.InputTip) +
                GetMaxLength(dto.MaxLen);

            //html
            var css = GetCssClass("form-control xi-box", dto.ClsBox, dto.Width);
            var html = $"<textarea{attr} data-type='{InputTypeEstr.Textarea}' class='{css}'>{dto.Value}</textarea>";
            if (_Str.NotEmpty(dto.Title))
                html = InputAddLayout(html, dto.Required, dto);
            return html;
        }
        /// <summary>產生表單群組標題，可加上圖示。</summary>
        /// <param name="title">圖表資料集的顯示名稱</param>
        /// <param name="icon">是否附加群組圖示</param>
        public static string XgGroup(string title, bool icon)
        {
            //var text = _Str.Repeat(10, "· • ●");
            var line = _Str.Repeat(10, "· • · • ");
            var iconHtml = icon 
                ? "<i class='ico open'></i>" 
                : "";
            return $@"
<div class='x-group'>
    <span class='x-group-title' data-onclick='_Group.toggle'>{title}
        {iconHtml}
    </span>
    <div class='x-group-line'>{line}
    </div>
</div>
";
        }
        #endregion
    }//class
}
