using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Contractant.Controllers
{
    public class ContractantAgentController : NeoController
    {
        // GET: Contractant/ContractantAgent
        public ActionResult List(decimal idContractant)
        {
            return RedirectToAction("List", "Agent", new { Area = "Agent", listMode = EnumListMode.ListAgentContractant, idItem = idContractant });
        }
    }
}