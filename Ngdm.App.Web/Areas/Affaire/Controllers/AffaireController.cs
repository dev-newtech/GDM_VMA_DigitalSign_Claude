using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Plannings;
using Ngdm.App.Business.TabRef;

using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Affaire.Controllers
{
    public class AffaireController : NeoController
    {
        private ServiceAffaire _serviceAffaire = null;

        public AffaireController()
        {
            _serviceAffaire = new ServiceAffaire(CurrentUser);
        }

        // GET: Affaire/Affaire
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListAffaire)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            //List<VMAffaire> list = _serviceAffaire.Liste(critere,);
            //DataSourceResult result = list.ToDataSourceResult(dsRequest);
            ////return Json(result, JsonRequestBehavior.AllowGet);
            //return GetJsonResult(result);

            //YTR
            // Tri et filtres de colonne traduisibles en SQL (cas normal) : pagination par SQL Server.
            // Sinon : ancien fonctionnement, chargement complet puis tri/filtre en mémoire.
            AffaireRequeteSql requeteSql;
            bool paginationSql = dsRequest.PageSize > 0 && AffaireRequeteSql.TryCreer(dsRequest, out requeteSql);
            if (!paginationSql)
            {
                List<VMAffaire> list = _serviceAffaire.Liste(critere, dsRequest);
                // ResultatComplet : comme ToDataSourceResult, mais accepte « commence par » sur l'ID (recherche rapide)
                DataSourceResult result = RequeteGrilleSql.ResultatComplet(list, dsRequest);
                //return Json(result, JsonRequestBehavior.AllowGet);
                return GetJsonResult(result);
            }
            else
            {
                critere.CriterePage = dsRequest.Page;
                critere.CriterePageSize = dsRequest.PageSize;

                List<VMAffaire> list = _serviceAffaire.Liste(critere, dsRequest);
                DataSourceResult result = new DataSourceResult()
                {
                    Data = list, // Process data (paging and sorting applied)
                    Total = critere.CritereTotalPage // Total number of records
                };

                //return Json(result, JsonRequestBehavior.AllowGet);
                return GetJsonResult(result);
            }
        }
        public ActionResult Affaire_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMAffaire> list = _serviceAffaire.Liste(critere, dsRequest);
            return GetJsonResult(list);
        }

        public ActionResult AffaireView()
        {
            VMAffaire vm = _serviceAffaire.GetAffaire(0);
            return PartialView("Detail", vm);
        }
        //  [HttpGet, ValidateInput(false)]
        public ActionResult AffaireData(decimal id)
        {
            VMAffaire vm = _serviceAffaire.GetAffaire(id, loadExtraData: true);
            return Json(vm, JsonRequestBehavior.AllowGet);
        }
        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affaire_SaisieForcage(VMAffaire item)
        {
            List<VMDataRule> rules = _serviceAffaire.ControleSaisieAvecForcage(item);
            return Json(rules);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affaire_Save(VMAffaire item)
        {
            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceAffaire.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceAffaire.Affaire_Save(item);
                    return Json(new { success = true, itemId = item.AFFA_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult AffaireEtat(VMAffaire affaire)
        {
            string affaireEtat = _serviceAffaire.AffaireEtat(affaire);
            return Json(affaireEtat);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult SetSecteurActivite(VMAffaire affaire)
        {
            affaire = _serviceAffaire.SetSecteurActivite(affaire);
            return Json(affaire);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult SetMetierCode(VMAffaire affaire)
        {
            affaire = _serviceAffaire.SetMetierCode(affaire);
            return Json(affaire);
        }
        public ActionResult AffaireHistorique_Contractant_Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idAffaire)
        {
            var list = _serviceAffaire.Historique_Contractant_Affaire(idAffaire);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AffaireHistorique_Agent_Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idAffaire)
        {
            var list = _serviceAffaire.Historique_Agent_Affaire(idAffaire);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Delete(decimal idAffaire)
        {
            _serviceAffaire.Delete(idAffaire);
            return Json(JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affaire_Valider(VMAffaire viewModel)
        {
            VMDataRule dataRule = new VMDataRule();
            viewModel = _serviceAffaire.Affaire_Valider(viewModel, ref dataRule);
            return Json(new { viewModel = viewModel, dataRule = dataRule });
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affaire_Terminer(VMAffaire viewModel)
        {
            VMDataRule dataRule = new VMDataRule();
            viewModel = _serviceAffaire.Affaire_Terminer(viewModel, ref dataRule);
            return Json(new { viewModel = viewModel, dataRule = dataRule });
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affaire_TransfertWeb(VMAffaire viewModel)
        {
            VMDataRule dataRule = new VMDataRule();
            viewModel = _serviceAffaire.Affaire_TransfertWeb(viewModel);
            return Json(viewModel);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affaire_TransfertWeb_Confirm(VMAffaire viewModel)
        {
            VMDataRule dataRule = _serviceAffaire.Affaire_TransfertWeb_Confirm(viewModel);
            return Json(dataRule);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult SetDateContrat(decimal idAffaire)
        {
            DateTime? dt = _serviceAffaire.SetDateContrat(idAffaire);
            return Json(new { result = dt });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult SetDateSortieOeuvre(decimal idOeuvre)
        {
            DateTime? dt = _serviceAffaire.SetDateSortieOeuvre(idOeuvre);
            return Json(new { result = dt });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult GetLstAffairePhysicOrMoral(string metier, decimal? idTalent, decimal? idOeuvre)
        {
            List<VMAffaire> lstAffaire = null;
            if (metier == "STE")
            {
                lstAffaire = _serviceAffaire.GetLstAffaireM(idTalent, idOeuvre);
            }
            else
            { lstAffaire = _serviceAffaire.GetLstAffaireP(idTalent, idOeuvre); }
            return Json(new { result = lstAffaire });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affaire_BeforeDestroy(decimal idAffaire)
        {
            List<VMDataRule> rules = _serviceAffaire.ControleSuppressionAffaire(idAffaire);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affaire_Destroy(decimal idAffaire)
        {
            try
            {
                _serviceAffaire.DeleteAffaire(idAffaire);
                return Json(new { success = true, itemId = idAffaire });
            }
            catch (Exception ex)
            {
                string errorDetails = ex.HandleException(userLogin: CurrentUser.UserLogin);
                return Json(new { success = false, message = errorDetails });
            }
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveValidationAffaire(VMAffaire viewModel)
        {
            try
            {
                if (viewModel != null)
                {
                    VMAffaire vmAffaire = _serviceAffaire.SaveValidationAffaire(viewModel);
                    return Json(new { success = true, vm = vmAffaire });
                }
                else
                {
                    return Json(new { success = false, message = "Erreur lors de la validation de l'affaire !" });
                }
            }
            catch (Exception ex)
            {
                string errorDetails = ex.HandleException(userLogin: CurrentUser.UserLogin);
                return Json(new { success = false, message = errorDetails });
            }
        }
        
    }

}