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
    public class FactureTalentController : NeoController
    {
        private ServiceFactureTalent _serviceFactureTalent = null;
        public FactureTalentController()
        {
            _serviceFactureTalent = new ServiceFactureTalent(CurrentUser);
        }


        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Compteur
        /// </summary>
        /// <returns></returns>
        public ActionResult ListFactureTalent(EnumListMode listMode = EnumListMode.ListFactureTalentEcheance)
        {
            SetNavigationContext(listMode);

            return PartialView("ListFactureTalent");
        }

        public ActionResult FactureTalent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMFacture_Remuneration> list = _serviceFactureTalent.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureTalent_BeforeDestroy(VMFacture_Remuneration item)
        {
            List<VMDataRule> rules = _serviceFactureTalent.ControleSuppression(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Create_FactureTalent(VMEcheance viewModelEcheance)
        {
            VMModelStateError result = _serviceFactureTalent.ControleCreate_FactureTalent(viewModelEcheance);
            if (!result.IsValid)
            {
                ModelState.AddModelError(result.FieldName, result.FieldError);
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
            else
            {
                VMFacture_Remuneration vm = _serviceFactureTalent.Create_FactureTalent(viewModelEcheance);
                return Json(new { success = true, factureItem = vm });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureTalent_SaisieForcage(VMFacture_Remuneration item)
        {
            List<VMDataRule> rules = _serviceFactureTalent.ControleSaisieAvecForcage(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureTalent_Save(VMFacture_Remuneration item)
        {

            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceFactureTalent.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceFactureTalent.SaveFactureTalent(item);
                    return Json(new { success = true, itemId = item.FARE_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }


        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Facture_SaveComment(decimal idFact, string comment)
        {
            try
            {
                _serviceFactureTalent.SaveComment(idFact, comment);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                string errorDetails = ex.HandleException();
                return Json(new { success = false, error = errorDetails });
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureTalent_Destroy(VMFacture_Remuneration item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceFactureTalent.Delete(item);
                return Json(new { success = true, itemId = item.FARE_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult FactureTalent_Reprise(decimal? idEcheance)
        {
            if (idEcheance != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceFactureTalent.ControleReprise(idEcheance);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    VMFacture_Remuneration item = _serviceFactureTalent.Reprise(idEcheance);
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

        public ActionResult Facture_Note_Droit_Auteur(VMFacture_Remuneration item)
        {
            if (item != null)
            {
                VMNoteDroitAuteur itemNoteDroitAuteur = _serviceFactureTalent.GetNoteDroitAuteur(item);

                return Json(itemNoteDroitAuteur, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }


        public ActionResult Facture_ChargeSociale()
        {
            VMChargeSocialeTaux vMChargeSocialeTaux = _serviceFactureTalent.GetChargeSocialeTaux();
            return Json(vMChargeSocialeTaux, JsonRequestBehavior.AllowGet);
        }

        /// <summary>Vérifications affichées avant la 1re impression (numérotation) de la facture</summary>
        [HttpGet]
        public ActionResult FactureTalent_Controles(decimal id)
        {
            VMControleFactureResultat resultat = new Ngdm.App.Business.Comptabilite.ServiceControleFacture(CurrentUser).ControlerFactureTalent(id);
            return Json(new { success = true, data = resultat }, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult FactureTalent_PreImpremer(VMFacture_Remuneration viewModel)
        {
            viewModel = _serviceFactureTalent.FactureTalent_PreImpremer(viewModel);
            if (viewModel != null)
            {
                return Json(new { success = true, data = viewModel });
            }
            else
            {
                Dictionary<string, dynamic> dictErrors = new Dictionary<string, dynamic>();
                dictErrors.Add("Société du contractant", new { errors = "La société spécifiée pour l'identifiant de l'affaire n'existe pas." });
                return Json(new { success = false, errors = dictErrors });
            }
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult UneFactureParNumeFact(string numeroFacture, string typeFacture)
        {
            decimal? IdFACTURE = _serviceFactureTalent.UneFactureParNumeFact(numeroFacture, typeFacture);
            return Json(new { success = true, IdFACTURE = IdFACTURE });
        }
    }
}