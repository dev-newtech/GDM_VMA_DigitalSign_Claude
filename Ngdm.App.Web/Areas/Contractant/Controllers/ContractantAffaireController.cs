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
    public class ContractantAffaireController : NeoController
    {
        // GET: Contractant/ContractantAffaire
        public ActionResult List(decimal idContractant)
        {
            return RedirectToAction("List", "Affaire", new { Area = "Affaire", listMode = EnumListMode.ListAffaireContractant, idItem = idContractant });
        }
    }
}