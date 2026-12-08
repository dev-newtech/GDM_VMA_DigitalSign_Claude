using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentEcheancesController : NeoController
    {
        // GET: Talent/TalentEcheances
        public ActionResult List(decimal idTalent)
        {
            return RedirectToAction("List", "Echeance", new { Area = "Echeance", listMode = EnumListMode.ListEcheanceTalent });
        }
    }
}