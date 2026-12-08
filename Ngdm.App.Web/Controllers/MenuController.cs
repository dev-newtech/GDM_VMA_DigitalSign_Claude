using Ngdm.App.Core.Menus;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Controllers
{
    public class MenuController : NeoController
    {
        
        public ActionResult Menu()
        {

            List<VMMenu> menuItems = AppMenuHandler.GetMenuItems(IsAuthenticated, CurrentUser);
            return PartialView("Menu", menuItems);
        }

	}
}