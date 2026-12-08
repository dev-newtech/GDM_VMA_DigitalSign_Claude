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
    public class ContractantEncaTalentController : NeoController
    {
        // GET: Talent/TalentOeuvres
        public ActionResult List(decimal idContractant)
        {
            return RedirectToAction("List", "EncaTalent", new { Area = "Encaissement", listMode = EnumListMode.ListEncaTalContractant});
        }
    }
}