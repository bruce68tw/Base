using BaseApi.Services;
using Base.Enums;
using Base.Models;
using Base.Services;
using BaseWeb.Models;
using Ganss.Xss;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

/// <summary>
/// 1.remove cache function
/// 2.add read/write multiple table fun
/// </summary>
namespace BaseWeb.Services
{
    /// <summary>
    /// 依 EditDto 驗證並異動 _rows、_childs 主從資料；自動交易僅在 AutoTrans 且有子表時啟用。
    /// </summary>
    public class CrudEditSvc : CrudEditGetSvc
    {
        //constant
        //front end input json fields:
        //private const string Rows = "_rows";        //multiple rows
        //private const string Deletes = "_deletes";  //delete key string list
        //private const string Childs = "_childs";    //child json list

        private const string FkeyFid = "_fkeyfid";  //foreign key fid, 欄位內容如果是數字表示必須參考上一層key值
        private const string IsNew = "_IsNew";      //是否new row, 後端產生用於判斷, 前端不再傳入

        //master edit
        private int _saveRows = 0;  //changed(new/edit) rows count
        private string _key = "";   //for new/update
        private bool _isUniqueKeyError = false;   //是否發生唯一鍵重複錯誤
        private bool _isNewMain = false;   //主檔是否新增        
        private DateTime _now;      //now time

        //new key json, format: t + levelStr = json, 
        //ex: t02 = { fxx = key1, fxx = key2}, xx is row index(base 1 !!)
        private JObject _newKeyJson = [];

		/// <summary>
		/// 設定異動服務的作業名稱與連線字串。
		/// </summary>
		/// <param name="ctrl">對應作業的控制器名稱</param>
		/// <param name="dbStr">資料庫連線字串</param>
		public CrudEditSvc(string ctrl, string dbStr = "")
            : base(ctrl, dbStr)
        {
            _ctrl = ctrl;
            _dbStr = dbStr;
        }

        //set _now
        private void SetNow()
        {
            _now = DateTime.Now;
        }

        /// <summary>
        /// 取得此次儲存或刪除流程設定的時間；流程開始前為預設值。
        /// </summary>
        public DateTime GetNow()
        {
            return _now;
        }

        /*
        //get key value of row
        public string GetKey(EditDto edit, JObject row)
        {
            return row[edit.PkeyFid].ToString();
        }
        */

        private int GetEditChildLen(EditDto edit)
        {
            return (edit.Childs == null) ? 0 : edit.Childs.Length;
        }

        /// <summary>
        /// get json rows
        /// </summary>
        /// <param name="json">input row</param>
        /// <returns>JArray</returns>
        private JArray? GetJsonRows(JObject json)
        {
            if (json[_Fun.FidRows] == null) return null;
            var rows = json[_Fun.FidRows] as JArray;
            return (rows!.Count == 0)
                ? null : rows;
        }

        /// <summary>
        /// get child rows from upJson
        /// </summary>
        /// <param name="upJson">input row</param>
        /// <param name="childIdx">child index</param>
        /// <returns>JArray</returns>
        private JArray? GetChildRows(JObject upJson, int childIdx)
        {
            return _Json.GetChildRows(upJson, childIdx);
            /*
            var child = GetChildJson(upJson, childIdx);
            return (child == null || child[Rows] == null)
                ? null
                : child[Rows] as JArray;
            */
        }

        /// <summary>
        /// get child json from upJson
        /// </summary>
        /// <param name="upJson"></param>
        /// <param name="childIdx"></param>
        /// <returns></returns>
        private JObject? GetChildJson(JObject upJson, int childIdx)
        {
            return _Json.GetChildJson(upJson, childIdx);
            /*
            if (upJson == null || upJson[Childs] == null)
                return null;

            //JArray childs = upJson[Childs] as JArray;
            return (upJson[Childs].Count() <= childIdx
                    || _Json.IsEmpty(upJson[Childs][childIdx] as JObject))
                ? null
                : upJson[Childs][childIdx] as JObject;
            */
        }

        /// <summary>
        /// 取得目前流程的主表鍵。
        /// </summary>
        public string GetMainKey()
        {
            return _key;
        }

        /// <summary>
        /// for Pkey/Fkey, 讀取欄位的資料序號, 新增資料時, Key欄位會存入上一層的資料序號(base 1 前端傳入), 在後端寫入
        /// 如果欄位內容不為數字則表示為正常key值(傳回0)
        /// </summary>
        /// <param name="row"></param>
        /// <param name="kid">key field id</param>
        /// <returns>-1(error/not found), 0(正常key值), n(new key)</returns>
        private int GetNewRowUpNo(JObject row, string kid)
        {
            return _Object.IsEmpty(row[kid])
                ? -1 : _Num.KeyToUpRowNo(row[kid]!.ToString());

            /*
            if () return -1;
            if (!Int32.TryParse(row[kid]!.ToString(), out int num)) return 0;
            return num > 0 ? 0 : num * (-1);
            */

            /*
            return _Object.IsEmpty(row[kid]) ? -1 :
                !IsNewRow(row, kid) ? 0 :
                Int32.TryParse(row[kid]!.ToString(), out int num) ? num : 
                0;
            */
        }

        /*
        /// <summary>
        /// check is new key or not by kid
        /// </summary>
        /// <param name="row"></param>
        /// <param name="kid"></param>
        /// <returns></returns>
        private bool IsNewKey(JObject row, string kid)
        {
            return GetNewRowUpNo(row, kid) < 0;
        }
        */

        /// <summary>
        /// check is new row or not by IsNew field
        /// 主key小於0表示新增(前端傳入)、_IsNew欄位="1"(後端加上)
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        private bool IsNewRow(JObject row, string kid)
        {
            return (row[IsNew] != null && row[IsNew]!.ToString() == "1") ? true :
				_Var.IsEmpty(row[kid]) ? true :
				!Int32.TryParse(row[kid]!.ToString(), out int num) ? false :
                (num < 0);
        }

        /// <summary>
        /// 檢查是否存在任何欄位(不含特殊欄位和主鍵欄位)
        /// </summary>
        /// <param name="row"></param>
        /// <param name="kid">主鍵欄位</param>
        /// <returns></returns>
        private bool HasInputField(JObject? row, string kid)
        {
            if (row == null) return false;

            foreach (var field in row)
            {
                //skip under line field
                var fid = field.Key;
                if (fid != kid && !IsSpecEditFid(fid))
                    return true;
            }

            //case of none
            return false;
        }

        //is special fid or not
        private bool IsSpecEditFid(string fid)
        {
            return (fid[..1] == "_");
        }

        /// <summary>
        /// insert one row
        /// </summary>
        /// <param name="editDto"></param>
        /// <param name="inputRow"></param>
        /// <param name="db"></param>
        /// <returns>error msg if any</returns>
        private async Task<bool> InsertRowA(EditDto editDto, JObject inputRow, Db db)
        {
            if (editDto.Items == null || editDto.Items.Length == 0) return true;

            #region insert row if need
            var error = "";            
            ResetArg();     //reset sqlArgs first

            //set default value
            editDto.Items
                .Where(a => a.Value != null)
                .ToList()
                .ForEach(a =>
                {
                    inputRow[a.Fid] = a.Value!.ToString();
                });

            //prepare sql
            var fids = "";
            var values = "";
            var userId = _Fun.UserId();   //get userId from child class
            foreach (var field in inputRow)
            {
                //skip under line field
                var fid = field.Key;
                if (IsSpecEditFid(fid)) continue;

                //if no fid then log error !!
                if (editDto._FidNo![fid] == null)
                {
                    error = $"CrudEdit.cs InsertRow() field not existed({editDto.Table}.{fid})";
                    goto lab_error;
                }

                //skip not created field
                var itemNo = Convert.ToInt32(editDto._FidNo[fid]);
                var eitemDto = editDto.Items[itemNo];
                if (eitemDto.Read || !eitemDto.Create) continue;

                //get value and check EmptyToNulls
                var value = GetInputValue(editDto, eitemDto, inputRow, fid);

                //add keys & values
                fids += fid + ",";
                values += "@" + fid + ",";
                AddArg(fid, value!);
            }

            //return false if no fields
            if (fids == "")
            {
                error = "CrudEdit.cs InsertRow() fields are empty.";
                goto lab_error;
            }

            //set creator, created if need
            //var setCol4 = "";
            var col4Len = (editDto.Col4 == null) ? 0 : editDto.Col4.Length;
            if (col4Len > 0)
            {
                var hasUser = _Str.NotEmpty(editDto.Col4![0]);
                var hasDate = col4Len > 1 && _Str.NotEmpty(editDto.Col4![1]);
                var fldUser = editDto.Col4[0];
                var fldDate = hasDate ? editDto.Col4[1] : "";
                if (hasUser && hasDate)
                {
                    var now = _Date.ToDbStr(_now);
                    RowSetFid(inputRow, fldUser!, userId);  //寫入inputRow, 外部程式可使用!!
                    RowSetFid(inputRow, fldDate!, now);
                    fids += fldUser + "," + fldDate + ",";
                    values += $"'{userId}','{now}',";
                }
                else if (hasUser)
                {
                    RowSetFid(inputRow, fldUser!, userId);
                    fids += fldUser + ",";
                    values += $"'{userId}',";
                }
                else
                {
                    var now = _Date.ToDbStr(_now);
                    RowSetFid(inputRow, fldDate!, now);
                    fids += fldDate + ",";
                    values += $"'{now}',";
                }
            }

            //insert db
            var sql = $"Insert Into {editDto.Table} ({fids[0..^1]}) Values ({values[0..^1]})";
            var result = await db.ExecSqlA(sql, _sqlArgs!);
            if(result <= 0)
            {
                if (result == -2)
                    _isUniqueKeyError = true;
                //not log error here, Db.cs already log it.
                //error = "CrudEdit.cs InsertRow() failed, insert no row.(" + sql + ")";
                goto lab_error;
            }
            #endregion

            //case of ok
            _saveRows++;
            return true;

        lab_error:
            if (_Str.NotEmpty(error)) await _Log.ErrorRootA(error);
            return false;
                
        }

        private void RowSetFid(JObject row, string fid, object value)
        {
            if (_Json.IsFidEmpty(row, fid))
            {
                row[fid] = value.ToString();
            }
        }

        //update one row
        //return error msg if any
        private async Task<bool> UpdateRowA(bool isLevel0, EditDto editDto, JObject inputRow, Db db)
        {
            //skip if empty
            if (_Json.IsEmpty(inputRow)) return true;

            /* not read db, just update
            #region get existed db row
            //var edit = _edit;
            var rowKey = inputRow[edit.PkeyFid].ToString();
            var sql = GetSql(edit, rowKey);
            var dbRow = db.GetRow(sql, _sqlArgs);
            if (dbRow == null)
            {
                _Log.Error("CrudEdit.cs UpdateRow() found no row: " + sql + db.GetArgsText(_sqlArgs));
                return false;
            }
            #endregion
            */

            #region update this row
            //reset sql arguments first
            ResetArg();

            //get updated sql, compare db/input row
            var sql = "";
            var rowKey = isLevel0 ? GetMainKey() : inputRow[editDto.PkeyFid]!.ToString();
            foreach (var field in inputRow)
            {
                //if no fid then log error !!
                var fid = field.Key;
                if (IsSpecEditFid(fid))
                    continue;

                if (editDto._FidNo![fid] == null)
                {
                    await _Log.ErrorRootA($"CrudEdit.cs UpdateRowA() field not existed({editDto.Table}.{fid})");
                    return false;
                }

                //key is not updated
                if (fid == editDto.PkeyFid)
                    continue;

                //skip un-update fid
                var fidNo = Convert.ToInt32(editDto._FidNo[fid]);
                var eitemDto = editDto.Items[fidNo];
                if (eitemDto.Read || !eitemDto.Update)
                    continue;

                /* old code
                if (!edit.Items[fidNo].Update
                    //|| inputRow[fid] == null
                    //|| inputRow[fid].ToString() == dbRow[fid].ToString()
                    )
                    continue;
                */

                //set empty date to null, or will be 1900/1/1 !!
                //object value = (inputRow[key].ToString() == "" && (type == EnumDataType.Datetime || type == EnumDataType.Date))
                //object? value = (inputRow[fid]!.ToString() == "" && editDto.EmptyToNulls.Contains(fid))
                //    ? null : inputRow[fid]!.ToString();
                var value = GetInputValue(editDto, eitemDto, inputRow, fid);
                //add into sql
                sql += fid + "=@" + fid + ",";
                AddArg(fid, value);
            }

            //set sql, emtpy sql means no column is changed !!
            if (sql == "")
                return true;

            //set reviser, revised
            var col4Len = (editDto.Col4 == null) ? 0 : editDto.Col4.Length;
            var setCol4 = "";
            if (col4Len > 2)
            {
                var hasUser = _Str.NotEmpty(editDto.Col4![2]);
                var hasDate = col4Len > 3 && _Str.NotEmpty(editDto.Col4[3]);
                var fldUser = editDto.Col4[2];
                var fldDate = hasDate ? editDto.Col4[3] : "";
                setCol4 = (hasUser && hasDate) ? $",{fldUser}='{_Fun.UserId()}',{fldDate}='{_Date.ToDbStr(_now)}'" :
                    hasUser ? $",{fldUser}='{_Fun.UserId()}'" :
                    hasDate ? $",{fldDate}='{_Date.ToDbStr(_now)}'" : "";
            }

            //update db
            sql = $"Update {editDto.Table} Set {sql[0..^1] + setCol4} Where {GetWhereAndArg(editDto, rowKey)}";
            if (await db.ExecSqlA(sql, _sqlArgs!) == 0)
            {
                await _Log.ErrorRootA($"CrudEditSvc.cs UpateRowA() failed, update 0 row.({sql})");
                return false;
            }

            //case of ok
            _saveRows++;
            return true;
            #endregion
        }

        private object? GetInputValue(EditDto editDto, EitemDto eitemDto, JObject inputRow, string fid)
        {
            string value = inputRow[fid]!.ToString();
            return (value == "" && editDto.EmptyToNulls.Contains(fid)) ? null :
                eitemDto.IsHtml ? new HtmlSanitizer().Sanitize(value) :
                value;
        }

        /// <summary>
        /// set edit validate variables: _FidNo, _FidRequires
        /// </summary>
        /// <param name="editDto"></param>
        private void SetValidVar(EditDto editDto)
        {
            var items = editDto.Items;
            if (items == null || items.Length == 0) return;

            //_FidNo
            editDto._FidNo = [];
            var fidNo = editDto._FidNo;
            for (var i = 0; i < items.Length; i++)
                fidNo[items[i].Fid] = i;

            //_FidRequires
            editDto._FidRequires = editDto.Items
                .Where(a => a.Required == true)
                .Select(a => a.Fid)
                .ToList();
        }

        /// <summary>
        /// validate json (recursive)
        /// </summary>
        /// <param name="editLevel">for debug</param>
        /// <param name="editDto"></param>
        /// <param name="json"></param>
        /// <returns>error msg if any</returns>
        private string ValidJsonLoop(int editLevel, EditDto editDto, JObject json)
        {
            //if (json == null) return "";

            //validate this rows
            string error;
            JArray? rows = GetJsonRows(json);
            if (rows != null)
            {
                //prepare edit validate variables
                SetValidVar(editDto);

                //master-detail 類型時 master無異動時 rows[0]為null, 這裡必須使用var row, 不可用JObject row
                foreach(var row in rows)
                {
                    if (row == null) continue;
                    error = ValidRow(editDto, (row as JObject)!);
                    if (error != "") return error;
                }
            }

            //validate this
            error = ValidRow(editDto, json);
            if (error != "") return error;

            //validate childs (recursive)
            var childLen = GetEditChildLen(editDto);
            for(var i=0; i<childLen; i++)
            {
                var json2 = GetChildJson(json, i);
                if (json2 == null) continue;

                error = ValidJsonLoop(editLevel + 1, editDto.Childs![i], json2);
                if (error != "") return error;
            }            
            return "";  //case of ok
        }

        /// <summary>
        /// validate one  row
        /// </summary>
        /// <param name="editDto"></param>
        /// <param name="row"></param>
        /// <returns>error msg if any</returns>
        private string ValidRow(EditDto editDto, JObject row)
        {
            if (editDto.Items == null || editDto.Items.Length == 0) return "";
            if (_Json.IsEmptyNoSpec(row)) return "";

            #region check required & fid existed
            if (IsNewRow(row, editDto.PkeyFid))
            {
                //check required
                if (editDto._FidRequires != null)
                {
                    foreach (var fid in editDto._FidRequires)
                    {
                        if (_Object.IsEmpty(row[fid]))
                            return "field is required for insert.(" + editDto.Table + "." + fid + ")";
                    }
                }
            }
            else
            {
                //check required
                var  required = editDto._FidRequires != null;
                foreach (var item in row!)
                {
                    //底線欄位不檢查是否存在DB
                    var fid = item.Key;
                    if (IsSpecEditFid(fid)) continue;

                    //log error if fid not existed
                    if (editDto._FidNo![fid] == null)
                        return string.Format("input field is wrong ({0}.{1})", editDto.Table, fid);

                    //check required
                    if (required && _Object.IsEmpty(row[fid]) && editDto._FidRequires!.Contains(fid))
                        return "field is required for update.(" + editDto.Table + "." + fid + ")";
                }
            }
            #endregion

            #region field value validation by data type
            var typeName = "";
            try
            {
                foreach (var col in row!)
                {
                    var fid = col.Key;
                    if (IsSpecEditFid(fid)) continue;

                    var value = row[fid]!.ToString();
                    var itemNo = Convert.ToInt32(editDto._FidNo![fid]);
                    var item = editDto.Items[itemNo];
                    switch (item.CheckType)
                    {
                        //TODO: add others checkType
                        case CheckTypeEstr.None:
                            continue;
                        case CheckTypeEstr.Email:
                            typeName = "Email";
                            if (!_Valid.IsEmail(value))
                                return "not email: " + value;
                            break;
                        case CheckTypeEstr.Url:
                            typeName = "Url";
                            continue;
                        /*
                        case CheckTypeEstr.CreditCard:
                            typeName = "CreditCard";
                            continue;
                        case CheckTypeEstr.Digits:
                            typeName = "Digits";
                            if (!_Valid.IsDigits(value))
                            {
                                _Log.Error("not digits: " + value);
                                return false;
                            }
                            break;
                        case CheckTypeEstr.Number:
                            typeName = "Number";
                            if (!_Valid.IsNumber(value))
                            {
                                _Log.Error("not number: " + value);
                                return false;
                            }
                            break;
                        */
                        case CheckTypeEstr.Min:
                            typeName = "Min";
                            if (Convert.ToDecimal(value) > Convert.ToDecimal(item.CheckData))
                                return "min not match: " + value + ", " + item.CheckData;
                            break;
                        case CheckTypeEstr.Max:
                            typeName = "Max";
                            if (Convert.ToDecimal(value) < Convert.ToDecimal(item.CheckData))
                                return "max not match: " + value + ", " + item.CheckData;
                            break;
                        case CheckTypeEstr.Range:
                            typeName = "Range";
                            var values = item.CheckData.Split(',');
                            var value2 = Convert.ToDecimal(value);
                            if (value2 < Convert.ToDecimal(values[0]) || value2 > Convert.ToDecimal(values[1]))
                                return "range not match: " + value + ", " + values[0] + ", " + values[1];
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                return "CrudEdit.cs ValidRow() failed: CheckType=" + typeName + ", msg=" + ex.Message;
            }

            /*
            //check childs
            var childLen = GetChildLen(edit);
            for(var i=0; i<childLen; i++)
            {
                var edit2 = edit.Childs[i];
                if (!CheckRows(edit2, fidNo, null))
                    return false;
            }
            */

            //case of ok
            return "";
            #endregion
        }

        //is transaction or not
        private bool IsTrans(EditDto editDto)
        {
            var childLen = GetEditChildLen(editDto);
            return editDto.AutoTrans
                ? (childLen > 0)
                : false;
        }

        /// <summary>
        /// 將 _rows 首列標成新增後驗證與儲存；輸入必須包含首列，結果以 ResultDto 表示。
        /// </summary>
        /// <param name="json">要讀取或修改的 JSON 資料</param>
        /// <param name="editDto">主從表、主鍵及欄位的 CRUD 維護設定</param>
        public async Task<ResultDto> CreateA(JObject json, EditDto editDto)
        {
            //todo: 如果有草稿模式, 刪除草稿 if any

            _isNewMain = true;
            //_editDto = editDto;
            RowSetNew(_Json.GetRows0(json)!);
            return await SaveJsonA(json, editDto);
        }

        /// <summary>
        /// 以非空主鍵修改資料，必要時檢查既有列範圍，錯誤以 ResultDto 回傳。
        /// </summary>
        /// <param name="key">用來定位資料的鍵值</param>
        /// <param name="json">要讀取或修改的 JSON 資料</param>
        /// <param name="editDto">主從表、主鍵及欄位的 CRUD 維護設定</param>
        /// <param name="fun">要處理的 CRUD 操作類型</param>
        public async Task<ResultDto> UpdateA(string key, JObject json, EditDto editDto, CrudEnum fun = CrudEnum.Update)
        {
            //return error if empty key
            if (key == "")
                return _Model.GetError("CrudEdit.cs UpdateA() failed: key is empty.");

            //todo: 如果有草稿模式, 刪除草稿 if any

            //set instance variables
            _key = key;
            _isNewMain = false;
            //_editDto = editDto;

            //check for AuthType=Row if need
            if (_Fun.IsAuthRowAndLogin() && fun != CrudEnum.Create)
            {
                var data = await GetDbRowA(editDto, key);    //return data
                var brError = CheckAuthRow(data!, CrudEnum.Update);
                if (brError != "") return _Model.GetBrError(brError);
            }

            /*
            //add kid value into json if empty
            var rows = json[_Fun.FidRows] as JArray;
            if (rows.Count == 1 && rows[0][_editDto.PkeyFid] == null)
                rows[0][_editDto.PkeyFid] = key;
            */

            return await SaveJsonA(json, editDto);
        }

        /// <summary>
        /// 將 JSON 寫入使用者草稿檔；目前忽略寫檔布林結果並回傳空白結果物件。
        /// </summary>
        /// <param name="key">用來定位資料的鍵值</param>
        /// <param name="json">要讀取或修改的 JSON 資料</param>
        public async Task<ResultDto> DraftA(string key, JObject json)
        {
            var path = GetDraftPath(key);
            await _File.StrToFileA(json.ToString(), path);
            return new ResultDto();
        }

        /// <summary>
        /// save rows including delete rows, use transaction
        /// called by Create(), Update()
        /// </summary>
        /// <param name="inputJson">input json</param>
        /// <returns></returns>
        private async Task<ResultDto> SaveJsonA(JObject inputJson, EditDto editDto)
        {
            //check input & set fidNos same time
            var log = false;
            Db? db = null;
            string error;
            var trans = IsTrans(editDto);
            List<ErrorRowDto>? validErrors = null;
            var tranStarted = false;
            var committed = false;
            try
            {
                if (inputJson == null)
                {
                    log = true;
                    error = "input json is null";
                    goto lab_error;
                }

                //check main row
                //SetFidNo(_edit);
                error = ValidJsonLoop(0, editDto, inputJson);
                if (_Str.NotEmpty(error))
                {
                    log = true;
                    goto lab_error;
                }

                //validateion
                if (editDto.FnValidateA != null)
                {
                    validErrors = await editDto.FnValidateA(_isNewMain, inputJson);
                    if (_List.NotEmpty(validErrors))
                        goto lab_error;
                }

                //set new key if need
                //addFunName = false;
                error = (editDto.FnSetNewKeyJsonA == null)
                    ? await SetNewKeyJsonA(inputJson, editDto)
                    : await editDto.FnSetNewKeyJsonA(_isNewMain, this, inputJson, editDto);
                if (_Str.NotEmpty(error)) goto lab_error;

                //call FnWhenSaveA if need
                if (editDto.FnWhenSaveA != null)
                {
                    try
                    {
                        error = await editDto.FnWhenSaveA(_isNewMain, this, inputJson, _newKeyJson);
                        if (_Str.NotEmpty(error)) goto lab_error;
                    }
                    catch (Exception ex)
                    {
                        error = "Your FnWhenSaveA error: " + ex.Message;
                        goto lab_error;
                    }
                }

                //transaction if need
                db = GetDb();
                if (trans)
                {
                    if (!await db.BeginTranA()) return _Model.GetError();
                    tranStarted = true;
                }

                //set current time(_now)
                SetNow();

                //save db recursive
                if (!await SaveJsonLoopA("0", inputJson, editDto, db))
                    goto lab_error;

                //call AfterSave() if need
                log = true;
                if (editDto.FnAfterSaveA != null)
                {
                    try
                    {
                        error = await editDto.FnAfterSaveA(_isNewMain, this, db, _newKeyJson);
                        if (_Str.NotEmpty(error)) goto lab_error;
                    }
                    catch (Exception ex)
                    {
                        error = "Your FnAfterSaveA error: " + ex.Message;
                        goto lab_error;
                    }
                }

                //case of ok
                if (tranStarted)
                {
                    await db.CommitA();
                    committed = true;
                }

                return new ResultDto() { Value = _saveRows.ToString() };

            lab_error:
                if (log)
                    await _Log.ErrorRootA("CrudEditSvc.cs SaveJsonA() failed: " + error);
                //here!!
                return _List.NotEmpty(validErrors) ? _Model.GetValidError(validErrors!) :
                    _isUniqueKeyError ? _Model.GetBrError(_Fun.FidUniqueError) :
                    _Model.GetError();
            }
            catch (Exception)
            {
                _Log.Error("CrudEditSvc.SaveJsonA failed.");
                return _Model.GetError();
            }
            finally
            {
                await FinishSaveA(db, tranStarted && !committed);
            }
        }

		/// <summary>
		/// validate and save(recursive)
		/// </summary>
		/// <param name="levelStr">level concat string, ex:0,00,012</param>
		/// <param name="inputJson">JObject for level0, JArray for level1/2</param>
		/// <param name="editDto"></param>
		/// <param name="db"></param>
		/// <returns></returns>
		private async Task<bool> SaveJsonLoopA(string levelStr,
            JObject inputJson, EditDto editDto, Db db)
        {
            var levelLen = levelStr.Length;
            var isLevel0 = (levelLen == 1);

            #region delete first & get deleted list for child(if need)
            List<string>? deletes = (inputJson[_Fun.FidDeletes] == null)
                ? null : _Str.ToList(inputJson[_Fun.FidDeletes]!.ToString());

            if (deletes != null)
            {
                //deleted key, no special char !!
                if (isLevel0 && !_List.CheckKey(deletes)) return false;

                //刪除依 DTO 遞迴，無須前端附子表 JSON；先子孫、後本表。
                if (!await DeleteTreeByKeysA(editDto, deletes, db)) return false;
            }
            #endregion

            #region insert/update this rows
            var inputRows = (inputJson[_Fun.FidRows] == null)
                ? null : inputJson[_Fun.FidRows] as JArray;
            if (inputRows != null)
            {
                //var kid = (editDto.AutoIdLen == 0) ? "" : editDto.PkeyFid;  //AutoIdLen=0 則Id可傳入
				var kid = editDto.PkeyFid;  //AutoIdLen=0 則Id可傳入
				foreach (JToken token in inputRows)
                {
                    //使用JToken再轉型JObject則不會出現null error的情形 !!
                    var inputRow = token as JObject;
                    if (_Json.IsEmpty(inputRow)) continue;

                    //insert/update this, 如果允許前端傳入新key, 則不必檢查Id
                    if (!HasInputField(inputRow, kid)) continue;

                    //注意: 移除if括號時無法執行else區段!!
                    if (IsNewRow(inputRow!, kid))
                    {
                        if (!await InsertRowA(editDto, inputRow!, db)) return false;
                    }
                    else
                    {
                        if (!await UpdateRowA(isLevel0, editDto, inputRow!, db)) return false;
                    }
                }//for rows
            }//if
            #endregion

            #region insert/update childs(recursive)
            var childLen = GetEditChildLen(editDto);
            for (var i = 0; i < childLen; i++)
            {
                var childJson = GetChildJson(inputJson, i);
                if (childJson == null) continue;

                //recursive call
                if (!await SaveJsonLoopA(levelStr + i, childJson, editDto.Childs![i], db))
                    return false;
            }//for childs
            #endregion

            //case of ok
            return true;
        }

        /// <summary>
        /// 取得本次流程累積的新主鍵 JSON 對照。
        /// </summary>
        public JObject GetNewKeyJson()
        {
            return _newKeyJson;
        }

        //set row IsNew flag to true
        private void RowSetNew(JObject row)
        {
            row[IsNew] = "1"; //string
        }

        /// <summary>
        /// 產生並原地填入新增主從鍵及對照 JSON，錯誤回傳字串，成功為空字串。
        /// </summary>
        /// <param name="inputJson">要讀取或原地更新的 CRUD 輸入 JSON</param>
        /// <param name="editDto">主從表、主鍵及欄位的 CRUD 維護設定</param>
        public async Task<string> SetNewKeyJsonA(JObject inputJson, EditDto editDto)
        {
            return await SetNewKeyJsonLoopA("0", null, inputJson, editDto);
        }

        /// <summary>
        /// 遞迴產生主外鍵並更新輸入 JSON；暫存鍵對應從 1 起算的上層列號。
        /// </summary>
        /// <param name="levelStr">串接的層級路徑，例如 0、00、012。</param>
        /// <param name="upKeyJson">主表為 null，子層為上層新鍵對照。</param>
        /// <param name="inputJson">包含 _rows 與 _childs 的非空 JSON。</param>
        /// <param name="editDto"></param>
        /// <returns>error msg if any</returns>
        private async Task<string> SetNewKeyJsonLoopA(string levelStr, JObject? upKeyJson, JObject inputJson, EditDto editDto)
        {
            //if (inputJson == null) return "";

            var levelLen = levelStr.Length;
            var isLevel0 = (levelLen == 1);
            var isLevel1 = (levelLen == 2);

            #region insert/update this rows
            var error = "";
            var inputRows = (inputJson[_Fun.FidRows] == null)
                ? null : inputJson[_Fun.FidRows] as JArray;
            //var setKeyJson = false;  //flag
            JObject myKeyJson = [];  //new pkey for childs fkey
            if (inputRows != null)
            {
                var kid = editDto.PkeyFid;
                var canAddKey = (editDto.AutoIdLen == 0);   //表示可以自行傳入key
                var inputKid = canAddKey ? "" : kid;
                foreach (JToken token in inputRows)
                {
                    //inputRow0 could be null, save to var first, or will error
                    var inputRow = token as JObject;
                    if (_Json.IsEmpty(inputRow) || !HasInputField(inputRow, inputKid)) continue;

                    /*
                    //先調整
                    if (isLevel0)
                    {
                        if (_isNewMaster) RowSetNew(inputRow!);
                    }
                    */

                    //只處理new row
                    if (!IsNewRow(inputRow!, kid)) continue;

                    /*
                    //insert/update this
                    var pkeyNewUpNo = 0;    //上一層row no(base 1) for 設定pkey/fkey
                    if (isLevel0 && _isNewMaster)
                    {
                        //AutoIdLen=0表示不自動給號
                        inputRow![IsNew] = "1";     //前台不會寫入, 這裡手動加入
                        pkeyNewUpNo = autoIdZero ? 0 : 1;
                    }
                    else if (!autoIdZero)
                    {
                        //利用pkey來尋找新row對應的上層row位置(base 1), 傳回0表示非新rows, 以update處理
                        pkeyNewUpNo = GetNewRowUpNo(inputRow!, kid);
                        if (pkeyNewUpNo < 0)
                        {
                            //case of 前端沒有傳入key欄位
                            if (isLevel1)
                                pkeyNewUpNo = 1;    //表示新增, 位置為第一筆
                        }
                    }
                    */

                    //寫入主鍵&外部鍵欄位 for new row
                    RowSetNew(inputRow!);    //set new key flag, string
                    var pkeyNewNo = isLevel0 ? 1 : GetNewRowUpNo(inputRow!, kid);    //在寫入pkey前讀取

                    //get/set PKey value
                    var pkey = "";
                    var hasFkey = (editDto.FkeyFid != "");
                    if (canAddKey)
                    {
                        //直接從前端傳入
                        pkey = (string)inputRow![kid]!;
                    }
                    else
                    {
                        //外鍵空白表示1對1, 只能透過外鍵來設定主鍵
                        if (editDto.FnGetNewKeyA != null)
                            pkey = await editDto.FnGetNewKeyA();
                        else if (isLevel0 || (!isLevel0 && hasFkey))
                            pkey = editDto.UseTimeId 
                                ? _Str.NewTimeId() : _Str.NewId(editDto.AutoIdLen);   //非1對1情形
                        else if (!hasFkey)
                            pkey = _key;  //1對1情形, 直接用main key來設定pkey !!

                        inputRow![kid] = pkey;
                    }

                    //set _key, improtant !!
                    if (isLevel0)
                        _key = pkey;

                    #region set foreign key value for not level0
                    //如果沒有fkey, 則用pkey當fkey(通常用於1對1), 這時讀取上一層pkey
                    if (hasFkey)
                    {
                        var fKeyFid = editDto.FkeyFid;
                        if (isLevel1)
                            inputRow![fKeyFid] = _key;
                        else
                        {
                            var fkeyUpRowNo = GetNewRowUpNo(inputRow!, FkeyFid);   //from 系統欄位(_fkeyfid)                                                                               
                            inputRow![fKeyFid] = (fkeyUpRowNo == 0)
                                ? inputRow![FkeyFid]!.ToString()
                                : upKeyJson!["f" + fkeyUpRowNo];
                        }
                    }
                    #endregion

                    //set newKeyJson for child, pkeyNewUpNo is base 1 
                    myKeyJson["f" + pkeyNewNo] = pkey;
                    //setKeyJson = true;
                }//for rows
            }//if has rows
            #endregion

            //if (!setKeyJson && isLevel0 && !_isNewMaster)
            //    myKeyJson["f1"] = _key;

            #region get myKeyJson (new key json, recursive)
            var childLen = GetEditChildLen(editDto);
            for (var i = 0; i < childLen; i++)
            {
                var childJson = GetChildJson(inputJson, i);
                if (childJson == null) continue;

                //recursive call
                error = await SetNewKeyJsonLoopA(levelStr + i, myKeyJson, childJson, editDto.Childs![i]);
                if (_Str.NotEmpty(error)) return error;
            }
            #endregion

            //set instance variables & return
            _newKeyJson["t" + levelStr] = myKeyJson;
            return "";

        //lab_error:
        //    return "CrudEdit.cs SetNewKeyJson2() failed: " + error;
        }

        /// <summary>
        /// 依來源層級的新鍵對照取代子列暫存外鍵，原地修改 JSON，失敗回傳錯誤字串。
        /// </summary>
        /// <param name="inputJson">要讀取或原地更新的 CRUD 輸入 JSON</param>
        /// <param name="childIdx">子項目在子集合中的索引，從零開始</param>
        /// <param name="fid">要處理的欄位識別值</param>
        /// <param name="fromLevelStr">供查找新主鍵對照的來源層級字串</param>
        public string SetChildFkey(JObject inputJson, int childIdx, string fid, string fromLevelStr)
        {
            //get child rows
            var rows = GetChildRows(inputJson, childIdx);
            if (rows == null) return "";

            //get table json first by levelStr
            string error;
            var jsonFid = "t" + fromLevelStr;
            var json = (_newKeyJson[jsonFid] == null)
                ? null : (JObject)_newKeyJson[jsonFid]!;

            foreach (JToken token in rows)
            {
                var row = token as JObject;
                if (_Json.IsEmpty(row)) continue;

                //has row need set or not
                //var row = row0 as JObject;
                var keyIndex = GetNewRowUpNo(row!, fid);
                if (keyIndex > 0)
                {
                    if (json == null)
                    {
                        error = $"no _newKeyJson[{jsonFid}]";
                        goto labError;
                    }

                    row![fid] = json["f" + keyIndex]!.ToString();
                }
            }

            //case ok ok
            return "";

        labError:
            return "CrudEdit.cs SetRelatId() failed: " + error;
        }

        /// <summary>
        /// 檢查單筆資料範圍後刪除主從資料。
        /// </summary>
        /// <param name="key">用來定位資料的鍵值</param>
        /// <param name="editDto">主從表、主鍵及欄位的 CRUD 維護設定</param>
        public async Task<ResultDto> DeleteA(string key, EditDto editDto)
        {
            //check for AuthType=Row if need
            if (_Fun.IsAuthRowAndLogin())
            {
                var data = await GetDbRowA(editDto, key);    //return data
                var brError = CheckAuthRow(data!, CrudEnum.Delete);
                if (_Str.NotEmpty(brError))
                    return _Model.GetBrError(brError);
            }

            return await DeleteByKeysA([key], editDto);
        }

        /// <summary>
        /// 依鍵清單刪除主從資料；此入口不逐筆執行 DeleteA 的範圍檢查。
        /// </summary>
        /// <param name="keys">要比對或處理的資料鍵值清單</param>
        /// <param name="editDto">主從表、主鍵及欄位的 CRUD 維護設定</param>
        public async Task<ResultDto> DeleteByKeysA(List<string> keys, EditDto editDto)
        {
            if (!_List.CheckKey(keys)) return _Model.GetError();

            var db = GetDb();
            var tranStarted = false;
            var committed = false;
            try
            {
                if (IsTrans(editDto))
                {
                    if (!await db.BeginTranA()) return _Model.GetError();
                    tranStarted = true;
                }
                SetNow();
                if (!await DeleteTreeByKeysA(editDto, keys, db)) return _Model.GetError();
                if (tranStarted)
                {
                    await db.CommitA();
                    committed = true;
                }
                return new ResultDto();
            }
            catch (Exception)
            {
                _Log.Error("CrudEditSvc.DeleteByKeysA failed.");
                return _Model.GetError();
            }
            finally
            {
                await FinishSaveA(db, tranStarted && !committed);
            }
        }

        //交易由入口擁有；自動交易停用或外部 Db 的既有契約保持不變。
        private async Task FinishSaveA(Db? db, bool rollback)
        {
            if (db == null) return;
            try
            {
                if (rollback) await db.RollbackA();
            }
            catch (Exception)
            {
                _Log.Error("CrudEditSvc rollback failed.");
            }
            finally
            {
                try
                {
                    await _Db.CheckCloseDbA(db, !_dbByOut);
                    if (!_dbByOut) _db = null!;
                }
                catch (Exception)
                {
                    _Log.Error("CrudEditSvc close failed.");
                }
            }
        }

        private async Task<bool> DeleteTreeByKeysA(EditDto edit, List<string> keys, Db db)
        {
            if (keys.Count == 0) return true;
            foreach (var child in edit.Childs ?? [])
            {
                var childKeys = await GetKeysByUpKeysA(child, keys, db);
                //null 表示 SQL 失敗；沒有資料是空清單，兩者不可混淆。
                if (childKeys == null || !await DeleteTreeByKeysA(child, childKeys, db)) return false;
            }
            return await DeleteRowsByKeysA(edit, keys, db);
        }

        /// <summary>
        /// delete rows of one table, input pkey list
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="keys">can be multi pkey value(consider seperator)</param>
        /// <param name="db"></param>
        /// <returns>error msg if any</returns>
        private async Task<bool> DeleteRowsByKeysA(EditDto edit, List<string> keys, Db? db = null)
        {
            //check input
            if (keys.Count == 0) return true;

            //reset
            ResetArg();

            //delete rows
            var newDb = CheckOpenDb(ref db);
            var values = "";
            //=== case of single pkey ===
            //set sql args
            var kid = edit.PkeyFid;
            for (var i = 0; i < keys.Count; i++)
            {
                var fid = edit.PkeyFid + i;
                AddArg(fid, keys[i].ToString());
                values += "@" + fid + ",";
            }

            //update db
            var sql = string.Format(_Fun.DeleteRowsSql, edit.Table, kid, values[0..^1]);
            var count = await db!.ExecSqlA(sql, _sqlArgs!);
            var failed = count < 0 || db.GetConnection()?.State != System.Data.ConnectionState.Open || _Str.NotEmpty(db.GetError());
            await _Db.CheckCloseDbA(db, newDb);
            if (failed) return false;

            //零筆表示資料已不存在，仍可成功；SQL 錯誤不得累加或提交。
            _saveRows += count;
            return true;
        }

        private async Task<List<string>?> GetKeysByUpKeysA(EditDto edit, List<string> upKeys, Db db)
        {
            var keys = new List<string>();
            if (upKeys.Count == 0) return keys;
            var args = new List<object>();
            var names = new List<string>();
            for (var i = 0; i < upKeys.Count; i++)
            {
                var name = "UpId" + i;
                names.Add("@" + name);
                args.Add(name);
                args.Add(upKeys[i]);
            }
            //一對一未指定 FkeyFid 時，沿用讀取流程以主鍵對應上層鍵值。
            var fkey = _Str.IsEmpty(edit.FkeyFid) ? edit.PkeyFid : edit.FkeyFid;
            var sql = $"select {edit.PkeyFid} from {edit.Table} where {fkey} in ({string.Join(",", names)})";
            using var reader = await db.GetReaderA(sql, args);
            if (reader == null) return null;
            while (reader.Read())
                keys.Add(reader.GetValue(0).ToString()!);
            return keys;
        }

    }//class
}
