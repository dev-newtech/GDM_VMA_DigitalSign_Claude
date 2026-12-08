using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Ngdm.App.Web
{
    public class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.Routes.MapHttpRoute(
              name: "ReportApi",
              routeTemplate: "api/{controller}/{id}",
              defaults: new { Area = "Reports", Controller = "ReportServer", id = RouteParameter.Optional }
          );

            // MVC route pour les appels api de l'application web
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "wapi/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // On force l'app web à renvoyer que du json et pas du xml même si on request avec application/xml
            // http://stackoverflow.com/questions/9847564/how-do-i-get-asp-net-web-api-to-return-json-instead-of-xml-using-chrome
            var appXmlType = config.Formatters.XmlFormatter.SupportedMediaTypes.FirstOrDefault(t => t.MediaType == "application/xml");
            config.Formatters.XmlFormatter.SupportedMediaTypes.Remove(appXmlType);


            // 24/05/2018
            // indetation des props json çà peut être utilise pour la lisibilité du json 
            // renvoyé par les webApi
            //Now set the serializer setting for JsonFormatter to Indented to get Json Formatted data  
            //config.Formatters.JsonFormatter.SerializerSettings.Formatting =
           //     Newtonsoft.Json.Formatting.Indented;

            // Surtout pas car regression JS mvvm sur GDM
            ////For converting data in Camel Case  
            //config.Formatters.JsonFormatter.SerializerSettings.ContractResolver =
            //    new CamelCasePropertyNamesContractResolver();


            // Configuration webApi nécessaire à l'exécution de Kendo Reports
            Telerik.Reporting.Services.WebApi.ReportsControllerConfiguration.RegisterRoutes(config);
        }

        private static void ConfigRouteReportKendo(HttpConfiguration config)
        {
            config.Routes.MapHttpRoute(
            name: "Resources",
            routeTemplate: "krapi/{controller}/resources/{folder}/{resourceName}",
            defaults: new { Area = "Reports", Controller = "ReportServer", action = "Resources" });

            config.Routes.MapHttpRoute(
                name: "Clients",
                routeTemplate: "krapi/{controller}/clients/{clientID}",
                defaults: new { Area = "Reports", Controller = "ReportServer", action = "Clients", clientID = RouteParameter.Optional });

            config.Routes.MapHttpRoute(
                name: "Instances",
                routeTemplate: "krapi/{controller}/clients/{clientID}/instances/{instanceID}",
                defaults: new { Area = "Reports", Controller = "ReportServer", action = "Instances", instanceID = RouteParameter.Optional });

            config.Routes.MapHttpRoute(
                name: "DocumentResources",
                routeTemplate: "krapi/{controller}/clients/{clientID}/instances/{instanceID}/documents/{documentID}/resources/{resourceID}",
                defaults: new { Area = "Reports", Controller = "ReportServer", action = "DocumentResources" });

            config.Routes.MapHttpRoute(
                name: "DocumentActions",
                routeTemplate: "krapi/{controller}/clients/{clientID}/instances/{instanceID}/documents/{documentID}/actions/{actionID}",
                defaults: new { Area = "Reports", Controller = "ReportServer", action = "DocumentActions" });

            config.Routes.MapHttpRoute(
                name: "DocumentPages",
                routeTemplate: "krapi/{controller}/clients/{clientID}/instances/{instanceID}/documents/{documentID}/pages/{pageNumber}",
                defaults: new { Area = "Reports", Controller = "ReportServer", action = "DocumentPages" });

            config.Routes.MapHttpRoute(
                name: "DocumentInfo",
                routeTemplate: "krapi/{controller}/clients/{clientID}/instances/{instanceID}/documents/{documentID}/info",
                defaults: new { Area = "Reports", Controller = "ReportServer", action = "DocumentInfo" });

            config.Routes.MapHttpRoute(
                name: "Documents",
                routeTemplate: "krapi/{controller}/clients/{clientID}/instances/{instanceID}/documents/{documentID}",
                defaults: new { Area = "Reports", Controller = "ReportServer", action = "Documents", documentID = RouteParameter.Optional });

            config.Routes.MapHttpRoute(
                name: "Parameters",
                routeTemplate: "krapi/{controller}/clients/{clientID}/parameters",
                defaults: new { Area = "Reports", Controller = "ReportServer", action = "Parameters" });

        }
    }
}