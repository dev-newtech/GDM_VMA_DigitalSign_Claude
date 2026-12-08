using Ngdm.App.Business.Messages;
using Ngdm.App.Business.Security;
using Ngdm.App.Core.MvcItems;
using Ngdm.App.Enums.Constants;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.Security
{
    public class NeoMvcAccessManager
    {
        public static bool IsAccessAllowed(string areaName, string controllerName, string actionName,
            NeoPrincipal neoPrincipal, string ipAdress, ref string message)
        {
            string msgPrefix = "Security_Authorization_UNAUTHORIZED_{0}";
            string msgKey = "";
            string mvcFullActionPath = $"<br>[Area : \"{areaName}\"]<br>[Controller : \"{controllerName}\"]<br>[Action : \"{actionName}\"]";

            VMUserProfile userProfile = neoPrincipal?.User;
            if (userProfile == null)
            {
                msgKey = string.Format(msgPrefix, "USER_PROFILE_NOT_LOGGED");
                message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                return false;
            }

            if (userProfile.DroitDomaines == null)
            {
                msgKey = string.Format(msgPrefix, "USER_PROFILE_DROIT_MISSING");
                message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                return false;
            }

            if (userProfile.DroitDomaines.Any() == false)
            {
                msgKey = string.Format(msgPrefix, "USER_PROFILE_DROIT_MISSING");
                message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                return false;
            }

            NeoMvcArea mvcArea = NeoMvcApp.Instance[areaName];
            if (mvcArea.OnlyForHyperviseur)
            {
                if (userProfile.IsHyperviseur == false)
                {
                    msgKey = string.Format(msgPrefix, "AREA_ONLY_FOR_HPR");
                    message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                    return false;
                }
                else
                {
                    return true;
                }
            }

            if (mvcArea.Controllers.Any() == false)
            {
                msgKey = string.Format(msgPrefix, "AREA_NO_CONFIGURED_CTRL");
                message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                return false;
            }

            if (mvcArea.Controllers.ContainsKey(controllerName) == false)
            {
                msgKey = string.Format(msgPrefix, "AREA_CTRL_INVALID");
                message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                return false;

            }

            NeoMvcController mvcController = mvcArea.Controllers[controllerName];
            if (mvcController.OnlyForHyperviseur && userProfile.IsHyperviseur == false)
            {
                msgKey = string.Format(msgPrefix, "CTRL_ONLY_FOR_HPR");
                message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                return false;
            }

            if (mvcController.Actions.Any() == false)
            {
                msgKey = string.Format(msgPrefix, "CTRL_NO_CONFIGURED_ACTION");
                message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                return false;
            }

            if (mvcController.Actions.Any(a => a.ActionName == actionName) == false)
            {
                msgKey = string.Format(msgPrefix, "CTRL_ACTION_INVALID");
                message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                return false;
            }

            List<CST_Droits> actionDroits = mvcController.Actions.FirstOrDefault(a => a.ActionName == actionName).ListDroit;
            if (actionDroits.Contains(CST_Droits.STI_DROIT_NO_RESTRICTION) == false)
            {
                bool hasAccess = true;
                foreach (CST_Droits actionDroit in actionDroits)
                {
                    hasAccess = ServiceSecurity.HasDroit(actionDroit, userProfile);
                    if (!hasAccess)
                    {
                        break;
                    }
                }

                if (hasAccess == false)
                {
                    msgKey = string.Format(msgPrefix, "CTRL_ACTION_UNAUTHORIZED");
                    message = NeoMessages.GetString(msgKey, mvcFullActionPath);
                    return false;
                }
            }

            message = string.Empty;
            return true;
        }
 
    }

}
