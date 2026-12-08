using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Affaire.Controllers
{
    public class AffaireTalentsController : NeoController
    {
        // GET: Affaire/AffaireTalents
        public ActionResult List(decimal idAffaire)
        {
            return RedirectToAction("List", "Talent", new { Area = "Talent", listMode = EnumListMode.ListTalentAffaire});
        }
    }
}