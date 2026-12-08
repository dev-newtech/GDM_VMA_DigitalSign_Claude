using Ngdm.App.Enums.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaMainController(string controllerName)
        {
            switch (controllerName)
            {
                case "Menu":
                    Actions.Add(new NeoMvcAction("Menu", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert
                    break;
                case "Home":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert
                    Actions.Add(new NeoMvcAction("About", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert
                    Actions.Add(new NeoMvcAction("Contact", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert
                    Actions.Add(new NeoMvcAction("Affiche", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert : affiches des sorties cinéma de la page d'accueil
                    break;
                case "Navigation":
                    Actions.Add(new NeoMvcAction("DataItemSelection", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("PreviewItemDetail", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "NavigationAutoComplete":
                    Actions.Add(new NeoMvcAction("DataItemAutoComplete", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    break;
            }

        }

    }
}
