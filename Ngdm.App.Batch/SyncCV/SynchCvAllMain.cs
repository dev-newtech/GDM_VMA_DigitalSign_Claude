using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Ngdm.App.Batch.Common;
using Ngdm.App.Business.Cv;
using Ngdm.App.Entities;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.SyncCV;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Batch.SyncCV
{
    public class SynchCvAllMain : BatchBase
    {

        private ServiceReferenceCv _serviceReferenceCv = null;
        private string _societeCode = null;
        private string urlApiSyncCV = null;
        private string urlApiSynchroCVToken = null;
        private string userName = null;
        private string password = null;
        private string oauthToken = null;
        private string synchroCv_SqlSource = null;

        public SynchCvAllMain(string sociCode) : base(sociCode, "SynchCvAll")
        {
            _societeCode = sociCode;
            _serviceReferenceCv = new ServiceReferenceCv(BatchUser);
            // Charger les données de paramétrage
            loadConfig();
        }


        private void loadConfig()
        {
#if DEBUG

            urlApiSyncCV = ConfigurationManager.AppSettings["apiSynchroCv_url_Data_Debug"];
            urlApiSynchroCVToken = ConfigurationManager.AppSettings["apiSynchroCv_url_Token_Debug"];
            userName = ConfigurationManager.AppSettings["apiSynchroCv_userName_Debug"];
            password = ConfigurationManager.AppSettings["apiSynchroCv_password_Debug"];
            synchroCv_SqlSource = ConfigurationManager.AppSettings["SynchroCv_SqlSource_Debug"];
#else
            urlApiSyncCV = ConfigurationManager.AppSettings["apiSynchroCv_url_Data"];
            urlApiSynchroCVToken = ConfigurationManager.AppSettings["apiSynchroCv_url_Token"];
            userName = ConfigurationManager.AppSettings["apiSynchroCv_userName"];
            password = ConfigurationManager.AppSettings["apiSynchroCv_password"];
            synchroCv_SqlSource = ConfigurationManager.AppSettings["SynchroCv_SqlSource"];
#endif
        }

        public async Task Process(DateTime execDate)
        {
            List<VMTalent> listTalent = new List<VMTalent>();
            List<VMReference_CV> listReferenceCV = new List<VMReference_CV>();
            int nbrTalent;
            int nbrTalentSynchronise = 0;
            int idxTalent = 0;

            LoggerTech.Info("************************************************************************");
            LoggerTech.Info("Start batch SynchCvAll ");
            Console.WriteLine("Start batch SynchCvAll ");
            try
            {
                //Récuperer la liste des talents à synchroniser  
                listTalent = GetListTalentCv();
                nbrTalent = listTalent.Count;
                LoggerTech.Info($"{nbrTalent} talents à synchroniser ");
                Console.WriteLine($"{nbrTalent} talents à synchroniser ");

                //Récuperer le token
                string accessToken = await GetToken();

                JObject obj = JObject.Parse(accessToken);

#if DEBUG
                //le nom de la proprieté token recuperé depuis nbcGed est "access_token"
                oauthToken = (string)obj["access_token"];
#else
                oauthToken = obj["token"].ToObject<string>();
#endif

                //Erreur lors de la récuperation du token
                if (String.IsNullOrEmpty(oauthToken))
                {
                    string errorMsg = null;
#if DEBUG
                    errorMsg = obj["error"].ToObject<string>();
#else
                    errorMsg = obj["error_description"].ToObject<string>();
#endif
                    LoggerTech.Error($"Error SynchCvAllMain  GetToken:  {errorMsg}");
                    return;
                }
                else
                {
                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Clear();
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + oauthToken);

                        //Creation du vm pour sauvegarde dans la table Talent_CV_Synchro
                        VMTalent_CV_Synchro vmTalent_CV_Synchro = new VMTalent_CV_Synchro();
                        vmTalent_CV_Synchro.SynchCvMode = "Ngdm.App.Batch";
                        vmTalent_CV_Synchro.SynchCvUser = BatchUser.UserLogin;

                        foreach (VMTalent vm in listTalent)
                        {
                            try
                            {
                                idxTalent++;

                                  //Recuperer l'objet à synchroniser
                                  VMSyncCVApiExchange talentCV = _serviceReferenceCv.GetApiSyncCVObjectExchange(vm.TALE_ID);
                                //Serialiser l'objet talentCv
                                string syncCvObjSerialized = JsonConvert.SerializeObject(talentCV);
                                var stringContent = new StringContent(syncCvObjSerialized, Encoding.UTF8, "application/json");
                                var response = await client.PostAsync(urlApiSyncCV, stringContent);

                                vmTalent_CV_Synchro.SynchCvTaleId = vm.TALE_ID;
                                vmTalent_CV_Synchro.SynchCvTaleArchId = talentCV.talent.archive_id;
                                vmTalent_CV_Synchro.SynchCvTaleFullName = vm.TalentFullName;
                                vmTalent_CV_Synchro.SynchCvNbAffaires = talentCV.affaires.Count;
                                vmTalent_CV_Synchro.SynchCvJson = syncCvObjSerialized;

                                if (response.IsSuccessStatusCode)
                                {
                                    var result_string = await response.Content.ReadAsStringAsync();
                                    JObject resultJson = JObject.Parse(result_string);
                                    string status = (string)resultJson["status"];
                                    string msg = (string)resultJson["message"];
                                    nbrTalentSynchronise++;

                                    vmTalent_CV_Synchro.SynchCvSuccess = true;
                                    vmTalent_CV_Synchro.SynchCvMessage = msg;
                                }
                                else
                                {
                                    vmTalent_CV_Synchro.SynchCvSuccess = false;
                                    vmTalent_CV_Synchro.SynchCvMessage = response?.ReasonPhrase;
                                }

                                if (vmTalent_CV_Synchro.SynchCvSuccess)
                                {
                                    LoggerTech.Info($"Talent {idxTalent}/{nbrTalent} - [{vm.TALE_ID}] \"{vmTalent_CV_Synchro?.SynchCvTaleFullName}\" : {vmTalent_CV_Synchro?.SynchCvNbAffaires} cv(s) successfully posted.");
                                    Console.WriteLine($"Talent {idxTalent}/{nbrTalent} - [{vm.TALE_ID}] \"{vmTalent_CV_Synchro?.SynchCvTaleFullName}\" : {vmTalent_CV_Synchro?.SynchCvNbAffaires} cv(s) successfully posted.");
                                }
                                else
                                {
                                    Console.WriteLine($"Talent [{vm.TALE_ID}] \"{vmTalent_CV_Synchro?.SynchCvTaleFullName}\" : SynchroCv failed. Check Sql table Talent_CV_Synchro for more details.");
                                    LoggerTech.Info($"Talent [{vm.TALE_ID}] \"{vmTalent_CV_Synchro?.SynchCvTaleFullName}\" : SynchroCv failed \n Check Sql table Talent_CV_Synchro for more details.");

                                }

                                await _serviceReferenceCv.SaveTraceTalentCVSynchro(vmTalent_CV_Synchro);

                            }
                            catch (System.Exception ex)
                            {
                                vmTalent_CV_Synchro.SynchCvSuccess = false;
                                vmTalent_CV_Synchro.SynchCvMessage = ex.Message;
                                Console.WriteLine($"Talent {idxTalent}/{nbrTalent} - [{vm.TALE_ID}] \"{vmTalent_CV_Synchro?.SynchCvTaleFullName}\" : SynchroCv failed. Check log for more details.");
                                LoggerTech.Error($"Talent {idxTalent}/{nbrTalent} - [{vm.TALE_ID}] \"{vmTalent_CV_Synchro?.SynchCvTaleFullName}\" : SynchroCv failed", ex);
                                await _serviceReferenceCv.SaveTraceTalentCVSynchro(vmTalent_CV_Synchro);
                                continue;
                            }
                        }
                    }
                    LoggerTech.Info($"{nbrTalentSynchronise} talents synchronisés parmi {nbrTalent} talents. Check Sql table Talent_CV_Synchro for more details ");

                }


                LoggerTech.Info("End batch SynchCvAll ");
            }
            catch (System.Exception ex)
            {
                LoggerTech.Error("Error SynchCvAllMain :  ", ex);
                return;
            }
        }


        private List<VMTalent> GetListTalentCv()
        {
            List<VMTalent> listTalent = null;
            string sbSql = string.Format(synchroCv_SqlSource, _societeCode);
            using (EFDbContext _context = new EFDbContext())
            {
                listTalent = _context.Database.SqlQuery<VMTalent>(sbSql)?.ToList();
                return listTalent;
            }
        }


        private async Task<string> GetToken()
        {

            try
            {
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
            catch (System.Exception e)
            {
                throw new System.Exception(e.Message);
            }
        }




    }
}
