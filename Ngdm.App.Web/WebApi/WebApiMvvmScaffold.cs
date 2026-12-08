using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Ngdm.App.Business.MvvmScaffold;
using Ngdm.App.Core.WebApi;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Extend;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.ModelBinding;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiMvvmScaffoldController : NeoWebApiController
    {
        ServiceMvvmScaffold _serviceMvvmScaffold = null;
        public WebApiMvvmScaffoldController() : base()
        {
            _serviceMvvmScaffold = new ServiceMvvmScaffold(CurrentUser);
        }

        //[HttpGet]
        //public DataSourceResult MvvmItems_Read([ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, string entitieName)
        //{
        //    List<VMMvvmItem> lstItem = new List<VMMvvmItem>();
        //    if (!string.IsNullOrEmpty(entitieName))
        //    {
        //        lstItem = _serviceMvvmScaffold.MvvmScaffold_List(entitieName);
        //    }
        //    return lstItem.ToDataSourceResult(request);
        //}


        [HttpGet]
        public async Task<DataSourceResult> MvvmItems_ListReadKendo([ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, string entitieName = "")
        {
            if (string.IsNullOrEmpty(entitieName))
            {
                return null;
            }
            //string data = "";
            List<object> lstItem = await _serviceMvvmScaffold.GetListItem(entitieName);
            return lstItem.ToDataSourceResult(request);
        }


        //[HttpGet]
        //public async Task<string> MvvmItems_ListRead(string entityName = "")
        //{
        //    if (string.IsNullOrEmpty(entityName))
        //    {
        //        return "";
        //    }
        //    string data = "";
        //    List<object> lstItem = await _serviceMvvmScaffold.GetListItem(entityName);
        //    data = JsonConvert.SerializeObject(lstItem);
        //    return data;
        //}
        [HttpPost]
        public IHttpActionResult MvvmItems_Save(JObject item)
        {
            try
            {
                dynamic itemObject = JsonConvert.DeserializeObject(item.ToString());
                string entityName = itemObject.entityName;
                var model = itemObject.viewModel;
                string idField = itemObject.idField;
                string idValue = itemObject.idValue;
                model = _serviceMvvmScaffold.Save(entityName, model, idField, idValue.GetIntValue());
                return Ok(new { success = true, item = model });
            }
            catch (System.Exception ex)
            {
                ex.HandleException(CurrentUser.UserLogin);
                return Ok(new { success = false, errorMessage = ex.Message });
            }
        }
        [HttpGet]
        public async Task<List<object>> MvvmItem_DropDown_Read(string tableName = "")
        {
            List<object> lstItem = null;
            if (string.IsNullOrEmpty(tableName))
            {
                return lstItem;
            }
            //string data = "";
            lstItem = await _serviceMvvmScaffold.GetListItem(tableName);
            //data = JsonConvert.SerializeObject(lstItem);
            return lstItem;
        }

    }
}
