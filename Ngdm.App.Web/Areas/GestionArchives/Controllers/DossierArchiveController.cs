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
    public class DossierArchiveController : NeoController
    {
        private ServiceDossierArchive _serviceDossierArchive = null;
        
        public DossierArchiveController()
        {
            _serviceDossierArchive = new ServiceDossierArchive(CurrentUser);
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListDossierAffaire, decimal? idTalent = null)
        {
            SetNavigationContext(listMode, idTalent);
            return PartialView("List");
        }
        public ActionResult DossierArchive_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceDossierArchive.ListeDossAffaire(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }
        public ActionResult DossierArchive_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceDossierArchive.ListeDossAffaire(critere);
            return GetJsonResult(list);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DossierArchive_Save(VMDossier_Archive item)
        {
            if (item != null && ModelState.IsValid)
            {
                 item = _serviceDossierArchive.SaveDossierArchive(item);
                return Json(new { success = true, item = item});
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DossierArchive_Destroy(VMDossier_Archive item)
        {

            if (item != null && ModelState.IsValid)
            {
                  item = _serviceDossierArchive.Delete(item);
                return Json(new { success = true, itemId = item.TALE_ARCH_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        public ActionResult GetDossierMandat(decimal? idTalent = null)
        {
            VMDossier_Archive dossierMandat = _serviceDossierArchive.GetDossierMandat(idTalent);

            return PartialView("DossierMandat", dossierMandat);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RelantionAffaireDossierExiste(VMDossier_Archive item)
        {
                 item = _serviceDossierArchive.RelantionAffaireDossierExiste(item);
                return Json(new { data = item });
        }
    }
}