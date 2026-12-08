using Ngdm.App.Business.Agents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Agent.Controllers
{
    public class AgentStatistiquesController : NeoController
    {
        private ServiceAgent _serviceAgent = null;

        public AgentStatistiquesController()
        {
            _serviceAgent = new ServiceAgent(CurrentUser);
        }

        // GET: Agent/AgentTalent
        public ActionResult List(int idAgent)
        {
            return RedirectToAction("List", "Affaire", new { Area = "Affaire", listMode = EnumListMode.ListAffaireAgent, idItem = idAgent });
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ValideClef(string AncienClef, string CurrentClef)
        {
            bool isClefValide = true;
            if (AncienClef != null)
                isClefValide = _serviceAgent.ValideClef(AncienClef, CurrentClef);
            return Json(new { success = isClefValide });

        }
    }
}