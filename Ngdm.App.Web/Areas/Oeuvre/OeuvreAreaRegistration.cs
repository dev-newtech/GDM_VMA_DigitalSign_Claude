using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Oeuvre
{
    public class OeuvreAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Oeuvre";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Oeuvre_default",
                "Oeuvre/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}