using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaAssistantController(string controllerName)
        {
            switch (controllerName)
            {
                case "Menu":
                    
                    break;
                case "RechercheGlobale":
                    /* Recherche globale du bandeau (Ctrl+K) ; les factures ne sont cherchées qu'avec le droit 7 */
                    Actions.Add(new NeoMvcAction("RechercheGlobale_Chercher", CST_Droits.STI_DROIT_CONS_REF));
                    break;
            }

        }

    }
}
