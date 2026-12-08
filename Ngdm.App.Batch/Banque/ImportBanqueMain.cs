using log4net;
using Ngdm.App.Batch.Common;
using Ngdm.App.Business.Comptabilite;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Batch.Banque
{
    public class ImportBanqueMain : BatchBase, IBatch
    {
        // Dossier de dépôt des extraits bancaires tous les jours
        private string ComptaFolderExportBanqueInPut = null;

        // Dossier de dépôt des extraits bancaires correctement importés
        private string ComptaFolderExportBanqueOutPut = null;

        // Code enregistrement dans les fichiers CFONB de l'opération Mouvement
        // On récupère toujoyers que le deuxième enregistrement  : 
        // C'est ce qu'on trouve dans le fichier CFONB colonne 1 sur 2 caractères : Enregistrement 2 "mouvement" 
        private string CST_CodeEnregistrementMvt = null;

        // Code opération interbancaire pur l'opération de virement
        // C'est ce qu'on trouve dans le fichier CFONB colonne 33 sur 2 caractères
        private string CST_CodeOperationVirement = null;

        // Type de mouvement de fond à créer
        private string CST_MvtFondTymoCode = null;

        // Compte général lors de la création d'un mouvement de fond
        private string CST_MvtFondCompteGene = null;

        // Code Journal à renseigne lors de création d'un mouvement de fond
        private string CST_MvtFondJournal = null;

        private ServiceMvtFond _serviceMvtFond = null;
        private ServiceOperateur _serviceOperateur = null;

        private string _societeCode = null;

        public ImportBanqueMain(string sociCode) : base(sociCode, "ImportBanque")
        {
            _societeCode = sociCode;
            _serviceOperateur = new ServiceOperateur(BatchUser);
            _serviceMvtFond = new ServiceMvtFond(BatchUser);
            // Charger les données de paramétrage
            loadConfig();
        }

        protected override string MailingList
        {
            get
            {
                return ConfigurationManager.AppSettings["GroupMail_ImportBanque"];
            }
        }

        private void loadConfig()
        {
            ComptaFolderExportBanqueInPut = ConfigurationManager.AppSettings["ComptaFolderExportBanqueInPut"];
            ComptaFolderExportBanqueOutPut = ConfigurationManager.AppSettings["ComptaFolderExportBanqueOutPut"];
            CST_CodeEnregistrementMvt = ConfigurationManager.AppSettings["CodeEnregistrementMvt"];
            CST_CodeOperationVirement = ConfigurationManager.AppSettings["CodeOperationVirement"];
            CST_MvtFondTymoCode = ConfigurationManager.AppSettings["MvtFondTymoCode"];
            CST_MvtFondCompteGene = ConfigurationManager.AppSettings["MvtFondCompteGene"];
            CST_MvtFondJournal = ConfigurationManager.AppSettings["MvtFondJournal"];
        }
        public void Process(DateTime execDate)
        {
            List<VMMvt_fond> listMvtFond = new List<VMMvt_fond>();

            LoggerTech.Info("************************************************************************");

            if (!Directory.Exists(ComptaFolderExportBanqueInPut))
            {
                Directory.CreateDirectory(ComptaFolderExportBanqueInPut);
            }

            string extraitFileName = $"extrait_{execDate.ToString("yyyyMMdd")}.txt";
            string extraitBackupFileName = $"extrait_{execDate.ToString("yyyyMMddHHmmss")}.txt";
            string extraitFilePath = Path.Combine(ComptaFolderExportBanqueInPut, extraitFileName);
            LoggerTech.InfoFormat("Starting ImportBanque Process (execDate : {0}, sociCode : {1}, fileName :\"{2}\"", execDate.ToShortDateString(), BatchUser.UserSocieteLoginCode, extraitFileName);
            if (File.Exists(extraitFilePath) == false)
            {
                LoggerTech.Error($"Extrait bancaire {extraitFilePath} inexistant ou endommagé. Contacter l'dministrateur de l'applciation et votre banque.");
                return;
            }
            List<string> operations = null;
            List<string> allRows = null;
            try
            {

                // Liste de toutes les opérations
                allRows = File.ReadLines(extraitFilePath).ToList();
                var query = from op in allRows where op.StartsWith(CST_CodeEnregistrementMvt) select op;
                operations = query.ToList();
                // Filter que les opérations de virement : Code "05" colonne 33

                query = from op in operations where $"{CST_CodeOperationVirement};".IndexOf(op.Substring(31, 3)) >= 0 select op;
                operations = query.ToList();
                if (operations?.Count == 0)
                {
                    LoggerTech.Error($"Extrait \"{extraitFileName}\" : Aucune opération de virement identifiée.");
                    return;
                }

                using (EFDbContext _context = new EFDbContext())
                {
                    using (DbContextTransaction dbContextTransaction = _context.Database.BeginTransaction())
                    {
                        try
                        {
                            // Initialiser le stringBuilder
                            StringBuilder sbSql = new StringBuilder();
                            // Initialiser le # de ligne
                            int idxDataRow = 1;

                            LoggerTech.Info("Préparing Sql Insert order ... ");

                            foreach (string dataRow in operations)
                            {
                                int idxRaw = allRows.IndexOf(dataRow);
                                // extraire l'entête de compte bancaire tel qu'il apparaît
                                // dans l'extrait
                                string headerMain = getColumnData(extraitFileName, idxDataRow, dataRow, "HEADER_OPERATION");

                                string dataRowAmount = allRows.ToList().Skip(idxRaw).FirstOrDefault(op => op.Contains("MMOEUR"));
                                // extraire l'entête de compte bancaire de la ligne MMOEUR
                                string headerMoeur = getColumnData(extraitFileName, idxDataRow, dataRowAmount, "HEADER_OPERATION");

                                // Si les entêtes sont associées, on prend getDataRowMMOEURAmount
                                decimal amountValue = 0;
                                if (headerMain == headerMoeur)
                                {
                                    amountValue = getDataRowMMOEURAmount(dataRow, dataRowAmount);

                                }
                                else // sinon on prend le prix de la ligne principle
                                {
                                    amountValue = getDataRowAmount(extraitFileName, idxDataRow, dataRow);
                                }

                                string sqlStatement = getSqlInsertMvtFond(execDate, _context, extraitFileName
                                    , idxDataRow, dataRow, amountValue);
                                // Ajouter au string Builder
                                sbSql.AppendLine(sqlStatement);
                                // Opération suivante
                                idxDataRow++;
                            }

                            //  Ordre Sql final
                            string sqlInsertAll = sbSql.ToString();
                            LoggerTech.Info("Préparing Execute Sql Insert order ... ");

                            // Exécuter le Sql d'import des MvtFond
                            _context.Database.ExecuteSqlCommand(sqlInsertAll);

                            // Validation de la transaction
                            dbContextTransaction.Commit();

                            LoggerTech.Info("Execute Sql Insert order successfull.");
                        }
                        catch (System.Exception ex)
                        {
                            LoggerTech.Error("Error ImportBanqueMain :  ", ex);
                            dbContextTransaction.Rollback();
                            return;
                        }
                        // Déplacer le fichier source vers le dossier "Traité"
                        string backupFile = Path.Combine(ComptaFolderExportBanqueOutPut, extraitBackupFileName);
                        File.Move(extraitFilePath, backupFile);
                        LoggerTech.InfoFormat("Fichier d'opérations \"{0}\" correctement déplacé vers {0}", extraitFilePath, ComptaFolderExportBanqueOutPut);

                        // Récupérer le Nbr Total d'op.
                        int countOperations = operations.Count;

                        // Log de fin de traitement
                        LoggerTech.InfoFormat("ImportBanque Successfull (execDate : {0}, sociCode : {1}, nombre d'opérations importées : {2})", execDate.ToShortDateString(), BatchUser.UserSocieteLoginCode, countOperations);

                        // Notification par messagerie
                        string mailingList = _serviceOperateur.GetMailingOperateurGroup(MailingList);
                        string bodyMail = getSummaryEmailBody(execDate, countOperations);
                        string subject = $"GDM - Intégration opérations bancaires OBCD du {execDate.ToShortDateString()}";
                        if (string.IsNullOrEmpty(mailingList))
                        {
                            LoggerTech.Info($"Aucune adresse email n'est configurée dans le groupe {MailingList}. La notification par messagerie est donc impossible.");
                        }
                        else
                        {
                            LoggerTech.InfoFormat("Sending result notification mail  to {0}", mailingList);
                            SmtpTools.SendMail(mailingList, bodyMail, subject);
                            LoggerTech.InfoFormat("Result notification mail  succfully sent to {0}", mailingList);
                        }

                        LoggerTech.InfoFormat("ImportBanque Process Sucess (execDate : {0}, sociCode : {1})", execDate.ToShortDateString(), BatchUser.UserSocieteLoginCode);
                    }
                }
            }
            catch (System.Exception ex)
            {
                LoggerTech.Error("Error ImportBanqueMain :  ", ex);
                return;
            }

        }
        private decimal getDataRowAmount(string extraitFileName, int idxDataRow, string dataRow)
        {
            string montantExtrait = getColumnData(extraitFileName, idxDataRow, dataRow, "MVTF_MONT");
            // 18/05/2018   --> parseFormatObc mail NBA
            montantExtrait = parseFormatObc(montantExtrait);
            //int nbDecimal = 1;
            int nbDecimal = 2;
            decimal montant = (montantExtrait.GetDecimalValue() / Math.Pow(10, nbDecimal).GetDecimalValue());
            return montant;
        }

        private string parseFormatObc(string amount)
        {
            string returnValue = amount;
            /*
               18/05/2018 
                Bonjour Noèmie,
                suite a des analyses approfondi du tous les cas du problème  du 2eme décimale, 
                j'ai enfin trouvé la cause et on va remédier ça au plus vite mais ça n'a pas été 
                évident de trouver. En fait dans le fichier CFONB la 2em décimale est représenté 
                avec une lettre exemple 93.02 est représenté 930B et  128.44 est représenté 1284D 
                (voir image ci joint) donc le 1 =>A, 2=B.....9=>I et le 0 est représente par une {
                je reviens vers vous dés que c'est livré
             */
            returnValue = returnValue.Replace("{", "0");
            returnValue = returnValue.Replace("A", "1");
            returnValue = returnValue.Replace("B", "2");
            returnValue = returnValue.Replace("C", "3");
            returnValue = returnValue.Replace("D", "4");
            returnValue = returnValue.Replace("E", "5");
            returnValue = returnValue.Replace("F", "6");
            returnValue = returnValue.Replace("G", "7");
            returnValue = returnValue.Replace("H", "8");
            returnValue = returnValue.Replace("I", "9");
            return returnValue;
        }


        private decimal getDataRowMMOEURAmount(string dataRow, string childRowAmount)
        {
            string amoutPart = childRowAmount.Split(new string[] { "MMOEUR" }, StringSplitOptions.RemoveEmptyEntries)[1];
            string amountNbDecimal = amoutPart.Substring(0, 1);
            string amountValue = amoutPart.Substring(1, 14);
            int nbDecimal = 0;
            if (Int32.TryParse(amountNbDecimal, out nbDecimal) == false)
            {
                nbDecimal = 2; // par défaut d,eux décimales
            }
            decimal montant = (amountValue.GetDecimalValue() / Math.Pow(10, nbDecimal).GetDecimalValue());
            return montant;
        }
        private string getSummaryEmailBody(DateTime execDate, int countOperations)
        {
            string htmlMail = $"<html><head></head><body><br>";
            htmlMail += "Bonjour,<BR>";
            htmlMail += $"{countOperations} opérations de virements bancaires OBC ont été correctement importées sous forme de mouvements de fonds dans la base GDM.<br> ";
            htmlMail += $"</body></html>";
            htmlMail += "<P>Cordialement,<br><br> Artmedia HelpDesk";

            return htmlMail;
        }

        /// <summary>
        /// récup^ère la donnéesà partir de la chapine en enteée 
        /// à la posrion indiquér et avec la lingeur en entreée
        /// </summary>
        /// <param name="dataRowExtrait"></param>
        /// <param name=""></param>
        /// <returns></returns>
        private string getColumnData(string extraitFileName, int idxDataRow, string dataRow, string dataField)
        {

            if (string.IsNullOrEmpty(dataRow))
            {
                LoggerTech.Error($"Extrait \"{extraitFileName}\" : Ligne {idxDataRow} vide");
                return "";
            }

            int start = 0;
            int length = 0;

            switch (dataField)
            {
                case "NUMERO_COMPTE":
                    start = 22; // Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    length = 11;// Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    break;

                case "HEADER_OPERATION":
                    start = 3; // Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    length = 40;// Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    break;

                case "MVTF_LIBELLE_IMPORT":
                    start = 49; // Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    length = 31;// Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    break;
                case "MVTF_MONT":
                    start = 91;// Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    //length = 13; // 13  au lieu de 14 dans  "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    // 18/05/2018   --> parseFormatObc mail NBA
                    length = 14;
                    // car 14 car nous donnent 0000000001122H au lieu de 0000000001122
                    break;
                // Date de comptabilisation de l'opération (JJMMAA) 
                case "MVTF_DATE_OPER":
                    start = 35;// Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    length = 6; // 13  au lieu de 14 dans  "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    // car 14 car nous donnent 0000000001122H au lieu de 0000000001122
                    break;

                    //case "NB_DECIMAL":
                    //    start = 20;// Cf : "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    //    length = 1; // 13  au lieu de 14 dans  "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
                    //    // car 14 car nous donnent 0000000001122H au lieu de 0000000001122
                    //    break;
            }

            // On applique -1 car dans la doc "Releve_de_Compte_sur_support_informatique_2004_07.pdf"
            // bien sûr les index des data sont base 1 
            // et le traitement des chaînes de caractères en C# sont toujours en base 0.
            start--;

            if (dataRow.Length <= start)
            {
                LoggerTech.Error($"Extrait \"{extraitFileName}\" : Ligne {idxDataRow} index de début {start} supérieur à la longueur de ligne {dataRow.Length}");
                return "";
            }
            if (dataRow.Length <= start + length)
            {
                LoggerTech.Error($"Extrait \"{extraitFileName}\" : Ligne {idxDataRow} index de fin {start + length} supérieur à la longueur de ligne {dataRow.Length}");
                return "";
            }

            return dataRow.Substring(start, length);
        }

        private string getSqlInsertMvtFond(DateTime execDate, EFDbContext context, string file,
            int idxDataRow, string dataRow, decimal amountValue)
        {
            decimal newId = ServiceIdentification.IdentifiantMvtf(context, _societeCode,
                                                        Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT)),
                                                        Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_MONTH_DATE_FORMAT)),
                                                        CST_MvtFondTymoCode);
            ///string montantExtrait = getColumnData(file, idxDataRow, dataRow, "MVTF_MONT");
            // SST : 15/03/2018
            // On va chercher le monatnt dans le champs memeo Eur
            string montant = amountValue.ToSqlDecimalFormat("#.#0");
            string libelleFull = getColumnData(file, idxDataRow, dataRow, "MVTF_LIBELLE_IMPORT").FormatSql();

            // Date de comptabilisation de l'opération (JJMMAA) 
            DateTime? dtValeur = getColumnData(file, idxDataRow, dataRow, "MVTF_DATE_OPER").ParseShortDateValue();

            // Pour le libellé de l’opération(Colonen B  de l’Excel)
            // Prévoir un nouveau champs TextArea  MVTF_LIBELLE_IMPORT varchar(1000) et l’afficher en bas de l’écran
            // pas toucher lors de l’import aux champs NVTF_LIB1 et MVTF_LIB2.
            // vont être saisis manuellement par les opérateurs.

            StringBuilder sbSql = new StringBuilder("");
            sbSql.AppendLine("  INSERT INTO [dbo].[Mvt_fond] ");
            sbSql.AppendLine(" ([MVTF_EN_ATTENTE]        ");
            sbSql.AppendLine(" ,[MVTF_IMPORTED]          ");
            sbSql.AppendLine(" ,[SOCI_CODE]              ");
            sbSql.AppendLine(" ,[MVTF_NUME_OPER]         ");
            sbSql.AppendLine(" ,[JNAL_CODE]              ");
            sbSql.AppendLine(" ,[TYMO_CODE]              ");
            sbSql.AppendLine(" ,[COUT_GENE]              ");
            sbSql.AppendLine(" ,[COMP_CODE]              ");
            sbSql.AppendLine(" ,[MVTF_DATE_OPER]         ");
            sbSql.AppendLine(" ,[MVTF_LIBELLE_IMPORT]     ");
            sbSql.AppendLine(" ,[MVTF_LIBE_OPE1]         ");
            sbSql.AppendLine(" ,[MVTF_LIBE_OPE2]         ");
            sbSql.AppendLine(" ,[MVTF_SENS]              ");
            sbSql.AppendLine(" ,[MVTF_MONT]              ");
            sbSql.AppendLine(" ,[MVTF_SOLD]              ");
            sbSql.AppendLine(" ,[MVTF_NATU]              ");
            sbSql.AppendLine(" ,[MVTF_NUME_PIEC]         ");
            sbSql.AppendLine(" ,[MVTF_COMP_BANQ]         ");
            sbSql.AppendLine(" ,[MVTF_NOM_BANQ]          ");
            sbSql.AppendLine(" ,[MVTF_VILL_BANQ]         ");
            sbSql.AppendLine(" ,[MVTF_PLAC_BANQ]         ");
            sbSql.AppendLine(" ,[MVTF_REFE_TIRE]         ");
            sbSql.AppendLine(" ,[MVTF_NUME_CHQ]          ");
            sbSql.AppendLine(" ,[MVTF_DATE_CHQ]          ");
            sbSql.AppendLine(" ,[MVTF_CHA]               ");
            sbSql.AppendLine(" ,[MVTF_ODA]               ");
            sbSql.AppendLine(" ,[MVTF_AUXI]              ");
            sbSql.AppendLine(" ,[MVTF_ETAT_CPTA]         ");
            sbSql.AppendLine(" ,[MVTF_ETAT_CPTA_DATE]    ");
            sbSql.AppendLine(" ,[MVTF_REMI_CHQ]          ");
            sbSql.AppendLine(" ,[MVTF_ETAT_REMI]         ");
            sbSql.AppendLine(" ,[MVTF_ETAT_REMI_DATE]    ");
            sbSql.AppendLine(" ,[MVTF_NUME_BORD]         ");
            sbSql.AppendLine(" ,[MVTF_ETAT_REVE]         ");
            sbSql.AppendLine(" ,[MVTF_ETAT_REVE_DATE]    ");
            sbSql.AppendLine(" ,[MVTF_ETAT_IMPR]         ");
            sbSql.AppendLine(" ,[MVTF_ETAT_IMPR_DATE]    ");
            sbSql.AppendLine(" ,[MVTF_NUME_ECRI]         ");
            sbSql.AppendLine(" ,[MVTF_REV_SENS]          ");
            sbSql.AppendLine(" ,[MVTF_REV_COUT_GENE]     ");
            sbSql.AppendLine(" ,[MVTF_REV_COMM]          ");
            sbSql.AppendLine(" ,[MVTF_REV_AUXI]          ");
            sbSql.AppendLine(" ,[MVTF_REV_MODE_REGL]     ");
            sbSql.AppendLine(" ,[MVTF_REV_NUME_CHQ]      ");
            sbSql.AppendLine(" ,[MVTF_REV_NOM_BANQ]      ");
            sbSql.AppendLine(" ,[MVTF_REV_RIB]           ");
            sbSql.AppendLine(" ,[MVTF_REV_VIRT]          ");
            sbSql.AppendLine(" ,[MVTF_REV_SIG1]          ");
            sbSql.AppendLine(" ,[MVTF_REV_SIG2]          ");
            sbSql.AppendLine(" ,[MVTF_REV_DATE_VALE]     ");
            sbSql.AppendLine(" ,[MVTF_OPER_CODE]         ");
            sbSql.AppendLine(" ,[MVTF_DATE_CREA]         ");
            sbSql.AppendLine(" ,[MVTF_DATE_MODI]         ");
            sbSql.AppendLine(" ,[MVTF_REV_IBAN]          ");
            sbSql.AppendLine(" ,[MVTF_REV_BIC])          ");
            sbSql.AppendLine("      VALUES   ");
            sbSql.AppendLine("   ( ");
            sbSql.AppendLine($"    1 "); //    ,<MVTF_EN_ATTENTE, bit),>
            sbSql.AppendLine($"    ,1 "); //    ,<MVTF_IMPORTED, bit),>
            sbSql.AppendLine($"    ,'{BatchUser.UserSocieteLoginCode}'   "); //    ,<SOCI_CODE, varchar(3),>
            sbSql.AppendLine($"    ,{newId}                             "); //    ,<MVTF_NUME_OPER, numeric(18,0),>
            sbSql.AppendLine($"    ,'{CST_MvtFondJournal}'                "); //    ,<JNAL_CODE, varchar(3),>
            sbSql.AppendLine($"    ,'{CST_MvtFondTymoCode}'               "); //    ,<TYMO_CODE, varchar(3),>
            sbSql.AppendLine($"    ,'{CST_MvtFondCompteGene}'             "); //    ,<COUT_GENE, varchar(11),>
            sbSql.AppendLine($"    ,NULL                                "); //    ,<COMP_CODE, varchar(3),> --> Comptable
            sbSql.AppendLine($"    ,'{execDate.ToSqlDate()}'           "); //    ,< MVTF_DATE_OPER, datetime,>     
            sbSql.AppendLine($"    ,'{libelleFull}' "); /*    ,< MVTF_LIBELLE_IMPORT, varchar(1000),>   */
            sbSql.AppendLine($"    ,''                                    "); //    ,< MVTF_LIBE_OPE1, varchar(30),>  
            sbSql.AppendLine($"    ,''                                    "); //    ,< MVTF_LIBE_OPE2, varchar(30),>  
            sbSql.AppendLine($"    ,'{CST_Common.STI_DEBIT}'             "); //    ,< MVTF_SENS, varchar(1),>        
            sbSql.AppendLine($"    ,{montant}                          "); //     ,< MVTF_MONT, numeric(18, 2),>    
            sbSql.AppendLine($"    ,{montant}                           "); //    ,< MVTF_SOLD, numeric(15, 2),>    
            sbSql.AppendLine($"    ,'{CST_Mouvements.STI_NATURE_ENC}'           "); //    ,< MVTF_NATU, varchar(1),>    // normale    
            sbSql.AppendLine($"    , NULL                                   "); //    ,< MVTF_NUME_PIEC, varchar(10),>   // tjrs nul dans tous les enreg de la base
            sbSql.AppendLine($"    , NULL     "); //    ,< MVTF_COMP_BANQ, varchar(30),>    // tjrs nul dans tous les enreg de la base
            sbSql.AppendLine($"    ,'XX'     "); //    ,< MVTF_NOM_BANQ, varchar(30),>   
            sbSql.AppendLine($"    ,'XX'     "); //    ,< MVTF_VILL_BANQ, varchar(30),>  
            sbSql.AppendLine($"    ,'X'     "); //    ,< MVTF_PLAC_BANQ, varchar(1),>   
            sbSql.AppendLine($"    ,''     "); //    ,< MVTF_REFE_TIRE, varchar(30),>  
            sbSql.AppendLine($"    ,'{dtValeur.ToSqlDate("ddMMyyyy")}' "); //    ,< MVTF_NUME_CHQ, varchar(10),>   
            sbSql.AppendLine($"    , NULL         "); //    ,< MVTF_DATE_CHQ, datetime,>      
            sbSql.AppendLine($"    , NULL         "); //    ,< MVTF_CHA, numeric(18, 0),>     
            sbSql.AppendLine($"    , NULL        "); //    ,< MVTF_ODA, numeric(18, 0),>     
            sbSql.AppendLine($"    , NULL          "); //    ,< MVTF_AUXI, varchar(11),>       
            sbSql.AppendLine($"    , 'N'          "); //    ,< MVTF_ETAT_CPTA, varchar(1),>   
            sbSql.AppendLine($"    , NULL   "); //    ,< MVTF_ETAT_CPTA_DATE, datetime,>
            sbSql.AppendLine($"    , 'O'   "); //    ,< MVTF_REMI_CHQ, varchar(1),>     // sur VIR par défaut non remettable cochée
            sbSql.AppendLine($"    , 'N'  "); //    ,< MVTF_ETAT_REMI, varchar(1),>   
            sbSql.AppendLine($"    , NULL  "); //    ,< MVTF_ETAT_REMI_DATE, datetime,>
            sbSql.AppendLine($"    , NULL  "); //    ,< MVTF_NUME_BORD, numeric(18, 0),
            sbSql.AppendLine($"    , 'N'      "); //    ,< MVTF_ETAT_REVE, varchar(1),>   
            sbSql.AppendLine($"    , NULL   "); //    ,< MVTF_ETAT_REVE_DATE, datetime,>
            sbSql.AppendLine($"    , 'N'       "); //    ,< MVTF_ETAT_IMPR, varchar(1),>   
            sbSql.AppendLine($"    , NULL  "); //    ,< MVTF_ETAT_IMPR_DATE, datetime,>
            sbSql.AppendLine($"    , NULL  "); //    ,< MVTF_NUME_ECRI, numeric(18, 0),
            sbSql.AppendLine($"    , NULL       "); //    ,< MVTF_REV_SENS, varchar(1),>    
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_COUT_GENE, varchar(11)
            sbSql.AppendLine($"    , NULL     "); //    ,< MVTF_REV_COMM, varchar(200),>  
            sbSql.AppendLine($"    , NULL     "); //    ,< MVTF_REV_AUXI, varchar(11),>   
            sbSql.AppendLine($"    , NULL  "); //    ,< MVTF_REV_MODE_REGL, varchar(1),
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_NUME_CHQ, varchar(10),
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_NOM_BANQ, varchar(30),
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_RIB, varchar(30),>    
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_VIRT, varchar(500),>  
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_SIG1, varchar(20),>   
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_SIG2, varchar(20),>   
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_DATE_VALE, datetime,> 
            sbSql.AppendLine($"    , 'OBC' "); //    ,< MVTF_OPER_CODE, varchar(3),>   
            sbSql.AppendLine($"    , '{execDate.ToSqlDate()}'       "); //    ,< MVTF_DATE_CREA, datetime,>     
            sbSql.AppendLine($"    , NULL        "); //    ,< MVTF_DATE_MODI, datetime,>     
            sbSql.AppendLine($"    , NULL "); //    ,< MVTF_REV_IBAN, varchar(27),>   
            sbSql.AppendLine($"    , NULL      "); //    ,< MVTF_REV_BIC, varchar(15),>)   
            sbSql.AppendLine("   ) ");
            string sql = sbSql.ToString();
            return sql;
        }


    }
}
