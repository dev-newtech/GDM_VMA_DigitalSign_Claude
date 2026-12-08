using Ngdm.App.Core.Security;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new ErrorHandler.AiHandleErrorAttribute());
            filters.Add(new NeoSecurityFilter());
            //filters.Add(new ErrorHandler.AiHandleErrorAttribute());
            filters.Add(new NeoAuthorizeAttribute());
        }
    }
}
