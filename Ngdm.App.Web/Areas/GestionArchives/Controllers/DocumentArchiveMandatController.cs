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
using Ngdm.App.Business.Mandats;

namespace Ngdm.App.Web.Areas.GestionArchives.Controllers
{
    public class DocumentArchiveMandatController : NeoController
    {
        private ServiceDocumentArchive _serviceDocumentArchive = null;
        public DocumentArchiveMandatController()
        {
            _serviceDocumentArchive = new ServiceDocumentArchive(CurrentUser);
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListDocumentMandat, decimal? idTalent = null)
        {
            SetNavigationContext(listMode, idTalent);
            return PartialView("List");
        }
        public ActionResult DocumentArchiveMandat_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceDocumentArchive.ListeMandat(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }
        public ActionResult DocumentArchiveMandat_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceDocumentArchive.ListeMandat(critere);
            return GetJsonResult(list);
        }
        /// <summary>
        /// Classer 
        /// Propose la liste des mandats « normaux » du talent non déjà classé (*). 
        /// L’utilisateur peut (pas obligatoire) sélectionner un mandat. 
        /// Les données du mandat tombent dans le document mandat (Métier, 
        /// Date de début  Date de document).
        ///(*) Un champ classé au niveau du mandat sera renseigné dans la fiche mandat afin de ne pas récupérer plusieurs fois le même mandat.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DocumentArchiveMandat_Save(VMDocument_Archive_Mandat item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceDocumentArchive.SaveDocumentArchiveMandat(item);
                return Json(new { success = true, itemId = item.DOAR_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DocumentArchiveMandat_Destroy(VMDocument_Archive_Mandat item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceDocumentArchive.DeleteDocMandat(item);
                return Json(new { success = true, itemId = item.TALE_ARCH_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetListDocMandat(VMDossier_Archive item)
        {
            if (item != null && ModelState.IsValid)
            {
                VMSearchCritere critere = new VMSearchCritere();
                critere.CritereItemId = item.TALE_ARCH_ID;
                List<VMDocument_Archive_Mandat> listDocumentMandat = _serviceDocumentArchive.ListeMandat(critere);
                return Json(new { success = true, list = listDocumentMandat });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateDocumentNumeriseMandat(VMDocument_Archive_Mandat item)
        {
            ServiceMandat _serviceMandat = new ServiceMandat(CurrentUser);
            if (item != null)
            {
                _serviceDocumentArchive.MiseAJourArchiveMandat(item);
                if (item.MAND_ID != null)
                    _serviceMandat.UpdateMandatDateScannage(item.MAND_ID);

                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false });
            }

        }
        /// <summary>
        /// typeMand: chaine calculée dans viewmodelDocumentArchiveMandat.js
        ///       if (this.get('TYDM_CODE') == "AVT")  typeMand = "'SIG','AVT'";
        /// </summary>
        /// <param name="item"></param>
        /// <param name="typeMand"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetDocumentArchMandatByTaleSocTypDoc(VMDocument_Archive_Mandat item,string typeMand)
        {
            
            if (item != null)
            {
                item = _serviceDocumentArchive.GetDocumentArchMandatByTaleSocTypDoc(item, typeMand);
                return Json(new { success = true ,data= item });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

    }
}