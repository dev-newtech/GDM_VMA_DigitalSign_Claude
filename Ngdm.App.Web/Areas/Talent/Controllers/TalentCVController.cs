using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Ngdm.App.Business.Cv;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.ViewModels.SyncCV;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentCVController : NeoController
    {
        private ServiceReferenceCv _serviceReferenceCV = null;
        private ServiceTalent _serviceTalent = null;
        private ServiceCommun _serviceCommun = null;

        public TalentCVController()
        {
            _serviceReferenceCV = new ServiceReferenceCv(CurrentUser);
            _serviceTalent = new ServiceTalent(CurrentUser);
            _serviceCommun = new ServiceCommun(CurrentUser);
        }
        // GET: Talent/TalentCV
        public ActionResult List(EnumListMode listMode = EnumListMode.ListReferenceCV, decimal? idTalent = null)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            ViewBag.TalentFullName = _serviceTalent.GetTalentFullName(idTalent);
            ViewBag.CVRepris = _serviceReferenceCV.GetCvRepis(idTalent, CurrentUser.UserSocieteLoginCode);
            SetNavigationContext(listMode, idTalent);
            return View("Index");
        }

        public ActionResult TalentCV_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idTalent)
        {
            bool b1; // nous avons pas besoin de ce objet en OUT << pour cet appel >>!
            bool repris = false;
            List<VMReference_CV> list = _serviceReferenceCV.ListeReference(idTalent, CurrentUser.UserSocieteLoginCode, out b1, out repris);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);
        }

        public ActionResult TalentCV_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, decimal idTalent)
        {
            bool b1; // nous avons pas besoin de ce objet en OUT << pour cet appel >>!
            bool repris = false;
            List<VMReference_CV> list = _serviceReferenceCV.ListeReference(idTalent, CurrentUser.UserSocieteLoginCode, out b1, out repris);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentCV_Save([DataSourceRequest] DataSourceRequest dsRequest, VMReference_CV item)
        {
            #region ModelStateClear
            ModelState.Remove("RECV_DATE_RAFR");
            ModelState.Remove("RECV_DATE_IMPR");
            ModelState.Remove("RECV_DATE_WEB");
            ModelState.Remove("RECV_DATE_CREA");
            ModelState.Remove("RECV_DATE_MODI");
            #endregion
            if (item != null && ModelState.IsValid)
            {
                item = _serviceReferenceCV.Save(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentCV_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMReference_CV item)
        {
            _serviceReferenceCV.Delete(item.RECV_ID, item.TALE_ID.Value, item.OEUV_ID);
            return Json(new[] { item });
        }

        public ActionResult TalentCV_ChapitreMetier(string codeActivite, string categorieOeuvre)
        {
            Tuple<string, string> result = _serviceReferenceCV.GetChapitreAndSecteur(codeActivite, categorieOeuvre);
            return Json(new { chapitre = result.Item1, secteur = result.Item2 }, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentCV_SynchroniserCVTalent(decimal idTalent)
        {
            try
            {
                string filePdfPath = _serviceTalent.CreationCVHtml(idTalent, false, agentCode: null,  withRawHtml: true);
                _serviceTalent.TransfertCVWeb(idTalent, filePdfPath);
                return Json(new { success = true, message = "Le cv a été correctement transféré vers le serveur FTP ArtMedia. Il sera pris en compte automatiquement par la publication sur le site Internet." });
            }
            catch (System.Exception ex)
            {
                string strErreur = $"Erreur lors du transfert du cv vers le serveur FTP ArtMedia";
                ex.HandleException(CurrentUser.UserLogin, strErreur);
                strErreur += $"<p class=\"neoTextRed\">{ex.Message}</p>";
                HttpContext.Response.Write(strErreur);
                HttpContext.Response.Flush();
                HttpContext.Response.End();
                return Json(new { success = false, message = $"Erreur lors du transfert du cv vers le serveur FTP ArtMedia:{ex.Message}" });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public async Task<ActionResult> TalentCV_SynchroniserCVTalent_KARL(decimal idTalent)
        {
            return Json(new { success = false, message = $"Développement en cours pour upload du CV HTML / PDF vers le Site ArtMedia ...." });

            try
            {
                string accessToken = await GetToken();
                JObject obj = JObject.Parse(accessToken);
                //le nom de la proprieté token recuperé depuis nbcGed est "access_token"
#if DEBUG
                string oauthToken = (string)obj["access_token"];
#else
                string oauthToken = obj["token"].ToObject<string>();
#endif
                if (String.IsNullOrEmpty(oauthToken))
                {
#if DEBUG
                    string errorMsg = obj["error"].ToObject<string>();
#else
                 string errorMsg = obj["error_description"].ToObject<string>();
#endif
                    return Json(new { success = false, message = $"Erreur d'accès Api SyncCV: {errorMsg}" });
                }
                else
                {
#if DEBUG
                    string urlApiSyncCV = ConfigurationManager.AppSettings["apiSynchroCv_url_Data_Debug"];
#else
                    string urlApiSyncCV = ConfigurationManager.AppSettings["apiSynchroCv_url_Data"];
#endif
                    VMSyncCVApiExchange talentCV = _serviceReferenceCV.GetApiSyncCVObjectExchange(idTalent);
                    //Creation du vm pour sauvegarde dans la table Talent_CV_Synchro
                    VMTalent_CV_Synchro vmTalent_CV_Synchro = new VMTalent_CV_Synchro();

                    vmTalent_CV_Synchro.SynchCvMode = "Ngdm.App.Web";
                    vmTalent_CV_Synchro.SynchCvUser = CurrentUser.UserLogin;
                    vmTalent_CV_Synchro.SynchCvTaleId = idTalent;
                    vmTalent_CV_Synchro.SynchCvTaleArchId = talentCV.talent.archive_id;
                    vmTalent_CV_Synchro.SynchCvTaleFullName = $"{talentCV.talent.prenom} {talentCV.talent.nom}";
                    vmTalent_CV_Synchro.SynchCvNbAffaires = talentCV.affaires.Count;


                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Clear();
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + oauthToken);
                        string syncCvObjSerialized = JsonConvert.SerializeObject(talentCV);
                        var stringContent = new StringContent(syncCvObjSerialized, Encoding.UTF8, "application/json");
                        var response = await client.PostAsync(urlApiSyncCV, stringContent);
                        vmTalent_CV_Synchro.SynchCvJson = syncCvObjSerialized;
                        if (response.IsSuccessStatusCode)
                        {
                            var result_string = await response.Content.ReadAsStringAsync();
                            JObject resultJson = JObject.Parse(result_string);
                            string status = (string)resultJson["status"];
                            string msg = (string)resultJson["message"];
                            vmTalent_CV_Synchro.SynchCvSuccess = true;
                            vmTalent_CV_Synchro.SynchCvMessage = msg;
                            //save trace vmTalent_CV_Synchro
                            await _serviceReferenceCV.SaveTraceTalentCVSynchro(vmTalent_CV_Synchro);
                            return Json(new { success = status, message = msg });
                        }
                        else
                        {
                            vmTalent_CV_Synchro.SynchCvSuccess = false;
                            vmTalent_CV_Synchro.SynchCvMessage = response.ReasonPhrase;
                            //save trace vmTalent_CV_Synchro
                            await _serviceReferenceCV.SaveTraceTalentCVSynchro(vmTalent_CV_Synchro);
                            return Json(new { success = false, message = $"Erreur d'accès à Api SyncCV : {response.ReasonPhrase }" });
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                string strErreur = $"Erreur lors d'accès à Api SyncCV";
                ex.HandleException(CurrentUser.UserLogin, strErreur);
                strErreur += $"<p class=\"neoTextRed\">{ex.Message}</p>";
                HttpContext.Response.Write(strErreur);
                HttpContext.Response.Flush();
                HttpContext.Response.End();
                return Json(new { success = false, message = $"Erreur d'accès Api SyncCV:{ex.Message}" });
            }

        }
        private async Task<string> GetToken()
        {

#if DEBUG
            string urlApiSynchroCVToken = ConfigurationManager.AppSettings["apiSynchroCv_url_Token_Debug"];
            string userName = ConfigurationManager.AppSettings["apiSynchroCv_userName_Debug"];
            string password = ConfigurationManager.AppSettings["apiSynchroCv_password_Debug"];
#else
            string urlApiSynchroCVToken = ConfigurationManager.AppSettings["apiSynchroCv_url_Token"];
            string userName = ConfigurationManager.AppSettings["apiSynchroCv_userName"];
            string password = ConfigurationManager.AppSettings["apiSynchroCv_password"];
#endif
            using (var client = new HttpClient())
            {
#if DEBUG
                var requestParams = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("username", userName),
                new KeyValuePair<string, string>("password", password)
            };
#else
                var requestParams = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("email", userName),
                new KeyValuePair<string, string>("password", password)

            };
#endif
                var requestParamsFormUrlEncoded = new FormUrlEncodedContent(requestParams);
                var tokenServiceResponse = await client.PostAsync(urlApiSynchroCVToken, requestParamsFormUrlEncoded);
                var responseString = await tokenServiceResponse.Content.ReadAsStringAsync();
                return responseString;
            }
        }

        public FileResult TalentCV_VisualiserCvTalentPdf(decimal idTalent)
        {
            try
            {
                string filePdfPath = _serviceTalent.CreationCVHtml(idTalent, false, agentCode: null, withRawHtml: false);

                string downloadFileName = Path.GetFileName(filePdfPath);
                if (System.IO.File.Exists(filePdfPath))
                {
                    // https://stackoverflow.com/questions/3724278/asp-net-mvc-how-can-i-get-the-browser-to-open-and-display-a-pdf-instead-of-disp
                    Response.AppendHeader("Content-Disposition", $"inline; filename={downloadFileName}");
                    return File(fileName: filePdfPath, contentType: "application/pdf");
                }
                return null;
            }
            catch (System.Exception ex)
            {
                string strErreur = $"Erreur lors du visualisation TalentCV en pdf";
                ex.HandleException(CurrentUser.UserLogin, strErreur);
                return null;
            }
        }



        [HttpPost]
        public ActionResult TalentCV_SetReferenceCVRang(decimal itemToMoveId, decimal itemToReplaceId, string operation)
        {
            try
            {
                EnumListRowUpDown rangOperation;
                if (Enum.TryParse(operation.ToUpper(), out rangOperation))
                {
                    bool result = _serviceReferenceCV.SetReferenceCVRang(itemToMoveId, itemToReplaceId, rangOperation);
                    return Json(new { success = result }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, error = "Invalid operation" });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //Parametrage
        //Liste VMReference_CV_Tri_Chapitre
        public ActionResult TalentCVParametrage_chapitre_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idTalent)
        {
            List<VMReference_CV_Tri_Chapitre> list = _serviceReferenceCV.GetListCVTalentChapitre(idTalent);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult TalentCV_SetChapitreRang(int idChap, string operation)
        {
            try
            {
                EnumListRowUpDown rangOperation;
                if (Enum.TryParse(operation.ToUpper(), out rangOperation))
                {
                    bool result = _serviceReferenceCV.SetChapitreRang(idChap, rangOperation);
                    return Json(new { success = result }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, error = "Invalid operation" });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        //Liste Secteur_Activie

        public ActionResult TalentCVParametrage_SecteurActiv_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMReference_CV_Tri_Secteur> list = _serviceReferenceCV.GetListCVTalentSecteurActiv(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult TalentCVParametrage_Avance_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMReference_CV_Tri_Secteur_Chapitre> list = _serviceReferenceCV.GetListCVTalentChapitreSecteurActiv(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult TalentCV_SetParametrage_AvanceRang(int idParams, string operation)
        {
            try
            {
                EnumListRowUpDown rangOperation;
                if (Enum.TryParse(operation.ToUpper(), out rangOperation))
                {
                    bool result = _serviceReferenceCV.SetParamsAvanceRang(idParams, rangOperation);
                    return Json(new { success = result }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, error = "Invalid operation" });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult TalentCV_SetSecteurRang(int idRefSec, string operation)
        {
            try
            {
                EnumListRowUpDown rangOperation;
                if (Enum.TryParse(operation.ToUpper(), out rangOperation))
                {
                    bool result = _serviceReferenceCV.SetSecteurRang(idRefSec, rangOperation);
                    return Json(new { success = result }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, error = "Invalid operation" });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //Liste Categorie Oeuvre

        public ActionResult TalentCVParametrage_CateOeuvre_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idTalent)
        {
            List<VMCategorie_Oeuvre> list = _serviceReferenceCV.GetListCVTalentCateOeuvre(idTalent);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult TalentCV_SuppressionLogique(decimal idTalent, bool supp)
        {
            try
            {
                bool result = _serviceReferenceCV.SuppressionLogiqueTalentCV(idTalent, supp);
                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult TalentCV_ModifierParametrageAvance(decimal idTalent, bool pradv)
        {
            try
            {
                bool result = _serviceReferenceCV.ParametrageAvanceTalentCV(idTalent, pradv);
                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public bool TalentCV_GetTalentCVSupp(decimal talentID)
        {
            bool result = _serviceReferenceCV.GetTalentCVSupp(talentID);
            return result;
        }
        public ActionResult TalentCV_GetTalentCVIsSynchronised(decimal talentID)
        {
            //bool result = _serviceReferenceCV.GetTalentCVIsSynchronised(talentID);
            CheckTransfertCVWeb result = _serviceReferenceCV.TalentCvDoitEtreMisAjourSurLeWeb(talentID);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public bool TalentCV_GetTalentCVPramAdv(decimal talentID)
        {
            bool result = _serviceReferenceCV.GetTalentCVPramAdv(talentID);
            return result;
        }


    }
}