using Ngdm.App.Core.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.RefData.Controllers
{
    public class MainController : NeoController
    {
        // GET: RefData/Main
        public ActionResult Index(string tableName, string listTitle)
        {
            ViewBag.listTitle = listTitle;
            ViewBag.tableName = tableName;
            return View();
        }
    }
}