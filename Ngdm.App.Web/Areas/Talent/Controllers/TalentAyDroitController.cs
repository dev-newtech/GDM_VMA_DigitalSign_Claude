using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentAyDroitController : NeoController
    {
        private ServiceTalentHerite _serviceTalentHerite = null;

        public TalentAyDroitController()
        {
            _serviceTalentHerite = new ServiceTalentHerite(CurrentUser);
        }

        public ActionResult List(decimal ? idTalent, EnumListMode ListMode = EnumListMode.ListTalentAyDroit)
        {
            SetNavigationContext(ListMode);
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            ViewBag.CurrentTalentId = idTalent;
            return View("List");
        }

        public ActionResult TalentAyDroit_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idTalent)
        {
            var list = _serviceTalentHerite.Liste(EnumListMode.ListTalentAyDroit, idTalent);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentAyDroit_Save([DataSourceRequest] DataSourceRequest dsRequest, VMHerite item)
        {
            #region ModelStateClear
            ModelState.Remove("Ayant_droit.AYAN_DATE_CREA");
            ModelState.Remove("Ayant_droit.AYAN_DATE_MODI");
            ModelState.Remove("Ayant_droit.AYAN_SUPP_EFFE");

            ModelState.Remove("Ayant_droit.CIVI_CODE");
            ModelState.Remove("Ayant_droit.NATI_CODE");
            ModelState.Remove("Ayant_droit.AYAN_NOM");
            ModelState.Remove("Ayant_droit.AYAN_MOT_CLE");

            ModelState.Remove("Ayant_droit.AYAN_DROIT_ADRE_CORR.PAYS_CODE");
            ModelState.Remove("Ayant_droit.AYAN_DROIT_ADRE_CORR.ADRE_ADR1");
            ModelState.Remove("Ayant_droit.AYAN_DROIT_ADRE_CORR.ADRE_CP");
            ModelState.Remove("Ayant_droit.AYAN_DROIT_ADRE_CORR.ADRE_VILL");
            ModelState.Remove("Ayant_droit.AYAN_DROIT_ADRE_FISC.PAYS_CODE");
            ModelState.Remove("Ayant_droit.AYAN_DROIT_ADRE_FISC.ADRE_ADR1");
            ModelState.Remove("Ayant_droit.AYAN_DROIT_ADRE_FISC.ADRE_CP");
            ModelState.Remove("Ayant_droit.AYAN_DROIT_ADRE_FISC.ADRE_VILL");

            #endregion
            if (item != null && ModelState.IsValid)
            {
                item = _serviceTalentHerite.Save(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentAyDroit_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMHerite item)
        {
            #region ModelStateClear
            ModelState.Remove("Ayant_droit.AYAN_DATE_CREA");
            ModelState.Remove("Ayant_droit.AYAN_DATE_MODI");
            ModelState.Remove("Ayant_droit.AYAN_SUPP_EFFE");
            #endregion
            _serviceTalentHerite.Delete(item.HERI_ID);
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
    }
}