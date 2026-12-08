using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.Menus
{
    public class AppMenuHandler
    {
        public static  List<VMMenu> GetMenuItems(bool isAuthenticated, VMUserProfile user)
        {
            List<VMMenu> menuItems = new List<VMMenu>();
            if (!isAuthenticated)
            {
                return menuItems;
            }
            else
            {
                menuItems.Add(new VMMenu() { Area = "Talent", ControllerName = "Talent", ActionName = "Index", LinkText = "Talents" });
                menuItems.Add(new VMMenu() { Area = "Mandat", ControllerName = "Mandat", ActionName = "Index", LinkText = "Mandats" });
                menuItems.Add(new VMMenu() { Area = "Oeuvre", ControllerName = "Oeuvre", ActionName = "Index", LinkText = "Oeuvres" });
                menuItems.Add(new VMMenu() { Area = "Affaire", ControllerName = "Affaire", ActionName = "Index", LinkText = "Affaires" });
                menuItems.Add(new VMMenu() { Area = "Contractant", ControllerName = "Contractant", ActionName = "Index", LinkText = "Contractants" });
                menuItems.Add(new VMMenu() { Area = "Agent", ControllerName = "Agent", ActionName = "Index", LinkText = "Agents" });
                menuItems.Add(new VMMenu() { Area = "Echeance", ControllerName = "Echeance", ActionName = "Index", LinkText = "Echéances" });
                menuItems.Add(new VMMenu() { Area = "Clause", ControllerName = "Clause", ActionName = "Index", LinkText = "Clauses" });
                menuItems.Add(new VMMenu() { Area = "Compteur", ControllerName = "Compteur", ActionName = "Index", LinkText = "Compteurs" });
            }
            return menuItems;
        }

        public static List<VMMenu> GetMenuItemsGDA(bool isAuthenticated, VMUserProfile user)
        {
            List<VMMenu> menuItems = new List<VMMenu>();
            if (!isAuthenticated)
            {
                return menuItems;
            }
            else
            {
                menuItems.Add(new VMMenu() { Area = "GestionArchives", ControllerName = "GDATalent", ActionName = "Index", LinkText = "TALENTS" });
                menuItems.Add(new VMMenu() { Area = "GestionArchives", ControllerName = "GDABoite", ActionName = "Index", LinkText = "BOITES" });
                menuItems.Add(new VMMenu() { Area = "GestionArchives", ControllerName = "GDACarton", ActionName = "Index", LinkText = "CARTONS" });
                menuItems.Add(new VMMenu() { Area = "GestionArchives", ControllerName = "GDAArmoire", ActionName = "Index", LinkText = "ARMOIRES" });
            }
            return menuItems;
        }

    }
}
