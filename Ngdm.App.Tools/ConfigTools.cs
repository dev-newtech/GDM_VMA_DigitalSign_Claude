using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public class ConfigTools
    {

        public static string GetSetting (string key)
        {
            return System.Configuration.ConfigurationManager.AppSettings[key];
        }
    }
}
