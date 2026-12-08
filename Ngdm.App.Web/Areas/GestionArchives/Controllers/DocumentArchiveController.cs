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
    public class DocumentArchiveController : NeoController
    {
        private ServiceDocumentArchive _serviceDocumentArchive = null;
        public DocumentArchiveController()
        {
            _serviceDocumentArchive = new ServiceDocumentArchive(CurrentUser);
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListDocumentAffaire, decimal? idTalent = null)
        {
            SetNavigationContext(listMode, idTalent);
            return PartialView("List");
        }
        public ActionResult DocumentArchive_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceDocumentArchive.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }
        public ActionResult DocumentArchive_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceDocumentArchive.Liste(critere);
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
        public JsonResult DocumentArchive_Save(VMDocument_Archive item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceDocumentArchive.SaveDocumentArchive(item);
                return Json(new { success = true, itemId = item });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DocumentArchive_Destroy(VMDocument_Archive item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceDocumentArchive.Delete(item);
                return Json(new { success = true, itemId = item.TALE_ARCH_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetList(VMDossier_Archive item)
        {
            if (item != null && ModelState.IsValid)
            {
                //voir avec sst : le tri qui est passé en dur
                List<VMDocument_Archive> listDocument = _serviceDocumentArchive.GetList(item.TALE_ARCH_ID, item.DOSS_RANG, 1);
                return Json(new { success = true, list = listDocument });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DocumentArchive_SupprimeDateClassDateNume(decimal? idAffaire, string typeDocument)
        {
            ServiceContrat _serviceContrats = new ServiceContrat(CurrentUser);
            if (idAffaire != null && string.IsNullOrEmpty(typeDocument) == false)
            {
                _serviceContrats.SupprimeDateClassDateNume(idAffaire, typeDocument);
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DocumentArchive_GetContrat(decimal? idAffaire, string typeDocument)
        {
            ServiceContrat _serviceContrats = new ServiceContrat(CurrentUser);
            if (idAffaire != null && string.IsNullOrEmpty(typeDocument) == false)
            {
                VMContrat item = _serviceContrats.GetContrat(idAffaire.GetDecimalValue(), typeDocument);
                return Json(new { success = true, dataItem = item });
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
        public JsonResult UpdateDocumentNumeriseAffaire(VMDocument_Archive item)
        {
            ServiceContrat _serviceContrats = new ServiceContrat(CurrentUser);
            if (item != null)
            {
                _serviceDocumentArchive.MiseAJourArchive(item);
                if (item.DOSS_AFFA_GDM == CST_Common.STI_OUI)
                    _serviceContrats.MiseContratGdm(item);

                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DocumentArchive_AfterCboTypeDocChanged(VMDocument_Archive item)
        {
            VMDataRule dataRule = new VMDataRule();
            if (item != null)
            {
                item = _serviceDocumentArchive.AfterCboTypeDocChanged(item, ref dataRule);
            }
            return Json(new { dataItem = item, dataRule = dataRule });
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult FindDocAttachedToContrat(VMDocument_Archive item)
        {
            ServiceContrat _serviceContrats = new ServiceContrat(CurrentUser);
            VMContrat vmContrat = _serviceContrats.FindDocAttachedToContrat(item);
            return GetJsonResult(data: vmContrat);
        }
    }
}