using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.AutresObjets
{
    public class AutresObjetsAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "AutresObjets";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "AutresObjets_default",
                "AutresObjets/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}