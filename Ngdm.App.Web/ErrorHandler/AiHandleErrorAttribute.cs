using System;using System.Web.Mvc;namespace Ngdm.App.Web.ErrorHandler{    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]     public class AiHandleErrorAttribute : HandleErrorAttribute    {        public override void OnException(ExceptionContext filterContext)        {
            

            if (filterContext != null && filterContext.HttpContext != null && filterContext.Exception != null)            {
                //If customError is Off, then AI HTTPModule will report the exception
                if (filterContext.HttpContext.IsCustomErrorEnabled
                    && filterContext.HttpContext.Items[Ngdm.App.Core.Mvc.NeoErreurReponse.CleIncident] == null) // déjà journalisée avec un n° d'incident                {
                    filterContext.Exception.HandleException();                }
            }            base.OnException(filterContext);        }    }}