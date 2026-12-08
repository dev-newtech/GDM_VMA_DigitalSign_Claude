using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions.Utils
{
    public class ModelsUtils
    {
        public static string GetPropNameIfExists<T>(string suffix) where T : class
        {
            var elm = (T)Activator.CreateInstance(typeof(T));
            var lst = elm?.GetType()?.GetProperties()?.ToList();
            var value = lst?.FirstOrDefault(p => p.Name.EndsWith(suffix));
            return value?.Name;
        }
    }
}
