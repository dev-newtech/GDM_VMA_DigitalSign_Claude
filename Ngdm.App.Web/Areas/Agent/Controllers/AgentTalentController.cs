using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Agent.Controllers
{
    public class AgentTalentController : NeoController
    {
        // GET: Agent/AgentTalent
        public ActionResult List(int idAgent)
        {
            return RedirectToAction("List", "Talent", new { Area = "Talent", listMode = EnumListMode.ListTalentAgent, idItem = idAgent });
        }
    }
}