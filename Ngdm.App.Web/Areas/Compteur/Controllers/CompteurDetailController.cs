using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Compteurs;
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

namespace Ngdm.App.Web.Areas.Compteur.Controllers
{
    public class CompteurDetailController : NeoController
    {
        private ServiceCompteurs _serviceCompteurs = null;
        public CompteurDetailController()
        {
            _serviceCompteurs = new ServiceCompteurs(CurrentUser);
        }


        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Compteur
        /// </summary>
        /// <returns></returns>
        public ActionResult List(decimal? itemId = null, EnumListMode listMode = EnumListMode.ListCompteurDetail)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            ViewBag.CurrentItemId = itemId;
            SetNavigationContext(listMode, itemId);


            // Si on est sur  EnumListMode.ListCompteur
            // et on sélectionne un compteur et on clique sur « Vers les compteurs » 
            // (Btn apprament disponible que sur les types « Entrée » et « passages ».
            // On va vers frmDetailsCompteur
            return PartialView("ListCompteurDetail");
        }

        public ActionResult CompteurDetail_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceCompteurs.ListeGrille(critere, dsRequest);
            return GetJsonResult(result);
        }

        public ActionResult CompteurDetail_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMCompteur> list = _serviceCompteurs.Liste(critere);
            return GetJsonResult(list);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CompteurDetail_Save(VMCompteur item)
        {

            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceCompteurs.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceCompteurs.SaveCompteur(item);
                    return Json(new { success = true, itemId = item.CPTR_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CompteurDetail_Destroy(VMCompteur item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceCompteurs.Delete(item);
                return Json(new { success = true, itemId = item.OEUV_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Compteur_ExisteClause(VMCompteur item)
        {
            return Json(new { dataValue = _serviceCompteurs.ExisteClause(item.CPTR_ID) });
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Compteur_SuppCptr_Cptage(VMCompteur item)
        {
            _serviceCompteurs.SuppressionComptes(item);
            _serviceCompteurs.Delete(item);

            return Json(new { item = item });
        }
        public ActionResult LettreDeCompteurFromBTN(VMCompteur item)
        {
            VMLettreDeCompteur itemLettre = _serviceCompteurs.LettreDeCompteurFromBTN(item);
            return Json(itemLettre, JsonRequestBehavior.AllowGet);
        }
    }
}