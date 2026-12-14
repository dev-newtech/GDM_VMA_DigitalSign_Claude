using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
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

namespace Ngdm.App.Web.Areas.Oeuvre.Controllers
{
    public class OeuvreController : NeoController
    {
        private ServiceOeuvre _serviceOeuvre = null;

        public OeuvreController()
        {
            _serviceOeuvre = new ServiceOeuvre(CurrentUser);
        }

        // GET: Oeuvre/Oeuvre
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Oeuvre
        /// </summary>
        /// <returns></returns>
        public ActionResult List(EnumListMode listMode = EnumListMode.ListOeuvre)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            List<VMCategorie_Oeuvre> listCateg = RefDataUI.GetList<VMCategorie_Oeuvre>();
            // Ajouter les catégories spéciales Toutes et Supprimées
            listCateg = _serviceOeuvre.AddSpecialCategories(listCateg, listMode);
            ViewBag.ListCategoriesOeuvre = new SelectList(listCateg, "CATE_OEUV_CODE", "CATE_OEUV_LIBE");
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }
        public ActionResult Oeuvre_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceOeuvre.ListeGrille(critere, dsRequest);
            //return Json(result, JsonRequestBehavior.AllowGet);
            return GetJsonResult(result);
        }
        /// <summary>
        /// SST 19/0/207 s'inspirer de ---> NBA & SST 26/04/2017 ; cas particulier car grid contractans dans 
        /// la popup contractant a le même nom que la liste en dessous
        /// </summary>
        /// <param name="dsRequest"></param>
        /// <param name="critere"></param>
        /// <returns></returns>
        public ActionResult OeuvrePopup_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceOeuvre.ListeGrille(critere, dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CreateOeuvre(string categorie)
        {
            VMOeuvre vm = _serviceOeuvre.Detail(0);
            if (vm == null)
            {
                vm = new VMOeuvre();
                vm.isEditable = true;
                vm.CATE_OEUV_CODE = categorie;
                vm.OEUV_TYPE = _serviceOeuvre.GetTypeOeuvreByCategory(categorie);
            }
            return PartialView("Detail", vm);
        }

        public ActionResult Detail(decimal id)
        {
            VMOeuvre vm = _serviceOeuvre.Detail(id);
            // SST & MCA : mttre le isEditable à la main car on n'envoie pas du JSON
            // car la routine OnResultExecuting ne s'applique pas ici.
            vm.isEditable = _isHttpRequestForEdit;
            return PartialView(vm);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Oeuvre_Save(VMOeuvre item)
        {

            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceOeuvre.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceOeuvre.SaveOeuvre(item);
                    return Json(new { success = true, itemId = item.OEUV_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Oeuvre_SaisieForcage(VMOeuvre item)
        {
            List<VMDataRule> rules = _serviceOeuvre.ControleSaisieAvecForcage(item);
            return Json(rules);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Oeuvre_BeforeDestroy(VMOeuvre item)
        {
            List<VMDataRule> rules = _serviceOeuvre.ControleSuppression(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Oeuvre_Destroy(VMOeuvre item, bool suppressionPhysique)
        {
            try
            {
                if (suppressionPhysique)
                {
                    _serviceOeuvre.SuppressionPhysique(item);
                }
                else
                {
                    item = _serviceOeuvre.Delete(item);
                }
                return Json(new { success = true, message = "" });
            }
            catch (Exception ex)
            {
                string errorDetails = ex.HandleException(userLogin: CurrentUser.UserLogin);
                return Json(new { success = false, message = errorDetails });
            }
        }

        public ActionResult OeuvreHistorique_Producteur_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal? idOeuvre)
        {
            idOeuvre = idOeuvre == null ? 0 : idOeuvre;
            List<VMHistorique_Producteur> list = _serviceOeuvre.Oeuvre_ListeHistProducteur(idOeuvre);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OeuvreHistorique_Titre_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal? idOeuvre)
        {
            idOeuvre = idOeuvre == null ? 0 : idOeuvre;
            List<VMHistorique_Titre> list = _serviceOeuvre.Oeuvre_ListeHistTitre(idOeuvre);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OeuvreOeuvreDependante_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal? idOeuvre)
        {
            List<VMOeuvreDependante> list = _serviceOeuvre.ListOeuvre_Dependantes(idOeuvre);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult OeuvreHistorique_Titre_Delete(decimal histItemId)
        {
            _serviceOeuvre.Delete_HistoTitre(histItemId);
            return Json(new { success = true, itemId = histItemId });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Oeuvre_CheckDoublons(VMOeuvre item)
        {
            VMSearchCritere critere = new VMSearchCritere();
            critere.ListMode = EnumListMode.Selector_ListOeuvreDoublons;

            if (!String.IsNullOrWhiteSpace(item.OEUV_TITR))
            {
                //OEUV_TITR
                critere.CritereSousType = item.OEUV_TITR;
            }

            //if (!String.IsNullOrEmpty(item.CATE_OEUV_CODE.Trim()))
            //{
            //    //Auteur
            //    critere.CritereFiltre = item.CATE_OEUV_CODE;
            //}
            if (!String.IsNullOrWhiteSpace(item.OEUV_AUTE))
            {
                //Auteur
                critere.CritereFacturation = item.OEUV_AUTE;
            }
            if (!String.IsNullOrWhiteSpace(item.OEUV_REAL))
            {
                critere.CritereEtat = item.OEUV_REAL;
            }
            if (!String.IsNullOrWhiteSpace(item.OEUV_TYPE))
            {
                critere.CritereType = item.OEUV_TYPE;
            }
            if (item.OEUV_PROD_INIT != null)
            {
                critere.CritereSelection = item.OEUV_PROD_INIT.GetStringValue();
            }
            if (item.OEUV_ID != 0)
            {
                critere.CritereItemId = item.OEUV_ID;
            }
            List<VMOeuvre> liste = _serviceOeuvre.Liste(critere);
            bool result = liste.Any();
            return Json(new { success = result });
        }
    }
}