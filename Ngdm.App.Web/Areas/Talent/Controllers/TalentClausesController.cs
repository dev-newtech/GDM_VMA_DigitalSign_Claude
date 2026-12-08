using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentClausesController : NeoController
    {
        // GET: Talent/TalentClauses
        public ActionResult List(decimal idTalent)
        {
            return RedirectToAction("List", "Clause", new { Area = "Clause", listMode = EnumListMode.ListClauseTalent, idItem = idTalent });

        }
    }
}