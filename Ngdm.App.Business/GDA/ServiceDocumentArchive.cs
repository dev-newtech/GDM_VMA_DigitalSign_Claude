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
using Ngdm.App.Business.Contrats;

namespace Ngdm.App.Business.GDA
{
    public class ServiceDocumentArchive : ServiceBase
    {
        MappingContext<AutoMapperGDAConfig> _mappingContext = null;

        public List<VMDocument_Archive_Mandat> ListeMandat(VMSearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMDocument_Archive_Mandat> lstViewModel = new List<VMDocument_Archive_Mandat>();
                strSQLSelect.AppendLine("SELECT DOAR_ID ,CASE WHEN MAND_SOCI_ORIG IS NULL THEN DOCUMENT_Archive_Mandat.SOCI_CODE ELSE MAND_SOCI_ORIG END , ");
                strSQLSelect.AppendLine("TYDM_LIBE,METI_LIBE,DOAA_DATE_DOCU,DOAA_DATE_CLASS,DOAA_NUME_STAT,  ");
                strSQLSelect.AppendLine(" DOAA_DATE_NUME ,TALE_ARCH_ID,DOSS_RANG,DOSS_TYPE,DOAA_COMM,DOAA_ORIG,DOAA_DESC,");
                strSQLSelect.AppendLine(" DOAA_OPER_CODE,DOAA_DATE_CREA,DOAA_DATE_MODI,DOCUMENT_Archive_Mandat.SOCI_CODE,DOAA_DATE_DOCU,DOAA_DATE_CLASS,DOAA_DATE_RESI,");
                strSQLSelect.AppendLine(" DOCUMENT_Archive_Mandat.TYDM_CODE,DOCUMENT_Archive_Mandat.METI_CODE,DOCUMENT_Archive_Mandat.SOCI_CODE,DOCUMENT_Archive_Mandat.MAND_ID, ");
                strSQLSelect.AppendLine(" DOCUMENT_Archive_Mandat.DOAA_DATE_FIN, DOAA_DATE_DEBU_MAND_RESI ");
                strSQLFrom.AppendLine(" FROM DOCUMENT_Archive_Mandat ");
                strSQLFrom.AppendLine(" LEFT JOIN TYPE_DOCUMENT_MANDAT ON TYPE_DOCUMENT_MANDAT.TYDM_CODE = DOCUMENT_Archive_Mandat.TYDM_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN METIER ON METIER.METI_CODE = DOCUMENT_Archive_Mandat.METI_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN MANDAT ON DOCUMENT_Archive_Mandat.MAND_ID = MANDAT.MAND_ID ");
                strSQLWhere.AppendLine($" and DOCUMENT_Archive_MANDAT.SOCI_CODE = '{SocieteCode}' AND TALE_ARCH_ID={critere.CritereItemId} AND DOSS_RANG=1");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMDocument_Archive_Mandat>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public VMDocument_Archive_Mandat DeleteDocMandat(VMDocument_Archive_Mandat item)
        {
            ServiceMandat _serviceMandat = new ServiceMandat(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                decimal? idMandat = item.MAND_ID;
                string ChaineSQL = "DELETE FROM Document_ARCHIVE_MANDAT  ";
                ChaineSQL += $"WHERE DOAR_ID   = '{item.DOAR_ID}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
                #region
                /* 
                 *   If tDocument.IdMandat <> "" Then
           'si le Mandat GDM est créer coté GDA on peut le supprimer ( MAND_CREA_IN_GDA = 'O')
           If cMandat.isMandatCreatInGDA(tDocument.IdMandat, tDocument.societe) Then
               cMandat.SupprimerMandatCreaInGDA(tDocument.IdMandat)
           Else
               Call cMandat.UpdateMandatStatutArchivage(CStr(tDocument.IdMandat), STI_NON)
               Call cMandat.AnnuleDateScanMandat(CStr(tDocument.IdMandat))
           End If
       End If*/
                #endregion
                if (idMandat != null)
                {// 'si le Mandat GDM est créer coté GDA on peut le supprimer ( MAND_CREA_IN_GDA = 'O')
                    if (_serviceMandat.isMandatCreatInGDA(idMandat))
                        _serviceMandat.SupprimerMandatCreaInGDA(idMandat);
                    else
                    {
                        _serviceMandat.UpdateMandatStatutArchivage(idMandat, CST_Common.STI_NON);
                        _serviceMandat.AnnuleDateScanMandat(idMandat);
                    }
                }
            }
            return item;
        }

        public VMDocument_Archive_Mandat GetDocumentArchMandatByTaleSocTypDoc(VMDocument_Archive_Mandat item, string typeMand)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                //_context.Contrat.FirstOrDefault(t => t.AFFA_ID == idAffaire && t.COTY_CODE == typeDoc && t.SOCI_CODE == SocieteCode);
                item.TYDM_LIBE = _context.Type_Document_Mandat.FirstOrDefault(t=>t.TYDM_CODE== item.TYDM_CODE).TYDM_LIBE;
                string strSQL = "";
                 strSQL = $"SELECT * FROM DOCUMENT_Archive_MANDAT Where TALE_ARCH_ID = '{item.TALE_ARCH_ID}'";
                strSQL += $" AND Soci_Code = '{SocieteCode}' AND TYDM_CODE in ( {typeMand.ToSqlValue()})";
                List<VMDocument_Archive_Mandat> lstViewModel = _context.Database.SqlQuery<VMDocument_Archive_Mandat>(strSQL).ToList();
                if (lstViewModel.Any())
                {
                    item.isExistGDA = true;
                }
                // retourner le item car on besoin du  item.TYDM_LIBE
                return item;
            }

        }

        //
        [StiMethodAttribute(STIClass = "FrmListDocument", Vb6Function = "cboRef_LostFocus")]
        public VMDocument_Archive AfterCboTypeDocChanged(VMDocument_Archive item, ref VMDataRule dataRule)
        {
            ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
            #region
            /*Set cContrat = New STIcontrat
        Set recTemp = New ADODB.Recordset
        'Vérifie si un document existe en Gdm
        Set recTemp = cContrat.UnContrat(tSociete.Code, frmDossier.txtAffaId, cboRef.BoundText)
        If (Not recTemp.EOF And Not recTemp.BOF) Then bDocumentGdm = True
        'Vérifie si un document existe en Gda
        bDocumentGda = cDocument.DocumentGdaExiste(TesterNull(tDossier.IdAffaire), cboRef.BoundText)
        If Action = tacModification And cboRef.BoundText <> tDocument.typeDocument And _
            (bDocumentGda Or bDocumentGdm) Then
            Call MsgBox("Impossible de sélectionner ce type de document car il existe déjà en Gda et/ou en Gdm!", vbCritical)
            AfficheDataCombo cboRef, tDocument.typeDocument
        Else
            If Action = tacCreation And bDocumentGda Then
                Call MsgBox("Impossible de sélectionner ce type de document car il existe déjà en Gda!", vbCritical)
                AfficheDataCombo cboRef, tDocument.typeDocument
            Else
                If bDocumentGdm Then
                    txtDateDocument = Replace(TesterNull(recTemp.Fields("COTR_DATE_DOCU"), ""), "/", "")
                    txtDescriptif = TesterNull(recTemp.Fields("COTR_DESC"), "")
                    txtCommentaire = TesterNull(recTemp.Fields("COTR_COMM"), "")
                Else
                    If txtDescriptif = "" Then
                        txtDescriptif = cboRef.Text
                    End If
                End If
            End If
       End If

             */
            #endregion
            // MCA : Ne pas oublier de remplir le COTY_LIBE
            // TO DO remplir COTY_LIBE
            item.COTY_LIBE = _serviceContrat.GetTypeContrat(item.COTY_CODE).COTY_LIBE;
            if (item.DOSS_AFFA_ID != null)
            {
                VMContrat vmContrat = _serviceContrat.GetContrat(item.DOSS_AFFA_ID.GetDecimalValue(), item.COTY_CODE);
               bool isDocumentGdaExiste = DocumentGdaExiste(item.DOSS_AFFA_ID,item.COTY_CODE);
                item.isDocumentExisteGdm = (vmContrat != null) ? true : false;
                if (item.DocumentArchiveAction == EnumDocumentArchiveAction.ModificationDocumentArchive
                    && item.COTY_CODE != item.AncienTypeDocument
                    && (item.isDocumentExisteGdm || isDocumentGdaExiste))
                {
                    dataRule.Message = "  Impossible de sélectionner ce type de document car il existe déjà en Gda et/ ou en Gdm!";
                }
                else
                {
                    if (item.DocumentArchiveAction == EnumDocumentArchiveAction.CreationDocumentArchive && isDocumentGdaExiste)
                    {
                        dataRule.Message = "Impossible de sélectionner ce type de document car il existe déjà en Gda!";
                    }
                    else
                    {
                        if (item.isDocumentExisteGdm)
                        {
                            item.DOAR_DATE_DOCU = vmContrat.COTR_DATE_DOCU;
                            item.DOAR_DESC = vmContrat.COTR_DESC;
                            item.DOAR_COMM = vmContrat.COTR_COMM;
                        }
                    }
                }
            }
            return item;
        }

        public bool DocumentGdaExiste(decimal? idAffaire , string typeContrat)
        {
            string strSQL = "";
            List<VMTalent_Archive> lstViewModel = new List<VMTalent_Archive>();
            using (EFDbContext _context = new EFDbContext())
            {
                strSQL = " select * from talent_archive t ";
                strSQL += " left join dossier_archive d on t.tale_arch_id = d.tale_arch_id ";
                strSQL += " left join document_archive do on do.tale_arch_id = d.tale_arch_id and do.doss_rang = d.doss_rang ";
                strSQL += $" Where doss_affa_id = {idAffaire} and t.soci_code = '{SocieteCode}' and coty_code = '{typeContrat}'";
                lstViewModel = _context.Database.SqlQuery<VMTalent_Archive>(strSQL).ToList();
                return lstViewModel.Any();
            }
        }

        public VMDocument_Archive_Mandat SaveDocumentArchiveMandat(VMDocument_Archive_Mandat item)
        {

            ServiceGDATalent _serviceTalentArchive = new ServiceGDATalent(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            DateTime? strDateMandatResilie;
            bool isNewMandat = item.IsNewDocMandat;
            decimal? idTalentGdm = null;

            using (EFDbContext _context = new EFDbContext())
            {
                idTalentGdm = _context.Talent_Archive.FirstOrDefault(t => t.TALE_ARCH_ID == item.TALE_ARCH_ID)?.TALE_ID;
                bool isTalentGdm = idTalentGdm != null;

                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        Document_Archive_Mandat model = null;
                        if (item.DOAR_ID == 0)
                        {
                            //decimal? PremIndexAuto = _serviceTalentArchive.GetTalentArchive(item.TALE_ARCH_ID).TALE_ARCH_INDX;
                            //// item.DOSS_RANG = _serviceCommun.GetNewEntityRank<VMDossier_Archive>(_context, item);
                            //item.DOSS_RANG = getNewRankDossierArchive(item);
                            model = GetModelForInsert<VMDocument_Archive_Mandat, Document_Archive_Mandat>(_context, item);
                            model.DOAA_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            if (item.DOAA_DATE_DEBU_MAND_RESI != null)
                                strDateMandatResilie = item.DOAA_DATE_DEBU_MAND_RESI;
                           
                            model = GetModelForUpdate<VMDocument_Archive_Mandat, Document_Archive_Mandat>(_context, item, m => m.DOAR_ID == item.DOAR_ID);
                        }
                        model.DOAA_DATE_MODI = DateTime.Now;
                        model.DOAA_OPER_CODE = CurrentUser.UserLogin;

                        // En création, on doit réer un mandat dans GDM
                        // si c'est un talent GDM
                        if (isNewMandat && isTalentGdm)
                        {
                            ServiceMandat serviceMandat = new ServiceMandat(CurrentUser);
                            decimal? idMandatGdm = serviceMandat.MiseMandatGdmClassement(_context, item, idTalentGdm.Value);
                            if (idMandatGdm != null)
                            {
                                model.MAND_ID = idMandatGdm;
                            }
                        }

                        _context.SaveChanges();
                        _mappingContext.SetViewModel<Document_Archive_Mandat, VMDocument_Archive_Mandat>(model, item);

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

        public List<VMDocument_Archive> Liste(VMSearchCritere critere)
        {
            return GetList(critere.CritereItemId.GetDecimalValue(), critere.CritereSelection.GetDecimalValue(), critere.SortField.GetDecimalValue());
        }

        public ServiceDocumentArchive(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperGDAConfig>(SocieteCode);
        }

        public VMDocument_Archive SaveDocumentArchive(VMDocument_Archive item)
        {

            ServiceGDATalent _serviceTalentArchive = new ServiceGDATalent(CurrentUser);
            ServiceDossierArchive _serviceDossierArchive = new ServiceDossierArchive(CurrentUser);
            ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        Document_Archive model = null;
                        if (item.DOAR_ID == 0)
                        {
                            model = GetModelForInsert<VMDocument_Archive, Document_Archive>(_context, item);
                            model.DOAR_DATE_CREA = DateTime.Now;
                            //cDossier.MAJReedition(CStr(tDocument.IdTalent), , , CStr(tDocument.Rang), True)
                            _serviceDossierArchive.MAJReedition(_context,item, true);

                            if (item.DOSS_AFFA_ID != null)
                                _serviceContrat.MiseContratGdmClassement(_context, item);
                                   
                        }
                        else
                        {
                            model = GetModelForUpdate<VMDocument_Archive, Document_Archive>(_context, item, m => m.DOAR_ID == item.DOAR_ID);
                        }
                        model.DOAR_DATE_MODI = DateTime.Now;
                        model.DOAR_OPER_CODE = CurrentUser.UserLogin;
                        _context.SaveChanges();
                        _mappingContext.SetViewModel<Document_Archive, VMDocument_Archive>(model, item);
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


        public VMDocument_Archive Delete(VMDocument_Archive item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "DELETE FROM Document_ARCHIVE  ";
                ChaineSQL += $"WHERE DOAR_ID   = '{item.DOAR_ID}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }

        public List<VMDocument_Archive> GetList(decimal TaleArchID, decimal rang, decimal sortField)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMDocument_Archive> lstViewModel = new List<VMDocument_Archive>();
                strSQLSelect.AppendLine(" SELECT DOAR_ID ,COTY_LIBE,DOAR_DESC,DOAR_NBRE_EXEM,DOAR_DATE_DOCU,DOAR_DATE_CLASS, ");
                strSQLSelect.AppendLine("  DOAR_NUME_STAT,DOAR_DATE_NUME,DOCUMENT_Archive.TALE_ARCH_ID,DOCUMENT_Archive.DOSS_RANG,DOCUMENT_Archive.COTY_CODE,DOAR_COMM,");
                strSQLSelect.AppendLine("  DOAR_OPER_CODE,DOAR_DATE_CREA,DOAR_DATE_MODI,DOAR_COMM,DOCUMENT_Archive.SOCI_CODE,DOAR_DATE_DOCU, ");
                strSQLSelect.AppendLine("  DOAR_DATE_CLASS,DOAR_DATE_NUME,DOAR_REPR ,DOSS_AFFA_ID ,DOSS_AFFA_GDM");
                strSQLFrom.AppendLine(" FROM DOCUMENT_Archive ");
                strSQLFrom.AppendLine(" LEFT JOIN TYPE_CONTRAT ON TYPE_CONTRAT.COTY_CODE = DOCUMENT_Archive.COTY_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN Dossier_Archive ON Dossier_Archive.TALE_ARCH_ID = DOCUMENT_Archive.TALE_ARCH_ID ");
                strSQLFrom.AppendLine(" and Dossier_Archive.DOSS_RANG = DOCUMENT_Archive.DOSS_RANG and Dossier_Archive.SOCI_CODE = DOCUMENT_Archive.SOCI_CODE and Dossier_Archive.DOSS_TYPE='AFF'");

                strSQLWhere.AppendLine($" and DOCUMENT_Archive.SOCI_CODE = '{SocieteCode}' AND DOCUMENT_Archive.TALE_ARCH_ID = {TaleArchID}  AND DOCUMENT_Archive.DOSS_RANG ={rang} ");
                if (sortField != 0)
                    strSQLSort.AppendLine($" ORDER BY {sortField}  ASC");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMDocument_Archive>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        /// <summary>
        /// Aprés numérisation , mettre à jour la date num et la statut du document
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public void MiseAJourArchive(VMDocument_Archive item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " UPDATE Document_Archive ";
                ChaineSQL += $" SET DOAR_DATE_NUME ='{DateTime.Today.ToSqlDate()}'";
                ChaineSQL += $" ,DOAR_NUME_STAT='{CST_Common.STI_OUI}',DOAR_REPR='{CST_Common.STI_OUI}' ";
                ChaineSQL += $" WHERE TALE_ARCH_ID = '{item.TALE_ARCH_ID}'";
                ChaineSQL += $" AND DOSS_RANG = '{item.DOSS_RANG}'";
                ChaineSQL += $" AND COTY_CODE   = '{item.COTY_CODE}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
        }

        public void MiseAJourArchiveMandat(VMDocument_Archive_Mandat item)
        {
            #region
            /*    Public Sub MiseAJourArchiveMandat(szDateAncienneFiche As String, IdTalentGda As String, RangDossier As String, IdDocument As String)
On Error GoTo Gestion_Err


'********************************
'Mise à jour Base NGDM
'Attention les dates dans Artmedia et VMA sont au format AAAAMMJJ

SQL = "UPDATE Document_Archive_Mandat SET DOAA_DATE_NUME ='" & Date & "', DOAA_NUME_STAT='" & STI_OUI & "'" & _
      " WHERE TALE_ARCH_ID='" & IdTalentGda & "' AND DOSS_TYPE='MAN' AND DOSS_RANG='" & RangDossier & "' AND DOAR_ID='" & IdDocument & "'"

cn.Execute SQL
*/
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "";
                    ChaineSQL = " UPDATE Document_Archive_Mandat ";
                ChaineSQL += $" SET DOAA_DATE_NUME ='{DateTime.Today.ToSqlDate()}'";
                ChaineSQL += $" ,DOAA_NUME_STAT='{CST_Common.STI_OUI}'  ";
                ChaineSQL += $" WHERE TALE_ARCH_ID = {item.TALE_ARCH_ID}";
                ChaineSQL += $" AND DOSS_TYPE= 'MAN' ";
                ChaineSQL += $" AND DOSS_RANG   = {item.DOSS_RANG}";
                ChaineSQL += $" AND DOAR_ID   = {item.DOAR_ID}";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
        }

        public List<VMDocument_Archive_Acte_Notorite> GetListDocumentActNotorite(decimal TaleArchID, decimal rang)
        {

            /*
             * strSQL = "SELECT DOAR_ID AS ID,DOAR_DESC,DOAR_NBRE_EXEM,CONVERT(char(10),DOAR_DATE_DOCU,103),CONVERT(char(10),DOAR_DATE_CLASS,103),DOAR_NUME_STAT,CONVERT(char(10),DOAR_DATE_NUME,103),TALE_ARCH_ID,DOSS_RANG,DOSS_TYPE,TYDA_CODE,DOAR_COMM," _
            & " DOAR_OPER_CODE,DOAR_DATE_CREA,DOAR_DATE_MODI,DOAR_COMM,SOCI_CODE,DOAR_DATE_DOCU,DOAR_DATE_CLASS,DOAR_DATE_NUME,DOAR_REPR" _
            & " FROM DOCUMENT_Archive_Acte_Notorite " _
            & " Where SOCI_CODE = '" & strSociete & "' AND TALE_ARCH_ID=" & strTalent & " AND DOSS_RANG=" & strRang & " "
             */
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMDocument_Archive_Acte_Notorite> lstViewModel = new List<VMDocument_Archive_Acte_Notorite>();
                strSQLSelect.AppendLine(" SELECT DOAR_ID ,DOAR_DESC,DOAR_NBRE_EXEM,DOAR_DATE_DOCU,DOAR_DATE_CLASS,DOAR_NUME_STAT,DOAR_DATE_NUME,TALE_ARCH_ID,DOSS_RANG,DOSS_TYPE,TYDA_CODE,DOAR_COMM, ");
                strSQLSelect.AppendLine("  DOAR_OPER_CODE,DOAR_DATE_CREA,DOAR_DATE_MODI,DOAR_COMM,SOCI_CODE,DOAR_DATE_DOCU,DOAR_DATE_CLASS,DOAR_DATE_NUME,DOAR_REPR");
                strSQLFrom.AppendLine(" FROM DOCUMENT_Archive_Acte_Notorite ");
                strSQLWhere.AppendLine($" and DOCUMENT_Archive_Acte_Notorite.SOCI_CODE = '{SocieteCode}' AND DOCUMENT_Archive_Acte_Notorite.TALE_ARCH_ID = {TaleArchID}  AND DOCUMENT_Archive_Acte_Notorite.DOSS_RANG ={rang} ");
                

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMDocument_Archive_Acte_Notorite>(sqlDb).ToList();
                return lstViewModel;
            }

        }



    }
}
