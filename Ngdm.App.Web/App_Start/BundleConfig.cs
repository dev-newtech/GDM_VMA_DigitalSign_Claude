using Ngdm.App.Core.Shared;
using System.Web;
using System.Web.Optimization;

namespace Ngdm.App.Web
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            //bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
            //            "~/Scripts/jquery-{version}.js"));
            // https://docs.microsoft.com/en-us/aspnet/mvc/overview/performance/bundling-and-minification
            /*
            bundles.Add(new StyleBundle("~/bundles/Content/css-styles")
                // <!-- C'est le bootstrap v3.3.7  -->
                .Include("~/Content/bootstrap.css")
                // <!--- Cette feuille css également se trouve que dans Layout et pas Public car elle fournit le style des menus d'accès aux modules  -->
                .Include("~/Content/bs-Menu/bootstrap-menu.css")
                // @* Content-box fixes as per http://docs.telerik.com/kendo-ui/third-party/using-kendo-with-twitter-bootstrap article  *@
                .Include("~/Content/box-sizing-fixes.css")
                //// <!-- Kendo Common bootstrap Theme dependency -->
                //.Include("~/Content/kendo/2017.1.118/kendo.common-bootstrap.min.css")
                //// <!-- Kendo Theme Independant -->
                ////.Include("~/Content/kendo/2017.1.118/kendo.mobile.all.min.css")
                //.Include("~/Content/kendo/2017.1.118/kendo.dataviz.min.css")
                //// <!-- Kendo Custom Theme dependency -->
                //.Include("~/Content/kendo/2017.1.118/kendo.bootstrap.min.css")
                //.Include("~/Content/kendo/2017.1.118/kendo.dataviz.bootstrap.min.css")
                //// <!-- Kendo Override CSS -->
                //.Include("~/Content/Kendo-override.css")
                // <!-- CloudAdmin Slider CSS -->
                //.Include("~/Content/CloudAdmin.css")
                // <!-- General Custom Theme dependency -->
                //.Include("~/Content/themes/default.css")
                // Site css app
                //.Include("~/Content/Site.css")
                ////  layout and form css
                //.Include("~/Content/Layout.css")
                // <!--- Cette feuille css se trouve que dans Layout et pas Public car elle fournit le style des menus d'accès aux modules  -->
                // <!-- C'est le bootstrap préfixé par .bs qui s'applique qu'au div primary-bar (il a une classe .bs)  -->
                .Include("~/Content/bs-Menu/bs-menu.css")
                .Include("~/Content/bs-Menu/menubar.css")
                // <!-- Css pour adpater l'affichage des menus selon la taille de l'écran-->
                .Include("~/Content/Responsive.css")
                );
                */

                bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.unobtrusive-ajax.min.js", // Tres impoirtant sinon ActionLink de type Ajax ne marche pas
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

        

            // Scripts Kendo
            bundles.Add(new Bundle("~/bundles/Scripts/Libs").Include(
                  //"~/Scripts/kendo/2017.1.118/jquery.min.js",
                  //"~/Scripts/kendo/2017.1.118/jszip.min.js",
                  //"~/Scripts/kendo/2017.1.118/kendo.all.min.js",
                  //"~/Scripts/kendo/2017.1.118/kendo.aspnetmvc.min.js",
                  //"~/Scripts/cultures/kendo.culture.fr-FR.min.js",
                  //"~/Scripts/kendo.modernizr.custom.js",
                  "~/Scripts/underscore-min.js",
                  "~/Scripts/moment-with-locales.min.js",
                  "~/Scripts/jquery.cookie.min.js",
                  "~/Scripts/jquery.noty.packaged.min.js")
          );

            // Scripts Communs
            bundles.Add(new Bundle("~/bundles/Scripts/Common").IncludeDirectory("~/Scripts/Common", "*.js", true));
            // Scripts jqueryTab
            bundles.Add(new ScriptBundle("~/bundles/Scripts/ui-tabs").IncludeDirectory("~/Scripts/ui-tabs", "*.js", true));
            // Scripts/Areas
            bundles.Add(new ScriptBundle("~/bundles/Scripts/Areas").IncludeDirectory("~/Scripts/Areas", "*.js", true));
            //MVVM/report
            bundles.Add(new Bundle("~/bundles/MVVM/report").IncludeDirectory("~/MVVM/report", "*.js", true));
            //MVVM/samples
            bundles.Add(new Bundle("~/bundles/MVVM/samples").IncludeDirectory("~/MVVM/samples", "*.js", true));
            //MVVM/areas
            bundles.Add(new Bundle("~/bundles/MVVM/areas").IncludeDirectory("~/MVVM/areas/viewModels", "*.js")); // non récursif
            //MVVM/popups
            bundles.Add(new Bundle("~/bundles/MVVM/popup").IncludeDirectory("~/MVVM/popup/viewModels", "*.js")); // non récursif

//#if DEBUG
//            BundleTable.EnableOptimizations = false;
//#else
            BundleTable.EnableOptimizations = true;
//#endif

        }
    }
}
