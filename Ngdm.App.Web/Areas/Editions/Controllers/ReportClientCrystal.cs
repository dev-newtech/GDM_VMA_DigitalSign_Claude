using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Reports.ReportCompta;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Reports;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;


namespace Ngdm.App.Web.Areas.Editions.Controllers
{
    public partial class ReportClientController : NeoController
    {
        
        private SqlConnection _gdmSqlConnection;
        protected SqlConnection gdmSqlConnection
        {
            get
            {
                if (_gdmSqlConnection == null)
                {
                    string connectionString = ConfigurationManager.ConnectionStrings["NGDMART"].ConnectionString;
                    _gdmSqlConnection = new SqlConnection(connectionString);
                    _gdmSqlConnection.Open();
                }
                else if (_gdmSqlConnection.State != System.Data.ConnectionState.Open)
                {
                    _gdmSqlConnection.Open();
                }
                return _gdmSqlConnection;
            }
            
        }
        private TableLogOnInfo SetCrystalSqlConnection(CrystalDecisions.CrystalReports.Engine.Table table)
        {
            TableLogOnInfo tliCurrent = table.LogOnInfo;
            System.Data.SqlClient.SqlConnectionStringBuilder builder = new System.Data.SqlClient.SqlConnectionStringBuilder(this.AppDbConnectionString);
            tliCurrent.ConnectionInfo.ServerName = builder.DataSource;
            tliCurrent.ConnectionInfo.DatabaseName = builder.InitialCatalog;
            tliCurrent.ConnectionInfo.UserID = builder.UserID;
            tliCurrent.ConnectionInfo.Password = builder.Password;
            return tliCurrent;
        }

        // GET: Reports/Report
        /// <summary>
        /// Charger, générer, exporter en PDF  le report 
        /// Ensuite: 
        /// 1- Le transmettre dans le buffer de réponse
        /// ou
        /// 2- L'envoyer par mail
        /// </summary>
        /// <param name="reportConfig"></param>
        /// <param name="jsonCall"></param>
        /// <returns></returns>
        [HttpPost]
        public ReportConfig RenderCrystalReport(ReportConfig reportConfig = null)
        {
            try
            {
                ReportDocument rdCurrent = new ReportDocument();
                if (reportConfig == null)
                {
                    string reportConfigJsonData = Request.Form["reportConfig"];
                    var serializer = new JavaScriptSerializer();
                    reportConfig = (ReportConfig)serializer.Deserialize(reportConfigJsonData, typeof(ReportConfig));
                }
                reportConfig.success = false;

                // -------------------   Etape 1 :  Remplissage de la table Tampon des éditions ------------------- 
                ServiceEdition _serviceEdition = new ServiceEdition(CurrentUser);
                ServiceEditionStat _serviceEditionStat = null;

                if (reportConfig.getSTIParam("datestat") != "")
                {
                    _serviceEditionStat = new ServiceEditionStat(CurrentUser, reportConfig.getSTIParam("datestat"));
                    reportConfig = _serviceEditionStat.PrepareEditionAndFillDBTable(reportConfig);
                }
                else
                {
                    // -------------------   Etape 1 :  Remplissage de la table Tampon des éditions ------------------- 

                    reportConfig = _serviceEdition.PrepareEditionAndFillDBTable(reportConfig);
                }



                // -------------------   Etape 2 : Déterminer le chemin complet de l'édition ------------------- 
                string reportsPath = Path.Combine(AppRootPath, AppReportsPath, reportConfig.reportFolder, $"{reportConfig.reportName}.rpt");
                rdCurrent.Load(reportsPath);
                TableLogOnInfo tli = CrystalReportTools.GetCrystalSqlConnection(AppDbConnectionString);

                // -------------------   Etape 3 : Table source avec tri dynammique ------------------- 

                DataTable dtSource = getReportDataSource(rdCurrent, reportConfig);
                reportConfig = setReportDataSource(rdCurrent, reportConfig, dtSource);

                // ----------------------- Etape 4 : tester s'il ya des enregistrements dans TAMPON ---------------
                //par exemple dans les reports  : LettreRelanceContractant001, LettreRelanceContractant002
                if (reportConfig.nbTamponDataRows == 0)
                {
                    //pas d'elements dans lle TAMPON
                    string strErreur = $@"Edition <strong>{reportConfig?.reportName}:</strong>";
                    strErreur += $"<p class=\"neoTextRed\">Aucun enregistrement à éditer</p>";
                    if (reportConfig.jsonCall == false)
                    {
                        HttpContext.Response.Write(strErreur);
                        HttpContext.Response.Flush();
                        HttpContext.Response.End();
                    }
                    else
                    {
                        reportConfig.jsonMessage = strErreur;
                    }
                    reportConfig.success = false;
                    return reportConfig;
                }

                // -------------------   Etape 5 : Connexion des tables ------------------- 
                foreach (CrystalDecisions.CrystalReports.Engine.Table tbCurrent in rdCurrent.Database.Tables)
                {
                    tbCurrent.ApplyLogOnInfo(tli);
                }

                // -------------------   Etape 5 : Paramètres d'affichage ------------------- 
                setReportParams(rdCurrent, reportConfig);


                // ----------------------- tester s'il ya mailing ---------------
                CrystalDecisions.Shared.ExportFormatType _exportType;
                if (Enum.TryParse(reportConfig.reportExportFormat, out _exportType) == false)
                    _exportType = CrystalDecisions.Shared.ExportFormatType.PortableDocFormat;

                // SST  / AFA : 10/05/2018
                // Fiche 335
                string customFullExcelFilePath = "";

                if (_exportType == ExportFormatType.Excel)
                {
                    // Récupérer liste des editions sur lesquelles activer l'export Excel personnalisé
                    string customExcelExportRpt = ConfigurationManager.AppSettings["CustomExcelExportRpt"];
                    if (customExcelExportRpt.ToLower().Contains($"{reportConfig.reportName.ToLower()};"))
                    {
                        // SST : 07/10/2019
                        // Dans ce cas, on fait un export customisé en C#
                        // Préparer les noms de colonne et leur type de données
                        List<KeyValuePair<string, string>> columns = getColumnsForReport(reportConfig.reportName);

                        // Export Excel personnalisé
                        _serviceEdition.SaveExcelCustom(reportConfig.reportKendoTitle, dtSource,
                            reportConfig.reportName, columns, ref customFullExcelFilePath);
                    }
                    else
                    {
                        // SST : 07/10/2019
                        // Dans ce cas, on fait un export excel natif de Crystal
                        string excelReportPath = _serviceEdition.SaveReportFile(rdCurrent, reportConfig,
                        _exportType);
                        RenderExcel(Response, excelReportPath);
                        // -------------------  Etape 7 : Traitement POST Edition ------------------- 
                        majDataAfterEdition(reportConfig);
                        reportConfig.success = true;
                        return reportConfig;
                    }
                }

                if (customFullExcelFilePath == "")
                {
                    //MCA 03/10/2018 :  fiche 643 enoyer par mail 
                    // et afficher l'edition au mm temps 03/10/2018
                    switch (reportConfig.reportName)
                    {
                        // Avec l'envoi de l'edition ,attacher les documents talents correspondantes
                        // affecter "AvecMailing" à true coté serveur
                        // pour ne pas empécher l'edition de s'ouvrir 
                        // le but c'est d'envoyer le mail et display l'edition dans le navigateur 
                        case "EditFicheTalents 001":
                        case "EditFicheTalents 002":
                        //NBA: le 27/06/2019 fiche 789
                        case "EditFicheTalents 004":
                            Response.Buffer = false;
                            Response.ClearContent();
                            Response.ClearHeaders();
                            string pdfReportPath = _serviceEdition.SaveReportFile(rdCurrent, reportConfig, _exportType);
                            Response.ContentType = "application/pdf";
                            Response.TransmitFile(pdfReportPath);

                            reportConfig.reportParams.Add(
                                  new VMReportParam
                                  {
                                      paramName = "AvecMailing",
                                      paramValue = "true",
                                      stiParam = "AvecMailing"
                                  });
                            break;
                        case "FicheNoteDroitAuteur":
                            Response.Buffer = false;
                            Response.ClearContent();
                            Response.ClearHeaders();
                            pdfReportPath = _serviceEdition.SaveReportFile(rdCurrent, reportConfig, _exportType);
                            Response.ContentType = "application/pdf";
                            Response.TransmitFile(pdfReportPath);

                            reportConfig.reportParams.Add(
                                  new VMReportParam
                                  {
                                      paramName = "AvecMailing",
                                      paramValue = "true",
                                      stiParam = "AvecMailing"
                                  });
                            break;
                    }
                    #region defaultExport
                    if (reportConfig.getSTIParam("AvecMailing").GetBoolValue() == true)
                    {
                        // MCA 03/10/2018 --> suite à l'evolution 643 
                        // attacher les Document talents avec l'edition 
                        reportConfig = PrepareDocumentTalentForSend(reportConfig);
                        _serviceEdition.SaveAndSendReportFile(rdCurrent, reportConfig, _exportType);


                    }
                    else
                    {

                        // -------------------  Etape 6 : Export PDF ------------------- 
                        Response.Buffer = false;
                        Response.ClearContent();
                        Response.ClearHeaders();
                        //rdCurrent.ExportToHttpResponse(_exportType, System.Web.HttpContext.Current.Response, false, reportConfig?.reportName);
                        // SST et AFA 21/05/2018
                        // Apparemment, cette exception est liée à l'export
                        // Http Response de Crystal Engine
                        #region exceptionCrystalHttpExport
                        /*
                                    System.Web.HttpException:
                                      at System.Web.Hosting.IIS7WorkerRequest.RaiseCommunicationError (System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a)
                                      at System.Web.Hosting.IIS7WorkerRequest.ExplicitFlush (System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a)
                                      at System.Web.HttpResponse.Flush (System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a)
                                      at System.Web.HttpResponse.Flush (System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a)
                                      at System.Web.HttpWriter.WriteFromStream (System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a)
                                      at System.Web.HttpResponseStream.Write (System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a)
                                      at CrystalDecisions.Shared.SharedUtils.WriteToResponse (CrystalDecisions.Shared, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304)
                                      at CrystalDecisions.CrystalReports.Engine.ReportDocument.ExportToHttpResponse (CrystalDecisions.CrystalReports.Engine, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304)
                                      at CrystalDecisions.CrystalReports.Engine.ReportDocument.ExportToHttpResponse (CrystalDecisions.CrystalReports.Engine, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304)
                                      at Ngdm.App.Web.Areas.Editions.Controllers.ReportClientController.RenderCrystalReport (Ngdm.App.Web, Version=2.7.2.0, Culture=neutral, PublicKeyToken=nullNgdm.App.Web, Version=2.7.2.0, Culture=neutral, PublicKeyToken=null: D:\Projets\NGDM\Ngdm.App\Ngdm.App.Web\Areas\Editions\Controllers\ReportClientCrystal.csNgdm.App.Web, Version=2.7.2.0, Culture=neutral, PublicKeyToken=null: 152)
                        */
                        #endregion

                        string pdfReportPaths = _serviceEdition.SaveReportFile(rdCurrent, reportConfig, _exportType);
                        Response.ContentType = "application/pdf";
                        Response.TransmitFile(pdfReportPaths);
                        string localPathReport = Path.GetDirectoryName(pdfReportPaths);
                        // -------------------  Etape 7 : Traitement POST Edition ------------------- 
                        majDataAfterEdition(reportConfig);

                        //NBA LE 04/10/2024 Enregistrement des brouillons dans le repertoire compta

                        string comptaCsvFolderCopyUnc = @ConfigurationManager.AppSettings["ComptaListeEcrituresFolder"];
                        string ComptaUserAccess = ConfigurationManager.AppSettings["ComptaUserAccess"];
                        string ComptaPwdAccess = ConfigurationManager.AppSettings["ComptaPwdAccess"];
                        string comptaPdfFolderCopyUnc = @Path.Combine(ConfigurationManager.AppSettings["ComptaListeEcrituresFolder"], "Brouillons");
                        if (reportConfig.reportName == "EditListeEcriture")
                        { 
                            if (CurrentUser.UserLogin == "STI")
#if DEBUG
                                comptaPdfFolderCopyUnc = @"\\DESKTOP-I1AGU18\Shared\SST"; // Poste de christine vma139
#else
                        comptaCsvFolderCopyUnc = @"\\192.44.1.124\EBP\NBA TEST"; // Poste de christine vma139
#endif
                            

                            if (!string.IsNullOrEmpty(comptaPdfFolderCopyUnc))
                            {
                                //string copyPath = @Path.Combine(comptaPdfFolderCopyUnc, "ListeEcriture du " + DateTime.Today.Day + "-" + DateTime.Today.Month + "-" + DateTime.Today.Year + " a" + DateTime.Now.Hour + "h" + DateTime.Now.Minute + ".pdf");
                                string localFileReport = @Path.Combine(localPathReport, "ListeEcriture du " + DateTime.Today.Day + "-" + DateTime.Today.Month + "-" + DateTime.Today.Year + " a" + DateTime.Now.Hour + "h" + DateTime.Now.Minute + ".pdf");
                               
                                try
                                {
                                    if (System.IO.File.Exists(pdfReportPaths))
                                    {
                                        System.IO.File.Copy(pdfReportPaths, localFileReport);
                                        System.IO.File.Delete(pdfReportPaths);
                                    }

                                    bool success = NetworkAccess.CopyFileToNetworkFolder(comptaPdfFolderCopyUnc, ComptaUserAccess, ComptaPwdAccess, localFileReport);
                                    if (success)
                                    {
                                        if (System.IO.File.Exists(localFileReport))
                                        {
                                            System.IO.File.Delete(localFileReport);
                                        }
                                        Console.WriteLine("Fichier copié avec succès.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Échec de la copie du fichier.");
                                    }
                                    
                                    


                                    //if (System.IO.File.Exists(copyPath))
                                    //    System.IO.File.Delete(copyPath);
                                    //System.IO.File.Copy(pdfReportPaths, @copyPath);

                                }
                                catch (System.Exception exFs)
                                {
                                    string strErreur = $"RenderCrystalReport : Erreur lors de copie de l'édition <strong>{reportConfig?.reportName}";
                                    exFs.HandleException(userLogin: CurrentUser.UserLogin, message: strErreur);
                                }
                            }
                        }
                    }
                    #endregion
                }
                else
                { // export custom
                    if (reportConfig.getSTIParam("AvecMailing").GetBoolValue() == true)
                    {
                        _serviceEdition.SendReportFile(reportConfig, customFullExcelFilePath);
                    }
                    else
                    {
                        RenderExcel(Response, customFullExcelFilePath);
                        // -------------------  Etape 7 : Traitement POST Edition ------------------- 
                        majDataAfterEdition(reportConfig);
                    }
                }

                reportConfig.success = true;
                return reportConfig;

            }
            catch (System.Exception ex)
            {
                string errorHeader = $"RenderCrystalReport : Erreur lors du chargement de l'édition : \"{reportConfig?.reportName}\"";
                string errorDetails = ex.HandleException(userLogin: CurrentUser.UserLogin, message: errorHeader);
                if (reportConfig.jsonCall == false)
                {
                    HttpContext.Response.Write(errorHeader);
                    HttpContext.Response.Write(errorDetails);
                    HttpContext.Response.Flush();
                    HttpContext.Response.End();
                }
                else
                {
                    reportConfig.jsonMessage = $"{errorHeader}{errorDetails}";
                }
                reportConfig.success = false;
                return reportConfig;
            }
        }

       

        private void RenderExcel(HttpResponseBase resp, string filePath)
        {
            Response.Buffer = false;
            byte[] result = null;
            Response.ClearContent();
            Response.ClearHeaders();
            string extension = System.IO.Path.GetExtension(filePath).ToLower();
            switch (extension)
            {
                case ".xls":
                    result = ExcelTools.GetFileBytes(filePath);
                    Response.ContentType = "application/vnd.ms-excel";
                    break;
                case ".xlsx":
                    result = ExcelTools.GetExcelFileBytes(filePath);
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
            }

            Response.BinaryWrite(result);
        }

        private ReportConfig PrepareDocumentTalentForSend(ReportConfig reportConfig)
        {
            ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
            List<string> attachement = null;
            #region
            switch (reportConfig.reportName)
            {
                case "EditFicheTalents 001":
                case "EditFicheTalents 002":
                //NBA: le 27/06/2019 fiche 789
                case "EditFicheTalents 004":
                    string folderName = ConfigurationManager.AppSettings["TalentDocsFolder"];
                    string folderFullPath = Server.MapPath(folderName);
                    string idTalent = serviceTalent.GetTalentByNomEtPrenom(reportConfig.getSTIParam("paramNomTalent"), reportConfig.getSTIParam("paramPrenomTalent")).TALE_ID.ToString();
                    string folderTalentFullPath = Path.Combine(folderFullPath, idTalent);
                    if (Directory.Exists(folderTalentFullPath))
                        attachement = FileSytemTools.GetDirectoryFiles(folderTalentFullPath, "*.*");

                    break;
            }
            #endregion
            reportConfig.reportParams.Add(
           new VMReportParam
           {
               paramName = "listDocumentTalentAttachement",
               paramListValue = attachement,
               stiParam = "listDocumentTalentAttachement"
           });
            return reportConfig;
        }

        private List<KeyValuePair<string, string>> getColumnsForReport(string reportName)
        {
            List<KeyValuePair<string, string>> columns = new List<KeyValuePair<string, string>>();
            switch (reportName)
            {
                case "EditEcheFactImpay1":
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT10", "Code et Nom Contractant"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT2", "Code et Libellé de l'Affaire"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT3", "Code et Pseudo Talent"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM4", "N° Rang"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT29", "Libellé de l'échéance"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_DATE6", "Date exigibilité"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT13", "Ref ou Facture  "));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM14", "Solde de TTC"));

                    columns.Add(new KeyValuePair<string, string>("TAMP_DATE7", "Date Facture Comm"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_DATE1", "Date exigibilité comm"));

                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT9", "Ref Facture Comm"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM13", "Commissions dues TTC"));

                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT4", "Type Rému"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT5", "Type Eche"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT6", "Code Ag"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT7", "Code CPT"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT8", "Tel du Contractant"));
                    break;
                case "EditEcheFactImpay2":

                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT10", "Code et Nom Contractant"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT2", "Code et Libellé de l'Affaire"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT3", "Code et Pseudo Talent"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_DATE7", "Date exigibilité"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_DATE1", "Date Facture"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM4", "N° Rang"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT29", "Libellé de l'échéance"));
                    //à voir avec SST
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM11", "Attendu_H.T"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM12", "Attendu_TVA"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM13", "Attendu_TTC"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT13", "Ref Facture Cions"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM13", "Solde de TTC"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT4", "Type Rému"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT5", "Type Eche"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT6", "Code Ag"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT7", "Code CPT"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT8", "Tel du Contractant"));
                    break;
                case "EditEcheFactImpay3":
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT10", "Code et Nom Contractant"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT2", "Code et Libellé de l'Affaire"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT3", "Code et Pseudo Talent"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_DATE6", "Date exigibilité"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM4", "N° Rang"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT29", "Libellé de l'échéance"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_DATE1", "Date Facture "));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT13", "Ref ou Facture  "));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM14", "Rémunération Brute / TTC Talent"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM16", " Montant Brut / TTC Payé"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_NUM14", " Total BrutT/TTC Impayé"));

                    //columns.Add(new KeyValuePair<string, string>("TAMP_DATE6", "Date exigibilité comm"));

                    //columns.Add(new KeyValuePair<string, string>("TAMP_TEXT9", "Ref Facture Comm"));
                    //columns.Add(new KeyValuePair<string, string>("TAMP_NUM13", "Commissions dues TTC"));

                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT4", "Type Rému"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT5", "Type Eche"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT6", "Code Ag"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT7", "Code CPT"));
                    columns.Add(new KeyValuePair<string, string>("TAMP_TEXT8", "Tel du Contractant"));
                    break;

                default:
                    break;
            }
            return columns;
        }

        /// <summary>
        /// AFA 03/11/2017 : sert seulement a remplir la tables TAMPON et renoive une liste de talent ID
        /// </summary>
        /// <param name="reportConfig"></param>
        /// <returns>reportConfig</returns>
        [HttpPost]
        public JsonResult PrepareEditionAndFillDBTable(ReportConfig reportConfig = null)
        {
            try
            {
                ReportDocument rdCurrent = new ReportDocument();
                if (reportConfig == null)
                {
                    string reportConfigJsonData = Request.Form["reportConfig"];
                    var serializer = new JavaScriptSerializer();
                    reportConfig = (ReportConfig)serializer.Deserialize(reportConfigJsonData, typeof(ReportConfig));
                }

                // -------------------   Etape 1 :  Remplissage de la table Tampon des éditions ------------------- 
                ServiceEdition _serviceEdition = new ServiceEdition(CurrentUser);
                reportConfig = _serviceEdition.PrepareEditionAndFillDBTable(reportConfig);
            }
            catch (System.Exception ex)
            {
                return Json(reportConfig);
            }
            return Json(reportConfig);
        }

        /// <summary>
        /// AFA 03/11/2017 : sert seulement a afficher 
        /// une edition sans remplir la table TAMPON 
        /// (a utiliser dans le cas d'attaquer PrepareEditionAndFillDBTable directement depuis JS)
        /// </summary>
        /// <param name="reportConfig"></param>
        /// <returns>reportConfig</returns>
        [HttpPost]
        public bool DisplayReportCrystalRender(ReportConfig reportConfig = null)
        {
            try
            {
                ReportDocument rdCurrent = new ReportDocument();
                if (reportConfig == null)
                {
                    string reportConfigJsonData = Request.Form["reportConfig"];
                    var serializer = new JavaScriptSerializer();
                    reportConfig = (ReportConfig)serializer.Deserialize(reportConfigJsonData, typeof(ReportConfig));
                }
                // -------------------   Etape 1 : Déterminer le chemin complet de l'édition ------------------- 
                ServiceEdition _serviceEdition = new ServiceEdition(CurrentUser);
                string reportsPath = Path.Combine(AppRootPath, AppReportsPath, reportConfig.reportFolder, $"{reportConfig.reportName}.rpt");
                rdCurrent.Load(reportsPath);
                TableLogOnInfo tli = CrystalReportTools.GetCrystalSqlConnection(AppDbConnectionString);

                // -------------------   Etape 2 : Table source avec tri dynammique ------------------- 
                DataTable dtSource = getReportDataSource(rdCurrent, reportConfig);
                reportConfig = setReportDataSource(rdCurrent, reportConfig, dtSource);


                // ----------------------- Etape 3 : tester s'il ya des enregistrements dans TAMPON ---------------
                //par exemple dans les reports  : LettreRelanceContractant001, LettreRelanceContractant002
                if (reportConfig.nbTamponDataRows == 0)
                {
                    //pas d'elements dans lle TAMPON
                    string strErreur = $@"Edition <strong>{reportConfig?.reportName}:</strong>";
                    strErreur += $"<p class=\"neoTextRed\">Aucun enregistrement à éditer</p>";
                    HttpContext.Response.Write(strErreur);
                    HttpContext.Response.Flush();
                    HttpContext.Response.End();
                    return false;
                }

                // -------------------   Etape 4 : Connexion des tables ------------------- 
                foreach (CrystalDecisions.CrystalReports.Engine.Table tbCurrent in rdCurrent.Database.Tables)
                {
                    tbCurrent.ApplyLogOnInfo(tli);
                }

                // -------------------   Etape 5 : Paramètres d'affichage ------------------- 
                setReportParams(rdCurrent, reportConfig);
                // ----------------------- tester s'il ya mailing ---------------
                if (reportConfig.getSTIParam("AvecMailing").GetBoolValue() == true)
                {
                    _serviceEdition.SaveAndSendReportFile(rdCurrent, reportConfig);
                }
                else
                {

                    // -------------------  Etape 6 : Export PDF ------------------- 
                    Response.Buffer = false;
                    Response.ClearContent();
                    Response.ClearHeaders();

                    rdCurrent.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat
                        , System.Web.HttpContext.Current.Response, false, reportConfig?.reportName);

                    // -------------------  Etape 7 : Traitement POST Edition ------------------- 
                    majDataAfterEdition(reportConfig);

                }

                return true;

            }
            catch (System.Exception ex)
            {
                string strErreur = $"DisplayReportCrystalRender : Erreur lors du chargement de l'édition <strong>{reportConfig?.reportName}";
                ex.HandleException(CurrentUser.UserLogin, strErreur);
                return false;
            }
        }
        [HttpPost]
        public JsonResult SaveCrystalReportAsPdf(ReportConfig reportConfig)
        {
            // SST et YTR 08/08/2018
            // pour ne plus écrire dans le flux response HTTP
            // si l'appelelant est $.post (json)
            reportConfig.jsonCall = true;
            reportConfig = RenderCrystalReport(reportConfig);
            return Json(new { success = reportConfig.success, message = reportConfig.jsonMessage });
        }

        private void majDataAfterEdition(ReportConfig reportConfig)
        {
            ServiceEdition _serviceEdition = new ServiceEdition(CurrentUser);

            switch (reportConfig.reportName)
            {
                case "AvisEnvoiCNE":
                case "AvisEnvoiCNE001":
                case "AvisEnvoiCNE002":
                //NBA: le 27/06/2019 fiche 789
                case "AvisEnvoiCNE004":
                case "AvisEnvoiREV":
                case "AvisEnvoiVDC":
                case "AvisEnvoiVDC001":
                case "AvisEnvoiVDC002":
                //NBA: le 27/06/2019 fiche 789
                case "AvisEnvoiVDC004":
                case "AvisEnvoiEDT":
                case "AvisEnvoiEDT001":
                case "AvisEnvoiEDT002":
                //NBA: le 27/06/2019 fiche 789
                case "AvisEnvoiEDT004":

                    _serviceEdition.majDataAfterEdition(reportConfig);
                    break;
                case "EditRemiseCheque":
                    _serviceEdition.ModifEtatRemiseCheque(reportConfig);
                    break;
            }
        }

        private ReportConfig setReportDataSource(ReportDocument rdCurrent, ReportConfig reportConfig, DataTable dtSource)
        {
            reportConfig.nbTamponDataRows = dtSource.Rows.Count;
            rdCurrent.Database.Tables[dtSource.TableName].SetDataSource(dtSource);
            return reportConfig;
        }

        /// <summary>
        /// Tri des enregistrements sur la table Tampon déjà remplie
        /// </summary>
        /// <param name="rdCurrent"></param>
        /// <param name="reportConfig"></param>
        private DataTable getReportDataSource(ReportDocument rdCurrent, ReportConfig reportConfig)
        {
            string sqlQuery = "";
            sqlQuery = $"SELECT * FROM TAMPON_EDITION WHERE TAMP_OPER_CODE ='{CurrentUser.UserLogin}' ";
            sqlQuery += $" AND TAMP_TYPE =  '{reportConfig.reportAppCode}' ";
            switch (reportConfig.reportName)
            {
                case "EditCumulImpayesContractant":
                    int triOption = reportConfig.getSTIParam("tri").GetIntValue();
                    switch (triOption)
                    {
                        case 0:
                            sqlQuery += " ORDER BY TAMP_TEXT1 ASC ";
                            break;
                        case 1:
                            sqlQuery += " ORDER BY TAMP_NUM2 ASC ";
                            break;
                        case 2:
                            sqlQuery += " ORDER BY TAMP_NUM2 DESC ";
                            break;
                        case 3:
                            sqlQuery += " ORDER BY TAMP_NUM3 ASC ";
                            break;
                        case 4:
                            sqlQuery += " ORDER BY TAMP_NUM3 DESC ";
                            break;
                        case 5:
                            sqlQuery += " ORDER BY TAMP_NUM1 ASC ";
                            break;
                        default:
                            break;
                    }
                    break;
                case "EditEcheFacture1":
                    sqlQuery += " ORDER BY TAMP_DATE1, TAMP_TEXT10, TAMP_NUM1, TAMP_TEXT6, TAMP_TEXT3 ";
                    break;
                case "EditEcheFacture2":
                    sqlQuery += " ORDER BY TAMP_NUM1, TAMP_TEXT3, TAMP_DATE1, TAMP_TEXT10, TAMP_TEXT6 ";
                    break;
                case "EditEcheFacture3":
                    sqlQuery += " ORDER BY TAMP_TEXT10, TAMP_NUM1, TAMP_DATE1, TAMP_TEXT3, TAMP_TEXT6 ";
                    break;
                case "EditEcheFacture4":
                    sqlQuery += " ORDER BY TAMP_TEXT6, TAMP_TEXT3, TAMP_NUM1, TAMP_DATE1, TAMP_TEXT10 ";
                    break;
                case "EditionRib":
                    sqlQuery += " ORDER BY TAMP_TEXT5 desc, TAMP_TEXT1 , TAMP_TEXT2";
                    break;

                case "EditEcheFactImpay1":
                case "EditEcheFactImpay2":
                case "EditEcheFactImpay3":
                    sqlQuery += " ORDER BY TAMP_NUM3,TAMP_NUM1,TAMP_NUM2,TAMP_TEXT5,TAMP_TEXT6,TAMP_NUM4";
                    break;
                case "EditEcheFactImpay1ParCompt":
                case "EditEcheFactImpay2ParCompt":
                case "EditEcheFactImpay3ParCompt":
                    sqlQuery += " ORDER BY TAMP_TEXT7,TAMP_NUM3,TAMP_NUM1,TAMP_NUM2,TAMP_TEXT5,TAMP_TEXT6,TAMP_NUM4";
                    break;
                case "EditEcheFactImpay1ParTypeEche":
                case "EditEcheFactImpay2ParTypeEche":
                case "EditEcheFactImpay3ParTypeEche":
                    sqlQuery += " ORDER BY TAMP_TEXT5,TAMP_NUM3,TAMP_NUM1,TAMP_NUM2,TAMP_TEXT6,TAMP_NUM4";
                    break;
                case "EditEcheFactImpay1ParAgent":
                case "EditEcheFactImpay2ParAgent":
                case "EditEcheFactImpay3ParAgent":
                    sqlQuery += " ORDER BY TAMP_TEXT6,TAMP_NUM3,TAMP_NUM1,TAMP_NUM2,TAMP_TEXT5,TAMP_NUM4";
                    break;
                case "EditEcheNonFactTri1":
                    sqlQuery += " ORDER BY TAMP_DATE1,TAMP_NUM3,TAMP_NUM1,TAMP_TEXT6,TAMP_NUM2,TAMP_NUM4";
                    break;
                case "EditEcheNonFactTri2":
                    sqlQuery += " ORDER BY TAMP_NUM1,TAMP_NUM2,TAMP_DATE1,TAMP_NUM3,TAMP_TEXT6,TAMP_NUM4";
                    break;
                case "EditEcheNonFactTri3":
                    sqlQuery += " ORDER BY TAMP_NUM3,TAMP_NUM1,TAMP_DATE1,TAMP_NUM2,TAMP_TEXT6,TAMP_NUM4";
                    break;
                case "EditEcheNonFactTri4":
                    sqlQuery += " ORDER BY TAMP_TEXT6,TAMP_NUM2,TAMP_NUM1,TAMP_DATE1,TAMP_NUM3,TAMP_NUM4";
                    break;
                case "EditListeEcriture":
                    sqlQuery += " ORDER BY TAMP_TS ASC ";
                    break;
                case "LettreRelanceContractant001":
                case "LettreRelanceContractant002":
                //NBA: le 27/06/2019 fiche 789
                case "LettreRelanceContractant004":
                case "LettreRelanceContractant":
                    #region LettreRelanceContractantX
                    {
                        sqlQuery += " ORDER BY TAMP_NUM1,";
                        int TypeRelance = reportConfig.getSTIParam("TypeRelance").GetIntValue();
                        if (TypeRelance == 2)
                        {
                            sqlQuery += "TAMP_DATE6 ";
                        }
                        else
                        {
                            sqlQuery += "TAMP_DATE1 ";
                        }
                    }
                    #endregion
                    break;
                case "EditJournalFacturesAvoirsCommissions":
                case "EditJournalFacturesAvoirsTalents":
                case "EditJournalProvision":
                    #region EditJournalXX
                    {
                        int SensTri = reportConfig.getSTIParam("SensTri").GetIntValue();
                        switch (SensTri)
                        {
                            case 0:
                                sqlQuery += " ORDER BY TAMP_TEXT7,TAMP_DATE1";
                                break;
                            case 1:
                                sqlQuery += " ORDER BY TAMP_TEXT7 DESC,TAMP_DATE1 DESC";
                                break;
                        }
                    }
                    #endregion
                    break;
                case "EditJournalMvtsFondsBancairesComptabilisables":
                    #region EditJournalMvtsFondsBancairesComptabilisables
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT20,TAMP_DATE1,TAMP_TEXT2,TAMP_TEXT1,TAMP_NUM4";
                    }
                    break;
                #endregion
                case "EditJournalMvtsFondsNonComptabilisables":
                    #region EditJournalMvtsFondsNonComptabilisables
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT2,TAMP_DATE1,TAMP_TEXT1";
                    }
                    break;
                #endregion
                case "EditJournalAutresMvtsFondsComptabilisables":
                    #region EditJournalAutresMvtsFondsComptabilisables
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT2,TAMP_TEXT1,TAMP_DATE1,TAMP_NUM4";
                    }
                    break;
                #endregion
                case "EditJournalAutresMvtsFondsComptabilisablesTriParDate":
                    #region EditJournalAutresMvtsFondsComptabilisablesTriParDate
                    {
                        sqlQuery += " ORDER BY TAMP_DATE1,TAMP_TEXT2,TAMP_TEXT1,TAMP_NUM4";
                    }
                    break;
                #endregion
                case "EditListeDetailVentilationsMvtsFondsCompta":
                case "EditListeDetailVentilationsMvtsFondsCompta2":
                    #region EditListeDetailVentilationsMvtsFondsComptaX
                    {
                        int TriMajeur = reportConfig.getSTIParam("TriMajeur").GetIntValue();
                        if (TriMajeur == 0)
                        {
                            sqlQuery += " ORDER BY TAMP_NUM4 , TAMP_DATE1";
                        }
                        else
                        {
                            sqlQuery += " ORDER BY TAMP_TEXT4 , TAMP_NUM4 , TAMP_DATE1";
                        }

                    }
                    break;
                #endregion
                case "EditAideDeclarationTVACommissions":
                    #region EditAideDeclarationTVACommissions
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT10 ASC , TAMP_NUM6 DESC , TAMP_DATE1 ASC ";
                    }
                    break;
                #endregion
                case "EditAideDeclarationTVATalent":
                    #region EditAideDeclarationTVATalent
                    {
                        sqlQuery += " order by TAMP_TEXT7, TAMP_TEXT5 , TAMP_DATE1 ";
                    }
                    break;
                #endregion
                case "ReleveOpeComptCourant":
                    #region ReleveOpeComptCourant
                    {
                        string TAMP_TEXT4 = reportConfig.getSTIParam("TAMP_TEXT4");
                        sqlQuery += $" AND TAMP_TEXT4 =  '{TAMP_TEXT4}' ";
                        sqlQuery += " ORDER BY TAMP_TEXT3, TAMP_TEXT2, TAMP_DATE1, TAMP_TEXT5, TAMP_TEXT18 ";
                    }
                    break;
                #endregion
                case "EditionTalentTVA":
                    #region EditionTalentTVA
                    {
                        sqlQuery += " ORDER BY tamp_text1 ";
                    }
                    break;
                #endregion
                case "EditListeMandatsRenouveler":
                    #region EditListeMandatsRenouveler
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT10,TAMP_TEXT3";
                    }
                    break;
                #endregion
                case "EditListeMandatsEnAttenteARelancer":
                    #region EditListeMandatsEnAttenteARelancer
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT5,TAMP_TEXT3 ";
                    }
                    break;
                #endregion
                case "EditListeOeuvresSansAffaires":
                    #region EditListeOeuvresSansAffaires
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT1 ";
                    }
                    break;
                #endregion
                case "EditListeOeuvresModifiees":
                    #region EditListeOeuvresModifiees
                    {
                        int Tri = reportConfig.getSTIParam("Tri").GetIntValue();
                        switch (Tri)
                        {
                            case 0:
                                sqlQuery += " ORDER BY TAMP_TEXT2,TAMP_DATE1";
                                break;
                            case 1:
                                sqlQuery += " ORDER BY TAMP_TEXT1,TAMP_DATE1";
                                break;
                            case 2:
                                sqlQuery += " ORDER BY TAMP_TEXT3,TAMP_TEXT2,TAMP_DATE1";
                                break;
                            case 3:
                                sqlQuery += " ORDER BY TAMP_DATE1,TAMP_TEXT2";
                                break;
                        }
                    }
                    break;
                #endregion
                case "EditTalent":
                    #region EditTalent
                    {
                        int Tri = reportConfig.getSTIParam("Tri").GetIntValue();
                        switch (Tri)
                        {
                            case 0:
                                sqlQuery += " ORDER BY TAMP_NUM4";
                                break;
                            default:
                                sqlQuery += " ORDER BY TAMP_TEXT3";
                                break;
                        }
                        int paramSensTri = reportConfig.getSTIParam("paramSensTri").GetIntValue();
                        switch (Tri)
                        {
                            case 0:
                                sqlQuery += " ASC";
                                break;
                            default:
                                sqlQuery += " DESC";
                                break;
                        }
                    }
                    break;
                #endregion
                case "EditionListeTalentDCD":
                    #region EditionListeTalentDCD
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT16,TAMP_TEXT15,TAMP_TEXT24 ";
                    }
                    break;
                #endregion
                case "EditionLog":
                    #region EditionLog
                    {
                        sqlQuery = " SELECT * FROM INCIDENT ORDER BY INCI_ID DESC ";
                    }
                    break;
                #endregion
                case "ListePlanning":
                    #region ListePlanning
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT1,TAMP_TEXT2, TAMP_DATE2 ";
                    }
                    break;
                #endregion
                case "EditionDeclarationMensuelle":
                    #region EditionDeclarationMensuelle
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT1, TAMP_TEXT5, TAMP_TEXT14, TAMP_TEXT13 ";
                    }
                    break;
                #endregion
                case "EditionRecapitulationParCategoriesProfessionnelles":
                    #region EditionRecapitulationParCategoriesProfessionnelles
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT1 ";
                    }
                    break;
                #endregion
                case "EditionAnomalieBatchFacturation":
                    #region EditionAnomalieBatchFacturation
                    {
                        sqlQuery += "  ORDER BY TAMP_NUM1 , TAMP_NUM2 ";
                    }
                    break;
                #endregion
                case "Facture":
                case "FactureTalent":
                    #region Facture Commission
                    {
                        bool AFFA_SACD = reportConfig.getSTIParam("AFFA_SACD").GetBoolValue();
                        string strAFFA_SACD = reportConfig.getSTIParam("AFFA_SACD");
                        if (string.IsNullOrEmpty(strAFFA_SACD) == false)
                        {
                            if (AFFA_SACD == true)
                            {
                                sqlQuery += "  Order by TAMP_TEXT2,TAMP_TEXT7 ";
                            }
                            else
                            {
                                sqlQuery += "  Order by TAMP_TEXT1,TAMP_TEXT7 ";
                            }
                        }
                    }
                    break;
                #endregion
                case "EditionListeRemunerationsSupplementairesParTalent":
                    #region EditionListeRemunerationsSupplementairesParTalent
                    {
                        // AFA 22/01/2018
                        // https://pradeep1210.wordpress.com/2010/04/07/grouping-on-one-field-and-sorting-on-another-in-crystal-reports/
                        //DANS CE CAS IL suffit de mettre  dans l'expert group GARDER TRI ORIGIN
                        string Tri = reportConfig.getSTIParam("Tri");
                        if (Tri.ToUpper() == "TITREOEUVRE")
                        {
                            sqlQuery += " ORDER BY Tampon_Edition.TAMP_TEXT10, Tampon_Edition.TAMP_DATE2, Tampon_Edition.TAMP_TEXT8";
                        }
                        else
                        {
                            sqlQuery += " ORDER BY Tampon_Edition.TAMP_DATE2, Tampon_Edition.TAMP_TEXT10, Tampon_Edition.TAMP_TEXT8";
                        }


                        break;
                    }
                #endregion
                case "FicheAffaireResume":
                    //MCA &&  AFA
                    // lancer plusieur edition au mm temps 
                    // distinguer les par l'affa_id 
                    sqlQuery += $" AND TAMP_NUM3 ={reportConfig.getSTIParam("paramIdAffaire")}";
                    sqlQuery += " ORDER BY TAMP_NUM11,TAMP_TEXT17,TAMP_NUM6";
                    break;
                case "FicheAffaireEncaissementsTalentTriEche":
                case "FicheAffaireEncaissementsTalentTriRemu":
                    #region FicheAffaireEncaissementsTalentTriX
                    {
                        string Tri = reportConfig.getSTIParam("Tri");
                        string TriDirection = reportConfig.getSTIParam("TriDirection");
                        decimal IdContractant = reportConfig.getSTIParam("IdContractant").GetDecimalValue();
                        decimal IdOeuvre = reportConfig.getSTIParam("IdOeuvre").GetDecimalValue();
                        decimal IdTalent = reportConfig.getSTIParam("IdTalent").GetDecimalValue();

                        switch (Tri.ToUpper())
                        {
                            case "RANG":
                                sqlQuery += $" ORDER BY CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection} ,TAMP_DATE2 ";
                                break;
                            case "STAT_ECHEANCE":
                                sqlQuery += $" ORDER BY TAMP_TEXT13 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection},TAMP_DATE1 ";
                                break;
                            case "EXIG":
                                sqlQuery += $" ORDER BY TAMP_DATE1 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11)  ";
                                break;
                            case "REMU":
                                sqlQuery += $" ORDER BY TAMP_TEXT15 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection},TAMP_DATE1 ";
                                break;
                            case "TYPE_EHEANCE":
                                sqlQuery += $" ORDER BY TAMP_TEXT16 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection},TAMP_DATE1 ";
                                break;
                            default:
                                //Order by en fonction des filtres
                                if (IdTalent == 0 && IdContractant == 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT7 {TriDirection},TAMP_TEXT6 {TriDirection},TAMP_TEXT5 {TriDirection}, ";
                                }
                                else if (IdTalent == 0 && IdContractant != 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT6 {TriDirection},TAMP_TEXT7 {TriDirection},TAMP_TEXT5 {TriDirection}, ";
                                }
                                else if (IdTalent != 0 && IdContractant != 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT5 {TriDirection},TAMP_TEXT7 {TriDirection},TAMP_TEXT6 {TriDirection}, ";
                                }
                                else
                                {
                                    sqlQuery += $" ,TAMP_NUM1,";
                                }
                                switch (Tri.ToUpper())
                                {
                                    case "RANG":
                                        sqlQuery += $" CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection} ,TAMP_DATE1 ";
                                        break;
                                    case "STAT_ECHEANCE":
                                        sqlQuery += $" TAMP_TEXT13 {TriDirection},TAMP_DATE1 ";
                                        break;
                                    case "EXIG":
                                        sqlQuery += " TAMP_DATE1 ";
                                        break;
                                    case "REMU":
                                        sqlQuery += $" TAMP_TEXT15 {TriDirection},TAMP_DATE1 ";
                                        break;
                                    case "TYPE_EHEANCE":
                                        sqlQuery += $" TAMP_TEXT16 {TriDirection},TAMP_DATE1 ";
                                        break;
                                }
                                break;
                        }
                        break;
                    }
                #endregion
                case "FicheAffaireEcheanceTalentTriTypeEche":
                case "FicheAffaireEcheanceTalentTriRemu":
                    #region FicheAffaireEcheanceTalentTriX
                    {
                        string Tri = reportConfig.getSTIParam("Tri");
                        string TriDirection = reportConfig.getSTIParam("TriDirection");
                        decimal IdContractant = reportConfig.getSTIParam("IdContractant").GetDecimalValue();
                        decimal IdOeuvre = reportConfig.getSTIParam("IdOeuvre").GetDecimalValue();
                        decimal IdTalent = reportConfig.getSTIParam("IdTalent").GetDecimalValue();

                        switch (Tri.ToUpper())
                        {
                            case "RANG":
                                sqlQuery += $" ORDER BY CONVERT(NUMERIC,TAMP_TEXT11) ";
                                break;
                            case "STAT_ECHEANCE":
                                sqlQuery += $" ORDER BY TAMP_TEXT13 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) ";
                                break;
                            case "EXIG":
                                sqlQuery += $" ORDER BY TAMP_DATE1 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11)";
                                break;
                            case "REMU":
                                sqlQuery += $" ORDER BY TAMP_TEXT15 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11)";
                                break;
                            case "TYPE_EHEANCE":
                                sqlQuery += $" ORDER BY TAMP_TEXT16 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11)";
                                break;
                            default:
                                //Order by en fonction des filtres
                                if (IdTalent == 0 && IdContractant == 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ORDER BY TAMP_NUM1,TAMP_TEXT7 {TriDirection},TAMP_TEXT6 {TriDirection},TAMP_TEXT5 {TriDirection}, ";
                                }
                                else if (IdTalent == 0 && IdContractant != 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ORDER BY TAMP_NUM1,TAMP_TEXT6 {TriDirection},TAMP_TEXT7 {TriDirection},TAMP_TEXT5 {TriDirection}, ";
                                }
                                else if (IdTalent != 0 && IdContractant != 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ORDER BY TAMP_NUM1,TAMP_TEXT5 {TriDirection},TAMP_TEXT7 {TriDirection},TAMP_TEXT6 {TriDirection}, ";
                                }
                                else
                                {
                                    sqlQuery += $" ORDER BY TAMP_NUM1,";
                                }
                                switch (Tri.ToUpper())
                                {
                                    case "RANG":
                                        sqlQuery += $" CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection} ,TAMP_DATE1 ";
                                        break;
                                    case "STAT_ECHEANCE":
                                        sqlQuery += $" TAMP_TEXT13 {TriDirection},TAMP_DATE1 ";
                                        break;
                                    case "EXIG":
                                        sqlQuery += " TAMP_DATE1 ";
                                        break;
                                    case "REMU":
                                        sqlQuery += $" TAMP_TEXT15 {TriDirection},TAMP_DATE1 ";
                                        break;
                                    case "TYPE_EHEANCE":
                                        sqlQuery += $" TAMP_TEXT16 {TriDirection},TAMP_DATE1 ";
                                        break;
                                }
                                break;
                        }
                        break;
                    }
                #endregion
                case "FicheAffaireEncaissementsCommissionsTriEche":
                case "FicheAffaireEncaissementsCommissionsTriRemu":
                    #region FicheAffaireEncaissementsCommissionsTriX
                    {
                        string Tri = reportConfig.getSTIParam("Tri");
                        string TriDirection = reportConfig.getSTIParam("TriDirection");
                        decimal IdContractant = reportConfig.getSTIParam("IdContractant").GetDecimalValue();
                        decimal IdOeuvre = reportConfig.getSTIParam("IdOeuvre").GetDecimalValue();
                        decimal IdTalent = reportConfig.getSTIParam("IdTalent").GetDecimalValue();
                        switch (Tri.ToUpper())
                        {
                            case "RANG":
                                sqlQuery += $" ORDER BY CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection},TAMP_DATE1 ";
                                break;
                            case "STAT_ECHEANCE":
                                sqlQuery += $" ORDER BY TAMP_TEXT13 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection},TAMP_DATE1 ";
                                break;
                            case "EXIG":
                                sqlQuery += $" ORDER BY TAMP_DATE1 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11)";
                                break;
                            case "REMU":
                                sqlQuery += $" ORDER BY TAMP_TEXT15 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection},TAMP_DATE1";
                                break;
                            case "TYPE_EHEANCE":
                                sqlQuery += $" ORDER BY TAMP_TEXT16 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection},TAMP_DATE1";
                                break;
                            default:
                                //Order by en fonction des filtres
                                if (IdTalent == 0 && IdContractant == 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT7 {TriDirection},TAMP_TEXT6 {TriDirection},TAMP_TEXT5 {TriDirection},";
                                }
                                else if (IdTalent == 0 && IdContractant != 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT6 {TriDirection},TAMP_TEXT7 {TriDirection},TAMP_TEXT5 {TriDirection},";
                                }
                                else if (IdTalent != 0 && IdContractant != 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT5 {TriDirection},TAMP_TEXT7 {TriDirection},TAMP_TEXT6 {TriDirection},";
                                }
                                else
                                {
                                    sqlQuery += $" ,TAMP_NUM1,";
                                }
                                switch (Tri.ToUpper())
                                {
                                    case "RANG":
                                        sqlQuery += $" CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection} ,TAMP_DATE1 ";
                                        break;
                                    case "STAT_ECHEANCE":
                                        sqlQuery += $" TAMP_TEXT13 {TriDirection},TAMP_DATE1 ";
                                        break;
                                    case "EXIG":
                                        sqlQuery += " TAMP_DATE1 ";
                                        break;
                                    case "REMU":
                                        sqlQuery += $" TAMP_TEXT15 {TriDirection},TAMP_DATE1 ";
                                        break;
                                    case "TYPE_EHEANCE":
                                        sqlQuery += $" TAMP_TEXT16 {TriDirection},TAMP_DATE1 ";
                                        break;
                                }
                                break;
                        }
                        break;
                    }
                #endregion
                case "FicheAffaireEcheanceCommissionsGrpTypeEche":
                case "FicheAffaireEcheanceCommissionsGrpRemu":
                    #region FicheAffaireEcheanceCommissionsGrpX
                    {
                        string Tri = reportConfig.getSTIParam("Tri");
                        string TriDirection = reportConfig.getSTIParam("TriDirection");
                        decimal IdContractant = reportConfig.getSTIParam("IdContractant").GetDecimalValue();
                        decimal IdOeuvre = reportConfig.getSTIParam("IdOeuvre").GetDecimalValue();
                        decimal IdTalent = reportConfig.getSTIParam("IdTalent").GetDecimalValue();
                        switch (Tri.ToUpper())
                        {
                            case "RANG":
                                sqlQuery += $" ORDER BY CONVERT(NUMERIC,TAMP_TEXT11) ";
                                break;
                            case "STAT_ECHEANCE":
                                sqlQuery += $" ORDER BY TAMP_TEXT13 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) ";
                                break;
                            case "EXIG":
                                sqlQuery += $" ORDER BY TAMP_DATE1 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) ";
                                break;
                            case "REMU":
                                sqlQuery += $" ORDER BY TAMP_TEXT15 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) ";
                                break;
                            case "TYPE_EHEANCE":
                                sqlQuery += $" ORDER BY TAMP_TEXT16 {TriDirection},CONVERT(NUMERIC,TAMP_TEXT11) ";
                                break;
                            default:
                                //Order by en fonction des filtres
                                if (IdTalent == 0 && IdContractant == 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT7 {TriDirection},TAMP_TEXT6 {TriDirection},TAMP_TEXT5 {TriDirection},";
                                }
                                else if (IdTalent == 0 && IdContractant != 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT6 {TriDirection},TAMP_TEXT7 {TriDirection},TAMP_TEXT5 {TriDirection},";
                                }
                                else if (IdTalent != 0 && IdContractant != 0 && IdOeuvre != 0)
                                {
                                    sqlQuery += $" ,TAMP_NUM1,TAMP_TEXT5 {TriDirection},TAMP_TEXT7 {TriDirection},TAMP_TEXT6 {TriDirection},";
                                }
                                else
                                {
                                    sqlQuery += $" ,TAMP_NUM1,";
                                }
                                switch (Tri.ToUpper())
                                {
                                    case "RANG":
                                        sqlQuery += $" CONVERT(NUMERIC,TAMP_TEXT11) {TriDirection} ,TAMP_DATE1 ";
                                        break;
                                    case "STAT_ECHEANCE":
                                        sqlQuery += $" TAMP_TEXT13 {TriDirection},TAMP_DATE1 ";
                                        break;
                                    case "EXIG":
                                        sqlQuery += " TAMP_DATE1 ";
                                        break;
                                    case "REMU":
                                        sqlQuery += $" TAMP_TEXT15 {TriDirection},TAMP_DATE1 ";
                                        break;
                                    case "TYPE_EHEANCE":
                                        sqlQuery += $" TAMP_TEXT16 {TriDirection},TAMP_DATE1 ";
                                        break;
                                }
                                break;
                        }
                        break;
                    }
                #endregion
                case "EditRemiseCheque":
                    sqlQuery += " ORDER BY TAMP_TEXT8 ,TAMP_TEXT3 DESC ";
                    break;
                case "EditionListeComptes":
                    sqlQuery += " ORDER BY TAMP_TEXT1, TAMP_DATE2 ";
                    break;
                case "ResumeTalent":
                    if (reportConfig.getSTIParam("IdAffaire").GetDecimalValue() != 0)
                    {
                        sqlQuery += " ORDER BY TAMP_TEXT1,TAMP_NUM1 ";
                    }
                    else
                    {
                        sqlQuery += " ORDER BY TAMP_NUM1 DESC ";
                    }
                    break;
                case "EditionStatistiquePortefeuille":
                    string societeAEditer = reportConfig.getSTIParam("paramSocieteCode").ToString();
                    //MCA : 22/03/2018
                    //si on a coché "Toutes"
                    // alors on va avoir 3 edition (global, artmedia, vma)
                    // dans le cas de global on besoin d'avoir SocieteAEditer=0 et non pas vide 
                    societeAEditer = (string.IsNullOrEmpty(societeAEditer)) ? "0" : societeAEditer;
                    sqlQuery += $" AND TAMP_TEXT1={societeAEditer} ORDER BY TAMP_TEXT1, TAMP_TEXT2, TAMP_TEXT3 ";
                    break;
                case "EditionListeContrats":
                    #region EditionListeContrats
                    {
                        sqlQuery += "ORDER BY TAMP_TEXT1, TAMP_TEXT4, TAMP_TEXT5 ";
                    }
                    break;
                #endregion
                case "EditionCVTrans":
                    #region EditionCVTrans
                    {
                        sqlQuery += "ORDER BY TAMP_TEXT4,TAMP_TEXT2 ";
                    }
                    break;
                #endregion
                case "EditListeTalents":
                    #region EditListeTalents
                    {  //  ' on définit l'ordre du tri suivant la sélection sur l'écran
                        string paramTri = reportConfig.getSTIParam("paramTri");
                        if (paramTri == "TALENT")
                            sqlQuery += " ORDER BY TAMP_TEXT3 ";
                        else if (paramTri == "AGENT")
                            sqlQuery += " ORDER BY TAMP_TEXT5, TAMP_TEXT3 ";
                        else
                            sqlQuery += "  ORDER BY TAMP_DATE1, TAMP_TEXT3 ";
                        break;
                    }
                #endregion
                case "EditFicheTalents 001":
                case "EditFicheTalents 002":
                //NBA: le 27/06/2019 fiche 789
                case "EditFicheTalents 004":
                    #region EditFicheTalents X
                    {
                        //  ' on définit l'ordre du tri suivant la sélection sur l'écran
                        string paramTri = reportConfig.getSTIParam("paramTri");
                        switch (paramTri.ToUpper())
                        {
                            case "TALENT":
                                sqlQuery += " ORDER BY TAMP_TEXT2,TAMP_TEXT1 ";
                                break;
                            case "AGENT":
                                sqlQuery += " ORDER BY TAMP_TEXT5, TAMP_TEXT2,TAMP_TEXT1 ";
                                break;
                            case "DATE_NAIS":
                                sqlQuery += " ORDER BY TAMP_DATE1, TAMP_TEXT2,TAMP_TEXT1 ";
                                break;
                        }
                    }
                    break;
                #endregion
                case "RecapitulationRevenu":
                    sqlQuery += "ORDER BY TAMP_TEXT9,TAMP_TEXT6,TAMP_TEXT8,TAMP_DATE1";
                    break;
                case "EditRecapCommission":
                    sqlQuery += " ORDER BY TAMP_NUM1 DESC ";
                    break;
                case "EditRecapFactureNonSoldees":
                    sqlQuery += " ORDER BY TAMP_NUM5,TAMP_NUM1 ";
                    break;
                case "EditRecapFactureNonSoldeesParAgent":
                    sqlQuery += " ORDER BY TAMP_TEXT2,TAMP_NUM1 ";
                    break;
                case "BordereauRemiseChequeCompteTalent":
                    sqlQuery += " ORDER BY TAMP_TEXT23, TAMP_TEXT33, TAMP_DATE1 ";
                    break;
                case "EditionStatistiqueRecapitulationTalent":
                    sqlQuery += "ORDER BY TAMP_NUM1 + TAMP_NUM2 DESC, TAMP_NUM5 + TAMP_NUM6 DESC,TAMP_NUM11";
                    break;
            }
            //la table qui contient le resultat de l'edition
            string tableName = null;
            switch (reportConfig.reportName)
            {
                case "EditionLog":
                    tableName = "INCIDENT";
                    break;
                default:
                    tableName = "TAMPON_EDITION";
                    break;
            }
            SqlCommand sqlCommand = new SqlCommand(sqlQuery, gdmSqlConnection);
            SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable(tableName);
            da.Fill(dt);
            /*
            switch (reportConfig.reportName)
            {
                // AFA 22/01/2018
                // https://pradeep1210.wordpress.com/2010/04/07/grouping-on-one-field-and-sorting-on-another-in-crystal-reports/
                case "EditionListeRemunerationsSupplementairesParTalent":
                    string Tri = reportConfig.getSTIParam("Tri");
                    if (Tri.ToUpper() == "TITREOEUVRE")
                    {
                        dt.DefaultView.Sort = "TAMP_TEXT10, TAMP_DATE2, TAMP_TEXT8";
                    }
                    else
                    {
                        dt.DefaultView.Sort = "TAMP_DATE2, TAMP_TEXT10, TAMP_TEXT8";
                    }
                    reportConfig.nbTamponDataRows = dt.Rows.Count;
                    rdCurrent.Database.Tables[tableName].SetDataSource(dt.DefaultView.ToTable());
                    break;
                default:
                    reportConfig.nbTamponDataRows = dt.Rows.Count;
                    rdCurrent.Database.Tables[tableName].SetDataSource(dt);
                    break;

            }
            */
            return dt;
        }

        private void setReportParams(ReportDocument rd, ReportConfig reportConfig)
        {
            setReportParamHeader(rd, reportConfig);
            switch (reportConfig.reportName)
            {
                case "EditCumulImpayesContractant":
                    {
                        #region EditCumulImpayesContractant
                        string debutContractant = reportConfig.getSTIParam("debutContractant")?.Trim();
                        string finContractant = reportConfig.getSTIParam("finContractant")?.Trim();
                        string contractantInterval;
                        if (string.IsNullOrEmpty(debutContractant)
                            && string.IsNullOrEmpty(finContractant))
                        {
                            contractantInterval = "Tous les contractants";
                        }
                        else
                        {
                            contractantInterval = "Filtre sur les contractants compris";
                            contractantInterval += $" entre {debutContractant.FormatSql()}";
                            contractantInterval += $" et {finContractant.FormatSql()}";
                        }
                        contractantInterval = contractantInterval.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Contractant"].Text = contractantInterval;
                        string debutDate = reportConfig.getSTIParam("debutDate");
                        string finDate = reportConfig.getSTIParam("finDate");
                        string avantDate = reportConfig.getSTIParam("dateAvant");
                        string intervalDate;
                        if (string.IsNullOrEmpty(debutDate) == false
                            && string.IsNullOrEmpty(finDate) == false)
                        {
                            intervalDate = "Filtre sur les impayés compris entre ";
                            intervalDate += $"{debutDate} et {finDate}";
                        }
                        else
                        {
                            intervalDate = "Filtre sur les impayés au ";
                            intervalDate += $"{avantDate}";
                        }
                        intervalDate = intervalDate.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateEcheance"].Text = intervalDate;
                        int triOption = reportConfig.getSTIParam("tri").GetIntValue();
                        switch (triOption)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Contractant Alpha (de A à Z)".ToSqlValue();
                                break;
                            case 1:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri croissant sur rémunération talent".ToSqlValue();
                                break;
                            case 2:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri décroissant sur rémunération talent".ToSqlValue();
                                break;
                            case 3:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri croissant sur commissions".ToSqlValue();
                                break;
                            case 4:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri décroissant sur commissions".ToSqlValue();
                                break;
                            default:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur numéro de compte contractant".ToSqlValue();
                                break;
                        }
                        #endregion
                    }
                    break;
                case "EditEcheFacture1":
                case "EditEcheFacture2":
                case "EditEcheFacture3":
                case "EditEcheFacture4":
                    {
                        #region EditEcheFactureX
                        //Interval Contractant
                        string intervalDebut = reportConfig.getSTIParam("DebutContractant")?.Trim();
                        string intervalFin = reportConfig.getSTIParam("FinContractant")?.Trim();
                        rd.DataDefinition.FormulaFields["Contractant"].Text = getIntervalString(intervalDebut, intervalFin, "contractants");
                        //Interval Affaire
                        intervalDebut = reportConfig.getSTIParam("DebutAffaire")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinAffaire")?.Trim();
                        rd.DataDefinition.FormulaFields["Affaire"].Text = getIntervalString(intervalDebut, intervalFin, "affaires");
                        //Interval dates d'échéances
                        intervalDebut = reportConfig.getSTIParam("DebutDate")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinDate")?.Trim();
                        rd.DataDefinition.FormulaFields["DateEcheance"].Text = getIntervalString(intervalDebut, intervalFin, "dates d''échéances");
                        //Interval talents
                        intervalDebut = reportConfig.getSTIParam("DebutTalent")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinTalent")?.Trim();
                        rd.DataDefinition.FormulaFields["Talent"].Text = getIntervalString(intervalDebut, intervalFin, "talents");
                        //Interval Agent
                        intervalDebut = reportConfig.getSTIParam("DebutAgent")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinAgent")?.Trim();
                        rd.DataDefinition.FormulaFields["Agent"].Text = getIntervalString(intervalDebut, intervalFin, "agents");
                        //Comptable
                        string fitlreComptable = reportConfig.getSTIParam("CodeComptable")?.Trim();
                        if (string.IsNullOrEmpty(fitlreComptable))
                        {
                            rd.DataDefinition.FormulaFields["Comptable"].Text = "Tous les comptables".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Comptable"].Text = $"Filtre sur le comptable {fitlreComptable}".ToSqlValue();
                        }
                        //TypeEche
                        string typeEch = reportConfig.getSTIParam("TypeEcheance")?.Trim();
                        string enteteTypeEch;
                        if (string.IsNullOrEmpty(typeEch))
                        {
                            enteteTypeEch = "Tous les types d''échéances";
                        }
                        else if (typeEch == CST_Echeances.STI_ECHE_POURCENTAGE)
                        {
                            enteteTypeEch = $"Filtre sur les échéances de type {typeEch}";
                        }
                        else
                        {
                            enteteTypeEch = $"Filtre sur les types d''échéances {typeEch}";
                            enteteTypeEch += CST_Echeances.STI_ECHE_VALOIR_POURCENTAGE;
                            enteteTypeEch += $" et {CST_Echeances.STI_ECHE_MINIMUM_GARANTI}";
                        }
                        enteteTypeEch = enteteTypeEch.ToSqlValue();
                        rd.DataDefinition.FormulaFields["TypeEcheance"].Text = enteteTypeEch;
                        //Tri Majeur
                        int intTriComptable = reportConfig.getSTIParam("TriComptable").GetIntValue();
                        if (intTriComptable == 0)
                        {
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Pas de tri majeur sur les comptables".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur sur les comptables".ToSqlValue();
                        }
                        //Tri
                        int intTri = reportConfig.getSTIParam("tri").GetIntValue();
                        switch (intTri)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Date échéance, contractant, affaire, agent, talent".ToSqlValue();
                                break;
                            case 1:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Affaire , Talent, échéance, Contractant, Agent".ToSqlValue();
                                break;
                            case 2:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Contractant, affaire, échéance, talent, agent".ToSqlValue();
                                break;
                            default:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Agent, talent, affaire, échéance, contractant".ToSqlValue();
                                break;
                        }
                        //intTotal
                        int intTotal = reportConfig.getSTIParam("Total").GetIntValue();
                        if (intTriComptable == 0)
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "Uniquement les totalisations".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "".ToSqlValue();
                        }
                        #endregion
                    }
                    break;
                case "FactureTalent":
                    {
                        #region Facture Talent
                        //Duplicata
                        bool Duplicata = reportConfig.getSTIParam("Duplicata").GetBoolValue();
                        if (Duplicata == true)
                        {
                            rd.DataDefinition.FormulaFields["Duplicata"].Text = "DUPLICATA".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Duplicata"].Text = "".ToSqlValue();
                        }
                        //ModReglement
                        switch (reportConfig.getSTIParam("ModReglement"))
                        {
                            case CST_Factures.STI_VIREMENT:
                                rd.DataDefinition.FormulaFields["ModReglement"].Text =
                                    $"Modalité de réglement :{CST_Factures.STI_VIREMENT_LIB}".ToSqlValue();
                                break;
                            case CST_Factures.STI_CHEQUE:
                                rd.DataDefinition.FormulaFields["ModReglement"].Text =
                                    $"Modalité de réglement :{CST_Factures.STI_CHEQUE_LIB}".ToSqlValue();
                                break;
                            default:
                                rd.DataDefinition.FormulaFields["ModReglement"].Text = "".ToSqlValue();
                                break;
                        }
                        //Reglement2
                        //AFA 17/10/2017 isStudioCanal est créé dans 
                        //la methode PrepareEditionAndFillDBTable du service ServiceEdition
                        bool isStudioCanal = reportConfig.getSTIParam("isStudioCanal").GetBoolValue();
                        if (isStudioCanal == true)
                        {
                            rd.DataDefinition.FormulaFields["Reglement2"].Text =
                                ("Aucun escompte pour règlement anticipé ne sera accordé. "
                                + " Tout retard de paiement entraîne l’application d’une "
                                + "pénalité de retard égale à 3 fois le taux d’intérêt légal "
                                + " en vigueur, ainsi qu’une indemnité forfaitaire de 40 € pour "
                                + "frais de recouvrement.").ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Reglement2"].Text = "".ToSqlValue();
                        }
                        #endregion
                        break;
                    }
                case "Facture":
                case "Facture001":
                case "Facture002":
                //NBA: le 27/06/2019 fiche 789
                case "Facture004":
                    {
                        #region Facture Commission
                        //Duplicata
                        bool Duplicata = reportConfig.getSTIParam("Duplicata").GetBoolValue();
                        if (Duplicata == true)
                        {
                            rd.DataDefinition.FormulaFields["Duplicata"].Text = "DUPLICATA".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Duplicata"].Text = "".ToSqlValue();
                        }
                        //ModReglement
                        switch (reportConfig.getSTIParam("ModReglement"))
                        {
                            case CST_Factures.STI_VIREMENT:
                                rd.DataDefinition.FormulaFields["ModReglement"].Text =
                                    $"Modalité de réglement :{CST_Factures.STI_VIREMENT_LIB}".ToSqlValue();
                                break;
                            case CST_Factures.STI_CHEQUE:
                                rd.DataDefinition.FormulaFields["ModReglement"].Text =
                                    $"Modalité de réglement :{CST_Factures.STI_CHEQUE_LIB}".ToSqlValue();
                                break;
                            default:
                                rd.DataDefinition.FormulaFields["ModReglement"].Text = "".ToSqlValue();
                                break;
                        }
                        //Reglement3
                        //AFA 17/10/2017 isStudioCanal est créé dans 
                        //la methode PrepareEditionAndFillDBTable du service ServiceEdition
                        bool isStudioCanal = reportConfig.getSTIParam("isStudioCanal").GetBoolValue();
                        if (isStudioCanal == true && reportConfig.getSTIParam("StatutFacture") != "AE")
                        {
                            rd.DataDefinition.FormulaFields["Reglement3"].Text =
                                "Indemnité forfaitaire de 40 € pour frais de recouvrement en cas de retard de paiement".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Reglement3"].Text = "".ToSqlValue();
                        }
                        #endregion
                    }
                    break;
                case "EditEcheFactImpay1":
                case "EditEcheFactImpay1ParCompt":
                case "EditEcheFactImpay1ParTypeEche":
                case "EditEcheFactImpay1ParAgent":
                case "EditEcheFactImpay2":
                case "EditEcheFactImpay2ParCompt":
                case "EditEcheFactImpay2ParTypeEche":
                case "EditEcheFactImpay2ParAgent":
                case "EditEcheFactImpay3":
                case "EditEcheFactImpay3ParCompt":
                case "EditEcheFactImpay3ParTypeEche":
                case "EditEcheFactImpay3ParAgent":
                    #region EditEcheFactImpayX
                    {
                        //Interval Contractant
                        string intervalDebut = reportConfig.getSTIParam("DebutContractant")?.Trim();
                        string intervalFin = reportConfig.getSTIParam("FinContractant")?.Trim();
                        rd.DataDefinition.FormulaFields["Contractant"].Text = getIntervalString(intervalDebut, intervalFin, "contractants");
                        //Interval Affaire
                        intervalDebut = reportConfig.getSTIParam("DebutAffaire")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinAffaire")?.Trim();
                        rd.DataDefinition.FormulaFields["Affaire"].Text = getIntervalString(intervalDebut, intervalFin, "affaires");
                        //Interval dates d'échéances
                        intervalDebut = reportConfig.getSTIParam("DebutDate")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinDate")?.Trim();
                        rd.DataDefinition.FormulaFields["DateEcheance"].Text = getIntervalString(intervalDebut, intervalFin, "dates d''exigibilité");
                        //Interval talents
                        intervalDebut = reportConfig.getSTIParam("DebutTalent")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinTalent")?.Trim();
                        rd.DataDefinition.FormulaFields["Talent"].Text = getIntervalString(intervalDebut, intervalFin, "talents");
                        //Interval Agent
                        intervalDebut = reportConfig.getSTIParam("DebutAgent")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinAgent")?.Trim();
                        rd.DataDefinition.FormulaFields["Agent"].Text = getIntervalString(intervalDebut, intervalFin, "agents");

                        //CodeComptable
                        string CodeComptable = reportConfig.getSTIParam("CodeComptable");
                        if (string.IsNullOrEmpty(CodeComptable))
                        {
                            rd.DataDefinition.FormulaFields["Comptable"].Text = "Tous les comptables".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Comptable"].Text = $"Filtre sur le comptable {CodeComptable}".ToSqlValue();
                        }
                        //TypeEcheance
                        string TypeEcheance = reportConfig.getSTIParam("TypeEcheance");
                        if (string.IsNullOrEmpty(TypeEcheance))
                        {
                            rd.DataDefinition.FormulaFields["TypeEcheance"].Text = "Tous les types d''échéances".ToSqlValue();
                        }
                        else if (TypeEcheance == CST_Echeances.STI_ECHE_POURCENTAGE)
                        {
                            rd.DataDefinition.FormulaFields["TypeEcheance"].Text = $"Filtre sur les échéances de type {TypeEcheance}".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TypeEcheance"].Text = $"Filtre sur les types d''échéances {CST_Echeances.STI_ECHE_VALOIR_POURCENTAGE} et {CST_Echeances.STI_ECHE_MINIMUM_GARANTI}".ToSqlValue();
                        }

                        //TriMajeur
                        int TriMajeur = reportConfig.getSTIParam("TriMajeur").GetIntValue();
                        switch (TriMajeur)
                        {
                            case 1:
                                rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur sur les comptables".ToSqlValue();
                                break;
                            case 2:
                                rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur sur les agents".ToSqlValue();
                                break;
                            case 3:
                                rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur sur les types d''échéances".ToSqlValue();
                                break;
                            default:
                                rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Pas de tri majeur".ToSqlValue();
                                break;
                        }
                        //Total
                        int Total = reportConfig.getSTIParam("Total").GetIntValue();
                        if (Total != 0)
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "Uniquement les totalisations".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "".ToSqlValue();
                        }
                        // Etat Echeance
                        string Etat = reportConfig.getSTIParam("Etat");
                        switch (Etat)
                        {
                            case CST_Echeances.STI_RELANCABLE_LIB:
                                rd.DataDefinition.FormulaFields["Douteux"].Text = "Filtre sur les échéances relançables".ToSqlValue();
                                break;
                            case CST_Echeances.STI_NON_RELANCABLE_LIB:
                                rd.DataDefinition.FormulaFields["Douteux"].Text = "Filtre sur les échéances non relançables".ToSqlValue();
                                break;
                            case CST_Echeances.STI_DOUTEUX_LIB:
                                rd.DataDefinition.FormulaFields["Douteux"].Text = "Filtre sur les échéances douteuses".ToSqlValue();
                                break;
                            case CST_Echeances.STI_LITIGE_LIB:
                                rd.DataDefinition.FormulaFields["Douteux"].Text = "Filtre sur les échéances en litige".ToSqlValue();
                                break;
                            case null:
                                rd.DataDefinition.FormulaFields["Douteux"].Text = "".ToSqlValue();
                                break;
                            default:
                                rd.DataDefinition.FormulaFields["Douteux"].Text = "Filtre sur toutes les échéances sauf les non relançables".ToSqlValue();
                                break;
                        }

                        //DateDebut et DateFin
                        int Statut = reportConfig.getSTIParam("Statut").GetIntValue();
                        if (Statut == 0)
                        {
                            string DebutDate = reportConfig.getSTIParam("DebutDate");
                            string FinDate = reportConfig.getSTIParam("FinDate");
                            DebutDate = (string.IsNullOrEmpty(DebutDate)) ? "01/01/1900" : DebutDate;
                            FinDate = (string.IsNullOrEmpty(FinDate)) ? "31/12/2200" : FinDate;
                            rd.DataDefinition.FormulaFields["DateDebut"].Text = DebutDate.ToSqlValue();
                            rd.DataDefinition.FormulaFields["DateFin"].Text = FinDate.ToSqlValue();
                        }
                    }
                    #endregion
                    break;
                case "EditEcheNonFactTri1":
                case "EditEcheNonFactTri2":
                case "EditEcheNonFactTri3":
                case "EditEcheNonFactTri4":
                    #region EditEcheNonFactTriX
                    {
                        //FromBatch
                        bool FromBatch = reportConfig.getSTIParam("FromBatch").GetBoolValue();
                        if (FromBatch == true)
                        {
                            return;
                        }
                        //Statut 
                        int Statut = reportConfig.getSTIParam("Statut").GetIntValue();
                        switch (Statut)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Statut"].Text = "Filtre sur les échéances non facturées certaines".ToSqlValue();
                                break;
                            case 1:
                                rd.DataDefinition.FormulaFields["Statut"].Text = "Filtre sur les échéances non facturées incertaines".ToSqlValue();
                                break;
                            case 2:
                                rd.DataDefinition.FormulaFields["Statut"].Text = "Toutes les échéances non facturées".ToSqlValue();
                                break;
                        }
                        //Interval Contractant
                        string intervalDebut = reportConfig.getSTIParam("DebutContractant")?.Trim();
                        string intervalFin = reportConfig.getSTIParam("FinContractant")?.Trim();
                        rd.DataDefinition.FormulaFields["Contractant"].Text = getIntervalString(intervalDebut, intervalFin, "contractants");
                        //Interval Affaire
                        intervalDebut = reportConfig.getSTIParam("DebutAffaire")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinAffaire")?.Trim();
                        rd.DataDefinition.FormulaFields["Affaire"].Text = getIntervalString(intervalDebut, intervalFin, "affaires");
                        //Interval dates d'échéances
                        intervalDebut = reportConfig.getSTIParam("DebutDate")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinDate")?.Trim();
                        rd.DataDefinition.FormulaFields["DateEcheance"].Text = getIntervalString(intervalDebut, intervalFin, "dates d''exigibilité");
                        //Interval talents
                        intervalDebut = reportConfig.getSTIParam("DebutTalent")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinTalent")?.Trim();
                        rd.DataDefinition.FormulaFields["Talent"].Text = getIntervalString(intervalDebut, intervalFin, "talents");
                        //Interval Agent
                        intervalDebut = reportConfig.getSTIParam("DebutAgent")?.Trim();
                        intervalFin = reportConfig.getSTIParam("FinAgent")?.Trim();
                        rd.DataDefinition.FormulaFields["Agent"].Text = getIntervalString(intervalDebut, intervalFin, "agents");
                        //CodeComptable
                        string CodeComptable = reportConfig.getSTIParam("CodeComptable");
                        if (string.IsNullOrEmpty(CodeComptable))
                        {
                            rd.DataDefinition.FormulaFields["Comptable"].Text = "Tous les comptables".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Comptable"].Text = $"Filtre sur le comptable {CodeComptable}".ToSqlValue();
                        }
                        //TypeEcheance
                        string TypeEcheance = reportConfig.getSTIParam("TypeEcheance");
                        if (string.IsNullOrEmpty(TypeEcheance))
                        {
                            rd.DataDefinition.FormulaFields["TypeEcheance"].Text = "Tous les types d''échéances".ToSqlValue();
                        }
                        else if (TypeEcheance == CST_Echeances.STI_ECHE_POURCENTAGE)
                        {
                            rd.DataDefinition.FormulaFields["TypeEcheance"].Text = $"Filtre sur les échéances de type {TypeEcheance}".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TypeEcheance"].Text = $"Filtre sur les types d''échéances {CST_Echeances.STI_ECHE_VALOIR_POURCENTAGE} et {CST_Echeances.STI_ECHE_MINIMUM_GARANTI}".ToSqlValue();
                        }
                        //TriMajeur
                        int TriMajeur = reportConfig.getSTIParam("TriMajeur").GetIntValue();
                        switch (TriMajeur)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Pas de tri majeur sur les comptables".ToSqlValue();
                                break;
                            default:
                                rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur sur les comptables".ToSqlValue();
                                break;
                        }
                        //Total
                        int Total = reportConfig.getSTIParam("Total").GetIntValue();
                        if (Total != 0)
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "Uniquement les totalisations".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "".ToSqlValue();
                        }
                        // Tri
                        int Tri = reportConfig.getSTIParam("Tri").GetIntValue();
                        switch (Tri)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Date échéance, contractant, affaire, agent, talent".ToSqlValue();
                                break;
                            case 1:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Affaire , Talent, échéance, Contractant, Agent".ToSqlValue();
                                break;
                            case 2:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Contractant, affaire, échéance, talent, agent".ToSqlValue();
                                break;
                            default:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Agent, talent, affaire, échéance, contractant".ToSqlValue();
                                break;
                        }
                    }
                    #endregion
                    break;
                case "LettreRelanceContractant001":
                case "LettreRelanceContractant002":
                //NBA: le 27/06/2019 fiche 789
                case "LettreRelanceContractant004":
                case "LettreRelanceContractant":
                    #region LettreRelanceContractantX
                    {
                        string idContractant = reportConfig.getSTIParam("IdContractant");
                        string nomContractant = reportConfig.getSTIParam("DebutContractant");
                        string idAffaire = reportConfig.getSTIParam("DebutAffaire");
                        //initialisation de l'adresse depuis le contractant
                        ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);
                        ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
                        VMAdresse adresse = serviceAdresse.GetAdresse<VMContractant>(CurrentUser.UserSocieteLoginCode, idContractant.GetDecimalValue(), CST_Common.STI_ADRESSE_CORRESP);
                        VMAffaire vmAffaire = null;
                        VMContractant vmContractant = null;
                        //Relance papier pour un contractant
                        if (string.IsNullOrEmpty(idAffaire) == false)
                        {
                            decimal affId = idAffaire.GetDecimalValue();
                            ServiceAffaire serviceAffaire = new ServiceAffaire(CurrentUser);
                            vmAffaire = serviceAffaire.GetAffaire(affId);
                        }
                        string idOeuvre = reportConfig.getSTIParam("DebutOeuvre");
                        if (string.IsNullOrEmpty(idOeuvre) == false)
                        {
                            ServiceAffaire serviceAffaire = new ServiceAffaire(CurrentUser);
                            decimal id = idOeuvre.GetDecimalValue();
                            ServiceOeuvre serviceOeuvre = new ServiceOeuvre(CurrentUser);
                            VMOeuvre vmOeuvre = serviceOeuvre.Detail(id);
                            vmAffaire = serviceAffaire.GetListeAffairesByOeuvre(id)
                                ?.Where(a => a.SOCI_CODE == CurrentSociete.SOCI_CODE)?.FirstOrDefault();
                        }
                        if (vmAffaire != null)
                        {
                            using (EFDbContext _context = new EFDbContext())
                            {
                                //Max ECHE_RANG
                                decimal? dernierRang = _context
                                    .Echeance.Where(e => e.AFFA_ID == vmAffaire.AFFA_ID && e.SOCI_CODE == CurrentSociete.SOCI_CODE)
                                    .ToList().Max(e => e.ECHE_RANG);
                                //eche_tier_payr
                                idContractant = _context.Echeance
                                    .FirstOrDefault(e => e.AFFA_ID == vmAffaire.AFFA_ID
                                    && e.SOCI_CODE == CurrentSociete.SOCI_CODE
                                    && e.ECHE_RANG == dernierRang)
                                    ?.ECHE_TIER_PAYR.GetStringValue();
                                if (string.IsNullOrEmpty(idContractant) == false)
                                {
                                    adresse = serviceAdresse.GetAdresse<VMContractant>(CurrentUser.UserSocieteLoginCode, idContractant.GetDecimalValue(), CST_Common.STI_ADRESSE_CORRESP);
                                }
                                else
                                {
                                    idContractant = vmAffaire.AFFA_CONT_COUR_ID.GetStringValue();
                                    adresse = serviceAdresse.GetAdresse<VMContractant>(CurrentUser.UserSocieteLoginCode, idContractant.GetDecimalValue(), CST_Common.STI_ADRESSE_CORRESP);
                                }
                            }
                        }
                        vmContractant = serviceContractant.GetContractant(idContractant.GetDecimalValue());
                        string pays = adresse?.PAYS_CODE;
                        ServiceTabRef serviceTabRef = new ServiceTabRef(CurrentSociete.SOCI_CODE);
                        pays = serviceTabRef.LoadTabRefFromDataStore<VMPays>().FirstOrDefault(p => p.PAYS_CODE == pays)?.PAYS_LIBE;
                        rd.DataDefinition.FormulaFields["Adre1"].Text = adresse?.ADRE_ADR1.FormatSql().ToSqlValue();
                        rd.DataDefinition.FormulaFields["Adre2"].Text = adresse?.ADRE_ADR2.FormatSql().ToSqlValue();
                        rd.DataDefinition.FormulaFields["Adre3"].Text = adresse?.ADRE_ADR3.FormatSql().ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomContractant"].Text = vmContractant.CONT_NOM.FormatSql().ToSqlValue();
                        rd.DataDefinition.FormulaFields["ID"].Text = idContractant.FormatSql().ToSqlValue();
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        rd.DataDefinition.FormulaFields["DateArrete"].Text = FinDate.ToSqlValue();
                        string TypeRelance = reportConfig.getSTIParam("TypeRelance");
                        rd.DataDefinition.FormulaFields["TypeRelance"].Text = TypeRelance.ToSqlValue();
                        rd.DataDefinition.FormulaFields["CP"].Text = adresse?.ADRE_CP.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Ville"].Text = adresse?.ADRE_VILL.FormatSql().ToSqlValue();
                        rd.DataDefinition.FormulaFields["Pays"].Text = pays.ToSqlValue();
                    }
                    #endregion
                    break;
                case "EditJournalFacturesAvoirsCommissions":
                    #region EditJournalFacturesAvoirsCommissions
                    {
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        string DebutExerciceDate = reportConfig.getSTIParam("DebutExerciceDate");
                        string FinExerciceDate = reportConfig.getSTIParam("FinExerciceDate");
                        DateTime ExerciceDateDebut = Convert.ToDateTime(DebutExerciceDate);
                        DateTime ExerciceDateFin = Convert.ToDateTime(FinExerciceDate);
                        string periode =
                            $"Exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} ("
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")}) Jour/Mois : "
                            + $"{DebutDate}"
                            + $" à l'exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} ("
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")}) Jour/Mois : "
                            + $"{FinDate}";
                        rd.DataDefinition.FormulaFields["Periode"].Text = periode.FormatSql().ToSqlValue();
                        int SensTri = reportConfig.getSTIParam("SensTri").GetIntValue();
                        switch (SensTri)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri ascendant sur Numéro de Facture et Date ".ToSqlValue();
                                break;
                            case 1:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri descendant sur Numéro de Facture et Date ".ToSqlValue();
                                break;
                        }
                        int Type = reportConfig.getSTIParam("Type").GetIntValue();
                        int FacturesEtAvoirs = reportConfig.getSTIParam("FacturesEtAvoirs").GetIntValue();
                        switch (FacturesEtAvoirs)
                        {
                            case 0:
                                switch (Type)
                                {
                                    case 0:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Factures et avoirs transférés et non transférés".ToSqlValue();
                                        break;
                                    case 1:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Uniquement les avoirs transférés et non transférés".ToSqlValue();
                                        break;
                                    case 2:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Uniquement les factures transférés et non transférés".ToSqlValue();
                                        break;
                                }
                                break;
                            case 1:
                                switch (Type)
                                {
                                    case 0:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Factures et avoirs transférés en comptabilité".ToSqlValue();
                                        break;
                                    case 1:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Uniquement les avoirs transférés en comptabilité".ToSqlValue();
                                        break;
                                    case 2:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Uniquement les factures transférés en comptabilité".ToSqlValue();
                                        break;
                                }
                                break;
                            case 2:
                                switch (Type)
                                {
                                    case 0:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Factures et avoirs non transférés en comptabilité".ToSqlValue();
                                        break;
                                    case 1:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Uniquement les avoirs non transférés en comptabilité".ToSqlValue();
                                        break;
                                    case 2:
                                        rd.DataDefinition.FormulaFields["Facture"].Text = "Uniquement les factures non transférés en comptabilité".ToSqlValue();
                                        break;
                                }
                                break;

                        }
                    }
                    #endregion
                    break;
                case "EditJournalFacturesAvoirsTalents":
                    #region EditJournalFacturesAvoirsTalents
                    {
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        string DebutExerciceDate = reportConfig.getSTIParam("DebutExerciceDate");
                        string FinExerciceDate = reportConfig.getSTIParam("FinExerciceDate");
                        DateTime ExerciceDateDebut = Convert.ToDateTime(DebutExerciceDate);
                        DateTime ExerciceDateFin = Convert.ToDateTime(FinExerciceDate);
                        string periode =
                            $"Exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} ("
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")}) Jour/Mois : "
                            + $"{DebutDate}"
                            + $" à l'exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} ("
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")}) Jour/Mois : "
                            + $"{FinDate}";
                        rd.DataDefinition.FormulaFields["Periode"].Text = periode.FormatSql().ToSqlValue();
                        int SensTri = reportConfig.getSTIParam("SensTri").GetIntValue();
                        switch (SensTri)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri ascendant sur Numéro de Facture et Date".ToSqlValue();
                                break;
                            case 1:
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri descendant sur Numéro de Facture et Date".ToSqlValue();
                                break;
                        }
                        string NumFactureDebut = reportConfig.getSTIParam("NumFactureDebut");
                        string NumFactureFin = reportConfig.getSTIParam("NumFactureFin");
                        string OriginalNumFactureDebut = reportConfig.getSTIParam("OriginalNumFactureDebut");
                        string OriginalNumFactureFin = reportConfig.getSTIParam("OriginalNumFactureFin");

                        if (string.IsNullOrEmpty(NumFactureDebut) && string.IsNullOrEmpty(NumFactureFin))
                        {
                            rd.DataDefinition.FormulaFields["Facture"].Text = "Toutes les Factures et Avoirs".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Facture"].Text =
                                $"Factures et Avoirs compris entre {OriginalNumFactureDebut} et {OriginalNumFactureFin}".ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditJournalProvision":
                    #region EditJournalProvision
                    {
                        string DebutExerciceDate = reportConfig.getSTIParam("DebutExerciceDate");
                        string FinExerciceDate = reportConfig.getSTIParam("FinExerciceDate");
                        DateTime ExerciceDateDebut = Convert.ToDateTime(DebutExerciceDate);
                        DateTime ExerciceDateFin = Convert.ToDateTime(FinExerciceDate);
                        string periode =
                            $"Exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year}";
                        rd.DataDefinition.FormulaFields["Periode"].Text = periode.FormatSql().ToSqlValue();
                        break;
                    }
                #endregion
                case "EditJournalMvtsFondsBancairesComptabilisables":
                    #region EditJournalMvtsFondsBancairesComptabilisables
                    {
                        string TymoCode = reportConfig.getSTIParam("TymoCode");
                        if (string.IsNullOrEmpty(TymoCode))
                        {
                            rd.DataDefinition.FormulaFields["TypeMvtFonds"].Text = "Mouvements de Fonds de type : Tous".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TypeMvtFonds"].Text = $"Mouvements de Fonds de type : {TymoCode}".FormatSql().ToSqlValue();
                        }
                        int Totalisations = reportConfig.getSTIParam("Totalisations").GetIntValue();
                        if (Totalisations == 1)
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "Totalisation Uniquement".FormatSql().ToSqlValue();
                        }

                        string Transfert = reportConfig.getSTIParam("Transfert");
                        switch (Transfert)
                        {
                            case "T_NT":
                                rd.DataDefinition.FormulaFields["Transfert"].Text = "Mvts de Fonds Transférés et non Transférés en Comptabilité".FormatSql().ToSqlValue();
                                break;
                            case "T":
                                rd.DataDefinition.FormulaFields["Transfert"].Text = "Mvts de Fonds Transférés en Comptabilité".FormatSql().ToSqlValue();
                                break;
                            case "NT":
                                rd.DataDefinition.FormulaFields["Transfert"].Text = "Mvts de Fonds non Transférés en Comptabilité".FormatSql().ToSqlValue();
                                break;
                        }

                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        string DebutExerciceDate = reportConfig.getSTIParam("DebutExerciceDate");
                        string FinExerciceDate = reportConfig.getSTIParam("FinExerciceDate");
                        DateTime ExerciceDateDebut = Convert.ToDateTime(DebutExerciceDate);
                        DateTime ExerciceDateFin = Convert.ToDateTime(FinExerciceDate);

                        string periode =
                            $"Exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} "
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")} Jour/Mois : "
                            + $"{DebutDate}"
                            + $" à l'exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} "
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")}) Jour/Mois : "
                            + $"{FinDate}";
                        rd.DataDefinition.FormulaFields["Periode"].Text = periode.FormatSql().ToSqlValue();


                    }
                    break;
                #endregion
                case "EditJournalMvtsFondsNonComptabilisables":
                    #region EditJournalMvtsFondsNonComptabilisables
                    {
                        int TriMajeur = reportConfig.getSTIParam("TriMajeur").GetIntValue();
                        if (TriMajeur == 0)
                        {
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Pas de tri majeur sur les comptables".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur sur les comptables".ToSqlValue();
                        }
                        string TymoCode = reportConfig.getSTIParam("TymoCode");
                        if (string.IsNullOrEmpty(TymoCode))
                        {
                            rd.DataDefinition.FormulaFields["TypeMvtFonds"].Text = "Pas de Filtres sur les Mouvement de Fonds Comptabilisables".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TypeMvtFonds"].Text = $"Filtre sur les Mouvements de Fonds Comptabilisables de type {TymoCode}".ToSqlValue();
                        }
                        int Totalisations = reportConfig.getSTIParam("Totalisations").GetIntValue();
                        if (Totalisations == 1)
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "Totalisation Uniquement".FormatSql().ToSqlValue();
                        }

                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        DateTime ExerciceDateDebut = Convert.ToDateTime(CurrentSociete.SOCI_EXCO_COUR_DEBU);
                        DateTime ExerciceDateFin = Convert.ToDateTime(CurrentSociete.SOCI_EXCO_COUR_FIN);
                        string periode =
                            $"Exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} "
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")} Jour/Mois : "
                            + $"{DebutDate}"
                            + $" à l'exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} "
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")} Jour/Mois : "
                            + $"{FinDate}";
                        rd.DataDefinition.FormulaFields["Periode"].Text = periode.FormatSql().ToSqlValue();
                    }
                    break;
                #endregion
                case "EditJournalAutresMvtsFondsComptabilisables":
                case "EditJournalAutresMvtsFondsComptabilisablesTriParDate":
                    #region EditJournalAutresMvtsFondsComptabilisablesX
                    {
                        string TymoCode = reportConfig.getSTIParam("TymoCode");
                        if (string.IsNullOrEmpty(TymoCode))
                        {
                            rd.DataDefinition.FormulaFields["TypeMvtFonds"].Text = "Mouvements de Fonds de type : Tous".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TypeMvtFonds"].Text = $"Mouvements de Fonds de type : {TymoCode}".FormatSql().ToSqlValue();
                        }
                        int Totalisations = reportConfig.getSTIParam("Totalisations").GetIntValue();
                        if (Totalisations == 1)
                        {
                            rd.DataDefinition.FormulaFields["Totalisation"].Text = "Totalisation Uniquement".FormatSql().ToSqlValue();
                        }
                        string Transfert = reportConfig.getSTIParam("Transfert");
                        switch (Transfert)
                        {
                            case "T_NT":
                                rd.DataDefinition.FormulaFields["Transfert"].Text = "Mvts de Fonds Transférés et non Transférés en Comptabilité".FormatSql().ToSqlValue();
                                break;
                            case "T":
                                rd.DataDefinition.FormulaFields["Transfert"].Text = "Mvts de Fonds Transférés en Comptabilité".FormatSql().ToSqlValue();
                                break;
                            case "NT":
                                rd.DataDefinition.FormulaFields["Transfert"].Text = "Mvts de Fonds non Transférés en Comptabilité".FormatSql().ToSqlValue();
                                break;
                        }

                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        string DebutExerciceDate = reportConfig.getSTIParam("DebutExerciceDate");
                        string FinExerciceDate = reportConfig.getSTIParam("FinExerciceDate");
                        DateTime ExerciceDateDebut = Convert.ToDateTime(DebutExerciceDate);
                        DateTime ExerciceDateFin = Convert.ToDateTime(FinExerciceDate);

                        string periode =
                            $"Exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} "
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")} Jour/Mois : "
                            + $"{DebutDate}"
                            + $" à l'exercice : {ExerciceDateDebut.Year}/{ExerciceDateFin.Year} "
                            + $"{ExerciceDateDebut.ToString("MMMM yyyy")} Jour/Mois : "
                            + $"{FinDate}";
                        rd.DataDefinition.FormulaFields["Periode"].Text = periode.FormatSql().ToSqlValue();
                    }
                    break;
                #endregion
                case "EditListeCHAattenteVentilation":
                    #region EditJournalAutresMvtsFondsComptabilisablesX
                    {
                        int TypeSelectionComptable = reportConfig.getSTIParam("TypeSelectionComptable").GetIntValue();
                        switch (TypeSelectionComptable)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Statut"].Text = "Filtre sur tous les CHA".ToSqlValue();
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur n° CHA".ToSqlValue();
                                break;

                            case 1:
                                string ComptableDebut = reportConfig.getSTIParam("ComptableDebut");
                                string ComptableFin = reportConfig.getSTIParam("ComptableFin");
                                if (ComptableDebut == ComptableFin)
                                {
                                    rd.DataDefinition.FormulaFields["Statut"].Text = $"Filtre sur le comptable {ComptableFin}".ToSqlValue();
                                }
                                else
                                {
                                    rd.DataDefinition.FormulaFields["Statut"].Text = $"Filtre sur les comptables compris entre {ComptableDebut} et {ComptableFin}".ToSqlValue();
                                }
                                rd.DataDefinition.FormulaFields["Tri"].Text = "Tri sur Comptable, n° CHA".ToSqlValue();
                                break;
                        }
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        if (string.IsNullOrEmpty(DebutDate) && string.IsNullOrEmpty(FinDate))
                        {
                            rd.DataDefinition.FormulaFields["Periode"].Text = "Pas de filtre sur une période".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Periode"].Text = $"Filtre sur la période comprise entre {DebutDate} et {FinDate}".ToSqlValue();
                        }
                        break;
                    }
                #endregion
                case "EditListeDetailVentilationsMvtsFondsCompta":
                case "EditListeDetailVentilationsMvtsFondsCompta2":
                    #region EditListeDetailVentilationsMvtsFondsComptaX
                    {
                        int TriMajeur = reportConfig.getSTIParam("TriMajeur").GetIntValue();
                        if (TriMajeur == 0)
                        {
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = "".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur sur les comptables".ToSqlValue();
                        }
                        string TymoCode = (string.IsNullOrEmpty(reportConfig.getSTIParam("TymoCode")) == true) ? "Tous" : reportConfig.getSTIParam("TymoCode");
                        rd.DataDefinition.FormulaFields["TypeMvtFonds"].Text = $"Type de mouvement de fonds : {TymoCode}".ToSqlValue();
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        rd.DataDefinition.FormulaFields["Periode"].Text = $"Pour la période du {DebutDate} au {FinDate}".ToSqlValue();
                    }
                    break;
                #endregion
                case "EditAideDeclarationTVACommissions":
                    #region EditAideDeclarationTVACommissions
                    {
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        DateTime PeriodeDateDebut = Convert.ToDateTime(DebutDate);
                        DateTime PeriodeDateFin = Convert.ToDateTime(FinDate);
                        string title =
                           $"Etat d'Aide à la Déclaration de TVA Commissions du {PeriodeDateDebut.ToString("MM / yyyy")}"
                           + $" au {PeriodeDateFin.ToString("MM / yyyy")}";
                        rd.DataDefinition.FormulaFields["Titre"].Text = title.FormatSql().ToSqlValue();
                        string CodeTVA = reportConfig.getSTIParam("CodeTVA");
                        if (string.IsNullOrEmpty(CodeTVA))
                        {
                            rd.DataDefinition.FormulaFields["Filtre"].Text = "Filtre : Tous les codes TVA".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Filtre"].Text = $"Filtre : Code TVA  {CodeTVA}".ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditAideDeclarationTVATalent":
                    #region EditAideDeclarationTVATalent
                    {
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        DateTime PeriodeDateDebut = Convert.ToDateTime(DebutDate);
                        DateTime PeriodeDateFin = Convert.ToDateTime(FinDate);
                        string title =
                           $"Etat d'Aide à la Déclaration de TVA Talents du {PeriodeDateDebut.ToString("MM / yyyy")}"
                           + $" au {PeriodeDateFin.ToString("MM / yyyy")}";
                        rd.DataDefinition.FormulaFields["Titre"].Text = title.FormatSql().ToSqlValue();

                        string DebutTalent = reportConfig.getSTIParam("DebutTalent");
                        string FinTalent = reportConfig.getSTIParam("FinTalent");
                        if (string.IsNullOrEmpty(DebutTalent))
                        {
                            rd.DataDefinition.FormulaFields["Filtre"].Text = "Filtre : Tous les talents".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Filtre"].Text = $"Filtre : Talents compris entre {DebutTalent} et {FinTalent}".ToSqlValue();
                        }
                        string CodeTVA = reportConfig.getSTIParam("CodeTVA");
                        if (string.IsNullOrEmpty(CodeTVA))
                        {
                            rd.DataDefinition.FormulaFields["TVATalent"].Text = "Filtre : Tous les codes TVA".ToSqlValue();
                        }
                        else
                        {
                            ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
                            string tVATalentText = serviceTalent.ListeTVATalent("TTVA_LIBE")
                                .FirstOrDefault(t => t.TTVA_CODE == CodeTVA.GetDecimalValue()).TTVA_LIBE_TTVA_TAUX;
                            rd.DataDefinition.FormulaFields["TVATalent"].Text = tVATalentText.ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "ReleveOpeComptCourant":
                    #region ReleveOpeComptCourant
                    {
                        string SelectionParticuliere = reportConfig.getSTIParam("SelectionParticuliere");
                        bool bTalent = reportConfig.getSTIParam("bTalent").GetBoolValue();
                        string TALE_ID = reportConfig.getSTIParam("TALE_ID");
                        string Comptable = reportConfig.getSTIParam("Comptable");
                        ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
                        string ComptableName = serviceContractant.ListContractantComptable()
                            .FirstOrDefault(i => i.ItemCode == Comptable)?.ItemLabel;
                        switch (SelectionParticuliere.ToUpper())
                        {
                            case CST_Common.STI_OUI:
                                if (bTalent)
                                {
                                    rd.DataDefinition.FormulaFields["Selection"].Text =
                                        $"Pour le N° de compte talent {TALE_ID}".ToSqlValue();
                                }
                                else
                                {
                                    rd.DataDefinition.FormulaFields["Selection"].Text =
                                        $"Pour le N° de compte ayant-droit {TALE_ID}".ToSqlValue();
                                }
                                break;
                            case CST_Common.STI_NON:
                                if (bTalent)
                                {
                                    rd.DataDefinition.FormulaFields["Selection"].Text =
                                        $"Pour les talents ayant {ComptableName} comme comptable".ToSqlValue();
                                }
                                else
                                {
                                    rd.DataDefinition.FormulaFields["Selection"].Text =
                                        $"Pour les ayant-droits ayant {ComptableName} comme comptable".ToSqlValue();
                                }
                                break;
                            default:
                                if (bTalent)
                                {
                                    rd.DataDefinition.FormulaFields["Selection"].Text = "Tous les talents".ToSqlValue();
                                }
                                else
                                {
                                    rd.DataDefinition.FormulaFields["Selection"].Text = "Tous les ayant-droits".ToSqlValue();
                                }
                                break;
                        }

                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        if (string.IsNullOrEmpty(DebutDate) == false && string.IsNullOrEmpty(FinDate) == false)
                        {
                            rd.DataDefinition.FormulaFields["Periode"].Text =
                                $"du {DebutDate} au {FinDate}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["SoldeDebut"].Text =
                                $"Solde au {DebutDate}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["SoldeFin"].Text =
                                $"Solde au {FinDate}".ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditionTalentTVA":
                    #region EditionTalentTVA
                    {
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        DateTime DebutDateDT = Convert.ToDateTime(DebutDate);
                        rd.DataDefinition.FormulaFields["Anneen"].Text = $"{DebutDateDT.Year}".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Anneen-1"].Text = $"{DebutDateDT.Year - 1}".ToSqlValue();
                    }
                    break;
                #endregion
                case "EditListeMandatsRenouveler":
                    #region EditListeMandatsRenouveler
                    {
                        // type de mandats
                        string TypeMandat = reportConfig.getSTIParam("TypeMandat");
                        if (string.IsNullOrEmpty(TypeMandat))
                        {
                            rd.DataDefinition.FormulaFields["TypeMandat"].Text = "Type de mandats : tous".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["TypeMandat"].Text = $"Type de mandats : {TypeMandat}".FormatSql().ToSqlValue();
                        }
                        //nombre de mois
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        rd.DataDefinition.FormulaFields["NbMois"].Text =
                            $"Surveillance entre le {DebutDate} et le {FinDate}".FormatSql().ToSqlValue();
                        //agent
                        bool AvecTaciteReconduction = reportConfig.getSTIParam("AvecTaciteReconduction").GetBoolValue();
                        if (AvecTaciteReconduction)
                        {
                            rd.DataDefinition.FormulaFields["TaciteReconduction"].Text = "Seulement avec tacite reconduction ".FormatSql().ToSqlValue();
                        }
                        string AgentInterne = reportConfig.getSTIParam("AgentInterne");
                        if (string.IsNullOrEmpty(AgentInterne))
                        {
                            rd.DataDefinition.FormulaFields["Agent"].Text = "Tous les agents".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Agent"].Text = $"Agent : {AgentInterne}".FormatSql().ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditListeMandatsEnAttenteARelancer":
                    #region EditListeMandatsEnAttenteARelancer
                    {
                        string SautDePage = reportConfig.getSTIParam("SautDePage");
                        rd.DataDefinition.FormulaFields["SautDePage"].Text = $"{SautDePage}".FormatSql().ToSqlValue();
                    }
                    break;
                #endregion
                case "EditListeOeuvresSansAffaires":
                    #region EditListeOeuvresSansAffaires
                    {
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        if (string.IsNullOrEmpty(DebutDate) == true && string.IsNullOrEmpty(FinDate) == true)
                        {
                            rd.DataDefinition.FormulaFields["Periode"].Text = $"Pas de filtre sur une période".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Periode"].Text =
                                $"Filtre sur la période comprise entre {DebutDate} et {FinDate}".FormatSql().ToSqlValue();
                        }
                        string SocieteCode = reportConfig.getSTIParam("SocieteCode");
                        //ajout du nom de la societe au titre
                        if (string.IsNullOrEmpty(SocieteCode) == false)
                        {
                            string sociLib = RefDataUI.GetList<VMSociete>().FirstOrDefault(item => item.SOCI_CODE == SocieteCode).SOCI_LIBE;
                            rd.DataDefinition.FormulaFields["Titre"].Text = $"{reportConfig.reportKendoTitle} {sociLib}".ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditListeOeuvresModifiees":
                    #region EditListeOeuvresModifiees
                    {
                        //tri
                        int Tri = reportConfig.getSTIParam("Tri").GetIntValue();
                        switch (Tri)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Tri"].Text =
                                    "Tri alpha par titre courant".ToSqlValue();
                                break;
                            case 1:
                                rd.DataDefinition.FormulaFields["Tri"].Text =
                                    "Tri alpha par ancien titre".ToSqlValue();
                                break;
                            case 2:
                                rd.DataDefinition.FormulaFields["Tri"].Text =
                                    "Tri alpha par producteur / éditeur".ToSqlValue();
                                break;
                            case 3:
                                rd.DataDefinition.FormulaFields["Tri"].Text =
                                    "Tri par date mutation".ToSqlValue();
                                break;
                        }
                        //filtre sur la date de création
                        string debutDate = reportConfig.getSTIParam("debutDate");
                        string finDate = reportConfig.getSTIParam("finDate");
                        if (string.IsNullOrEmpty(debutDate) && string.IsNullOrEmpty(finDate))
                        {
                            rd.DataDefinition.FormulaFields["Periode"].Text =
                                    "Pas de filtre sur la date de création".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Periode"].Text =
                                    $"Filtre sur la date de mutation comprise entre le {debutDate} et {finDate}".ToSqlValue();
                        }
                        //filtre sur le titre
                        string Titre = reportConfig.getSTIParam("Titre");
                        if (string.IsNullOrEmpty(Titre))
                        {
                            rd.DataDefinition.FormulaFields["FiltreTitre"].Text =
                                    "Pas de filtre sur les titres".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["FiltreTitre"].Text =
                                    $"Ancien et nouveau Titre : {Titre.FormatSql()} ".ToSqlValue();
                        }
                        //filtre sur la catégorie d'oeuvre
                        string CategorieOeuvre = reportConfig.getSTIParam("CategorieOeuvre");
                        if (string.IsNullOrEmpty(CategorieOeuvre))
                        {
                            rd.DataDefinition.FormulaFields["CatOeuvre"].Text =
                                    "Pas de filtre sur la catégorie d''oeuvre".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["CatOeuvre"].Text =
                                    $"Catégorie d''oeuvre : {CategorieOeuvre.FormatSql()} ".ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditTalent":
                    #region EditTalent
                    {
                        //filtre sur l'Annee
                        string AnneeNaissance = reportConfig.getSTIParam("AnneeNaissance");
                        if (string.IsNullOrEmpty(AnneeNaissance))
                        {
                            rd.DataDefinition.FormulaFields["Annee"].Text =
                                    "Aucune année de naissance".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Annee"].Text =
                                    $"Filtre sur l'année {AnneeNaissance}".FormatSql().ToSqlValue();
                        }
                        //filtre sur l'Metier
                        string Metier = reportConfig.getSTIParam("Metier");
                        if (string.IsNullOrEmpty(Metier))
                        {
                            rd.DataDefinition.FormulaFields["Metier"].Text =
                                    "Tous les métiers".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Metier"].Text =
                                    $"Filtre sur le métier {Metier}".FormatSql().ToSqlValue();
                        }
                        //filtre sur l'Sexe
                        string Sexe = reportConfig.getSTIParam("Sexe");
                        if (string.IsNullOrEmpty(Sexe))
                        {
                            rd.DataDefinition.FormulaFields["Sexe"].Text =
                                    "Tous les sexes".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Sexe"].Text =
                                    $"Filtre sur le sexe {Sexe}".FormatSql().ToSqlValue();
                        }
                        //filtre sur la Langue
                        string Langue = reportConfig.getSTIParam("Langue");
                        if (string.IsNullOrEmpty(Langue))
                        {
                            rd.DataDefinition.FormulaFields["Langue"].Text =
                                    "Toutes les langues parlées".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Langue"].Text =
                                    $"Filtre sur la langue  {Langue}".FormatSql().ToSqlValue();
                        }
                        //filtre sur la Sport
                        string Sport = reportConfig.getSTIParam("Sport");
                        if (string.IsNullOrEmpty(Sport))
                        {
                            rd.DataDefinition.FormulaFields["Sport"].Text =
                                    "Tous les sports pratiqués".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Sport"].Text =
                                    $"Filtre sur le sport {Sport}".FormatSql().ToSqlValue();
                        }
                        //filtre sur la taille
                        string TailleMin = reportConfig.getSTIParam("TailleMin");
                        if (string.IsNullOrEmpty(TailleMin))
                        {
                            rd.DataDefinition.FormulaFields["Taille"].Text =
                                    "Aucune taille".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            string TailleMax = reportConfig.getSTIParam("TailleMax");
                            if (string.IsNullOrEmpty(TailleMax))
                            {
                                rd.DataDefinition.FormulaFields["Taille"].Text =
                                        $"Filtre sur la taille {TailleMin} cm".FormatSql().ToSqlValue();
                            }
                            else
                            {
                                rd.DataDefinition.FormulaFields["Taille"].Text =
                                        $"Filtre sur la taille entre {TailleMin} cm et {TailleMax} cm".FormatSql().ToSqlValue();
                            }
                        }
                        //sens tri
                        string sensTri = (reportConfig.getSTIParam("SensTri").GetIntValue() == 0) ? "ascendant" : "descendant";
                        //Tri
                        int Tri = reportConfig.getSTIParam("Tri").GetIntValue();
                        if (Tri == 0)
                        {
                            rd.DataDefinition.FormulaFields["Tri"].Text =
                                    $"Tri {sensTri} par identifiant".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Tri"].Text =
                                    $"Tri {sensTri} par pseudonyme".FormatSql().ToSqlValue();
                        }
                        //CommentaireTalent
                        string CommentaireTalent = (reportConfig.getSTIParam("CommentaireTalent").GetBoolValue() == true) ? "Avec" : "Sans";
                        rd.DataDefinition.FormulaFields["CommTalent"].Text =
                                $"{CommentaireTalent} commentaire des talents".FormatSql().ToSqlValue();
                        //CommentaireMandat
                        string CommentaireMandat = (reportConfig.getSTIParam("CommentaireMandat").GetBoolValue() == true) ? "Avec" : "Sans";
                        rd.DataDefinition.FormulaFields["CommMandat"].Text =
                                $"{CommentaireMandat} commentaire des mandats".FormatSql().ToSqlValue();
                    }
                    break;
                #endregion
                case "EditionListeTalentDCD":
                    #region EditionListeTalentDCD
                    {
                        bool SautDePage = reportConfig.getSTIParam("SautDePage").GetBoolValue();
                        int TypeSelection = reportConfig.getSTIParam("TypeSelection").GetIntValue();
                        switch (TypeSelection)
                        {
                            case 0:
                                rd.DataDefinition.FormulaFields["Talent"].Text =
                                        "Visualisation de tous les talents décédés.".FormatSql().ToSqlValue();
                                break;
                            case 1:
                                rd.DataDefinition.FormulaFields["Talent"].Text =
                                        "Visualisation des talents sans ayant droit.".FormatSql().ToSqlValue();
                                break;
                            case 2:
                                rd.DataDefinition.FormulaFields["Talent"].Text =
                                        "Visualisation des talents avec mandat successoral défini.".FormatSql().ToSqlValue();
                                break;
                            case 3:
                                rd.DataDefinition.FormulaFields["Talent"].Text =
                                        "Visualisation des talents avec ayant droit défini.".FormatSql().ToSqlValue();
                                break;
                        }
                        if (SautDePage)
                        {
                            rd.DataDefinition.FormulaFields["SautPage"].Text = "1".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["SautPage"].Text = "0".ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "ListeDesTalentsAvecCvNonDemande":
                    #region ListeDesTalentsAvecCvNonDemande
                    {
                        string Metier = reportConfig.getSTIParam("Metier");
                        string Statut = reportConfig.getSTIParam("Statut");
                        string Agent = reportConfig.getSTIParam("Agent");
                        if (string.IsNullOrEmpty(Metier) == false)
                        {
                            rd.DataDefinition.FormulaFields["Metier"].Text =
                                $"Métier : {Metier}".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Metier"].Text =
                                "Métier : Tous".FormatSql().ToSqlValue();
                        }
                        if (string.IsNullOrEmpty(Statut) == false)
                        {
                            rd.DataDefinition.FormulaFields["Statut"].Text =
                                $"Statut : {Statut}".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Statut"].Text =
                                "Statut : Tous".FormatSql().ToSqlValue();
                        }

                        if (string.IsNullOrEmpty(Agent) == false)
                        {
                            rd.DataDefinition.FormulaFields["Agent"].Text =
                                $"Agent : {Agent}".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Agent"].Text =
                                "Agent : Tous".FormatSql().ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "ListePlanning":
                    #region ListePlanning
                    {
                        bool PeriodeInterval = reportConfig.getSTIParam("PeriodeInterval").GetBoolValue();
                        string DebutDate = reportConfig.getSTIParam("DebutDate");
                        string FinDate = reportConfig.getSTIParam("FinDate");
                        string DateSelection = reportConfig.getSTIParam("DateSelection");

                        if (PeriodeInterval == true)
                        {
                            rd.DataDefinition.FormulaFields["Planning"].Text =
                                $"Planning du {DebutDate} au {FinDate}".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Planning"].Text =
                                $"Planning du {DateSelection}".FormatSql().ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditionDeclarationMensuelle":
                case "EditionRecapitulationParCategoriesProfessionnelles":
                    #region EditionDeclarationMensuelle
                    {
                        string DateLimite = reportConfig.getSTIParam("DateLimite");
                        DateTime? DateLimiteDT = DateLimite.GetDateValue();
                        bool EditionOfficielle = reportConfig.getSTIParam("EditionOfficielle").GetBoolValue();
                        if (EditionOfficielle)
                        {
                            rd.DataDefinition.FormulaFields["Provisoire"].Text = "".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Provisoire"].Text = "provisoire".ToSqlValue();
                        }
                        string periode = $"Mois : {DateLimiteDT?.ToString(CST_Core.NEO_MONTH_NAME_DATE_FORMAT)}"
                            + $"    Année : {DateLimiteDT?.ToString(CST_Core.NEO_YEAR_DATE_FORMAT)}";
                        rd.DataDefinition.FormulaFields["Periode"].Text = periode.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Licence"].Text = $"Licence : {CurrentSociete.SOCI_LICE}".ToSqlValue();
                    }
                    break;
                #endregion
                case "EditSuiviEcheNonFactAndFactImp":
                    #region EditSuiviEcheNonFactAndFactImp
                    {
                        string DateDebut = reportConfig.getSTIParam("DateDebut");
                        string DateFin = reportConfig.getSTIParam("DateFin");
                        string Agent = reportConfig.getSTIParam("Agent");
                        int TypeEcheance = reportConfig.getSTIParam("TypeEcheance").GetIntValue();
                        if (TypeEcheance == 0)
                        {
                            switch (reportConfig.RemplirTamponMethodName)
                            {
                                case "RempliTamponEditionEcheancesNonFactureesCertAndNotCert":
                                    rd.DataDefinition.FormulaFields["Titre"].Text = "Etat des Echéances non facturées".ToSqlValue();
                                    break;
                                case "RempliTamponEditionEcheancesFactureesNonpayees":
                                    rd.DataDefinition.FormulaFields["Titre"].Text = "Etat des Echéances impayées".ToSqlValue();
                                    break;
                            }
                        }
                        if (string.IsNullOrEmpty(DateDebut) == true && string.IsNullOrEmpty(DateFin) == true)
                        {
                            rd.DataDefinition.FormulaFields["DateEcheance"].Text =
                                $"Toutes les dates d'échéances"
                                .FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["DateEcheance"].Text =
                                $"Filtre sur les dates d'échéances comprises entre {DateDebut} et {DateFin}"
                                .FormatSql().ToSqlValue();
                        }
                        if (string.IsNullOrEmpty(Agent) == true)
                        {
                            rd.DataDefinition.FormulaFields["Agent"].Text = "Tous les agents".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Agent"].Text = $"Filtre sur l'agent {Agent}"
                                .FormatSql().ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditionAnomalieBatchFacturation":
                    #region EditionAnomalieBatchFacturation
                    {
                        string DateDebut = reportConfig.getSTIParam("debutDate");
                        string DateFin = reportConfig.getSTIParam("finDate");
                        DateTime DateDebutDT = Convert.ToDateTime(DateDebut);
                        DateTime DateFinDT = Convert.ToDateTime(DateFin);
                        string periode =
                            $"Exercice : {DateDebutDT.Year}/{DateFinDT.Year} ("
                            + $"{DateDebutDT.ToString("MMMM yyyy")}) Jour/Mois : "
                            + $"{DateDebut}"
                            + $" à l'exercice : {DateDebutDT.Year}/{DateFinDT.Year} ("
                            + $"{DateDebutDT.ToString("MMMM yyyy")}) Jour/Mois : "
                            + $"{DateFin}";
                        rd.DataDefinition.FormulaFields["Periode"].Text = periode.FormatSql().ToSqlValue();
                    }
                    break;
                #endregion
                case "EditionListeRemunerationsSupplementairesParTalent":
                    #region EditionListeRemunerationsSupplementairesParTalent
                    {
                        decimal idTalent = reportConfig.getSTIParam("IdTalent").GetDecimalValue();
                        string TypeClause = reportConfig.getSTIParam("TypeClause");
                        string SousTypeCompteur = reportConfig.getSTIParam("SousTypeCompteur");
                        string EtatCompteur = reportConfig.getSTIParam("EtatCompteur");
                        string Tri = reportConfig.getSTIParam("Tri");
                        ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
                        VMTalent vMTalent = serviceTalent.GetTalent(idTalent);
                        if (vMTalent == null)
                        {
                            rd.DataDefinition.FormulaFields["Talent"].Text = "".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Talent"].Text =
                                $"Talent : {vMTalent.TALE_PSEU_NOM} {vMTalent.TALE_PSEU_PREN}".FormatSql().ToSqlValue();
                        }
                        if (string.IsNullOrEmpty(TypeClause))
                        {
                            rd.DataDefinition.FormulaFields["Typeclause"].Text = "".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Typeclause"].Text =
                                $"Type clause : {TypeClause}".FormatSql().ToSqlValue();
                        }
                        if (string.IsNullOrEmpty(SousTypeCompteur) == false)
                        {
                            rd.DataDefinition.FormulaFields["SousTypeCompteur"].Text =
                                $"Sous type compteur : {SousTypeCompteur}".FormatSql().ToSqlValue();
                        }
                        if (EtatCompteur.ToUpper() == "ACTIFS")
                        {
                            rd.DataDefinition.FormulaFields["EtatCompteur"].Text =
                                $"Etat Compteurs : Actifs".FormatSql().ToSqlValue();
                        }
                        else if (EtatCompteur.ToUpper() == "NON_ACTIFS")
                        {
                            rd.DataDefinition.FormulaFields["EtatCompteur"].Text =
                                $"Etat Compteurs : Non actifs".FormatSql().ToSqlValue();
                        }
                        if (Tri.ToUpper() == "TITREOEUVRE")
                        {
                            rd.DataDefinition.FormulaFields["ordreTri"].Text =
                                $"Ordre de tri : Titre oeuvre".FormatSql().ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["ordreTri"].Text =
                                $"Ordre de tri : Date sortie".FormatSql().ToSqlValue();
                        }
                        break;
                    }
                #endregion
                case "EditionRib":
                    break;
                case "FicheAffaireResume":
                    decimal SommeTalent = reportConfig.getSTIParam("SommeTalent").GetDecimalValue();
                    decimal SommeComm = reportConfig.getSTIParam("SommeComm").GetDecimalValue();
                    /*
                                 .Formulas(6) = "TotalTalent = '" & Format(dTotalTalent, "### ### ##0.00") & " Euros'"
            .Formulas(7) = "TotalComm = '" & Format(dTotalComm, "### ### ##0.00") & " Euros'"
                     */
                    //MCA TODO : 24/01/2018 
                    rd.DataDefinition.FormulaFields["TotalTalent"].Text = $"{SommeTalent} Euros".ToSqlValue();
                    rd.DataDefinition.FormulaFields["TotalComm"].Text = $"{SommeComm} Euros".ToSqlValue();
                    break;

                case "FicheAffaireEcheanceCommissionsGrpTypeEche":
                case "FicheAffaireEcheanceCommissionsGrpRemu":
                case "FicheAffaireEncaissementsCommissionsTriEche":
                case "FicheAffaireEncaissementsCommissionsTriRemu":
                case "FicheAffaireEcheanceTalentTriTypeEche":
                case "FicheAffaireEcheanceTalentTriRemu":
                case "FicheAffaireEncaissementsTalentTriEche":
                case "FicheAffaireEncaissementsTalentTriRemu":
                    string tri = reportConfig.getSTIParam("Tri");
                    decimal IdTalent = reportConfig.getSTIParam("IdTalent").GetDecimalValue();
                    decimal IdContractant = reportConfig.getSTIParam("IdContractant").GetDecimalValue();
                    decimal IdOeuvre = reportConfig.getSTIParam("IdOeuvre").GetDecimalValue();
                    decimal IdAffaireDebut = reportConfig.getSTIParam("IdAffaireDebut").GetDecimalValue();
                    if (tri == "STAT_ECHEANCE" || tri == "REMU")
                    {
                        rd.DataDefinition.FormulaFields["TotauxTypeRemu"].Text = "O".ToSqlValue();
                    }
                    else
                    {
                        rd.DataDefinition.FormulaFields["TotauxTypeRemu"].Text = "N".ToSqlValue();
                    }
                    switch (tri)
                    {
                        case "EXIG":
                            rd.DataDefinition.FormulaFields["Tri"].Text = "Date".ToSqlValue();
                            break;
                        case "STAT_ECHEANCE":
                            rd.DataDefinition.FormulaFields["Tri"].Text = "Statut d'échéance".ToSqlValue();
                            break;
                        case "REMU":
                            rd.DataDefinition.FormulaFields["Tri"].Text = "Type de rémunération".ToSqlValue();
                            break;
                        case "TYPE_EHEANCE":
                            rd.DataDefinition.FormulaFields["Tri"].Text = "Type d'échéance".ToSqlValue();
                            break;
                        case "RANG":
                            rd.DataDefinition.FormulaFields["Tri"].Text = "Rang de l'échéance".ToSqlValue();
                            break;
                    }
                    if (IdTalent != 0)
                    {
                        rd.DataDefinition.FormulaFields["Filtre"].Text =
                            $"Talent : {IdTalent}    Oeuvre : {IdOeuvre}    Contractant : {IdContractant}".ToSqlValue();
                    }
                    else if (IdContractant != 0)
                    {
                        rd.DataDefinition.FormulaFields["Filtre"].Text =
                            $"Contractant : {IdContractant}      Oeuvre : {IdOeuvre}".ToSqlValue();
                    }
                    else if (IdOeuvre != 0)
                    {
                        rd.DataDefinition.FormulaFields["Filtre"].Text =
                            $"Oeuvre : {IdOeuvre}".ToSqlValue();
                    }
                    else
                    {
                        rd.DataDefinition.FormulaFields["Filtre"].Text =
                            $"Affaire : {IdAffaireDebut}".ToSqlValue();
                    }
                    if (reportConfig.reportName == "FicheAffaireEncaissementsTalentTriEche" ||
                        reportConfig.reportName == "FicheAffaireEncaissementsTalentTriRemu" ||
                        reportConfig.reportName == "FicheAffaireEncaissementsCommissionsTriEche" ||
                        reportConfig.reportName == "FicheAffaireEncaissementsCommissionsTriRemu"
                        )
                        rd.DataDefinition.FormulaFields["AucunEnregistrement"].Text = "''";
                    break;
                case "EditionListeContrats":
                    #region EditionListeContrats
                    {
                        bool paramAffaireAvecEcheance = reportConfig.getSTIParam("paramAffaireAvecEcheance").GetBoolValue();
                        if (paramAffaireAvecEcheance)
                        {
                            rd.DataDefinition.FormulaFields["Echeance"].Text = "Avec échéance".ToSqlValue();
                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Echeance"].Text = "Sans échéance".ToSqlValue();
                        }
                    }
                    break;
                #endregion
                case "EditListeTalents":
                    string paramStatut = reportConfig.getSTIParam("paramStatut");
                    string paramAgent = reportConfig.getSTIParam("paramAgent");
                    DateTime? DateNaissancedeb = reportConfig.getSTIParam("paramDateDebut").GetDateValue();
                    DateTime? DateNaissanceFin = reportConfig.getSTIParam("paramDateFin").GetDateValue();
                    string paramSexe = reportConfig.getSTIParam("paramSexe");
                    bool bListeSimplifie = reportConfig.getSTIParam("paramlisteSimplifie").GetBoolValue();
                    string specialite = reportConfig.getSTIParam("paramSpecialite");
                    string presse = reportConfig.getSTIParam("paramPresse");
                    string compta = reportConfig.getSTIParam("paramComptable");
                    string paramTri = reportConfig.getSTIParam("paramTri");
                    string szEntete = "";
                    if (paramStatut != CST_Common.STI_TOUS)
                    {

                        szEntete = $"Filtre sur le statut talent : {paramStatut}";
                        rd.DataDefinition.FormulaFields["Effectif"].Text = $"{szEntete}".ToSqlValue();
                    }

                    if (paramAgent != CST_Common.STI_TOUS)
                    {
                        szEntete = $"Agent : '{paramAgent}'";
                        rd.DataDefinition.FormulaFields["Agent"].Text = $"{szEntete}".ToSqlValue();
                    }
                    //date de naissance
                    if (DateNaissancedeb != null)
                    {
                        if (DateNaissanceFin != null)
                            szEntete = $"Date de naissance comprise entre {DateNaissancedeb} et {DateNaissanceFin} ";
                        else
                            szEntete = $"Date de naissance postérieur au  {DateNaissancedeb}";
                    }

                    else
                    {
                        if (DateNaissanceFin != null)
                            szEntete = $"Date de naissance antérieur au {DateNaissanceFin}";
                        else
                            szEntete = "";
                    }
                    if (!string.IsNullOrEmpty(szEntete))
                        rd.DataDefinition.FormulaFields["DateNaissance"].Text = $" {szEntete}, ".ToSqlValue();
                    if (!string.IsNullOrEmpty(paramSexe))
                    {
                        szEntete = $"Filtre sur les {paramSexe}s";
                        rd.DataDefinition.FormulaFields["Sexe"].Text = $" {szEntete}, ".ToSqlValue();
                    }
                    szEntete = "Trié ";
                    if (paramTri == "TALENT")
                        szEntete += "  par nom ";
                    else if (paramTri == "AGENT")
                        szEntete += " par agent et par pseudo ";
                    else
                        szEntete += "  par date de naissance ";

                    rd.DataDefinition.FormulaFields["Tri"].Text = szEntete.ToSqlValue();
                    if (bListeSimplifie)
                        szEntete = "O";
                    else
                        szEntete = "N";
                    rd.DataDefinition.FormulaFields["Simplifie"].Text = szEntete.ToSqlValue();
                    if (!string.IsNullOrEmpty(specialite))
                    {
                        if (specialite != CST_Common.STI_SANS)
                        {
                            szEntete = $"Filtre sur {specialite}";
                            rd.DataDefinition.FormulaFields["Specialite"].Text = $" {szEntete.ToSqlValue()} , ";
                        }
                        else
                            rd.DataDefinition.FormulaFields["Specialite"].Text = "Sans spécialité, ".ToSqlValue();
                    }
                    if (!string.IsNullOrEmpty(presse))
                    {
                        if (presse != CST_Common.STI_SANS)
                        {
                            szEntete = $"Relations exterieures : {presse}";
                            rd.DataDefinition.FormulaFields["Presse"].Text = $" {szEntete} , ".ToSqlValue();
                        }
                        else
                            rd.DataDefinition.FormulaFields["Presse"].Text = "Sans Relations extérieures, ".ToSqlValue();
                    }
                    if (!string.IsNullOrEmpty(compta))
                    {
                        if (compta != CST_Common.STI_SANS)
                        {
                            szEntete = $"Comptable : {compta}";
                            rd.DataDefinition.FormulaFields["Compta"].Text = $" {szEntete} , ".ToSqlValue();
                        }
                        else
                            rd.DataDefinition.FormulaFields["Compta"].Text = "Sans comptable, ".ToSqlValue();
                    }
                    break;
                case "EditFicheTalents 001":
                case "EditFicheTalents 002":
                //NBA: le 27/06/2019 fiche 789
                case "EditFicheTalents 004":
                    #region EditFicheTalents X
                    {
                        string paramInclureNumTel = reportConfig.getSTIParam("paramInclureNumTel");
                        string paramInclureNumPortable = reportConfig.getSTIParam("paramInclureNumPortable");
                        string paramInclureNomReel = reportConfig.getSTIParam("paramInclureNomReel");
                        string paramInclureDonneeRIB = reportConfig.getSTIParam("paramInclureDonneeRIB");
                        string paramlisteSimplifie = reportConfig.getSTIParam("paramlisteSimplifie");

                        rd.DataDefinition.FormulaFields["Mail"].Text = $"{CurrentSociete.SOCI_MAIL}".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Internet"].Text = $"{CurrentSociete.SOCI_INTE}".ToSqlValue();
                        rd.DataDefinition.FormulaFields["affichetelephone"].Text = paramInclureNumTel.ToSqlValue();
                        rd.DataDefinition.FormulaFields["affichenomreel"].Text = paramInclureNomReel.ToSqlValue();
                        rd.DataDefinition.FormulaFields["afficheRIB"].Text = paramInclureDonneeRIB.ToSqlValue();
                        rd.DataDefinition.FormulaFields["afficheportable"].Text = paramInclureNumPortable.ToSqlValue();
                    }
                    break;
                #endregion
                case "EditionStatistiqueChiffre":
                    #region EDITION STATISItIQUE
                    string paramChiffreQuotidienMensuel = reportConfig.getSTIParam("paramChiffreQuotidienMensuel");
                    bool paramFacturation = reportConfig.getSTIParam("paramFacturation").GetBoolValue();
                    DateTime? paramDateDemandee = reportConfig.getSTIParam("paramDateChoisie").GetDateValue();
                    decimal paramAnnee = reportConfig.getSTIParam("paramAnnee").GetDecimalValue();
                    string NomMois = new DateTime(2018, reportConfig.getSTIParam("paramMois").GetIntValue(), 1).ToString("MMMM");
                    if (paramChiffreQuotidienMensuel.ToLower() == "quotidien")
                    {
                        string factEncaiss = (paramFacturation) ? "facturé" : "encaissé";  //(" & NomMois & ")'"
                        rd.DataDefinition.FormulaFields["Titre"].Text = $" Chiffre quotidien {factEncaiss} ( {NomMois} {paramAnnee} )".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Entete1"].Text = $" Journée du {paramDateDemandee}".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Entete2"].Text = $" Cumul du mois  {NomMois} ".ToSqlValue(); //(" & NomMois & ")'"

                    }
                    else
                    {
                        string factEncaiss = (paramFacturation) ? "facturé" : "encaissé";  //(" & NomMois & ")'"
                        rd.DataDefinition.FormulaFields["Titre"].Text = $" Chiffre mensuel {factEncaiss} ( {NomMois} {paramAnnee} )".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Entete1"].Text = $" Mois  {NomMois} ".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Entete2"].Text = $" Cumul depuis Janvier {paramAnnee}".ToSqlValue(); //(" & NomMois & ")'"
                    }
                    /* 
                If optPeriode(0).Value = True Then
                    ' quotidien
                    .WindowTitle = "Chiffre quotidien (" & STIFormatDate(txtDateDemandee.Text) & ")"
                    .Formulas(8) = "Titre = 'Chiffre quotidien " & IIf(chkFacturation.Value = vbChecked, "facturé", "encaissé") & " (" & STIFormatDate(txtDateDemandee.Text) & ")'"
                    .Formulas(10) = "Entete1 = 'Journée du " & STIFormatDate(txtDateDemandee.Text) & "'"
                    .Formulas(11) = "Entete2 = 'Cumul du mois (" & NomMois & ")'"
                Else
                    ' mensuel
                    .WindowTitle = "Chiffre mensuel (" & NomMois & ")"
                    .Formulas(8) = "Titre = 'Chiffre mensuel " & IIf(chkFacturation.Value = vbChecked, "facturé", "encaissé") & " (" & NomMois & ")'"
                    .Formulas(10) = "Entete1 = 'Mois (" & NomMois & ")'"
                    .Formulas(11) = "Entete2 = 'Cumul depuis Janvier " & txtAn.Text & "'"
                End If

                .Formulas(0) = "Societe = '" & tSociete.Libelle & "'"
                .Formulas(1) = "Adresse = '" & tSociete.Adresse1 & " " & _
                                tSociete.Adresse2 & " " & tSociete.Adresse3 & "'"
                .Formulas(2) = "CPVille = '" & tSociete.CodePostal & " " & tSociete.Ville & "'"
                .Formulas(3) = "Tel = '" & tSociete.Telephone & "'"
                .Formulas(4) = "Fax = '" & tSociete.Fax & "'"
                .Formulas(5) = "Operateur = '" & Operateur.Code & "'"
                .Formulas(6) = "DateImp = '" & Date & "'"
                .Formulas(7) = "HeureImp = '" & Hour(DateEdition) & "H" & Format(Minute(DateEdition), "00") & "'"
                .Formulas(9) = "NomAppli = '" & IIf(App.Major >= 3, STI_BANDEAU, "Gestion des Mandataires") & "'"
               */
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                    rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();

                    #endregion
                    break;
                case "EditionStatistiqueRecapitulation":
                    #region EditionStatistiqueRecapitulation
                    {
                        decimal AnneeRecapitulation = reportConfig.getSTIParam("paramAnnee").GetDecimalValue();
                        string Facturation = reportConfig.getSTIParam("paramOption");
                        bool paramEditionFormatComptable = reportConfig.getSTIParam("paramEditionFormatComptable").GetBoolValue();
                        string TousAgent = reportConfig.getSTIParam("paramAgent");
                        string CodeAgent = reportConfig.getSTIParam("paramAgentCode");
                        string paramEtatSynthese = reportConfig.getSTIParam("paramEtatSynthese");
                        bool TousAgents = (TousAgent.ToLower() == "TOUS".ToLower());
                        bool Facturations = (Facturation.ToLower() == "FACTURATIONS".ToLower());
                        if (CurrentSociete.SOCI_EXCO_COUR_DEBU.Value.Month == 1)
                            rd.DataDefinition.FormulaFields["Titre"].Text = $"Récapitulation de l'année  {AnneeRecapitulation}".ToSqlValue();
                        else
                        {
                            // SST : 04/06/2023
                            // SI le mois de début de l'exercice en cours est Janvier, afficher yyyy / yyyy + 1 dans le titre
                            // au lieu de yyyy
                            decimal AnneeSuivante = AnneeRecapitulation + 1;
                            rd.DataDefinition.FormulaFields["Titre"].Text = $"Récapitulation de l'année {AnneeRecapitulation}/{AnneeSuivante}  ".ToSqlValue();
                            //.WindowTitle = "Récapitulation de l'année " & txtAnnee.Text & lblAnneesuiv.Caption
                        }

                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                        rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                        rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                        string titre2 = (Facturations) ? "des facturations" : "des encaissements ";
                        //option sur l'agent
                        if (TousAgents)
                            rd.DataDefinition.FormulaFields["Titre2"].Text = $" Résultats {titre2} par agent (part de responsabilité)".ToSqlValue();
                        else
                            rd.DataDefinition.FormulaFields["Titre2"].Text = $"Résultats {titre2} de l'agent de code {CodeAgent} (part de responsabilité)".ToSqlValue();

                        // cumule progressif demandé ou non
                        //if(chkCumuleProgressif.Value = vbChecked)
                        //  rd.DataDefinition.FormulaFields["CumuleProgressif"].Text = $" Cumulé progressif ".ToSqlValue();
                        //else
                        rd.DataDefinition.FormulaFields["CumuleProgressif"].Text = $" Année précédente".ToSqlValue();
                        //'Mise en forme des montants
                        if (paramEditionFormatComptable)
                            rd.DataDefinition.FormulaFields["Arrondi"].Text = "2".ToSqlValue();

                        else
                            rd.DataDefinition.FormulaFields["Arrondi"].Text = "0".ToSqlValue();
                    }
                    #endregion
                    break;
                case "EditionStatistiqueRecapitulationSynthese":
                    #region EditionStatistiqueRecapitulation
                    {
                        decimal AnneeRecapitulation = reportConfig.getSTIParam("paramAnnee").GetDecimalValue();
                        string Facturation = reportConfig.getSTIParam("paramOption");
                        bool paramEditionFormatComptable = reportConfig.getSTIParam("paramEditionFormatComptable").GetBoolValue();
                        string TousAgent = reportConfig.getSTIParam("paramAgent");
                        string CodeAgent = reportConfig.getSTIParam("paramAgentCode");
                        string paramEtatSynthese = reportConfig.getSTIParam("paramEtatSynthese");
                        bool TousAgents = (TousAgent.ToLower() == "TOUS".ToLower());
                        bool Facturations = (Facturation.ToLower() == "FACTURATIONS".ToLower());
                        string subTitle = Facturations ? "CA FACTURE" : "$\"CA HT ENCAISSE";

                        if (CurrentSociete.SOCI_EXCO_COUR_DEBU.Value.Month == 1)
                            rd.DataDefinition.FormulaFields["Titre"].Text = $"{subTitle} EN {AnneeRecapitulation} PAR AGENT (Euros)".ToSqlValue();
                        else
                        {
                            // SST : 20/10/2023
                            // SI le mois de début de l'exercice en cours est Janvier, afficher yyyy / yyyy + 1 dans le titre
                            // au lieu de yyyy
                            decimal AnneeSuivante = AnneeRecapitulation + 1;
                            rd.DataDefinition.FormulaFields["Titre"].Text = $"{subTitle} {AnneeRecapitulation}/{AnneeSuivante} PAR AGENT (Euros)".ToSqlValue();
                        }

                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                        rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                        rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Annee"].Text = $"{AnneeRecapitulation}".ToSqlValue();
                        rd.DataDefinition.FormulaFields["AnneePrec"].Text = $"{AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Mois"].Text = $"{DateTime.Today.ToString("MMMM")}".ToSqlValue();
                        if (CurrentSociete.SOCI_EXCO_COUR_DEBU.ToString().Substring(0, 2) == "01")
                        {
                            if (AnneeRecapitulation == DateTime.Now.Year)
                            {
                                rd.DataDefinition.FormulaFields["LibCumulAnneeCourant"].Text = $" CUMUL {DateTime.Today.ToString("MMMM").ToUpper()} {AnneeRecapitulation.GetDecimalValue()}".ToSqlValue();
                                rd.DataDefinition.FormulaFields["LibCumulAnneePrec"].Text = $"CUMUL A FIN {DateTime.Today.ToString("MMMM").ToUpper()}  {AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();
                                rd.DataDefinition.FormulaFields["LibEcartEuro"].Text = $"ECART {AnneeRecapitulation.GetDecimalValue()}/{AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();
                            }
                            else
                            {
                                rd.DataDefinition.FormulaFields["LibCumulAnneeCourant"].Text = $" CUMUL {AnneeRecapitulation.GetDecimalValue()}".ToSqlValue();
                                rd.DataDefinition.FormulaFields["LibCumulAnneePrec"].Text = $"CUMUL   {AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();
                                rd.DataDefinition.FormulaFields["LibEcartEuro"].Text = $"ECART {AnneeRecapitulation.GetDecimalValue()}/{AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();

                            }
                        }
                        else
                        {
                            if (AnneeRecapitulation == CurrentSociete.SOCI_EXCO_COUR_DEBU.ToString().Substring(CurrentSociete.SOCI_EXCO_COUR_DEBU.ToString().Length - 4).GetDecimalValue())
                            {
                                rd.DataDefinition.FormulaFields["LibCumulAnneeCourant"].Text = $" CUMUL {DateTime.Today.ToString("MMMM").ToUpper()} {AnneeRecapitulation.GetDecimalValue() + 1}".ToSqlValue();
                                rd.DataDefinition.FormulaFields["LibCumulAnneePrec"].Text = $"CUMUL A FIN {DateTime.Today.ToString("MMMM").ToUpper()}  {AnneeRecapitulation.GetDecimalValue()}".ToSqlValue();
                                rd.DataDefinition.FormulaFields["LibEcartEuro"].Text = $"ECART".ToSqlValue();
                            }
                            else
                            {
                                rd.DataDefinition.FormulaFields["LibCumulAnneeCourant"].Text = $" CUMUL {AnneeRecapitulation.GetDecimalValue()}".ToSqlValue();
                                rd.DataDefinition.FormulaFields["LibCumulAnneePrec"].Text = $"CUMUL   {AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();
                                rd.DataDefinition.FormulaFields["LibEcartEuro"].Text = $"ECART".ToSqlValue();

                            }
                        }
                        if (paramEditionFormatComptable)
                            rd.DataDefinition.FormulaFields["Arrondi"].Text = $"2".ToSqlValue();
                        else
                            rd.DataDefinition.FormulaFields["Arrondi"].Text = $"0".ToSqlValue();

                    }
                    #endregion
                    break;
                case "EditionStatistiqueRecapitulationSyntheseMois":
                    #region EditionStatistiqueRecapitulationSyntheseMois
                    {
                        decimal AnneeRecapitulation = reportConfig.getSTIParam("paramAnnee").GetDecimalValue();
                        string Facturation = reportConfig.getSTIParam("paramOption");
                        bool paramEditionFormatComptable = reportConfig.getSTIParam("paramEditionFormatComptable").GetBoolValue();
                        string TousAgent = reportConfig.getSTIParam("paramAgent");
                        string CodeAgent = reportConfig.getSTIParam("paramAgentCode");
                        string paramEtatSynthese = reportConfig.getSTIParam("paramEtatSynthese");
                        bool TousAgents = (TousAgent.ToLower() == "TOUS".ToLower());
                        bool Facturations = (Facturation.ToLower() == "FACTURATIONS".ToLower());
                        string subTitle = Facturations ? "CA MENSUEL FACTURE" : "CA HT MENSUEL ENCAISSE";

                        if (CurrentSociete.SOCI_EXCO_COUR_DEBU.Value.Month == 1)
                            rd.DataDefinition.FormulaFields["Titre"].Text = $"{subTitle} EN {AnneeRecapitulation} (Euros)".ToSqlValue();
                        else
                        {
                            // SST : 20/10/2023
                            // SI le mois de début de l'exercice en cours est Janvier, afficher yyyy / yyyy + 1 dans le titre
                            // au lieu de yyyy
                            decimal AnneeSuivante = AnneeRecapitulation + 1;
                            rd.DataDefinition.FormulaFields["Titre"].Text = $"{subTitle} {AnneeRecapitulation}/{AnneeSuivante} (Euros)".ToSqlValue();
                        }


                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                        rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                        rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();

                        if (CurrentSociete.SOCI_EXCO_COUR_DEBU.ToString().Substring(0, 2) == "01")
                        {
                            rd.DataDefinition.FormulaFields["Annee"].Text = $"{AnneeRecapitulation}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["AnneePrec"].Text = $"{AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["LibMoisPrec"].Text = $" {AnneeRecapitulation.GetDecimalValue() - 1} /MOIS".ToSqlValue();
                            rd.DataDefinition.FormulaFields["LibCumulPrec"].Text = $"CUMUL {AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["LibDifference"].Text = $"ECART MENSUEL {AnneeRecapitulation.GetDecimalValue()}/{AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["LibDifferenceCumu"].Text = $"ECART CUMULE {AnneeRecapitulation.GetDecimalValue()}/{AnneeRecapitulation.GetDecimalValue() - 1}".ToSqlValue();

                        }
                        else
                        {
                            rd.DataDefinition.FormulaFields["Annee"].Text = $"{AnneeRecapitulation.GetDecimalValue() + 1}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["AnneePrec"].Text = $"{AnneeRecapitulation}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["LibMoisPrec"].Text = $" {AnneeRecapitulation.GetDecimalValue() - 1} /{AnneeRecapitulation.GetDecimalValue()}/MOIS".ToSqlValue();
                            rd.DataDefinition.FormulaFields["LibCumulPrec"].Text = $"CUMUL {AnneeRecapitulation.GetDecimalValue() - 1} /{AnneeRecapitulation.GetDecimalValue()}".ToSqlValue();
                            rd.DataDefinition.FormulaFields["LibDifference"].Text = "ECART MENSUEL".ToSqlValue();
                            rd.DataDefinition.FormulaFields["LibDifferenceCumu"].Text = $"ECART CUMULE".ToSqlValue();
                        }
                        rd.DataDefinition.FormulaFields["LibMoisCourant"].Text = $" {AnneeRecapitulation} / MOIS".ToSqlValue();
                        rd.DataDefinition.FormulaFields["LibCumulCourant"].Text = $"CUMUL {AnneeRecapitulation}".ToSqlValue();
                        if (paramEditionFormatComptable)
                            rd.DataDefinition.FormulaFields["Arrondi"].Text = $"2".ToSqlValue();
                        else
                            rd.DataDefinition.FormulaFields["Arrondi"].Text = $"0".ToSqlValue();
                    }
                    #endregion
                    break;
                case "EditRecapCommission":
                    #region  EditRecapCommission
                    {
                        //(CurrentSociete.SOCI_EXCO_COUR_DEBU.Value.AddDays(-1)).ToString(CST_Core.NEO_SHORT_DATE_FORMAT);

                        rd.DataDefinition.FormulaFields["DateDebExer"].Text =
                            CurrentSociete.SOCI_EXCO_COUR_DEBU.GetDateValue()
                            ?.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    }
                    break;
                #endregion
                case "BordereauRemiseChequeCompteTalent":
                    #region  EditRecapCommission
                    {
                        rd.DataDefinition.FormulaFields["LieuDate"].Text =
                            $"Paris,le {DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}".ToSqlValue();
                    }
                    break;
                #endregion
                case "EditionStatistiqueRecapitulationTalent":
                    #region EditionStatistiqueRecapitulationTalent
                    {
                        decimal AnneeRecapitulation = reportConfig.getSTIParam("paramAnnee").GetDecimalValue();
                        string Facturation = reportConfig.getSTIParam("paramOption");
                        bool paramEditionFormatComptable = reportConfig.getSTIParam("paramEditionFormatComptable").GetBoolValue();
                        string TousAgent = reportConfig.getSTIParam("paramAgent");
                        string CodeAgent = reportConfig.getSTIParam("paramAgentCode");
                        string paramEtatSynthese = reportConfig.getSTIParam("paramEtatSynthese");
                        bool TousAgents = (TousAgent.ToLower() == "TOUS".ToLower());
                        bool Facturations = (Facturation.ToLower() == "FACTURATIONS".ToLower());

                        if (CurrentSociete.SOCI_EXCO_COUR_DEBU.ToString().Substring(0, 2) == "01")
                            rd.DataDefinition.FormulaFields["Titre"].Text = $"Récapitulation de l'année  {AnneeRecapitulation}".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Annee"].Text = $"{AnneeRecapitulation}".ToSqlValue();

                        //else
                        //    rd.DataDefinition.FormulaFields["Titre"].Text = $"Récapitulation de l'année {AnneeRecapitulation} ".ToSqlValue();
                        ////.WindowTitle = "Récapitulation de l'année " & txtAnnee.Text & lblAnneesuiv.Caption


                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                        rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                        rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                        string titre2 = (Facturations) ? "des facturations" : "des encaissements ";
                        //option sur l'agent
                        if (Facturations)
                            rd.DataDefinition.FormulaFields["Titre2"].Text = $" Résultats {titre2} par agent (part de responsabilité)".ToSqlValue();
                        else
                            rd.DataDefinition.FormulaFields["Titre2"].Text = $"Résultats {titre2} de l'agent de code {CodeAgent} (part de responsabilité)".ToSqlValue();

                        // cumule progressif demandé ou non
                        //if(chkCumuleProgressif.Value = vbChecked)
                        //  rd.DataDefinition.FormulaFields["CumuleProgressif"].Text = $" Cumulé progressif ".ToSqlValue();
                        //else
                        rd.DataDefinition.FormulaFields["CumuleProgressif"].Text = $" Année précédente".ToSqlValue();
                        rd.DataDefinition.FormulaFields["Arrondi"].Text = "0".ToSqlValue();
                    }
                    #endregion
                    break;
                default:
                    /* Aucun paramètres, pas de popuop */
                    break;
            }

        }

        private string getIntervalString(string intervalDebut, string intervalFin, string entityType)
        {
            string interval = string.Empty;
            string verbeCompis = string.Empty;
            if (string.IsNullOrEmpty(intervalDebut)
                            && string.IsNullOrEmpty(intervalFin))
            {
                //Tous ou Toutes
                switch (entityType?.ToLower())
                {
                    case "contractants":
                    case "talents":
                    case "agents":
                        interval = "Tous";
                        verbeCompis = "compris";
                        break;
                    case "affaires":
                    case "dates d''échéances":
                    case "dates d''exigibilité":
                        interval = "Toutes";
                        verbeCompis = "comprises";
                        break;
                }
                interval += $" les {entityType}";
            }
            else
            {
                interval = $"Filtre sur les {entityType} {verbeCompis}";
                interval += $" entre {intervalDebut.FormatSql()}";
                interval += $" et {intervalFin.FormatSql()}";
            }
            interval = interval.ToSqlValue();
            return interval;
        }

        private void setReportParamHeader(ReportDocument rd, ReportConfig reportConfig)
        {
            ServiceSociete _serviceSociete = new ServiceSociete(CurrentUser);
            switch (reportConfig.reportName)
            {
                //AFA 18/10/2017
                //les editions qui n'ont pas l'entete contenant 
                //Societe,Adresse,Tel,Fax,Operateur,...
                case "FactureTalent":
                case "Facture":
                case "Facture001":
                case "Facture002":
                //NBA: le 27/06/2019 fiche 789
                case "Facture004":
                    break;
                case "AvisEnvoiCNE":
                case "AvisEnvoiCNE001":
                case "AvisEnvoiCNE002":
                //NBA: le 27/06/2019 fiche 789
                case "AvisEnvoiCNE004":
                case "AvisEnvoiREV":
                case "AvisEnvoiVDC":
                case "AvisEnvoiVDC001":
                case "AvisEnvoiVDC002":
                //NBA: le 27/06/2019 fiche 789
                case "AvisEnvoiVDC004":
                case "AvisEnvoiEDT":
                case "AvisEnvoiEDT001":
                case "AvisEnvoiEDT002":
                //NBA: le 27/06/2019 fiche 789
                case "AvisEnvoiEDT004":
                    rd.DataDefinition.FormulaFields["LieuDate"].Text = ("Paris, le " + DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)).ToSqlValue();
                    break;
                case "LettreRelanceContractant001":
                case "LettreRelanceContractant002":
                //NBA: le 27/06/2019 fiche 789
                case "LettreRelanceContractant004":
                case "LettreRelanceContractant":
                    #region LettreRelanceContractantX
                    {
                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Signataire"].Text = $"{CurrentUser.UserFirstName} {CurrentUser.UserLastName}".ToSqlValue();

                    }
                    #endregion
                    break;
                case "EditListeMandatsRenouveler":
                    #region EditListeMandatsRenouveler
                    {
                        rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    }
                    break;
                #endregion
                case "EditListeMandatsEnAttenteARelancer":
                    #region EditListeMandatsEnAttenteARelancer
                    {
                        DateTime? DateEdition = reportConfig.getSTIParam("DateEdition").GetDateValue();
                        string title = $"Liste des mandats en attente à relancer au {DateEdition?.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}";
                        title += $" à {DateEdition?.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS)}";
                        rd.DataDefinition.FormulaFields["Titre"].Text = title.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    }
                    break;
                #endregion
                case "EditionListeTalentsSansAffaire":
                    #region EditionListeTalentsSansAffaire
                    {
                        int NbrAnne = reportConfig.getSTIParam("NbrAnne").GetIntValue();
                        string title = $"Liste des talents qui n'ont pas d'affaires depuis plus de {NbrAnne} an(s)";
                        rd.DataDefinition.FormulaFields["Titre"].Text = title.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    }
                    break;
                #endregion
                case "ListeDesTalentsAvecCvNonDemande":
                    #region ListeDesTalentsAvecCvNonDemande
                    {
                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        string title = "Liste des talents dont les transferts CV n'ont pas été demandés";
                        rd.DataDefinition.FormulaFields["Titre"].Text = title.FormatSql().ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    }
                    break;
                #endregion
                case "EditionLog":
                    #region EditionLog
                    {
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    }
                    break;
                #endregion
                case "ListePlanning":
                    #region ListePlanning
                    {
                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                        rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    }
                    break;
                #endregion
                case "EditionDeclarationMensuelle":
                case "EditionRecapitulationParCategoriesProfessionnelles":
                    #region EditionDeclarationMensuelle et EditionRecapitulationParCategoriesProfessionnelles
                    {
                        rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                        rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                        rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                        rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                        rd.DataDefinition.FormulaFields["DateEdition"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                        rd.DataDefinition.FormulaFields["HeureEdition"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    }
                    break;
                #endregion
                case "FicheAffaireEcheanceCommissionsGrpTypeEche":
                case "FicheAffaireEcheanceCommissionsGrpRemu":
                case "FicheAffaireEncaissementsCommissionsTriEche":
                case "FicheAffaireEncaissementsCommissionsTriRemu":
                case "FicheAffaireEcheanceTalentTriTypeEche":
                case "FicheAffaireEcheanceTalentTriRemu":
                case "FicheAffaireEncaissementsTalentTriEche":
                case "FicheAffaireEncaissementsTalentTriRemu":
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    break;
                case "EditionListeComptes":
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    break;
                case "ResumeTalent":
                    rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                    rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomTalent"].Text = "TEST ";
                    rd.DataDefinition.FormulaFields["NbreEnreg"].Text = "27 ".ToSqlValue();
                    break;
                case "EditionStatistiquePortefeuille":
                    string NomMois = new DateTime(2018, reportConfig.getSTIParam("paramMois").GetIntValue(), 1).ToString("MMMM");

                    string annee = reportConfig.getSTIParam("paramAnnee");
                    rd.DataDefinition.FormulaFields["Titre"].Text = "" + (reportConfig.reportKendoTitle + " ( " + NomMois + " " + annee + ")").ToSqlValue();
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                    rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    string ToutesSocietes = reportConfig.getSTIParam("paramSociete");
                    string paramSocieteCode = reportConfig.getSTIParam("paramSocieteCode");
                    if (string.IsNullOrEmpty(paramSocieteCode))
                    {
                        rd.DataDefinition.FormulaFields["Global"].Text = "Global".ToSqlValue();
                    }
                    else
                    {
                        rd.DataDefinition.FormulaFields["Global"].Text = _serviceSociete.GetSociete(paramSocieteCode).SOCI_LIBE.ToSqlValue();
                    }
                    bool chkSansAffairesTerminees = reportConfig.getSTIParam("paramAffaireCheck").GetBoolValue();
                    bool chkSansEcheancesAbandonnees = reportConfig.getSTIParam("paramAffaireCheck").GetBoolValue();

                    //' options choisies (sans les affaires terminées et/ou sans les échéances abandonnées)
                    string szOption = "";
                    if (chkSansAffairesTerminees)
                    {
                        szOption = "Sans les affaires terminées";
                        if (chkSansEcheancesAbandonnees)
                            szOption += " et sans les échéances abandonnées";
                    }
                    else
                    {
                        if (chkSansEcheancesAbandonnees)
                            szOption += " Sans les échéances abandonnées";
                    }
                    rd.DataDefinition.FormulaFields["Titre2"].Text = szOption.ToSqlValue();
                    break;
                case "RecapitulationRevenu":
                    DateTime? dateDebut = reportConfig.getSTIParam("paramDateDebut").GetDateValue();
                    DateTime? dateFin = reportConfig.getSTIParam("paramDateFin").GetDateValue();
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                    rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Titre"].Text = $"{reportConfig.reportKendoTitle} du {dateDebut.ToShortDate()} au {dateFin.ToShortDate()}".ToSqlValue();
                    string optAffaire = reportConfig.getSTIParam("paramRecapParAffaireEncaissement");
                    bool chkTriMajeurComptable = reportConfig.getSTIParam("paramTriMajeurComptable").GetBoolValue();
                    bool chkTriMajeurAgent = reportConfig.getSTIParam("paramTriMajeurAgent").GetBoolValue();
                    string cboCompt = reportConfig.getSTIParam("paramComptable");
                    string cboAgent = reportConfig.getSTIParam("paramAgent");

                    if (optAffaire == "RecapParAffaire")
                        rd.DataDefinition.FormulaFields["DetailEcheance"].Text = "N".ToSqlValue();
                    else
                        rd.DataDefinition.FormulaFields["DetailEcheance"].Text = "O".ToSqlValue();
                    if (chkTriMajeurComptable)
                    {
                        if (string.IsNullOrEmpty(cboCompt))
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur par comptable du talent".ToSqlValue();
                        else
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = $"Filtre sur le comptable '{cboCompt}' ".ToSqlValue();
                    }
                    else if (chkTriMajeurAgent)
                    {
                        if (string.IsNullOrEmpty(cboAgent))
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = "Tri majeur par agent du talent".ToSqlValue();
                        else
                            rd.DataDefinition.FormulaFields["TriMajeur"].Text = $"Filtre sur l'agent du talent '{cboAgent}'".ToSqlValue();
                    }
                    break;
                case "BordereauRemiseChequeCompteTalent":
                    break;
                case "EditionStatistiqueRecapitulationTalent":
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                    rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();

                    break;


                case "EditListeEcriture":
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                    rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    break;

                case "EditionAffaireNonValide":
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    break;
                default:
                    rd.DataDefinition.FormulaFields["Titre"].Text = reportConfig.reportKendoTitle.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Societe"].Text = CurrentSociete.SOCI_LIBE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Adresse"].Text = CurrentSociete.SOCI_ADRE_LIG1.ToSqlValue();
                    rd.DataDefinition.FormulaFields["CPVille"].Text = (CurrentSociete.SOCI_ADRE_CP + " " + CurrentSociete.SOCI_ADRE_VILL).ToSqlValue();
                    rd.DataDefinition.FormulaFields["Tel"].Text = CurrentSociete.SOCI_ADRE_TELE.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Fax"].Text = CurrentSociete.SOCI_ADRE_FAX.ToSqlValue();
                    rd.DataDefinition.FormulaFields["Operateur"].Text = CurrentUser.UserLogin.ToSqlValue();
                    rd.DataDefinition.FormulaFields["DateImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT).ToSqlValue();
                    rd.DataDefinition.FormulaFields["HeureImp"].Text = DateTime.Now.ToString(CST_Core.NEO_SQL_DATE_FORMAT_HH_MM_SS).ToSqlValue();
                    rd.DataDefinition.FormulaFields["NomAppli"].Text = CST_Editions.STI_BANDEAU.ToSqlValue();
                    string dateDebutExercice = CurrentSociete.SOCI_EXCO_COUR_DEBU.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT);
                    string dateFinExercice = CurrentSociete.SOCI_EXCO_COUR_FIN.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT);
                    string dateDebutExercicePrec = CurrentSociete.SOCI_EXCO_PREC_DEBU.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT);
                    string dateFinExercicePrec = CurrentSociete.SOCI_EXCO_PREC_DEBU.Value.AddYears(1).AddDays(-1).ToString(CST_Core.NEO_SHORT_DATE_FORMAT);

                    if (reportConfig.reportName == "EditRecapCommission")
                    {
                        rd.DataDefinition.FormulaFields["Titre"].Text = $"{reportConfig.reportKendoTitle} {DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}".ToSqlValue();
                    }
                    else if (reportConfig.reportName == "EditRecapFactureNonSoldees")
                    {
                        //SST : 20/12/2023
                        // J’ai des petites corrections de date sur les états statistiques en PJ tirés de la GDM WEB:
                        switch (reportConfig.reportAppCode)
                        {
                            case "ED_REC_2":
                                rd.DataDefinition.FormulaFields["Titre"].Text =
                                $"Liste des factures clients au {dateFinExercicePrec} non réglées au {DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}"
                                .ToSqlValue();
                                break;
                            case "ED_REC_4":
                                rd.DataDefinition.FormulaFields["Titre"].Text =
                                $"Liste des factures clients depuis le {dateDebutExercice} non réglées au {DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}"
                                .ToSqlValue();
                                break;
                        }


                    }
                    else if (reportConfig.reportName == "EditRecapFactureNonSoldeesParAgent")
                    {
                        //SST : 20/12/2023
                        // J’ai des petites corrections de date sur les états statistiques en PJ tirés de la GDM WEB:
                        switch (reportConfig.reportAppCode)
                        {
                            case "ED_REC_3":
                                rd.DataDefinition.FormulaFields["Titre"].Text =
                                $"Liste des factures clients au {dateFinExercicePrec} non réglées au {DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)} par agent"
                                .ToSqlValue();
                                break;
                            case "ED_REC_5":
                                rd.DataDefinition.FormulaFields["Titre"].Text =
                                $"Liste des factures clients depuis le {dateDebutExercice} non réglées au {DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)} par agent"
                                .ToSqlValue();
                                break;
                        }


                    }
                    break;
            }
        }
    }
}