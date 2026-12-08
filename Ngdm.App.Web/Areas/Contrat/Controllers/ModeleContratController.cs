using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Ngdm.App.Business.Contrats;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System.IO;

namespace Ngdm.App.Web.Areas.Contrat.Controllers
{
    public class ModeleContratController : NeoController
    {
        private ServiceModeleContrat _serviceModeleContrat = null;
        public ModeleContratController()
        {
            _serviceModeleContrat = new ServiceModeleContrat(CurrentUser);
        }
        // GET: Contrat/ModeleContrat

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ListModeleContrat(EnumListMode listMode = EnumListMode.ListModeleContrat)
        {
            SetNavigationContext(listMode);
            return PartialView("ListModeleContrat");
        }
        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }
        public ActionResult ModeleContrat_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMModele_Contrat> lstItem = _serviceModeleContrat.ModeleContrat_Liste(critere);
            DataSourceResult result = lstItem.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }
        public ActionResult ModeleContrat_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMModele_Contrat> list = _serviceModeleContrat.ModeleContrat_Liste(critere);
            return GetJsonResult(list);
        }
        public JsonResult ModeleContrat_Save(VMModele_Contrat item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceModeleContrat.ModeleContrat_Save(item);
                return Json(new { success = true, dataItem = item });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }
        [HttpPost]
        public JsonResult ModeleContrat_Destroy(VMModele_Contrat item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceModeleContrat.ModeleContrat_Destroy(item);
                return Json(new { success = true, itemId = item.MOCO_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        public JsonResult UploadLocalFile(HttpPostedFileBase fileUploadModeleContrat, VMModele_Contrat item)
        {
            if (fileUploadModeleContrat != null && item != null)
            {
                try
                {
                    _serviceModeleContrat.RemplaceFichier(fileUploadModeleContrat, item);
                    return Json(new { data = true }, "text/plain");
                }
                catch
                {
                    return Json(new { data = false }, "text/plain");
                }
            }
            return Json(new { data = false }, "text/plain");
        }
        public JsonResult DocumentModeleContratExiste(VMModele_Contrat item)
        {
            string virtualPath = string.Empty;
            bool fileExist = _serviceModeleContrat.DocumentModeleContratExiste(item);
            if (fileExist)
            {
                string rootVirtualPath = _serviceModeleContrat.GetVirtualCheminAccesModeleContrat(item);
                virtualPath = $"{rootVirtualPath}/{item.MOCO_NOM_WEB}";
            }
            return Json(new { success = fileExist, FullVirtualPathDoc = virtualPath });
        }
    }
}