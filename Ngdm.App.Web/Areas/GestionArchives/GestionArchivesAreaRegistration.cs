using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.GestionArchives
{
    public class GestionArchivesAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "GestionArchives";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "GestionArchives_default",
                "GestionArchives/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}