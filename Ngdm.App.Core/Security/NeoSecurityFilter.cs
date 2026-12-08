using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Security;

namespace Ngdm.App.Core.Security
{
    public class NeoSecurityFilter : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            // Ne faire aucun contrôle d'authorisation sur les actions anonymes
            if (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), false))
            {
                return;
            }

            // Ne faire aucun contrôle d'authorisation si onn'est pas encore connecté
            if (filterContext.HttpContext.User?.Identity?.IsAuthenticated == false)
            {
                return;
            }

            var currentUser = filterContext.HttpContext.User as NeoPrincipal;
            // Si on n' apas de userProfile chargé correctement, on ne continue pas le traitement
            // Cette phase d'autorisation s'applique sur un contexte authentifié et userProfile correctement chargé
            // et a pour mission de savoir si on a le droit d'exécuter une area / controller / action 
            if (currentUser == null)
            {
                return;
            }

            var mvcArea = filterContext.RouteData.DataTokens["area"] as string; 
            var mvcController = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            var mvcAction = filterContext.ActionDescriptor.ActionName;

            var currentIpAddress = filterContext.HttpContext.Request.UserHostAddress;

            string message = "";
            var isAccessAllowed = NeoMvcAccessManager.IsAccessAllowed(mvcArea, mvcController, mvcAction, currentUser, currentIpAddress, ref message);
            if (!isAccessAllowed)
            {
                filterContext.HttpContext.Request.Headers.Add("NeoMvcUnAuthorize", message.Replace("\n", " "));
                filterContext.Result = new HttpUnauthorizedResult(message);
            }


        }
    }
}
