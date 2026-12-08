using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Distinctions;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Distinction.Controllers
{
    public class DistinctionController : NeoController
    {
        private ServiceDistinctions _serviceDistinctions = null;

        public DistinctionController()
        {
            _serviceDistinctions = new ServiceDistinctions(CurrentUser);
        }

        public ActionResult List(EnumListMode listMode = EnumListMode.ListDistinctionTalent, decimal? itemId = null)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            ViewBag.CurrentItemId = itemId;
            SetNavigationContext(listMode, itemId);
            return PartialView("List");
        }

        public ActionResult Distinction_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceDistinctions.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Distinction_Save([DataSourceRequest] DataSourceRequest dsRequest, VMDistinction item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceDistinctions.Save(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Distinction_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMDistinction item)
        {
            _serviceDistinctions.Delete(item.DIST_ID);
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [HttpPost]
        public ActionResult SetRang(decimal id, string operation)
        {
            try
            {
                EnumListRowUpDown rangOperation;
                if (Enum.TryParse(operation.ToUpper(), out rangOperation))
                {
                    bool result = _serviceDistinctions.SetRang(id, rangOperation);
                    return Json(new { success = result }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        error = "Invalid operation"
                    });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}