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

namespace Ngdm.App.Web.Areas.GestionArchives.Controllers
{
    public class ContratPourArchiveController : NeoController
    {
        private ServiceContrat _serviceContrats = null;
        public ContratPourArchiveController()
        {
            _serviceContrats = new ServiceContrat(CurrentUser);
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListContratPourArchive, decimal? idTalent = null)
        {
            SetNavigationContext(listMode, idTalent);
            return PartialView("List");
        }
        public ActionResult ContratPourArchive_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceContrats.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }
        public ActionResult GetNbreContratPourArchiveList(VMSearchCritere critere)
        {
            List<VMContrat> list = _serviceContrats.Liste(critere);
            return Json(new { nbContratPourArchive = list.Count() });
        }
    }
}