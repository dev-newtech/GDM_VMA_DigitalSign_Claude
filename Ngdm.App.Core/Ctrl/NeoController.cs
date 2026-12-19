using Ngdm.App.Business.DbAccess;
using Ngdm.App.Core.Security;
using Ngdm.App.Enums.Core;
using Ngdm.App.Enums.Navigation;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using System.IO;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using System.Configuration;
using System.Data.SqlClient;
using Ngdm.App.Business.Parametrage;
using System.Text;
using System;

namespace Ngdm.App.Core.Mvc
{
    [ValidateInput(false)]
    public partial class NeoController : Controller
    {
        public NeoController()
        {

        }

        protected bool _isHttpRequestForEdit
        {
            get
            {
                return HttpContext.Request.Params["readOnlyAccess"].ToCSharpBoolean() == false;
            }
        }

        protected override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            JsonResult jsonResult = filterContext.Result as JsonResult;
            if (jsonResult == null) return;

            if (jsonResult.Data is ViewModelBase)
            {
                ViewModelBase viewModelObject = jsonResult.Data as ViewModelBase;
                if (filterContext.HttpContext.Request.Params["readOnlyAccess"].ToCSharpBoolean() == true)
                {
                    viewModelObject.isEditable = false;
                }
            }
        }

        protected bool IsAuthenticated
        {
            get
            {
                return CurrentUser != null;
            }
        }

        protected void SetNavigationContext(EnumListMode listMode, decimal? itemId = null)
        {
            _setViewBagListMode(listMode, itemId);
            _setNavigationContext(listMode);
        }

        private void _setViewBagListMode(EnumListMode listMode, decimal? itemId = null)
        {
            ViewBag.ListMode = listMode;
            ViewBag.ItemId = itemId;
        }

        private void _setNavigationContext(EnumListMode LstMode)
        {
            NavigationContext navCtx = new NavigationContext(CurrentUser, RouteData, LstMode);
            ViewBag.NavCtx = navCtx;
        }
        /// <summary>
        /// Liste des items demandées à partir des autres area (POST obligatoires)
        /// Le listMode est obligatoire en entrée ainsi que les critères de filtres initaux
        /// </summary>
        /// <param name="listMode"></param>
        /// <param name="searchCritere"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ListPopup(EnumListMode listMode)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }
        protected VMSearchCritere GetContextSeachCritere(EnumListMode LstMode)
        {
            NavigationContext navCtx = new NavigationContext(CurrentUser, RouteData, LstMode);
            return navCtx.GetSearchCritere();
        }

        protected VMUserProfile CurrentUser
        {
            get
            {
                if (System.Web.HttpContext.Current == null)
                {
                    return null;
                }
                else if (System.Web.HttpContext.Current.User == null)
                {
                    return null;
                }
                else if (!(System.Web.HttpContext.Current.User is NeoPrincipal))
                {
                    return null;
                }
                VMUserProfile userProfile = (System.Web.HttpContext.Current.User as NeoPrincipal).User;
                return userProfile;
            }
        }

        private VMSociete _currentSociete = null;
        protected VMSociete CurrentSociete
        {
          
            get
            {
                if (_currentSociete == null)
                {
                    ServiceSociete _serviceSociete = new ServiceSociete(CurrentUser);
                    return _serviceSociete.GetSociete(CurrentUser.UserSocieteLoginCode);
                }
                return _currentSociete;
            }
        }
        // SST 05/12/2017 : Mèthode base pour récupérer un Json à renvoyer
        // au navigateur sans avoir l'erreur HTTP 500
        // dû à la taille maximal edu JSON
        // Cette méthode st à utiliser dan sles actions des contrôlleurs
        // Car le paramètre <jsonSerialization maxJsonLength="2147483647">
        // du web.config n'est pas utilisé dans les contrôlleurs
        // mais que dans les webServices
        // Expliquations -------------->
        // https://stackoverflow.com/questions/1151987/can-i-set-an-unlimited-length-for-maxjsonlength-in-web-config/7207539#7207539
        // The value of the MaxJsonLength property applies only to the internal JavaScriptSerializer 
        // instance that is used by the asynchronous communication layer to invoke Web 
        // services methods. (MSDN: ScriptingJsonSerializationSection.MaxJsonLength Property)
        protected JsonResult GetJsonResult(object data)
        {
            return new JsonResult()
            {
                Data = data,
                ContentType = "application/json",
                ContentEncoding = Encoding.UTF8,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = Int32.MaxValue
            };
        }
        protected override void OnException(ExceptionContext filterContext)
        {
            base.OnException(filterContext);

            if (filterContext.RouteData.GetRequiredString("controller") == "ReportClient")
                return;

            if (filterContext.Exception != null)
            {


                if (filterContext.Exception is HttpException)
                {
                    filterContext.ExceptionHandled = true;
                    if (!ControllerContext.RouteData.Values.ContainsKey("error"))
                    {
                        ControllerContext.RouteData.Values.Add("error", filterContext.Exception);
                    }

                    var httpException = (HttpException)filterContext.Exception;

                    switch (httpException.GetHttpCode())
                    {
                        case 200: // Http est OK mais inner content error
                            filterContext.HttpContext.Response.StatusCode = 200;
                            filterContext.HttpContext.Response.StatusDescription = filterContext.Exception.GetMessages(); ;
                            View("CustomPages/Error403", null).ExecuteResult(ControllerContext);
                            break;

                        case 403:
                            filterContext.HttpContext.Response.StatusCode = 403;
                            filterContext.HttpContext.Response.StatusDescription = httpException.Message;
                            View("CustomPages/Error403", null).ExecuteResult(ControllerContext);
                            break;

                        case 404:
                            filterContext.HttpContext.Response.StatusCode = 404;
                            filterContext.HttpContext.Response.StatusDescription = httpException.Message;
                            View("CustomPages/Error404", null).ExecuteResult(ControllerContext);
                            break;

                        case 500:
                            filterContext.HttpContext.Response.StatusCode = 500;
                            filterContext.HttpContext.Response.StatusDescription = httpException.Message;
                            View("CustomPages/Error500", null).ExecuteResult(ControllerContext);
                            break;

                        default:
                            filterContext.HttpContext.Response.StatusDescription = httpException.Message;
                            View("CustomPages/GenericError", null).ExecuteResult(ControllerContext);
                            break;
                    }
                }
                // Pour le cas d'opération Save via des grid Poup
                // (réponse 200 + { error } : les écrans existants affichent data.error)
                else if (filterContext.HttpContext.Request.HttpMethod == "POST" && filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    filterContext.ExceptionHandled = true;
                    filterContext.Result = new JsonResult
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = NeoErreurReponse.Construire(filterContext.Exception, filterContext.HttpContext, UserLoginPourErreur())
                    };
                }
                // Lectures Ajax (grilles, chargement d'onglets…) : 500 + JSON lisible par AjaxError / OnKendoGridErrorHandler
                else if (filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    filterContext.ExceptionHandled = true;
                    filterContext.HttpContext.Response.Clear();
                    filterContext.HttpContext.Response.StatusCode = 500;
                    filterContext.HttpContext.Response.TrySkipIisCustomErrors = true;
                    filterContext.Result = new JsonResult
                    {
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                        Data = NeoErreurReponse.Construire(filterContext.Exception, filterContext.HttpContext, UserLoginPourErreur())
                    };
                }
                // Page complète : la page Error.cshtml affiche le message clair et le n° d'incident
                else
                {
                    NeoErreurReponse.Construire(filterContext.Exception, filterContext.HttpContext, UserLoginPourErreur());
                }
            }
        }

        private string UserLoginPourErreur()
        {
            try
            {
                return CurrentUser?.UserLogin;
            }
            catch
            {
                return null;
            }
        }

        protected string RenderViewToString(string area, string controllerName, string viewName, object model)
        {
            using (var writer = new StringWriter())
            {
                var routeData = new RouteData();
                routeData.Values.Add("area", area);
                routeData.Values.Add("controller", controllerName);
                var razorViewEngine = new RazorViewEngine();
                var razorViewResult = razorViewEngine.FindView(ControllerContext, viewName, "", false);
                var viewContext = new ViewContext(ControllerContext, razorViewResult.View, new ViewDataDictionary(model), new TempDataDictionary(), writer);
                razorViewResult.View.Render(viewContext, writer);
                return writer.ToString();
            }
        }
        protected string AppDbConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["NGDMART"].ConnectionString;
            }
        }
        protected string AppRootPath
        {
            get
            {
                return HttpContext.Server.MapPath("~/");
            }
        }
        protected string AppReportsPath
        {
            get
            {
                return ConfigurationManager.AppSettings["ReportTemplatesRoot"];
            }
        }
      
    }
}
