using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Contractant.Controllers
{
    public class ContractantEcheanceController : NeoController
    {
        // GET: Contractant/ContracatanEcheance
        public ActionResult List(decimal idContractant)
        {
            return RedirectToAction("List", "Echeance", new { Area = "Echeance", listMode = EnumListMode.ListEcheanceContractant});
        }
    }
}