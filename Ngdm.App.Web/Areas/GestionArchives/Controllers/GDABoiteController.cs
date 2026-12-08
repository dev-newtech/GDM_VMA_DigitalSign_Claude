using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Business.GDA;
using Ngdm.App.Web.ErrorHandler;

namespace Ngdm.App.Web.Areas.GestionArchives.Controllers
{
    public class GDABoiteController : NeoController
    {
        private ServiceGDABoite _serviceGDABoite = null;

        public ActionResult Index()
        {
            return View();

        }
        public GDABoiteController()
        {
            _serviceGDABoite = new ServiceGDABoite(CurrentUser);
        }


        public ActionResult List(EnumListMode listMode = EnumListMode.ListGDABoite)
        {
            SetNavigationContext(listMode);
            if (listMode == EnumListMode.ListGDABoiteMandat)
                return PartialView("ListMandat");
            else
                return PartialView("List");
        }

        public ActionResult GDABoite_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            DataSourceResult result;

            if (critere.callingPage == "TabGDABoiteMandat")
            {
                List<VMBoite_Mandat> list = _serviceGDABoite.Liste<VMBoite_Mandat>(critere);
                result = list.ToDataSourceResult(dsRequest);
            }
            else
            {
                List<VMBoite> list = _serviceGDABoite.Liste<VMBoite>(critere);
                result = list.ToDataSourceResult(dsRequest);
            }
            return GetJsonResult(result);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GDABoite_Save(VMBoite item)
        {
            item.SOCI_CODE = CurrentSociete.SOCI_CODE;
            if (item != null && ModelState.IsValid)
            {
                item = _serviceGDABoite.SaveBoite(item);
                return Json(new { success = true, itemId = item.BOIT_CODE });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GDABoite_Destroy(VMBoite item)
        {

            if (item != null && ModelState.IsValid)
            {
                item = _serviceGDABoite.Delete(item);
                return Json(new { success = true, itemId = item.BOIT_CODE });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
    }
}