using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentPlanningController : NeoController
    {
        // GET: Talent/TalentOeuvres
        public ActionResult List(decimal idTalent)
        {
            return RedirectToAction("List", "Planning", new { Area = "Planning", listMode = EnumListMode.ListPlanningTalent, itemId = idTalent });
        }

    }
}