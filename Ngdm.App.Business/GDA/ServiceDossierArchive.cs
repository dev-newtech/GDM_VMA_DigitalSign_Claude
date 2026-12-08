using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Business.RefEntities;
using Ngdm.App.Business.Talents;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Business;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Reports;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static Ngdm.App.Enums.EnumParametrage;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Oeuvres;

namespace Ngdm.App.Business.GDA
{
    public class ServiceDossierArchive : ServiceBase
    {
        MappingContext<AutoMapperGDAConfig> _mappingContext = null;
        public ServiceDossierArchive(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperGDAConfig>(SocieteCode);
        }

        public List<VMDossier_Archive> ListeDossAffaire(VMSearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMDossier_Archive> lstViewModel = new List<VMDossier_Archive>();
                strSQLSelect.AppendLine(" SELECT TALE_ARCH_NOM,TALE_ARCH_PREN,DOSS_ID ,DOSSIER_ARCHIVE.TALE_ARCH_ID,CASE WHEN DOSS_HS IS NULL THEN '' ELSE (CASE WHEN DOSS_HS = 'N' THEN '' ELSE DOSS_HS END)END as doss_Hors_Seq,DOSS_RANG,DOSS_TYPE,DOSS_AFFA_GDM,");
                strSQLSelect.AppendLine("  CASE WHEN DOSS_AFFA_GDM = 'O' THEN CASE WHEN AFFAIRE.OEUV_ID IS NULL THEN AFFAIRE.AFFA_LIBE ELSE OEUVRE.OEUV_TITR END ELSE DOSS_TITR_OEUV END as titre_Oeuv,");
                strSQLSelect.AppendLine("  CASE WHEN DOSS_AFFA_GDM = 'O' THEN AFFAIRE.CATE_OEUV_CODE ELSE DOSSIER_ARCHIVE.CATE_OEUV_CODE END as CATE_OEUV_CODE,");
                strSQLSelect.AppendLine("  CASE WHEN DOSS_AFFA_GDM = 'O' THEN AFFAIRE.ACTI_CODE ELSE DOSSIER_ARCHIVE.ACTI_CODE END as ACTI_CODE, ");
                strSQLSelect.AppendLine("  CASE WHEN DOSS_AFFA_GDM = 'O' THEN CONTRACTANT.CONT_NOM ELSE DOSS_CONT_LIBE END as DOSS_CONT_LIBE, ");
                strSQLSelect.AppendLine("  CASE WHEN DOSS_RANG_STAT ='O' THEN 'Rangé' else 'Archivé' END as rangement,CASE WHEN DOSS_RANG_STAT ='O' THEN DOSS_RANG_ARMO else cast(DOSSIER_ARCHIVE.BOIT_CODE as varchar)END as rang_Armo_Boit,CART_CODE, ");
                strSQLSelect.AppendLine("  DOSSIER_ARCHIVE.SOCI_CODE,DOSS_RANG_STAT,DOSS_RANG_ARMO,DOSS_RANG_DATE,DOSS_RANG_MOUV,DOSS_RANG_DATE_MOUV,DOSS_ARCH_STAT,DOSSIER_ARCHIVE.BOIT_CODE,DOSS_ARCH_DATE,");
                strSQLSelect.AppendLine("  DOSS_ARCH_MOUV,DOSS_ARCH_DATE_MOUV,DOSS_AFFA_GDM,DOSS_AFFA_ID,DOSS_CONT_LIBE,DOSS_CONT_ID,DOSS_TITR_OEUV,DOSS_OEUV_ID,");
                strSQLSelect.AppendLine("  DOSS_TITR_OEUV_REGR,DOSS_OEUV_REGR_ID,DOSS_POUR,DOSS_ETIQ,DOSS_OPER_CODE,DOSS_DATE_CREA,DOSS_DATE_MODI,DOSS_ID,");
                strSQLSelect.AppendLine("  OEUVRE.OEUV_TITR ,OEUVRE.OEUV_ID,OEUVRE.OEUV_REGR,OEUVRE_REGR.OEUV_TITR , DOSSIER_ARCHIVE.CLASS_ID, ");
                strSQLSelect.AppendLine("  Affaire.CATE_OEUV_CODE ,Affaire.ACTI_CODE ,Dossier_archive.CATE_OEUV_CODE ,Dossier_archive.ACTI_CODE ,");
                strSQLSelect.AppendLine("  AFFAIRE.AFFA_CONT_COUR_ID,AFFAIRE.AFFA_CLAU_PCTG,AFFAIRE.AFFA_TYPE_CLOT,Dossier_archive.DOSS_TYPE_CLOT,");
                strSQLSelect.AppendLine("  CONTRACTANT.CONT_NOM,CONTRACTANT.CONT_PREN,DOSS_HS ");
                strSQLFrom.AppendLine(" FROM Dossier_Archive ");
                strSQLFrom.AppendLine(" LEFT JOIN AFFAIRE ON AFFA_ID = DOSS_AFFA_ID and AFFAIRE.SOCI_CODE =Dossier_archive.SOCI_CODE");
                strSQLFrom.AppendLine(" LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN OEUVRE AS OEUVRE_REGR ON OEUVRE.OEUV_REGR = OEUVRE_REGR.OEUV_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT ON CONTRACTANT.CONT_ID = AFFAIRE.AFFA_CONT_COUR_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN BOITE ON DOSSIER_ARCHIVE.BOIT_CODE = BOITE.BOIT_CODE AND DOSSIER_ARCHIVE.SOCI_CODE = BOITE.SOCI_CODE");
                strSQLFrom.AppendLine(" LEFT JOIN TALENT_ARCHIVE ON DOSSIER_ARCHIVE.TALE_ARCH_ID = TALENT_ARCHIVE.TALE_ARCH_ID AND DOSSIER_ARCHIVE.SOCI_CODE = TALENT_ARCHIVE.SOCI_CODE");
                strSQLWhere.AppendLine($" and DOSSIER_ARCHIVE.SOCI_CODE = '{SocieteCode}' AND DOSS_TYPE = '{CST_Archives.STI_ARCHIVE_AFFFAIRE_CODE}'");
                if (critere.CritereItemId != null)
                    strSQLWhere.AppendLine($" AND DOSSIER_ARCHIVE.TALE_ARCH_ID={critere.CritereItemId}");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMDossier_Archive>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public VMDossier_Archive SaveDossierArchive(VMDossier_Archive item)
        {
            ServiceGDATalent _serviceTalentArchive = new ServiceGDATalent(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        item.DOSS_HS = item.DOSS_HS_BOOL.ToStrBool();
                        item.DOSS_POUR = (item.DOSS_POUR == null) ? "N" : item.DOSS_POUR;
                        item.DOSS_ARCH_STAT = (item.DOSS_RANG_STAT == "O") ? "N" : "O";
                        Dossier_Archive model = null;
                        if (item.DOSS_ID == 0)
                        {
                            // Pour le besoin du rojet Digital Sign
                            // 2018/11/28
                            // YTR & SST
                            // Compléter les champs manquant dIdOeuv et dIdCont
                            ServiceAffaire serviceAffaire = new ServiceAffaire(CurrentUser);
                            VMAffaire affaireItem = serviceAffaire.GetAffaire(item.DOSS_AFFA_ID);
                            item.DOSS_CONT_ID = affaireItem.AFFA_CONT_COUR_ID;
                            item.DOSS_OEUV_ID = affaireItem.OEUV_ID;

                            decimal? PremIndexAuto = _serviceTalentArchive.GetTalentArchive(item.TALE_ARCH_ID).TALE_ARCH_INDX;
                            // item.DOSS_RANG = _serviceCommun.GetNewEntityRank<VMDossier_Archive>(_context, item);
                            item.DOSS_RANG = getNewRankDossierArchive(item);
                            model = GetModelForInsert<VMDossier_Archive, Dossier_Archive>(_context, item);
                            model.DOSS_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            VMDossier_Archive currentDoss = GetDossier_Archive(item.TALE_ARCH_ID, item.DOSS_TYPE, item.DOSS_RANG);
                            if (currentDoss.DOSS_TITR_OEUV != item.DOSS_TITR_OEUV
                                || currentDoss.DOSS_CONT_LIBE != item.DOSS_CONT_LIBE
                                || currentDoss.CATE_OEUV_CODE != item.CATE_OEUV_CODE
                                || currentDoss.ACTI_CODE != item.ACTI_CODE)
                                item.DOSS_ETIQ = CST_Common.STI_OUI;
                            else
                                item.DOSS_ETIQ = CST_Common.STI_NON;
                            model = GetModelForUpdate<VMDossier_Archive, Dossier_Archive>(_context, item, m => m.DOSS_ID == item.DOSS_ID);
                        }
                        model.DOSS_DATE_MODI = DateTime.Now;
                        model.DOSS_OPER_CODE = CurrentUser.UserLogin;
                        _context.SaveChanges();
                        _mappingContext.SetViewModel<Dossier_Archive, VMDossier_Archive>(model, item);
                        dbContextTransaction.Commit();
                        return item;
                    }
                    catch (System.Exception ex)
                    {
                        //string str = ex.Message;
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public VMDossier_Archive UpdateDossierArchive(EFDbContext _context, VMDossier_Archive item)
        {
            try
            {
                Dossier_Archive model = GetModelForUpdate<VMDossier_Archive, Dossier_Archive>(_context, item, m => m.DOSS_ID == item.DOSS_ID);
                model.DOSS_DATE_MODI = DateTime.Now;
                model.DOSS_OPER_CODE = CurrentUser.UserLogin;
                _context.SaveChanges();
                _mappingContext.SetViewModel<Dossier_Archive, VMDossier_Archive>(model, item);
                return item;
            }
            catch
            {
                throw;
            }
        }
        public VMDossier_Archive GetDossier_Archive(decimal taleArchId, string type, decimal rang)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Dossier_Archive model = _context.Dossier_Archive.FirstOrDefault(t => t.TALE_ARCH_ID == taleArchId
                 && t.SOCI_CODE == SocieteCode && t.DOSS_TYPE == type && t.DOSS_RANG == rang);
                if (model != null)
                {
                    return _mappingContext.GetViewModel<Dossier_Archive, VMDossier_Archive>(model);
                }
                return null;
            }
        }

        private decimal getNewRankDossierArchive(VMDossier_Archive item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Dossier_Archive> listModel = _context.Dossier_Archive.Where(t => t.TALE_ARCH_ID == item.TALE_ARCH_ID && t.DOSS_TYPE == item.DOSS_TYPE && t.SOCI_CODE == SocieteCode).ToList();
                if (listModel.Any() == false)
                {
                    return 1;
                }
                decimal maxExistingRank = listModel.OrderByDescending(t => t.DOSS_RANG).FirstOrDefault().DOSS_RANG;
                return maxExistingRank + 1;
            }
        }

        public string GetCommentaireDocumentArchMandatByTalent(decimal? idTalentArchive)
        {
            StringBuilder sbCommentaire = new StringBuilder("");
            string commentaire = "";
            if (idTalentArchive == null)
                return commentaire;
            using (EFDbContext _context = new EFDbContext())
            {
                List<Document_Archive_Mandat> listModel = _context.Document_Archive_Mandat.Where(t => t.TALE_ARCH_ID == idTalentArchive
                && t.SOCI_CODE == SocieteCode).ToList();
                if (listModel.Any())
                {
                    foreach (Document_Archive_Mandat doc in listModel)
                    {
                        sbCommentaire.AppendLine($"- {doc.DOAA_DESC} : {doc.DOAA_COMM}");
                    }
                }
            }
            commentaire = sbCommentaire.ToString();
            return commentaire;
        }
        /*
          Public Function getCommentaireDocumentArchMandatByTalent(ByVal strSociete As String, ByVal IdTalent As String) As String

    Dim strSQL As String
    Dim recTemp As New ADODB.Recordset
    On Error GoTo getCommentaireDocumentArchMandatByTalent_err
    Dim i As Integer
    i = 0
    strSQL = ""
    
    getCommentaireDocumentArchMandatByTalent = ""
    strSQL = "SELECT * FROM DOCUMENT_Archive_MANDAT Where TALE_ARCH_ID = '" & IdTalent & "'" & _
            " AND Soci_Code = '" & strSociete & "'"


    With recTemp
        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open strSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
    End With
    While Not recTemp.EOF
        If recTemp!DOAA_COMM <> "" And Not IsNull(recTemp!DOAA_COMM) Then
            If i > 0 Then
                getCommentaireDocumentArchMandatByTalent = getCommentaireDocumentArchMandatByTalent & vbCrLf
            End If
            getCommentaireDocumentArchMandatByTalent = getCommentaireDocumentArchMandatByTalent & "- " & recTemp!DOAA_Desc & ": " & recTemp!DOAA_COMM
        
            i = i + 1
        End If
      
        */

        public VMDossier_Archive RelantionAffaireDossierExiste(VMDossier_Archive item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "SELECT *";
                strSQL += " FROM Dossier_Archive ";
                strSQL += $" Where DOSS_AFFA_ID = {item.DOSS_AFFA_ID} AND SOCI_CODE='{SocieteCode}'";
                if (item.DOSS_ID != 0)
                    strSQL += $" AND DOSS_ID <> {item.DOSS_ID}";
                //MCA 02/07/2018 
                //fiche 538
                VMDossier_Archive dossArch = _context.Database.SqlQuery<VMDossier_Archive>(strSQL).FirstOrDefault();
                if (dossArch != null)
                    dossArch = UnDossier(dossArch.DOSS_ID);

                return dossArch;
            }
        }

        private VMDossier_Archive UnDossier(decimal dossID)
        {
            VMSearchCritere critere = new VMSearchCritere();
            critere.CritereItemId = dossID;
            List<VMDossier_Archive> lstDossierArhive = ListeDossAffaire(critere);
            if (lstDossierArhive.Any())
            {
                return lstDossierArhive.FirstOrDefault();
            }
            return null;
        }

        public VMDossier_Archive GetDossierMandat(decimal? idTalent)
        {
            ServiceGDATalent _serviceGDATalent = new ServiceGDATalent(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                VMTalent_Archive currentTalent_Arch = _serviceGDATalent.GetTalentArchive(idTalent);
                Dossier_Archive model = _context.Dossier_Archive.FirstOrDefault(t => t.TALE_ARCH_ID == idTalent
                && t.SOCI_CODE == SocieteCode && t.DOSS_TYPE == CST_Archives.STI_ARCHIVE_MANDAT_CODE);
                VMDossier_Archive dossArch;

                if (model != null)
                    dossArch = _mappingContext.GetViewModel<Dossier_Archive, VMDossier_Archive>(model);
                else
                    dossArch = new VMDossier_Archive { DOSS_RANG_STAT = "O", DOSS_RANG_DATE = DateTime.Now };

                dossArch.TALE_ARCH_NOM = currentTalent_Arch.TALE_ARCH_NOM;
                dossArch.TALE_ARCH_PREN = currentTalent_Arch.TALE_ARCH_PREN;
                return dossArch;
            }
        }

        public VMDossier_Archive GetDossierArchiveAffaire(string userSocieteLoginCode, decimal idAffaire)
        {
            VMDossier_Archive viewModel = null;
            VMSearchCritere critere = new VMSearchCritere();
            viewModel = ListeDossAffaire(critere).FirstOrDefault(a => a.DOSS_AFFA_ID == idAffaire);
            if (viewModel == null)
                return new VMDossier_Archive();

            ServiceGDABoite _serviceGDABoite = new ServiceGDABoite(CurrentUser);
            viewModel.BoiteArchive = _serviceGDABoite.GetBoiteArchive(viewModel.BOIT_CODE, viewModel.DOSS_TYPE);

            ServiceGDACarton _serviceGDACarton = new ServiceGDACarton(CurrentUser);
            viewModel.CartonArchive = _serviceGDACarton.GetCartonArchive(viewModel.CART_CODE, viewModel.DOSS_TYPE);
            return viewModel;
        }

        public VMDossier_Archive GetDossierArchiveDecompte(VMDecompte itemDecompte)
        {
            VMDossier_Archive viewModel = null;
            using (EFDbContext _context = new EFDbContext())
            {
                ServiceGDATalent _serviceTalentArchive = new ServiceGDATalent(CurrentUser);
                VMTalent_Archive talentArchive = _serviceTalentArchive.GetTalentArchive(itemDecompte.TALE_ARCH_ID);
                Dossier_Archive model = _context.Dossier_Archive.FirstOrDefault(t => t.TALE_ARCH_ID == itemDecompte.TALE_ARCH_ID
                && t.SOCI_CODE == SocieteCode && t.DOSS_TYPE == CST_Archives.STI_ARCHIVE_DECOMPTE_CODE && t.DOSS_AFFA_ID == itemDecompte.AFFA_ID);

                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Dossier_Archive, VMDossier_Archive>(model);
                    viewModel.TALE_ARCH_NOM = talentArchive.TALE_ARCH_NOM;
                    viewModel.TALE_ARCH_PREN = talentArchive.TALE_ARCH_PREN;
                    viewModel.DateDernierDecompte = GetDateDernierDecompte(itemDecompte.CLAU_ID, 0);
                }
                else
                {
                    viewModel = new VMDossier_Archive();
                    viewModel.DOSS_TYPE = CST_Archives.STI_ARCHIVE_DECOMPTE_CODE;
                    viewModel.TALE_ARCH_ID = itemDecompte.TALE_ARCH_ID;
                    viewModel.TALE_ARCH_NOM = talentArchive.TALE_ARCH_NOM;
                    viewModel.TALE_ARCH_PREN = talentArchive.TALE_ARCH_PREN;
                    viewModel.SOCI_CODE = SocieteCode;
                    viewModel.DOSS_RANG_STAT = CST_Common.STI_OUI;
                    viewModel.DOSS_ARCH_STAT = CST_Common.STI_NON;
                    viewModel.DOSS_AFFA_ID = itemDecompte.AFFA_ID;
                    viewModel.DOSS_OEUV_ID = itemDecompte.OEUV_ID;
                    //viewModel.DOSS_RANG = getNewRankDossierArchive(viewModel);
                    viewModel.DateDernierDecompte = GetDateDernierDecompte(itemDecompte.CLAU_ID, 0);

                    SaveDossierArchive(viewModel);
                }
                return viewModel;
            }
        }

        public VMDossier_Archive GetDossierArchiveFromDocArchDecompte(VMDocument_Archive_Decompte docArchDecompte)
        {
            VMDossier_Archive viewModel = null;
            using (EFDbContext _context = new EFDbContext())
            {
                ServiceGDATalent _serviceTalentArchive = new ServiceGDATalent(CurrentUser);
                VMTalent_Archive talentArchive = _serviceTalentArchive.GetTalentArchive(docArchDecompte.TALE_ARCH_ID);
                Dossier_Archive model = _context.Dossier_Archive.FirstOrDefault(t => t.TALE_ARCH_ID == docArchDecompte.TALE_ARCH_ID
                && t.SOCI_CODE == SocieteCode && t.DOSS_TYPE == CST_Archives.STI_ARCHIVE_DECOMPTE_CODE
                && t.DOSS_AFFA_ID == docArchDecompte.AFFA_ID && t.DOSS_RANG == docArchDecompte.DOSS_RANG);

                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Dossier_Archive, VMDossier_Archive>(model);
                    viewModel.CLASS_ID = docArchDecompte.CLASS_ID;
                    viewModel.DOSS_RANG_DATE = docArchDecompte.DOAA_DATE_CLASS;
                    viewModel.DOSS_RANG_DATE_MOUV = DateTime.Now;
                    viewModel.DOSS_RANG_MOUV = docArchDecompte.DOAA_COMM;
                    viewModel.BOIT_CODE = null;
                    //Dans le champ Armo de tt les dossier de type 'DEC'
                    //tout les valeur sont affecté au CLASS_ID et non au CLASS_CODE
                    viewModel.DOSS_RANG_ARMO = docArchDecompte.CLASS_ID.ToString();
                    viewModel.DOSS_ARCH_DATE = null;
                    viewModel.DOSS_ARCH_DATE_MOUV = null;
                    viewModel.DOSS_ARCH_MOUV = docArchDecompte.DOAA_COMM;
                    //viewModel = SaveDossierArchive(viewModel);
                }
                return viewModel;
            }
        }

        public DateTime? GetDateDernierDecompte(decimal idClause, int idDecompte)
        {
            //on prend la plus grande date des décomptes d'une clause

            #region VB6
            //        Dim strSQL As String
            //Dim recDeco As New ADODB.Recordset

            //On Error GoTo Gestion_Err

            //If strIdClause = "" Then strIdClause = "0"
            //strSQL = "SELECT MAX(DECO_DATE) AS DateDecompte FROM Decompte WHERE CLAU_ID=" & strIdClause _
            //        & " AND DECO_RANG <> " & strIdDecompte & " GROUP BY CLAU_ID"


            //With recDeco
            //    If Not (.State = adStateClosed) Then
            //        .Close
            //    End If
            //    'PAD 22102010
            //       .CursorLocation = adUseClient
            //       .Properties("Update Criteria").Value = adCriteriaTimeStamp
            //    'PAD 22102010
            //    .Open strSQL, cn, adOpenForwardOnly, adLockReadOnly, adCmdText
            //    If.RecordCount = 0 Then
            //        DateDuDernierDecompte = Null
            //    Else
            //        .MoveFirst
            //        DateDuDernierDecompte = !DateDecompte
            //    End If
            //End With
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                strSQL = "SELECT MAX(DECO_DATE) ";
                strSQL += " FROM Decompte ";
                strSQL += $" WHERE CLAU_ID = {idClause} AND DECO_RANG <> {idDecompte} AND SOCI_CODE='{SocieteCode}'";
                strSQL += " GROUP BY CLAU_ID ";

                DateTime? DateDernierDecompte = _context.Database.SqlQuery<DateTime>(strSQL).FirstOrDefault();

                return DateDernierDecompte;
            }

        }
        public void MAJReedition(EFDbContext _context, VMDocument_Archive item, bool bEditer = false)
        {
            string szSQL = "";
            if (item.DOSS_RANG != 0)
            {
                if (bEditer)
                {
                    szSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='O' WHERE TALE_ARCH_ID ='{item.TALE_ARCH_ID}' AND DOSS_RANG = {item.DOSS_RANG}";
                }
                else
                {
                    szSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='N' WHERE TALE_ARCH_ID ='{item.TALE_ARCH_ID}' AND DOSS_RANG = {item.DOSS_RANG}";
                }
            }
            else if (item.TALE_ID != 0)
                szSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='O' WHERE TALE_ARCH_ID IN (SELECT TALE_ARCH_ID FROM TALENT_ARCHIVE WHERE TALE_ID ='{item.TALE_ID}')";
            else if (item.DOSS_AFFA_ID != 0)
                szSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='O' WHERE DOSS_AFFA_ID ={item.DOSS_AFFA_ID} ";
            else if (item.DOSS_OEUV_ID != null)
                szSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='O' WHERE DOSS_OEUV_ID ={item.DOSS_OEUV_ID}";

            _context.Database.ExecuteSqlCommand(szSQL);
        }

        public VMDossier_Archive Delete(VMDossier_Archive item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "DELETE FROM DOSSIER_ARCHIVE  ";
                ChaineSQL += $"WHERE DOSS_ID  = '{item.DOSS_ID}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }

        public VMClasseur AjoutClasseur(string classCode, string classeType = CST_Archives.STI_ARCHIVE_DECOMPTE_CODE)
        {
            VMClasseur viewModel = new VMClasseur();
            viewModel.CLASS_CODE = classCode;
            viewModel.CLASS_TYPE = classeType;
            Classeur model = null;
            using (EFDbContext _context = new EFDbContext())
            {
                model = GetModelForInsert<VMClasseur, Classeur>(_context, viewModel);
                model.CLASS_OPER_CODE = CurrentUser.UserLogin;
                model.CLASS_DATE_CREA = DateTime.Now;
                model.CLASS_DATE_MODI = DateTime.Now;
                // Sauvegarde finale dans la base de donnéers
                _context.SaveChanges();
                _mappingContext.SetViewModel<Classeur, VMClasseur>(model, viewModel);
            }
            return viewModel;
        }
    }
}
