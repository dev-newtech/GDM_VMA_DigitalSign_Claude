using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Contrats;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Fusion;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Contrat.Controllers
{
    public class ChampFusionController : NeoController
    {
        ServiceMandat _serviceMandat = null;
        ServiceFusion _serviceFusion = null;
        public ChampFusionController()
        {
            _serviceMandat = new ServiceMandat(CurrentUser);
            _serviceFusion = new ServiceFusion(CurrentUser);
        }
        // GET: Contrat/ChampFusion
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult ListChampFusion(EnumListMode listMode = EnumListMode.ListChampFusionMandat)
        {
            SetNavigationContext(listMode);
            return PartialView("ListChampFusion");
        }
        public ActionResult ChampFusion_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            SchemaFusion schemaFusion = new SchemaFusion();
            switch (critere.CritereFiltre)
            {
                case "Contrat":
                    schemaFusion = _serviceFusion.CreationChampsDeFusion_Contrat(critere);
                    break;
                case "Mandat":
                    schemaFusion = _serviceFusion.CreationChampsDeFusion_Mandat(critere);
                    break;
            }
            DataSourceResult result = schemaFusion.FieldList.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }
    }
}