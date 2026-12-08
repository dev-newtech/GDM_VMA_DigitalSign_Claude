using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.IO;
using Ngdm.App.ViewModels.Core;
using Newtonsoft.Json;
using System.Collections.Generic;
using Ngdm.App.Business.Messages;
using Ngdm.App.Enums.Business;
using Ngdm.App.Entities;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Web.ErrorHandler;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Core.RefData;
using System.Configuration;
using Ngdm.App.Extensions;
using Ngdm.App.Business.TalentDocuments;
using Ngdm.App.Tools;
using System.Threading.Tasks;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentDocumentsController : NeoController
    {
        private ServiceTalentDocument _serviceTalentDocument = null;
        public TalentDocumentsController()
        {
            _serviceTalentDocument = new ServiceTalentDocument(CurrentUser);
        }

        // GET: TalentList
        public ActionResult List(decimal idTalent, EnumListMode listMode = EnumListMode.ListTalentDocument)
        {
            SetNavigationContext(listMode, idTalent);
            return PartialView("List");
        }
        [AcceptVerbs(HttpVerbs.Post)]



        public ActionResult TalentDocuments_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            var list = _serviceTalentDocument.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            // return Json(result, JsonRequestBehavior.AllowGet);
            return GetJsonResult(result);
        }
        public ActionResult TalentDocuments_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMTalentDocument> list = _serviceTalentDocument.Liste(critere);
            return GetJsonResult(list);
        }

        public JsonResult TalentDocuments_Save(VMTalentDocument item)
        {

            if (item != null && ModelState.IsValid)
            {
                item = _serviceTalentDocument.SaveTalentDocument(item);

                return Json(new { success = true, itemId = item.TaleDoc_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }


        public JsonResult TalentDocuments_UploadFile(HttpPostedFileBase filesDocumentTalent, decimal? idTalent, string previousFileName)
        {
            try
            {
                if (filesDocumentTalent != null && idTalent != null)
                {
                    string folderName = ConfigurationManager.AppSettings["TalentDocsFolder"];
                    string folderFullPath = Server.MapPath(folderName);
                    if (Directory.Exists(folderFullPath) == false)
                    {
                        Directory.CreateDirectory(folderFullPath);
                    }
                    string folderTalent = Path.Combine(folderFullPath, idTalent.ToString());
                    // string folderTalentFullPath = Server.MapPath(folderTalent);
                    if (Directory.Exists(folderTalent) == false)
                    {
                        Directory.CreateDirectory(folderTalent);
                    }
                    string imgName = filesDocumentTalent.FileName;
                    // en mode modif , si le "talentDocument" a un document deja uploader
                    // on ecrase ce dernier et ajouter le nouveau document

                    if (!string.IsNullOrEmpty(previousFileName) && (System.IO.File.Exists(Path.Combine(folderTalent, previousFileName))))
                    {
                        System.IO.File.Delete(Path.Combine(folderTalent, previousFileName));
                    }

                    string imgPhysicalPath = Path.Combine(folderTalent, imgName);
                    if (System.IO.File.Exists(imgPhysicalPath))
                    {
                        System.IO.File.Delete(imgPhysicalPath);
                    }
                    filesDocumentTalent.SaveAs(imgPhysicalPath);
                    return Json(new { result = true }, "text/plain");
                }
                return Json(new { result = false }, "text/plain");
            }
            catch (System.Exception ex)
            {
                string strErreur = $"Erreur lors de l'upload ";
                ex.HandleException(CurrentUser.UserLogin, strErreur);
                return Json(new { result = false, errors = "Erreur lors de l'upload " });
            }
        }
        public void TalentDocuments_Download(decimal idTalentDocs)
        {
            try
            {
                string folderName = ConfigurationManager.AppSettings["TalentDocsFolder"];
                TalentDocument talentDoc = _serviceTalentDocument.GetTalentDocument(idTalentDocs);
                string folderFullPath = Server.MapPath(folderName);
                string folderTalent = Path.Combine(folderFullPath, talentDoc.TALE_ID.ToString());
                string filePdfPath = Path.Combine(folderTalent, $"{talentDoc.TaleDoc_Nom}");
                string downloadFileName = Path.GetFileName(filePdfPath);
                if (System.IO.File.Exists(filePdfPath) == false)
                {
                    Response.StatusCode = 404;
                    return;
                }
                Response.ContentType = talentDoc.TaleDoc_ContentType;
                Response.AppendHeader("Content-Disposition", $"attachment; filename={downloadFileName}");
                Response.TransmitFile(filePdfPath);
                Response.End();
            }
            catch (System.Exception ex)
            {
                string strErreur = $"Erreur lors du download : Document Talent ";
                ex.HandleException(CurrentUser.UserLogin, strErreur);
            }
        }
        public JsonResult TalentDocuments_Destroy(VMTalentDocument item)
        {
            try
            {
                if (item != null)
                {
                    item = _serviceTalentDocument.Delete(item);
                    if (!string.IsNullOrEmpty(item.TaleDoc_Nom))
                    {
                        string folderName = ConfigurationManager.AppSettings["TalentDocsFolder"];
                        string folderFullPath = Server.MapPath(folderName);
                        string folderTalent = Path.Combine(folderFullPath, item.TALE_ID.ToString());

                        string imgPhysicalPath = Path.Combine(folderTalent, item.TaleDoc_Nom);
                        if (System.IO.File.Exists(imgPhysicalPath))
                        {
                            System.IO.File.Delete(imgPhysicalPath);
                        }
                    }
                    return Json(new { success = true, itemId = item.TaleDoc_ID });
                }
                else
                {
                    return Json(new { success = false, errors = "Erreur lors du supression du document Talent!" });
                }
            }
            catch (System.Exception ex)
            {
                string strErreur = $"Erreur lors du supression du document Talent!";
                ex.HandleException(CurrentUser.UserLogin);
                return Json(new { success = false, errors = "Erreur lors du supression du document Talent!" });
            }
        }
        public async Task<JsonResult> TalentDocuments_SendMail(VMTalentDocument item)
        {
            try
            {
                if (item != null)
                {
                    string folderName = ConfigurationManager.AppSettings["TalentDocsFolder"];
                    string folderFullPath = Server.MapPath(folderName);
                    string folderTalentFullPath = Path.Combine(folderFullPath, item.TALE_ID.ToString());
                    if (Directory.Exists(folderTalentFullPath) == false)
                    {
                        return Json(new { success = false, errors = "Pas de document à envoyé pour ce talent !" });
                    }

                    // SST : 06/11/2020
                    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/854
                    //List<string> attachement = FileSytemTools.GetDirectoryFiles(folderTalentFullPath, "*.*");
                    //if (attachement.Any() == false)
                    //{
                    //    return Json(new { success = false, errors = "Aucun document trouvé" });
                    //}

                    string attachmentFilePath = Path.Combine(folderTalentFullPath, $"{item.TaleDoc_Nom}");
                    string attachmentFileName = Path.GetFileName(attachmentFilePath);
                    if (System.IO.File.Exists(attachmentFilePath) == false)
                    {
                        return Json(new { success = false, errors = $"Document {attachmentFileName} inexistant ou invalide." });
                    }
                    List<string> attachement = new List<string>() { attachmentFilePath };
                    string bodyMail = $"Bonjour,<br><br>Vous trouverez ci-dessous les documents talents.<br><P>Cordialement,<br><br>{CurrentUser.UserFirstName}  {CurrentUser.UserLastName}<br><br>{CurrentUser.UserSocieteLoginLibelle}";
                    string subjectMail = "Document Talent ";
                    string dest = CurrentUser.UserEmail;
                    await SmtpTools.SendMailAsync(dest, bodyMail, subjectMail, null, null, attachement);
                    return Json(new { success = true, itemId = item.TaleDoc_ID });
                }
                else
                {
                    return Json(new { success = false, errors = "Erreur lors de l'envoie du mail" });
                }
            }
            catch (System.Exception ex)
            {
                string strErreur = $"Erreur lors de l'envoie du mail document talent";
                ex.HandleException(CurrentUser.UserLogin, strErreur);
                return Json(new { success = false, errors = strErreur });
            }
        }
    }
}