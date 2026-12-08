using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Contrats;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentMandatsController : NeoController
    {
        private ServiceMandat _serviceMandat = null;


        public TalentMandatsController()
        {
            _serviceMandat = new ServiceMandat(CurrentUser);
        }
        // GET: Talent/TalentMandats
        public ActionResult List(EnumListMode listMode = EnumListMode.ListMandatsPourUnTalent)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
            //return RedirectToAction("List", "MandatsPourUnTalent", new { Area = "Mandat", listMode = EnumListMode.ListMandatsPourUnTalent, idItem = idTalent });
        }


        public ActionResult TalentMandats_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMMandat> list = _serviceMandat.ListeMandatsPourUnTalent(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            //return Json(result, JsonRequestBehavior.AllowGet);
            return GetJsonResult(result);
        }

        public ActionResult TalentMandats_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMMandat> list = _serviceMandat.ListeMandatsPourUnTalent(critere);
            return GetJsonResult(list);
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult TalentMandats_Save(VMMandat item)
        {
            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceMandat.ControleSaisieMandat(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceMandat.SaveMandat(item);

                    return Json(new { success = true, itemId = item.MAND_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

        public JsonResult TalentMandats_GenererContrat(VMMandat item)
        {
            bool result = false;
            if (item.MOCO_NOM != null)
            {
                ServiceMandat _serviceMandat= new ServiceMandat(CurrentUser);
                result = _serviceMandat.GenererContrat(item);
            }
            return Json(new { success = result });
        }

        public JsonResult DocumentContratExiste(string fileName, decimal idTalent)
        {
            ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
            string virtualPath = string.Empty;
            string codeClient = _serviceMandat.GetCodeClient(idTalent);
            string physicalPath = _serviceMandat.FolderTalentMandatPath(codeClient, fileName);
            bool fileExist = System.IO.File.Exists(physicalPath);
            if (fileExist)
            {
                virtualPath = _serviceMandat.FolderTalentMandatPath(codeClient, fileName, true);
            }
            return Json(new { success = fileExist, FullVirtualPathDoc = virtualPath });
        }

        public JsonResult UploadLocalFile(HttpPostedFileBase fileLocalMandat, decimal idTalent, string nomFichierReseau)
        {
            if (fileLocalMandat != null)
            {
                ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
                bool result = _serviceMandat.RemplaceFichier(fileLocalMandat, idTalent, nomFichierReseau);
                return Json(new { data = result }, "text/plain");
            }
            return Json(new { data = false }, "text/plain");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult TalentMandats_Destroy(VMMandat item)
        {
            if (item != null && ModelState.IsValid)
            {
                //Utiliser la meme fonction SupprimerMandatCreaInGDA developpé dans le serviceMandat
                _serviceMandat.SupprimerMandatCreaInGDA(item.MAND_ID);
                return Json(new { success = true, itemId = item.MAND_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult TalentMandats_GetDateTransfere(string codeSoci, decimal idTalent)
        {
            DateTime? dateTransfere = _serviceMandat.GetDateTransfere(codeSoci, idTalent);
            return Json(new { success = true, itemDate = dateTransfere });
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult TalentMandats_GetDocumentArchive(string codeSoci, decimal idMandat)
        {
            VMDocument_Archive_Mandat viewModel = null;
            if (codeSoci != null || idMandat != 0)
                viewModel = _serviceMandat.GetDocumentArchiveMandat(codeSoci, idMandat);
            if (viewModel == null)
                return Json(new { success = false, errors = "Pas de document Mandat correspondant" });
            else
                return Json(new { success = true, dataItem = viewModel });
        }

    }
}