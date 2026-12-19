using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Services;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Constants;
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

namespace Ngdm.App.Web.Areas.Compta.Controllers
{
    public class FactureCommissionController : NeoController
    {
        private ServiceFactureCommission _serviceFactureCommission = null;
        public FactureCommissionController()
        {
            _serviceFactureCommission = new ServiceFactureCommission(CurrentUser);
        }

        public JsonResult Facture_SaveComment(decimal idFact, string comment)
        {
            try
            {
                _serviceFactureCommission.SaveComment(idFact, comment);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                string errorDetails = ex.HandleException();
                return Json(new { success = false, error = errorDetails });
            }

        }
        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Compteur
        /// </summary>
        /// <returns></returns>
        public ActionResult ListFactureCommission(EnumListMode listMode = EnumListMode.ListFactureCommissionEcheance)
        {
            SetNavigationContext(listMode);

            return PartialView("ListFactureCommission");
        }

        public ActionResult FactureCommission_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMFacture_Commission> list = _serviceFactureCommission.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult FactureCommission_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMFacture_Commission> list = _serviceFactureCommission.Liste(critere);
            return GetJsonResult(list);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureCommission_BeforeDestroy(VMFacture_Commission item)
        {
            List<VMDataRule> rules = _serviceFactureCommission.ControleSuppression(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Create_FactureCommission(VMEcheance item)
        {
            VMModelStateError result = _serviceFactureCommission.ControleCreate_FactureCommission(item);
            if (!result.IsValid)
            {
                ModelState.AddModelError(result.FieldName, result.FieldError);
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
            else
            {
                VMFacture_Commission vm = _serviceFactureCommission.Create_FactureCommission(item);
                return Json(new { success = true, factureItem = vm });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureCommission_SaisieForcage(VMFacture_Commission item)
        {
            List<VMDataRule> rules = _serviceFactureCommission.ControleSaisieAvecForcage(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureCommission_Save(VMFacture_Commission item)
        {

            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceFactureCommission.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceFactureCommission.SaveFactureCommission(item);
                    return Json(new { success = true, itemId = item.FACO_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureCommission_Destroy(VMFacture_Commission item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceFactureCommission.Delete(item);
                return Json(new { success = true, itemId = item.FACO_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureCommission_Reprise(decimal? idEcheance)
        {
            if (idEcheance != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceFactureCommission.ControleReprise(idEcheance);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    VMFacture_Commission item = _serviceFactureCommission.Reprise(idEcheance);
                    return Json(new { success = true, factureItem = item });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
            /*
             Private Sub cmdReprise_Click()
    If CInt(Left(frmAffaire.Id, 4)) >= CLng(Right(STI_DATE_REPRISE, 4)) Then
        lblMessage.Caption = "Impossible de reprendre une facture sur une affaire créée aprés le " & STI_DATE_REPRISE
    Else
        Call InitialiseFeuille(False, True)
        MonAction = Reprise
        RecupInfoEcheance
        GestionEcran (True)
        txtNume.Locked = False
        txtNume.BackColor = STI_COULEUR_DEFAULT
        txtDateImpression.Locked = False
        txtDateImpression.BackColor = STI_COULEUR_DEFAULT
        cmdDateFact.Enabled = True
    End If
End Sub
             */

        }
        /// <summary>Vérifications affichées avant la 1re impression (numérotation) de la facture</summary>
        [HttpGet]
        public ActionResult FactureCommission_Controles(decimal id)
        {
            VMControleFactureResultat resultat = new Ngdm.App.Business.Comptabilite.ServiceControleFacture(CurrentUser).ControlerFactureCommission(id);
            return Json(new { success = true, data = resultat }, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult FactureCommission_PreImpremer(VMFacture_Commission viewModel)
        {
            viewModel = _serviceFactureCommission.FactureCommission_PreImpremer(viewModel);
            if (viewModel != null)
            {
                return Json(new { success = true, data = viewModel });
            }
            else
            {
            //    Dictionary<string, dynamic> dictErrors = new Dictionary<string, dynamic>();
            //    dictErrors.Add("Société du contractant", new { errors = "La société spécifiée pour l'identifiant de l'affaire n'existe pas." });
                return Json(new { success = false, errors = "Msg de test : Facture_Commission est null" });
            }
        }
    }
}