using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentAffairesController : NeoController
    {
        // GET: Talent/TalentAffaires
        public ActionResult List(decimal idTalent)
        {
            return RedirectToAction("List", "Affaire", new { Area = "Affaire", listMode = EnumListMode.ListAffaireTalent, idItem = idTalent });
        }
    }
}