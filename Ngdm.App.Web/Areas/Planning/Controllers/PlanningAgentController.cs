using Ngdm.App.Business.Agents;
using Ngdm.App.Business.Plannings;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Planning.Controllers
{
    public class PlanningAgentController : NeoController
    {
        private ServicePlanning _servicePlanning = null;
        private ServiceAgent _serviceAgent = null;


        public PlanningAgentController()
        {
            _servicePlanning = new ServicePlanning(CurrentUser);
            _serviceAgent = new ServiceAgent(CurrentUser);
        }

        public ActionResult List(EnumListMode listMode = EnumListMode.ListPlanningAgent, decimal? itemId = null)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            List<VMSelectItem> ListeAgent= _serviceAgent.ListeAgentByType('I');
            ViewBag.ListAgentInterne = new SelectList(ListeAgent, "ItemCode", "ItemLabel");
            SetNavigationContext(listMode, itemId);
            return PartialView("List");
        }
    }
}