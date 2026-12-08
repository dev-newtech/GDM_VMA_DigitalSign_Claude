using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Oeuvre.Controllers
{
    public class OeuvreArchiveController : NeoController
    {
        private ServiceOeuvre _serviceOeuvre = null;
        private ServiceArchiveDocument _serviceArchiveDocument = null;

        public OeuvreArchiveController()
        {
            _serviceOeuvre = new ServiceOeuvre(CurrentUser);
            _serviceArchiveDocument = new ServiceArchiveDocument(CurrentUser);
        }

        public ActionResult OeuvreArchiveFinancement(decimal? idOeuvre, EnumListMode listMode = EnumListMode.ListOeuvreDocArchiveFinancement)
        {
            SetNavigationContext(listMode);
            VMOeuvre vmOeuvre = _serviceOeuvre.UneOeuvre(idOeuvre);
            return PartialView("OeuvreArchiveFinancement", vmOeuvre);
        }

        public ActionResult OeuvreArchive_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            decimal? idOeuvre = critere.CritereItemId;
            List<VMDocument_Archive_Financement> list = _serviceArchiveDocument.ArchiveFinancement_Document_List(idOeuvre);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult OeuvreArchive_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            decimal? idOeuvre = critere.CritereItemId;
            List<VMDocument_Archive_Financement> list = _serviceArchiveDocument.ArchiveFinancement_Document_List(idOeuvre);
            return GetJsonResult(list);
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult OeuvreArchive_Save([DataSourceRequest] DataSourceRequest dsRequest
            , VMDocument_Archive_Financement item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceArchiveDocument.ArchiveFinancement_Document_Save(item);
                ServiceArchiveDossier _serviceArchiveDossier = new ServiceArchiveDossier(CurrentUser);
                VMDossier_Archive_Financement dosArchFin = _serviceArchiveDossier.UnDossierFinancement(item.OEUV_ID);
                return Json(new { document = item, dossier = dosArchFin });
            }
           else
                return Json(new { success = false, errors = ModelState.ToNeoList() });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult OeuvreArchive_Destroy([DataSourceRequest] DataSourceRequest dsRequest
            , VMDocument_Archive_Financement item)
        {
            _serviceArchiveDocument.ArchiveFinancement_Document_Delete(item.DOAR_ID);
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }

    }
}