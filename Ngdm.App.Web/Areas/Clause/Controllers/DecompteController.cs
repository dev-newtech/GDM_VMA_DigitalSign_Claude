using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Clauses;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Clause.Controllers
{
    public class DecompteController : NeoController
    {
        private ServiceDecompte _serviceDecompte = null;
        private ServiceEcheance _serviceEcheance = null;
        public DecompteController()
        {
            _serviceDecompte = new ServiceDecompte(CurrentUser);
        }

        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Compteur
        /// </summary>
        /// <returns></returns>
        public ActionResult List(EnumListMode listMode = EnumListMode.ListDecompteClause)
        {
            SetNavigationContext(listMode);
            return PartialView("Details");
        }

        public ActionResult Decompte_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMDecompte> list = _serviceDecompte.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Decompte_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMDecompte> list = _serviceDecompte.Liste(critere);
            return GetJsonResult(list);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Decompte_Save(VMDecompte item)
        {

            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceDecompte.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceDecompte.SaveDecompte(item);
                    return Json(new { success = true, itemId = item.DECO_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Decompte_BeforeDestroy(VMDecompte item)
        {
            List<VMDataRule> rules = _serviceDecompte.ControleSuppression(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Decompte_Destroy(VMDecompte item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceDecompte.Delete(item);
                return Json(new { success = true, itemId = item.CMPT_RANG });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

        public ActionResult GetCalculRemunerationBruteTalent(VMDecompte item)
        {
            if (item != null)
            {
                VMCalculRemuTalent vmCalculRemuTalent = _serviceDecompte.CalculRemunerationBruteTalent(item);
                return Json(new { success = true, dataItem = vmCalculRemuTalent }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, dataItem = new VMCalculRemuTalent() });
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Decompte_SaisieForcage(VMDecompte item)
        {
            List<VMDataRule> rules = _serviceDecompte.ControleSaisieAvecForcage(item);
            return Json(rules);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CreateEcheanceFromDecompte(VMDecompte itemDecompte)
        {
            VMDataRule dataRule = new VMDataRule();
            VMEcheance itemEcheance = _serviceDecompte.CreateEcheanceFromDecompte(itemDecompte, ref dataRule);
            return Json(new { data = itemEcheance, dataRule = dataRule });
        }
        public JsonResult SuppressionLogique(VMDecompte itemDecompte)
        {
            VMDataRule dataRule = new VMDataRule();
            VMDecompte itemSupp = _serviceDecompte.SuppressionLogique(itemDecompte, ref dataRule);
            return Json(new { data = itemSupp, dataRule = dataRule });
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AnnulerEcheanceFromDecompte(VMDecompte itemDecompte)
        {
            VMDataRule dataRule = new VMDataRule();
            VMDecompte itemAAnnuler = _serviceDecompte.ContrepasserEcheance(itemDecompte, ref dataRule);
            return Json(new { data = itemAAnnuler, dataRule = dataRule });
        }
    }
}