using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.RefData
{
    public class RefDataAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "RefData";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "RefData_default",
                "RefData/{controller}/{action}/{tableName}/{listTitle}",
                new { action = "Index", tableName = UrlParameter.Optional, listTitle = UrlParameter.Optional }
            );
        }
    }
}