using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Editions
{
    public class EditionsAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Editions";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
              "Editions_default",
              "Editions/{controller}/{action}/{id}",
              new { action = "Index", id = UrlParameter.Optional }
          );
        }
    }
}