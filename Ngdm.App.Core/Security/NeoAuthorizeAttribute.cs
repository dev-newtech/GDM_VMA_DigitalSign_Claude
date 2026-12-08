using System.Web.Mvc;

namespace Ngdm.App.Core.Security
{
    public class NeoAuthorizeAttribute : System.Web.Mvc.AuthorizeAttribute
    {
        // redirect to login page with the original url as parameter.
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            string url = filterContext.RequestContext.HttpContext.Request.RawUrl;
            if (url.StartsWith("/GestionArchives") || url.StartsWith("/GDA"))
            {
                filterContext.Result = new RedirectResult("/Security/Account/LoginGDA");
            }
            else
            {
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }
}
