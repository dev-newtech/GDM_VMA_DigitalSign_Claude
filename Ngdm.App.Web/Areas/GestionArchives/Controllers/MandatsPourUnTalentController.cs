using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Business.GDA;
using Ngdm.App.Web.ErrorHandler;
using Ngdm.App.Core.Security;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.Business.Contrats;
using Ngdm.App.Business.Mandats;

namespace Ngdm.App.Web.Areas.GestionArchives.Controllers
{
    public class MandatsPourUnTalentController : NeoController
    {
        private ServiceMandat _serviceMandat = null;
        public MandatsPourUnTalentController()
        {
            _serviceMandat = new ServiceMandat(CurrentUser);
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListMandatsPourUnTalent)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }
        public ActionResult MandatsPourUnTalent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceMandat.ListeMandatsPourUnTalent(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }

        public ActionResult GetNbreContratPourTalentList(VMSearchCritere critere)
        {
            List<VMMandat> list = _serviceMandat.ListeMandatsPourUnTalent(critere);
            return Json(new { nbContratPourArchive = list.Count() });
        }
    }
}