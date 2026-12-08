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
using Ngdm.App.Core.Security;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.Business.Contrats;
using Ngdm.App.Extensions;

namespace Ngdm.App.Web.Areas.GestionArchives.Controllers
{
    public class DocumentArchiveDecController : NeoController
    {
        private ServiceDocumentArchiveDec _serviceDocumentArchiveDec = null;
        private ServiceDossierArchive _serviceDossierArchive = null;

        public DocumentArchiveDecController()
        {
            _serviceDocumentArchiveDec = new ServiceDocumentArchiveDec(CurrentUser);
            _serviceDossierArchive = new ServiceDossierArchive(CurrentUser);

        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListDocumentDecompte, decimal? idTalent = null)
        {
            SetNavigationContext(listMode, idTalent);
            return PartialView("List");
        }
        public ActionResult DocumentArchiveDec_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMDocument_Archive_Decompte> list = _serviceDocumentArchiveDec.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }

        public ActionResult DocumentArchiveDec_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMDocument_Archive_Decompte> list = _serviceDocumentArchiveDec.Liste(critere);
            return GetJsonResult(list);
        }
        /// <summary>
        /// classer
        /// Lors de l’ajout d’un document dans la Gda, si le dossier est lié à une affaire 
        /// de la Gdm, le logiciel propose de reprendre un des documents de la Gdm.
        /// Si l’utilisateur accepte, toutes les infos du document de la Gdm sont
        /// reprises dans le document de la Gda(Type de document, Descriptif, 
        /// Date du document et le commentaire).
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DocumentArchiveDec_Save(VMDocument_Archive_Decompte item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceDocumentArchiveDec.SaveDocumentDecompte(item);
                return Json(new { success = true, dataItem = item });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DocumentArchiveDec_Destroy(VMDocument_Archive_Decompte item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceDocumentArchiveDec.Delete(item);
                return Json(new { success = true, itemId = item.TALE_ARCH_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        /// <summary>
        /// AjoutDocumentNumeriseAffaire  en vb 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateDocumentNumeriseDecompte(VMDocument_Archive_Decompte item)
        {
            ServiceContrat _serviceContrats = new ServiceContrat(CurrentUser);
            if (item != null)
            {
                _serviceDocumentArchiveDec.MiseAJourArchive(item);

                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false });
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetDossierArchiveDecompte(VMDecompte item)
        {
            if (item != null)
            {
                VMDossier_Archive vm = _serviceDossierArchive.GetDossierArchiveDecompte(item);
                return Json(new { success = true, data = vm });
            }
            else
                return Json(new { success = false, errors = ModelState.ToNeoList() });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddClasseur(string classeurCode)
        {
            if (string.IsNullOrEmpty(classeurCode) == false)
            {
                VMClasseur vm = _serviceDossierArchive.AjoutClasseur(classeurCode);
                return Json(new { success = true, dataItemID = vm.CLASS_ID });
            }
            else
                return Json(new { success = false, errors = ModelState.ToNeoList() });
        }
    }
}