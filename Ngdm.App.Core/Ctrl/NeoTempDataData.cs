using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Ngdm.App.Core.Mvc
{
    public partial class NeoController
    {
        private void SetTempData(string key, object value)
        {
            if (TempData.ContainsKey(key) == false)
            {
                TempData.Add(key, value);
            }
            else
            {
                TempData[key] = value;
            }
        }
        private object GetTempData(string key)
        {
            if (TempData.ContainsKey(key) == false)
            {
                return null;
            }
            else
            {
                return TempData[key];
            }
        }
    }

}
