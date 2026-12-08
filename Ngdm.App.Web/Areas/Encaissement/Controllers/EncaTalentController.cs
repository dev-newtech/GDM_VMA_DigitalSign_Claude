using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Encaissements;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Ngdm.App.Web.Areas.Encaissement.Controllers
{
    public class EncaTalentController : NeoController
    {
        private ServiceEncaissement _serviceEncaissement = null;

        public EncaTalentController()
        {
            _serviceEncaissement = new ServiceEncaissement(CurrentUser);
        }

        // GET: Echeance/Echeance
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListEncaTalTalent)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }

        public ActionResult EncaTalent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMAffectation> list = _serviceEncaissement.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}