using Ngdm.App.Core.Security;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace Ngdm.App.Core.WebApi
{
    public class NeoWebApiController : ApiController
    {
        private string _controller = "";
        private const string _ctrlRouteKey = "controller";

        public NeoWebApiController() : base()
        {
       
        }
        /// <summary>
        /// Pour éccéder aux différents wepApi il faut être connecté
        /// </summary>
        /// <param name="controllerContext"></param>
        protected override void  Initialize(HttpControllerContext controllerContext)
        {
            //if (CurrentUser == null)
            //{
            //    throw new HttpResponseException(HttpStatusCode.Unauthorized);
            //}
            //if (controllerContext.RouteData.Values.ContainsKey(_ctrlRouteKey))
            //{
            //    if (controllerContext.RouteData.Values[_ctrlRouteKey] != null)
            //    {
            //        _controller = controllerContext.RouteData.Values[_ctrlRouteKey].ToString();
            //    }
            //}

            base.Initialize(controllerContext);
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
    }
}
