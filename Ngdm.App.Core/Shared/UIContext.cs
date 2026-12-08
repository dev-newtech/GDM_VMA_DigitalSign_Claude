using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.Shared
{
    public class UIContext
    {
        public static string UserThemeAppUI
        {
            get
            {
                string userTheme = MvcAppContext.GetValue<string>("UserThemeAppUI");
                if (string.IsNullOrEmpty(userTheme))
                {
                    userTheme = "Default";
                }
                return userTheme;

            }
        }
        public static string UserThemeKendo
        {
            get
            {
                string userTheme = MvcAppContext.GetValue<string>("UserThemeKendo");
                if (string.IsNullOrEmpty(userTheme))
                {
                    userTheme = "bootstrap";
                }
                return userTheme;

            }
        }
    
    }
}
