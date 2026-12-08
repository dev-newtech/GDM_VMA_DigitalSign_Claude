using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Encaissement
{
    public class EncaissementAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Encaissement";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Encaissement_default",
                "Encaissement/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}