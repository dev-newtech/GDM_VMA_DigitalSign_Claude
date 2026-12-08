using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Affaire.Controllers
{
    public class AffaireContractantsController : NeoController
    {
        public ActionResult List(decimal idAffaire)
        {
            return RedirectToAction("List", "Contractant", new { Area = "Contractant", listMode = EnumListMode.ListContractantAffaire});
        }
    }
}