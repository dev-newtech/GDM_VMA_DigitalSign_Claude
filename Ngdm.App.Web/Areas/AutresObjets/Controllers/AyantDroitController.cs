using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.AutresObjets;
using Ngdm.App.Business.Messages;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Ngdm.App.Web.Areas.AutresObjets.Controllers
{
    public class AyantDroitController : NeoController
    {
        private ServiceAyantDroit _serviceAyantDroit = null;

        public AyantDroitController()
        {
            _serviceAyantDroit = new ServiceAyantDroit(CurrentUser);

        }

        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Oeuvre
        /// </summary>
        /// <returns></returns>
        public ActionResult List(EnumListMode listMode = EnumListMode.ListAyantDroit)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult AyantDroit_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceAyantDroit.ListeGrille(critere, dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ShowAyantDroit(decimal id)
        {
            VMAyant_droit  vm  = _serviceAyantDroit.GetAyantDroit(id, true);
            vm.isEditable = false;
            return PartialView("EditorTemplates/Popup_AyantDroit", vm);
        }

        public ActionResult AyantDroit_CreateKeyWord(string nom, string pren, string civi_Code)
        {
            string motCle = "";
            string sexe = AyantDroit_GetCiviSexe(civi_Code);
            bool motValide = _serviceAyantDroit.CreationMotCleComptable(nom, pren, sexe, out motCle);
            return Json(new { motValide = motValide, motCle = motCle, erreur = motValide ? "" : NeoMessages.GetString("AyantDroit_AyantDroit_CreateKeyWord_MOT_CLE_ERROR") }, JsonRequestBehavior.AllowGet);
        }
        public string AyantDroit_GetCiviSexe(string civiCode)
        {
            string civiSexe = "";
            string civiSex = _serviceAyantDroit.GetCiviSexe(civiCode, out civiSexe);
            //  return Json(new { civiSexe = civiSexe }, JsonRequestBehavior.AllowGet);
            return civiSex;
        }

        [HttpPost]
        public JsonResult GetAyantDroit(decimal id, bool loadExtra)
        {
            VMAyant_droit vm = _serviceAyantDroit.GetAyantDroit(id, loadExtra);
            //  return Json(new { civiSexe = civiSexe }, JsonRequestBehavior.AllowGet);
            return Json(vm);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult AyantDroit_Save([DataSourceRequest]DataSourceRequest dsRequest
            , VMAyant_droit item)
        {
            //ModelState.AddModelError("CONT_ID", "Contractant interdit");
            #region ModelStateClear
            // The reason for current behavior is that the Grid build-in schema doesn't support complex models 
            //and the nested "Date" fields are not parsed. In current case I would suggest to flatter your model 
            //by creating new ViewModel and contain only the "id" of the "OtherClass" inside it. 
            // http://www.telerik.com/forums/the-value-%27-date(-62135578800000)-%27-is-not-valid-for
            ModelState.Remove("AYAN_DROIT_ADRE_CORR.ADRE_CONF_BOOL");
            ModelState.Remove("AYAN_DROIT_ADRE_FISC.ADRE_CONF_BOOL");
            ModelState.Remove("AYAN_DROIT_ADRE_CORR.ADRE_ID");
            ModelState.Remove("AYAN_DROIT_ADRE_FISC.ADRE_ID");
            ModelState.Remove("AYAN_DROIT_ADRE_CORR.ADRE_CREA");
            ModelState.Remove("AYAN_DROIT_ADRE_FISC.ADRE_CREA");
            ModelState.Remove("AYAN_DROIT_ADRE_CORR.ADRE_MODI");
            ModelState.Remove("AYAN_DROIT_ADRE_FISC.ADRE_MODI");
            //YTR 17/01/2019 : Ticket 699
            //ModelState.Remove("AYAN_DROIT_ADRE_CORR.ADRE_NOTE_DATE");
            //ModelState.Remove("AYAN_DROIT_ADRE_FISC.ADRE_NOTE_DATE");
            ModelState.Remove("AYAN_DROI_HIST_LIST");

            #endregion

            if (item != null && ModelState.IsValid)
            {
                item = _serviceAyantDroit.Save(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }

        public string AyantDroit_HistoriqueTva(decimal idAD)
        {
            //16 = ok
            var lst = _serviceAyantDroit.GetHistoriqueTVA(CurrentUser.UserSocieteLoginCode, idAD);
            decimal? montAnnee1 = lst?.FirstOrDefault(h => h.TVAA_ANNE == DateTime.Now.Year)?.TVAA_MONT;
            decimal? montAnnee2 = lst?.FirstOrDefault(h => h.TVAA_ANNE == DateTime.Now.Year - 1)?.TVAA_MONT;
            object result = new { listData = lst, montAnneeM = montAnnee1, montAnneeN = montAnnee2 };
            var json = new JavaScriptSerializer().Serialize(result);
            return json;
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult AyantDroit_Destroy([DataSourceRequest]DataSourceRequest dsRequest, VMAyant_droit item)
        {
            ModelState.Remove("AYAN_DROIT_ADRE_FISC.ADRE_CREA");
            ModelState.Remove("AYAN_DROIT_ADRE_CORR.ADRE_CREA");
            ModelState.Remove("AYAN_DROIT_ADRE_FISC.ADRE_MODI");
            ModelState.Remove("AYAN_DROIT_ADRE_CORR.ADRE_MODI");
            if (item != null && ModelState.IsValid)
            {
                _serviceAyantDroit.DeleteAyantDroit(item.AYAN_ID);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));

        }

    }
}