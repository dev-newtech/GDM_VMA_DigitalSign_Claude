using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Oeuvre.Controllers
{
    public class OeuvreEncaTalentController : NeoController
    {
        public ActionResult List(decimal idOeuvre)
        {
            return RedirectToAction("List", "EncaTalent", new { Area = "Encaissement", listMode = EnumListMode.ListEncaTalOeuvre });
        }
    }
}