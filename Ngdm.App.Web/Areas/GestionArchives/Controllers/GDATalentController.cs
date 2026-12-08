using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Business.GDA;
using Ngdm.App.Web.ErrorHandler;

namespace Ngdm.App.Web.Areas.GestionArchives.Controllers
{
    public class GDATalentController : NeoController
    {
        private ServiceGDATalent _serviceGDATalent = null;

        public ActionResult Index()
        {
            return View();
        }

        public GDATalentController()
        {
            _serviceGDATalent = new ServiceGDATalent(CurrentUser);
        }

        public ActionResult List(EnumListMode listMode = EnumListMode.ListGDATalent)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }
        public ActionResult GDATalent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceGDATalent.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }

        public ActionResult GDATalent_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceGDATalent.Liste(critere);
            return GetJsonResult(list);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GDATalent_Save(VMTalent_Archive item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceGDATalent.SaveTalentArchive(item);
                return Json(new { success = true, itemId = item.TALE_ARCH_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GDATalent_Destroy(VMTalent_Archive item)
        {

            if (item != null && ModelState.IsValid)
            {
                item = _serviceGDATalent.Delete(item);
                return Json(new { success = true, itemId = item.TALE_ARCH_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
    }
}