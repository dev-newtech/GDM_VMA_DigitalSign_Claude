using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentOeuvresController : NeoController
    {
        // GET: Talent/TalentOeuvres
        public ActionResult List(decimal idTalent)
        {
            return RedirectToAction("List", "Oeuvre", new { Area = "Oeuvre", listMode = EnumListMode.ListOeuvreTalent });
        }
    }
}