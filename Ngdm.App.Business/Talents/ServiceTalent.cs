using Kendo.Mvc;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Agents;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Cv;
using Ngdm.App.Business.Distinctions;
using Ngdm.App.Business.GDA;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Messages;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.RefEntities;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
using Ngdm.App.ConvertHtmlToPDF;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Extensions.Utils;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;


using System.Drawing.Imaging;


namespace Ngdm.App.Business.Talents
{
    public class ServiceTalent : ServiceBase
    {
        MappingContext<AutoMapperTalentConfig> _mappingContext = null;
        MappingContext<AutoMapperGDAConfig> _mappingContextGDA = null;
        MappingContext<AutoMapperTalentListConfig> _mappingContextList = null;


        public ServiceTalent(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperTalentConfig>(SocieteCode);
            _mappingContextList = new MappingContext<AutoMapperTalentListConfig>(SocieteCode);
            _mappingContextGDA = new MappingContext<AutoMapperGDAConfig>(SocieteCode);

        }

        public VMTalent GetTalent(decimal id, bool autoFilterBySociete = true)
        {
            VMTalent viewModel = null;
            if (id == 0)
                return new VMTalent()
                {
                    SOCI_CODE = SocieteCode,
                    TALE_DATE_CREA = DateTime.Now,
                    TALE_DATE_MODI = DateTime.Now,
                    TALE_OPER_CODE = CurrentUser.UserLogin
                };

            using (EFDbContext _context = new EFDbContext())
            {
                //NBA le 23/11/2022 probleme de date naissance qui change on sais pas comment mais on la trouve avec un jour en moins
                Talent model = _context.Talent.FirstOrDefault(t => t.TALE_ID == id);
                //MAJDateNassanceTalentByModel(_context, model);

                model = _context.Talent.FirstOrDefault(t => t.TALE_ID == id);
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Talent, VMTalent>(model, autoFilterBySociete);
                }

                // MCA / SST : 25/04/2018
                // Champ SS - Read
                if (string.IsNullOrEmpty(viewModel.TALE_NUM_SS) == false && viewModel.TALE_NUM_SS.Length >= 2)
                {

                    if (viewModel.STAT_TALE_CODE != "SOC")
                    {
                        viewModel.SS_PREFIX = viewModel.TALE_NUM_SS?.Substring(0, viewModel.TALE_NUM_SS.Length - 2);
                        viewModel.SS_SUFFIX = viewModel.TALE_NUM_SS?.Substring(viewModel.TALE_NUM_SS.Length - 2);
                    }
                    else
                    {
                        viewModel.SS_PREFIX = viewModel.TALE_NUM_SS;
                        viewModel.SS_SUFFIX = "";
                    }
                }
                ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);

                // à voir avec NBA : le code société de la celle de login?
                viewModel.DOSS_ARCHIVE = getDossierArchiveTalent(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID, CST_Archives.STI_ARCHIVE_MANDAT_CODE);
                viewModel.DOSS_ACT_NOT = getDossierArchiveTalent(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID, CST_Archives.STI_ARCHIVE_ACTE_NOTORITE);
                if (!viewModel.DOSS_ACT_NOT.IsNewDoss_Archive)
                {
                    viewModel.hasDocumentActNotorite = _context.Document_Archive_Acte_Notorite.Any(d => d.TALE_ARCH_ID == viewModel.DOSS_ACT_NOT.TALE_ARCH_ID &&
                                                                                                    d.DOSS_RANG == viewModel.DOSS_ACT_NOT.DOSS_RANG && d.SOCI_CODE == SocieteCode);
                }
                //  viewModel.TALE_HIST_LIST = getHistoriqueTVA(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID);
                List<VMTVA_Talent_Compteur> lstTva = getHistoriqueTVA(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID);
                viewModel.TALE_COMP_TVA_M = lstTva?.FirstOrDefault(t => t.TVAT_ANNE == DateTime.Now.Year)?.TVAT_MONT;
                viewModel.TALE_COMP_TVA_N = lstTva?.FirstOrDefault(t => t.TVAT_ANNE == DateTime.Now.Year - 1)?.TVAT_MONT;
                viewModel.TALE_ADRE_CORR = serviceAdresse.GetAdresse<VMTalent>(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID, CST_Common.STI_ADRESSE_CORRESP);
                viewModel.TALE_ADRE_FISC = serviceAdresse.GetAdresse<VMTalent>(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID, CST_Common.STI_ADRESSE_FISCAL);
                viewModel.TALE_SPOR = GetSportsTalent(id);
                viewModel.TALE_LANG = GetLanguesTalent(id);
                return viewModel;
            }
        }
        /// <summary>
        /// Ne pas charger tous le model Talent: charger que le necessaire .
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="id"></param>
        /// <param name="loadExtraData"></param>
        /// <returns></returns>
        public VMTalent GetTalent(EFDbContext _context, decimal id, bool loadExtraData = false)
        {
            VMTalent viewModel = null;
            if (id == 0)
                return new VMTalent()
                {
                    SOCI_CODE = SocieteCode,
                    TALE_DATE_CREA = DateTime.Now,
                    TALE_DATE_MODI = DateTime.Now,
                    TALE_OPER_CODE = CurrentUser.UserLogin
                };


            Talent model = _context.Talent.FirstOrDefault(t => t.TALE_ID == id);
            if (model != null)
            {
                viewModel = _mappingContext.GetViewModel<Talent, VMTalent>(model);
            }
            if (loadExtraData && viewModel.IsNewTalent == false)
            {

                ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);

                // à voir avec NBA : le code société de la celle de login?
                viewModel.DOSS_ARCHIVE = getDossierArchiveTalent(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID, CST_Archives.STI_ARCHIVE_MANDAT_CODE);
                viewModel.DOSS_ACT_NOT = getDossierArchiveTalent(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID, CST_Archives.STI_ARCHIVE_ACTE_NOTORITE);

                viewModel.TALE_HIST_LIST = getHistoriqueTVA(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID);
                viewModel.TALE_ADRE_CORR = serviceAdresse.GetAdresse<VMTalent>(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID, CST_Common.STI_ADRESSE_CORRESP);
                viewModel.TALE_ADRE_FISC = serviceAdresse.GetAdresse<VMTalent>(CurrentUser.UserSocieteLoginCode, viewModel.TALE_ID, CST_Common.STI_ADRESSE_FISCAL);
                viewModel.TALE_SPOR = GetSportsTalent(id);
                viewModel.TALE_LANG = GetLanguesTalent(id);
            }

            return viewModel;

        }

        /// <summary>
        /// Ne pas charger tous le model Talent: charger que le necessaire .
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="id"></param>
        /// <param name="loadExtraData"></param>
        /// <returns></returns>
        public VMTalent GetTalentBaseInfo(decimal id)
        {
            VMTalent viewModel = null;
            using (EFDbContext _context = new EFDbContext())
            {
                if (id == 0)
                    return new VMTalent()
                    {
                        SOCI_CODE = SocieteCode,
                        TALE_DATE_CREA = DateTime.Now,
                        TALE_DATE_MODI = DateTime.Now,
                        TALE_OPER_CODE = CurrentUser.UserLogin
                    };
                Talent model = _context.Talent.FirstOrDefault(t => t.TALE_ID == id);
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Talent, VMTalent>(model);
                }
            }
            return viewModel;
        }


        public static List<VMSport> GetSportsTalent(decimal idTalent = 0)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder("SELECT SPORT.SPOR_CODE, SPORT.SPOR_LIBE FROM SPORT ");
                if (idTalent != 0)
                    strSQL.AppendLine($"WHERE SPORT.SPOR_CODE IN (SELECT PRATIQUE.SPOR_CODE FROM PRATIQUE WHERE TALE_ID='{idTalent}')");
                string sqlDb = strSQL.ToString();
                List<VMSport> sports = _context.Database.SqlQuery<VMSport>(sqlDb).ToList();
                return sports;
            }
        }

        public static List<VMLangue> GetLanguesTalent(decimal idTalent = 0)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder("SELECT Langue.LANG_CODE, Langue.LANG_LIBE FROM Langue ");
                if (idTalent != 0)
                    strSQL.AppendLine($"WHERE Langue.LANG_CODE IN (SELECT Parle.LANG_CODE FROM Parle WHERE TALE_ID='{idTalent}')");
                string sqlDb = strSQL.ToString();
                List<VMLangue> lngs = _context.Database.SqlQuery<VMLangue>(sqlDb).ToList();
                return lngs;
            }
        }

        public VMHistorique_Transfere GetHistoriqueTransfert(int historiqueId)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Historique_Transfere model = _context.Historique_Transfere.FirstOrDefault(h => h.HIST_TRAN_ID == historiqueId);
                VMHistorique_Transfere viewModel = _mappingContext.GetViewModel<Historique_Transfere, VMHistorique_Transfere>(model);
                return viewModel;
            }
        }

        public VMTalent SaveTalent(VMTalent item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        //MCA : 12/07/2018
                        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/567
                        //.Sexe = RecupSexeCbo(cboCivilite)
                        item.TALE_SEXE = _context.Civilite.FirstOrDefault(m => m.CIVI_CODE == item.CIVI_CODE)?.CIVI_SEXE;

                        // MCA / SST : 25/04/2018
                        // Champ SS - Write
                        item.TALE_NUM_SS = $"{item.SS_PREFIX.GetStringValue()}{item.SS_SUFFIX.GetStringValue()}";

                        item.TALE_BANC_RIB = $"{item.BANQUE.CompleteSaisie(5)} {item.GUICHET.CompleteSaisie(5)} {item.COMPTE.CompleteSaisie(11)} {item.CLE}";
                        // Set Char(1) Boolean Fields
                        item.TALE_CHQ_DIRE_BQ = item.TALE_CHQ_DIRE_BQ_BOOL.ToStrBool();
                        item.TALE_FACT_ADRE_FISC = item.TALE_FACT_ADRE_FISC_BOOL.ToStrBool();
                        item.TALE_FLAG_PART = item.TALE_FLAG_PART_BOOL.ToStrBool();
                        item.TALE_RESI_FRAN = item.TALE_RESI_FRAN_BOOL.ToStrBool();
                        item.TALE_TRAN_WEB = item.TALE_TRAN_WEB_BOOL.ToStrBool();
                        item.TALE_TVA = item.TALE_TVA_BOOL.ToStrBool();

                        item.TALE_FRAIS_REEL_ACCE = item.TALE_FRAIS_REEL_ACCE_BOOL.ToStrBool();
                        item.TALE_FRAIS_REEL_REFU = item.TALE_FRAIS_REEL_REFU_BOOL.ToStrBool();

                        List<string> ListeMotSigniCorresp = null;
                        List<string> ListeMotSigniFisc = null;
                        item.SOCI_CODE = SocieteCode;
                        string repCode = _context.Societe.Where(s => s.SOCI_CODE == item.SOCI_CODE)?.ToList()?.FirstOrDefault().SOCI_REPE_TALE;
                        item.TALE_ADRE_FISC.ADRE_NOM = item.TALE_ADRE_CORR.ADRE_NOM = item.TALE_PSEU_NOM.ToUpper();
                        item.TALE_ADRE_FISC.ADRE_PREN = item.TALE_ADRE_CORR.ADRE_PREN = item.TALE_PSEU_PREN;
                        item.TALE_ADRE_FISC.REPE_CODE = item.TALE_ADRE_FISC.REPE_CODE = repCode;
                        item.TALE_ADRE_FISC.ADRE_OPER_CODE = item.TALE_ADRE_FISC.ADRE_OPER_CODE = CurrentUser.UserLogin;
                        Societe ste = _context.Societe.Where(s => s.SOCI_CODE == SocieteCode)?.FirstOrDefault();
                        VMSociete vmSte = _mappingContext.GetViewModel<Societe, VMSociete>(ste);

                        
                        // SST : 30/11/2018
                        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/678
                        //if (item.TALE_DATE_NAIS != null && item.TALE_DATE_NAIS.Value.Hour == 0)
                        //{
                        //    item.TALE_DATE_NAIS = item.TALE_DATE_NAIS.Value.AddHours(1);
                        //    //NBA le 23/11/2022 probleme de date naissance qui change on sais pas comment mais on la trouve avec un jour en moins
                        //    if (item.TALE_DATE_NAIS_CORRECTION == null)
                        //        item.TALE_DATE_NAIS_CORRECTION = item.TALE_DATE_NAIS.Value;
                        //    if (item.TALE_DATE_NAIS_CORRECTION.Value.Hour == 0)
                        //        item.TALE_DATE_NAIS_CORRECTION = item.TALE_DATE_NAIS_CORRECTION.Value.AddHours(1);

                        //}
                        // NBA : 03/04/2019
                        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/763
                        if (item.TALE_DATE_DECE != null)
                        {
                            item.TALE_DCD = "O";
                        }
                        // Save TVA année en cours
                        MajTva(_context, item, DateTime.Now.Year, item.TALE_COMP_TVA_M);
                        // Save TVA année pred
                        MajTva(_context, item, DateTime.Now.Year - 1, item.TALE_COMP_TVA_N);
                        if (item.TALE_ID == 0)
                        {   // throw new System.Exception(NeoMessages.GetString("General_App_INTERNAL_ERROR")); // Pour le moment c'est ajout
                            //*************
                            //int doublons = RechercheDesDoublons(item.TALE_ADRE_CORR, item.TALE_ADRE_FISC, ref ListeMotSigniCorresp, ref ListeMotSigniFisc, false, false);
                            //if (doublons != 0)
                            //    throw new System.Exception(NeoMessages.GetString("Talent_Talent_Save_ADRE_DOUBLONS", doublons));

                            //var lstTalentDoublons = Liste(SocieteCode, tDoublon: item);
                            //if (lstTalentDoublons != null && lstTalentDoublons.Any())
                            //    throw new System.Exception(NeoMessages.GetString("Talent_Talent_Save_TALE_DOUBLONS"));

                            decimal newId = ServiceIdentification.IdentifiantTalent(_context, SocieteCode);
                            AjoutTalent(_context, item, vmSte, false, vmSte.SOCI_REPE_TALE, ListeMotSigniCorresp, ListeMotSigniFisc, btransfert: false, newTalentID: newId, ajout: true);
                        }
                        else
                        {
                            AjoutTalent(_context, item, vmSte, false, vmSte.SOCI_REPE_TALE, ListeMotSigniCorresp, ListeMotSigniFisc, btransfert: false, newTalentID: item.TALE_ID, ajout: false);
                        }
                        _context.SaveChanges();
                        dbContextTransaction.Commit();

                        // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                        VMTalent itemSaved = GetTalent(item.TALE_ID);
                        return itemSaved;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }
        private void MajTva(EFDbContext _context, VMTalent item, int annee, decimal? mont)
        {
            if (mont == null)
                return;

            List<TVA_Talent_Compteur> lstTva = _context.TVA_Talent_Compteur.Where(tva => tva.TALE_ID == item.TALE_ID).ToList();
            string strSQL = "";
            if (lstTva.Any(tva => tva.TVAT_ANNE == annee))
            {
                strSQL += " UPDATE TVA_Talent_Compteur ";
                strSQL += $" SET TVAT_DATE = '{annee}-01-01', ";
                strSQL += $" TVAT_MONT = {mont.ToSqlDecimal()} ";
                strSQL += $" WHERE TALE_ID = {item.TALE_ID} ";
                strSQL += $" AND TVAT_ANNE = {annee} ";
            }
            else
            {
                strSQL += " insert into TVA_Talent_Compteur (TALE_ID, SOCI_CODE, TVAT_ANNE, TVAT_MONT, TVAT_DATE) ";
                strSQL += $" Values ({item.TALE_ID}, '{SocieteCode}',{annee}, {mont.ToSqlDecimal()} ,'{annee}-01-01')";
            }
            _context.Database.ExecuteSqlCommand(strSQL);
        }
        public List<VMDataRule> ControleSuppressionTalent(decimal idTalent)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            using (EFDbContext _context = new EFDbContext())
            {
                if (_context.Affaire.Any(m => m.TALE_ID == idTalent))
                {
                    modelStateErrorList.Add(new VMDataRule("Vous ne pouvez pas supprimer un Talent ayant des affaires !"));
                }
                if (_context.Echeance.Any(m => m.TALE_ID == idTalent))
                {
                    modelStateErrorList.Add(new VMDataRule("Vous ne pouvez pas supprimer un Talent ayant des échéances !"));
                }
                return modelStateErrorList;
            }
        }
        public void DeleteTalent(decimal idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        int nbrRowsDeleted = _context.PS_DELETE_TALENT(idTalent, SocieteCode);
                        dbContextTransaction.Commit();
                    }
                    catch
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }

        //public void DeleteTalent(decimal idTalent)
        //{
        //    using (EFDbContext _context = new EFDbContext())
        //    {
        //        using (var dbContextTransaction = _context.Database.BeginTransaction())
        //        {
        //            try
        //            {
        //                string ChaineSQL = " DELETE FROM  Talent ";
        //                ChaineSQL += $" WHERE TALE_ID ={idTalent.GetDecimalValue()} ";
        //                _context.Database.ExecuteSqlCommand(ChaineSQL);

        //                //ou Suppression logique
        //                //string ChaineSQL = " UPDATE Talent ";
        //                //ChaineSQL += " SET ";
        //                //ChaineSQL += " TALE_SUPR_CHAP = 'O', ";
        //                //ChaineSQL += $" WHERE TALE_ID ={idTalent.GetDecimalValue()}";
        //                //_context.Database.ExecuteSqlCommand(ChaineSQL);

        //                // Valider la transaction
        //                dbContextTransaction.Commit();
        //            }

        //            catch (System.Exception ex)
        //            {
        //                dbContextTransaction.Rollback();
        //                throw;
        //            }
        //        }
        //    }
        //}
        public void UpdateParcourAndRenseignementTalent(decimal idTalent, string parcoursPro, string renseingementComplementaire)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = " UPDATE TALENT ";
                strSQL += $" SET TALE_PARC_PROF = {parcoursPro.ToSqlValue()}";
                strSQL += $" , TALE_SIGN_LIBR = {renseingementComplementaire.ToSqlValue()}";
                strSQL += $" WHERE TALE_ID = {idTalent} and soci_code= '{SocieteCode}'";
                _context.Database.ExecuteSqlCommand(strSQL);
            }
        }

        public void MajTalentFromAgent(EFDbContext _context, VMAgent viewModel)
        {
            #region MAJTalent vb
            /*
             Public Function MajTalent(CodeAgent As String, CodeAssistante As String)

   On Error GoTo Gestion_err

    Dim szSQL As String
    
    
    szSQL = "UPDATE TALENT SET ASSI_CODE = '" & CodeAssistante & "' WHERE AGEN_CODE = '" & CodeAgent & "'"

    cn.Execute szSQL

Gestion_fin:
    Exit Function

Gestion_err:
    RaiseError 9999, "STIagent.MajTalent" & vbLf & Err.Number & vbLf & Err.Description
    GoTo Gestion_fin
End Function
             */
            #endregion

            string strSQL = " UPDATE TALENT ";
            strSQL += $" SET ASSI_CODE = '{viewModel.ASSI_CODE}'";
            strSQL += $" WHERE AGEN_CODE = '{viewModel.AGEN_CODE}'";
            _context.Database.ExecuteSqlCommand(strSQL);
        }

        private VMDossier_Archive getDossierArchiveTalent(string userSocieteLoginCode, decimal talentId, string dossType)
        {
            //  strSQL = "SELECT *,Dossier_archive.CATE_OEUV_CODE as DossierCategorie,Dossier_archive.ACTI_CODE as Dossieractivite FROM Dossier_Archive Where TALE_ARCH_ID =' " & IdTalent & "' AND DOSS_TYPE = '" & STI_ARCHIVE_MANDAT_CODE & "'"
            using (EFDbContext _context = new EFDbContext())
            {
                decimal? talentArchiveId = _context.Talent_Archive?.FirstOrDefault(t => t.TALE_ID == talentId && t.SOCI_CODE == userSocieteLoginCode)?.TALE_ARCH_ID;
                if (talentArchiveId == null)
                    return new VMDossier_Archive();

                Dossier_Archive model = _context.Dossier_Archive.FirstOrDefault(d => d.TALE_ARCH_ID == talentArchiveId && d.DOSS_TYPE == dossType && d.SOCI_CODE == userSocieteLoginCode);
                if (model == null)
                    return new VMDossier_Archive();

                VMDossier_Archive viewModel = _mappingContext.GetViewModel<Dossier_Archive, VMDossier_Archive>(model);

                if (dossType == CST_Archives.STI_ARCHIVE_MANDAT_CODE)
                {

                    ServiceGDABoite _serviceGDABoite = new ServiceGDABoite(CurrentUser);
                    viewModel.BoiteArchive = _serviceGDABoite.GetBoiteArchive(viewModel.BOIT_CODE, viewModel.DOSS_TYPE);

                    ServiceGDACarton _serviceGDACarton = new ServiceGDACarton(CurrentUser);
                    viewModel.CartonArchive = _serviceGDACarton.GetCartonArchive(viewModel.CART_CODE, viewModel.DOSS_TYPE);
                    ServiceDossierArchive _serviceDossierArchive = new ServiceDossierArchive(CurrentUser);

                    viewModel.AllComments = _serviceDossierArchive.GetCommentaireDocumentArchMandatByTalent(talentArchiveId);

                }
                return viewModel;
            }
        }

        public VMDossier_Archive GetDossierActNotorite(decimal idTalent)
        {
            VMDossier_Archive dossierActNot = getDossierArchiveTalent(CurrentUser.UserSocieteLoginCode, idTalent, CST_Archives.STI_ARCHIVE_ACTE_NOTORITE);

            using (EFDbContext _context = new EFDbContext())
            {
                //decimal _talent_Arch_Id = _context.Talent_Archive.FirstOrDefault(t => t.TALE_ID == idTalent && t.SOCI_CODE == CurrentUser.UserSocieteCode).TALE_ARCH_ID;
                Talent_Archive _talentArchive = _context.Talent_Archive.FirstOrDefault(t => t.TALE_ID == idTalent && t.SOCI_CODE == CurrentUser.UserSocieteCode);
                if (dossierActNot.IsNewDoss_Archive)
                {
                    //remplirDossier
                    /*VB6
                     * tDossierActNotorite.societe = tSociete.Code
                       tDossierActNotorite.IdTalent = IdTalentGDA
    '                   tDossierActNotorite.Rang = 1
                       tDossierActNotorite.Type = STI_ARCHIVE_ACTE_NOTORITE

                       tDossierActNotorite.Range = STI_OUI
                       tDossierActNotorite.Archive = STI_NON
                       'tDossierActNotorite.Classeur = 10000

                       tDossierActNotorite.DateRangement = Format(Date, "dd/mm/yyyy")
                       tDossierActNotorite.DateMvtRangement = Format(Date, "dd/mm/yyyy")
                       tDossierActNotorite.CommMvtRangement = "Acte de notorité archivé"
                       tDossierActNotorite.Armoire = "RALL"
                       tDossierActNotorite.DateCreation = Format(Date, "dd/mm/yyyy")
                       tDossierActNotorite.DateArchivage = Format(Date, "dd/mm/yyyy")
                       tDossierActNotorite.DateMvtArchivage = Format(Date, "dd/mm/yyyy")
                       tDossierActNotorite.CommMvtArchivage = "Acte de notorité archivé"
                       tDossierActNotorite.Operateur = Operateur.Code 
                     */
                    dossierActNot.SOCI_CODE = SocieteCode;
                    dossierActNot.TALE_ARCH_ID = _talentArchive.TALE_ARCH_ID;
                    dossierActNot.TALE_ARCH_NOM = _talentArchive.TALE_ARCH_NOM;
                    dossierActNot.TALE_ARCH_PREN = _talentArchive.TALE_ARCH_PREN;
                    dossierActNot.DOSS_TYPE = CST_Archives.STI_ARCHIVE_ACTE_NOTORITE;
                    dossierActNot.DOSS_RANG_STAT = CST_Common.STI_OUI;
                    dossierActNot.DOSS_ARCH_STAT = CST_Common.STI_NON;
                    dossierActNot.DOSS_RANG_DATE = DateTime.Now;
                    dossierActNot.DOSS_RANG_DATE_MOUV = DateTime.Now;
                    dossierActNot.DOSS_RANG_MOUV = "Acte de notorité archivé";
                    dossierActNot.DOSS_RANG_ARMO = "RALL";
                    dossierActNot.DOSS_DATE_CREA = DateTime.Now;
                    dossierActNot.DOSS_ARCH_DATE = DateTime.Now;
                    dossierActNot.DOSS_ARCH_DATE_MOUV = DateTime.Now;
                    dossierActNot.DOSS_ARCH_MOUV = "Acte de notorité archivé";
                    dossierActNot.DOSS_OPER_CODE = CurrentUser.UserLogin;

                    ServiceDossierArchive _serviceDossierArchive = new ServiceDossierArchive(CurrentUser);
                    dossierActNot = _serviceDossierArchive.SaveDossierArchive(dossierActNot);

                }
            }
            return dossierActNot;
        }

        public VMDocument_Archive_Acte_Notorite GetDocumentActNotorite(VMDossier_Archive dossierActNot)
        {

            using (EFDbContext _context = new EFDbContext())
            {
                VMDocument_Archive_Acte_Notorite _docActNota = new VMDocument_Archive_Acte_Notorite();
                Document_Archive_Acte_Notorite model = _context.Document_Archive_Acte_Notorite.FirstOrDefault(d => d.TALE_ARCH_ID == dossierActNot.TALE_ARCH_ID
                                        && d.DOSS_TYPE == dossierActNot.DOSS_TYPE && d.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    _docActNota = _mappingContextGDA.GetViewModel<Document_Archive_Acte_Notorite, VMDocument_Archive_Acte_Notorite>(model);
                }
                else
                {
                    _docActNota.DOAR_NUME_STAT = CST_Common.STI_NON;
                    _docActNota.DOSS_RANG = dossierActNot.DOSS_RANG;
                    _docActNota.DOSS_TYPE = dossierActNot.DOSS_TYPE;
                    _docActNota.SOCI_CODE = SocieteCode;
                    _docActNota.TALE_ARCH_ID = dossierActNot.TALE_ARCH_ID;
                    _docActNota.TYDA_CODE = CST_Archives.STI_ARCHIVE_ACTE_NOTORITE;
                    _docActNota.DOAR_COMM = "Acte de notorité archivé";
                    _docActNota.DOAR_DATE_NUME = DateTime.Now;
                    _docActNota.DOAR_DATE_CLASS = DateTime.Now;
                    _docActNota.DOAR_DATE_DOCU = DateTime.Now;
                    _docActNota.DOAR_DATE_CREA = DateTime.Now;
                    _docActNota.DOAR_DATE_MODI = DateTime.Now;
                    _docActNota.DOAR_OPER_CODE = CurrentUser.UserLogin;
                }
                return _docActNota;
            }
        }

        public VMDocument_Archive_Acte_Notorite SaveDocActeNotrite(VMDocument_Archive_Acte_Notorite item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Document_Archive_Acte_Notorite model = null;
                if (item.DOAR_ID == 0)
                {
                    model = GetModelForInsert<VMDocument_Archive_Acte_Notorite, Document_Archive_Acte_Notorite>(_context, item);
                }
                else
                {
                    model = GetModelForUpdate<VMDocument_Archive_Acte_Notorite, Document_Archive_Acte_Notorite>(_context, item, i => i.DOAR_ID == item.DOAR_ID);
                }

                model.DOAR_NUME_STAT = CST_Common.STI_OUI;
                model.DOAR_DATE_NUME = DateTime.Now;
                model.DOAR_DATE_CLASS = DateTime.Now;
                model.DOAR_DATE_DOCU = DateTime.Now;
                model.DOAR_DATE_CREA = DateTime.Now;
                model.DOAR_DATE_MODI = DateTime.Now;
                _context.SaveChanges();
                item = _mappingContextGDA.GetViewModel<Document_Archive_Acte_Notorite, VMDocument_Archive_Acte_Notorite>(model);

                return item;
            }
        }
        public VMDocument_Archive_Acte_Notorite DeleteDocACN(VMDocument_Archive_Acte_Notorite item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "DELETE FROM Document_Archive_Acte_Notorite  ";
                ChaineSQL += $"WHERE DOAR_ID   = '{item.DOAR_ID}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }
        public bool CopieAdresses(decimal idFrom, decimal idTo)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);
                string strQry = $"SELECT * FROM ADRESSE WHERE TALE_ID='{idFrom}' AND TYPE_ADRE_CODE='{CST_Common.STI_ADRESSE_CORRESP}'";
                VMAdresse adrCorFrom = _context.Database.SqlQuery<VMAdresse>(strQry).FirstOrDefault();
                strQry = $"SELECT * FROM ADRESSE WHERE TALE_ID='{idFrom}' AND TYPE_ADRE_CODE='{CST_Common.STI_ADRESSE_FISCAL}'";
                VMAdresse adrFiscFrom = _context.Database.SqlQuery<VMAdresse>(strQry).FirstOrDefault();

                string strQryTo = $"SELECT * FROM ADRESSE WHERE TALE_ID='{idTo}' AND TYPE_ADRE_CODE='{CST_Common.STI_ADRESSE_CORRESP}'";
                VMAdresse adrCorTo = _context.Database.SqlQuery<VMAdresse>(strQryTo).FirstOrDefault();
                strQryTo = $"SELECT * FROM ADRESSE WHERE TALE_ID='{idTo}' AND TYPE_ADRE_CODE='{CST_Common.STI_ADRESSE_FISCAL}'";
                VMAdresse adrFiscTo = _context.Database.SqlQuery<VMAdresse>(strQryTo).FirstOrDefault();


                string steCode = _context.Talent.Where(t => t.TALE_ID == idTo)?.FirstOrDefault()?.SOCI_CODE;
                string repTalent = _context.Societe.Where(s => s.SOCI_CODE == steCode).FirstOrDefault().SOCI_REPE_TALE;
                List<string> MotSignCorr = new List<string>();
                List<string> MotSignFisc = new List<string>();

                adrCorTo.PAYS_CODE = adrCorFrom.PAYS_CODE;
                adrCorTo.ADRE_ADR1 = adrCorFrom.ADRE_ADR1;
                adrCorTo.ADRE_ADR2 = adrCorFrom.ADRE_ADR2;
                adrCorTo.ADRE_ADR3 = adrCorFrom.ADRE_ADR3;
                adrCorTo.ADRE_TEL = adrCorFrom.ADRE_TEL;
                adrCorTo.ADRE_TEL_POST = adrCorFrom.ADRE_TEL_POST;
                adrCorTo.ADRE_VILL = adrCorFrom.ADRE_VILL;

                adrFiscTo.PAYS_CODE = adrFiscFrom.PAYS_CODE;
                adrFiscTo.ADRE_ADR1 = adrFiscFrom.ADRE_ADR1;
                adrFiscTo.ADRE_ADR2 = adrFiscFrom.ADRE_ADR2;
                adrFiscTo.ADRE_ADR3 = adrFiscFrom.ADRE_ADR3;
                adrFiscTo.ADRE_TEL = adrFiscFrom.ADRE_TEL;
                adrFiscTo.ADRE_TEL_POST = adrFiscFrom.ADRE_TEL_POST;
                adrFiscTo.ADRE_VILL = adrFiscFrom.ADRE_VILL;

                serviceAdresse.EnregistreAdresses(_context, repTalent, idTo, adrCorTo, adrFiscTo, MotSignCorr, MotSignFisc, steCode);
                return true;
            }
        }

        public string GetStatutTalent(decimal existantId, string codeSte)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Talent.FirstOrDefault(t => t.TALE_ID == existantId && t.SOCI_CODE == codeSte)?.STAT_TALE_CODE;
            }
        }

        public VMHistorique_Transfere SaveHistoriqueTransf(VMHistorique_Transfere item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                //MCA 27/06/2018
                // 479
                // item.SOCI_CODE = item.SOCI_CODE_ORIG;
                Historique_Transfere model = null;
                if (item.HIST_TRAN_ID == 0)
                {
                    model = GetModelForInsert<VMHistorique_Transfere, Historique_Transfere>(_context, item);
                }
                else
                {
                    model = GetModelForUpdate<VMHistorique_Transfere, Historique_Transfere>(_context, item, i => i.HIST_TRAN_ID == item.HIST_TRAN_ID);
                }
                _context.SaveChanges();
                item = _mappingContext.GetViewModel<Historique_Transfere, VMHistorique_Transfere>(model, false);

                return item;
            }
        }

        /// <summary>
        /// Retourne Vrai si le Talent peut être transféré vers une autre société. 
        /// </summary>
        /// <param name="codeStatut">Statut du talent dans la société en cours.</param>
        /// <returns></returns>
        public bool PossibiliteTransfert(string codeStatut)
        {
            if (string.IsNullOrEmpty(codeStatut))
                return false;
            return codeStatut == CST_Talents.STI_STATUT_TALENT_PARTI || codeStatut == CST_Talents.STI_STATUT_TALENT_PARTI_GERE;
        }

        public List<VMSociete> GetAllSocietesButThis(string societeCode)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMSociete> lstViewModels = new List<VMSociete>();
                List<Societe> lstModel = _context.Societe?.Where(s => s.SOCI_CODE != societeCode)?.ToList();
                lstViewModels = _mappingContext.GetListViewModel<Societe, VMSociete>(lstModel);
                return lstViewModels;
            }
        }

        public decimal TalentIDExisteByNomPrenomSociete(string nomTalent, string prenomTalent, string codeSte, bool anyButCurrent = false)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                decimal? existID = 0;
                if (anyButCurrent)
                {
                    existID = _context.Talent.FirstOrDefault(t => t.SOCI_CODE != codeSte && t.TALE_PSEU_PREN == prenomTalent && t.TALE_PSEU_NOM == nomTalent)?.TALE_ID;
                }
                else
                {
                    existID = _context.Talent.FirstOrDefault(t => t.SOCI_CODE == codeSte && t.TALE_PSEU_PREN == prenomTalent && t.TALE_PSEU_NOM == nomTalent)?.TALE_ID;
                }
                return existID == null ? 0 : existID.Value;
            }
        }
        private VMTalent TalentExisteByNomPrenomSociete(string nomTalent, string prenomTalent, string codeSte)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Talent model = _context.Talent.FirstOrDefault(t => t.SOCI_CODE == codeSte && t.TALE_PSEU_PREN == prenomTalent && t.TALE_PSEU_NOM == nomTalent);
                if (model == null)
                    return null;
                VMTalent viewModel = _mappingContext.GetViewModel<Talent, VMTalent>(model);
                return viewModel;
            }
        }

        public Tuple<bool, string> TransfererTalent(decimal talentId, string newSteCode)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                // Recup talent dans la sté en cours,
                VMTalent talent = GetTalent(talentId);
                // Recup talent de sté recep si existe,
                VMTalent talentExistant = TalentExisteByNomPrenomSociete(talent.TALE_PSEU_NOM, talent.TALE_PSEU_PREN, newSteCode);

                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        if (talentExistant == null)
                        {
                            //Copie normale => TransfertVersAutreSociete
                            decimal newId = ServiceIdentification.IdentifiantTalent(_context, newSteCode);
                            TransfertVersAutreSociete(_context, newSteCode, talent, CurrentUser.UserLogin, false, newId);
                        }
                        else
                        {
                            //Copie normale => TransfertVersSocieteOrig
                            TransfertVersAutreSociete(_context, newSteCode, talent, CurrentUser.UserLogin, true, talentExistant.TALE_ID);
                        }
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
                        return Tuple.Create(true, NeoMessages.GetString("Talent_Talent_Transfert_SUCCESS_TRANSFERT"));
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        return Tuple.Create(false, NeoMessages.GetString("Talent_Talent_Transfert_ERROR_TRANSFERT", "Talent"));
                    }
                }
            }
        }

        private void TransfertVersAutreSociete(EFDbContext _context, string newSteCode, VMTalent tTalent, string operCode, bool isSteOrigine, decimal newTalentID)
        {
            ServiceMandat serviceMandat = new ServiceMandat(CurrentUser);
            ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);
            //Recup info nouvelle société
            Societe newSteM = _context.Societe.FirstOrDefault(s => s.SOCI_CODE == newSteCode);
            VMSociete newSteVM = _mappingContext.GetViewModel<Societe, VMSociete>(newSteM);
            //Recup infoTalent : passé en paramètre
            string ancienAgentCode = tTalent.AGEN_CODE;
            decimal ancienTalentId = tTalent.TALE_ID;
            //Modif info talent
            tTalent.SOCI_CODE = newSteCode;
            tTalent.TALE_AGEN_AUT1 = null;
            tTalent.TALE_AGEN_AUT1 = null;
            tTalent.AGEN_CODE = null;
            tTalent.TALE_AGEN_PCT1 = null;
            tTalent.TALE_AGEN_PCT2 = null;
            tTalent.TALE_AGEN_REFE_PCT = null;
            if (newSteCode == "001")
                tTalent.ASSI_CODE = "SNS";
            else
                tTalent.ASSI_CODE = "SAN";

            tTalent.ASSI_COD2 = null;
            tTalent.TALE_OPER_CODE = operCode;
            tTalent.PRES_CODE = null;
            //tTalent.MotCle = ""
            tTalent.STAT_TALE_CODE = "ATT";
            tTalent.TALE_TRAN_WEB = "N";
            tTalent.TALE_ANCI_COMP = null;
            tTalent.TALE_REGR_OEUV = null;
            //Recup adresse talent
            //tTalent.TALE_ADRE_CORR = cAnnuaire.UneAdresseTalent(IdTalent, STI_ADRESSE_CORRESP)
            tTalent.TALE_ADRE_CORR.REPE_CODE = newSteVM.SOCI_REPE_TALE;
            tTalent.TALE_ADRE_CORR.ADRE_OPER_CODE = operCode;
            tTalent.TALE_ADRE_CORR.ADRE_CREA = DateTime.Now;
            tTalent.TALE_ADRE_CORR.ADRE_MODI = DateTime.Now;
            tTalent.TALE_ADRE_CORR.SOCI_CODE = newSteCode;
            tTalent.TALE_ADRE_CORR.ADRE_NOM = tTalent.TALE_PSEU_NOM.ToUpper();
            tTalent.TALE_ADRE_CORR.ADRE_PREN = tTalent.TALE_PSEU_PREN;


            //tadressefis = cAnnuaire.UneAdresseTalent(IdTalent, STI_ADRESSE_FISCAL)
            tTalent.TALE_ADRE_FISC.REPE_CODE = newSteVM.SOCI_REPE_TALE;
            tTalent.TALE_ADRE_FISC.ADRE_OPER_CODE = operCode;
            tTalent.TALE_ADRE_FISC.ADRE_CREA = DateTime.Now;
            tTalent.TALE_ADRE_FISC.ADRE_MODI = DateTime.Now;
            tTalent.TALE_ADRE_FISC.SOCI_CODE = newSteCode;
            tTalent.TALE_ADRE_FISC.ADRE_NOM = tTalent.TALE_PSEU_NOM.ToUpper();
            tTalent.TALE_ADRE_FISC.ADRE_PREN = tTalent.TALE_PSEU_PREN;
            //Recup mot significatif adresse
            List<string> ListeMotSigniCorresp = null;
            List<string> ListeMotSigniFisc = null;
            var doublon1 = serviceAdresse.TestCreeMotSigniAdre(_context, tTalent.TALE_ADRE_CORR, out ListeMotSigniCorresp, TypeComparaison: "TALENT");
            var doublon2 = serviceAdresse.TestCreeMotSigniAdre(_context, tTalent.TALE_ADRE_FISC, out ListeMotSigniFisc, TypeComparaison: "TALENT");

            //Sport Langue CompteurTVA : Rien à modifier

            //Recup les mandats Normaux en cours
            DateTime? dtButoir = null;
            List<VMMandat> lstMandatsVM = serviceMandat.RecupListMandatATranferer(_context, ancienTalentId, DateTime.Now, newSteCode, ref dtButoir);
            //Ajout Talent Adresse mot significatif

            AjoutTalent(_context, tTalent, newSteVM, forcage: false, repTalent: newSteVM.SOCI_REPE_TALE, MotSigniCorr: ListeMotSigniCorresp, MotSigniFisc: ListeMotSigniFisc, btransfert: true, newTalentID: newTalentID, ajout: !isSteOrigine);

            //Mandat
            if (isSteOrigine)
            {
                string ChaineSQL = $"UPDATE dbo.MANDAT SET MAND_DATE_TRAN='{DateTime.Now.ToSQLFormat()}', ";
                ChaineSQL += $" MAND_DATE_FIN = null, tyma_Code = 'AAV' WHERE Tale_ID='{ancienTalentId }' and tyma_Code= 'NOR' and SOCI_CODE = '{ CurrentUser.UserSocieteLoginCode }'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            else
            {
                int i, imax = -1;//, idmdt;
                imax = lstMandatsVM.Count;
                for (i = 0; i < imax; i++)
                {
                    lstMandatsVM[i].TALE_ID = newTalentID;
                    lstMandatsVM[i].MAND_DATE_TRAN = DateTime.Now;
                    Mandat mandatModel = GetModelForInsert<VMMandat, Mandat>(_context, lstMandatsVM[i]);
                }
            }
            serviceMandat.BlockMandatSocieteOrigine(_context, SocieteCode, newTalentID);
            //Transfert CV:
            TransfertCV(newSteVM.SOCI_CODE, newTalentID, operCode, ancienTalentId);

            //Mise à jour de la date de transfert dans le Talent d'origine
            MajDateTransfertTalent(_context, ancienTalentId);
            HistoriseTransfereTalent_Query(_context, tTalent.TALE_PSEU_NOM, tTalent.TALE_PSEU_PREN, SocieteCode, newSteCode, ancienAgentCode);


        }
        /// <summary>
        /// voir avec sst
        /// voir coté perf : est ce que pour chaque update dans cette fonction
        /// on touche la base ou bien à la fin du traitement
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="id"></param>
        /// <param name="strTVA_N"></param>
        /// <param name="strTVA_N1"></param>
        /// <param name="anneeSupp"></param>
        public void IncComptTVA(EFDbContext _context, decimal? id, decimal? strTVA_N, int strTVA_N1, int? anneeSupp)
        {
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            int annee = DateTime.Now.Year;
            string szSQL = $" SELECT * FROM TVA_TALENT_COMPTEUR ";
            szSQL += $" WHERE TVAT_ANNE > {annee - 2} and soci_code='{SocieteCode}'";
            List<VMTVA_Talent_Compteur> lstTVA_TALENT = _context.Database.SqlQuery<VMTVA_Talent_Compteur>(szSQL).ToList();
            VMTVA_Talent_Compteur tva_Tale_CptAnneeCourante = null;
            VMTVA_Talent_Compteur tva_Tale_CptAnneePrece = null;
            if (lstTVA_TALENT.Any())
            {//Annee courante
                tva_Tale_CptAnneeCourante = IncrementeCptTVATale(_context, lstTVA_TALENT, id, strTVA_N, annee);
            }
            else
            {
                tva_Tale_CptAnneeCourante = AjoutTva_Talent_Compteur(_context, id, annee, strTVA_N);
            }
            //assusjetti si montant perçu superieur ou egal a dPlafondAnneeEnCours   
            int dPlafondAnneeEnCours = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPlafondTVAAnneeEnCours).ToIntValue();
            if (tva_Tale_CptAnneeCourante.TVAT_MONT.GetDecimalValue() >= dPlafondAnneeEnCours && tva_Tale_CptAnneeCourante.TVAT_DATE == null)
            {
                DateTime upDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 01);
                updateDateTva_Tale_Cptr(_context, tva_Tale_CptAnneeCourante, upDate);
            }
            //annee precedente
            tva_Tale_CptAnneePrece = IncrementeCptTVATale(_context, lstTVA_TALENT, id, strTVA_N1, annee - 1);
            int dPlafondAnneePrecedente = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPlafondTVAAnneePrecedente).ToIntValue();
            if (tva_Tale_CptAnneePrece.TVAT_MONT.GetDecimalValue() >= dPlafondAnneePrecedente && tva_Tale_CptAnneePrece.TVAT_DATE == null)
            {
                DateTime upDate = new DateTime(DateTime.Now.Year, 01, 01);
                updateDateTva_Tale_Cptr(_context, tva_Tale_CptAnneeCourante, upDate);
            }
            //' NBA le 16/09/2013 fiche 1728
            VMTalent tTalent = GetTalent(_context, id.GetDecimalValue());
            if (string.IsNullOrEmpty(tTalent.TALE_NUME_IDEN_TVA))
            {
                DateTime upDate = new DateTime(DateTime.Now.Year, 01, 01);
                updateDateTva_Tale_Cptr(_context, tva_Tale_CptAnneeCourante, upDate);
            }

        }

        private void updateDateTva_Tale_Cptr(EFDbContext _context, VMTVA_Talent_Compteur tva_Tale_Cpt, DateTime TVAT_DATE)
        {
            string sqlUpdate = " Update TVA_TALENT_COMPTEUR ";
            sqlUpdate += $" set TVAT_DATE= '{TVAT_DATE.ToSqlDate()}' ";
            sqlUpdate += $" where TVAT_ID= {tva_Tale_Cpt.TVAT_ID} ";
            int nbrupdate = _context.Database.ExecuteSqlCommand(sqlUpdate);
        }

        private VMTVA_Talent_Compteur IncrementeCptTVATale(EFDbContext _context, List<VMTVA_Talent_Compteur> lstTVA_TALENT, decimal? id, decimal? strTVA, int annee)
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser);
            VMTVA_Talent_Compteur vmTva = lstTVA_TALENT.FirstOrDefault(e => e.TALE_ID == id && e.TVAT_ANNE == annee);
            if (vmTva != null)
            {
                decimal montSum = ((vmTva.TVAT_MONT.GetDecimalValue() + strTVA.GetDecimalValue()) < 0) ? 0 : vmTva.TVAT_MONT.GetDecimalValue() + strTVA.GetDecimalValue();
                string montantSum = montSum.ToString().Replace(",", ".");
                string sqlUpdate = " Update TVA_TALENT_COMPTEUR ";
                sqlUpdate += $" set TVAT_MONT= {montantSum.ToSqlValue()} ";
                sqlUpdate += $" where TVAT_ID= {vmTva.TVAT_ID} ";
                int nbrupdate = _context.Database.ExecuteSqlCommand(sqlUpdate);

            }
            else
            {
                vmTva = AjoutTva_Talent_Compteur(_context, id, annee, strTVA);
            }
            return vmTva;
        }

        private VMTVA_Talent_Compteur AjoutTva_Talent_Compteur(EFDbContext _context, decimal? id, int annee, decimal? strTVA)
        {
            string sqlInsert = " INSERT INTO TVA_TALENT_COMPTEUR (TALE_ID,SOCI_CODE,TVAT_ANNE,TVAT_MONT) ";
            sqlInsert += $" VALUES({id} , '{SocieteCode}', {annee} , {strTVA.ToSqlValue()})";
            int nbrInsert = _context.Database.ExecuteSqlCommand(sqlInsert);
            //MCA 08/11/2017 : order by : important => dans les cas de IncComptTVA : si la liste est vide on insert un element 
            //puis on le récupére le dérnier inséré .
            TVA_Talent_Compteur tvaTalent = _context.TVA_Talent_Compteur.OrderByDescending(e => e.TVAT_ID).FirstOrDefault();
            VMTVA_Talent_Compteur vmTva = _mappingContext.GetViewModel<TVA_Talent_Compteur, VMTVA_Talent_Compteur>(tvaTalent);
            return vmTva;
        }

        public void HistoriseTransfereTalent_Query(EFDbContext _context, string PseudoNom, string PseudoPren, string SocieteEmettrice, string SocieteReceptrice, string AgentSociEmettrice)
        {
            string ChaineSQL = "INSERT INTO dbo.HISTORIQUE_TRANSFERE (TALE_PSEU_NOM,TALE_PSEU_PREN, SOCI_CODE, AGENT_SOCI_ORIG, HIST_TRAN_DATE, SOCI_CODE_RECE, AGENT_SOCI_RECE) ";
            ChaineSQL += $"VALUES ('{PseudoNom.FormatSql()}','{ PseudoPren.FormatSql() }','{SocieteEmettrice }', '{ AgentSociEmettrice }','{DateTime.Now.ToSQLFormat()}','{ SocieteReceptrice }',null)";
            _context.Database.ExecuteSqlCommand(ChaineSQL);
        }

        public void MajDateTransfertTalent(EFDbContext _context, decimal IdTalent)
        {
            //MMA 13/03/2017 : GETDATE() retourne la date du jour coté SQL server.
            string szSQL = $"UPDATE dbo.TALENT SET TALE_DATE_TRAN=GETDATE() WHERE TALE_ID ={IdTalent}";
            _context.Database.ExecuteSqlCommand(szSQL);
        }

        public void DeleteHistoriqueTransfert(int itemId)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Historique_Transfere item = _context.Historique_Transfere.FirstOrDefault(i => i.HIST_TRAN_ID == itemId);
                if (item == null)
                    return;
                _context.Historique_Transfere.Remove(item);
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Talent item = _context.Talent.FirstOrDefault(i => i.TALE_ID == id);
                if (item == null)
                    return;
                _context.Talent.Remove(item);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Retourne l'historique de transfert.
        /// </summary>
        public List<VMHistorique_Transfere> GetHistoriqueTransfert(string nom, string prenom)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string str = "";
                List<Historique_Transfere> lstModel = null;
                if (string.IsNullOrEmpty(prenom))
                    lstModel = _context.Historique_Transfere.Where(h => h.TALE_PSEU_NOM.ToUpper() == nom.ToUpper() && (h.TALE_PSEU_PREN == "" || h.TALE_PSEU_PREN == null)).ToList();
                else
                    lstModel = _context.Historique_Transfere.Where(h => h.TALE_PSEU_NOM.ToUpper() == nom.ToUpper() && h.TALE_PSEU_PREN.ToLower() == prenom.ToLower()).ToList();

                List<VMHistorique_Transfere> lstViewModel = null;
                lstViewModel = _mappingContextList.GetListViewModel<Historique_Transfere, VMHistorique_Transfere>(lstModel, autoFilterBySociete: false).ToList();

                return lstViewModel;
            }
        }

        private List<VMTVA_Talent_Compteur> getHistoriqueTVA(string sociCode, decimal talentId)
        {
            List<VMTVA_Talent_Compteur> lst = new List<VMTVA_Talent_Compteur>();
            using (EFDbContext _context = new EFDbContext())
            {
                var tvat = _context.TVA_Talent_Compteur.Where(t => t.TALE_ID == talentId && t.SOCI_CODE == sociCode).ToList();
                if (tvat == null || tvat.Any() == false)
                    return lst;
                // tvat = tvat.FindAll(t => t.TALE_ID == talentId && t.SOCI_CODE == sociCode);
                lst = _mappingContextList.GetListViewModel<TVA_Talent_Compteur, VMTVA_Talent_Compteur>(tvat);
                return lst;
            }
        }


        /// <summary>
        /// Génère le commentaire d'adresse Talent.
        /// </summary>
        /// <param name="statusCode"></param>
        /// <param name="agen_code"></param>
        /// <param name="assi_code"></param>
        /// <returns></returns>
        public string GetAdresseComment(string oldComment, string statusCode, string agen_code, string assi_code, string agent_prct)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string status = _context.Statut_Talent?.FirstOrDefault(s => s.STAT_TALE_CODE == statusCode)?.STAT_TALE_LIBE;
                string comment = comment = $"{agen_code} {((statusCode == "DCD" || statusCode == "PAG") ? agent_prct : assi_code)} {status}";
                if (string.IsNullOrEmpty(oldComment) || oldComment.Length < 26)
                    oldComment = "";
                else oldComment = oldComment.Substring(25);

                return $"{comment.PadRight(25, ' ')}{oldComment}";
            }
        }

        //public VMTalent TalentDescription(decimal? talentId)
        //{
        //    return GetTalent(talentId.GetDecimalValue());
        //}

        [StiMethodAttribute(STIClass = "STITalent", Vb6Function = "TalentDescription")]
        public string TalentDescription(string id,
            ref string agent, ref string assist, ref string compta, ref string presse,
            ref string Nom, ref string DCD, ref string Prenom, ref string ResiFra,
            ref string Consignes, ref string MotCle, ref string RIB, ref string NomBanque,
            ref string Effectif, ref string Civilite, ref string AgentAutre1, ref string AgentAutre2,
            ref string PctAgentRef, ref string PctAgentAutre1, ref string PctAgentAutre2,
            ref string NomPatroSignataire, ref string PrenomPatroSignataire, ref string ModeReglement,
            ref string OeuvreRegr, ref string SupChap, ref string Iban, ref string Bic)
        {
            string strRetour = "";
            VMTalent talent = GetTalent(id.GetDecimalValue());


            if (talent != null)
            {
                strRetour = talent.TALE_PSEU_NOM.ToUpper() + " " + talent.TALE_PSEU_PREN +
                              ((talent.TALE_DCD == "O") ? " (Décédé)" : "") + "";

                agent = talent.AGEN_CODE;

                AgentAutre1 = talent.TALE_AGEN_AUT1;

                AgentAutre2 = talent.TALE_AGEN_AUT2;

                PctAgentRef = talent.TALE_AGEN_REFE_PCT.ToString();

                PctAgentAutre1 = talent.TALE_AGEN_PCT1.ToString();

                PctAgentAutre2 = talent.TALE_AGEN_PCT2.ToString();

                assist = talent.ASSI_CODE;

                compta = talent.COMP_CODE;

                presse = talent.PRES_CODE;

                Civilite = talent.CIVI_CODE;

                Nom = talent.TALE_PSEU_NOM.ToUpper();

                Prenom = talent.TALE_PSEU_PREN;

                DCD = talent.TALE_DCD;

                ResiFra = talent.TALE_RESI_FRAN;

                Consignes = talent.TALE_CONS;

                MotCle = talent.TALE_CODE;

                RIB = talent.TALE_BANC_RIB;

                NomBanque = talent.TALE_BANC_NOM;

                Effectif = talent.TALE_REPR;

                NomPatroSignataire = talent.TALE_NOM;

                PrenomPatroSignataire = talent.TALE_PREN;

                ModeReglement = talent.TALE_MODE_REGL;

                OeuvreRegr = talent.TALE_REGR_OEUV;

                SupChap = talent.TALE_SUPR_CHAP;

                Iban = talent.TALE_BANC_IBAN;

                Bic = talent.TALE_BANC_BIC;
            }
            else
            {
                strRetour = "";
            }

            return strRetour;
        }

        public void AjoutTalent(EFDbContext _context, VMTalent tTalent, VMSociete tSociete, bool forcage, string repTalent, List<string> MotSigniCorr, List<string> MotSigniFisc, bool btransfert, decimal newTalentID, bool ajout = true)
        {
            /* MotSigniCorr = new List<string>();
             MotSigniFisc = new List<string>();*/
            VMAdresse AdresseCorr = tTalent.TALE_ADRE_CORR;
            VMAdresse AdresseFisc = tTalent.TALE_ADRE_FISC;


            ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);
            ServiceTalentArchive serviceTalentArchive = new ServiceTalentArchive(CurrentUser);

            decimal origTalentId = tTalent.TALE_ID;
            //Recup info nouvelle société : passée en paramètre.
            //Dim ttalentarchive2 As TalentArchive
            Talent rec1Talent = new Talent();

            // signalétique générale
            tTalent.TALE_ID = newTalentID;
            tTalent.TALE_PSEU_NOM = tTalent.TALE_PSEU_NOM.ToUpper()?.Trim();
            tTalent.TALE_PSEU_PREN = tTalent.TALE_PSEU_PREN?.Trim();
            tTalent.TALE_NOM = tTalent.TALE_NOM?.Trim();
            tTalent.TALE_PREN = tTalent.TALE_PREN?.Trim();
            tTalent.TALE_NOM_MARI = tTalent.TALE_NOM_MARI?.Trim();
            if (tSociete.SOCI_CHQ_BQ_TALE == "N")
                tTalent.TALE_CHQ_DIRE_BQ = "N";
            if (ajout)
            {
                string codeTalent = "";
                if (string.IsNullOrEmpty(tTalent.TALE_CODE))
                {
                    bool motCleOk = CreationMotCleComptable(tTalent.TALE_PSEU_NOM, tTalent.TALE_PSEU_PREN, tTalent.TALE_SEXE, out codeTalent, _context);
                    if (string.IsNullOrEmpty(codeTalent) == false)
                        tTalent.TALE_CODE = codeTalent;
                }
                tTalent.TALE_DATE_CREA = DateTime.Now;
            }
            tTalent.TALE_DATE_MODI = DateTime.Now;
            //******************* Enregistrer le talent:
            if (ajout)
            {
                rec1Talent = GetModelForInsert<VMTalent, Talent>(_context, tTalent);
                rec1Talent.TALE_ID = newTalentID;
                
            }
            else
            {
                if (btransfert)
                {
                    // Transfert vers un talent qui existe déjà dans la société réceptrice :
                    // tTalent est une copie du talent de la société émettrice, et GetModelForUpdate
                    // recopie toutes ses propriétés. Sans ce bloc, la date de création du talent
                    // récepteur était écrasée par celle du talent émetteur (voire vidée si celle-ci était nulle).
                    // On conserve donc la date de création d'origine du talent récepteur.
                    DateTime? dateCreaRecepteur = _context.Talent
                        .Where(t => t.TALE_ID == newTalentID)
                        .Select(t => t.TALE_DATE_CREA)
                        .FirstOrDefault();
                    tTalent.TALE_DATE_CREA = dateCreaRecepteur ?? DateTime.Now;
                }
                rec1Talent = GetModelForUpdate<VMTalent, Talent>(_context, tTalent, t => t.TALE_ID == newTalentID);
                
            }
            //******************************************
            ServiceRefEntities serviceRefEntities = new ServiceRefEntities();
            serviceRefEntities.SaveTalentSports(_context, newTalentID, tTalent.TALE_SPOR, tSociete.SOCI_CODE);
            serviceRefEntities.SaveTalentLangues(_context, newTalentID, tTalent.TALE_LANG, tSociete.SOCI_CODE);
            if (tTalent.TALE_TVA_BOOL)
                serviceRefEntities.MajTVA(_context, newTalentID, tTalent.TALE_COMP_TVA_M, tTalent.TALE_COMP_TVA_N, tSociete.SOCI_CODE);
            //if( tTalent.CompteurModifie)
            // Then MajTVA tTalent.Id, tTalent.CompteurTVAn, tTalent.CompteurTVAn1, CStr(tTalent.societe)


            AdresseCorr.TALE_ID = AdresseFisc.TALE_ID = newTalentID;
            serviceAdresse.EnregistreAdresses(_context, repTalent, newTalentID, AdresseCorr, AdresseFisc, MotSigniCorr, MotSigniFisc, tTalent.SOCI_CODE);


            if (forcage)
                CreeIncidentMod(_context, CurrentUser.UserLogin, $" Le talent n° { origTalentId} a été forcé par l'opérateur : { CurrentUser.UserLogin}");

            //'Ajout d'un talent archive

            // 'NBA Si Nom Prénom du talent n'existe pas dans Gda on le crée
            // MCA 25/04/2018 : on cas de modif de prenom, le talnt archive est null donc il va générer un autre talent 
            // archive, d'ou la duplication des talents 
            // Talent_Archive tTalentArchive = serviceTalentArchive.ChercheTalentGdaparNomPrenomTalentGdm(tTalent.TALE_PSEU_NOM, tTalent.TALE_PSEU_PREN, base.SocieteCode);
            // Transfert : la fiche GDA doit être créée (ou retrouvée) dans la société RÉCEPTRICE (tSociete),
            // et non dans la société de l'utilisateur connecté (SocieteCode = société émettrice lors d'un transfert).
            // Hors transfert, tSociete est la société de l'utilisateur : le comportement est inchangé.
            // En transfert vers un talent existant (ajout = false), on crée aussi la fiche GDA si elle manque.
            if (ajout || btransfert)
            {
                string societeArchive = tSociete.SOCI_CODE;
                Talent_Archive tTalentArchive = _context.Talent_Archive.FirstOrDefault(a => a.TALE_ID == newTalentID && a.SOCI_CODE == societeArchive);

                if (tTalentArchive == null)
                    tTalentArchive = new Talent_Archive();
                //http://nbconseil-helpdesk.com/cockpit/tickets/edit/386
                tTalentArchive.TALE_ID = newTalentID;
                tTalentArchive.TALE_ARCH_OPER_CODE = tTalent.TALE_OPER_CODE;
                tTalentArchive.TALE_ARCH_DATE_MODI = DateTime.Now;
                tTalentArchive.TALE_ARCH_STAT = CST_Common.STI_OUI;
                if (tTalentArchive.TALE_ARCH_ID == 0)
                {
                    //Call cTalentArchive.recListeTalentsArchive(tTalent.societe)
                    tTalentArchive.TALE_ARCH_ID = ServiceIdentification.IdentifiantTalentArchive(_context, societeArchive);
                    tTalentArchive.TALE_ARCH_NOM = tTalent.TALE_PSEU_NOM.ToUpper();
                    tTalentArchive.TALE_ARCH_PREN = tTalent.TALE_PSEU_PREN;
                    tTalentArchive.SOCI_CODE = societeArchive;
                    tTalentArchive.TALE_ARCH_AUTO = CST_Common.STI_OUI;
                    tTalentArchive.TALE_ARCH_INDX = 1;
                    tTalentArchive.TALE_ARCH_DATE_CREA = DateTime.Now;
                    _context.Talent_Archive.Add(tTalentArchive);
                }
                else
                {
                    //Call cTalentArchive.recListeTalentsArchive(tTalent.societe)
                    //   Call cTalentArchive.SeplacersurTalentGda(CDbl(tTalentArchive.Id));
                    _context.Set<Talent_Archive>().Attach(tTalentArchive);
                }
            }
        }

        public void CreeIncidentMod(EFDbContext _context, string OperCode, string LibeIncident)
        {
            var icdent = new Incident();
            icdent.INCI_OPER_CODE = OperCode;
            icdent.INCI_LIBE = LibeIncident.FormatSql();
            icdent.INCI_DATE = DateTime.Now;
            //  szSQL = "INSERT INCIDENT  (INCI_OPER_CODE,INCI_LIBE,INCI_DATE) VALUES ('" & _
            // OperCode & "','" & FormatSql(LibeIncident) & "','" & Now & "')";
            _context.Incident.Add(icdent);
        }

        private bool MotCleComptableValide(EFDbContext _context = null, string code = "")
        {
            if (string.IsNullOrEmpty(code))
                return false;
            if (_context == null)
            {
                using (EFDbContext ctx = new EFDbContext())
                {
                    return ctx.Talent.Any(t => t.TALE_CODE == code) == false;
                }
            }
            return _context.Talent.Any(t => t.TALE_CODE == code) == false;
        }
        public bool CreationMotCleComptable(string Nom, string Prenom, string Sexe, out string MotCle, EFDbContext _context = null)
        {
            // renvoi true si mot clé OK, false si existe déjà
            string strMotCle = "";
            string strSQL = "";

            if (Sexe != CST_Common.STI_SOCIETE)
            {
                string prenomFormat = FormatMotCle(Prenom, 2);
                if (Nom.TesteChaineAlphaNum().Length >= 9)
                    strMotCle = FormatMotCle(Nom, 9) + prenomFormat;
                else
                    strMotCle = Nom.TesteChaineAlphaNum() + prenomFormat;
            }
            else
            {
                if (Nom.ElimineAccents().TesteChaineAlphaNum().Length >= 11)
                    strMotCle = FormatMotCle(Nom, 11);
                else
                    strMotCle = Nom.ElimineAccents().TesteChaineAlphaNum();
            }

            //Vérifier l'existance du code!
            strSQL = $"SELECT Count(*) FROM Talent WHERE TALE_CODE='{ strMotCle }' and soci_code='{CurrentUser.UserSocieteLoginCode }'";

            int existantCount = 0;
            if (_context == null)
            {
                using (EFDbContext ctx = new EFDbContext())
                {
                    existantCount = ctx.Database.SqlQuery<int>(strSQL).ToList().FirstOrDefault();
                }
            }
            else
            {
                existantCount = _context.Database.SqlQuery<int>(strSQL).ToList().FirstOrDefault();
            }

            MotCle = strMotCle;
            return existantCount <= 0;
        }


        private string FormatMotCle(string input, int index)
        {
            string output = input.ElimineAccents().TesteChaineAlphaNum();
            if (output.Length > index)
            {
                output = output.Remove(index);
            }
            else if (output.Length < index)
            {
                output = "";
            }
            return output;
        }
        //public List<VMTalent> Liste(string strSociete, string strFiltre = "", string strCritere = "", string strTri = "TALE_NOM",
        //                        string strSens = "ASC", string strSelectionAgent = "", string strListeId = "", VMTalent tDoublon = null, string strSelectionOeuvre = "",
        //                       string strSelectionAffaire = "", string strSuperStatut = BST_Talents.STI_TALENT_MANDANTS)
        public List<VMTalent> Liste(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");

                FilterDescriptor filter = dsRequest.GetFilterByFieldName("TALE_PSEU_NOM");
                string strRecherche = "";
                if (filter != null)
                {
                    strRecherche = FiltreTalent(filter.Value.GetStringValue(), "pseudo");
                    dsRequest.RemoveFilter(filter);
                }

                // Plus de jointure sur TALENT_ARCHIVE : TALE_ARCH_ID n'est pas une colonne de l'entité Talent (jamais lu ici)
                // et un talent ayant plusieurs archives apparaissait plusieurs fois dans la liste.
                strSQLSelect.AppendLine("SELECT Talent.*");
                //  strSQLSelect.AppendLine("SELECT Talent.TALE_ID, Talent.CIVI_CODE, Talent.TALE_PSEU_NOM,");
                //  strSQLSelect.AppendLine("Talent.TALE_PSEU_PREN,Talent.AGEN_CODE,TALE_AGEN_AUT1,TALE_AGEN_AUT2,ASSI_CODE ,PRES_CODE ,");
                //  strSQLSelect.AppendLine("COMP_CODE,Talent.STAT_TALE_CODE,Talent.TALE_RESI_FRAN,Talent.SITU_FAMI_CODE,");
                // strSQLSelect.AppendLine("CONVERT(char(10),Talent.TALE_DATE_CREA,103), Talent.TALE_NOM,Talent.TALE_PREN,Talent.TALE_NOM_MARI,TALE_TRAN_WEB,TALE_REGR_OEUV,TALE_SUPR_CHAP,TALE_ARCH_ID,Talent.SOCI_CODE ");

                strSQLFrom.AppendLine(" FROM Talent");

                strSQLWhere.AppendLine(critere.ToSqlClause<VMTalent>());
                //strSQL += " WHERE 1 =1 ";
                if (string.IsNullOrEmpty(SocieteCode) == false)
                {
                    strSQLWhere.AppendLine($" AND Talent.SOCI_CODE = '{ SocieteCode }' ");
                }
                if (string.IsNullOrEmpty(strRecherche) == false)
                {
                    strSQLWhere.AppendLine($" AND  {strRecherche} ");
                }

                if (critere.CritereItemId != null || critere.CritereItemCode != null)
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListTalentOeuvre:
                            strSQLWhere.AppendLine($" AND Talent.TALE_ID in (SELECT TALE_ID FROM Affaire WHERE OEUV_ID = { critere.CritereItemId })");
                            break;
                        case EnumListMode.ListTalentAgent:
                            strSQLWhere.AppendLine($" AND (Talent.AGEN_CODE='{ critere.CritereItemCode }' ");
                            strSQLWhere.AppendLine($" OR Talent.TALE_AGEN_AUT1='{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($" OR Talent.TALE_AGEN_AUT2='{critere.CritereItemCode}') ");
                            break;
                        case EnumListMode.ListTalentAffaire:
                            // pour consommé le service list dan sce mode, il faut passer  Affaire.TALE_ID
                            strSQLWhere.AppendLine($" AND Talent.TALE_ID = { critere.CritereItemId}");
                            break;
                        case EnumListMode.ListTalentDoublons:
                            //if (string.IsNullOrEmpty(tDoublon?.TALE_PSEU_NOM) == false)
                            //{
                            //    string valSS = string.IsNullOrEmpty(tDoublon?.TALE_NUM_SS) == false ? $" AND (TALE_NUM_SS='{ tDoublon.TALE_NUM_SS }')" : " AND Talent.TALE_ID=0 ";
                            //    strSQL = $"{strSQL} {valSS}";
                            //}
                            break;
                    }
                }
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                List<Talent> lstModel;
                if (critere.CriterePage != null && critere.CriterePageSize != null)
                {
                    // Pagination, tri et filtres de colonne faits par SQL Server :
                    // seules les lignes de la page demandée sont lues et converties (avant : toute la table)
                    TalentRequeteSql requete;
                    if (!TalentRequeteSql.TryCreer(dsRequest, out requete))
                        throw new InvalidOperationException("Tri ou filtre de la liste des talents non traduisible en SQL");

                    int taillePage = Math.Max(1, critere.CriterePageSize.Value);
                    int numeroPage = Math.Max(1, critere.CriterePage.Value);
                    string sqlSousRequete = $" FROM ( {sqlDb} ) AS Q {requete.Where} ";

                    critere.CritereTotalPage = _context.Database.SqlQuery<int>($"SELECT COUNT(*) {sqlSousRequete}", requete.CreerParametres()).Single();
                    lstModel = _context.Talent.SqlQuery(
                        $"SELECT Q.* {sqlSousRequete} ORDER BY {requete.OrderBy} OFFSET @pDecalage ROWS FETCH NEXT @pTaillePage ROWS ONLY",
                        requete.CreerParametres((numeroPage - 1) * taillePage, taillePage)).ToList();
                }
                else
                {
                    lstModel = _context.Talent.SqlQuery(sqlDb).ToList();
                }
                List<VMTalent> lstViewModel = _mappingContextList.GetListViewModel<Talent, VMTalent>(lstModel);
                return lstViewModel;
            }
        }

        /// <summary>
        /// List item simple pour combo et autocomplete
        /// </summary>
        /// <returns></returns>
        public List<VMSelectItem> ListeSimple()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string sqlDb = "SELECT CAST(TALE_ID As VARCHAR) AS ItemCode, ISNULL(TALE_PSEU_NOM, '') + CASE WHEN ISNULL(TALE_PSEU_PREN, '') = '' THEN '' ELSE ' ' + TALE_PSEU_PREN END AS ItemLabel ";
                sqlDb += $" FROM TALENT WHERE SOCI_CODE='{SocieteCode}'";
                sqlDb += "  ORDER BY ItemLabel";
                List<VMSelectItem> lstViewModel = _context.Database.SqlQuery<VMSelectItem>(sqlDb).ToList();
                return lstViewModel;
            }
        }
        /// <summary>
        /// List item contenant le pseudonom et le pseudoprenom des Talents 
        /// </summary>
        /// <param name="sociCode">
        /// si le sociCode n'est pas renseigné alors on recupere les talent des sociétés ayant le sociCode = 003 (pour popup ListCompteurSansCompteRecent)
        /// si le sociCode est renseigné alors on recupere les talent de la société conscernée (pour popup ListRemuSuppParTalent)
        /// </param>
        /// <returns></returns>
        public List<VMSelectItem> ListePseuNomPren(string sociCode = "")
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string sqlDb = "SELECT CAST(TALE_ID As VARCHAR) AS ItemCode,  ISNULL(TALE_PSEU_NOM, '')  + CASE WHEN ISNULL(TALE_PSEU_PREN, '') = '' THEN '' ELSE ' ' + TALE_PSEU_PREN END AS ItemLabel ";
                sqlDb += " FROM TALENT ";
                if (string.IsNullOrEmpty(sociCode))
                {
                    sqlDb += " WHERE SOCI_CODE<>'003'";
                }
                else
                {
                    sqlDb += $" WHERE SOCI_CODE='{sociCode}'";
                }
                sqlDb += "  ORDER BY TALE_PSEU_NOM";
                List<VMSelectItem> lstViewModel = _context.Database.SqlQuery<VMSelectItem>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        private string FiltreTalent(string strTexte, string strCritere)
        {
            string strFind = "";
            if (!string.IsNullOrEmpty(strTexte))
            {
                if (strCritere == "pseudo")
                {
                    strFind += " ( " + ("Talent.TALE_PSEU_NOM").ElimineAccentSQL() + " like '%" + strTexte.FormatSql().ElimineAccents() + "%' )";
                }
            }
            return strFind;
        }


        public int RechercheDesDoublons(VMAdresse adresseCorr, VMAdresse adresseFisc, ref List<string> ListeMotSigniCorresp, ref List<string> ListeMotSigniFisc, bool ModifComptable, bool ModifCommCV)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                if (ModifComptable && ModifCommCV == false)
                    return 0; // Créer l'adresse quand même


                int nbrDoubCorr = 0, nbrDoubFisc = 0;
                ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);
                var ListeIdTalentAdresseCorresp = serviceAdresse.TestCreeMotSigniAdre(_context, adresseCorr, out ListeMotSigniCorresp, TypeComparaison: "TALENT");
                var ListeIdTalentAdresseFisc = serviceAdresse.TestCreeMotSigniAdre(_context, adresseFisc, out ListeMotSigniFisc, TypeComparaison: "TALENT");
                nbrDoubCorr = ListeIdTalentAdresseCorresp == null ? 0 : ListeIdTalentAdresseCorresp.Count;
                nbrDoubFisc = ListeIdTalentAdresseFisc == null ? 0 : ListeIdTalentAdresseFisc.Count;

                return nbrDoubCorr + nbrDoubFisc;// existent doublons si somme > 0
            }
        }


        public Tuple<bool, string> TransfertCV(string newSociete, decimal IdTalentSocieteReceptrice, string CodeOperateur, decimal IdTalentSocieteOrigine)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        VMTalent tTalent = GetTalent(IdTalentSocieteOrigine);
                        ServiceReferenceCv serviceCvDistinction = new ServiceReferenceCv(CurrentUser);
                        ServiceDistinctions serviceTalentDistinctions = new ServiceDistinctions(CurrentUser);
                        ServiceTalentSpecialites serviceTalentSpecialites = new ServiceTalentSpecialites(CurrentUser);
                        bool b1, b2 = false; // NON utils pour cet appel de la méthode
                        List<VMReference_CV> ListeRefCv = serviceCvDistinction.ListeReference(tTalent.TALE_ID, SocieteCode, Rafraichissement: out b1, Repris: out b2);
                        foreach (VMReference_CV tReference in ListeRefCv)
                        {
                            tReference.SOCI_CODE = newSociete;
                            tReference.TALE_ID = IdTalentSocieteReceptrice;
                            // tReference.RECV_ID = 0;
                            tReference.RECV_REPR = CST_Common.STI_OUI;
                            tReference.RECV_OPER_CODE = CodeOperateur;
                            tReference.RECV_DATE_CREA = DateTime.Now;
                            tReference.RECV_DATE_MODI = DateTime.Now;
                            if (tReference.RECV_ORIG == "A")
                            {
                                // VMAffaire tAffaire = new VMAffaire();
                                //tAffaire = serviceAffaire.GetAffaire(tReference.AFFA_ID.Value);
                                decimal? oeuvreAff = _context.Affaire?.FirstOrDefault(a => a.AFFA_ID == tReference.AFFA_ID.Value && a.SOCI_CODE == SocieteCode)?.OEUV_ID;
                                tReference.OEUV_ID = oeuvreAff;
                                tReference.RECV_ORIG = "O";
                                tReference.AFFA_ID = null;
                            }
                            serviceCvDistinction.ReferenceTransfereCV(_context, tReference);
                        }
                        //'Distinction
                        List<VMDistinction> recDistinction = serviceTalentDistinctions.Liste(EnumListMode.ListDistinctionTalent, tTalent.TALE_ID);
                        if (recDistinction != null && recDistinction.Any())
                        {
                            foreach (VMDistinction tDistinction in recDistinction)
                            {
                                tDistinction.DIST_DATE_CREA = DateTime.Now;
                                tDistinction.DIST_DATE_MODI = DateTime.Now;
                                tDistinction.DIST_OPER_CODE = CodeOperateur;
                                tDistinction.SOCI_CODE = newSociete;
                                tDistinction.TALE_ID = IdTalentSocieteReceptrice;
                                //tDistinction.DIST_ID = 0;
                                serviceCvDistinction.DistinctionTransfereCV(_context, tDistinction);
                            }
                        }
                        // 'Specialite
                        //'recup des specialites talent
                        List<VMSpecialite_Talent> recSpecialite = serviceTalentSpecialites.Liste(tTalent.TALE_ID);
                        if (recSpecialite != null && recSpecialite.Any())
                        {
                            foreach (VMSpecialite_Talent tSpecialite in recSpecialite)
                            {
                                tSpecialite.SPTA_DATE_CREA = DateTime.Now;
                                tSpecialite.SPTA_DATE_MODI = DateTime.Now;
                                tSpecialite.SPTA_OPER_CODE = CodeOperateur;
                                tSpecialite.TALE_ID = IdTalentSocieteReceptrice;
                                //tSpecialite.SPTA_ID = 0;
                                serviceTalentSpecialites.SpecialiteTransfereCV(_context, tSpecialite, newSociete);
                            }
                        }
                        string strSqlUpdate = $"update TALENT SET TALE_PARC_PROF=(select TALE_PARC_PROF From Talent where tale_id='{ IdTalentSocieteOrigine}'), ";
                        strSqlUpdate += $"TALE_SIGN_LIBR=(select TALE_SIGN_LIBR From Talent where tale_id='{ IdTalentSocieteOrigine }') ";
                        strSqlUpdate += $"where TALE_ID='{ IdTalentSocieteReceptrice }'";
                        _context.Database.ExecuteSqlCommand(strSqlUpdate);
                        //FIN TRANSACTION
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
                        return Tuple.Create(true, NeoMessages.GetString("Talent_Talent_Transfert_SUCCESS_TRANSFERT"));
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        return Tuple.Create(false, NeoMessages.GetString("Talent_Talent_Transfert_ERROR_TRANSFERT", "Cv talent"));
                    }
                }
            }
        }
        public VMTalent GetTalentByNomEtPrenom(string nom, string prenom)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                decimal? idTalent = null;
                List<Talent> listModel = _context.Talent.ToList();

                switch (SocieteCode)
                {
                    case "001":
                    case "002":
                        listModel = listModel
                            .Where(t => t.TALE_PSEU_NOM.ElimineAccents().ToLower() == nom.ElimineAccents().ToLower()
                            && (t.SOCI_CODE == "001" || t.SOCI_CODE == "002")).ToList();

                        break;

                    default:
                        listModel = listModel.Where(t => t.TALE_PSEU_NOM.ElimineAccents().ToLower() == nom.ElimineAccents().ToLower()
                            && t.SOCI_CODE == SocieteCode).ToList();

                        break;

                }


                if (string.IsNullOrEmpty(prenom) == false)
                {
                    idTalent = listModel.FirstOrDefault(t => t.SOCI_CODE == SocieteCode && t.TALE_PSEU_PREN.ElimineAccents().ToLower() == prenom.ElimineAccents().ToLower())?.TALE_ID;
                }
                else
                {
                    idTalent = listModel.FirstOrDefault(t => t.SOCI_CODE == SocieteCode)?.TALE_ID;
                }
                return GetTalent(idTalent.GetDecimalValue());

            }
        }
        public string GetTalentFullName(decimal? idTalent)
        {
            if (idTalent == null)
                return "";

            using (EFDbContext _context = new EFDbContext())
            {
                string strSql = $"SELECT TALE_PSEU_NOM +' '+TALE_PSEU_PREN FROM TALENT WHERE TALE_ID='{idTalent}'";
                string fullName = _context.Database.SqlQuery<string>(strSql).FirstOrDefault();
                return fullName;
            }
        }

        public Tuple<bool, bool> PeutModifierCompta()
        {
            bool bModifComptable = false;
            bool bModifCommCV = false;
            if (CurrentUser.DroitDomaines.Exists(d => d == CST_Droits.STI_DROIT_MAJ_COMPT) && !CurrentUser.DroitDomaines.Exists(droit => droit == CST_Droits.STI_DROIT_MAJ_REF)) //And ModeAffichage = maNormal Then
            {
                bModifComptable = true;
                bModifCommCV = false;
            }

            if (CurrentUser.DroitDomaines.Exists(d => d == CST_Droits.STI_DROIT_MAJ_MEMODEAL) && (!CurrentUser.DroitDomaines.Exists(d => d == CST_Droits.STI_DROIT_MAJ_REF)) && bModifComptable == false)
            {
                bModifComptable = false;
                bModifCommCV = true;
            }
            return Tuple.Create(bModifComptable, bModifCommCV);
        }
        public bool TalentExiste(decimal? idTalent)
        {
            if (idTalent == null)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Talent.Any(t => t.SOCI_CODE == SocieteCode && t.TALE_ID == idTalent);
            }
        }


        public List<VMSelectItem> GetTalentByTypeClause(string typeClause, decimal? idOeuvre)
        {

            string strSql = " SELECT DISTINCT (TA.TALE_PSEU_NOM + ' ' + TA.TALE_PSEU_PREN) AS ItemLabel,";
            strSql += " CAST(AF.TALE_ID AS VARCHAR) AS ItemCode ";
            strSql += " FROM CLAUSE CL ";
            strSql += " LEFT JOIN AFFAIRE AF ON AF.AFFA_ID = CL.AFFA_ID AND AF.SOCI_CODE = CL.SOCI_CODE ";
            strSql += " LEFT JOIN TALENT TA ON TA.TALE_ID = AF.TALE_ID AND TA.SOCI_CODE = AF.SOCI_CODE ";
            strSql += $" WHERE CL.TYCT_CODE = '{typeClause}' ";
            if (idOeuvre != null)
            {
                strSql += $" AND AF.OEUV_ID = '{idOeuvre}'";
            }
            strSql += " ORDER BY ItemLabel ";
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMSelectItem> listTalent = _context.Database.SqlQuery<VMSelectItem>(strSql).ToList();
                return listTalent;
            }
        }
        public List<VMSelectItem> GetTalentByCompteur(string idCompteur)
        {
            string strSql = " SELECT DISTINCT (TA.TALE_PSEU_NOM + ' ' + TA.TALE_PSEU_PREN) AS ItemLabel,";
            strSql += " CAST(AF.TALE_ID AS VARCHAR) AS ItemCode ";
            strSql += " FROM CLAUSE CL ";
            strSql += " LEFT JOIN AFFAIRE AF ON AF.AFFA_ID = CL.AFFA_ID AND AF.SOCI_CODE = CL.SOCI_CODE ";
            strSql += " LEFT JOIN TALENT TA ON TA.TALE_ID = AF.TALE_ID AND TA.SOCI_CODE = AF.SOCI_CODE ";
            strSql += $" WHERE CL.SOCI_CODE = '{SocieteCode}'";
            strSql += $" AND CL.CPTR_ID = {idCompteur}";
            strSql += " ORDER BY NOM_TALENT, ID_TALENT ";
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMSelectItem> listTalent = _context.Database.SqlQuery<VMSelectItem>(strSql).ToList();
                return listTalent;
            }
        }

        public List<VMTVA_Talent> ListeTVATalent(string colonneTri = "TVA_LIBE", string sensTri = "ASC")
        {
            string strSql = " SELECT TTVA_CODE,TTVA_TAUX,";
            strSql += " TTVA_LIBE,TTVA_CODE_TRAN,CONVERT(char(10), TTVA_DATE_TRAN,103) AS TTVA_DATE_TRAN,";
            strSql += " TTVA_SUPP, CONVERT(char(10), TTVA_SUPP_EFFE,103) AS TTVA_SUPP_EFFE,";
            strSql += " TTVA_TAUX, TTVA_DATE_TRAN,TTVA_SUPP_EFFE,TTVA_OPER_CODE,";
            strSql += " TTVA_DATE_CREA, TTVA_DATE_MODI ";
            strSql += " FROM TVA_Talent ";
            strSql += $" ORDER BY {colonneTri} {sensTri}";

            using (EFDbContext _context = new EFDbContext())
            {
                List<VMTVA_Talent> listTVATalent = _context.Database.SqlQuery<VMTVA_Talent>(strSql).ToList();
                return listTVATalent;
            }
        }
        public decimal? GetTauxTvaTalent(string codeTVA)
        {
            string strSql = $" SELECT TTVA_TAUX FROM TVA_TALENT WHERE TTVA_CODE ='{codeTVA}'";

            using (EFDbContext _context = new EFDbContext())
            {
                VMTVA_Talent itemTVATalent = _context.Database.SqlQuery<VMTVA_Talent>(strSql).ToList().FirstOrDefault();
                return itemTVATalent?.TTVA_TAUX;
            }
        }

        public VMTalent GetTalentByIdAndSoci(decimal idtalent, string codeSoci)
        {
            VMTalent talentVM = null;
            using (EFDbContext _context = new EFDbContext())
            {
                Talent model = _context.Talent.Where(t => t.TALE_ID == idtalent && t.SOCI_CODE == codeSoci)?.FirstOrDefault();
                if (model != null)
                    talentVM = _mappingContext.GetViewModel<Talent, VMTalent>(model);
            }
            return talentVM;
        }
        public List<VMTalent> ListeTalentARafraichir(string agentCode = "")
        {
            /*
'Pour qu'un CV parte sur le Web il faut que
'   certaine lignes du CV soient modifiées
'   le transfert du talent soit demandé
'   le talent soit représenté --> 03/2020 NON
'   le talent soit à l'effectif
' ou à l'essai--> 03/2020 NON
             */
            StringBuilder strSql = new StringBuilder(" SELECT DISTINCT REFERENCE_CV.TALE_ID,TALENT.TALE_PSEU_NOM ");
            strSql.Append(" FROM REFERENCE_CV ");
            strSql.Append(" LEFT JOIN TALENT ON TALENT.TALE_ID = REFERENCE_CV.TALE_ID ");
            strSql.Append($" WHERE REFERENCE_CV.SOCI_CODE ='{CurrentSociete.SOCI_CODE}'");
            strSql.Append($" AND NOT REFERENCE_CV.RECV_DATE_RAFR IS NULL ");
            strSql.Append($" AND TALENT.TALE_TRAN_WEB = '{CST_Common.STI_OUI}'");
            //strSql.Append($" AND TALENT.TALE_REPR ='{CST_Common.STI_OUI}' ");
            strSql.Append($" AND TALENT.STAT_TALE_CODE = '{CST_Talents.STI_STATUT_TALENT_EFFECTIF}'");
            //strSql.Append($" OR TALENT.STAT_TALE_CODE='{CST_Talents.STI_STATUT_TALENT_ESSAI}')");

            if (string.IsNullOrEmpty(agentCode) == false)
            {
                strSql.Append($" AND TALENT.AGEN_CODE='{agentCode}' ");
            }
            strSql.Append($" ORDER BY TALE_PSEU_NOM ");
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMTalent> lstTalent = _context.Database.SqlQuery<VMTalent>(strSql.ToString()).ToList();
                return lstTalent;
            }
        }
        private string Talent_GetImagePhysicalPathCV(decimal idTalent)
        {
            string virtualFolderImgPath = "/TalentPhotos";
            string physicalImgPath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath(virtualFolderImgPath), $"IMG_{idTalent}.jpg");
            string physicalImgPathCV = Path.Combine(System.Web.HttpContext.Current.Server.MapPath(virtualFolderImgPath), $"IMG_{idTalent}_CV.jpg");
            if (System.IO.File.Exists(physicalImgPath) == false)
            {
                return "";
            }
            return physicalImgPathCV;
        }
        private string Talent_GetImagePhysicalPath(decimal idTalent)
        {
            string virtualFolderImgPath = "/TalentPhotos";
            string physicalImgPath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath(virtualFolderImgPath), $"IMG_{idTalent}.jpg");
            if (System.IO.File.Exists(physicalImgPath) == false)
            {
                return "";
            }
            return physicalImgPath;
        }
        public string Talent_GetImageUrl(decimal idTalent)
        {
            string url = "";
            string virtualFolderImgPath = "/TalentPhotos";
            string physicalFolderImgPath = System.Web.HttpContext.Current.Server.MapPath(virtualFolderImgPath);
            string physicalFilePath = Path.Combine(physicalFolderImgPath, $"IMG_{idTalent}.jpg");
            if (System.IO.File.Exists(physicalFilePath))
            {
                url = $"{virtualFolderImgPath}/IMG_{idTalent}.jpg";
            }
            else
            {
                url = $"{virtualFolderImgPath}/IMG_default.jpg";
            }
            return url;
        }
        [StiMethodAttribute(STIClass = "STICVDistinctions", Vb6Function = "CreationCVHtml")]
        public string CreationCVHtml(decimal talentId, bool impression, string agentCode, bool withRawHtml = false)
        {
            string cvHomeCsspath = System.Web.HttpContext.Current.Server.MapPath("~/Content/TalentCv/home.css");

            using (EFDbContext _context = new EFDbContext())
            {
                int lNumeroLigne;

                string szCheminTransfertWeb = string.Empty;
                VMTalent recTalent = GetTalent(_context, talentId.GetDecimalValue());
                //VMTalent recTalent = GetTalent(talentId.GetDecimalValue());
                string nom = recTalent.TALE_PSEU_NOM;
                string prenom = recTalent.TALE_PSEU_PREN;
                string effectif = recTalent.TALE_REPR;
                string regrOeuvre = recTalent.TALE_REGR_OEUV;
                string suppChap = recTalent.TALE_SUPR_CHAP;
                Agent tAgent = null;
                string szAgent = string.Empty, szAgent2, szAgent3;
                StringBuilder tmpFileContent = new StringBuilder("");
                StringBuilder szPhoto = new StringBuilder("");
                StringBuilder szligne = new StringBuilder("");
                StringBuilder szEntete = new StringBuilder("");
                StringBuilder szHtmlStart = new StringBuilder("");
                string tmpFileName = string.Empty;
                string returnFilefPath = string.Empty;
                StringBuilder szSQL = new StringBuilder("");
                List<string> dicoeuvrepil = new List<string>();
                List<string> listAFFA_TRAN_WEB = new List<string>();
                List<Categorie_Oeuvre> listCateOeuvre;
                List<Activite> listActivite;
                List<Secteur_Activite> listSecteur_Activite;
                List<Distinction> listDistinction;
                //YTR
                Categorie_Oeuvre _cateOeuvre;
                Activite _activite;
                Secteur_Activite _secteur_Activite;

                string destinationFileCSSPath = string.Empty;
                List<Distinction> recDistinctionOeuvreHtml = new List<Distinction>();
                List<Distinction> recDistinctionTalentHtml = new List<Distinction>();
                szSQL = new StringBuilder("");
                bool bActivite, bSectActivite, bAffaire, bCategorieOuvre;
                string szSecteur, szChapitre, szAnnee, szlignebr, szCategorie,
                    szSecteurPrec = null, szChapitrePrec = null, szCategoriePrec = null, sAnneeEcrite = null;
                VMOeuvre tOeuvre;
                bool b1, b2 = false; // NON utils pour cet appel de la méthode
                VMAssistante szAssistante = null, szAssistante2 = null;
                ServiceReferenceCv serviceCvDistinction = new ServiceReferenceCv(CurrentUser);
                ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
                ServiceAgent serviceAgent = new ServiceAgent(CurrentUser);
                ServiceOeuvre serviceOeuvre = new ServiceOeuvre(CurrentUser);
                ServiceComptages serviceComptage = new ServiceComptages(CurrentUser);
                ServiceDistinctions serviceDistinctions = new ServiceDistinctions(CurrentUser);
                List<string> listChap = new List<string> {
                CST_CvsDistinctions.STI_CHAP_AUTEUR,
                CST_CvsDistinctions.STI_CHAP_REALISATEUR,
                CST_CvsDistinctions.STI_CHAP_METTEUR_EN_SCENE,
                CST_CvsDistinctions.STI_CHAP_ARTISTE,
                CST_CvsDistinctions.STI_CHAP_RECIT_LIVRE_AUDIO
                };
               
                List<VMReference_CV> recReferenceHtml = serviceCvDistinction.ListeReference(recTalent.TALE_ID, SocieteCode, Rafraichissement: out b1, Repris: out b2);
                szCheminTransfertWeb = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminAccesTransfertWeb);
                if (string.IsNullOrEmpty(agentCode))
                {
                    tmpFileName = Path.Combine(szCheminTransfertWeb, $"{CurrentSociete.SOCI_CODE}_{talentId}.html");
                }
                else
                {
                    tmpFileName = Path.Combine(szCheminTransfertWeb, $"{CurrentSociete.SOCI_CODE}_{agentCode.CompleteSaisie(3, ConstantesCoteCompletion.cocDroite)}_{talentId}.html");
                }

                szHtmlStart.AppendLine(enteteFichierHTML(impression, cvHomeCsspath));


                if (string.IsNullOrEmpty(recTalent.AGEN_CODE) == false)
                {
                    tAgent = _context.Agent.Where(t => t.AGEN_CODE == recTalent.AGEN_CODE && t.SOCI_CODE == SocieteCode)?.FirstOrDefault();
                    // tAgent = serviceAgent.GetAgent(_context, recTalent.AGEN_CODE);
                    szAgent = $"{tAgent.AGEN_PREN} {tAgent.AGEN_NOM}";
                }
                szAgent2 = "";
                szAgent3 = "";
                if (string.IsNullOrEmpty(recTalent.TALE_AGEN_AUT1) == false)
                {
                    tAgent = _context.Agent.Where(t => t.AGEN_CODE == recTalent.TALE_AGEN_AUT1 && t.SOCI_CODE == SocieteCode)?.FirstOrDefault();
                    szAgent2 = $"{tAgent.AGEN_PREN} {tAgent.AGEN_NOM}";
                }
                if (string.IsNullOrEmpty(recTalent.TALE_AGEN_AUT2) == false)
                {
                    tAgent = _context.Agent.Where(t => t.AGEN_CODE == recTalent.TALE_AGEN_AUT2 && t.SOCI_CODE == SocieteCode)?.FirstOrDefault();
                    szAgent3 = $"{tAgent.AGEN_PREN} {tAgent.AGEN_NOM}";
                }
                if (string.IsNullOrEmpty(recTalent.ASSI_CODE) == false)
                {
                    Assistante Assistante = _context.Assistante.FirstOrDefault(a => a.ASSI_CODE == recTalent.ASSI_CODE);
                    szAssistante = _mappingContext.GetViewModel<Assistante, VMAssistante>(Assistante);
                }
                if (string.IsNullOrEmpty(recTalent.ASSI_COD2) == false)
                {
                    Assistante Assistante = _context.Assistante.FirstOrDefault(a => a.ASSI_CODE == recTalent.ASSI_COD2);
                    szAssistante2 = _mappingContext.GetViewModel<Assistante, VMAssistante>(Assistante);
                }

                szEntete.Append("<div class='firstRow'>");

                szEntete.AppendLine("<div class='firstRowLeft'>");


                // SST : 12/06/2020
                // Ajout de photo dans le fichier PDF
                //string imgFile = Talent_GetImagePhysicalPath(recTalent.TALE_ID);
                //if (!string.IsNullOrEmpty(imgFile))
                //{
                //    string srcValue = @"data:image/jpeg;base64," + Convert.ToBase64String(File.ReadAllBytes(imgFile));
                //    szEntete.AppendLine($"<img class='photoTalent' src='{srcValue}'></img>");
                //}


                // NBA le 30/09/2022
                // redimentionner la photo en pourcentage
                string imgFile = Talent_GetImagePhysicalPath(recTalent.TALE_ID);
                string imgFileCV = Talent_GetImagePhysicalPathCV(recTalent.TALE_ID);


                if (!string.IsNullOrEmpty(imgFileCV))
                {
                    ImagesTools.Resize_Picture(imgFile, imgFileCV);
                    string srcValue = @"data:image/jpeg;base64," + Convert.ToBase64String(File.ReadAllBytes(imgFileCV));
                    szEntete.AppendLine($"<img class='photoTalent' src='{srcValue}'></img>");
                }

                szEntete.AppendLine("</div>");

                szEntete.AppendLine("<div class='firstRowCenter'>");
                szEntete.AppendLine("<div class='talentNom'>");
                szEntete.Append($"{prenom} {nom}");
                szEntete.AppendLine("</div>");
                szEntete.AppendLine("<div class='talentSpecialites'>");
                //Insertion des specialités du talent
                szSQL.Append(" SELECT SPEC_LIBE FROM SPECIALITE_TALENT ");
                szSQL.Append(" LEFT JOIN SPECIALITE ON SPECIALITE.SPEC_CODE =SPECIALITE_TALENT.SPEC_CODE ");
                szSQL.Append($" WHERE TALE_ID = {recTalent.TALE_ID} AND SOCI_CODE ='{CurrentSociete.SOCI_CODE}'");
                szSQL.Append(" ORDER BY SPTA_RANG ");
                List<string> recSpecialite = _context.Database.SqlQuery<string>(szSQL.ToString()).ToList();
                if (recSpecialite.Any())
                {
                    string strSpecialite = recSpecialite.FirstOrDefault();
                    szEntete.Append($"{strSpecialite?.Trim().Replace(" ", "&nbsp;")} ");
                }
                szEntete.Append("</div>");
                szEntete.Append("</div>");

                //Insertion du coordonnés de la societé et d'agents du talent
                szEntete.Append("<div class='firstRowRight'>");
                szEntete.AppendLine("<div class='firstRowRightLogo'>");
                szEntete.AppendLine($"<img src='data:image/png;base64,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'></img>");
                szEntete.AppendLine("</div>");

                szEntete.Append($"<div class='rowRightFirstAgent'>{szAgent}</div>");
                if (string.IsNullOrEmpty(szAgent2) == false)
                {
                    szEntete.Append($"<div class='rowRightAgent'>{szAgent2}</div>");
                }
                if (string.IsNullOrEmpty(szAgent3) == false)
                {
                    szEntete.Append($"<div class='rowRightAgent'>{szAgent3}</div>");
                }
                string ASSI_CODE = (szAssistante?.ASSI_CODE?.Trim()?.ToUpper() != "SANS") ? szAssistante.ASSI_LIBE : string.Empty;
                szEntete.Append($"<div class='rowRightOther'>{ASSI_CODE}</div>");
                if (string.IsNullOrEmpty(szAssistante2?.ASSI_CODE) == false)
                {
                    ASSI_CODE = (szAssistante2?.ASSI_CODE?.Trim()?.ToUpper() != "SANS") ? szAssistante2?.ASSI_LIBE : string.Empty;
                    szEntete.Append($"<div class='rowRightOther'>{ASSI_CODE}</div>");
                }
                szEntete.Append($"<div class='rowRightOther'>tél: {CurrentSociete.SOCI_ADRE_TELE}</div>");
                szEntete.Append($"<div class='rowRightOther'>{szAssistante.ASSI_EMAIL}</div>");

                szEntete.Append($"</div>");
                szEntete.Append($"</div>");

                //  tmpFileContent
                //List Categorie_oeuvre
                listCateOeuvre = _context.Categorie_Oeuvre.ToList();
                //List Activite
                listActivite = _context.Activite.ToList();
                //List Secteur_Activite
                listSecteur_Activite = _context.Secteur_Activite.ToList();
                //List distinction
                listDistinction = _context.Distinction.Where(m => m.SOCI_CODE == SocieteCode).ToList();
                
                foreach (VMReference_CV vmReference_CV in recReferenceHtml)
                {
                    
                    _cateOeuvre = listCateOeuvre.Where(m => m.CATE_OEUV_CODE == vmReference_CV.CATE_OEUV_CODE)?.FirstOrDefault();
                    bCategorieOuvre = _cateOeuvre != null && _cateOeuvre?.CATE_OEUV_WEB == CST_Common.STI_OUI;

                    _activite = listActivite.Where(m => m.ACTI_CODE == vmReference_CV.ACTI_CODE)?.FirstOrDefault();
                    bActivite = _activite != null && _activite?.ACTI_WEB == CST_Common.STI_OUI;

                    _secteur_Activite = listSecteur_Activite.Where(m => m.SEAC_CODE == vmReference_CV.SEAC_CODE)?.FirstOrDefault();
                    bSectActivite = _secteur_Activite != null && string.IsNullOrEmpty(_secteur_Activite?.SEAC_RANG.GetStringValue()) == false;

                    if (string.IsNullOrEmpty(vmReference_CV.AFFA_ID.GetStringValue()) == false)
                    {
                        szSQL.Clear();
                        szSQL.Append("SELECT AFFA_TRAN_WEB FROM AFFAIRE  ");
                        szSQL.Append($" WHERE AFFA_ID={vmReference_CV.AFFA_ID} and soci_code='{CurrentSociete.SOCI_CODE}' ");
                        listAFFA_TRAN_WEB = _context.Database.SqlQuery<string>(szSQL.ToString()).ToList();
                        bAffaire = listAFFA_TRAN_WEB.Count > 0 && listAFFA_TRAN_WEB.FirstOrDefault() == CST_Common.STI_OUI;
                    }
                    else
                    {
                        bAffaire = true;
                    }
                    if (bCategorieOuvre == true && bActivite == true && bAffaire == true)
                    {
                        if (bSectActivite == true && listChap.Contains(vmReference_CV.CHAP_CODE))
                        {
                            szSecteur = vmReference_CV.SEAC_LIBE;
                            szChapitre = vmReference_CV.CHAP_LIBE;
                            if (szSecteur != szSecteurPrec || szChapitre != szChapitrePrec)
                            {
                                szCategoriePrec = "";
                                szAnnee = "";
                                sAnneeEcrite = "";
                                if (suppChap != "O")
                                {
                                    szligne = new StringBuilder($"<h1>{vmReference_CV.CHAP_LIBE} {vmReference_CV.SEAC_LIBE}</h1>");
                                }
                                else
                                {
                                    szligne = new StringBuilder($"<h1>{vmReference_CV.SEAC_LIBE}</h1>");
                                }
                                tmpFileContent.AppendLine(szligne.ToString());
                                szSecteurPrec = vmReference_CV.SEAC_LIBE;
                                szChapitrePrec = vmReference_CV.CHAP_LIBE;
                            }
                            szSecteurPrec = vmReference_CV.SEAC_LIBE;
                            szChapitrePrec = vmReference_CV.CHAP_LIBE;
                            szCategorie = _cateOeuvre?.CATE_OEUV_LIBE;
                            if (szCategorie != szCategoriePrec)
                            {
                                if (szSecteur != "Littérature" && szSecteur != "Théâtre" && szSecteur != "Autres")
                                {
                                    szligne = new StringBuilder($"<h2>{szCategorie}</h2>");
                                    szAnnee = "";
                                    sAnneeEcrite = "";
                                    tmpFileContent.AppendLine(szligne.ToString());
                                }
                                else
                                {
                                    if (szSecteur == "Théâtre" && szCategorie != "Théâtre")
                                    {
                                        szligne = new StringBuilder($"<h2>{szCategorie}</h2>");
                                        szAnnee = "";
                                        sAnneeEcrite = "";
                                        tmpFileContent.AppendLine(szligne.ToString());
                                    }
                                }
                            }
                            szligne.Clear();
                            if (sAnneeEcrite != vmReference_CV.RECV_ANNE.GetStringValue() && sAnneeEcrite != "")
                            {
                                szlignebr = "<BR>";
                            }
                            else
                            {
                                szlignebr = "";
                            }
                            szligne.Clear();
                            szAnnee = vmReference_CV.RECV_ANNE.GetStringValue();
                            if (string.IsNullOrWhiteSpace(vmReference_CV.RECV_TITR) == false)
                            { 
                                switch (vmReference_CV.SEAC_CODE)
                                {
                                    case CST_CvsDistinctions.STI_SECT_CINEMA:
                                        //case STI_SECT_CINEMA
                                        tmpFileContent.AppendLine(szlignebr);
                                        switch (vmReference_CV.CHAP_CODE)
                                        {
                                            // NBA 02/03/2021 fiches 867,869,870 probleme a cause d'un retour chariot dans le titre de l'oeuvre resolu ligne 1986 et ligne 2008 .TrimEnd('\r', '\n')
                                            case CST_CvsDistinctions.STI_CHAP_AUTEUR:
                                                szligne = new StringBuilder(
                                                    getAnneeFinHtml(
                                                        vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                        vmReference_CV?.RECV_ANNE,
                                                        vmReference_CV?.RECV_FIN));
                                                if (string.IsNullOrWhiteSpace(vmReference_CV.RECV_REAL) == false)
                                                {

                                                    szligne.Append($" Réal. {vmReference_CV.RECV_REAL}");
                                                }
                                                //NBA le 29/06/2021ajout du scénariqte dans le CV
                                                if (string.IsNullOrWhiteSpace(vmReference_CV.RECV_SCEN) == false)
                                                {
                                                    szligne.Append("<BR>");
                                                    szligne.Append($" Scénariste. {vmReference_CV.RECV_SCEN}");
                                                }
                                                //Ajout Scénariste dans le CV

                                                szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                                szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                                break;
                                            case CST_CvsDistinctions.STI_CHAP_REALISATEUR:
                                                szligne = new StringBuilder(
                                                   getAnneeFinHtml(
                                                       vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                       vmReference_CV?.RECV_ANNE,
                                                       vmReference_CV?.RECV_FIN));
                                                szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                                szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                                break;
                                            case CST_CvsDistinctions.STI_CHAP_ARTISTE:
                                                szligne = new StringBuilder(
                                                   getAnneeFinHtml(
                                                      vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                       vmReference_CV?.RECV_ANNE,
                                                       vmReference_CV?.RECV_FIN));
                                                //NBA le 29/06/2021ajout du scénariqte dans le CV
                                                if (string.IsNullOrWhiteSpace(vmReference_CV.RECV_REAL) == false)
                                                {
                                                    szligne.Append($" Réal. {vmReference_CV.RECV_REAL}");
                                                }
                                                if (string.IsNullOrWhiteSpace(vmReference_CV.RECV_SCEN) == false)
                                                {
                                                    szligne.Append("<BR>");
                                                    szligne.Append($" Scénariste. {vmReference_CV.RECV_SCEN}");
                                                }
                                                szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                                szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                                break;
                                        }
                                        break;
                                    case CST_CvsDistinctions.STI_SECT_THEATRE:
                                        tmpFileContent.AppendLine(szlignebr);
                                        switch (vmReference_CV.CHAP_CODE)
                                        {
                                            case CST_CvsDistinctions.STI_CHAP_AUTEUR:
                                            case CST_CvsDistinctions.STI_CHAP_ARTISTE:
                                                szligne = new StringBuilder(
                                                   getAnneeFinHtml(
                                                       vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                       vmReference_CV?.RECV_ANNE,
                                                       vmReference_CV?.RECV_FIN));
                                                if (string.IsNullOrEmpty(vmReference_CV.RECV_AUTE) == false)
                                                {
                                                    szligne.Append($" de {vmReference_CV.RECV_AUTE}");
                                                }
                                                if (string.IsNullOrEmpty(vmReference_CV.RECV_ADAP) == false)
                                                {
                                                    szligne.Append($" Adap.  {vmReference_CV.RECV_ADAP}");
                                                }
                                                if (string.IsNullOrEmpty(vmReference_CV.RECV_METT) == false)
                                                {
                                                    szligne.Append($" Msc. {vmReference_CV.RECV_METT}");
                                                }
                                                szligne.Append($" {vmReference_CV.RECV_LIEU}");
                                                szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                                szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                                break;
                                            case CST_CvsDistinctions.STI_CHAP_METTEUR_EN_SCENE:
                                                szligne = new StringBuilder(
                                                  getAnneeFinHtml(
                                                      vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                      vmReference_CV?.RECV_ANNE,
                                                      vmReference_CV?.RECV_FIN));
                                                if (string.IsNullOrEmpty(vmReference_CV.RECV_AUTE) == false)
                                                {
                                                    szligne.Append($" de {vmReference_CV.RECV_AUTE}");
                                                }
                                                if (string.IsNullOrEmpty(vmReference_CV.RECV_ADAP) == false)
                                                {
                                                    szligne.Append($" Adap.  {vmReference_CV.RECV_ADAP}");
                                                }
                                                szligne.Append($" {vmReference_CV.RECV_LIEU}");
                                                szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                                szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                                break;
                                        }
                                        break;
                                    case CST_CvsDistinctions.STI_SECT_TV:
                                        decimal decOeuvreRegr;
                                        switch (vmReference_CV.CHAP_CODE)
                                        {
                                            case CST_CvsDistinctions.STI_CHAP_AUTEUR:
                                            case CST_CvsDistinctions.STI_CHAP_ARTISTE:
                                                if (decimal.TryParse(vmReference_CV.RECV_OEUV_REGR_TITR, out decOeuvreRegr) && regrOeuvre == CST_Common.STI_OUI)
                                                {
                                                    tOeuvre = serviceOeuvre.UneOeuvre(decOeuvreRegr);
                                                    if (dicoeuvrepil.Contains(vmReference_CV.RECV_OEUV_REGR_TITR) == false)
                                                    {
                                                        szligne = new StringBuilder(
                                                            getAnneeFinHtml(
                                                                tOeuvre?.OEUV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                                tOeuvre?.OEUV_ANNE,
                                                                tOeuvre?.OEUV_ANNE_FIN));
                                                        if (sAnneeEcrite != tOeuvre.OEUV_ANNE.GetStringValue() && tOeuvre.OEUV_ANNE.GetStringValue() != "")
                                                        {
                                                            tmpFileContent.AppendLine("<BR>");
                                                        }
                                                        szAnnee = tOeuvre.OEUV_ANNE == null ? szAnnee : tOeuvre.OEUV_ANNE.GetStringValue();
                                                        szligne.Append($" {serviceComptage.GetChaine(vmReference_CV?.CHAI_CODE)?.CHAI_LIBE}");
                                                        szligne.Append(getCommentaireHtml(tOeuvre.OEUV_TEXT_LIBR, tOeuvre?.OEUV_ANNE));
                                                        dicoeuvrepil.Add(vmReference_CV.RECV_OEUV_REGR_TITR);
                                                    }
                                                }
                                                else
                                                {
                                                    //If TesterNull(.Fields("OeuvreRegr"), "") = "" Or RegrOeuvre = "N" Or RegrOeuvre = "" Then
                                                    if (string.IsNullOrEmpty(vmReference_CV.RECV_OEUV_REGR_TITR)
                                                        || regrOeuvre == "N" || string.IsNullOrEmpty(regrOeuvre))
                                                    {
                                                        tmpFileContent.AppendLine(szlignebr);
                                                        szligne = new StringBuilder(
                                                            getAnneeFinHtml(
                                                                vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                                vmReference_CV?.RECV_ANNE,
                                                                vmReference_CV?.RECV_FIN));
                                                        if (string.IsNullOrWhiteSpace(vmReference_CV.RECV_REAL) == false)
                                                        {
                                                            szligne.Append($" Réal. {vmReference_CV.RECV_REAL}");
                                                        }
                                                        //NBA le 29/06/2021ajout du scénariqte dans le CV
                                                        if (string.IsNullOrWhiteSpace(vmReference_CV.RECV_SCEN) == false)
                                                        {
                                                            szligne.Append("<BR>");
                                                            szligne.Append($" Scénariste. {vmReference_CV.RECV_SCEN}");
                                                        }
                                                        szligne.Append($" {serviceComptage.GetChaine(vmReference_CV?.CHAI_CODE)?.CHAI_LIBE}");
                                                        szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                                        szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                                    }
                                                }
                                                break;
                                            case CST_CvsDistinctions.STI_CHAP_REALISATEUR:
                                                if (decimal.TryParse(vmReference_CV.RECV_OEUV_REGR_TITR, out decOeuvreRegr) && regrOeuvre == CST_Common.STI_OUI)
                                                {
                                                    if (dicoeuvrepil.Contains(vmReference_CV.RECV_OEUV_REGR_TITR) == false)
                                                    {
                                                        tOeuvre = serviceOeuvre.UneOeuvre(vmReference_CV.RECV_OEUV_REGR_TITR.GetDecimalValue());
                                                        szligne = new StringBuilder(
                                                            getAnneeFinHtml(
                                                                tOeuvre?.OEUV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                                tOeuvre?.OEUV_ANNE,
                                                                tOeuvre?.OEUV_ANNE_FIN));
                                                        if (sAnneeEcrite != tOeuvre.OEUV_ANNE.GetStringValue() && tOeuvre.OEUV_ANNE.GetStringValue() != "")
                                                        {
                                                            tmpFileContent.AppendLine("<BR>");
                                                        }
                                                        szAnnee = tOeuvre.OEUV_ANNE == null ? szAnnee : tOeuvre.OEUV_ANNE.GetStringValue();
                                                        szligne.Append($" {serviceComptage.GetChaine(vmReference_CV?.CHAI_CODE)?.CHAI_LIBE}");

                                                        if (string.IsNullOrEmpty(tOeuvre.OEUV_TEXT_LIBR) == false)
                                                        {
                                                            szligne.Append($"<BR>{tOeuvre.OEUV_TEXT_LIBR.Replace(Environment.NewLine, "<br>")}");
                                                        }
                                                        dicoeuvrepil.Add(vmReference_CV.RECV_OEUV_REGR_TITR);
                                                    }
                                                }
                                                else
                                                {
                                                    //If TesterNull(.Fields("OeuvreRegr"), "") = "" Or RegrOeuvre = "N" Or RegrOeuvre = "" Then
                                                    if (string.IsNullOrEmpty(vmReference_CV.RECV_OEUV_REGR_TITR)
                                                        || regrOeuvre == "N" || string.IsNullOrEmpty(regrOeuvre))
                                                    {
                                                        tmpFileContent.AppendLine(szlignebr);
                                                        szligne = new StringBuilder(
                                                            getAnneeFinHtml(
                                                                vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                                vmReference_CV?.RECV_ANNE,
                                                                vmReference_CV?.RECV_FIN));
                                                        szligne.Append($" {serviceComptage.GetChaine(vmReference_CV?.CHAI_CODE)?.CHAI_LIBE}");
                                                        szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                                        szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                                    }
                                                }
                                                break;
                                        }
                                        break;
                                    case CST_CvsDistinctions.STI_SECT_LITTERATURE:
                                        tmpFileContent.AppendLine(szlignebr);
                                        switch (vmReference_CV.CHAP_CODE)
                                        {
                                            case CST_CvsDistinctions.STI_CHAP_AUTEUR:
                                                szligne = new StringBuilder(
                                                            getAnneeFinHtml(
                                                                vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                                vmReference_CV?.RECV_ANNE,
                                                                vmReference_CV?.RECV_FIN));
                                                if (string.IsNullOrEmpty(vmReference_CV.RECV_EDIT) == false)
                                                {
                                                    szligne.Append($" Edit.  {vmReference_CV.RECV_EDIT}");
                                                }
                                                szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                                szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                                break;
                                        }
                                        break;
                                    case CST_CvsDistinctions.STI_SECT_RADIO:
                                        tmpFileContent.AppendLine(szlignebr);
                                        szligne = new StringBuilder(
                                                    getAnneeFinHtml(
                                                        vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                        vmReference_CV?.RECV_ANNE,
                                                        vmReference_CV?.RECV_FIN,
                                                        ""));
                                        szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                        szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                        break;
                                    default:
                                        tmpFileContent.AppendLine(szlignebr);
                                        szligne = new StringBuilder(
                                                    getAnneeFinHtml(
                                                        vmReference_CV.RECV_TITR.ToUpper().TrimEnd('\r', '\n'),
                                                        vmReference_CV?.RECV_ANNE,
                                                        vmReference_CV?.RECV_FIN));
                                        szligne.Append(getCommentaireHtml(vmReference_CV.RECV_COMM, vmReference_CV.RECV_ANNE));
                                        szligne.Append(getCommentaireHtml(vmReference_CV.OEUV_TEXT_LIBE, vmReference_CV.RECV_ANNE));
                                        break;
                                }
                        }
                            if (string.IsNullOrEmpty(szligne.ToString().Trim()) == false)
                            {
                                szligne.Append("<BR>");
                                sAnneeEcrite = szAnnee;
                                tmpFileContent.AppendLine(szligne.ToString());
                            }

                            /*
                             '**************************************************
                        'Inversion de l'ordre des distinction le 15/03/2006 FC sans N°
                        '**************************************************

                        'Recherche des distinctions de l'oeuvre
                             */
                            if (string.IsNullOrEmpty(vmReference_CV.OEUV_ID.GetStringValue()) == false)
                            {
                                //'Distinction
                                // recDistinctionOeuvreHtml = serviceDistinctions.Liste(EnumListMode.ListDistinctionOeuvre, vmReference_CV.OEUV_ID);
                                recDistinctionOeuvreHtml = listDistinction.Where(m => m.OEUV_ID == vmReference_CV.OEUV_ID).ToList();
                                foreach (Distinction vmDistinction in recDistinctionOeuvreHtml)
                                {
                                    szligne.Clear();
                                    szligne.Append(CST_CvsDistinctions.STI_BALISE_OUV_PRIX);
                                    szligne.Append($"{vmDistinction.DIST_LIBE} {vmDistinction.DIST_ANNE} ");
                                    szligne.Append($"{ CST_CvsDistinctions.STI_BALISE_FER_PRIX}<BR>");
                                    tmpFileContent.Append(szligne.ToString());
                                }
                            }
                            /*
                         'Recherche des distinction Talents
                        'Cette fonction recupère toutes les distinctions du talent y compris
                        'les distinctions personnelles qui vont dans un autre chapitre  
                         */
                            //recDistinctionTalentHtml = serviceDistinctions.Liste(EnumListMode.ListDistinctionTalent, talentId);
                            recDistinctionTalentHtml = listDistinction.Where(m => m.TALE_ID == talentId).ToList();
                            foreach (Distinction distinction in recDistinctionTalentHtml)
                            {
                                if (distinction.DIST_TYPE == CST_CvsDistinctions.STI_DIST_ROLE
                                    && vmReference_CV.OEUV_ID.GetStringValue(false) == distinction.OEUV_ID.GetStringValue(false))
                                {
                                    szligne.Clear();
                                    szligne.Append(CST_CvsDistinctions.STI_BALISE_OUV_PRIX);
                                    szligne.Append($"{distinction.DIST_LIBE} {distinction.DIST_ANNE} ");
                                    szligne.Append($"{ CST_CvsDistinctions.STI_BALISE_FER_PRIX}<BR>");
                                    tmpFileContent.Append(szligne.ToString());
                                }
                            }
                            recDistinctionTalentHtml.Clear();
                            szCategoriePrec = _cateOeuvre?.CATE_OEUV_LIBE;
                            szSecteurPrec = vmReference_CV.SEAC_LIBE;
                            szChapitrePrec = vmReference_CV.CHAP_LIBE;
                        }
                    }
                }

                if (string.IsNullOrEmpty(recTalent.TALE_PARC_PROF) == false)
                {
                    szligne.Clear();
                    szligne.Append("<h1>Parcours</h1>");
                    tmpFileContent.Append(szligne.ToString());
                    szligne.Clear();
                    //NBA LE 17/01/2022 CORRECTION DU PROBLEME DE RETOUR CHARIO DE PARCOUR PRO MAIL RECU DE LA PART DE YACOUTA LE 17/01/2022
                    //szligne.Append(recTalent.TALE_PARC_PROF.Replace("\n\n", "<br>"));
                    szligne.Append(recTalent.TALE_PARC_PROF.Replace(Environment.NewLine, "<br>").Replace("\n\n", "<br>"));
                    if (szligne.ToString().Length > 0)
                    {
                        szligne.Append("<br>");
                        tmpFileContent.Append(szligne.ToString());
                    }
                }
                lNumeroLigne = tmpFileContent.ToString().Split(Environment.NewLine.ToCharArray()).Length;
                szligne.Clear();

                /*
                If Len(szligne) <> 0 Then
                    szligne = szligne & "<br>"
                    Call objFic.WriteLine(szligne)
                End If
                 */

                if (string.IsNullOrEmpty(recTalent.TALE_SIGN_LIBR) == false)
                {
                    szligne.Clear();
                    szligne.Append("<h1>Renseignements complémentaires</h1>");
                    tmpFileContent.Append(szligne.ToString());
                    szligne.Clear();
                    szligne.Append(recTalent.TALE_SIGN_LIBR.Replace(Environment.NewLine, "<br>"));
                    szligne.Append("<br>");
                    tmpFileContent.Append(szligne.ToString());
                }
                lNumeroLigne = tmpFileContent.ToString().Split(Environment.NewLine.ToCharArray()).Length;
                // recDistinctionTalentHtml = serviceDistinctions.Liste(EnumListMode.ListDistinctionTalent, talentId);
                recDistinctionTalentHtml = listDistinction.Where(m => m.TALE_ID == talentId).ToList();
                foreach (Distinction distinction in recDistinctionTalentHtml)
                {
                    if (distinction.DIST_TYPE == CST_CvsDistinctions.STI_DIST_PERSO)
                    {
                        if (lNumeroLigne == tmpFileContent.ToString().Split(Environment.NewLine.ToCharArray()).Length)
                        {
                            szligne.Clear();
                            szligne.Append("<h1>Distinctions personnelles</h1>");
                            tmpFileContent.Append(szligne.ToString());
                            szligne.Clear();
                        }
                        szligne.Clear();
                        szligne.Append($"{distinction.DIST_LIBE}");
                        if (distinction.DIST_ANNE != 0)
                        {
                            szligne.Append($" {distinction.DIST_ANNE}");
                        }
                        szligne.Append("<BR>");
                        tmpFileContent.Append(szligne.ToString());
                    }
                }
                szligne.Clear();



                // Ajoute l'initialisation HTML
                // Insérer la ligne de l'entête (Photo Talent + nom + cartouche de droite) 
                string strHtmlStart = szHtmlStart.ToString();
                string htmlEntete = szEntete.ToString();
                tmpFileContent.Insert(0, strHtmlStart  + htmlEntete);
                // Footer HTML
                tmpFileContent.AppendLine("</body></html>");
                string htmlAll = tmpFileContent.ToString();


                using (FileStream fs = new FileStream(tmpFileName, FileMode.Create))
                {

                    using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                    {

                        sw.WriteLine(htmlAll);
                    }
                }

                returnFilefPath = tmpFileName.Replace(".html", ".pdf");
                string spireConfigFolder = ConfigTools.GetSetting("SpireConfigFolder");
                ConvertHtmlToPdf.SpirePDFConvertHtml(tmpFileName, returnFilefPath, cvHomeCsspath, spireConfigFolder);


                // SI on demande à côté du fichier pdf de générer un fichier HTML
                // On l'écrit sur disque sans l'entête
                if (withRawHtml)
                {
                    using (FileStream fs = new FileStream(tmpFileName, FileMode.Create))
                    {
                        using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                        {
                            // Insérer les références CV
                            string htmlAllWithoutEntete = htmlAll.Replace(htmlEntete, "").Replace(strHtmlStart, "").Replace("</body></html>", "");
                            sw.WriteLine(htmlAllWithoutEntete);
                        }
                    }
                }
                return returnFilefPath;
            }
        }


        string getCommentaireHtml(string commentaire, decimal? recv_annee)


        {
            StringBuilder strResult = new StringBuilder("");
            if (string.IsNullOrEmpty(commentaire) == false)
            {
                strResult.Append($"<BR>");
                if (recv_annee == 0)
                {
                    strResult.Append($"{CST_Archives.STI_HTML_RemplaceAnnee}");
                }
                strResult.Append($"{commentaire.Replace(Environment.NewLine, "<br>")}");
            }
            return strResult.ToString();
        }

        string getAnneeFinHtml(string oeuvreTitre, decimal? recv_annee, decimal? recv_fin, string strReplaceDeRECV_ANNEE = CST_Archives.STI_HTML_RemplaceAnnee)
        {
            StringBuilder strResult = new StringBuilder("");
            string portionligne = recv_annee.GetDecimalValue() == 0 ? strReplaceDeRECV_ANNEE : recv_annee.GetStringValue();
            strResult.Append($" {CST_CvsDistinctions.STI_BALISE_OUV_ANNEE}{portionligne}");
            if (recv_fin.GetDecimalValue() > 0)
            {
                strResult.Append($"-{recv_fin}");
            }
            strResult.Append($"{CST_CvsDistinctions.STI_BALISE_FER_ANNEE}<b> {oeuvreTitre}</b> ");
            return strResult.ToString();
        }
        string enteteFichierHTML(bool impression, string cvHomeCsspath)
        {
            StringBuilder strResult = new StringBuilder("<HTML><HEAD>");
            string cssData = File.ReadAllText(cvHomeCsspath);
            strResult.AppendLine($"<style>{cssData}</style>");
            strResult.AppendLine("</HEAD>");

            if (impression)
            {
                strResult.Append("<body onLoad=\" window.print() \">");
            }
            else
            {
                strResult.Append("<body>");
            }
            return strResult.ToString();
        }


        public int TansfertTousCV(string agentCode, string talent = "")
        {
            int lNombreCV = 0, lAvancement = 0, lPosition_;
            ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
            ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
            ServiceReferenceCv serviceReferenceCv = new ServiceReferenceCv(CurrentUser);
            string szProxy = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysProxy);
            string szPortFtp = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPortFTP);
            string szHostFtp = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminHostFTP);
            string szUserFtp = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysUserFTP);
            string szPassWordFtp = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPasswordFTP);
            string szCheminCV = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminAccesTransfertWeb);
            string szIdTalent;
            VMTalent vmTalent = null;
            using (EFDbContext _context = new EFDbContext())
            {
                if (Directory.Exists(szCheminCV))
                {
                    List<string> filesNames = Directory.GetFiles(szCheminCV).ToList();
                    filesNames = filesNames.Select(i => { return i.Replace(szCheminCV, ""); }).ToList();
                    foreach (string fileName in filesNames)
                    {
                        if (string.IsNullOrEmpty(talent) == false)
                        {
                            //'Verifie si on est sur la bonne société pour compter le nombre de cv a transferer
                            lNombreCV = 1;
                            break;
                        }
                        else
                        {
                            //'Verifie si on est sur la bonne société pour compter le nombre de cv a transferer
                            string pathToCompareWith =
                           $"{CurrentSociete.SOCI_CODE}_{agentCode.CompleteSaisie(3, ConstantesCoteCompletion.cocDroite)}"
                           .Substring(0, 7);
                            if (fileName.Substring(0, 7) == pathToCompareWith)
                            {
                                lNombreCV++;
                            }
                        }
                    }
                    //' ne lancer le transfert que si cela est nécessaire
                    if (lNombreCV > 0)
                    {
                        //' le fonctionnement du proxy oblige à creer la session internet ET la connexion sur le proxy
                        //' le site reel à mettre jour est donné dans le user sous la forme 'USER @HOST'
                        lAvancement = 1;
                        foreach (string fileName in filesNames)
                        {
                            if (string.IsNullOrEmpty(talent) == false)
                            {
                                if (FtpTools.UploadFileToFtp(szHostFtp, szUserFtp, szPassWordFtp, "", fileName, szCheminCV))
                                {
                                    MAJDateTransfWEB(_context, DateTime.Now, talent.GetDecimalValue());
                                    serviceReferenceCv.MAJDateRafraichissement(_context: _context, dateMAJ: DateTime.Now, talentId: talent.GetDecimalValue());
                                    lAvancement++;
                                    break;
                                }
                            }
                            else
                            {
                                lPosition_ = fileName.IndexOf("_", 5);
                                szIdTalent = fileName.Substring(lPosition_ + 1).Replace(".html", "").Replace(".htm", "");
                                string pathToCompareWith =
                           $"{CurrentSociete.SOCI_CODE}_{agentCode.CompleteSaisie(3, ConstantesCoteCompletion.cocDroite)}"
                           .Substring(0, 7);
                                if (fileName.Substring(0, 7) == pathToCompareWith)
                                {
                                    vmTalent = serviceTalent.GetTalent(szIdTalent.GetDecimalValue());
                                    if (FtpTools.UploadFileToFtp(szHostFtp, szUserFtp, szPassWordFtp, "", fileName, szCheminCV))
                                    {
                                        MAJDateTransfWEB(_context, DateTime.Now, vmTalent.TALE_ID.GetDecimalValue());
                                        serviceReferenceCv.MAJDateRafraichissement(_context: _context, dateMAJ: DateTime.Now, talentId: szIdTalent.GetDecimalValue());
                                        lAvancement++;
                                    }
                                }
                            }
                        }
                    }
                }
                return lNombreCV;
            }
        }
        public bool TransfertCVWeb(decimal idTalent, string filePathPdf)
        {
            ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
            ServiceReferenceCv serviceReferenceCv = new ServiceReferenceCv(CurrentUser);
            string szPortFtp = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPortFTP);
            string szHostFtp = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminHostFTP);
            string szUserFtp = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysUserFTP);
            string szPassWordFtp = serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPasswordFTP);

            string filePathHtml = filePathPdf.Replace(".pdf", ".html");
            if (File.Exists(filePathHtml) == false)
            {
                throw new System.Exception($"Fichier HTML inexistant ou endommagé : {filePathHtml}");
            }
            if (File.Exists(filePathPdf) == false)
            {
                throw new System.Exception($"Fichier PDF inexistant ou endommagé : {filePathPdf}");
            }
            string fileHtmlName = Path.GetFileName(filePathHtml);
            string fileHtmlLocation = Path.GetDirectoryName(filePathHtml);
            
            string filePdfLocation = Path.GetDirectoryName(filePathPdf);

            using (EFDbContext _context = new EFDbContext())
            {
                // De : Axel Hauguel <axel.hauguel@cccom.fr>
                // Date: 14 / 01 / 2021 17:33(GMT + 01:00)
                // À: Noureddine Ben amara < nbenamara@hotmail.com >, Yacouta Laghouag<y.laghouag @artmedia.fr>, Philippe Pallone<philippe.pallone @cccom.fr>
                // Objet : RE: relance CV ARTMEDIA
                // Bonjour Noureddine, Je reprends le dossier sur les CVs. Je pense avoir trouvé une solution afin de 
                // pouvoir faire télécharger les bons CVs sur le site d'Artmedia.
                // Pensez - vous que ce soit possible de votre côté de pouvoir nous envoyer les fichiers pdfs 
                // directement avec le titre que vous proposez ? (Exemple: cv_laurent_stocker)
                // Chemin CanalCast Export
                VMTalent recTalent = GetTalent(_context, idTalent);
                string exportCvPath = Path.Combine(filePdfLocation, "Export");
                string exportCvPdflFileName = $"cv_{recTalent.TALE_PSEU_PREN}_{recTalent.TALE_PSEU_NOM}.pdf".ToLower().RemoveAccent();
                if (Directory.Exists(exportCvPath) == false)
                {
                    Directory.CreateDirectory(exportCvPath);
                }
                File.Copy(filePathPdf, Path.Combine(exportCvPath, exportCvPdflFileName), overwrite: true);

                bool ftpUploadHtmlResult = FtpTools.UploadFileToFtp(szHostFtp, szUserFtp, szPassWordFtp, "", fileHtmlName, fileHtmlLocation);
                bool ftpUploadPdfResult = FtpTools.UploadFileToFtp(szHostFtp, szUserFtp, szPassWordFtp, "", exportCvPdflFileName, exportCvPath);

                if (ftpUploadHtmlResult && ftpUploadPdfResult)
                {
                    MAJDateTransfWEB(_context, DateTime.Now, idTalent);
                    serviceReferenceCv.MAJDateRafraichissement(_context: _context, dateMAJ: DateTime.Now, talentId: idTalent);
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public void MAJDateTransfWEB(EFDbContext _context, DateTime date, decimal idTalent)
        {
            string strSQL = " UPDATE REFERENCE_CV ";

            if (date == null)
            {
                strSQL += $" SET RECV_DATE_WEB =NULL ";
            }
            else
            {
                strSQL += $" SET RECV_DATE_WEB ='{date}'";
            }
            strSQL += $" WHERE TALE_ID ={idTalent}";
            strSQL += $" AND SOCI_CODE ='{CurrentSociete.SOCI_CODE}'";
            _context.Database.ExecuteSqlCommand(strSQL);
        }
        //NBA le 23/11/2022 probleme de date naissance qui change on sais pas comment mais on la trouve avec un jour en moins
        //public void MAJDateNassanceTalent(EFDbContext _context, VMTalent recTale)
        //{
        //    string strSQL = "";

        //    if (recTale.TALE_DATE_NAIS_CORRECTION != null)
        //    {
        //    strSQL += $" UPDATE TALENT SET TALE_DATE_NAIS =TALE_DATE_NAIS_CORRECTION ";
        //    strSQL += $" WHERE TALE_ID ={recTale.TALE_ID}";
        //    strSQL += $" AND SOCI_CODE ='{CurrentSociete.SOCI_CODE}'";
        //    _context.Database.ExecuteSqlCommand(strSQL);
        //    }


        //}

        //NBA le 23/11/2022 probleme de date naissance qui change on sais pas comment mais on la trouve avec un jour en moins
        //public void MAJDateNassanceTalentByModel(EFDbContext _context,Talent recTale)
        //{
        //    string strSQL = "";

        //    if (recTale.TALE_DATE_NAIS_CORRECTION != null )
        //    {
        //    strSQL += $" UPDATE TALENT SET TALE_DATE_NAIS =TALE_DATE_NAIS_CORRECTION ";
        //    strSQL += $" WHERE TALE_ID ={recTale.TALE_ID}";
        //    strSQL += $" AND SOCI_CODE ='{CurrentSociete.SOCI_CODE}'";
        //    _context.Database.ExecuteSqlCommand(strSQL);
        //    }


        //}
        


        public bool UpdateDateTVATalentAD()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string annee = DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT);
                        //Mise A jour Date Tva pour Talent

                        StringBuilder strSQL_Talent = new StringBuilder();
                        strSQL_Talent.AppendLine("select distinct t.tale_id, tale_Pseu_Nom, tale_pseu_pren, TALE_NUME_IDEN_TVA from talent t ");
                        strSQL_Talent.AppendLine(" where  t.soci_code = '001'  and TALE_NUME_IDEN_TVA <> '' ;");
                        List<VMTalent> listTalent = _context.Database.SqlQuery<VMTalent>(strSQL_Talent.ToString()).ToList();

                        StringBuilder sb = new StringBuilder("");

                        foreach (VMTalent talent in listTalent)
                        {
                            string sql = "select tale_id, tvat_Anne, tvat_date from tva_talent_compteur ";
                            sql += $" where tale_id = {talent.TALE_ID} ";
                            sql += $" and tvat_Anne = {annee} ;";
                            VMTVA_Talent_Compteur vmTalent_Compteur_Tva = _context.Database.SqlQuery<VMTVA_Talent_Compteur>(sql).FirstOrDefault();
                            if (vmTalent_Compteur_Tva != null)
                            {
                                string strSQLUpdate = " UPDATE TVA_Talent_Compteur ";
                                strSQLUpdate += $" SET TVAT_DATE = '{annee}-01-01'";
                                strSQLUpdate += $" WHERE tale_id = {vmTalent_Compteur_Tva.TALE_ID} ";
                                strSQLUpdate += $" and tvat_Anne = {vmTalent_Compteur_Tva.TVAT_ANNE} ;";

                                sb.AppendLine(strSQLUpdate);

                            }
                            else
                            {
                                string strSQLInsert = " insert into TVA_TALENT_COMPTEUR(TALE_ID, SOCI_CODE, TVAT_ANNE, TVAT_MONT, TVAT_DATE) ";
                                strSQLInsert += $" Values ({talent.TALE_ID}, '{SocieteCode}',{annee}, 0.00 ,'{annee}-01-01') ;";

                                sb.AppendLine(strSQLInsert);

                            }
                        }
                        string sqlTalent = sb.ToString();
                        _context.Database.ExecuteSqlCommand(sqlTalent);

                        //Mise A jour Date Tva pour les Ayant droit

                        sb = new StringBuilder("");

                        StringBuilder strSQL_AyDroit = new StringBuilder();
                        strSQL_AyDroit.AppendLine(" select distinct Ayan_id, Ayan_Nom, Ayan_pren, Ayan_NUME_IDEN_TVA from Ayant_droit ");
                        strSQL_AyDroit.AppendLine(" where soci_code = '001' and AYAN_NUME_IDEN_TVA <> ''");
                        List<VMAyant_droit> listAyantDroit = _context.Database.SqlQuery<VMAyant_droit>(strSQL_AyDroit.ToString()).ToList();
                        foreach (VMAyant_droit ayantDroit in listAyantDroit)
                        {
                            string sql = "SELECT AYAN_ID, TVAA_ANNE, TVAA_DATE from TVA_AD_Compteur ";
                            sql += $" WHERE AYAN_ID = {ayantDroit.AYAN_ID} ";
                            sql += $" AND TVAA_ANNE = {annee} ";
                            VMTVA_AD_Compteur vmAyDroit_Compteur_Tva = _context.Database.SqlQuery<VMTVA_AD_Compteur>(sql).FirstOrDefault();
                            if (vmAyDroit_Compteur_Tva != null)
                            {
                                string strSQLUpdate = " UPDATE TVA_AD_Compteur ";
                                strSQLUpdate += $" SET TVAA_DATE = '{annee}-01-01'";
                                strSQLUpdate += $" WHERE AYAN_ID = {vmAyDroit_Compteur_Tva.AYAN_ID} ";
                                strSQLUpdate += $" AND TVAA_ANNE = {vmAyDroit_Compteur_Tva.TVAA_ANNE} ";
                                sb.AppendLine(strSQLUpdate);
                            }
                            else
                            {
                                string strSQLInsert = " insert into TVA_AD_Compteur (AYAN_ID, SOCI_CODE, TVAA_ANNE, TVAA_MONT, TVAA_DATE) ";
                                strSQLInsert += $" Values ({ayantDroit.AYAN_ID}, '{SocieteCode}',{annee}, 0.00 ,'{annee}-01-01')";
                                sb.AppendLine(strSQLInsert);
                            }
                        }

                        string sqlAyantDroit = sb.ToString();
                        _context.Database.ExecuteSqlCommand(sqlAyantDroit);


                        dbContextTransaction.Commit();
                        return true;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        return false;
                        throw;
                    }

                }
            }
        }
    }
}
