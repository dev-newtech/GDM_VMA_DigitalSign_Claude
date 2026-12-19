using Ngdm.App.Core.Security;
using Ngdm.App.Core.Shared;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Web;
using System.Web.Configuration;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Script.Serialization;
using System.Web.Security;

namespace Ngdm.App.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // en post json, pour binder le json en argument des ctions mvc
            // pour ne pas transformer les empty string "" en null
            // 18/03/2017 on n'utilse plus ce binder
            // car nouvelle version de CopyPropFromVMToM
            // on copie mainteant les props null de VM vers M
            //ModelBinders.Binders.DefaultBinder = new JsToCSharpModelBinder();
            AreaRegistration.RegisterAllAreas();
            WebApiConfig.Register(GlobalConfiguration.Configuration);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            //Microsoft.ApplicationInsights.Extensibility.TelemetryConfiguration.Active
            //.InstrumentationKey = WebConfigurationManager.AppSettings["appInsightKey"];

            log4net.Config.XmlConfigurator.Configure();
            // Erreurs affichées avec un n° d'incident : trace complète dans le journal log4net
            Ngdm.App.Business.Erreurs.ErreurUtilisateur.Journaliseur =
                (entete, exception) => log4net.LogManager.GetLogger("AppGdmLogAppender").Error(entete, exception);

        }
        protected void Application_BeginRequest()
        {
            Response.AddHeader("Access-Control-Allow-Origin", "*");

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (authCookie != null)
            {
                // Get the forms authentication ticket.
                FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                var identity = new GenericIdentity(authTicket.Name, "Forms");
                var principal = new NeoPrincipal(identity);
                // Get the custom user data encrypted in the ticket.
                string userData = ((FormsIdentity)(Context.User.Identity)).Ticket.UserData;
                // Deserialize the json data and set it on the custom principal.
                var serializer = new JavaScriptSerializer();
                principal.User = (VMUserProfile)serializer.Deserialize(userData, typeof(VMUserProfile));
                // Si les droits domaines ne sont pas chargées, les récupérer
                if (principal.User.DroitDomaines == null)
                {
                    principal.User.DroitDomaines = DroitStringParser.GetDroitsDomaine(principal.User.StrDroitDomaines).ToList();
                }
                // Set the context user.
                Context.User = principal;
            }
        }
        /// <summary>
        /// Fix for ASP.NET FormsAuthentication Redirect when using AJAX
        /// Add this to Global.asax.cs to fix the broken FromsAuthentication redirect behavior. 
        /// This code will reset the 302 back to 401 for AJAX requests.
        /// </summary>
        protected void Application_EndRequest(object sender, EventArgs e)
        {
            var context = new HttpContextWrapper(this.Context);

            // If we're an ajax request and forms authentication caused a 302, 
            // and if origin for redirect is UnAuthorise
            if (context.Request.Headers["NeoMvcUnAuthorize"] != null)
            {
                context.Response.Clear();
                context.Response.Write(context.Request.Headers["NeoMvcUnAuthorize"]);
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized; // 401
                context.Response.End();
            }
            // If we're an ajax request and forms authentication caused a 302, 
            // then we actually need to do a 403
            //Gestion de la redirection vers la page Login sans avoir 
            // les menus du haut lors des appels Ajax avec perte de connexion (tiket forms)
            else if (FormsAuthentication.IsEnabled && context.Response.StatusCode == 302
                && context.Request.IsAjaxRequest() && User.Identity.IsAuthenticated == false)
            {
                context.Response.Clear();
                context.Response.StatusCode = 403; // Forbidden
            }
        }
    }
}
