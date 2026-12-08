using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Plannings;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Planning.Controllers
{
    public class EngagementController : NeoController
    {
        private ServiceEngagement _serviceEngagement= null;

        public EngagementController()
        {
            _serviceEngagement = new ServiceEngagement(CurrentUser);
        }

        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Oeuvre.
        /// </summary>
        /// <returns></returns>
        public ActionResult List(EnumListMode listMode = EnumListMode.ListEngagementPlanning)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult EngagementDetail_Planning_Read([DataSourceRequest] DataSourceRequest request, decimal? idPlanning)
        {
            List<VMDetail_Planning> vmDetailsList = _serviceEngagement.List(idPlanning);
            return Json(vmDetailsList.ToDataSourceResult(request),JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EngagementDetail_Planning_Save([DataSourceRequest] DataSourceRequest dsRequest, VMDetail_Planning item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceEngagement.Save(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EngagementDetail_Planning_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMDetail_Planning item)
        {
            _serviceEngagement.Delete(item.DETP_ID);
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }

    }
}