using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaSecurityController(string controllerName)
        {
            
            switch (controllerName)
            {
                case "Account":
                    Actions.Add(new NeoMvcAction("Login", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert
                    Actions.Add(new NeoMvcAction("LoginPartial", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert
                    Actions.Add(new NeoMvcAction("LoginUser", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert
                    Actions.Add(new NeoMvcAction("LogOut", CST_Droits.STI_DROIT_NO_RESTRICTION)); // Accès ouvert
                    break;
            }

        }

    }
}
