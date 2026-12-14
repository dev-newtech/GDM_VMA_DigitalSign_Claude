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
    public class CompteurOeuvreController : NeoController
    {
        private ServiceCompteurs _serviceCompteurs = null;
        public CompteurOeuvreController()
        {
            _serviceCompteurs = new ServiceCompteurs(CurrentUser);
        }

        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Compteur
        /// </summary>
        /// <returns></returns>
        public ActionResult List(decimal? itemId = null)
        {
            EnumListMode listMode = EnumListMode.ListCompteurOeuvre;

            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            ViewBag.CurrentItemId = itemId;
            SetNavigationContext(listMode, itemId);

            return PartialView("ListCompteurOeuvre");

        }

        public ActionResult CompteurOeuvre_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceCompteurs.ListeGrille(critere, dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}