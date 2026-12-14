using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Mandat.Controllers
{
    public class MandatController : NeoController
    {
        private ServiceMandat _serviceMandat = null;


        public MandatController()
        {
            _serviceMandat = new ServiceMandat(CurrentUser);
        }

        // GET: Mandat/Mandat
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult List(EnumListMode listMode = EnumListMode.ListMandat)
        {
            SetNavigationContext(listMode);
            return PartialView("List");

        }
        public ActionResult Mandat_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceMandat.ListeGrille(critere, dsRequest);
            //return Json(result, JsonRequestBehavior.AllowGet);
            return GetJsonResult(result);
        }
    }
}