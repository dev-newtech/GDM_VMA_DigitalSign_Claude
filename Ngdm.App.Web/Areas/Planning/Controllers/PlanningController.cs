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
    public class PlanningController : NeoController
    {
        private ServicePlanning _servicePlanning = null;

        public PlanningController()
        {
            _servicePlanning = new ServicePlanning(CurrentUser);
        }

        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Oeuvre
        /// </summary>
        /// <returns></returns>
        public ActionResult List(EnumListMode listMode = EnumListMode.ListPlanningTalent, decimal? itemId = null)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            SetNavigationContext(listMode, itemId);
            return PartialView("List");
        }

        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }

        public ActionResult Planning_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMPlanning> list = _servicePlanning.ListePlanning(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Planning_Save([DataSourceRequest] DataSourceRequest dsRequest, VMPlanning item)
        {
            #region ModelStateClear
            ModelState.Remove("PLAN_DATE_CREA");
            ModelState.Remove("PLAN_DATE_MODI");
            ModelState.Remove("PLAN_SUPP_EFFE");
            #endregion
            if (item != null && ModelState.IsValid)
            {
                item = _servicePlanning.Save(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Planning_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMPlanning item)
        {
            _servicePlanning.Delete(item.PLAN_ID);
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Planning_Purge(DateTime datePurge)
        {
            bool result = _servicePlanning.PurgePlanning(datePurge);
            return Json(new { success = result });
        }

    }
}