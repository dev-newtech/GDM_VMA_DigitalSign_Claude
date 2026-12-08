using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Contrats;
using Ngdm.App.Business.GDA;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Affaire.Controllers
{
    public class AffaireContratsController : NeoController
    {
        private ServiceContrat _serviceContrat = null;

        public AffaireContratsController()
        {
            _serviceContrat = new ServiceContrat(CurrentUser);
        }
        // GET: Affaire/AffaireContrats
        public ActionResult List(EnumListMode listMode = EnumListMode.ListContratAffaire)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }
        public ActionResult AffaireContrats_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMContrat> list = _serviceContrat.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            //return Json(result, JsonRequestBehavior.AllowGet);
            return GetJsonResult(result);
        }
        public ActionResult AffaireContrats_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMContrat> list = _serviceContrat.Liste(critere);
            return GetJsonResult(list);
        }
        public ActionResult ValeurModele(VMContrat contratAffaire)

        {
            VMContrat itemContrat = _serviceContrat.ValeurModele(contratAffaire);
            return Json(new { contratAffaire = itemContrat });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AffaireContrats_Save(VMContrat item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceContrat.SaveContrat(item);
                return Json(new { success = true, itemId = item.COTR_ID, data = item });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        public ActionResult AffaireContrats_GenererContrat(VMContrat contratAffaire)

        {
            bool result = _serviceContrat.GenererContrat(contratAffaire);
            return Json(new { success = result });
        }
        public ActionResult AffaireContrats_IsContratExisteDansGda(VMContrat contratAffaire)
        {
            ServiceDocumentArchive _serviceDocumentArchive = new ServiceDocumentArchive(CurrentUser);
            bool result = _serviceDocumentArchive.DocumentGdaExiste(contratAffaire.AFFA_ID, contratAffaire.COTY_CODE);
            return Json(new { success = result });
        }
        public ActionResult AffaireContrats_Destroy(VMContrat contratAffaire)
        {
            _serviceContrat.SuppressionContrat(contratAffaire);
            return Json(new { success = true });
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetDossierArchiveAffaire(decimal id)
        {
            ServiceDossierArchive _serviceDossierArchive = new ServiceDossierArchive(CurrentUser);
            VMDossier_Archive item = _serviceDossierArchive.GetDossierArchiveAffaire(CurrentUser.UserSocieteLoginCode, id);
            return Json(new { dataItem = item });
        }

        public JsonResult UploadLocalFileContrat(HttpPostedFileBase filesContrat, decimal idTalent, string nomFichierReseau)
        {
            if (filesContrat != null)
            {
                ServiceMandat _serviceMandat = new ServiceMandat(CurrentUser);
                bool result = _serviceMandat.RemplaceFichier(filesContrat, idTalent, nomFichierReseau);
                return Json(new { data = result }, "text/plain");
            }
            return Json(new { data = false }, "text/plain");
        }
        public JsonResult AffaireContrats_Mail(string[] lstIds)
        {
            if (lstIds != null)
            {
                _serviceContrat.SendMailContrat(lstIds);
                return Json(new { data = true });
            }
            else
                return Json(new { data = false });
        }

    }
}