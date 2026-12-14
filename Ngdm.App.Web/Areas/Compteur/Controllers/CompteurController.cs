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
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Compteur.Controllers
{
    public class CompteurController : NeoController
    {
        private ServiceCompteurs _serviceCompteurs = null;
        public CompteurController()
        {
            _serviceCompteurs = new ServiceCompteurs(CurrentUser);
        }

        // GET: Compteur/Compteur
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Compteur
        /// </summary>
        /// <returns></returns>
        public ActionResult List(EnumListMode listMode)
        {
           // EnumListMode listMode = EnumListMode.ListCompteur;

            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            SetNavigationContext(listMode);

            //Appelé depuis frmNavigation(compteurs)
            return PartialView("ListCompteur");
        }

        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }
        public ActionResult Compteur_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceCompteurs.ListeGrille(critere, dsRequest);
            // SST : 05/12/2017 : Correction problm HTTP 500 sur export Excel
            // Ne pas utiliser  : 
            // return Json(result, JsonRequestBehavior.AllowGet);
            // mais
            // return GetJsonResult(result);
            // GetJsonResultest centralisé dan sla classe parente
            return GetJsonResult(result);
        }

    }
}