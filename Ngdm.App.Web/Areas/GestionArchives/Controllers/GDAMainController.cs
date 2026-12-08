using Ngdm.App.Core.Menus;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.GestionArchives.Controllers
{
    public class GDAMainController : NeoController
    {
        // GET: GestionArchives/Main
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult MenuGDA()
        {

            List<VMMenu> menuItems = AppMenuHandler.GetMenuItemsGDA(IsAuthenticated, CurrentUser);
            return PartialView("_MenuGDA", menuItems);
        }
    }
}