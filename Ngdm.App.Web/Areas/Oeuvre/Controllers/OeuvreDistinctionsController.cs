using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Oeuvre.Controllers
{
    public class OeuvreDistinctionsController : NeoController
    {
        // GET: Oeuvre/OeuvreDistinctions
        public ActionResult List(decimal idOeuvre)
        {
            return RedirectToAction("List", "Distinction", new { Area = "Distinction", listMode = EnumListMode.ListDistinctionOeuvre, itemId = idOeuvre });
        }
    }
}