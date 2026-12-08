using Ngdm.App.Core.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Controllers
{
    public class NavigationAutoCompleteController : NeoController
    {
        public ActionResult DataItemAutoComplete(string labelText, string valueBinding, string paramDataSource)
        {
            ViewBag.LabelText = labelText;
            ViewBag.selectedItem = valueBinding;
            ViewBag.ParamDataSource = paramDataSource;
            return PartialView("DataItemAutoComplete");

        }
    }
}