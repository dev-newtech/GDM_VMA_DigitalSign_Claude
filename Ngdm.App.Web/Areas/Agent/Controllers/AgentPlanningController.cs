using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Agent.Controllers
{
    public class AgentPlanningController : NeoController
    {
        // GET: Agent/AgentTalent
        public ActionResult List(int idAgent)
        {
            return RedirectToAction("List", "Planning", new { Area = "Planning", listMode = EnumListMode.ListPlanningAgent, idItem = idAgent });
        }
    }
}