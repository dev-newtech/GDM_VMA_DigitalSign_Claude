using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Oeuvre.Controllers
{
    public class OeuvreAffairesMgController : NeoController
    {
        // GET: Oeuvre/OeuvreAffairesMg
        public ActionResult List(decimal idOeuvre)
        {
            return RedirectToAction("List", "Affaire", new { Area = "Affaire"
                , listMode = EnumListMode.ListAffaireMgOeuvre
            });
        }
    }
}