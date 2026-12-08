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
using Ngdm.App.Business.Clauses;

namespace Ngdm.App.Business.GDA
{
    public class ServiceDocumentArchiveDec : ServiceBase
    {
        MappingContext<AutoMapperGDAConfig> _mappingContext = null;

        public ServiceDocumentArchiveDec(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperGDAConfig>(SocieteCode);
        }

        public List<VMDocument_Archive_Decompte> Liste(VMSearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMDocument_Archive_Decompte> lstViewModel = new List<VMDocument_Archive_Decompte>();

                strSQLSelect.AppendLine(" SELECT DOAR_ID ,DOCUMENT_Archive_Decompte.SOCI_CODE,TYDD_LIBE, DOAA_DESC , DOAA_A_COMPLEMENT,  ");
                strSQLSelect.AppendLine(" DOAA_DATE_DOCU,DOAA_DATE_CLASS,DOAA_NUME_STAT, ");
                strSQLSelect.AppendLine(" DOAA_DATE_NUME,DOCUMENT_Archive_DECOMPTE.TALE_ARCH_ID,DOCUMENT_Archive_DECOMPTE.DOSS_RANG,DOCUMENT_Archive_DECOMPTE.DOSS_TYPE,DOAA_COMM,DOAA_ORIG,DOAA_DESC, ");
                strSQLSelect.AppendLine(" DOAA_OPER_CODE,DOAA_DATE_CREA,DOAA_DATE_MODI,DOAA_DATE_DOCU,DOAA_DATE_CLASS,DOAA_NUME_STAT,DOAA_DATE_NUME, ");
                strSQLSelect.AppendLine(" DOCUMENT_Archive_DECOMPTE.TYDD_CODE,DOCUMENT_Archive_DECOMPTE.Soci_Code, DOCUMENT_Archive_DECOMPTE.clause_ID, ");
                strSQLSelect.AppendLine(" DOCUMENT_Archive_DECOMPTE.DECO_RANG, DOAA_A_COMPLEMENT,DOAA_DATE_CLASS_ANCIEN_DOC, DOAA_NOM_FICHIER_ELECRONIQUE, ");
                strSQLSelect.AppendLine(" DOAA_TYPE_FICHIER_ELECRONIQUE,Dossier_Archive.CLASS_ID ");
                strSQLSelect.AppendLine($" ,'{critere.CritereType}' as OptTypeDoc, DECOMPTE.AFFA_ID  ");


                strSQLFrom.AppendLine(" From DOCUMENT_Archive_DECOMPTE ");
                strSQLFrom.AppendLine(" LEFT JOIN TYPE_DOCUMENT_DECOMPTE ");
                strSQLFrom.AppendLine(" ON TYPE_DOCUMENT_DECOMPTE.TYDD_CODE = DOCUMENT_Archive_DECOMPTE.TYDD_CODE  ");
                strSQLFrom.AppendLine(" LEFT JOIN DECOMPTE ");
                strSQLFrom.AppendLine(" ON DOCUMENT_Archive_DECOMPTE.CLAUSE_ID = DECOMPTE.CLAU_ID   ");
                strSQLFrom.AppendLine(" And DOCUMENT_Archive_DECOMPTE.DECO_RANG = DECOMPTE.DECO_RANG   ");

                strSQLFrom.AppendLine(" LEFT JOIN Dossier_Archive ");
                strSQLFrom.AppendLine(" ON DOCUMENT_Archive_DECOMPTE.TALE_ARCH_ID = Dossier_Archive.TALE_ARCH_ID   ");
                strSQLFrom.AppendLine(" And DOCUMENT_Archive_DECOMPTE.DOSS_RANG = Dossier_Archive.DOSS_RANG   ");
                strSQLFrom.AppendLine(" And DOCUMENT_Archive_DECOMPTE.DOSS_TYPE = Dossier_Archive.DOSS_TYPE   ");
                strSQLFrom.AppendLine(" And DOCUMENT_Archive_DECOMPTE.SOCI_CODE = Dossier_Archive.SOCI_CODE   ");


                strSQLWhere.AppendLine($" AND DOCUMENT_Archive_DECOMPTE.SOCI_CODE = '{SocieteCode}'  ");
                strSQLWhere.AppendLine($" AND DOCUMENT_Archive_DECOMPTE.TALE_ARCH_ID={critere.CritereItemId} AND CLAUSE_ID = '{critere.CritereFiltre}'  ");
                strSQLWhere.AppendLine($" AND DOCUMENT_Archive_DECOMPTE.DECO_RANG  = '{critere.CritereSelection}' ");
                if (!string.IsNullOrEmpty(critere.CritereType))
                {
                    switch (critere.CritereType)
                    {
                        case "Tous":
                            break;
                        case "Decompte":
                            strSQLWhere.AppendLine($" AND DOCUMENT_Archive_DECOMPTE.TYDD_CODE = 'DEC' ");
                            break;
                        case "Justificatifs":
                            strSQLWhere.AppendLine($" AND DOCUMENT_Archive_DECOMPTE.TYDD_CODE <> 'DEC' ");
                            break;
                    }
                }
                strSQLSort.AppendLine($" ORDER BY 3  ASC, DOCUMENT_Archive_DECOMPTE.TYDD_CODE ");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMDocument_Archive_Decompte>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public VMDocument_Archive_Decompte Delete(VMDocument_Archive_Decompte item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "DELETE FROM DOCUMENT_Archive_Decompte  ";
                ChaineSQL += $"WHERE DOAR_ID   = '{item.DOAR_ID}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }


        public VMDocument_Archive_Decompte SaveDocumentDecompte(VMDocument_Archive_Decompte item)
        {

            ServiceGDATalent _serviceTalentArchive = new ServiceGDATalent(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);

            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        if (item.DOAA_A_COMPLEMENT == CST_Common.STI_NON)
                        {
                            item.DOAA_DATE_CLASS_ANCIEN_DOC = null;
                        }
                        Document_Archive_Decompte model = null;
                        if (item.DOAR_ID == 0)
                        {
                            model = GetModelForInsert<VMDocument_Archive_Decompte, Document_Archive_Decompte>(_context, item);
                            model.DOAA_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            model = GetModelForUpdate<VMDocument_Archive_Decompte, Document_Archive_Decompte>(_context, item, m => m.DOAR_ID == item.DOAR_ID);
                        }
                        model.DOAA_DATE_MODI = DateTime.Now;
                        model.DOAA_OPER_CODE = CurrentUser.UserLogin;

                        // Etape 1 : Save document archive decompte 
                        _context.SaveChanges();

                        // Etape 2 : MAj du dossier archive correspondant
                        ServiceDossierArchive _serviceDossierArchive = new ServiceDossierArchive(CurrentUser);
                        VMDossier_Archive dossier = _serviceDossierArchive.GetDossierArchiveFromDocArchDecompte(item);
                        _serviceDossierArchive.UpdateDossierArchive(_context, dossier);
                        //YTR: Mettre à jour le champs CLASS_ID du decompte 
                        //VB6:cDecompte.MAJClasseurDecompte IdClause, DecoRang, tDossierDecompte.Classeur
                        ServiceDecompte _serviceDecompte = new ServiceDecompte(CurrentUser);
                        VMDecompte decompte = _serviceDecompte.GetDecompte(item.CLAUSE_ID.GetDecimalValue(), item.DECO_RANG.GetDecimalValue());
                        //Test si le classeur a été modifié 
                        if (decompte.CLASS_ID != item.CLASS_ID)
                        {
                            _serviceDecompte.MAJClasseurDecompte(_context, item.CLAUSE_ID.GetDecimalValue(), item.DECO_RANG.GetDecimalValue(), item.CLASS_ID.GetDecimalValue());
                        }
                        _mappingContext.SetViewModel<Document_Archive_Decompte, VMDocument_Archive_Decompte>(model, item);
                        dbContextTransaction.Commit();
                        return item;
                    }
                    catch (System.Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }


        /// <summary>
        /// Aprés numérisation , mettre à jour la date num et la statut du document
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public void MiseAJourArchive(VMDocument_Archive_Decompte item)
        {
            //using (EFDbContext _context = new EFDbContext())
            //{
            //    string ChaineSQL = " UPDATE DOCUMENT_Archive_Decompte ";
            //    ChaineSQL += $" SET DOAA_DATE_NUME ='{DateTime.Today.ToSqlDate()}'";
            //    ChaineSQL += $" ,DOAA_NUME_STAT='{CST_Common.STI_OUI}',DOAR_REPR='{CST_Common.STI_OUI}' ";
            //    ChaineSQL += $" WHERE TALE_ARCH_ID = '{item.TALE_ARCH_ID}'";
            //    ChaineSQL += $" AND DOSS_RANG = '{item.DOSS_RANG}'";
            //    ChaineSQL += $" AND COTY_CODE   = '{item.COTY_CODE}'";
            //    _context.Database.ExecuteSqlCommand(ChaineSQL);
            //}
        }




    }
}
