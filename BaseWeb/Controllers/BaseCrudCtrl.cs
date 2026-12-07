using Base.Enums;
using Base.Services;
using BaseApi.Attributes;
using BaseApi.Controllers;
using BaseApi.Services;
using BaseWeb.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BaseWeb.Controllers
{
    [XgLogin]
    public abstract class BaseCrudCtrl : BaseCtrl
    {
        public abstract BaseEditSvc EditSvc();

        [XgProgAuth(CrudEnum.Create)]
        [HttpPost]
        public virtual async Task<JsonResult> Create(string json)
        {
            return Json(await EditSvc().CreateA(_Str.ToJson(json)!));
        }

        [XgProgAuth(CrudEnum.Update)]
        [HttpPost]
        public virtual async Task<JsonResult> Update(string key, string json)
        {
            return Json(await EditSvc().UpdateA(key, _Str.ToJson(json)!));
        }

        [XgProgAuth(CrudEnum.Delete)]
        [HttpPost]
        public async Task<JsonResult> Delete(string key)
        {
            return Json(await EditSvc().DeleteA(key));
        }

        [XgProgAuth(CrudEnum.Update)]
        [HttpPost]
        public async Task<ContentResult> GetUpdJson(string key)
        {
            return JsonToCnt(await EditSvc().GetUpdJsonA(key));
        }

        [XgProgAuth(CrudEnum.View)]
        [HttpPost]
        public async Task<ContentResult> GetViewJson(string key)
        {
            return JsonToCnt(await EditSvc().GetViewJsonA(key));
        }

        [XgProgAuth(CrudEnum.View)]
        public virtual FileResult? ViewFile(string table, string fid, string key, string ext)
        {
            if (string.IsNullOrEmpty(table)) table = Ctrl;

            var path = $"{_Fun.GetUploadPath(table)}{fid}_{key}.{ext}";
            return _HttpFile.ViewFile(path, $"{fid}.{ext}");
        }

    }//class
}
