using Ngdm.App.Core.Security;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;

namespace Ngdm.App.Core.Shared
{

    public class MvcAppContext
    {

        public static string UserSocieteLoginCode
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
                return userProfile?.UserSocieteLoginCode;
            }
        }



        public static void SetValue(string key, object item)
        {
            System.Web.HttpContext.Current.Session[key] = item;
        }
        public static T GetValue<T>(string key) where T : class
        {
            object itemValue = System.Web.HttpContext.Current.Session[key];
            if (itemValue == null)
                return null;
            else
            {
                return ObjectTools.CastObject<T>(itemValue);
            }
        }



    }
}
