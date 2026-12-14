using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Base;
using DataSourceRequest = Kendo.Mvc.UI.DataSourceRequest;
using DataSourceResult = Kendo.Mvc.UI.DataSourceResult;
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


namespace Ngdm.App.Business.Agents
{
    public class ServiceAgent : ServiceBase
    {
        MappingContext<AutoMapperAgentConfig> _mappingContext = null;
        //MappingContext<AutoMapperAgentListConfig> _mappingContextList = null;
        private ServiceTalent _serviceTalent = null;
        public ServiceAgent(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperAgentConfig>(SocieteCode);
            // _mappingContextList = new MappingContext<AutoMapperAgentListConfig>(SocieteCode);
        }
        /// <summary>
        /// Gets Agents List.
        /// </summary>
        /// <returns>List of Agent</returns>
        public List<VMAgent> Liste(ISearchCritere critere)
        {
            return (List<VMAgent>)ListeGrille(critere, null).Data;
        }

        // Colonnes du SELECT de ListeGrille utilisables pour le tri et les filtres de la grille faits par SQL Server
        // (AGEN_COMM exclue : colonne text, non triable par SQL Server ; AGEN_MAIL ajoutée si elle existe)
        private static readonly string[] ColonnesGrille =
        {
            "AGEN_ID", "AGEN_CODE", "AGEN_TYPE", "CIVI_CODE", "AGEN_NOM", "AGEN_PREN", "ASSI_CODE", "AGEN_SUPP", "Supp",
            "SOCI_CODE", "AGEN_OPER_CODE", "AGEN_DATE_CREA", "AGEN_DATE_MODI", "AGEN_CLEF", "AGEN_SUPP_EFFE", "AGEN_STAT", "ASSI_COD2"
        };

        /// <summary>
        /// Liste des agents pour la grille : seule la page affichée est lue (tri, filtres de colonne et pagination
        /// faits par SQL Server, voir RequeteGrilleSql.LirePage). Si la grille demande un tri ou un filtre non traduisible
        /// en SQL, ou si dsRequest est null : liste complète, triée/filtrée en mémoire par Kendo (ancien fonctionnement).
        /// </summary>
        public DataSourceResult ListeGrille(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                List<VMAgent> lstViewModel = new List<VMAgent>();
                HashSet<string> colonnesGrille = new HashSet<string>(ColonnesGrille, StringComparer.Ordinal);

                strSQLSelect.AppendLine(" SELECT AGEN_ID, AGEN_CODE, AGEN_TYPE, CIVI_CODE, ");
                strSQLSelect.AppendLine(" AGEN_NOM, AGEN_PREN, ASSI_CODE, ");
                strSQLSelect.AppendLine(" AGEN_SUPP, CONVERT(char(10), AGEN_SUPP_EFFE, 103) as Supp, SOCI_CODE, ");
                strSQLSelect.AppendLine(" AGEN_OPER_CODE, AGEN_DATE_CREA ,AGEN_DATE_MODI, ");
                strSQLSelect.AppendLine(" AGEN_CLEF,AGEN_SUPP_EFFE, AGEN_STAT, AGEN_COMM,ASSI_COD2 ");
                if (TailleColonneMail(_context) != null)
                {
                    strSQLSelect.AppendLine(" , AGEN_MAIL ");
                    colonnesGrille.Add("AGEN_MAIL");
                }
                strSQLFrom.AppendLine(" FROM Agent ");
                strSQLWhere.AppendLine($" and SOCI_CODE ='{SocieteCode}'");

                if (critere.CritereItemId != null || critere.CritereItemCode != null)
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListAgentContractant:
                            strSQLWhere.AppendLine($" AND ( AGEN_CODE in (SELECT AFFA_AGIN_ORIG_COD1  FROM Affaire WHERE AFFA_CONT_ORIG_ID='{critere.CritereItemId}' OR AFFA_CONT_COUR_ID='{critere.CritereItemId}' OR AFFA_CONT_SUBR_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_ORIG_COD2  FROM Affaire WHERE AFFA_CONT_ORIG_ID='{critere.CritereItemId}' OR AFFA_CONT_COUR_ID='{critere.CritereItemId}' OR AFFA_CONT_SUBR_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_ORIG_COD3  FROM Affaire WHERE AFFA_CONT_ORIG_ID='{critere.CritereItemId}' OR AFFA_CONT_COUR_ID='{critere.CritereItemId}' OR AFFA_CONT_SUBR_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_COUR_COD1  FROM Affaire WHERE AFFA_CONT_ORIG_ID='{critere.CritereItemId}' OR AFFA_CONT_COUR_ID='{critere.CritereItemId}' OR AFFA_CONT_SUBR_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_COUR_COD2  FROM Affaire WHERE AFFA_CONT_ORIG_ID='{critere.CritereItemId}' OR AFFA_CONT_COUR_ID='{critere.CritereItemId}' OR AFFA_CONT_SUBR_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_COUR_COD3  FROM Affaire WHERE AFFA_CONT_ORIG_ID='{critere.CritereItemId}' OR AFFA_CONT_COUR_ID='{critere.CritereItemId}' OR AFFA_CONT_SUBR_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGEX_ORIG_CODE  FROM Affaire WHERE AFFA_CONT_ORIG_ID='{critere.CritereItemId}' OR AFFA_CONT_COUR_ID='{critere.CritereItemId}' OR AFFA_CONT_SUBR_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGEX_COUR_CODE  FROM Affaire WHERE AFFA_CONT_ORIG_ID='{critere.CritereItemId}' OR AFFA_CONT_COUR_ID='{critere.CritereItemId}' OR AFFA_CONT_SUBR_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}'))");
                            break;

                        case EnumListMode.ListAgentAffaire:
                            strSQLWhere.AppendLine($" AND ( AGEN_CODE in (SELECT AFFA_AGIN_ORIG_COD1  FROM Affaire WHERE AFFA_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_ORIG_COD2 FROM Affaire WHERE AFFA_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_ORIG_COD3 FROM Affaire WHERE AFFA_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_COUR_COD1 FROM Affaire WHERE AFFA_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_COUR_COD2 FROM Affaire WHERE AFFA_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGIN_COUR_COD3 FROM Affaire WHERE AFFA_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGEX_ORIG_CODE FROM Affaire WHERE AFFA_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}')");
                            strSQLWhere.AppendLine($" OR AGEN_CODE in (SELECT AFFA_AGEX_COUR_CODE FROM Affaire WHERE AFFA_ID='{critere.CritereItemId}' AND SOCI_CODE='{SocieteCode}'))");
                            break;
                    }
                }
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                DataSourceResult page = RequeteGrilleSql.LirePage<VMAgent>(_context.Database, sqlDb, dsRequest, colonnesGrille,
                    "Q.[AGEN_CODE] ASC", "AGEN_ID", "ASC");
                if (page != null)
                    return page;

                lstViewModel = _context.Database.SqlQuery<VMAgent>(sqlDb).ToList();
                return RequeteGrilleSql.ResultatComplet(lstViewModel, dsRequest);
            }
        }

        public VMAgent Delete(VMAgent item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " DELETE FROM Agent ";
                ChaineSQL += $" WHERE AGEN_CODE= '{item.AGEN_CODE}'";
                ChaineSQL += $" AND SOCI_CODE  = '{SocieteCode}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }

        /// <summary>
        /// MCA / SST 03/05/2018
        /// http://nbconseil-helpdesk.com/cockpit/tickets/edit/410
        /// </summary>
        /// <param name="sociCode"></param>
        /// <returns></returns>
        public List<VMAgent> ListeAgentBySociete(string sociCode)
        {
            using (EFDbContext ctx = new EFDbContext())
            {
                List<Agent> listModel = ctx.Agent.Where(a => a.SOCI_CODE == sociCode).OrderBy(a => a.AGEN_NOM).ToList();
                List<VMAgent> listViewModel = _mappingContext.GetListViewModel<Agent, VMAgent>(listModel, autoFilterBySociete: false);
                return listViewModel;
            }
        }

        public VMAgent EnregistreMDP(VMAgent item)
        {
            #region requete vb
            /*
              string userPasswordCrypted = Cryptage.CrypteMDPOldUser(inputUserPassword);
             szSQL = "UPDATE AGENT SET AGEN_CLEF ='" & szClef & "' WHERE AGEN_CODE ='" & szCodeAgent & "' AND SOCI_CODE ='" & gCodeSociete & "'"
             */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {

                string agentClefNouv = Cryptage.CrypteMDPOldUser(item.AGEN_CLEF_NOUV);
                string strSQL = " UPDATE AGENT ";
                strSQL += $" SET AGEN_CLEF ='{agentClefNouv}' ";
                strSQL += $" WHERE AGEN_CODE ='{item.AGEN_CODE}' AND SOCI_CODE ='{SocieteCode}'";
                _context.Database.ExecuteSqlCommand(strSQL);

            }
            return item;
        }

        public VMAgent GetAgent(string code)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Agent model = _context.Agent.FirstOrDefault(t => t.AGEN_CODE == code && t.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    return _mappingContext.GetViewModel<Agent, VMAgent>(model);
                }
                return null;
            }
        }
        public VMAgent GetAgentbyID(decimal? id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Agent model = _context.Agent.FirstOrDefault(t => t.AGEN_ID == id && t.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    return _mappingContext.GetViewModel<Agent, VMAgent>(model);
                }
                return null;
            }
        }

        public VMAgent SaveAgent(VMAgent viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Set Char(1) Boolean Fields
                        viewModel.AGEN_SUPP = viewModel.AGEN_SUPP_BOOL.ToStrBool();

                        Agent model = null;
                        if (viewModel.AGEN_ID == 0)
                        {
                            model = GetModelForInsert<VMAgent, Agent>(_context, viewModel);
                            model.AGEN_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            #region Uniquement en modification
                            /*
        CodeAssistantePrec = cboAssistante.BoundText
        If CodeAssistantePrec	 <>  tAgent.assistante Then
                Call cAgent.MajTalent(tAgent.Code, tAgent.assistante)
        End If */
                            #endregion
                            if (viewModel.codeAssistantePrec != viewModel.ASSI_CODE)
                            {
                                _serviceTalent = new ServiceTalent(CurrentUser);
                                _serviceTalent.MajTalentFromAgent(_context, viewModel);
                            }
                            model = GetModelForUpdate<VMAgent, Agent>(_context, viewModel, item => item.AGEN_ID == viewModel.AGEN_ID);

                        }
                        model.AGEN_DATE_MODI = DateTime.Now;
                        model.AGEN_OPER_CODE = CurrentUser.UserLogin;

                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();

                        // E-mail : colonne AGEN_MAIL hors du modèle EF (absente de certaines bases)
                        if (TailleColonneMail(_context) != null)
                        {
                            string mail = (viewModel.AGEN_MAIL ?? "").Trim();
                            _context.Database.ExecuteSqlCommand(
                                "UPDATE Agent SET AGEN_MAIL = @mail WHERE AGEN_ID = @id",
                                new SqlParameter("@mail", mail.Length == 0 ? (object)DBNull.Value : mail),
                                new SqlParameter("@id", model.AGEN_ID));
                            viewModel.AGEN_MAIL = mail.Length == 0 ? null : mail;
                        }

                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de AGEN_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Agent, VMAgent>(model, viewModel);

                        //Commit de la transaction
                        dbContextTransaction.Commit();
                        return viewModel;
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

        /// <summary>
        /// Taille en caractères de la colonne Agent.AGEN_MAIL (-1 pour nvarchar(max)),
        /// ou null si la colonne n'existe pas (script DigitalSign 05_ngdm_ajout_email_agent.sql).
        /// </summary>
        private static int? TailleColonneMail(EFDbContext context)
        {
            return context.Database.SqlQuery<int?>(
                "SELECT TOP 1 CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS"
                + " WHERE TABLE_NAME = 'Agent' AND COLUMN_NAME = 'AGEN_MAIL'").FirstOrDefault();
        }

        /// <summary>
        /// Vérifie l'e-mail saisi dans la fiche agent.
        /// </summary>
        /// <returns>null si l'e-mail est valide (ou vide), sinon le message d'erreur.</returns>
        public string VerifierMailAgent(string email)
        {
            email = (email ?? "").Trim();
            if (email.Length == 0)
                return null;
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "L'e-mail de l'agent n'est pas valide.";
            using (EFDbContext context = new EFDbContext())
            {
                int? taille = TailleColonneMail(context);
                if (taille == null)
                    return "La base GDM n'a pas encore de champ e-mail pour les agents (colonne AGEN_MAIL) : exécutez le script 05_ngdm_ajout_email_agent.sql.";
                if (taille > 0 && email.Length > taille)
                    return $"L'e-mail de l'agent dépasse {taille} caractères.";
            }
            return null;
        }

        public List<VMSelectItem> ListeAgentByType(char typeAgent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQLQuery = "SELECT AGEN_CODE AS ItemCode, ";
                strSQLQuery += " AGEN_NOM + ' ' + AGEN_PREN AS ItemLabel";
                strSQLQuery += " FROM Agent";
                strSQLQuery += $" WHERE AGEN_TYPE='{typeAgent}' and SOCI_CODE='{SocieteCode}'";
                strSQLQuery += " ORDER BY ItemLabel ";
                List<VMSelectItem> listItem = _context.Database.SqlQuery<VMSelectItem>(strSQLQuery)?.ToList();
                return listItem;
            }
        }

        public List<VMSQL_EDITION_STATISTIQUE_AGENT> RempliTamponEditionStatistiqueRecapitulationAnnuelle(VMAgent vmAgent, bool cumuleProgressif = false, bool tousAgents = false)
        {
            List<VMSQL_EDITION_STATISTIQUE_AGENT> listStatistiqueAgent = new List<VMSQL_EDITION_STATISTIQUE_AGENT>();
            #region RempliTamponEditionStatistiqueRecapitulationAnnuelle
            /*
             ' calcul de l'année précédente
    AnneePrecedente = Year(DateAdd("y", -1, CDate("01/01/" & AnneeRecapitulation)))
    
    ' calcul des exercices
    lMoisDebut = Left(gtSociete.ExEnCoursDebut, 2)
    lAnDebut = Right(gtSociete.ExEnCoursDebut, 4)
    lMoisFin = Left(gtSociete.ExEnCoursFin, 2)
    lAnFin = Right(gtSociete.ExEnCoursFin, 4)
    If lAnFin = lAnDebut Then
        dtDebutEx = CDate("01/" & lMoisDebut & "/" & AnneeRecapitulation)
        dtFinEx = DateAdd("s", -1, DateAdd("m", 1, CDate("01/" & lMoisFin & "/" & AnneeRecapitulation)))
    Else
        dtDebutEx = CDate("01/" & lMoisDebut & "/" & AnneeRecapitulation)
        dtFinEx = DateAdd("s", -1, DateAdd("m", 1, CDate("01/" & lMoisFin & "/" & AnneeRecapitulation + 1)))
    End If
    
    
'********** REMPLISSAGE A VIDE DE LA TABLE TAMPON_EDITION POUR TOUS LES AGENTS ET POUR TOUS LES MOIS DE L'ANNEE *********
    
    Call InitialisationTableTamponEdition(CodeOperateur, TypeEdition, CodeSociete, AnneeRecapitulation, CumuleProgressif, _
                                            TousAgents, CodeAgent, RempliTamponEditionStatistiqueRecapitulationAnnuelle, _
                                            dtDebutEx, dtFinEx)
    
'************** RECUPERATION DES RESULTATS DE OU DES AGENTS POUR L'ANNEE COURANTE ***************************************

    Call RemplitTableTamponEditionRecapitulationAnnuelle(CodeOperateur, TypeEdition, CodeSociete, AnneeRecapitulation, _
                        TousAgents, CodeAgent, RempliTamponEditionStatistiqueRecapitulationAnnuelle, False, Facturations, _
                        dtDebutEx, dtFinEx)
                                            
'********** RECUPERATION DES RESULTATS DE OU DES AGENTS POUR L'ANNEE PRECEDENTE SI CUMUL PROGRESSIF NON DEMANDE *********
    
    If Not CumuleProgressif Then
        Call RemplitTableTamponEditionRecapitulationAnnuelle(CodeOperateur, TypeEdition, CodeSociete, AnneePrecedente, _
                        TousAgents, CodeAgent, RempliTamponEditionStatistiqueRecapitulationAnnuelle, True, Facturations, _
                        DateAdd("yyyy", -1, dtDebutEx), DateAdd("yyyy", -1, dtFinEx))
    End If

             */
            #endregion

            //DateTime? ExEnCoursDebut = _serviceSociete.GetSociete(vmAgent.SOCI_CODE).SOCI_EXCO_COUR_DEBU;
            //DateTime? ExEnCoursFin = _serviceSociete.GetSociete(vmAgent.SOCI_CODE).SOCI_EXCO_COUR_FIN;
            int anneePrecedente = vmAgent.Annee_Recup - 1;
            ServiceSociete _serviceSociete = new ServiceSociete(CurrentUser);
            string moisDebut = _serviceSociete.GetSociete(vmAgent.SOCI_CODE).SOCI_EXCO_COUR_DEBU?.ToString("MM");
            string anDebut = _serviceSociete.GetSociete(vmAgent.SOCI_CODE).SOCI_EXCO_COUR_DEBU?.ToString("yyyy");
            string moisFin = _serviceSociete.GetSociete(vmAgent.SOCI_CODE).SOCI_EXCO_COUR_FIN?.ToString("MM");
            string anFin = _serviceSociete.GetSociete(vmAgent.SOCI_CODE).SOCI_EXCO_COUR_FIN?.ToString("yyyy");
            DateTime dtDebutEx;
            DateTime dtFinEx;
            DateTime dateEdition = DateTime.Now;
            if (anDebut == anFin)
            {
                dtDebutEx = new DateTime(vmAgent.Annee_Recup, Convert.ToInt32(moisDebut), 01);
                dtFinEx = new DateTime(vmAgent.Annee_Recup, Convert.ToInt32(moisFin), 31);//DateAdd("s", -1, DateAdd("m", 1, CDate("01/" & lMoisFin & "/" & AnneeRecapitulation)))
            }
            else
            {

                dtDebutEx = new DateTime(vmAgent.Annee_Recup, Convert.ToInt32(moisDebut), 01);
                dtFinEx = new DateTime((vmAgent.Annee_Recup + 1), Convert.ToInt32(moisFin), 31);

                // dtDebutEx = CDate("01/" & lMoisDebut & "/" & AnneeRecapitulation)
                //dtFinEx = DateAdd("s", -1, DateAdd("m", 1, CDate("01/" & lMoisFin & "/" & AnneeRecapitulation + 1)))
            }
            /*******************************  InitialisationTableTamponEdition **************/
            List<VMSQL_EDITION_STATISTIQUE_AGENT> listInit = InitialisationTableSQLEditionStatistiqueAgent(vmAgent, dtDebutEx, dtFinEx);

            /**************RECUPERATION DES RESULTATS DE OU DES AGENTS POUR L'ANNEE COURANTE ***************************************/
            listStatistiqueAgent = StatistiqueEditionRecapitulationAnnuelle(listInit, vmAgent, cumuleProgressif, dateEdition, dtDebutEx, dtFinEx, tousAgents);

            return listStatistiqueAgent;
        }
        /// <summary>
        /// Ne pas oublier d'effacer les données aprés la génération du rapport .
        /// </summary>
        /// <param name="vmAgent"></param>
        /// <param name="tousAgents"></param>
        /// <param name="cumuleProgressif"></param>
        /// <param name="dateEdition"></param>
        /// <param name="dtDebutEx"></param>
        /// <param name="dtFinEx"></param>
        private List<VMSQL_EDITION_STATISTIQUE_AGENT> InitialisationTableSQLEditionStatistiqueAgent(VMAgent vmAgent, DateTime dtDebutEx, DateTime dtFinEx)
        {
            List<VMSQL_EDITION_STATISTIQUE_AGENT> list = new List<VMSQL_EDITION_STATISTIQUE_AGENT>();

            int lNbMois = (dtDebutEx.Month - dtFinEx.Month) + 1;
            for (int i = 1; i <= lNbMois; i++)
            {

                string fullMonthName = new DateTime(2017, i, 1).ToString("MMMM");
                VMSQL_EDITION_STATISTIQUE_AGENT vm = new VMSQL_EDITION_STATISTIQUE_AGENT();
                vm.AGEN_CODE = vmAgent.AGEN_CODE;
                vm.AGEN_LIBE = vmAgent.AGEN_NOM;
                vm.MOIS = fullMonthName;
                list.Add(vm);
            }

            return list;
        }

        /// <summary>
        /// en vb : STI_STATISQTIQUE : RemplitTableTamponEditionRecapitulationAnnuelle(CodeOperateur As String, TypeEdition As String, _
        ///CodeSociete As String, Annee As String, TousAgents As Boolean, _
        ///CodeAgent As String, DateEdition As Date, AnneePrecedente As Boolean, _
        ///                                    Facturations As Boolean, dtDebutEx As Date, dtFinEx As Date)
        /// </summary>
        /// <param name="vmAgent"></param>
        /// <param name="tousAgents"></param>
        /// <param name="cumuleProgressif"></param>
        /// <param name="dateEdition"></param>
        /// <param name="dtDebutEx"></param>
        /// <param name="dtFinEx"></param>
        /// <returns></returns>
        private List<VMSQL_EDITION_STATISTIQUE_AGENT> StatistiqueEditionRecapitulationAnnuelle(List<VMSQL_EDITION_STATISTIQUE_AGENT> listInit, VMAgent vmAgent, bool cumuleProgressif, DateTime dateEdition, DateTime dtDebutEx, DateTime dtFinEx, bool tousAgents = false, bool anneePrecedente = false)
        {
            List<VMCalculEditionStatistique> list_Comm_Orig = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Comm_Repr = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Prov_Orig = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Prov_Repr = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Reven_Orig = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Reven_Repr = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Prov_Orig_PRECED = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Prov_Repr_PRECED = new List<VMCalculEditionStatistique>();

            List<VMCalculEditionStatistique> list_Comm_Orig_Credit = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Comm_Orig_Debit = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Comm_Repr_Credit = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Comm_Repr_Debit = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Reven_Orig_Credit = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_reven_Orig_Debit = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_Reven_Repr_Credit = new List<VMCalculEditionStatistique>();
            List<VMCalculEditionStatistique> list_reven_Repr_Debit = new List<VMCalculEditionStatistique>();
            if (vmAgent.FactuEncaiss == "FACT")
            {
                #region facturation
                /*
               '************************************ COMMISSIONS *******************************************************************
        
        ' commissions dont l'agent est à l'origine dans l'année
        Call RecupCommissionsOrigineAnneeCouranteFacturation(CodeOperateur, TypeEdition, CodeSociete, Annee, _
                                                               dtDebutEx, dtFinEx)
        ' commissions dont l'agent n'était pas à l'origine dans l'année
        Call RecupCommissionsReprisAnneeCouranteFacturation(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
           
        '************************************ PROVISIONS DE COMMISSIONS *******************************************************************
        'Provisions des commissions dont l'agent est à l'origine dans l'année
        'Provision Facture éditée dans l'exercice n + 1 et comptabilisé dans l'exercice n
        'Provision qu'il faut rajouter à l'exercice n
        Call RecupProvisionsCommissionsOrigineAnneeCouranteFacturation(CodeOperateur, TypeEdition, CodeSociete, Annee, _
                                                                           dtDebutEx, dtFinEx)   
        'Provisions commissions dont l'agent n'était pas à l'origine dans l'année
        Call RecupProvisionsCommissionsReprisAnneeCouranteFacturation(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
  
        'Provisions des commissions dont l'agent est à l'origine dans l'année
        'Provision Facture éditée dans l'exercice n et comptabilisé dans l'exercice n-1
        'Provision qu'il faut débiter à l'exercice n
        Call RecupProvisionsCommissionsOrigineAnneeCouranteFacturation(CodeOperateur, TypeEdition, CodeSociete, Annee, _
        
        'Provisions commissions dont l'agent n'était pas à l'origine dans l'année
        Call RecupProvisionsCommissionsReprisAnneeCouranteFacturation(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _

        '************************************ REVENUS TALENTS ***************************************************************
        
        ' revenus talents dont l'agent est à l'origine dans l'année
        Call RecupRevenusTalentsOrigineAnneeCouranteFacturation(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees5A, _
                                                                                    recDonnees5B, recDonnees5C, dtDebutEx, dtFinEx)
        ' revenus talents dont l'agent n'était pas à l'origine dans l'année
        Call RecupRevenusTalentsReprisAnneeCouranteFacturation(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees7A, _
                                                                                    recDonnees7B, recDonnees7C, dtDebutEx, dtFinEx)
            
             */
                #endregion

                list_Comm_Orig = RecupCommissionsOrigineAnneeCouranteFacturation(vmAgent, tousAgents, dtDebutEx, dtFinEx);
                list_Comm_Repr = RecupCommissionsReprisAnneeCouranteFacturation(vmAgent, tousAgents, dtDebutEx, dtFinEx);
                list_Prov_Orig = RecupProvisionsCommissionsOrigineAnneeCouranteFacturation(vmAgent, tousAgents, dtDebutEx, dtFinEx);
                list_Prov_Repr = RecupProvisionsCommissionsReprisAnneeCouranteFacturation(vmAgent, tousAgents, dtDebutEx, dtFinEx);

                list_Prov_Orig_PRECED = RecupProvisionsCommissionsOrigineAnneeCouranteFacturation(vmAgent, tousAgents, dtDebutEx.AddYears(-1), dtFinEx.AddYears(-1));
                list_Prov_Repr_PRECED = RecupProvisionsCommissionsReprisAnneeCouranteFacturation(vmAgent, tousAgents, dtDebutEx.AddYears(-1), dtFinEx.AddYears(-1));

                list_Reven_Orig = RecupRevenusTalentsOrigineAnneeCouranteFacturation(vmAgent, tousAgents, dtDebutEx, dtFinEx);
                list_Reven_Repr = RecupRevenusTalentsReprisAnneeCouranteFacturation(vmAgent, tousAgents, dtDebutEx, dtFinEx);
            }
            else
            {
                #region Encaissement
                /*
              '************************************ COMMISSIONS *******************************************************************
        // the same
        ' commissions au crédit dont l'agent est à l'origine dans l'année
        Call RecupCommissionsCreditOrigineAnneeCourante(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees1a, _
                                                                                    recDonnees1b, recDonnees1c, dtDebutEx, dtFinEx)
        ' commissions au débit dont l'agent est à l'origine dans l'année
        Call RecupCommissionsDebitOrigineAnneeCourante(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
           
                                                                                     CodeAgent, DateEdition, recDonnees2a, _
        //end the same 
            // the same                                                                            recDonnees2b, recDonnees2c, dtDebutEx, dtFinEx)
        ' commissions au crédit dont l'agent n'était pas à l'origine dans l'année
        Call RecupCommissionsCreditReprisAnneeCourante(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees3A, _
                                                                                    recDonnees3B, recDonnees3C, dtDebutEx, dtFinEx)
        ' commissions au débit dont l'agent n'était pas à l'origine dans l'année
        Call RecupCommissionsDebitReprisAnneeCourante(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees4A, _
           //end the same                                                                         recDonnees4B, recDonnees4c, dtDebutEx, dtFinEx)
        
        '************************************ REVENUS TALENTS ***************************************************************
        // the same 
        ' revenus talents au crédit dont l'agent est à l'origine dans l'année
        Call RecupRevenusTalentsCreditOrigineAnneeCourante(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees5A, _
                                                                                    recDonnees5B, recDonnees5C, dtDebutEx, dtFinEx)
        ' revenus talents au débit dont l'agent est à l'origine dans l'année
        Call RecupRevenusTalentsDebitOrigineAnneeCourante(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees6A, _
        //end the same                                                                            recDonnees6B, recDonnees6c, dtDebutEx, dtFinEx)
       
            //the same
            ' revenus talents au crédit dont l'agent n'était pas à l'origine dans l'année
        Call RecupRevenusTalentsCreditReprisAnneeCourante(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees7A, _
                                                                                    recDonnees7B, recDonnees7C, dtDebutEx, dtFinEx)
        ' revenus talents au débit dont l'agent n'était pas à l'origine dans l'année
        Call RecupRevenusTalentsDebitReprisAnneeCourante(CodeOperateur, TypeEdition, CodeSociete, Annee, TousAgents, _
                                                                                    CodeAgent, DateEdition, recDonnees8A, _
                  end the same                        
             */
                #endregion
                list_Comm_Orig_Credit = RecupCommissionsOrigineAnneeCourante(vmAgent, tousAgents, dtDebutEx, dtFinEx, "C");
                list_Comm_Orig_Debit = RecupCommissionsOrigineAnneeCourante(vmAgent, tousAgents, dtDebutEx, dtFinEx, "D");

                list_Comm_Repr_Credit = RecupCommissionsReprisAnneeCourante(vmAgent, tousAgents, dtDebutEx, dtFinEx, "C");
                list_Comm_Repr_Debit = RecupCommissionsReprisAnneeCourante(vmAgent, tousAgents, dtDebutEx, dtFinEx, "D");

                list_Reven_Orig_Credit = RecupRevenusTalentsOrigineAnneeCourante(vmAgent, tousAgents, dtDebutEx, dtFinEx, "C");
                list_reven_Orig_Debit = RecupRevenusTalentsOrigineAnneeCourante(vmAgent, tousAgents, dtDebutEx, dtFinEx, "D");

                list_Reven_Repr_Credit = RecupRevenusTalentsReprisAnneeCourante(vmAgent, tousAgents, dtDebutEx, dtFinEx, "C");
                list_reven_Repr_Debit = RecupRevenusTalentsOrigineAnneeCourante(vmAgent, tousAgents, dtDebutEx, dtFinEx, "D");

            }
            if (listInit == null)
            {
                return null;
            }
            else
            {
                if (anneePrecedente)
                {
                    foreach (VMSQL_EDITION_STATISTIQUE_AGENT stat_agent in listInit)
                    {
                        //commissions dont l'agent est à l'origine dans l'année précédente (n - 1)
                        stat_agent.COMM_ORIG_ANNEE_PRECED = RecupValeurs(list_Comm_Orig, stat_agent.AGEN_CODE, stat_agent.MOIS);
                        #region If Not Facturations : Reste à faire
                        /*
                         If Not Facturations Then
                        !TAMP_NUM5 = !TAMP_NUM5 - _
                                 RecupValeurs(recDonnees!TAMP_TEXT3, recDonnees!TAMP_NUM9, recDonnees2a) - _
                                 RecupValeurs(recDonnees!TAMP_TEXT3, recDonnees!TAMP_NUM9, recDonnees2b) - _
                                 RecupValeurs(recDonnees!TAMP_TEXT3, recDonnees!TAMP_NUM9, recDonnees2c)
                    Else
                        'Si facturation
                        ' Ajoute les provisions dont l'agent est à l'origine dans l'année Précédente (n-1)
                        'sur le dernier mois de l'exercice
                        If CInt(recDonnees!TAMP_NUM9) = CInt(Left(gtSociete.ExEnCoursFin, 2)) Then
                            !TAMP_NUM5 = !TAMP_NUM5 + RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision1A) + _
                                                    RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision1B) + _
                                                    RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision1C)
                        End If
                        ' Débit des provisions dont l'agent est à l'origine dans l'année Précédent l'année précédente (n-2)
                        'sur le premier mois de l'exercice
                        If CInt(recDonnees!TAMP_NUM9) = CInt(Left(gtSociete.ExEnCoursDebut, 2)) Then
                            !TAMP_NUM5 = !TAMP_NUM5 - RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision3A) - _
                                                    RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision3B) - _
                                                    RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision3C)
                        End If
                    End If
                         */
                        #endregion 
                        if (vmAgent.FactuEncaiss != "FACT")
                        {
                            stat_agent.COMM_ORIG_ANNEE_PRECED -= RecupValeurs(list_Comm_Orig, stat_agent.AGEN_CODE, stat_agent.MOIS);

                        }
                        else
                        {
                            ServiceSociete _serviceSociete = new ServiceSociete(CurrentUser);
                            string moisExEnCour = _serviceSociete.GetSociete(vmAgent.SOCI_CODE).SOCI_EXCO_COUR_DEBU?.ToString("MM");
                            // Reste à faire 
                            //     if (stat_agent.MOIS == moisExEnCour)
                            // {
                            //         stat_agent.COMM_ORIG_ANNEE_PRECED += RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision1A) +
                            //                            RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision1B) +
                            //                            RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision1C)
                            //}

                            //     if ((recDonnees!TAMP_NUM9) = CInt(Left(gtSociete.ExEnCoursDebut, 2))
                            //    { !TAMP_NUM5 = !TAMP_NUM5 - RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision3A) -
                            //                             RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision3B) -
                            //                             RecupValeursProvisions(recDonnees!TAMP_TEXT3, recProvision3C)
                            //}
                            #region RecupValeursProvisions
                            /*
                             RecupValeursProvisions = 0
        If recDonnees1.EOF And recDonnees1.BOF Then
        Else
            recDonnees1.MoveFirst
            Do While Not recDonnees1.EOF
                If recDonnees1!Code = CodeAgent Then
                    'Modif faite par VRD le 25/11/2002

                    'RecupValeurs = recDonnees1!SOMME
                    'recDonnees1.MoveNext
                    'recDonnees1.Delete
                    'Exit Do
                    RecupValeursProvisions = RecupValeursProvisions + recDonnees1!SOMME
                    recDonnees1.MoveNext
                Else
                    recDonnees1.MoveNext
                End If
            Loop
        End If

                             */
                            #endregion
                        }
                    }
                }
                else
                {

                }
            }

            return listInit;
        }

        private decimal? RecupValeurs(List<VMCalculEditionStatistique> list, string codeAgent, string mois)
        {
            #region RecupValeurs
            /*
                 RecupValeurs = 0
    If recDonnees1.EOF And recDonnees1.BOF Then
    Else
        recDonnees1.MoveFirst
        Do While Not recDonnees1.EOF
            If recDonnees1!Code = CodeAgent And recDonnees1!Mois = Mois Then
                'Modif faite par VRD le 25/11/2002
                
                'RecupValeurs = recDonnees1!SOMME
                'recDonnees1.MoveNext
                'recDonnees1.Delete
                'Exit Do
                RecupValeurs = RecupValeurs + recDonnees1!SOMME
                recDonnees1.MoveNext
            Else
                recDonnees1.MoveNext
            End If
        Loop
             */
            #endregion
            decimal RecupValeurs = 0;
            if (list != null)
            {
                foreach (VMCalculEditionStatistique calculSomme in list)
                {
                    if ((calculSomme.CODE == codeAgent) && (new DateTime(2017, Convert.ToInt32(calculSomme.MOIS), 1).ToString("MMMM") == mois))
                    {
                        RecupValeurs += calculSomme.SOMME_AGIN_COD1
                        + calculSomme.SOMME_AGIN_COD2
                        + calculSomme.SOMME_AGIN_COD3;
                    }
                }
            }
            return RecupValeurs;

        }

        //************************* voir avec SST  : if facturation *****************************
        public List<VMCalculEditionStatistique> RecupCommissionsOrigineAnneeCouranteFacturation(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx)
        {
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            #region lot1 requete
            /* 
              szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', AGEN.AGEN_CODE AS CODE, " & _
        " AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN " & _
        " AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN " & _
        " AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN HAAF.HAAF_AGEN_INT1 THEN " & _
        " HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN " & _
        " HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FACO_STAT = '" & STI_FACTURE & "' THEN 1 WHEN " & _
        " FACT.FACO_STAT = '" & STI_AVOIR & "' THEN -1 END)) AS SOMME, MONTH(FACT.FACO_DATE_EDIT) AS MOIS " & _
        " FROM  FACTURE_COMMISSION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FACO_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
        " FACT.FACO_DATE_EDIT <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND (FACT.FACO_STAT = '" & STI_FACTURE & "' OR FACT.FACO_STAT = '" & STI_AVOIR & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND AGEN.AGEN_CODE = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(FACT.FACO_DATE_EDIT) "

             */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT AGEN.AGEN_CODE AS CODE, AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, ");

                strSQL.AppendLine(" SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine("HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END)) AS SOMME_AGIN_COD1, MONTH(FACT.FACO_DATE_EDIT) AS MOIS ");
                // ******SOMME_AGIN_COD2
                strSQL.AppendLine(" , SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END)) AS SOMME_AGIN_COD2 ");
                //******

                // ******SOMME_AGIN_COD3
                strSQL.AppendLine(" , SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END))  AS SOMME_AGIN_COD3 ");
                //**********

                strSQL.AppendLine(" FROM  FACTURE_COMMISSION FACT");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID ");
                strSQL.AppendLine(" LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 ");
                //voir avec sst
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD3 ");
                ////////////////
                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' AND FACT.FACO_DATE_EDIT >= '{dtDebutEx}' AND ");
                strSQL.AppendLine($" FACT.FACO_DATE_EDIT <= '{dtFinEx}' AND ");
                strSQL.AppendLine(" (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = ");
                strSQL.AppendLine(" (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 ");
                strSQL.AppendLine(" WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");
                strSQL.AppendLine($" AND(FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}'");
                if (!tousAgents)
                {
                    strSQL.AppendLine($" AND AGEN.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND AGEN2.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND AGEN3.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                }

                strSQL.AppendLine($" GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(FACT.FACO_DATE_EDIT)");


                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();

                return list;
            }
        }
        public List<VMCalculEditionStatistique> RecupCommissionsReprisAnneeCouranteFacturation(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx)
        {
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                #region requete
                /*
                '*************************************** PART DE RESPONSABILITE 1 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '" & STI_FACTURE & "' THEN 1 WHEN " & _
        " FACT.FACO_STAT = '" & STI_AVOIR & "' THEN -1 END))  AS SOMME, MONTH(FACT.FACO_DATE_EDIT) AS MOIS FROM FACTURE_COMMISSION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FACO_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
        " FACT.FACO_DATE_EDIT <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND (FACT.FACO_STAT = '" & STI_FACTURE & "' OR FACT.FACO_STAT = '" & STI_AVOIR & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(FACT.FACO_DATE_EDIT) "

    If recDonnees1 Is Nothing Then
        Set recDonnees1 = New ADODB.Recordset
    End If
    With recDonnees1
        If Not (.State = adStateClosed) Then
            .Close
        End If
        .CursorLocation = adUseClient
        .Properties("Update Criteria").Value = adCriteriaTimeStamp
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 2 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '" & STI_FACTURE & "' THEN 1 WHEN " & _
        " FACT.FACO_STAT = '" & STI_AVOIR & "' THEN -1 END)) AS SOMME, MONTH(FACT.FACO_DATE_EDIT) AS MOIS FROM FACTURE_COMMISSION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT2 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FACO_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
        " FACT.FACO_DATE_EDIT <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND (FACT.FACO_STAT = '" & STI_FACTURE & "' OR FACT.FACO_STAT = '" & STI_AVOIR & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(FACT.FACO_DATE_EDIT) "
                    
    If recDonnees2 Is Nothing Then
        Set recDonnees2 = New ADODB.Recordset
    End If
    With recDonnees2
        If Not (.State = adStateClosed) Then
            .Close
        End If
        .CursorLocation = adUseClient
        .Properties("Update Criteria").Value = adCriteriaTimeStamp
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 3 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '" & STI_FACTURE & "' THEN 1 WHEN " & _
        " FACT.FACO_STAT = '" & STI_AVOIR & "' THEN -1 END))  AS SOMME, MONTH(FACT.FACO_DATE_EDIT) AS MOIS FROM FACTURE_COMMISSION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT3 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FACO_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
        " FACT.FACO_DATE_EDIT <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND (FACT.FACO_STAT = '" & STI_FACTURE & "' OR FACT.FACO_STAT = '" & STI_AVOIR & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(FACT.FACO_DATE_EDIT) "
                 */
                #endregion

                strSQL.AppendLine(" SELECT  (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + ");
                strSQL.AppendLine(" AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END))  AS SOMME_AGIN_COD1, MONTH(FACT.FACO_DATE_EDIT) AS MOIS ");
                //********SOMME_AGIN_COD2
                strSQL.AppendLine(", SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END)) AS SOMME_AGIN_COD2 ");
                //********SOMME_AGIN_COD3
                strSQL.AppendLine(" , SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END))  AS SOMME_AGIN_COD3 ");

                strSQL.AppendLine(" FROM FACTURE_COMMISSION FACT ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID ");
                strSQL.AppendLine(" LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 ");
                // Voir avec SSt 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN4 ON AGEN4.AGEN_CODE = HAAF.HAAF_AGEN_INT2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN5 ON AGEN5.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN6 ON AGEN6.AGEN_CODE = HAAF.HAAF_AGEN_INT3 ");

                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' AND FACT.FACO_DATE_EDIT >= '{dtDebutEx}' AND ");
                strSQL.AppendLine($" FACT.FACO_DATE_EDIT <= '{dtFinEx}' AND ");
                strSQL.AppendLine(" (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 ");
                strSQL.AppendLine(" WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");
                strSQL.AppendLine($" AND (FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}') ");
                if (!tousAgents)
                {
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) ='{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN3.AGEN_CODE ELSE AGEN4.AGEN_CODE END) ='{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN5.AGEN_CODE ELSE AGEN6.AGEN_CODE END) ='{vmAgent.AGEN_CODE}'");
                }

                strSQL.AppendLine(" GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(FACT.FACO_DATE_EDIT) ");

                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }
        public List<VMCalculEditionStatistique> RecupProvisionsCommissionsOrigineAnneeCouranteFacturation(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx)
        {
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                #region
                /*
                 szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', AGEN.AGEN_CODE AS CODE, " & _
                " AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
                " (CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN " & _
                " AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN " & _
                " AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN HAAF.HAAF_AGEN_INT1 THEN " & _
                " HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN " & _
                " HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FACO_STAT = '" & STI_FACTURE & "' THEN 1 WHEN " & _
                " FACT.FACO_STAT = '" & STI_AVOIR & "' THEN -1 END)) AS SOMME " & _
                " FROM  FACTURE_COMMISSION FACT " & _
                " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
                " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
                " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
                " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
                " AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT " & _
                " LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 " & _
                " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' " & _
                " AND FACT.FACO_JNAL ='" & STI_JOURNAL_PROVISION & "' " & _
                " AND FACT.FACO_DATE_EDIT > '" & dtFinEx & "' AND " & _
                " FACT.FACO_DATE_EXIG <= '" & dtFinEx & "' AND " & _
                " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
                " WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
                " AND (FACT.FACO_STAT = '" & STI_FACTURE & "' OR FACT.FACO_STAT = '" & STI_AVOIR & "') "

            '" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT " & _

            ' si on a spécifié un agent, on le précise dans la clause WHERE
            If Not TousAgents Then
                szSQL = szSQL & " AND AGEN.AGEN_CODE = '" & CodeAgent & "' "
            End If

            szSQL = szSQL & " GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN "
                 */
                #endregion
                strSQL.AppendLine(" SELECT AGEN.AGEN_CODE AS CODE, ");
                //*************** SOMME_AGIN_COD1
                strSQL.AppendLine(" AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END)) AS SOMME_AGIN_COD1, ");
                //**************** SOMME_AGIN_COD2
                strSQL.AppendLine(" SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END)) AS SOMME_AGIN_COD2, ");
                //*******************SOMME_AGIN_COD3
                strSQL.AppendLine(" SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END)) AS SOMME_AGIN_COD3");
                strSQL.AppendLine(" FROM  FACTURE_COMMISSION FACT ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID ");
                strSQL.AppendLine(" LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 ");
                //voir avec sst 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD3 ");

                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' ");
                strSQL.AppendLine($" AND FACT.FACO_JNAL ='{CST_Common.STI_JOURNAL_PROVISION}'");
                strSQL.AppendLine($" AND FACT.FACO_DATE_EDIT > '{dtDebutEx}' AND ");
                strSQL.AppendLine($" FACT.FACO_DATE_EXIG <= '{dtFinEx}' AND ");
                strSQL.AppendLine(" (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 ");
                strSQL.AppendLine(" WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");
                strSQL.AppendLine($" AND (FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}') ");

                strSQL.AppendLine(" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT ");



                if (!tousAgents)
                {
                    strSQL.AppendLine($" AND AGEN.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND AGEN2.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND AGEN3.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                }

                strSQL.AppendLine(" GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN ");
                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }
        public List<VMCalculEditionStatistique> RecupProvisionsCommissionsReprisAnneeCouranteFacturation(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx)
        {
            #region
            /*
             szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '" & STI_FACTURE & "' THEN 1 WHEN " & _
        " FACT.FACO_STAT = '" & STI_AVOIR & "' THEN -1 END))  AS SOMME FROM FACTURE_COMMISSION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' " & _
        " AND FACT.FACO_JNAL ='" & STI_JOURNAL_PROVISION & "' " & _
        " AND FACT.FACO_DATE_EDIT > '" & dtFinEx & "' AND " & _
        " FACT.FACO_DATE_EXIG <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND (FACT.FACO_STAT = '" & STI_FACTURE & "' OR FACT.FACO_STAT = '" & STI_AVOIR & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE "

    If recDonnees1 Is Nothing Then
        Set recDonnees1 = New ADODB.Recordset
    End If
    With recDonnees1
        If Not (.State = adStateClosed) Then
            .Close
        End If
        .CursorLocation = adUseClient
        .Properties("Update Criteria").Value = adCriteriaTimeStamp
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 2 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '" & STI_FACTURE & "' THEN 1 WHEN " & _
        " FACT.FACO_STAT = '" & STI_AVOIR & "' THEN -1 END)) AS SOMME FROM FACTURE_COMMISSION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT2 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' " & _
        " AND FACT.FACO_JNAL ='" & STI_JOURNAL_PROVISION & "' " & _
        " AND FACT.FACO_DATE_EDIT > '" & dtFinEx & "' AND " & _
        " FACT.FACO_DATE_EXIG <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND (FACT.FACO_STAT = '" & STI_FACTURE & "' OR FACT.FACO_STAT = '" & STI_AVOIR & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE "
                    
    If recDonnees2 Is Nothing Then
        Set recDonnees2 = New ADODB.Recordset
    End If
    With recDonnees2
        If Not (.State = adStateClosed) Then
            .Close
        End If
        .CursorLocation = adUseClient
        .Properties("Update Criteria").Value = adCriteriaTimeStamp
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With


'*************************************** PART DE RESPONSABILITE 3 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '" & STI_FACTURE & "' THEN 1 WHEN " & _
        " FACT.FACO_STAT = '" & STI_AVOIR & "' THEN -1 END))  AS SOMME FROM FACTURE_COMMISSION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT3 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' " & _
        " AND FACT.FACO_JNAL ='" & STI_JOURNAL_PROVISION & "' " & _
        " AND FACT.FACO_DATE_EDIT > '" & dtFinEx & "' AND " & _
        " FACT.FACO_DATE_EXIG <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND (FACT.FACO_STAT = '" & STI_FACTURE & "' OR FACT.FACO_STAT = '" & STI_AVOIR & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FACO_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE "

             */
            #endregion
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + ");
                strSQL.AppendLine(" AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END))  AS SOMME_AGIN_COD1 ");

                // ******SOMME_AGIN_COD2
                strSQL.AppendLine(" , SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END)) AS SOMME_AGIN_COD2 ");
                // ************SOMME_AGIN_COD3
                strSQL.AppendLine(" , SUM(FACT.FACO_MONT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100 * (CASE WHEN FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}' THEN -1 END))  AS SOMME_AGIN_COD3 ");

                strSQL.AppendLine(" FROM FACTURE_COMMISSION FACT ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID ");
                strSQL.AppendLine(" LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= FACT.FACO_DATE_EDIT ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 ");
                // voir avec sst 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN4 ON AGEN4.AGEN_CODE = HAAF.HAAF_AGEN_INT2 ");
                // voir avec sst 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN5 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN6 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT3 ");

                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' ");
                strSQL.AppendLine($" AND FACT.FACO_JNAL ='{CST_Common.STI_JOURNAL_PROVISION}' ");
                strSQL.AppendLine($" AND FACT.FACO_DATE_EDIT > '{dtFinEx}' AND ");
                strSQL.AppendLine($" FACT.FACO_DATE_EXIG <= '{dtDebutEx}' AND ");
                strSQL.AppendLine(" (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 ");
                strSQL.AppendLine(" WHERE HAAF1.HAAF_DATE >= FACT.FACO_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");
                strSQL.AppendLine($" AND (FACT.FACO_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FACO_STAT = '{CST_Factures.STI_AVOIR}') ");

                if (!tousAgents)
                {//voir avec sst
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN3.AGEN_CODE ELSE AGEN4.AGEN_CODE END) = '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN5.AGEN_CODE ELSE AGEN6.AGEN_CODE END) = '{vmAgent.AGEN_CODE}'");
                }

                strSQL.AppendLine(" GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, AGEN2.AGEN_CODE,HAAF.HAAF_DATE");
                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }

        public List<VMCalculEditionStatistique> RecupRevenusTalentsOrigineAnneeCouranteFacturation(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx)
        {
            #region
            /*
             szSQL = ""
        szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', AGEN.AGEN_CODE AS CODE, " & _
            " AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
            " (CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN " & _
            " AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN " & _
            " AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN HAAF.HAAF_AGEN_INT1 THEN " & _
            " HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN " & _
            " HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FARE_STAT = '" & STI_FACTURE & "' OR FACT.FARE_STAT = '" & STI_APPEL_ECHEANCE & "'  THEN 1 WHEN " & _
            " FACT.FARE_STAT = '" & STI_AVOIR & "' OR FACT.FARE_STAT = '" & STI_ANNULATION_APPEL_ECHEANCE & "'  THEN -1 END))  AS SOMME, MONTH(FACT.FARE_DATE_EDIT) AS MOIS " & _
            " FROM FACTURE_REMUNERATION FACT " & _
            " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
            " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
            " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
            " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
            " AND HAAF.HAAF_DATE >= FACT.FARE_DATE_EDIT " & _
            " LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 " & _
            " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FARE_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
            " FACT.FARE_DATE_EDIT <= '" & dtFinEx & "' AND " & _
            " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
            " WHERE HAAF1.HAAF_DATE >= FACT.FARE_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
            " AND FACT.FARE_STAT IN ('" & STI_FACTURE & "', '" & STI_APPEL_ECHEANCE & "', '" & STI_AVOIR & "', '" & STI_ANNULATION_APPEL_ECHEANCE & "') "

        '" AND HAAF.HAAF_DATE <= FACT.FARE_DATE_EDIT " & _

        ' si on a spécifié un agent, on le précise dans la clause WHERE
        If Not TousAgents Then
            szSQL = szSQL & " AND AGEN.AGEN_CODE = '" & CodeAgent & "' "
        End If

        szSQL = szSQL & " GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(FACT.FARE_DATE_EDIT) "

        If recDonnees1 Is Nothing Then
            Set recDonnees1 = New ADODB.Recordset
        End If
        With recDonnees1
            If Not (.State = adStateClosed) Then
                .Close
            End If
            .CursorLocation = adUseClient
            .Properties("Update Criteria").Value = adCriteriaTimeStamp
            .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
            Set .ActiveConnection = Nothing
        End With

    '*************************************** PART DE RESPONSABILITE 2 *******************************************************

        szSQL = ""
        szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', AGEN.AGEN_CODE AS CODE, " & _
            " AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
            " (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN " & _
            " AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN " & _
            " AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN " & _
            " HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN " & _
            " HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FARE_STAT = '" & STI_FACTURE & "' OR FACT.FARE_STAT = '" & STI_APPEL_ECHEANCE & "'  THEN 1 WHEN " & _
            " FACT.FARE_STAT = '" & STI_AVOIR & "' OR FACT.FARE_STAT = '" & STI_ANNULATION_APPEL_ECHEANCE & "'  THEN -1 END))  AS SOMME, MONTH(FACT.FARE_DATE_EDIT) AS MOIS " & _
            " FROM FACTURE_REMUNERATION FACT " & _
            " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
            " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
            " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
            " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
            " AND HAAF.HAAF_DATE >= FACT.FARE_DATE_EDIT " & _
            " LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD2 " & _
            " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FARE_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
            " FACT.FARE_DATE_EDIT <= '" & dtFinEx & "' AND " & _
            " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
            " WHERE HAAF1.HAAF_DATE >= FACT.FARE_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
            " AND FACT.FARE_STAT IN ('" & STI_FACTURE & "', '" & STI_APPEL_ECHEANCE & "', '" & STI_AVOIR & "', '" & STI_ANNULATION_APPEL_ECHEANCE & "') "

        '" AND HAAF.HAAF_DATE <= FACT.FARE_DATE_EDIT " & _

        ' si on a spécifié un agent, on le précise dans la clause WHERE
        If Not TousAgents Then
            szSQL = szSQL & " AND AGEN.AGEN_CODE = '" & CodeAgent & "' "
        End If

        szSQL = szSQL & " GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(FACT.FARE_DATE_EDIT) "

        If recDonnees2 Is Nothing Then
            Set recDonnees2 = New ADODB.Recordset
        End If
        With recDonnees2
            If Not (.State = adStateClosed) Then
                .Close
            End If
            .CursorLocation = adUseClient
            .Properties("Update Criteria").Value = adCriteriaTimeStamp
            .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
            Set .ActiveConnection = Nothing
        End With

    '*************************************** PART DE RESPONSABILITE 3 *******************************************************

        szSQL = ""
        szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', AGEN.AGEN_CODE AS CODE, " & _
            " AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
            " (CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN " & _
            " AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN " & _
            " AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN HAAF.HAAF_AGEN_INT1 THEN " & _
            " HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN " & _
            " HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FARE_STAT = '" & STI_FACTURE & "' OR FACT.FARE_STAT = '" & STI_APPEL_ECHEANCE & "'  THEN 1 WHEN " & _
            " FACT.FARE_STAT = '" & STI_AVOIR & "' OR FACT.FARE_STAT = '" & STI_ANNULATION_APPEL_ECHEANCE & "'  THEN -1 END))  AS SOMME, MONTH(FACT.FARE_DATE_EDIT) AS MOIS " & _
            " FROM FACTURE_REMUNERATION FACT " & _
            " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
            " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
            " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
            " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
            " AND HAAF.HAAF_DATE >= FACT.FARE_DATE_EDIT " & _
            " LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD3 " & _
            " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FARE_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
            " FACT.FARE_DATE_EDIT <= '" & dtFinEx & "' AND " & _
            " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
            " WHERE HAAF1.HAAF_DATE >= FACT.FARE_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
            " AND FACT.FARE_STAT IN ('" & STI_FACTURE & "', '" & STI_APPEL_ECHEANCE & "', '" & STI_AVOIR & "', '" & STI_ANNULATION_APPEL_ECHEANCE & "') "

        '" AND HAAF.HAAF_DATE <= FACT.FARE_DATE_EDIT " & _

        ' si on a spécifié un agent, on le précise dans la clause WHERE
        If Not TousAgents Then
            szSQL = szSQL & " AND AGEN.AGEN_CODE = '" & CodeAgent & "' "
        End If

        szSQL = szSQL & " GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(FACT.FARE_DATE_EDIT) "

             */
            #endregion
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT AGEN.AGEN_CODE AS CODE, ");
                strSQL.AppendLine(" AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FARE_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FARE_STAT = '{CST_Factures.STI_APPEL_ECHEANCE}'  THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FARE_STAT = '{CST_Factures.STI_AVOIR}' OR FACT.FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}'  THEN -1 END))  AS SOMME_AGIN_COD1, MONTH(FACT.FARE_DATE_EDIT) AS MOIS ");
                // ******SOMME_AGIN_COD2

                strSQL.AppendLine(" , SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FARE_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FARE_STAT = '{CST_Factures.STI_APPEL_ECHEANCE}'  THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FARE_STAT = '{CST_Factures.STI_AVOIR}' OR FACT.FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}'  THEN -1 END))  AS SOMME_AGIN_COD2 ");
                // ************SOMME_AGIN_COD3
                strSQL.AppendLine(" , SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine($" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100 * (CASE WHEN FACT.FARE_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FARE_STAT = '{CST_Factures.STI_APPEL_ECHEANCE}'  THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FARE_STAT = '{CST_Factures.STI_AVOIR}' OR FACT.FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}'  THEN -1 END))  AS SOMME_AGIN_COD3 ");


                strSQL.AppendLine(" FROM FACTURE_REMUNERATION FACT ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID ");
                strSQL.AppendLine(" LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= FACT.FARE_DATE_EDIT ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 ");
                //voir avec sst
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD3 ");

                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' AND FACT.FARE_DATE_EDIT >= '{dtDebutEx}' AND ");
                strSQL.AppendLine($" FACT.FARE_DATE_EDIT <= '{dtFinEx}' AND ");
                strSQL.AppendLine(" (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 ");
                strSQL.AppendLine(" WHERE HAAF1.HAAF_DATE >= FACT.FARE_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");
                strSQL.AppendLine($" AND FACT.FARE_STAT IN ('{CST_Factures.STI_AVOIR}', '{CST_Factures.STI_APPEL_ECHEANCE}', '{CST_Factures.STI_AVOIR}', '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}' ) ");

                if (!tousAgents)
                {
                    strSQL.AppendLine($" AND AGEN.AGEN_CODE= '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND AGEN2.AGEN_CODE= '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND AGEN3.AGEN_CODE= '{vmAgent.AGEN_CODE}'");
                }

                strSQL.AppendLine("  GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(FACT.FARE_DATE_EDIT)");
                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }

        public List<VMCalculEditionStatistique> RecupRevenusTalentsReprisAnneeCouranteFacturation(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx)
        {
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                #region
                /*
                 szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100 * (CASE WHEN FACT.FARE_STAT = '" & STI_FACTURE & "' OR FACT.FARE_STAT = '" & STI_APPEL_ECHEANCE & "'  THEN 1 WHEN " & _
        " FACT.FARE_STAT = '" & STI_AVOIR & "' OR FACT.FARE_STAT = '" & STI_ANNULATION_APPEL_ECHEANCE & "'  THEN -1 END))  AS SOMME, MONTH(FACT.FARE_DATE_EDIT) AS MOIS " & _
        " FROM FACTURE_REMUNERATION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FARE_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FARE_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
        " FACT.FARE_DATE_EDIT <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FARE_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND FACT.FARE_STAT IN ('" & STI_FACTURE & "', '" & STI_APPEL_ECHEANCE & "', '" & STI_AVOIR & "', '" & STI_ANNULATION_APPEL_ECHEANCE & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FARE_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(FACT.FARE_DATE_EDIT) "
                    
    If recDonnees1 Is Nothing Then
        Set recDonnees1 = New ADODB.Recordset
    End If
    With recDonnees1
        If Not (.State = adStateClosed) Then
            .Close
        End If
        .CursorLocation = adUseClient
        .Properties("Update Criteria").Value = adCriteriaTimeStamp
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 2 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100 * (CASE WHEN FACT.FARE_STAT = '" & STI_FACTURE & "' OR FACT.FARE_STAT = '" & STI_APPEL_ECHEANCE & "'  THEN 1 WHEN " & _
        " FACT.FARE_STAT = '" & STI_AVOIR & "' OR FACT.FARE_STAT = '" & STI_ANNULATION_APPEL_ECHEANCE & "'  THEN -1 END))  AS SOMME, MONTH(FACT.FARE_DATE_EDIT) AS MOIS " & _
        " FROM FACTURE_REMUNERATION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FARE_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT2 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FARE_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
        " FACT.FARE_DATE_EDIT <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FARE_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND FACT.FARE_STAT IN ('" & STI_FACTURE & "', '" & STI_APPEL_ECHEANCE & "', '" & STI_AVOIR & "', '" & STI_ANNULATION_APPEL_ECHEANCE & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FARE_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(FACT.FARE_DATE_EDIT) "
                    
    If recDonnees2 Is Nothing Then
        Set recDonnees2 = New ADODB.Recordset
    End If
    With recDonnees2
        If Not (.State = adStateClosed) Then
            .Close
        End If
        .CursorLocation = adUseClient
        .Properties("Update Criteria").Value = adCriteriaTimeStamp
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 3 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100 * (CASE WHEN FACT.FARE_STAT = '" & STI_FACTURE & "' OR FACT.FARE_STAT = '" & STI_APPEL_ECHEANCE & "'  THEN 1 WHEN " & _
        " FACT.FARE_STAT = '" & STI_AVOIR & "' OR FACT.FARE_STAT = '" & STI_ANNULATION_APPEL_ECHEANCE & "'  THEN -1 END))  AS SOMME, MONTH(FACT.FARE_DATE_EDIT) AS MOIS " & _
        " FROM FACTURE_REMUNERATION FACT " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID " & _
        " LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= FACT.FARE_DATE_EDIT " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT3 " & _
        " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND FACT.FARE_DATE_EDIT >= '" & dtDebutEx & "' AND " & _
        " FACT.FARE_DATE_EDIT <= '" & dtFinEx & "' AND " & _
        " (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 " & _
        " WHERE HAAF1.HAAF_DATE >= FACT.FARE_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) " & _
        " AND FACT.FARE_STAT IN ('" & STI_FACTURE & "', '" & STI_APPEL_ECHEANCE & "', '" & STI_AVOIR & "', '" & STI_ANNULATION_APPEL_ECHEANCE & "') "
        
    '" AND HAAF.HAAF_DATE <= FACT.FARE_DATE_EDIT " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(FACT.FARE_DATE_EDIT) "
                    
    If recDonnees3 Is Nothing Then
        Set recDonnees3 = New ADODB.Recordset
    End If
                 */
                #endregion
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + ");
                strSQL.AppendLine(" AGEN2.AGEN_PREN END) AS NOM, SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100 * (CASE WHEN FACT.FARE_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FARE_STAT = '{CST_Factures.STI_APPEL_ECHEANCE}'  THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FARE_STAT = '{CST_Factures.STI_AVOIR}' OR FACT.FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}'  THEN -1 END))  AS SOMME_AGIN_COD1, MONTH(FACT.FARE_DATE_EDIT) AS MOIS ");
                // ******SOMME_AGIN_COD2
                strSQL.AppendLine(" ,SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100 * (CASE WHEN FACT.FARE_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FARE_STAT = '{CST_Factures.STI_APPEL_ECHEANCE}'  THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FARE_STAT = '{CST_Factures.STI_AVOIR}' OR FACT.FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}'  THEN -1 END))  AS SOMME_AGIN_COD2,");


                // ************SOMME_AGIN_COD3
                strSQL.AppendLine(" , SUM(FACT.FARE_MONT_BRUT_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine($" ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100 * (CASE WHEN FACT.FARE_STAT = '{CST_Factures.STI_FACTURE}' OR FACT.FARE_STAT = '{CST_Factures.STI_APPEL_ECHEANCE}'  THEN 1 WHEN ");
                strSQL.AppendLine($" FACT.FARE_STAT = '{CST_Factures.STI_AVOIR}' OR FACT.FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}'  THEN -1 END))  AS SOMME_AGIN_COD3 ");


                //***********
                strSQL.AppendLine(" FROM FACTURE_REMUNERATION FACT ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_ID = FACT.ECHE_ID ");
                strSQL.AppendLine(" LEFT JOIN AFFAIRE AFFA ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE  ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= FACT.FARE_DATE_EDIT ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 ");
                //voir avec sst 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN4 ON AGEN4.AGEN_CODE = HAAF.HAAF_AGEN_INT2 ");

                //voir avec sst
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN5 ON AGEN5.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN6 ON AGEN6.AGEN_CODE = HAAF.HAAF_AGEN_INT3 ");

                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' AND FACT.FARE_DATE_EDIT >= '{dtDebutEx} ' AND ");
                strSQL.AppendLine($" FACT.FARE_DATE_EDIT <= '{dtFinEx} ' AND ");
                strSQL.AppendLine(" (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE =  (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 ");
                strSQL.AppendLine(" WHERE HAAF1.HAAF_DATE >= FACT.FARE_DATE_EDIT AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");
                strSQL.AppendLine($" AND FACT.FARE_STAT IN ('{CST_Factures.STI_FACTURE}', '{CST_Factures.STI_APPEL_ECHEANCE}', '{CST_Factures.STI_AVOIR}', '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}') ");
                if (!tousAgents)
                {
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN3.AGEN_CODE ELSE AGEN4.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN5.AGEN_CODE ELSE AGEN6.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");
                }

                strSQL.AppendLine(" GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE,AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(FACT.FARE_DATE_EDIT) ");


                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }

        //******************************************** if Encaissement : ************************************

        public List<VMCalculEditionStatistique> RecupCommissionsOrigineAnneeCourante(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx, string debitORCredit)
        {
            #region code vb  RecupCommissionsOrigineAnneeCourante
            /*
             szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', AGEN.AGEN_CODE AS CODE, " & _
        " AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN " & _
        " AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN " & _
        " AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN HAAF.HAAF_AGEN_INT1 THEN " & _
        " HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN " & _
        " HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME, MONTH(AFFE.ENCA_DATE) AS MOIS " & _
        " FROM AFFAIRE AFFA " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 "
    'szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND YEAR(AFFE.ENCA_DATE) = '" & Annee & "' AND " &
    szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND AFFE.ENCA_DATE BETWEEN '" & dtDebutEx & "' AND '" & dtFinEx & "' AND " & _
        " AFFE.ENCA_TYPE = 'COM' AND AFFE.ENCA_SENS = 'C' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = " & _
        " (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) "
        
    '" AND HAAF.HAAF_DATE <= AFFE.ENCA_DATE " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND AGEN.AGEN_CODE = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(AFFE.ENCA_DATE) "

    If recDonnees1 Is Nothing Then
        Set recDonnees1 = New ADODB.Recordset
    End If
    With recDonnees1
        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 2 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', AGEN.AGEN_CODE AS CODE, " & _
        " AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN " & _
        " AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN " & _
        " AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN " & _
        " HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN " & _
        " HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME, MONTH(AFFE.ENCA_DATE) AS MOIS " & _
        " FROM AFFAIRE AFFA " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD2 "
    'szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND YEAR(AFFE.ENCA_DATE) = '" & Annee & "' AND "
    szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND AFFE.ENCA_DATE BETWEEN '" & dtDebutEx & "' AND '" & dtFinEx & "' AND " & _
        " AFFE.ENCA_TYPE = 'COM' AND AFFE.ENCA_SENS = 'C' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = " & _
        " (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) "
        
    '" AND HAAF.HAAF_DATE <= AFFE.ENCA_DATE " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND AGEN.AGEN_CODE = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(AFFE.ENCA_DATE) "

    If recDonnees2 Is Nothing Then
        Set recDonnees2 = New ADODB.Recordset
    End If
    With recDonnees2
        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 3 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', AGEN.AGEN_CODE AS CODE, " & _
        " AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN " & _
        " AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN " & _
        " AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN HAAF.HAAF_AGEN_INT1 THEN " & _
        " HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN " & _
        " HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME, MONTH(AFFE.ENCA_DATE) AS MOIS " & _
        " FROM AFFAIRE AFFA " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD3 "
    'szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND YEAR(AFFE.ENCA_DATE) = '" & Annee & "' AND "
    szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND AFFE.ENCA_DATE BETWEEN '" & dtDebutEx & "' AND '" & dtFinEx & "' AND " & _
        " AFFE.ENCA_TYPE = 'COM' AND AFFE.ENCA_SENS = 'C' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = " & _
        " (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) "
        
    '" AND HAAF.HAAF_DATE <= AFFE.ENCA_DATE " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND AGEN.AGEN_CODE = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(AFFE.ENCA_DATE) "

    If recDonnees3 Is Nothing Then
        Set recDonnees3 = New ADODB.Recordset
    End If
             */
            #endregion

            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();

                strSQL.AppendLine(" SELECT AGEN.AGEN_CODE AS CODE, ");
                strSQL.AppendLine(" AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME_AGIN_COD1, MONTH(AFFE.ENCA_DATE) AS MOIS ");
                //************SOMME_AGIN_COD2
                strSQL.AppendLine(", SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME_AGIN_COD2 ");

                //**********SOMME_AGIN_COD3
                strSQL.AppendLine(" , SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME_AGIN_COD3 ");
                //******
                strSQL.AppendLine(" FROM AFFAIRE AFFA ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 ");
                // voir avec sst 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD2 ");
                strSQL.AppendLine("  LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD3 ");
                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' AND AFFE.ENCA_DATE BETWEEN '{dtDebutEx}' AND '{dtFinEx}' AND ");
                strSQL.AppendLine($" AFFE.ENCA_TYPE = 'COM' AND AFFE.ENCA_SENS = '{debitORCredit}' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = ");
                strSQL.AppendLine(" (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE ");
                strSQL.AppendLine(" AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");


                if (!tousAgents)
                { //voir avec sst 
                    strSQL.AppendLine($" AND AGEN.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND AGEN2.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                    strSQL.AppendLine($" AND AGEN3.AGEN_CODE = '{vmAgent.AGEN_CODE}'");
                }
                strSQL.AppendLine(" GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(AFFE.ENCA_DATE) ");


                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }
        //****
        public List<VMCalculEditionStatistique> RecupCommissionsReprisAnneeCourante(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx, string debitORCredit)
        {
            #region vb code  RecupCommissionsReprisAnneeCourante
            /* 
             Public Sub RecupCommissionsCreditReprisAnneeCourante(CodeOperateur As String, TypeEdition As String, _
                                            CodeSociete As String, Annee As String, TousAgents As Boolean, _
                                            CodeAgent As String, DateEdition As Date, recDonnees1 As Recordset, _
                                            recDonnees2 As Recordset, recDonnees3 As Recordset, dtDebutEx As Date, _
                                            dtFinEx As Date)
   
    Dim szSQL As String
            
    On Error GoTo RecupCommissionsCreditReprisAnneeCourante_Err
    
'*************************************** PART DE RESPONSABILITE 1 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100) AS SOMME, MONTH(AFFE.ENCA_DATE) AS MOIS FROM AFFAIRE AFFA " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 "
    'szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND YEAR(AFFE.ENCA_DATE) = '" & Annee & "' AND " &
    szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND AFFE.ENCA_DATE BETWEEN '" & dtDebutEx & "' AND '" & dtFinEx & "' AND " & _
        " AFFE.ENCA_TYPE = 'COM' AND AFFE.ENCA_SENS = 'C' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = " & _
        " (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) "

    '" AND HAAF.HAAF_DATE <= AFFE.ENCA_DATE " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(AFFE.ENCA_DATE) "

    If recDonnees1 Is Nothing Then
        Set recDonnees1 = New ADODB.Recordset
    End If
    With recDonnees1
        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 2 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100) AS SOMME, MONTH(AFFE.ENCA_DATE) AS MOIS FROM AFFAIRE AFFA " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT2 "
    'szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND YEAR(AFFE.ENCA_DATE) = '" & Annee & "' AND " &
    szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND AFFE.ENCA_DATE BETWEEN '" & dtDebutEx & "' AND '" & dtFinEx & "' AND " & _
        " AFFE.ENCA_TYPE = 'COM' AND AFFE.ENCA_SENS = 'C' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = " & _
        " (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) "

    '" AND HAAF.HAAF_DATE <= AFFE.ENCA_DATE " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(AFFE.ENCA_DATE) "
                    
    If recDonnees2 Is Nothing Then
        Set recDonnees2 = New ADODB.Recordset
    End If
    With recDonnees2
        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open szSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
        Set .ActiveConnection = Nothing
    End With
    
'*************************************** PART DE RESPONSABILITE 3 *******************************************************

    szSQL = ""
    szSQL = " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & DateEdition & "', " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, " & _
        " (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + " & _
        " AGEN2.AGEN_PREN END) AS NOM, SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN " & _
        " (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 " & _
        " WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 " & _
        " ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100) AS SOMME, MONTH(AFFE.ENCA_DATE) AS MOIS FROM AFFAIRE AFFA " & _
        " LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE " & _
        " LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE " & _
        " LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE " & _
        " LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE " & _
        " AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 " & _
        " LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT3 "
    'szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND YEAR(AFFE.ENCA_DATE) = '" & Annee & "' AND " &
    szSQL = szSQL & " WHERE AFFA.SOCI_CODE = '" & CodeSociete & "' AND AFFE.ENCA_DATE BETWEEN '" & dtDebutEx & "' AND '" & dtFinEx & "' AND " & _
        " AFFE.ENCA_TYPE = 'COM' AND AFFE.ENCA_SENS = 'C' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = " & _
        " (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE " & _
        " AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) "
    
    '" AND HAAF.HAAF_DATE <= AFFE.ENCA_DATE " & _

    ' si on a spécifié un agent, on le précise dans la clause WHERE
    If Not TousAgents Then
        szSQL = szSQL & " AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '" & CodeAgent & "' "
    End If

    szSQL = szSQL & " GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, " & _
                    " AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(AFFE.ENCA_DATE) "

    If recDonnees3 Is Nothing Then
        Set recDonnees3 = New ADODB.Recordset
    End If
             */
            #endregion
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();

                strSQL.AppendLine(" SELECT ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + ");
                strSQL.AppendLine(" AGEN2.AGEN_PREN END) AS NOM, SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine(" ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100) AS SOMME_AGIN_COD1, MONTH(AFFE.ENCA_DATE) AS MOIS ");
                //***********SOMME_AGIN_COD2
                strSQL.AppendLine(", SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine(" ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100) AS SOMME_AGIN_COD2 ");
                //***********SOMME_AGIN_COD3
                strSQL.AppendLine(", SUM(AFFE.ENCA_HT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine(" ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100) AS SOMME_AGIN_COD3");

                //****
                strSQL.AppendLine(" FROM AFFAIRE AFFA ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 ");
                //voir avec sst 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN4 ON AGEN4.AGEN_CODE = HAAF.HAAF_AGEN_INT2 ");

                //voir avec sst 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN5 ON AGEN5.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN6 ON AGEN6.AGEN_CODE = HAAF.HAAF_AGEN_INT3 ");

                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' AND AFFE.ENCA_DATE BETWEEN '{dtDebutEx}' AND '{dtFinEx}' AND ");
                strSQL.AppendLine($" AFFE.ENCA_TYPE = 'COM' AND AFFE.ENCA_SENS = '{debitORCredit}' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = ");
                strSQL.AppendLine(" (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE ");
                strSQL.AppendLine(" AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");
                if (!tousAgents)
                { //voir avec sst 
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN3.AGEN_CODE ELSE AGEN4.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN5.AGEN_CODE ELSE AGEN6.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");

                }

                strSQL.AppendLine(" GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(AFFE.ENCA_DATE) ");


                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }
        //****
        public List<VMCalculEditionStatistique> RecupRevenusTalentsOrigineAnneeCourante(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx, string debitORCredit)
        {
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT AGEN.AGEN_CODE AS CODE, ");
                strSQL.AppendLine(" AGEN.AGEN_NOM + ' ' + AGEN.AGEN_PREN AS NOM, SUM(AFFE.ENCA_BRUT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD1 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME_AGIN_COD1, MONTH(AFFE.ENCA_DATE) AS MOIS ");
                //*****************SOMME_AGIN_COD2
                strSQL.AppendLine(", SUM(AFFE.ENCA_BRUT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD2 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME_AGIN_COD2 ");
                //******************* SOMME_AGIN_COD3
                strSQL.AppendLine(" , SUM(AFFE.ENCA_BRUT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine("(CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN AFFA.AFFA_AGIN_COUR_COD1 THEN AFFA.AFFA_AGIN_COUR_PCT1 WHEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_COD2 THEN AFFA.AFFA_AGIN_COUR_PCT2 WHEN AFFA.AFFA_AGIN_COUR_COD3 THEN ");
                strSQL.AppendLine(" AFFA.AFFA_AGIN_COUR_PCT3 ELSE 0 END) ELSE(CASE AFFA.AFFA_AGIN_ORIG_COD3 WHEN HAAF.HAAF_AGEN_INT1 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX1 WHEN HAAF.HAAF_AGEN_INT2 THEN HAAF.HAAF_AGEN_TX2 WHEN HAAF.HAAF_AGEN_INT3 THEN ");
                strSQL.AppendLine(" HAAF.HAAF_AGEN_TX3 ELSE 0 END) END) / 100) AS SOMME_AGIN_COD3");

                strSQL.AppendLine(" FROM AFFAIRE AFFA ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN ON AGEN.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD1 ");

                //voir avec sst 
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_ORIG_COD3 ");
                //
                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' AND AFFE.ENCA_DATE BETWEEN '{dtDebutEx}' AND '{dtFinEx}' AND ");
                strSQL.AppendLine($" AFFE.ENCA_TYPE = 'TAL' AND AFFE.ENCA_SENS = '{debitORCredit}' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = ");
                strSQL.AppendLine(" (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE ");
                strSQL.AppendLine(" AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");

                if (!tousAgents)
                {   //voir avec sst 
                    strSQL.AppendLine($" AND AGEN.AGEN_CODE = '{vmAgent.AGEN_CODE}' ");
                    strSQL.AppendLine($" AND AGEN2.AGEN_CODE = '{vmAgent.AGEN_CODE}' ");
                    strSQL.AppendLine($" AND AGEN3.AGEN_CODE = '{vmAgent.AGEN_CODE}' ");
                }
                strSQL.AppendLine($"  GROUP BY AGEN.AGEN_CODE, AGEN.AGEN_NOM, AGEN.AGEN_PREN, MONTH(AFFE.ENCA_DATE) ");


                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }
        //****
        public List<VMCalculEditionStatistique> RecupRevenusTalentsReprisAnneeCourante(VMAgent vmAgent, bool tousAgents, DateTime dtDebutEx, DateTime dtFinEx, string debitORCredit)
        {
            List<VMCalculEditionStatistique> list = new List<VMCalculEditionStatistique>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) AS CODE, ");
                strSQL.AppendLine(" (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_NOM + ' ' + AGEN1.AGEN_PREN ELSE AGEN2.AGEN_NOM + ' ' + ");
                strSQL.AppendLine(" AGEN2.AGEN_PREN END) AS NOM, SUM(AFFE.ENCA_BRUT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD1 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT1 END) ELSE (CASE HAAF.HAAF_AGEN_INT1 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine(" ELSE HAAF.HAAF_AGEN_TX1 END) END)/ 100) AS SOMME_AGIN_COD1, MONTH(AFFE.ENCA_DATE) AS MOIS ");
                //************SOMME_AGIN_COD2
                strSQL.AppendLine(", SUM(AFFE.ENCA_BRUT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD2 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT2 END) ELSE (CASE HAAF.HAAF_AGEN_INT2 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine(" ELSE HAAF.HAAF_AGEN_TX2 END) END)/ 100) AS SOMME_AGIN_COD2 ");
                //************SOMME_AGIN_COD3

                strSQL.AppendLine(", SUM(AFFE.ENCA_BRUT * (CASE WHEN HAAF.HAAF_DATE IS NULL THEN ");
                strSQL.AppendLine(" (CASE AFFA.AFFA_AGIN_COUR_COD3 WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ELSE AFFA.AFFA_AGIN_COUR_PCT3 END) ELSE (CASE HAAF.HAAF_AGEN_INT3 ");
                strSQL.AppendLine(" WHEN AFFA.AFFA_AGIN_ORIG_COD1 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD2 THEN 0 WHEN AFFA.AFFA_AGIN_ORIG_COD3 THEN 0 ");
                strSQL.AppendLine(" ELSE HAAF.HAAF_AGEN_TX3 END) END)/ 100) AS SOMME_AGIN_COD3 ");

                strSQL.AppendLine(" FROM AFFAIRE AFFA ");
                strSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.AFFA_ID = AFFA.AFFA_ID AND ECHE.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN AFFECTATION AFFE ON AFFE.AFFA_ID = ECHE.AFFA_ID AND AFFE.ECHE_RANG = ECHE.ECHE_RANG AND AFFE.SOCI_CODE = ECHE.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN TALENT TALE ON TALE.TALE_ID = AFFA.TALE_ID AND TALE.SOCI_CODE = AFFE.SOCI_CODE ");
                strSQL.AppendLine(" LEFT JOIN HISTORIQUE_AGENT_AFFAIRE HAAF ON HAAF.AFFA_ID = AFFA.AFFA_ID AND HAAF.SOCI_CODE = AFFA.SOCI_CODE ");
                strSQL.AppendLine(" AND HAAF.HAAF_DATE >= AFFE.ENCA_DATE ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN1 ON AGEN1.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD1 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN2 ON AGEN2.AGEN_CODE = HAAF.HAAF_AGEN_INT1 ");

                // voir avec sst 

                strSQL.AppendLine(" LEFT JOIN AGENT AGEN3 ON AGEN3.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD2 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN4 ON AGEN4.AGEN_CODE = HAAF.HAAF_AGEN_INT2      ");

                strSQL.AppendLine(" LEFT JOIN AGENT AGEN5 ON AGEN5.AGEN_CODE = AFFA.AFFA_AGIN_COUR_COD3 ");
                strSQL.AppendLine(" LEFT JOIN AGENT AGEN6 ON AGEN6.AGEN_CODE = HAAF.HAAF_AGEN_INT3      ");

                strSQL.AppendLine($" WHERE AFFA.SOCI_CODE = '{SocieteCode}' AND AFFE.ENCA_DATE BETWEEN '{dtDebutEx}' AND '{dtFinEx}' AND ");
                strSQL.AppendLine($" AFFE.ENCA_TYPE = 'TAL' AND AFFE.ENCA_SENS = '{debitORCredit}' AND (HAAF.HAAF_DATE IS NULL OR HAAF.HAAF_DATE = ");
                strSQL.AppendLine(" (SELECT MIN(HAAF1.HAAF_DATE) FROM HISTORIQUE_AGENT_AFFAIRE HAAF1 WHERE HAAF1.HAAF_DATE >= AFFE.ENCA_DATE ");
                strSQL.AppendLine(" AND HAAF1.AFFA_ID = AFFA.AFFA_ID AND HAAF1.SOCI_CODE = AFFA.SOCI_CODE)) ");

                if (!tousAgents)
                { //voir avec sst
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN1.AGEN_CODE ELSE AGEN2.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN3.AGEN_CODE ELSE AGEN4.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");
                    strSQL.AppendLine($" AND (CASE WHEN HAAF.HAAF_DATE IS NULL THEN AGEN5.AGEN_CODE ELSE AGEN6.AGEN_CODE END) = '{vmAgent.AGEN_CODE}' ");
                }
                strSQL.AppendLine(" GROUP BY AGEN1.AGEN_NOM, AGEN1.AGEN_PREN, AGEN2.AGEN_NOM, AGEN2.AGEN_PREN, AGEN1.AGEN_CODE, AGEN2.AGEN_CODE,HAAF.HAAF_DATE, MONTH(AFFE.ENCA_DATE) ");


                string sqlDb = $"{strSQL.ToString()}";
                list = _context.Database.SqlQuery<VMCalculEditionStatistique>(sqlDb).ToList();
                return list;
            }
        }

        public bool ValideClef(string AncienClef, string CurrentClef)
        {
            /* If Not rec.EOF And Not rec.BOF Then
         If TesterNull(rec("AGEN_CLEF"), "") <> szAncClef Then
             ValideClef = False
         Else
             ValideClef = True
         End If
     Else
         ValideClef = False
     End If*/
            AncienClef = Cryptage.CrypteMDPOldUser(AncienClef);
            return CurrentClef != AncienClef;
        }
    }
}
