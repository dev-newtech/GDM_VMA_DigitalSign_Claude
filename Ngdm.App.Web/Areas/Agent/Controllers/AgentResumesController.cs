using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Agents;
using Ngdm.App.Business.Resume;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Agent.Controllers
{
    public class AgentResumesController : NeoController
    {
        private ServiceResume _serviceResume = null;
        private ServiceAgent _serviceAgent = null; 
        // GET: Agent/AgentTalent
        public AgentResumesController()
        { }
        public ActionResult ListResume(EnumListMode listMode = EnumListMode.ListAgentResume)
        {
            SetNavigationContext(listMode);
            return View();
        }
        public ActionResult AgentResumes_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            _serviceResume = new ServiceResume(CurrentUser);


            List<VMContrat> list = _serviceResume.Liste(critere.CritereItemCode);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}