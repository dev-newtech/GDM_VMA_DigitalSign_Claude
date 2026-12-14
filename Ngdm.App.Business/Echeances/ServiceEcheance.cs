using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.AutresObjets;
using Ngdm.App.Business.Base;
using DataSourceRequest = Kendo.Mvc.UI.DataSourceRequest;
using DataSourceResult = Kendo.Mvc.UI.DataSourceResult;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Talents;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Ngdm.App.Business.Comptabilite;

namespace Ngdm.App.Business.Echeances
{
    public class ServiceEcheance : ServiceBase
    {
        MappingContext<AutoMapperEcheanceConfig> _mappingContext = null;
        private ServiceTabRef _serviceTabRef = null;
        private ServiceAffaire _serviceAffaire = null;
        private ServiceCommun _serviceCommun = null;
        private ServiceContractant _serviceContractant = null;
        public ServiceEcheance(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperEcheanceConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
        }
        public List<VMEcheance> Liste(ISearchCritere critere)
        {
            return (List<VMEcheance>)ListeGrille(critere, null).Data;
        }

        // Colonnes du SELECT de ListeGrille utilisables pour le tri, les filtres et les sommes de la grille faits par SQL Server
        // (ECHE_FACO_COMM et ECHE_FARE_COMM exclues : colonnes text, non triables par SQL Server)
        private static readonly HashSet<string> ColonnesGrille = new HashSet<string>(StringComparer.Ordinal)
        {
            "ECHE_ID", "AFFA_ID", "TALE_PSEU_NOM", "CONTRACTANT_NOM", "PAYEUR_NOM", "ECHE_DATE", "ECHE_RANG",
            "ECHE_LIBE", "ECHE_TYPE", "ECHE_TALE_MONT", "ECHE_TALE_SOLD", "ECHE_FACO_STAT", "ECHE_COMM_MONT",
            "ECHE_COMM_SOLD", "AFFA_LIBE", "TYPE_REMU_CODE", "ECHE_MONT_STAT", "ECHE_DATE_STAT", "ECHE_FARE_STAT",
            "ECHE_FARE_DATE_EDIT", "ECHE_FARE_NUME", "ECHE_FARE_DATE_EXIG", "ECHE_FARE_DATE_RAPP", "ECHE_TALE_CUMU",
            "ECHE_FACO_NUME", "ECHE_FACO_COMP", "ECHE_FACO_DATE_RAPP", "ECHE_COMM_CUMU", "CONT_ID", "TALE_ID",
            "TALENT_FULL_NAME", "ECHE_TIER_PAYE", "AYANT_FULL_NAME", "ECHE_TIER_PAYR", "OEUV_ID", "ECHE_DATE_MODI",
            "ECHE_DATE_CREA", "ECHE_OPER_CODE", "ECHE_FACO_DATE_EDIT", "ECHE_FACO_DATE_EXIG", "ECHE_COMM_TAUX_TVA",
            "ECHE_TALE_TAUX_TVA", "ECHE_COMM_RELA", "ECHE_TALE_RELA", "ECHE_ANNU", "COMP_CODE", "ECHE_AGEX_CODE",
            "ECHE_AGIN_COD1", "ECHE_AGIN_COD2", "ECHE_AGIN_COD3", "ECHE_COMM_LOCA_FISC", "ECHE_COMM_MONT_TVA",
            "ECHE_COMM_TTC", "ECHE_ETAT", "ECHE_FACO_COMP_CODE", "ECHE_FACO_COMP_TVA_COLL", "ECHE_FACO_COMP_TVA_PAYE",
            "ECHE_FACO_COMP_VENT", "ECHE_FACO_DATE", "ECHE_FACO_DATE_COMP", "ECHE_FACO_DATE_REGL", "ECHE_FACO_JNAL",
            "ECHE_FACO_LIBE", "ECHE_FACO_NOMB_RAPP", "ECHE_FACO_NUME_PIEC", "ECHE_FACO_RANG", "ECHE_FACO_MODE_COMP",
            "ECHE_FACO_MODE_REGL", "ECHE_FACO_REF", "ECHE_FACO_TIER_PAYR", "ECHE_FACO_TYPE", "ECHE_FARE_COMP_CODE",
            "ECHE_FARE_COTI_MALA_MAJO", "ECHE_FARE_CSG_DEDU", "ECHE_FARE_CSG_NON_DEDU", "ECHE_FARE_LOCA_FISC",
            "ECHE_FARE_MODE_REGL", "ECHE_FARE_MONN", "ECHE_FARE_MONT_BRUT_HT", "ECHE_FARE_MONT_TTC",
            "ECHE_FARE_MONT_TVA", "ECHE_FARE_NOMB_RAPP", "ECHE_FARE_PLLT_SOCI_CONT_ADDI", "ECHE_FARE_RANG",
            "ECHE_FARE_RDS_NON_DEDU", "ECHE_FARE_REFE", "ECHE_FARE_RETE_SOUR", "ECHE_FARE_TAUX_TVA",
            "ECHE_FARE_TIER_PAYR", "ECHE_MODE_COMM", "ECHE_MONT", "ECHE_SPLIT_TAUX", "ECHE_TALE_ASSU_TVA",
            "ECHE_TALE_OPT_TVA", "ECHE_TALE_TYPE_FACT", "ECHE_TALE_TYPE_TVA", "LOCA_FISC_CODE", "TTVA_CODE",
            "TVA_CODE", "TALE_DCD", "TALE_RESI_FRAN", "AYAN_RESI_FRAN", "TALE_FRAIS_REEL_ACCE", "TALE_FRAIS_REEL_REFU",
            "METI_CODE"
        };

        /// <summary>
        /// Liste des échéances pour la grille : seule la page affichée est lue (tri, filtres de colonne, pagination et sommes
        /// du pied de grille faits par SQL Server, voir RequeteGrilleSql.LirePage). Si la grille groupe les lignes, demande
        /// un tri ou un filtre non traduisible en SQL, ou si dsRequest est null : liste complète, triée/filtrée/totalisée
        /// en mémoire par Kendo (ancien fonctionnement).
        /// </summary>
        public DataSourceResult ListeGrille(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMEcheance> listViewModel = new List<VMEcheance>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder($" WHERE ECHEANCE.SOCI_CODE = '{SocieteCode}' ");
                StringBuilder strSQLSort = new StringBuilder();

                strSQLSelect.AppendLine(" SELECT ECHE_ID, ECHEANCE.AFFA_ID, TALENT.TALE_PSEU_NOM, ");
                strSQLSelect.AppendLine(" CONTRACTANT.CONT_NOM AS CONTRACTANT_NOM,");
                strSQLSelect.AppendLine(" PAYEUR.CONT_NOM +' '+ PAYEUR.CONT_PREN AS PAYEUR_NOM,");

                strSQLSelect.AppendLine(" ECHE_DATE,ECHE_RANG, ECHE_LIBE, ECHE_TYPE, ");
                strSQLSelect.AppendLine(" ECHE_TALE_MONT, ECHE_TALE_SOLD, ECHE_FACO_STAT, ECHE_COMM_MONT, ECHE_COMM_SOLD, ");
                strSQLSelect.AppendLine(" AFFAIRE.AFFA_LIBE, TYPE_REMU_CODE, ECHE_MONT_STAT, ECHE_DATE_STAT, ");
                strSQLSelect.AppendLine(" ECHE_FARE_STAT, ECHE_FARE_DATE_EDIT, ECHE_FARE_NUME, ");
                strSQLSelect.AppendLine(" ECHE_FARE_DATE_EXIG, ECHE_FARE_DATE_RAPP, ECHE_TALE_CUMU, ");
                strSQLSelect.AppendLine(" ECHE_FACO_NUME, ECHE_FACO_COMP, ");
                strSQLSelect.AppendLine(" ECHE_FACO_DATE_RAPP, ECHE_COMM_CUMU, ");
                strSQLSelect.AppendLine(" ECHEANCE.CONT_ID, ECHEANCE.TALE_ID, ");
                strSQLSelect.AppendLine(" TALENT.TALE_PSEU_NOM + ' ' + TALENT.TALE_PSEU_PREN AS TALENT_FULL_NAME, ");
                strSQLSelect.AppendLine(" ECHE_TIER_PAYE, AYAN_NOM + ' ' + AYAN_PREN AS AYANT_FULL_NAME, ECHE_TIER_PAYR, AFFAIRE.OEUV_ID,");
                strSQLSelect.AppendLine(" ECHE_DATE_MODI, ECHE_DATE_CREA, ECHE_OPER_CODE, ");
                strSQLSelect.AppendLine(" ECHE_FACO_DATE_EDIT,ECHE_FACO_DATE_EXIG,");
                strSQLSelect.AppendLine(" ECHE_COMM_TAUX_TVA,ECHE_TALE_TAUX_TVA,");
                strSQLSelect.AppendLine(" ECHE_COMM_RELA, ECHE_TALE_RELA, ECHE_ANNU,");
                strSQLSelect.AppendLine(" ECHEANCE.COMP_CODE,ECHE_AGEX_CODE ,ECHE_AGIN_COD1,ECHE_AGIN_COD2,");
                strSQLSelect.AppendLine(" ECHE_AGIN_COD3,ECHE_COMM_LOCA_FISC,ECHE_COMM_MONT_TVA,");
                strSQLSelect.AppendLine(" ECHE_COMM_TTC,ECHE_ETAT,ECHE_FACO_COMM,ECHE_FACO_COMP_CODE,");
                strSQLSelect.AppendLine(" ECHE_FACO_COMP_TVA_COLL,ECHE_FACO_COMP_TVA_PAYE,");
                strSQLSelect.AppendLine(" ECHE_FACO_COMP_VENT,ECHE_FACO_DATE,ECHE_FACO_DATE_COMP,");
                strSQLSelect.AppendLine(" ECHE_FACO_DATE_REGL,ECHE_FACO_JNAL,ECHE_FACO_LIBE,");
                strSQLSelect.AppendLine(" ECHE_FACO_NOMB_RAPP,ECHE_FACO_NUME_PIEC,ECHE_FACO_RANG,");
                // Virgule manquante après ECHE_FACO_MONN : la monnaie était lue dans ECHE_FACO_REF et ECHE_FACO_MONN restait vide
                strSQLSelect.AppendLine(" ECHE_FACO_MODE_COMP,ECHE_FACO_MODE_REGL,ECHE_FACO_MONN,");
                strSQLSelect.AppendLine(" ECHE_FACO_REF,ECHE_FACO_TIER_PAYR,ECHE_FACO_TYPE,");
                strSQLSelect.AppendLine(" ECHE_FARE_COMM,ECHE_FARE_COMP_CODE,ECHE_FARE_COTI_MALA_MAJO,");
                strSQLSelect.AppendLine(" ECHE_FARE_CSG_DEDU,ECHE_FARE_CSG_NON_DEDU,ECHE_FARE_LOCA_FISC,");
                strSQLSelect.AppendLine(" ECHE_FARE_MODE_REGL,ECHE_FARE_MONN,ECHE_FARE_MONT_BRUT_HT,");
                strSQLSelect.AppendLine(" ECHE_FARE_MONT_TTC,ECHE_FARE_MONT_TVA,ECHE_FARE_NOMB_RAPP,");
                strSQLSelect.AppendLine(" ECHE_FARE_PLLT_SOCI_CONT_ADDI,ECHE_FARE_RANG,ECHE_FARE_RDS_NON_DEDU,");
                strSQLSelect.AppendLine(" ECHE_FARE_REFE,ECHE_FARE_RETE_SOUR,ECHE_FARE_TAUX_TVA,ECHE_FARE_TIER_PAYR,");
                strSQLSelect.AppendLine(" ECHE_MODE_COMM,ECHE_MONT,");
                strSQLSelect.AppendLine(" ECHE_SPLIT_TAUX,ECHE_TALE_ASSU_TVA,ECHE_TALE_OPT_TVA,");
                strSQLSelect.AppendLine(" ECHE_TALE_TYPE_FACT,ECHE_TALE_TYPE_TVA,ECHEANCE.LOCA_FISC_CODE,TTVA_CODE,");
                strSQLSelect.AppendLine(" TVA_CODE, TALENT.TALE_DCD, TALENT.TALE_RESI_FRAN, AYANT_DROIT.AYAN_RESI_FRAN,  ");
                strSQLSelect.AppendLine(" TALENT.TALE_FRAIS_REEL_ACCE, TALENT.TALE_FRAIS_REEL_REFU, AFFAIRE.METI_CODE  ");
                strSQLFrom.AppendLine(" FROM echeance LEFT JOIN AFFAIRE ON ECHEANCE.AFFA_ID = AFFAIRE.AFFA_ID and ECHEANCE.SOCI_CODE = AFFAIRE.SOCI_CODE");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT as PAYEUR ON ECHEANCE.ECHE_TIER_PAYR = PAYEUR.CONT_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT  ON ECHEANCE.CONT_ID = CONTRACTANT.CONT_ID  ");
                strSQLFrom.AppendLine(" LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID and  ECHEANCE.SOCI_CODE = TALENT.SOCI_CODE  ");
                strSQLFrom.AppendLine(" LEFT JOIN AYANT_DROIT ON ECHEANCE.ECHE_TIER_PAYE = AYANT_DROIT.AYAN_ID AND ECHEANCE.SOCI_CODE = AYANT_DROIT.SOCI_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN OEUVRE ON AFFAIRE.OEUV_ID = OEUVRE.OEUV_ID ");
                //MCA
                #region code vb
                /*
                       If Right(szTag, Len(szTag) - InStr(szTag, "|")) = "COM" Then
            szClauseWhere = szClauseWhere & " ECHE_FACO_STAT ='" & STI_FACTURE & "'"
        Else
            szClauseWhere = szClauseWhere & " (ECHE_FARE_STAT ='" & STI_FACTURE & "' OR ECHE_FARE_STAT ='" & STI_APPEL_ECHEANCE & "')"
        End If

                 */
                #endregion
                if (critere.CritereSelection == CST_Echeances.STI_ECHE_TOUS)
                {
                    strSQLWhere.AppendLine(critere.ToSqlClause<VMEcheance>());
                }
                //else
                //{
                //    if (critere.CritereSelection == CST_Echeances.STI_ECHE_AFFICHAGE_COMMISION)
                //    {
                //        strSQLWhere.AppendLine($" AND ECHE_FACO_STAT = '{CST_Factures.STI_FACTURE}' ");
                //    }
                //    else if (critere.CritereSelection == CST_Echeances.STI_ECHE_REMUNERATION)
                //    {
                //        strSQLWhere.AppendLine($" AND (ECHE_FARE_STAT = '{CST_Factures.STI_FACTURE}' OR ECHE_FARE_STAT = '{CST_Factures.STI_APPEL_ECHEANCE}' ) ");
                //    }
                //}

                if (critere.CritereItemId != null)
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListEcheanceEncaisses:
                        case EnumListMode.ListEcheanceNonSoldees:
                        case EnumListMode.ListEcheanceAffectation:
                        case EnumListMode.ListEcheanceMvtFond:
                        case EnumListMode.ListEcheanceRepriseAttente:
                            break;
                        case EnumListMode.ListEcheanceTalent:
                            strSQLWhere.AppendLine($" AND ECHEANCE.TALE_ID = '{critere.CritereItemId}' ");
                            break;
                        case EnumListMode.ListEcheanceContractant:
                            strSQLWhere.AppendLine($" AND ECHEANCE.CONT_ID = '{critere.CritereItemId}' ");
                            break;
                        case EnumListMode.ListEcheanceAffaire:
                            strSQLWhere.AppendLine($" AND ECHEANCE.AFFA_ID = '{critere.CritereItemId}' ");
                            break;
                        case EnumListMode.ListEcheanceOeuvre:
                            strSQLWhere.AppendLine($" AND AFFAIRE.OEUV_ID = '{critere.CritereItemId}' ");
                            break;
                            #region  To do MCA :  Eche facturées
                            /*
                             *      Case "Contractant"
                        szClauseWhere = szClauseWhere & " AND ECHEANCE.CONT_ID='" & IdContractant & "'"
                    Case "Talent"
                        szClauseWhere = szClauseWhere & " AND ECHEANCE.TALE_ID ='" & IdTalent & "'"
                    Case "Affaire"
                        szClauseWhere = szClauseWhere & " AND ECHEANCE.AFFA_ID ='" & Affaire & "'"
                             */
                            #endregion
                            //case EnumListMode.MvvmSelector_EcheanceFactureesParAffaire:
                            //    strSQLWhere.AppendLine($" AND ECHEANCE.AFFA_ID = '{critere.CritereItemId}' ");
                            //    break;
                            //case EnumListMode.MvvmSelector_EcheanceFactureesParTalent:
                            //    strSQLWhere.AppendLine($" AND ECHEANCE.TALE_ID = '{critere.CritereItemId}' ");
                            //    break;
                            //case EnumListMode.MvvmSelector_EcheanceFactureesParContractant:
                            //    strSQLWhere.AppendLine($" AND ECHEANCE.CONT_ID = '{critere.CritereItemId}' ");
                            //    break;

                    }
                }

                // 17/04/20107 : TO DO SST plus tard pour les modules affectations, MvtFonds et RepriseAttente
                switch (critere.ListMode)
                {
                    case EnumListMode.ListEcheanceAffectation:
                    case EnumListMode.ListEcheanceMvtFond:
                    case EnumListMode.ListEcheanceRepriseAttente:
                    case EnumListMode.MvvmSelector_ListEcheanceFactureeCommission:
                    case EnumListMode.MvvmSelector_ListEcheanceFactureeRemuneration:
                    case EnumListMode.MvvmSelector_EcheanceFactureesParAffaire:
                    case EnumListMode.MvvmSelector_EcheanceFactureesParTalent:
                    case EnumListMode.MvvmSelector_EcheanceFactureesParContractant:
                        /*
                         
                        'Filtre lors de la sélection d'une échéance pour affectation
                        If NomFeuilleAppelante = "frmAffectation" Or NomFeuilleAppelante = "frmMvtFonds" Or NomFeuilleAppelante = "frmRepriseAttente" Then
                            If Right(szClauseWhere, 5) <> "WHERE" Then szClauseWhere = szClauseWhere & " AND "
                            If Right(szTag, Len(szTag) - InStr(szTag, "|")) = "COM" Then
                                szClauseWhere = szClauseWhere & " ECHE_FACO_STAT ='" & STI_FACTURE & "'"
                            Else
                                szClauseWhere = szClauseWhere & " (ECHE_FARE_STAT ='" & STI_FACTURE & "' OR ECHE_FARE_STAT ='" & STI_APPEL_ECHEANCE & "')"
                            End If
                        End If
                        */
                        //Echéance facture
                        if (critere.CritereSelection == CST_Echeances.STI_ECHE_REMUNERATION)
                            strSQLWhere.AppendLine($" And (ECHE_FARE_STAT ='{CST_Factures.STI_FACTURE}' OR ECHE_FARE_STAT ='{CST_Factures.STI_APPEL_ECHEANCE}') ");
                        else
                            strSQLWhere.AppendLine($" And ECHE_FACO_STAT ='{CST_Factures.STI_FACTURE}'");

                        break;
                }
                /*
                 *     'Gestion du tri
    If NomFeuilleAppelante = "frmAffaire" Then
        If strTri = 4 Then
            strSQL = strSQL & " , " & 4 & " " & strSens
        Else
            strSQL = strSQL & " ORDER BY " & strTri & " " & strSens
            strSQL = strSQL & " , " & 4 & " " & strSens
        End If
    Else
        If strTri <> 1 And strTri <> 4 Then
            strSQL = strSQL & " ORDER BY " & strTri & " " & strSens
            strSQL = strSQL & " , " & 1 & " " & strSens
            strSQL = strSQL & " , " & 4 & " " & strSens
        Else
            If strTri = 1 Then
                strSQL = strSQL & " ORDER BY " & 1 & " " & strSens
                strSQL = strSQL & " , " & 4 & " " & strSens
            Else
                strSQL = strSQL & " ORDER BY " & 4 & " " & strSens
                strSQL = strSQL & " , " & 1 & " " & strSens
            End If
        End If
    End If
                 */
                // MCA 16/10/2018 : suite au fiche 666
                // en cas d'aanulation ds mouvement de fond, le selector facture 
                // doit afficher les factures dont le ECHE_COMM_SOLD , ECHE_TALE_SOLD est 0 

                //if (critere.ListMode == EnumListMode.MvvmSelector_ListEcheanceFactureeCommission)
                //{
                //    strSQLWhere.AppendLine($" AND ISNULL(ECHE_COMM_SOLD, 0) != 0  ");
                //}

                //if (critere.ListMode == EnumListMode.MvvmSelector_ListEcheanceFactureeRemuneration)
                //{
                //    strSQLWhere.AppendLine($" AND ISNULL(ECHE_TALE_SOLD, 0) != 0  ");
                //}

                // Requête utilisée comme sous-requête par LirePage : ses noms de colonnes doivent être uniques
                // (PAYEUR_NOM était en double : Entity Framework lisait déjà la 1re, nom + prénom du payeur)
                string sqlListe = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                DataSourceResult page = RequeteGrilleSql.LirePage<VMEcheance>(_context.Database, sqlListe, dsRequest, ColonnesGrille,
                    "Q.[AFFA_ID] ASC, Q.[ECHE_RANG] ASC", "ECHE_ID", "ASC");
                if (page != null)
                    return page;

                if (string.IsNullOrEmpty(critere.SortField))
                {
                    //strSQLSort.AppendLine($" ORDER BY ECHEANCE.AFFA_ID, ECHEANCE.ECHE_RANG desc");
                    //Pour VMA l'order de eche_rang est croissant
                    strSQLSort.AppendLine($" ORDER BY ECHEANCE.AFFA_ID, ECHEANCE.ECHE_RANG asc");
                }
                // Gestion du tri
                else if (critere.ListMode == EnumListMode.ListEcheanceAffaire)
                {
                    if (critere.SortField == "CONT_NOM")
                    {
                        strSQLSort.AppendLine($" ORDER BY  {critere.SortField},  CONTRACTANT.CONT_NOM {critere.SortDirectionSql}");
                    }
                    else
                    {
                        strSQLSort.AppendLine($" ORDER BY {critere.SortField} {critere.SortDirectionSql}");
                        strSQLSort.AppendLine($" , CONTRACTANT.CONT_NOM {critere.SortDirectionSql}");
                    }
                }
                else if (critere.SortField != "ECHE_ID" && critere.SortField != "CONT_NOM")
                {
                    strSQLSort.AppendLine($" ORDER BY {critere.SortField}  {critere.SortDirectionSql}");
                    strSQLSort.AppendLine($" , ECHE_ID  {critere.SortDirectionSql}");
                    strSQLSort.AppendLine($" ,  CONTRACTANT.CONT_NOM  {critere.SortDirectionSql}");
                }
                else if (critere.SortField == "ECHE_ID")
                {
                    strSQLSort.AppendLine($" ORDER BY ECHE_ID {critere.SortDirectionSql}");
                    strSQLSort.AppendLine($" ,  CONTRACTANT.CONT_NOM  {critere.SortDirectionSql}");
                }
                else
                {
                    strSQLSort.AppendLine($" ORDER BY  CONTRACTANT.CONT_NOM  {critere.SortDirectionSql}");
                    strSQLSort.AppendLine($" , ECHE_ID  {critere.SortDirectionSql}");
                }



                string sqlDb = $"{sqlListe} {strSQLSort.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMEcheance>(sqlDb).ToList();

                return RequeteGrilleSql.ResultatComplet(listViewModel, dsRequest);

            }


        }
        /// <summary>
        /// voir avec sst : qualité de code 
        /// </summary>
        /// <param name="numFact"></param>
        /// <param name="typeAffectationMono"></param>
        /// <param name="dataRule"></param>
        /// <returns></returns>
        public VMEcheance RechercheInfoFacture(string numFact, string typeAffectationMono, ref VMDataRule dataRule)
        {
            // SST : http://nbconseil-helpdesk.com/cockpit/tickets/edit/427
            // Encore une fois j'ai voulu solder un virement mais la GDM Web n'a pas trouvé la facture alors qu'elle existe bien.
            numFact = numFact.Trim();

            ServiceAffectation _serviceAffectation = new ServiceAffectation(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                VMEcheance vmEcheance = new VMEcheance();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder($" WHERE ECHEANCE.SOCI_CODE = '{SocieteCode}' ");
                strSQLSelect.AppendLine("SELECT ECHE_ID,ECHE_COMM_MONT ,ECHE_TALE_MONT ,ECHE_COMM_SOLD ,");
                strSQLSelect.AppendLine(" CONTRACTANT.CONT_ID , ECHEANCE.TALE_ID  , ");
                strSQLSelect.AppendLine(" ECHEANCE.ECHE_TIER_PAYE , ECHEANCE.ECHE_FACO_TIER_PAYR , ");
                strSQLSelect.AppendLine(" ECHE_COMM_CUMU , ECHEANCE.AFFA_ID,ECHE_RANG,TALE_PSEU_NOM + ' ' + TALE_PSEU_PREN AS TALENT_FULL_NAME,");
                strSQLSelect.AppendLine(" CONTRACTANT.CONT_NOM as CONTRACTANT_NOM,ECHE_COMM_TAUX_TVA  ,TYPE_REMU_CODE,ECHE_LIBE,AFFA_LIBE, ");
                strSQLSelect.AppendLine(" ECHE_FACO_STAT ,ECHE_FACO_NUME,ECHE_FARE_NUME, ");
                strSQLSelect.AppendLine(" ECHE_TALE_SOLD, CONTRACTANT.CONT_ID, ECHEANCE.TALE_ID, ");
                strSQLSelect.AppendLine(" ECHEANCE.ECHE_TIER_PAYE, ECHEANCE.ECHE_FARE_TIER_PAYR ,ECHE_TALE_CUMU, ");
                strSQLSelect.AppendLine(" ECHEANCE.AFFA_ID, ECHE_RANG, ");
                strSQLSelect.AppendLine(" ECHE_TALE_TAUX_TVA,ECHE_FARE_STAT,TALE_FRAIS_REEL_ACCE, TALE_FRAIS_REEL_REFU, CONTRACTANT.*  ");
                strSQLSelect.AppendLine(" , AYAN_NOM + ' ' + AYAN_PREN AS AYANT_FULL_NAME ");

                strSQLFrom.AppendLine(" from ECHEANCE ");
                strSQLFrom.AppendLine(" LEFT JOIN TALENT ON TALENT.TALE_ID = ECHEANCE.TALE_ID AND TALENT.SOCI_CODE = ECHEANCE.SOCI_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN AYANT_DROIT ON ECHEANCE.ECHE_TIER_PAYE = AYANT_DROIT.AYAN_ID AND ECHEANCE.SOCI_CODE = AYANT_DROIT.SOCI_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT ON CONTRACTANT.CONT_ID = ECHEANCE.CONT_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN AFFAIRE ON AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID AND AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE ");
                if (typeAffectationMono == CST_Factures.STI_FACTURE_COMMISSION)
                    strSQLWhere.AppendLine($" and (ECHE_FACO_NUME='{numFact}' OR ECHE_FACO_NUME='{numFact}*')");
                else
                    strSQLWhere.AppendLine($" and (ECHE_FARE_NUME='{numFact}' OR ECHE_FARE_NUME='{numFact}*') ");


                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                vmEcheance = _context.Database.SqlQuery<VMEcheance>(sqlDb).FirstOrDefault();
                bool isFactureExiste = false;
                bool isEcheanceNotFACNotAE = false;
                switch (typeAffectationMono)
                {
                    case CST_Factures.STI_FACTURE_COMMISSION:

                        //typeAffectationMono : TAL OR COM
                        //If bl = True And TypeFacture <> STI_FACTURE And TypeFacture <> STI_APPEL_ECHEANCE Then bl = False

                        isFactureExiste = ((vmEcheance != null
                                             && vmEcheance.ECHE_FACO_STAT != CST_Factures.STI_FACTURE
                                             && vmEcheance.ECHE_FACO_STAT != CST_Factures.STI_APPEL_ECHEANCE) == true) ? false : (vmEcheance != null);

                        break;
                    case CST_Mouvements.STI_AFFECT_TALENT:
                        isFactureExiste = ((vmEcheance != null
                                                  && vmEcheance.ECHE_FARE_STAT != CST_Factures.STI_FACTURE
                                                  && vmEcheance.ECHE_FARE_STAT != CST_Factures.STI_APPEL_ECHEANCE) == true) ? false : (vmEcheance != null);
                        break;
                }
                if (isFactureExiste)
                {//voir avec sst typeAffectationMono :
                    VMEcheance recupEcheanceHorsConn = _serviceAffectation.RecupInfoEcheanceHorsConn(vmEcheance, typeAffectationMono);
                    isFactureExiste = (recupEcheanceHorsConn == null) ? false : true;
                }
                if (!isFactureExiste)
                {
                    if (vmEcheance != null)
                    { //typeAffectationMono : TAL OR COM
                        if (typeAffectationMono == CST_Factures.STI_FACTURE_COMMISSION)
                        {
                            isEcheanceNotFACNotAE = (vmEcheance.ECHE_FACO_STAT != CST_Factures.STI_FACTURE
                   && vmEcheance.ECHE_FACO_STAT != CST_Factures.STI_APPEL_ECHEANCE
                   && string.IsNullOrEmpty(vmEcheance.ECHE_FACO_STAT) == false);
                        }
                        else
                        {
                            isEcheanceNotFACNotAE = (vmEcheance.ECHE_FARE_STAT != CST_Factures.STI_FACTURE
                          && vmEcheance.ECHE_FARE_STAT != CST_Factures.STI_APPEL_ECHEANCE
                          && string.IsNullOrEmpty(vmEcheance.ECHE_FARE_STAT) == false);

                        }
                    }
                    if (isEcheanceNotFACNotAE)
                    {
                        dataRule.Message = "Impossible d'effectuer une affectation sur un avoir ou une annulation d'appel d'échéance";
                    }
                    else
                    {
                        dataRule.Message = "Facture inexistante ou ayant fait l'objet d'un avoir/annulation";
                    }
                }
                return vmEcheance;
            }
        }
        public VMEcheance MajEcheanceFromFactureCommission(VMFacture_Commission tFacture)
        {
            VMEcheance echeanceViewModel = GetEcheanceById(tFacture.ECHE_ID);
            echeanceViewModel.ECHE_FACO_RANG = tFacture.FACO_RANG;
            echeanceViewModel.ECHE_FACO_STAT = tFacture.FACO_STAT.GetStringValue();
            echeanceViewModel.ECHE_FACO_MODE_REGL = tFacture.FACO_MODE_REGL.GetStringValue();
            echeanceViewModel.ECHE_FACO_DATE_EXIG = tFacture.FACO_DATE_EXIG;
            echeanceViewModel.ECHE_FACO_NUME = tFacture.FACO_NUME;
            echeanceViewModel.ECHE_FACO_MONN = tFacture.FACO_MONN_CODE.GetStringValue();
            echeanceViewModel.ECHE_FACO_COMM = tFacture.FACO_COMM.GetStringValue();
            echeanceViewModel.ECHE_FACO_REF = tFacture.FACO_REFE.GetStringValue();

            if (tFacture.FACO_DATE_EDIT == null)
            {
                echeanceViewModel.ECHE_FACO_DATE_EDIT = null;
            }
            else
            {
                //PAD 1768 - Modification date edition facture à la seconde près
                echeanceViewModel.ECHE_FACO_DATE_EDIT = tFacture.FACO_DATE_EDIT;
            }
            echeanceViewModel.ECHE_FACO_DATE_COMP = tFacture.FACO_DATE_COMP;
            echeanceViewModel.ECHE_FACO_MODE_COMP = tFacture.FACO_MODE_COMP.GetStringValue();
            echeanceViewModel.LOCA_FISC_CODE = tFacture.LOCA_FISC_CODE;
            echeanceViewModel.TVA_CODE = tFacture.TVA_CODE.GetDecimalValue();
            echeanceViewModel.ECHE_COMM_TAUX_TVA = tFacture.FACO_TVA_TAUX.GetDecimalValue();
            echeanceViewModel.ECHE_FACO_TIER_PAYR = tFacture.FACO_TIER_PAYR;
            echeanceViewModel.ECHE_FACO_COMP_CODE = tFacture.COMP_CODE;
            echeanceViewModel.ECHE_COMM_MONT = tFacture.FACO_MONT_HT.GetDecimalValue();
            echeanceViewModel.ECHE_COMM_MONT_TVA = tFacture.FACO_MONT_TVA.GetDecimalValue();
            echeanceViewModel.ECHE_COMM_TTC = tFacture.FACO_MONT_TTC.GetDecimalValue();
            echeanceViewModel.ECHE_FACO_COMP_VENT = tFacture.FACO_COMP_VENT;
            echeanceViewModel.ECHE_FACO_COMP_TVA_COLL = tFacture.FACO_COMP_TVA_COLL;
            echeanceViewModel.ECHE_FACO_COMP_TVA_PAYE = tFacture.FACO_COMP_TVA_PAYE;
            echeanceViewModel.ECHE_FACO_DATE_RAPP = tFacture.FACO_DATE_RAPP;
            echeanceViewModel.ECHE_FACO_NOMB_RAPP = tFacture.FACO_NOMB_RAPP;
            //MCA 06/06/2018 --> ticket 440
            //  'rec1echeance.Fields("ECHE_TIER_PAYR") = TesterChaineVide(tFacture.TiersPayeur)
            //code commenté en vb 
            //    echeanceViewModel.ECHE_TIER_PAYR = tFacture.FACO_TIER_PAYR;
            echeanceViewModel.ECHE_FACO_NUME_PIEC = tFacture.FACO_NUME_PIEC;
            echeanceViewModel.ECHE_FACO_JNAL = tFacture.FACO_JNAL;

            echeanceViewModel.ECHE_DATE_MODI = DateTime.Now;
            echeanceViewModel.ECHE_OPER_CODE = CurrentUser.UserLogin;


            if (echeanceViewModel.ECHE_MODE_COMM == CST_Affaires.STI_MODE_COMM_SANS)
            {
                echeanceViewModel.ECHE_SPLIT_TAUX = 0;
            }

            return echeanceViewModel;
        }

        public bool CopyEcheance(VMEcheance itemToCopy, VMCopyEcheance copyParams)
        {
            decimal commission, remuneration, montTVA;
            decimal cumulCommission = 0, cumulRemuneration = 0;
            StringBuilder query = new StringBuilder();
            bool result;
            int resultatInsertion;
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        if (copyParams.partageMontant)
                        {
                            remuneration = itemToCopy.ECHE_TALE_MONT.GetDecimalValue() / copyParams.nbCopy;
                            commission = itemToCopy.ECHE_COMM_MONT.GetDecimalValue() / copyParams.nbCopy;
                        }
                        else
                        {
                            remuneration = itemToCopy.ECHE_TALE_MONT.GetDecimalValue();
                            commission = itemToCopy.ECHE_COMM_MONT.GetDecimalValue();
                        }

                        montTVA = commission * itemToCopy.ECHE_COMM_TAUX_TVA.GetDecimalValue() / 100;
                        ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
                        //decimal? lastRank = serviceCommun.GetNewEntityRank<VMEcheance>(_context, itemToCopy);
                        decimal lastRank = GetNewRank(_context, itemToCopy.AFFA_ID);
                        for (int i = 0; i < copyParams.nbCopy; i++)
                        {
                            if (i == copyParams.nbCopy - 2)
                            {
                                if (copyParams.partageMontant)
                                {
                                    commission = itemToCopy.ECHE_COMM_MONT.GetDecimalValue() - cumulCommission;
                                    remuneration = itemToCopy.ECHE_TALE_MONT.GetDecimalValue() - cumulRemuneration;
                                }
                            }
                            else
                            {
                                cumulCommission = cumulCommission + commission;
                                cumulRemuneration = cumulRemuneration + remuneration;
                            }
                            query.AppendLine(" INSERT ECHEANCE (AFFA_ID,TALE_ID,CONT_ID,OEUV_ID,ECHE_RANG,ECHE_LIBE,ECHE_TYPE,TYPE_REMU_CODE,ECHE_DATE,");
                            query.AppendLine(" ECHE_DATE_STAT,ECHE_MONT,ECHE_MONT_STAT,ECHE_MODE_COMM,ECHE_SPLIT_TAUX,");
                            query.AppendLine(" ECHE_TALE_MONT,ECHE_TALE_CUMU,ECHE_TALE_SOLD,ECHE_TALE_TYPE_FACT,TTVA_CODE,ECHE_TALE_TAUX_TVA,ECHE_TALE_ASSU_TVA,TVA_CODE,LOCA_FISC_CODE,");
                            query.AppendLine(" ECHE_COMM_TAUX_TVA,ECHE_COMM_MONT,ECHE_COMM_MONT_TVA,ECHE_COMM_TTC,");
                            query.AppendLine(" ECHE_COMM_CUMU,ECHE_COMM_SOLD,ECHE_TIER_PAYR,ECHE_TIER_PAYE,COMP_CODE,");
                            query.AppendLine(" ECHE_AGIN_COD1,ECHE_AGIN_COD2,ECHE_AGIN_COD3,ECHE_AGEX_CODE,ECHE_COMM_RELA,ECHE_TALE_RELA,ECHE_ANNU,ECHE_OPER_CODE,ECHE_DATE_CREA,ECHE_DATE_MODI,SOCI_CODE)");
                            query.AppendLine($" VALUES ( ");
                            query.AppendLine($"{itemToCopy.AFFA_ID.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.TALE_ID.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.CONT_ID.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.OEUV_ID.ToSqlValue()},");
                            //on calcule de nouveau le rang de l'echeance 
                            // puisque la requette d'insertion ne s'execute qu'en dehors du boucle for 
                            // donc on calcule le rang de chaque copie en se fonction du compteur de la 
                            // boucle for 
                            query.AppendLine($"{(lastRank + i).ToSqlValue()}, ");
                            query.AppendLine($"{itemToCopy.ECHE_LIBE.FormatSql().ToSqlValue()},");

                            query.AppendLine($"{itemToCopy.ECHE_TYPE.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.TYPE_REMU_CODE.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_DATE.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_DATE_STAT.ToSqlValue()},");
                            query.AppendLine($"{ (commission + remuneration).ToSqlValue() },");
                            query.AppendLine($"{itemToCopy.ECHE_MONT_STAT.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_MODE_COMM.ToSqlValue()}, ");
                            query.AppendLine($"{itemToCopy.ECHE_SPLIT_TAUX.ToSqlValue()}, ");
                            query.AppendLine($"{remuneration.ToSqlValue()},");
                            query.AppendLine($"0,{remuneration.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_TALE_TYPE_FACT.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.TTVA_CODE.ToSqlValue()},");

                            query.AppendLine($"{itemToCopy.ECHE_TALE_TAUX_TVA.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_TALE_ASSU_TVA.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.TVA_CODE.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.LOCA_FISC_CODE.ToSqlValue()},");

                            query.AppendLine($"{itemToCopy.ECHE_COMM_TAUX_TVA.ToSqlValue()},");
                            query.AppendLine($"{commission.ToSqlValue()},{montTVA.ToSqlValue()},");
                            query.AppendLine($"{(commission + montTVA).ToSqlValue()},0,{commission.ToSqlValue()},");

                            query.AppendLine($"{itemToCopy.ECHE_TIER_PAYR.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_TIER_PAYE.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.COMP_CODE.ToSqlValue()},");

                            query.AppendLine($"{itemToCopy.ECHE_AGIN_COD1.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_AGIN_COD2.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_AGIN_COD3.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_AGEX_CODE.ToSqlValue()},");
                            query.AppendLine($"{itemToCopy.ECHE_COMM_RELA.ToSqlValue()},");

                            query.AppendLine($"{itemToCopy.ECHE_TALE_RELA.ToSqlValue()},");

                            query.AppendLine("'N',");
                            query.AppendLine($"{CurrentUser.UserLogin.ToSqlValue()}, {DateTime.Now.ToSqlValue()}, {DateTime.Now.ToSqlValue()}, {SocieteCode.ToSqlValue()})");

                        }
                        resultatInsertion = _context.Database.ExecuteSqlCommand(query.ToString());
                        //Commit de la transaction
                        dbContextTransaction.Commit();
                        //affectation du resultat à retourné
                        result = resultatInsertion > 0;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        result = false;
                        throw;
                    }
                }
            }
            return result;
        }

        public VMEcheance GetEcheanceById(decimal? idEcheance)
        {
            VMEcheance viewModelEcheance = null;
            using (EFDbContext _context = new EFDbContext())
            {
                Echeance model = _context.Echeance.FirstOrDefault(e => e.ECHE_ID == idEcheance);
                if (model != null)
                {
                    viewModelEcheance = _mappingContext.GetViewModel<Echeance, VMEcheance>(model);

                    // Compléter  Les infos Talent
                    ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
                    VMTalent talentItem = serviceTalent.GetTalentBaseInfo(viewModelEcheance.TALE_ID.Value);
                    viewModelEcheance.TALE_DCD = talentItem.TALE_DCD;
                    viewModelEcheance.TALE_RESI_FRAN = talentItem.TALE_RESI_FRAN;

                    // Compléter les infos TVA
                    viewModelEcheance = SetInfoTvaTalent(viewModelEcheance, talentItem);

                    // Compléter les info Affaire
                    _serviceAffaire = new ServiceAffaire(CurrentUser);
                    VMAffaire affaireItem = _serviceAffaire.GetAffaire(viewModelEcheance.AFFA_ID);
                    viewModelEcheance.AFFA_CONT_SUB_ID = affaireItem.AFFA_CONT_SUBR_ID;
                    viewModelEcheance.METI_CODE = affaireItem.METI_CODE;

                    // Compléter les info facture
                    ServiceContractant _serviceContractant = new ServiceContractant(CurrentUser);
                    VMContractant tierPayeur = _serviceContractant.GetContractant(viewModelEcheance.ECHE_TIER_PAYR.GetDecimalValue());
                    viewModelEcheance.PAYEUR_NOM = tierPayeur.CONT_NOM + " " + tierPayeur.CONT_PREN;

                    // Compléter les info ayant droit
                    ServiceAyantDroit _serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
                    VMAyant_droit ayantDroit = _serviceAyantDroit.GetAyantDroit(viewModelEcheance.ECHE_TIER_PAYE.GetDecimalValue());
                    viewModelEcheance.AYANT_FULL_NAME = ayantDroit.AYANT_FULL_NAME;

                }
                return viewModelEcheance;
            }
        }
        private VMEcheance SetInfoTvaTalent(VMEcheance vmEcheance, VMTalent talentItem = null)
        {
            int annee_en_cours = DateTime.Now.Year;
            int annee_precedente = DateTime.Now.Year - 1;

            ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
            if (talentItem == null)
            {
                talentItem = serviceTalent.GetTalentBaseInfo(vmEcheance.TALE_ID.Value);
            }
            decimal? idAyantDroit = vmEcheance.ECHE_TIER_PAYE;
            bool ResiFrance = talentItem.TALE_RESI_FRAN.IsTrue();
            bool optTva = talentItem.TALE_TVA.IsTrue();

            bool assuTVA = false;

            vmEcheance.TALE_DCD = talentItem.TALE_DCD;
            if (vmEcheance.TALE_DCD == CST_Common.STI_OUI &&
                vmEcheance.ECHE_TIER_PAYE != null)
            {
                ServiceAyantDroit serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
                VMAyant_droit ayant_droitItem = serviceAyantDroit.GetAyantDroit(vmEcheance.ECHE_TIER_PAYE);
                ResiFrance = ayant_droitItem.AYAN_RESI_FRAN == CST_Common.STI_OUI;
                optTva = ayant_droitItem.AYAN_TVA.IsTrue();
            }
            if (ResiFrance == false)
            {
                vmEcheance.TTVA_CODE = null;
                vmEcheance.ECHE_TALE_TAUX_TVA = 0;
                vmEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_NON;
                vmEcheance.ECHE_TALE_ASSU_TVA_BOOL = false;
                assuTVA = false;
                vmEcheance = setFareStat(vmEcheance, assuTVA);
                return vmEcheance;
            }
            if (string.IsNullOrEmpty(vmEcheance.TYPE_REMU_CODE))
            {
                vmEcheance.TTVA_CODE = null;
                vmEcheance.ECHE_TALE_TAUX_TVA = 0;
                vmEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_NON;
                vmEcheance.ECHE_TALE_ASSU_TVA_BOOL = false;
                assuTVA = false;
                vmEcheance = setFareStat(vmEcheance, assuTVA);
                return vmEcheance;
            }

            using (EFDbContext _context = new EFDbContext())
            {
                // Récupérer le code et taux de TVA en fonction du type rému
                string strSQLQuery = "SELECT type_remuneration.TYPE_REMU_CODE, type_remuneration.TTVA_CODE,  ";
                strSQLQuery += "  TVA_TALENT.TTVA_TAUX AS ECHE_TALE_TAUX_TVA ";
                strSQLQuery += "  FROM type_remuneration ";
                strSQLQuery += "  LEFT JOIN TVA_TALENT ON TVA_TALENT.TTVA_CODE = type_remuneration.TTVA_CODE";
                strSQLQuery += $" WHERE type_remu_code='{vmEcheance.TYPE_REMU_CODE}' ";

                VMTypeRemuTva typeRemuTva = _context.Database.SqlQuery<VMTypeRemuTva>(strSQLQuery).ToList()?.FirstOrDefault();

                if (vmEcheance.TYPE_REMU_CODE == CST_Remunerations.STI_DROIT_AUTEUR)
                {
                    if (optTva)
                    {
                        vmEcheance.TTVA_CODE = typeRemuTva.TTVA_CODE;
                        vmEcheance.ECHE_TALE_TAUX_TVA = typeRemuTva.ECHE_TALE_TAUX_TVA;
                        vmEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_OUI;
                        vmEcheance.ECHE_TALE_ASSU_TVA_BOOL = true;
                        assuTVA = true;
                    }
                    else
                    {
                        vmEcheance.TTVA_CODE = null;
                        vmEcheance.ECHE_TALE_TAUX_TVA = 0;
                        vmEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_NON;
                        vmEcheance.ECHE_TALE_ASSU_TVA_BOOL = false;
                        assuTVA = false;
                    }
                    vmEcheance = setFareStat(vmEcheance, assuTVA);
                    return vmEcheance;
                }

                //Recup si talent ou ayant droit a l'option TVA et son cumul de l'annee en cours _
                //et de l'annee precedente
                if (idAyantDroit == null)
                {
                    strSQLQuery = " SELECT B.TVAT_MONT AS TVA_MONT,B.TVAT_ANNE AS TVA_ANNE, ";
                    strSQLQuery += " B.TVAT_DATE AS TVA_DATE, B.SOCI_CODE ";
                    strSQLQuery += " FROM TALENT as A ";
                    strSQLQuery += " LEFT JOIN (SELECT TVAT_MONT,TALE_ID,TVAT_ANNE,TVAT_DATE,SOCI_CODE ";
                    strSQLQuery += " FROM TVA_TALENT_COMPTEUR ";
                    strSQLQuery += $" WHERE TVA_TALENT_COMPTEUR.TVAT_ANNE = {annee_en_cours} ";
                    strSQLQuery += $" OR TVA_TALENT_COMPTEUR.TVAT_ANNE = {annee_precedente} ) as B ";
                    strSQLQuery += " ON B.TALE_ID=A.TALE_ID AND B.SOCI_CODE=A.SOCI_CODE ";
                    strSQLQuery += $" Where A.TALE_ID = {vmEcheance.TALE_ID} ";
                    strSQLQuery += $" AND A.SOCI_CODE='{SocieteCode}' ";
                    strSQLQuery += " ORDER BY B.TVAT_ANNE ";
                }
                else
                {
                    strSQLQuery = " SELECT B.TVAA_MONT AS TVA_MONT, B.TVAA_ANNE AS TVA_ANNE,";
                    strSQLQuery += " B.TVAA_DATE AS TVA_DATE, B.SOCI_CODE ";
                    strSQLQuery += " FROM AYANT_DROIT as A ";
                    strSQLQuery += " LEFT JOIN (select TVAA_MONT,AYAN_ID,TVAA_ANNE,TVAA_DATE,";
                    strSQLQuery += " SOCI_CODE from TVA_AD_COMPTEUR";
                    strSQLQuery += $" WHERE TVA_AD_COMPTEUR.TVAA_ANNE = {annee_en_cours} ";
                    strSQLQuery += $" OR  TVA_AD_COMPTEUR.TVAA_ANNE = {annee_precedente} ) as B ";
                    strSQLQuery += " ON B.AYAN_ID=A.AYAN_ID AND B.SOCI_CODE=A.SOCI_CODE ";
                    strSQLQuery += $" WHERE A.AYAN_ID = {idAyantDroit } ";
                    strSQLQuery += $" AND A.SOCI_CODE='{SocieteCode}'";
                    strSQLQuery += " ORDER BY B.TVAA_ANNE ";
                }

                // Récupérer le plafond TVA
                ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
                decimal tvaPlafondAnneeEnCours = serviceCommun.TvaPlafondAnneeEnCours();
                decimal tvaPlafondAnneePrecedente = serviceCommun.TvaPlafondAnneePrecedente();

                List<VMTypeRemuTva> listVMTvaCompteur = _context.Database.SqlQuery<VMTypeRemuTva>(strSQLQuery).ToList();

                VMTypeRemuTva tvaCompteurAnneeEnCours = listVMTvaCompteur.FirstOrDefault(t => t.TVA_ANNE == annee_en_cours);
                VMTypeRemuTva tvaCompteurAnneePrec = listVMTvaCompteur.FirstOrDefault(t => t.TVA_ANNE == annee_precedente);

                if (tvaCompteurAnneePrec != null
                    && tvaCompteurAnneePrec.TVA_MONT.GetDecimalValue() > tvaPlafondAnneePrecedente)
                {
                    vmEcheance.TTVA_CODE = typeRemuTva.TTVA_CODE;
                    vmEcheance.ECHE_TALE_TAUX_TVA = typeRemuTva.ECHE_TALE_TAUX_TVA;
                    vmEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_OUI;
                    vmEcheance.ECHE_TALE_ASSU_TVA_BOOL = true;
                    assuTVA = true;
                }
                else if (tvaCompteurAnneeEnCours != null
                    && tvaCompteurAnneeEnCours.TVA_MONT.GetDecimalValue() > tvaPlafondAnneeEnCours)
                {
                    vmEcheance.TTVA_CODE = typeRemuTva.TTVA_CODE;
                    vmEcheance.ECHE_TALE_TAUX_TVA = typeRemuTva.ECHE_TALE_TAUX_TVA;
                    vmEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_OUI;
                    vmEcheance.ECHE_TALE_ASSU_TVA_BOOL = true;
                    assuTVA = true;
                }
                else
                {
                    vmEcheance.TTVA_CODE = null;
                    vmEcheance.ECHE_TALE_TAUX_TVA = 0;
                    vmEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_NON;
                    vmEcheance.ECHE_TALE_ASSU_TVA_BOOL = false;
                    assuTVA = false;
                }


                vmEcheance = setFareStat(vmEcheance, assuTVA);

                if (vmEcheance.LOCA_FISC_CODE != "FRA" && vmEcheance.LOCA_FISC_CODE != "FR")
                {
                    vmEcheance.TTVA_CODE = null;
                    vmEcheance.ECHE_TALE_TAUX_TVA = 0;
                    vmEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_NON;
                    vmEcheance.ECHE_TALE_ASSU_TVA_BOOL = false;
                    assuTVA = false;
                }

                return vmEcheance;
            }



        }


        private VMEcheance setFareStat(VMEcheance vmEcheance, bool assujetti)
        {

            // Mail pascalke 27/09/2018
            // fare stat doit être AE (au lieu de FAC)
            switch (vmEcheance.TYPE_REMU_CODE)
            {
                case CST_Remunerations.STI_SALAIRE:
                case CST_Remunerations.STI_INDEMNITE:
                case CST_Remunerations.STI_PRODUIT_FINANCIER:
                    vmEcheance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_APPEL_ECHEANCE;
                    break;
                case CST_Remunerations.STI_DROIT_AUTEUR:
                    vmEcheance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_APPEL_ECHEANCE;
                    break;
                case CST_Remunerations.STI_REDEVANCE:
                case CST_Remunerations.STI_REDEVANCE_DISQUE:
                case CST_Remunerations.STI_REDEVANCE_MANNEQUIN:
                    if (assujetti == true)
                    {
                        vmEcheance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_FACTURE;
                    }
                    else
                    {
                        vmEcheance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_APPEL_ECHEANCE;
                    }
                    break;
            }
            return vmEcheance;
        }


        public VMEcheance CreateEcheance(decimal idAffaire)
        {
            ServiceAffaire serviceAffaire = new ServiceAffaire(CurrentUser);
            VMAffaire affaireItem = serviceAffaire.GetAffaire(idAffaire);
            VMEcheance vmEcheance = new VMEcheance
            {
                ECHE_ID = 0,

                AFFA_ID = affaireItem.AFFA_ID,
                AFFA_LIBE = affaireItem.AFFA_LIBE,

                OEUV_ID = affaireItem.OEUV_ID,

                TALE_ID = affaireItem.TALE_ID,
                TALENT_FULL_NAME = affaireItem.AFFA_TALE_NOM,

                CONT_ID = affaireItem.AFFA_CONT_COUR_ID,
                CONTRACTANT_NOM = affaireItem.AFFA_CONT_COUR_NOM,

                ECHE_ANNU = "N",

                // Alimenté seulement si il y a un subrogé ou si on décide d’utiliser un tiers payeur
                // (trace et warning de confirmation de l’action). Facultatif. 
                ECHE_TIER_PAYR = affaireItem.AFFA_CONT_SUBR_ID,
                PAYEUR_NOM = affaireItem.AFFA_CONT_SUBR_NOM,

                ECHE_AGIN_COD1 = affaireItem.AFFA_AGIN_COUR_COD1,
                ECHE_AGIN_COD2 = affaireItem.AFFA_AGIN_COUR_COD2,
                ECHE_AGIN_COD3 = affaireItem.AFFA_AGIN_COUR_COD3,
                ECHE_AGEX_CODE = affaireItem.AFFA_AGEX_COUR_CODE,
                COMP_CODE = affaireItem.COMP_CODE,

                ECHE_MONT = 0,
                ECHE_COMM_MONT = 0,
                ECHE_TALE_MONT = 0,

                ECHE_DATE_STAT = "C",
                ECHE_MONT_STAT = "C",

                ECHE_TALE_RELA = CST_Echeances.STI_RELANCABLE,
                ECHE_COMM_RELA = CST_Echeances.STI_RELANCABLE,


                ECHE_MODE_COMM = affaireItem.AFFA_COMM_MODE,
                ECHE_SPLIT_TAUX = affaireItem.AFFA_COMM_TAUX,

                ECHE_ETAT = "O",
                /*
                ECHE_FACO_MONN  = "",
                ECHE_FACO_COMM = "",
                ECHE_FACO_MODE_REGL ''
                ECHE_FACO_MODE_COMP 'ENGT'
                ECHE_COMM_CUMUL    null ??   > -0  sold 1.85 mnt 1.85
                ECHE_TALE_CUMUL    null ??   > -0  sold 0
                 */
                ECHE_TALE_CUMU = 0,
                ECHE_TALE_SOLD = 0,
                ECHE_TALE_TAUX_TVA = 0,

                ECHE_COMM_CUMU = 0,
                ECHE_COMM_MONT_TVA = 0,
                ECHE_COMM_SOLD = 0,
                ECHE_COMM_TAUX_TVA = 0,
                ECHE_COMM_TTC = 0,

                SOCI_CODE = SocieteCode,
                ECHE_DATE_CREA = DateTime.Now,
                ECHE_DATE_MODI = DateTime.Now,
                ECHE_OPER_CODE = CurrentUser.UserLogin,

                // extend METI_CODE
                METI_CODE = affaireItem.METI_CODE

            };

            //  Call FeuilleAppelante.cEcheance.RecupTvaContractant(CodeSociete, IdContractant, TauxTVA, CodeTVA, LocaFisc)
            // serviceContractant.GetTvaContractant(idContractant)
            // ENtrées  : CodeSociete, IdContractant
            // Sortie : TauxTVA, CodeTVA, LocaFisc
            // cboCodeTVA.BoundText = CodeTVA
            // TxtTauxTVAComm = TauxTVA
            // vm.TVA_CODE = ...
            //vm.LOCA_FISC_CODE= ...
            ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
            VMTVA contractantItem = serviceContractant.GetTvaContractant(vmEcheance.CONT_ID);
            vmEcheance.LOCA_FISC_CODE = contractantItem.LOCA_FISC_CODE;
            vmEcheance.TVA_CODE = contractantItem.TVA_CODE;
            vmEcheance.ECHE_COMM_TAUX_TVA = contractantItem.TVA_TAUX;


            vmEcheance.ECHE_COMM_MONT_TVA = 0;
            vmEcheance.ECHE_COMM_TTC = 0;

            vmEcheance = SetInfoTvaTalent(vmEcheance);

            /*
    Call FeuilleAppelante.cEcheance.TalentDescription(FeuilleAppelante.IdTalent, , , , Nom, DCD, , ResiFrance)


    If DCD = STI_OUI Then
        If tEcheance.TiersPaye <> "" Then
            If cAyanDroit.AyantDroitIsResiFrance(tEcheance.TiersPaye) Then
                ResiFrance = "O"
            End If
        End If

        bTalentDCD = True
    Else
        bTalentDCD = False
    End If
    ResiFra = ResiFrance

    If ResiFra = STI_NON Then
        'NBA fiche 1785 le 17/02/2014
        cboCodeTVATalent = ""
        'txtCodeTvaTalent = ""
        txtTauxTVATalent = ""
        chkOptTVA = 0
    End If

    If FeuilleAppelante.FeuilleAppelante.Name <> "frmAffaire" Then
        cmdAffaire.Visible = True
        cmdOeuvre.Visible = True
    Else
        cmdAffaire.Visible = False
        cmdOeuvre.Visible = False
    End If

             */

            return vmEcheance;
            /*
    Public Sub ChargeControles(Identecheance As String, frm As Form)
    Dim l As Long
    Dim ModeComm As String
    Dim TauxComm As String
    Dim IdSubroge As String
    Dim CodeTVA  As String
    Dim TauxTVA  As String
    Dim LocaFisc As String
    Dim Nom As String
    Dim DCD As String
    Dim ResiFrance As String
    'NBA fiche 1807 initialisation a false la variable bTalentDCD
    bTalentDCD = False

    Screen.MousePointer = vbHourglass

    On Error GoTo Gestion_err

    ' remplit les DataCombos
    ChargeCbo cboTypeRemu, cService.ServTypeRemu(Feuille.Metier), "TYPE_REMU_CODE", "TYPE_REMU_LIBE"
    ChargeCbo cboAgentExt, cService.ServAgentExterne(CodeSociete), "AGEN_CODE", "AGEN_LIBE"
    ChargeCbo cboAgentInt1, cService.ServAgentInterne(CodeSociete), "AGEN_CODE", "AGEN_LIBE"
    ChargeCbo cboAgentInt2, cService.ServAgentInterne(CodeSociete), "AGEN_CODE", "AGEN_LIBE"
    ChargeCbo cboAgentInt3, cService.ServAgentInterne(CodeSociete), "AGEN_CODE", "AGEN_LIBE"
    tEcheance = frm.cEcheance.UneEcheance(Identecheance)

    CboRelanceComm.Clear
    CboRelanceComm.AddItem ""
    CboRelanceComm.AddItem STI_RELANCABLE_LIB
    CboRelanceComm.AddItem STI_NON_RELANCABLE_LIB
    CboRelanceComm.AddItem STI_DOUTEUX_LIB
    CboRelanceComm.AddItem STI_ABANDON_LIB
    CboRelanceComm.AddItem STI_LITIGE_LIB
    CboRelanceComm.ListIndex = 1

    cboRelanceTal.Clear
    cboRelanceTal.AddItem ""
    cboRelanceTal.AddItem STI_RELANCABLE_LIB
    cboRelanceTal.AddItem STI_NON_RELANCABLE_LIB
    cboRelanceTal.AddItem STI_DOUTEUX_LIB
    cboRelanceTal.AddItem STI_ABANDON_LIB
    cboRelanceTal.AddItem STI_LITIGE_LIB
    cboRelanceTal.ListIndex = 1

    If Not IsNull(tEcheance.EcheRemuCodeTVA) Then

        CodeTVA = tEcheance.EcheRemuCodeTVA
    End If
    If IdContractant <> "" Then
        Call FeuilleAppelante.cEcheance.RecupTvaContractant(CodeSociete, IdContractant, TauxTVA, CodeTVA, LocaFisc)
    End If
    If Action = tacCreation Then



        'txtLibelleTiersPayeur = FeuilleAppelante.cecheance.ContractantNom(FeuilleAppelante.IdContractant)


        cboCodeTVA.BoundText = CodeTVA
        TxtTauxTVAComm = TauxTVA

        txtLocaFisc = LocaFisc
        txtMontTvaComm = CDbl(txtMontComm) * CDbl(TesterChaineVide(TxtTauxTVAComm, "0")) / 100
        txtMontCommTTC = CDbl(txtMontTvaComm) + CDbl(txtMontComm)

        Call frm.cEcheance.RecupInfoAffaire(frmEcheances.IdAffaire, ModeComm, TauxComm, IdSubroge)

        szSubroge = IdSubroge

        If ModeComm = "" Then
            cboModeComm.ListIndex = -1
        Else
            Select Case ModeComm
                Case STI_MODE_COMM_INCLUSE
                    cboModeComm.Text = STI_MODE_COMM_INCLUSE_LIB
                Case STI_MODE_COMM_PLUS
                    cboModeComm.Text = STI_MODE_COMM_PLUS_LIB
                Case STI_MODE_COMM_SANS
                    cboModeComm.Text = STI_MODE_COMM_SANS_LIB
            End Select
        End If
        txtTauxComm.Text = TauxComm
        cboCompt.BoundText = frm.Comptable
        cboAgentInt1.BoundText = frm.Agen1
        cboAgentInt2.BoundText = frm.Agen2
        cboAgentInt3.BoundText = frm.Agen3
        cboAgentExt.BoundText = frm.AgenExt

        'txtTiersPaye = frm.IdTalent
        'Call txtTiersPaye_LostFocus
        txtTiersPayeur.Text = szSubroge
        'Call txtTiersPayeur_LostFocus
        'cboCompt.BoundText = frm.Comptable
    End If

    Call FeuilleAppelante.cEcheance.TalentDescription(FeuilleAppelante.IdTalent, , , , Nom, DCD, , ResiFrance)


    If DCD = STI_OUI Then
        If tEcheance.TiersPaye <> "" Then
            If cAyanDroit.AyantDroitIsResiFrance(tEcheance.TiersPaye) Then
                ResiFrance = "O"
            End If
        End If

        bTalentDCD = True
    Else
        bTalentDCD = False
    End If
    ResiFra = ResiFrance

    If ResiFra = STI_NON Then
        'NBA fiche 1785 le 17/02/2014
        cboCodeTVATalent = ""
        'txtCodeTvaTalent = ""
        txtTauxTVATalent = ""
        chkOptTVA = 0
    End If
    If FeuilleAppelante.FeuilleAppelante.Name <> "frmAffaire" Then
        cmdAffaire.Visible = True
        cmdOeuvre.Visible = True
    Else
        cmdAffaire.Visible = False
        cmdOeuvre.Visible = False
    End If

    sstEcheance.Tab = 0
    Screen.MousePointer = vbDefault
    Gestion_fin:
    On Error GoTo 0
    Err.Clear
    Screen.MousePointer = vbDefault
    Exit Sub
    Gestion_err:
    Select Case Err.Number
        Case 0
            '
        Case Else
            MessageStatus Err.Number & ":" & Err.Description, Err.Source, vbBlack
    End Select
    Resume Gestion_fin
    End Sub
             */
        }

        public List<VMSelectItem> ListRelance()
        {
            List<VMSelectItem> listItem = new List<VMSelectItem>();
            listItem.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_RELANCABLE, ItemLabel = CST_Echeances.STI_RELANCABLE_LIB });
            listItem.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_NON_RELANCABLE, ItemLabel = CST_Echeances.STI_NON_RELANCABLE_LIB });
            listItem.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_DOUTEUX, ItemLabel = CST_Echeances.STI_DOUTEUX_LIB });
            listItem.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ABANDON, ItemLabel = CST_Echeances.STI_ABANDON_LIB });
            listItem.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_LITIGE, ItemLabel = CST_Echeances.STI_LITIGE_LIB });
            return listItem;
        }


        public bool EcheanceExiste(decimal idAffaire)
        {
            /*
                      Public Function EcheanceExiste(Optional Code As String = "0") As Boolean
                Dim strSQL As String
                Dim recCode As ADODB.Recordset
                On Error GoTo Gestion_Err
                Set recCode = New ADODB.Recordset
                strSQL = "SELECT AFFA_ID FROM ECHEANCE WHERE AFFA_ID='" & Code & "' AND SOCI_CODE='" & gCodeSociete & "' "
                recCode.Open strSQL, cn, adOpenStatic, adLockReadOnly, adCmdText
                If recCode.RecordCount > 0 Then EcheanceExiste = True Else EcheanceExiste = False
             */

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Echeance.Any(e => e.AFFA_ID == idAffaire && e.SOCI_CODE == SocieteCode);
            }
        }

        public bool EcheanceRelancableExiste(decimal idAffaire)
        {
            /*
            Public Function EcheanceRelancableExiste(Optional Code As String = "0") As Boolean
                Dim strSQL As String
                Dim recCode As ADODB.Recordset

                On Error GoTo Gestion_Err

                Set recCode = New ADODB.Recordset
                strSQL = "SELECT AFFA_ID FROM ECHEANCE WHERE AFFA_ID='" & Code & "' AND SOCI_CODE='" & gCodeSociete & "' ");
                            "AND ( ECHE_COMM_RELA = 'R' OR ECHE_TALE_RELA = 'R' )"


                recCode.Open strSQL, cn, adOpenStatic, adLockReadOnly, adCmdText
                If recCode.RecordCount > 0 Then EcheanceRelancableExiste = True Else EcheanceRelancableExiste = False

             */

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Echeance.Any(e => e.AFFA_ID == idAffaire && e.SOCI_CODE == SocieteCode
                && (e.ECHE_COMM_RELA == "R" || e.ECHE_TALE_RELA == "R"));
            }
        }


        public bool EcheanceRelancableNonSoldeExiste(decimal idAffaire)
        {
            /*
                Public Function EcheanceRelancableNonSoldeExiste(Optional Code As String = "0") As Boolean
                Dim strSQL As String
                Dim recCode As ADODB.Recordset
                On Error GoTo Gestion_Err
                Set recCode = New ADODB.Recordset
                strSQL = "SELECT AFFA_ID FROM ECHEANCE WHERE AFFA_ID='" & Code & "' AND SOCI_CODE='" & gCodeSociete & "' ");
                            "AND ( (ECHE_COMM_RELA = 'R' AND  ECHE_COMM_SOLD > 0)   OR (ECHE_TALE_RELA = 'R' AND ECHE_TALE_SOLD > 0))"
                recCode.Open strSQL, cn, adOpenStatic, adLockReadOnly, adCmdText
                If recCode.RecordCount > 0 Then EcheanceRelancableNonSoldeExiste = True Else EcheanceRelancableNonSoldeExiste = False
             */

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Echeance.Any(e => e.AFFA_ID == idAffaire && e.SOCI_CODE == SocieteCode
                && ((e.ECHE_COMM_RELA == "R" && e.ECHE_COMM_SOLD > 0) || (e.ECHE_TALE_RELA == "R" && e.ECHE_TALE_SOLD > 0)));
            }
        }




        public void ModifContractantEcheanceNonFact(EFDbContext _context, decimal IdAffaire, decimal? IdContactant)
        {
            string ChaineSQL = $"UPDATE ECHEANCE SET CONT_ID = {IdContactant}";
            ChaineSQL += $" WHERE AFFA_ID = {IdAffaire} ";
            ChaineSQL += $" AND SOCI_CODE = '{SocieteCode}' ";
            ChaineSQL += $" AND   (    ";
            ChaineSQL += $" ECHE_FACO_STAT IS NULL OR ECHE_FACO_STAT = '{CST_Factures.STI_AVOIR}' ";
            ChaineSQL += $"    )    ";
            ChaineSQL += $" AND   (    ";
            ChaineSQL += $" ECHE_FARE_STAT IS NULL OR ECHE_FARE_STAT = '{CST_Factures.STI_AVOIR}' ";
            ChaineSQL += $" OR ECHE_FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}' ";
            ChaineSQL += $"    )    ";
            _context.Database.ExecuteSqlCommand(ChaineSQL);
        }

        public VMModelStateError ControleSaisie(VMEcheance item)
        {
            VMModelStateError modelStateError = new VMModelStateError();

            using (EFDbContext _context = new EFDbContext())
            {

                if ((item.ECHE_DATE_INIT != item.ECHE_DATE) ||
                    item.ECHE_ID == 0)
                {
                    //a voir avec SST
                    //CDate(STIFormatDate("01" & tSociete.ExPrecDebut))
                    DateTime precDate = CurrentUser.SocieteExerciePrecedentDebut.GetValueOrDefault();
                    DateTime enCoursDate = CurrentUser.SocieteExercieCourantDebut.GetValueOrDefault();

                    DateTime ExPrecDebut = new DateTime(precDate.Year, precDate.Month, 1);
                    DateTime ExEnCoursDebut = new DateTime(enCoursDate.Year, enCoursDate.Month, 1);
                    if ((item.ECHE_DATE < ExPrecDebut) ||
                        (item.ECHE_DATE < ExEnCoursDebut) &&
                        CurrentUser.SocieteExerciePrecedentClos)
                    {
                        modelStateError.FieldName = "Date d'échéance";
                        modelStateError.FieldError = "La date d'échéance doit être incluse dans un exercice ouvert";
                        return modelStateError;
                    }
                    else
                    {
                        if (CurrentUser.DroitDomaines.Contains(CST_Droits.STI_DROIT_SAISIE_ECHEANCE_PLUS_1AN) == false)
                        {
                            DateTime nextYear = DateTime.Now.AddYears(1);
                            if (item.ECHE_DATE >= nextYear)
                            {
                                modelStateError.FieldName = "Date d'échéance";
                                modelStateError.FieldError = $"La date d'échéance doit être inférieure au {nextYear}";
                                return modelStateError;
                            }
                        }
                    }
                }
                //Test Saisie du tiers payé
                ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
                VMTalent talentItem = serviceTalent.GetTalent(item.TALE_ID.GetDecimalValue());
                if (talentItem.TALE_DCD == "O" && item.ECHE_TIER_PAYE == null)
                {
                    modelStateError.FieldName = "Tiers payé";
                    modelStateError.FieldError = "Le talent est décédé, veuillez saisir un ayant droit";
                    return modelStateError;
                }

                if (item.ECHE_TIER_PAYE != null)
                {
                    ServiceAyantDroit serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
                    VMAyant_droit ayantDroit = serviceAyantDroit.GetAyantDroit(item.ECHE_TIER_PAYE);
                    if (ayantDroit.AYAN_SUPP_BOOL && ayantDroit.AYAN_SUPP_EFFE < DateTime.Now)
                    {
                        modelStateError.FieldName = "Tiers payé";
                        modelStateError.FieldError = $"Impossible de choisir cet ayant droit car il a été supprimé depuis le {ayantDroit.AYAN_SUPP_EFFE}";
                        return modelStateError;
                    }
                }

                if ((item.ECHE_COMM_RELA != CST_Echeances.STI_ABANDON) ||
                    (item.ECHE_TALE_RELA != CST_Echeances.STI_ABANDON))
                {
                    if (item.ECHE_COMM_MONT == null && item.ECHE_TALE_MONT == null)
                    {
                        modelStateError.FieldName = "Montant obligatoire";
                        modelStateError.FieldError = "Un montant doit être saisi";
                        return modelStateError;
                    }
                }
            }

            return modelStateError;

        }


        public List<VMDataRule> ControleSaisieAvecForcage(VMEcheance item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();

            using (EFDbContext _context = new EFDbContext())
            {
                VMItemDeleted itemDeleted = null;

                switch (item.ECHE_MODE_COMM)
                {
                    case CST_Affaires.STI_MODE_COMM_PLUS:
                        decimal montantCommissionCalculee = item.ECHE_SPLIT_TAUX.GetDecimalValue()
                            * item.ECHE_TALE_MONT.GetDecimalValue() / 100;
                        if (montantCommissionCalculee.GetAmount(1) != item.ECHE_COMM_MONT.GetAmount(1))
                        {
                            modelStateErrorList.Add(new VMDataRule("Le montant de commissionnement ne correspond pas à la régle de commissionnement fixée."));
                        }
                        break;
                    case CST_Affaires.STI_MODE_COMM_INCLUSE:
                        decimal montantCommInc = item.ECHE_SPLIT_TAUX.GetDecimalValue()
                            * item.ECHE_TALE_MONT.GetDecimalValue() / (100 - item.ECHE_SPLIT_TAUX.GetDecimalValue());
                        if (montantCommInc.GetAmount(1) != item.ECHE_COMM_MONT.GetAmount(1))
                        {
                            modelStateErrorList.Add(new VMDataRule("Le montant de commissionnement ne correspond pas à la régle de commissionnement fixée."));
                        }
                        break;
                    case CST_Affaires.STI_MODE_COMM_SANS:
                        decimal montantCommSans = 0;
                        if (montantCommSans.GetAmount(1) != item.ECHE_COMM_MONT.GetAmount(1))
                        {
                            modelStateErrorList.Add(new VMDataRule("Le montant de commissionnement ne correspond pas à la régle de commissionnement fixée."));
                        }
                        break;
                }

                if (item.ECHE_DATE < DateTime.Today)
                {
                    modelStateErrorList.Add(new VMDataRule("Date d'échéance inférieure à la date du jour.\nConfirmez vous cette date ?"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContact_compta>(item.COMP_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le comptable sélectionné est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMTVA_Talent>(item.TTVA_CODE?.ToString());
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le code tva talent est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContractant>(item.ECHE_TIER_PAYR?.ToString());
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le contractant courant est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                Affaire affaire = _context.Affaire.FirstOrDefault(a => a.AFFA_ID == item.AFFA_ID && a.SOCI_CODE == SocieteCode);
                if (item.ECHE_TIER_PAYR != affaire.AFFA_CONT_COUR_ID
                        && item.ECHE_TIER_PAYR != affaire.AFFA_CONT_SUBR_ID)
                {
                    modelStateErrorList.Add(new VMDataRule("Le tiers payeur saisie est différent de celui de l'affaire et de son subrogé."));
                }

                return modelStateErrorList;
            }
        }

        public decimal GetNewRank(EFDbContext _context, decimal idAffaire)
        {
            VMEcheance lastItem = RecupDernierEcheAffaire(_context, idAffaire);
            if (lastItem == null)
            {
                return 1;
            }
            else
            {
                decimal? newRang = lastItem.ECHE_RANG + 1;
                return newRang.Value;
            }
        }

        public VMEcheance RecupDernierEcheAffaire(EFDbContext _context, decimal idAffaire)
        {
            VMEcheance viewModel = null;
            decimal? dernierRang = null;
            //using (EFDbContext _context = new EFDbContext())
            //{
            //18/09/2018
            //http://nbconseil-helpdesk.com/cockpit/tickets/edit/631
            List<Echeance> modelList = _context.Echeance.Where(c => (c.AFFA_ID == idAffaire && c.SOCI_CODE == SocieteCode)).ToList();
            if (modelList != null && modelList.Any())
            {
                dernierRang = modelList.Max(c => c.ECHE_RANG);
                Echeance itemEche = modelList.FirstOrDefault(d => d.ECHE_RANG == dernierRang);
                viewModel = _mappingContext.GetViewModel<Echeance, VMEcheance>(itemEche);
            }
            //}
            return viewModel;
        }

        public decimal TalentTotalDroitAuteurBrut(decimal talentId, decimal? ayantId, int year)
        {

            try
            {
                DateTime start = new DateTime(year, 1, 1);
                DateTime end = new DateTime(year, 12, 31);
                decimal total = GetRecapRevenu("9", CST_Common.STI_BRUT, CST_Remunerations.STI_DROIT_AUTEUR, start, end, talentId, ayantId.GetIntValue());
                return total;
            }
            catch
            {
                return 0;
            }
        }
        /// <summary>
        /// Récupère les infos facture de l'échéance de la base 
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        private VMEcheance SetInfoFacture(VMEcheance viewModel)
        {
            VMEcheance echeanceViewModel = GetEcheanceById(viewModel.ECHE_ID);

            viewModel.ECHE_FACO_RANG = echeanceViewModel.ECHE_FACO_RANG;
            viewModel.ECHE_FACO_MODE_COMP = echeanceViewModel.ECHE_FACO_MODE_COMP;
            viewModel.ECHE_FACO_TYPE = echeanceViewModel.ECHE_FACO_TYPE;
            viewModel.ECHE_FACO_DATE = echeanceViewModel.ECHE_FACO_DATE;
            viewModel.ECHE_FACO_NUME = echeanceViewModel.ECHE_FACO_NUME;
            viewModel.ECHE_FACO_COMP = echeanceViewModel.ECHE_FACO_COMP;
            viewModel.ECHE_FACO_LIBE = echeanceViewModel.ECHE_FACO_LIBE;
            viewModel.ECHE_FACO_MODE_REGL = echeanceViewModel.ECHE_FACO_MODE_REGL;
            viewModel.ECHE_FACO_DATE_REGL = echeanceViewModel.ECHE_FACO_DATE_REGL;
            viewModel.ECHE_FACO_DATE_EXIG = echeanceViewModel.ECHE_FACO_DATE_EXIG;
            viewModel.ECHE_FACO_DATE_EDIT = echeanceViewModel.ECHE_FACO_DATE_EDIT;
            viewModel.ECHE_FACO_DATE_COMP = echeanceViewModel.ECHE_FACO_DATE_COMP;
            viewModel.ECHE_FACO_DATE_RAPP = echeanceViewModel.ECHE_FACO_DATE_RAPP;
            viewModel.ECHE_FACO_NOMB_RAPP = echeanceViewModel.ECHE_FACO_NOMB_RAPP;
            viewModel.ECHE_FACO_STAT = echeanceViewModel.ECHE_FACO_STAT;
            viewModel.ECHE_FACO_COMM = echeanceViewModel.ECHE_FACO_COMM;
            viewModel.ECHE_FACO_MONN = echeanceViewModel.ECHE_FACO_MONN;
            viewModel.ECHE_FACO_REF = echeanceViewModel.ECHE_FACO_REF;
            viewModel.ECHE_FACO_COMP_CODE = echeanceViewModel.ECHE_FACO_COMP_CODE;
            viewModel.ECHE_FACO_NUME_PIEC = echeanceViewModel.ECHE_FACO_NUME_PIEC;
            viewModel.ECHE_FACO_JNAL = echeanceViewModel.ECHE_FACO_JNAL;
            viewModel.ECHE_FACO_COMP_VENT = echeanceViewModel.ECHE_FACO_COMP_VENT;
            viewModel.ECHE_FACO_COMP_TVA_COLL = echeanceViewModel.ECHE_FACO_COMP_TVA_COLL;
            viewModel.ECHE_FACO_COMP_TVA_PAYE = echeanceViewModel.ECHE_FACO_COMP_TVA_PAYE;
            viewModel.ECHE_FACO_TIER_PAYR = echeanceViewModel.ECHE_FACO_TIER_PAYR;
            viewModel.ECHE_FARE_STAT = echeanceViewModel.ECHE_FARE_STAT;
            viewModel.ECHE_FARE_MONT_BRUT_HT = echeanceViewModel.ECHE_FARE_MONT_BRUT_HT;
            viewModel.ECHE_FARE_DATE_EDIT = echeanceViewModel.ECHE_FARE_DATE_EDIT;
            viewModel.ECHE_FARE_DATE_EXIG = echeanceViewModel.ECHE_FARE_DATE_EXIG;
            viewModel.ECHE_FARE_MODE_REGL = echeanceViewModel.ECHE_FARE_MODE_REGL;
            viewModel.ECHE_FARE_CSG_DEDU = echeanceViewModel.ECHE_FARE_CSG_DEDU;
            viewModel.ECHE_FARE_CSG_NON_DEDU = echeanceViewModel.ECHE_FARE_CSG_NON_DEDU;
            viewModel.ECHE_FARE_RDS_NON_DEDU = echeanceViewModel.ECHE_FARE_RDS_NON_DEDU;
            viewModel.ECHE_FARE_RETE_SOUR = echeanceViewModel.ECHE_FARE_RETE_SOUR;
            viewModel.ECHE_FARE_PLLT_SOCI_CONT_ADDI = echeanceViewModel.ECHE_FARE_PLLT_SOCI_CONT_ADDI;
            viewModel.ECHE_FARE_COTI_MALA_MAJO = echeanceViewModel.ECHE_FARE_COTI_MALA_MAJO;
            viewModel.ECHE_FARE_NUME = echeanceViewModel.ECHE_FARE_NUME;
            viewModel.ECHE_FARE_LOCA_FISC = echeanceViewModel.ECHE_FARE_LOCA_FISC;
            viewModel.ECHE_FARE_RANG = echeanceViewModel.ECHE_FARE_RANG;
            viewModel.ECHE_FARE_REFE = echeanceViewModel.ECHE_FARE_REFE;

            return viewModel;
        }

        public VMEcheance SaveEcheance(VMEcheance viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Recaulcul TVA Talent
                        viewModel = SetInfoTvaTalent(viewModel);

                        // Set Char(1) Boolean Fields
                        viewModel.ECHE_TALE_ASSU_TVA = viewModel.ECHE_TALE_ASSU_TVA_BOOL.ToStrBool();

                        // SST : en création d'échéance
                        // ce test n'est pas nécessaire à GDM web
                        // mais pour que dans ancienne GDM pas de plantage
                        // => Depuis GDM web toujours mettre certain
                        if (viewModel.ECHE_ID == 0)
                        {
                            viewModel.ECHE_DATE_STAT = "C";
                            viewModel.ECHE_MONT_STAT = "C";
                        }
                        else
                        {
                            viewModel.ECHE_DATE_STAT = viewModel.ECHE_DATE_STAT_CERT.ToStrBool("C", "I");
                            viewModel.ECHE_MONT_STAT = viewModel.ECHE_MONT_STAT_CERT.ToStrBool("C", "I");
                        }

                        if (viewModel.ECHE_MODE_COMM == CST_Affaires.STI_MODE_COMM_SANS)
                        {
                            viewModel.ECHE_SPLIT_TAUX = 0;
                        }




                        // SST 10/04/2018
                        // pour ne pas mettre null dans ces décimaus
                        // car ouverture buguée dans vb6
                        viewModel.ECHE_TALE_TAUX_TVA = viewModel.ECHE_TALE_TAUX_TVA.GetDecimalValue();
                        // 0 au lueu de null dans les info eche
                        viewModel.TVA_CODE = viewModel.TVA_CODE.GetDecimalValue();
                        // 0 au lueu de null dans les info facture talent
                        viewModel.ECHE_TALE_TAUX_TVA = viewModel.ECHE_TALE_TAUX_TVA.GetDecimalValue();
                        viewModel.LOCA_FISC_CODE = viewModel.LOCA_FISC_CODE.GetStringValue();
                        viewModel.TVA_CODE = viewModel.TVA_CODE.GetDecimalValue();
                        viewModel.ECHE_COMM_TAUX_TVA = viewModel.ECHE_COMM_TAUX_TVA.GetDecimalValue();
                        viewModel.ECHE_COMM_MONT = viewModel.ECHE_COMM_MONT.GetDecimalValue();
                        viewModel.ECHE_COMM_MONT_TVA = viewModel.ECHE_COMM_MONT_TVA.GetDecimalValue();
                        viewModel.ECHE_COMM_TTC = viewModel.ECHE_COMM_TTC.GetDecimalValue();


                        Echeance model = null;
                        if (viewModel.ECHE_ID == 0)
                        {
                            // Déterminer le nouveau rang
                            ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
                            //viewModel.ECHE_RANG = serviceCommun.GetNewEntityRank<VMEcheance>(_context, viewModel);
                            decimal newRank = GetNewRank(_context, viewModel.AFFA_ID);
                            viewModel.ECHE_RANG = newRank;


                            model = GetModelForInsert<VMEcheance, Echeance>(_context, viewModel);
                            model.ECHE_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            model = _context.Echeance.FirstOrDefault(item => item.ECHE_ID == viewModel.ECHE_ID);

                            // Récup info facture de la base
                            viewModel = SetInfoFacture(viewModel);

                            model = GetModelForUpdate<VMEcheance, Echeance>(_context, viewModel, model);
                        }
                        model.ECHE_DATE_MODI = DateTime.Now;
                        model.ECHE_OPER_CODE = CurrentUser.UserLogin;

                        // Save Incident
                        // TO AFA - Insérer une à une les incident
                        if (viewModel.DataRules != null)
                        {
                            ServiceIncident serviceIncident = new ServiceIncident(CurrentUser);
                            viewModel.DataRules.ForEach(r => { serviceIncident.AddIncident(r); });
                        }


                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();

                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de CPTR_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Echeance, VMEcheance>(model, viewModel);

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

        public VMEcheance MajEcheanceFromFactureTalent(VMFacture_Remuneration factureTalent)
        {
            #region codeVb6
            /*
             Public Function MAJEcheanceTalent(ByRef tFacture As FactureTalent, MonEche As STIgdm.STIEcheance, bBatch As Boolean) As Long

    On Error GoTo MAJEcheanceTalent_Err
    Dim szSQL As String

    'If bBatch = False Then
    '    rec1echeance.Requery
    'End If
    rec1echeance.MoveFirst
    rec1echeance.Find ("ECHE_ID=" & tFacture.IdEcheance)

    rec1echeance.Fields("ECHE_FARE_RANG") = TesterChaineVide(tFacture.Rang)
    rec1echeance.Fields("ECHE_FARE_STAT") = tFacture.Statut
    rec1echeance.Fields("ECHE_FARE_MODE_REGL") = tFacture.ModeReglement
    If tFacture.DateExigibilite = "" Then
        rec1echeance.Fields("ECHE_FARE_DATE_EXIG") = Null
    Else
        rec1echeance.Fields("ECHE_FARE_DATE_EXIG") = Left(tFacture.DateExigibilite, 2) & "/" & Mid(tFacture.DateExigibilite, 3, 2) & "/" & Right(tFacture.DateExigibilite, 4)
    End If
    rec1echeance.Fields("ECHE_FARE_NUME") = tFacture.Numero
    rec1echeance.Fields("ECHE_FARE_MONN") = tFacture.Monnaie
    rec1echeance.Fields("ECHE_FARE_COMM") = tFacture.Commentaire
    rec1echeance.Fields("ECHE_FARE_REFE") = tFacture.Reference
    If tFacture.DateImpression = "" Then
        rec1echeance.Fields("ECHE_FARE_DATE_EDIT") = Null
    Else
        If Len(tFacture.DateImpression) > 8 Then
            rec1echeance.Fields("ECHE_FARE_DATE_EDIT") = tFacture.DateImpression 'Left(tFacture.DateImpression, 2) & "/" & Mid(tFacture.DateImpression, 3, 2) & "/" & Mid(tFacture.DateImpression,7, 4)
        Else
            rec1echeance.Fields("ECHE_FARE_DATE_EDIT") = Left(tFacture.DateImpression, 2) & "/" & Mid(tFacture.DateImpression, 3, 2) & "/" & Right(tFacture.DateImpression, 4)
       End If
    End If
    rec1echeance.Fields("TTVA_CODE") = TesterChaineVide(tFacture.CodeTVA)
    rec1echeance.Fields("ECHE_TALE_ASSU_TVA") = tFacture.AssuTVA
    rec1echeance.Fields("ECHE_TALE_TAUX_TVA") = ConvertEnMontant(tFacture.TVA)
    If tFacture.Statut = STI_APPEL_ECHEANCE Or tFacture.Statut = STI_ANNULATION_APPEL_ECHEANCE Or tFacture.Statut = STI_DEMANDE_APPEL_ECHEANCE Or tFacture.Statut = STI_DEMANDE_ANNULATION_APPEL_ECHEANCE Then
        rec1echeance.Fields("ECHE_TALE_TYPE_FACT") = STI_APPEL_ECHEANCE
    Else
        rec1echeance.Fields("ECHE_TALE_TYPE_FACT") = STI_FACTURE
    End If


    'rec1echeance.Fields("ECHE_TIER_PAYR") = TesterChaineVide(tFacture.TiersPayeur)


    rec1echeance.Fields("ECHE_FARE_TIER_PAYR") = TesterChaineVide(tFacture.TiersPayeur)
    rec1echeance.Fields("ECHE_TIER_PAYE") = TesterChaineVide(tFacture.TiersPaye)
    rec1echeance.Fields("ECHE_FARE_COMP_CODE") = tFacture.Comptable
    rec1echeance.Fields("ECHE_FARE_MONT_TVA") = ConvertEnMontant(tFacture.MontantTVA)
    rec1echeance.Fields("ECHE_FARE_MONT_TTC") = ConvertEnMontant(tFacture.MontantTTC)
    If TesterNull(tFacture.DateRappel, "") = "" Then
        rec1echeance.Fields("ECHE_FARE_DATE_RAPP") = Null
    Else
        rec1echeance.Fields("ECHE_FARE_DATE_RAPP") = Left(tFacture.DateRappel, 2) & "/" & Mid(tFacture.DateRappel, 3, 2) & "/" & Right(tFacture.DateRappel, 4)
    End If
    rec1echeance.Fields("ECHE_FARE_NOMB_RAPP") = TesterChaineVide(tFacture.NombRapp)
    rec1echeance.Fields("ECHE_FARE_CSG_DEDU") = ConvertEnMontant(tFacture.CsgDeductible)
    rec1echeance.Fields("ECHE_FARE_CSG_NON_DEDU") = ConvertEnMontant(tFacture.CsgNonDeductible)
    rec1echeance.Fields("ECHE_FARE_RDS_NON_DEDU") = ConvertEnMontant(tFacture.RdsNonDeductible)
    rec1echeance.Fields("ECHE_FARE_RETE_SOUR") = ConvertEnMontant(tFacture.RetenueSource)
    rec1echeance.Fields("ECHE_FARE_COTI_MALA_MAJO") = ConvertEnMontant(tFacture.CotisationMaladieMajorée)
    rec1echeance.Fields("ECHE_FARE_PLLT_SOCI_CONT_ADDI") = ConvertEnMontant(tFacture.PlltSocialContribAddi)
    rec1echeance.Fields("ECHE_FARE_LOCA_FISC") = rec1echeance.Fields("LOCA_FISC_CODE")
    rec1echeance.Update


    If bBatch = False Then
        rec1echeance.Requery
        rec1echeance.MoveFirst
    End If
    MAJEcheanceTalent_Fin:
    On Error GoTo 0
    Err.Clear
    Exit Function
    MAJEcheanceTalent_Err:
    If rec1echeance.EditMode <> adEditNone Then rec1echeance.CancelUpdate
    Select Case Err.Number
        Case 0
            '
        Case sti_erreur To sti_erreur_max
            Err.Raise Err.Number, Err.Source, Err.Description
        Case sys_ErreurIntegriteRef
            RaiseError 1502, "STIService.MAJEcheanceTalent"
        Case sys_MAJconcurentielle
            'mise a jour concurrentielle : l'enregistrement courant a deja ete modifie, ou supprime
            RaiseError 1505, "STIFactures.ModifierFacture" & vbLf & Err.Number & vbLf & Err.Description
        Case Else
            RaiseError 9999, "STIService.MAJEcheanceTalent" & vbLf & Err.Description & vbLf & Err.Number & vbLf & Err.Description
    End Select
    Resume MAJEcheanceTalent_Fin
    Resume
    End Function 
             */
            #endregion

            // Récupérer l'échéance 
            VMEcheance echeanceViewModel = GetEcheanceById(factureTalent.ECHE_ID);
            echeanceViewModel.ECHE_FARE_RANG = factureTalent.FARE_RANG;
            echeanceViewModel.ECHE_FARE_STAT = factureTalent.FARE_STAT;
            echeanceViewModel.ECHE_FARE_MODE_REGL = factureTalent.FARE_MODE_REGL.GetStringValue();
            echeanceViewModel.ECHE_FARE_DATE_EXIG = factureTalent.FARE_DATE_EXIG;
            echeanceViewModel.ECHE_FARE_NUME = factureTalent.FARE_NUME;
            echeanceViewModel.ECHE_FARE_MONN = factureTalent.FARE_MONN_CODE.GetStringValue();
            echeanceViewModel.ECHE_FARE_COMM = factureTalent.FARE_COMM.GetStringValue();
            echeanceViewModel.ECHE_FARE_REFE = factureTalent.FARE_REFE.GetStringValue();
            echeanceViewModel.ECHE_FARE_DATE_EDIT = factureTalent.FARE_DATE_EDIT;
            echeanceViewModel.TTVA_CODE = factureTalent.TTVA_CODE;
            echeanceViewModel.ECHE_TALE_ASSU_TVA = factureTalent.FARE_ASSU_TVA.GetStringValue();
            echeanceViewModel.ECHE_TALE_TAUX_TVA = factureTalent.FARE_TVA_TAUX.GetDecimalValue();
            switch (factureTalent.FARE_STAT)
            {
                case CST_Factures.STI_APPEL_ECHEANCE:
                case CST_Factures.STI_ANNULATION_APPEL_ECHEANCE:
                case CST_Factures.STI_DEMANDE_APPEL_ECHEANCE:
                case CST_Factures.STI_DEMANDE_ANNULATION_APPEL_ECHEANCE:
                    echeanceViewModel.ECHE_TALE_TYPE_FACT = CST_Factures.STI_APPEL_ECHEANCE;
                    break;
                default:
                    echeanceViewModel.ECHE_TALE_TYPE_FACT = CST_Factures.STI_FACTURE;
                    break;
            }
            echeanceViewModel.ECHE_FARE_TIER_PAYR = factureTalent.FARE_TIER_PAYR;
            echeanceViewModel.ECHE_TIER_PAYE = factureTalent.FARE_TIER_PAYE;
            echeanceViewModel.ECHE_FARE_COMP_CODE = factureTalent.COMP_CODE;
            echeanceViewModel.ECHE_FARE_MONT_TVA = factureTalent.FARE_MONT_TVA.GetDecimalValue();
            echeanceViewModel.ECHE_FARE_MONT_TTC = factureTalent.FARE_MONT_TTC.GetDecimalValue();

            echeanceViewModel.ECHE_FARE_DATE_RAPP = factureTalent.FARE_DATE_RAPP;
            echeanceViewModel.ECHE_FARE_NOMB_RAPP = factureTalent.FARE_NOMB_RAPP.GetDecimalValue();
            echeanceViewModel.ECHE_FARE_CSG_DEDU = factureTalent.FARE_CSG_DEDU.GetDecimalValue();
            echeanceViewModel.ECHE_FARE_CSG_NON_DEDU = factureTalent.FARE_CSG_NON_DEDU.GetDecimalValue();
            echeanceViewModel.ECHE_FARE_RDS_NON_DEDU = factureTalent.FARE_RDS_NON_DEDU.GetDecimalValue();
            echeanceViewModel.ECHE_FARE_RETE_SOUR = factureTalent.FARE_RETE_SOUR.GetDecimalValue();
            echeanceViewModel.ECHE_FARE_COTI_MALA_MAJO = factureTalent.FARE_COTI_MALA_MAJO.GetDecimalValue();
            echeanceViewModel.ECHE_FARE_PLLT_SOCI_CONT_ADDI = factureTalent.FARE_PLLT_SOCI_CONT_ADDI.GetDecimalValue();
            echeanceViewModel.ECHE_FARE_LOCA_FISC = echeanceViewModel.LOCA_FISC_CODE;

            return echeanceViewModel;
        }


        public VMEcheance UpdateEcheance(EFDbContext _context, VMEcheance viewModel)
        {

            StringBuilder sb = new StringBuilder();

            sb.AppendLine(" UPDATE ECHEANCE  ");
            sb.AppendLine($" SET ");
            sb.AppendLine($"   ECHE_FACO_RANG = {viewModel.ECHE_FACO_RANG.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_STAT = {viewModel.ECHE_FACO_STAT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_MODE_REGL = {viewModel.ECHE_FACO_MODE_REGL.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_DATE_EXIG = {viewModel.ECHE_FACO_DATE_EXIG.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_NUME = {viewModel.ECHE_FACO_NUME.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_MONN = {viewModel.ECHE_FACO_MONN.GetStringValue().ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_COMM = {viewModel.ECHE_FACO_COMM.GetStringValue().ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_REF = {viewModel.ECHE_FACO_REF.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_DATE_EDIT = {viewModel.ECHE_FACO_DATE_EDIT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_DATE_COMP = {viewModel.ECHE_FACO_DATE_COMP.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_MODE_COMP = {viewModel.ECHE_FACO_MODE_COMP.ToSqlValue()} ");
            sb.AppendLine($" , LOCA_FISC_CODE = {viewModel.LOCA_FISC_CODE.ToSqlValue()} ");
            sb.AppendLine($" , TVA_CODE = {viewModel.TVA_CODE.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_COMM_TAUX_TVA = {viewModel.ECHE_COMM_TAUX_TVA.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_TIER_PAYR = {viewModel.ECHE_FACO_TIER_PAYR.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_COMP_CODE = {viewModel.ECHE_FACO_COMP_CODE.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_COMM_MONT = {viewModel.ECHE_COMM_MONT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_COMM_MONT_TVA = {viewModel.ECHE_COMM_MONT_TVA.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_COMM_TTC = {viewModel.ECHE_COMM_TTC.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_COMP_VENT = {viewModel.ECHE_FACO_COMP_VENT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_COMP_TVA_COLL = {viewModel.ECHE_FACO_COMP_TVA_COLL.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_COMP_TVA_PAYE = {viewModel.ECHE_FACO_COMP_TVA_PAYE.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_DATE_RAPP = {viewModel.ECHE_FACO_DATE_RAPP.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_NOMB_RAPP = {viewModel.ECHE_FACO_NOMB_RAPP.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TIER_PAYR = {viewModel.ECHE_TIER_PAYR.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_NUME_PIEC = {viewModel.ECHE_FACO_NUME_PIEC.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FACO_JNAL = {viewModel.ECHE_FACO_JNAL.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_DATE_MODI = {DateTime.Now.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_OPER_CODE = {CurrentUser.UserLogin.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_STAT= {viewModel.ECHE_FARE_STAT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_MONT_BRUT_HT= {viewModel.ECHE_FARE_MONT_BRUT_HT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_DATE_EDIT= {viewModel.ECHE_FARE_DATE_EDIT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_DATE_EXIG= {viewModel.ECHE_FARE_DATE_EXIG.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_MODE_REGL= {viewModel.ECHE_FARE_MODE_REGL.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_CSG_DEDU= {viewModel.ECHE_FARE_CSG_DEDU.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_CSG_NON_DEDU= {viewModel.ECHE_FARE_CSG_NON_DEDU.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_RDS_NON_DEDU= {viewModel.ECHE_FARE_RDS_NON_DEDU.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_RETE_SOUR= {viewModel.ECHE_FARE_RETE_SOUR.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_PLLT_SOCI_CONT_ADDI= {viewModel.ECHE_FARE_PLLT_SOCI_CONT_ADDI.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_COTI_MALA_MAJO= {viewModel.ECHE_FARE_COTI_MALA_MAJO.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_NUME= {viewModel.ECHE_FARE_NUME.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_LOCA_FISC= {viewModel.ECHE_FARE_LOCA_FISC.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_RANG= {viewModel.ECHE_FARE_RANG.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_REFE= {viewModel.ECHE_FARE_REFE.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_ETAT= {viewModel.ECHE_ETAT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_OPT_TVA= {viewModel.ECHE_TALE_OPT_TVA.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_TYPE_TVA= {viewModel.ECHE_TALE_TYPE_TVA.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_COMM_LOCA_FISC= {viewModel.ECHE_COMM_LOCA_FISC.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_TAUX_TVA= {viewModel.ECHE_FARE_TAUX_TVA.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_MONT_TVA= {viewModel.ECHE_FARE_MONT_TVA.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_MONT_TTC= {viewModel.ECHE_FARE_MONT_TTC.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_COMM= {viewModel.ECHE_FARE_COMM.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_COMP_CODE= {viewModel.ECHE_FARE_COMP_CODE.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_MONN= {viewModel.ECHE_FARE_MONN.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_DATE_RAPP= {viewModel.ECHE_FARE_DATE_RAPP.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_NOMB_RAPP= {viewModel.ECHE_FARE_NOMB_RAPP.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_FARE_TIER_PAYR= {viewModel.ECHE_FARE_TIER_PAYR.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_MONT= {viewModel.ECHE_TALE_MONT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_CUMU= {viewModel.ECHE_TALE_CUMU.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_SOLD= {viewModel.ECHE_TALE_SOLD.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_TYPE_FACT= {viewModel.ECHE_TALE_TYPE_FACT.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_ASSU_TVA= {viewModel.ECHE_TALE_ASSU_TVA.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_TAUX_TVA= {viewModel.ECHE_TALE_TAUX_TVA.ToSqlValue()} ");
            sb.AppendLine($" , ECHE_TALE_RELA= {viewModel.ECHE_TALE_RELA.ToSqlValue()} ");
            sb.AppendLine($" ,TTVA_CODE = {viewModel.TTVA_CODE.ToSqlValue()} ");
            sb.AppendLine($" ,ECHE_TIER_PAYE= {viewModel.ECHE_TIER_PAYE.ToSqlValue()} ");
            sb.AppendLine(" WHERE  ");
            sb.AppendLine($" ECHE_ID  = {viewModel.ECHE_ID}  ");

            string sqlUpdate = sb.ToString();

            _context.Database.ExecuteSqlCommand(sqlUpdate);

            return viewModel;
        }

        public List<VMDataRule> ControleSuppression(VMEcheance item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            #region codeVb6
            /*
            Private Sub cmdSupprimer_Click()

                On Error GoTo cmdSupprimer_Click_Err

                MessageStatus ""

                    If mshGrid.TextMatrix(mshGrid.RowSel, 18) = "" And mshGrid.TextMatrix(mshGrid.RowSel, 24) = "" Then
                        If MsgBox("Voulez vous vraiment supprimer cette échéance ?", vbYesNo + vbQuestion) = vbYes Then
                            Call frmEcheances.cEcheance.Suppressionecheance(mshGrid.TextMatrix(mshGrid.RowSel, 0))
                            Call frmEcheances.ChargeListe
                        End If
                    Else
                        MessageStatus (1300 + sti_erreur & " " & cService.RecupErreur(1300))
                    End If

            cmdSupprimer_Click_Fin:
                On Error GoTo 0
                Err.Clear
                Exit Sub              
            */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                if (string.IsNullOrEmpty(item.ECHE_TALE_TYPE_FACT) == false ||
                    string.IsNullOrEmpty(item.ECHE_FARE_STAT) == false)
                {
                    modelStateErrorList.Add(new VMDataRule("Impossible de supprimer une échéance qui fait l'objet d'une facture."));
                }
                return modelStateErrorList;
            }
        }
        public VMEcheance Delete(VMEcheance item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " DELETE FROM  Echeance ";
                ChaineSQL += $" WHERE ECHE_ID ={item.ECHE_ID}";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }

        public int NbrTotalFactureTalent(VMEcheance item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Facture_Remuneration.Count(fr => fr.ECHE_ID == item.ECHE_ID);
            }
        }
        public int NbrTotalFactureCommission(VMEcheance item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Facture_Commission.Count(fr => fr.ECHE_ID == item.ECHE_ID);
            }
        }


        public VMEcheance AssujTVA(VMAffaire itemAffaire, VMDecompte itemDecompte, decimal? idAyantDroit)
        {
            #region AssujTVA
            /*
             *  Call AssujTVA(tAffaire.TalentID, TesterNull(tAffaire.ContSubroge, ""), tAffaire.ContCourant, _
                       szAyantDroit, szEcheRemuCodeTVA, szEcheRemuTauxTVA, szEcheRemuAssujeti, szEcheRemuType, _
                       szEcheLocaFisc, szTVATaux, szTVACode, szSociete)

             * Private Function AssujTVA(ByVal szIdTalent As String, ByVal szTiersPayeur As String, ByVal szIdContractant As String, ByVal szTiersPaye As String, _
                        ByRef szEcheRemuCodeTVA As String, ByRef szEcheRemuTauxTVA As String, ByRef szEcheRemuAssujeti As String, _
                        ByRef szEcheRemuType As String, ByRef szEcheLocaFisc As String, _
                        ByRef szTVATaux As String, ByRef szTVACode As String, szSociete As String)


    Dim cEcheance As New STIEcheance
    Dim szTypeFacture As String

    Call cEcheance.RecupInfoTypeRemuneration(szEcheRemuType, szIdTalent, szTiersPaye, szEcheRemuCodeTVA, szEcheRemuTauxTVA, szTypeFacture, szSociete)
    If szTiersPayeur = "" Then
        Call cEcheance.RecupTvaContractant(szSociete, szIdContractant, szTVATaux, szTVACode, szEcheLocaFisc)
    Else
        Call cEcheance.RecupTvaContractant(szSociete, szTiersPayeur, szTVATaux, szTVACode, szEcheLocaFisc)
    End If

    If szTypeFacture = STI_FACTURE Then
        szEcheRemuAssujeti = STI_OUI
    Else
        If szEcheRemuCodeTVA = "" Then
            szEcheRemuAssujeti = STI_NON
        Else
            szEcheRemuAssujeti = STI_OUI
        End If
        szEcheRemuType = STI_APPEL_ECHEANCE
    End If

    If szEcheLocaFisc <> STI_FRANCE1 And szEcheLocaFisc <> STI_FRANCE2 Then
        szEcheRemuAssujeti = STI_NON
        szEcheRemuCodeTVA = ""
        szEcheRemuTauxTVA = ""
    End If

    End Function*/
            #endregion
            VMEcheance viewModelEcheance = new VMEcheance();
            _serviceCommun = new ServiceCommun(CurrentUser);
            _serviceContractant = new ServiceContractant(CurrentUser);
            VMTVA item;
            viewModelEcheance = _serviceCommun.GetTypeRemunerationInfo(itemDecompte.TYPE_REMU_CODE, itemAffaire.TALE_ID, idAyantDroit, viewModelEcheance.TTVA_CODE);

            if (viewModelEcheance.ECHE_TIER_PAYE == null)
            {

                item = _serviceContractant.GetTvaContractant(itemAffaire.AFFA_CONT_COUR_ID);
            }
            else
            {
                item = _serviceContractant.GetTvaContractant(viewModelEcheance.ECHE_TIER_PAYE);
            }
            //   item //szSociete, szIdContractant, szTVATaux, szTVACode, szEcheLocaFisc
            viewModelEcheance.LOCA_FISC_CODE = item.LOCA_FISC_CODE;
            viewModelEcheance.TVA_TAUX = item.TVA_TAUX;
            viewModelEcheance.TVA_CODE = item.TVA_CODE;
            if (viewModelEcheance.ECHE_TALE_TYPE_FACT == CST_Factures.STI_FACTURE)
            {
                viewModelEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_OUI;
            }
            else
            {
                if (viewModelEcheance.TTVA_CODE == null)

                {
                    viewModelEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_NON;
                }
                else
                {
                    viewModelEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_OUI;
                }

                viewModelEcheance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_APPEL_ECHEANCE;
            }

            if (item.LOCA_FISC_CODE != CST_Common.STI_FRANCE1 && item.LOCA_FISC_CODE != CST_Common.STI_FRANCE2)
            {
                viewModelEcheance.ECHE_TALE_ASSU_TVA = CST_Common.STI_NON;
                viewModelEcheance.TTVA_CODE = null;
                viewModelEcheance.ECHE_TALE_TAUX_TVA = 0;
            }
            return viewModelEcheance;
        }
        public List<VMEcheance> ListeecheancesPourBacthFact(string Affaire,
            string DateDeb, string DateFin, string CodeComptable,
            string Tri = "TALE_PSEU_NOM,TALE_PSEU_PREN", string SensTri = "ASC",
            bool Batch = false, bool SACD = false)
        {
            List<VMEcheance> listViewModel = new List<VMEcheance>();
            StringBuilder strSQL = new StringBuilder("SELECT * FROM ECHEANCE ");
            if (SACD == true)
            {
                strSQL.Append(" LEFT JOIN AFFAIRE ON Echeance.AFFA_ID = AFFAIRE.AFFA_ID AND Echeance.SOCI_CODE = AFFAIRE.SOCI_CODE ");
            }
            StringBuilder szClauseWhere = new StringBuilder($" WHERE ECHEANCE.SOCI_CODE = '{SocieteCode}' AND ECHEANCE.ECHE_ANNU='N' ");
            if (string.IsNullOrEmpty(Affaire) == false)
            {
                szClauseWhere.Append($" AND ECHEANCE.AFFA_ID ='{Affaire}'");
            }
            if (string.IsNullOrEmpty(CodeComptable) == false)
            {
                szClauseWhere.Append($" AND ECHEANCE.COMP_CODE = '{CodeComptable}'");
            }
            if (string.IsNullOrEmpty(DateDeb) == false)
            {
                szClauseWhere.Append($" AND ECHE_DATE >='{DateDeb}'");
            }
            if (string.IsNullOrEmpty(DateFin) == false)
            {
                szClauseWhere.Append($" AND ECHE_DATE <='{DateFin}'");
            }
            szClauseWhere.Append($" AND ECHE_DATE_STAT ='{CST_Factures.STI_CERTAIN}'");
            szClauseWhere.Append($" AND ECHE_MONT_STAT ='{CST_Factures.STI_CERTAIN}'");
            szClauseWhere.Append($" AND (ECHE_FACO_STAT = '{CST_Factures.STI_AVOIR}'");
            szClauseWhere.Append($" OR ECHE_FACO_STAT IS NULL OR  ECHE_FACO_STAT = '{CST_Factures.STI_DEMANDE_FACTURE}' OR  ECHE_FACO_STAT = '{CST_Factures.STI_DEMANDE_AVOIR}'");
            szClauseWhere.Append($" OR ECHE_FARE_STAT = '{CST_Factures.STI_AVOIR}' OR ECHE_FARE_STAT = '{CST_Factures.STI_DEMANDE_FACTURE}' OR ECHE_FARE_STAT = '{CST_Factures.STI_DEMANDE_APPEL_ECHEANCE}' OR ECHE_FARE_STAT = '{CST_Factures.STI_DEMANDE_AVOIR}' OR ECHE_FARE_STAT = '{CST_Factures.STI_DEMANDE_ANNULATION_APPEL_ECHEANCE}'");
            szClauseWhere.Append($" OR ECHE_FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}' OR ECHE_FARE_STAT = '{CST_Factures.STI_ANNULATION_APPEL_ECHEANCE}'");
            szClauseWhere.Append($" OR ECHE_FARE_STAT IS NULL) ");
            strSQL.Append($" {szClauseWhere}");
            if (SACD == true)
            {
                strSQL.Append(" AND AFFAIRE.CATE_OEUV_CODE ='SCD'");
            }
            using (EFDbContext _context = new EFDbContext())
            {
                listViewModel = _context.Database.SqlQuery<VMEcheance>(strSQL.ToString()).ToList();
            }
            return listViewModel;
        }
        public bool VerifAnomalie(VMEcheance vmEcheance)
        {
            bool resultat = true;
            string NomAffaire;
            string NomTalent;
            string NomContractant;
            decimal? IdTalent;
            decimal? CodeTVA;
            decimal? TauxTVA;
            string szLocaFiscCont;
            string ComptVente;
            string ComptTVAColl;
            string ComptTVAPaye;
            _serviceContractant = new ServiceContractant(CurrentUser);
            IdTalent = vmEcheance.TALE_ID;
            ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
            VMTalent vmTalent = serviceTalent.GetTalent(IdTalent.GetDecimalValue());
            NomTalent = $"{vmTalent.TALE_PSEU_NOM} {vmTalent.TALE_PSEU_PREN}";
            NomContractant = _serviceContractant.GetContractantName(vmEcheance.CONT_ID.GetDecimalValue());
            ServiceAffaire serviceAffaire = new ServiceAffaire(CurrentUser);
            NomAffaire = serviceAffaire.GetAffaire(vmEcheance.AFFA_ID)?.AFFA_LIBE;
            ServiceEdition serviceEdition = new ServiceEdition(CurrentUser);
            string typeedition = CST_Editions.STI_ANOMALIE_DEMANDE_FACT;
            if (vmTalent.TALE_DCD == "O" && vmEcheance.ECHE_TIER_PAYE == null)
            {
                resultat = false;
                string libeAffaire = "Le talent est décédé et aucun ayant droit n'est choisi pour cette échéance.";
                serviceEdition.RempliTamponEditionAnomalieDemFact(typeedition, 0, "31/12/2001", "31/12/2001", NomTalent,
                    NomContractant, NomAffaire, vmEcheance, libeAffaire);
            }
            //Test si comptable existe
            _serviceTabRef = new ServiceTabRef(CurrentUser);
            VMContact_compta comptable = _serviceTabRef.LoadTabRefFromDataStore<VMContact_compta>()
                .FirstOrDefault(i => i.COMP_CODE == vmEcheance.COMP_CODE);
            if (comptable != null &&
                comptable.COMP_SUPP_EFFE != null &&
                comptable.COMP_SUPP_EFFE < DateTime.Now)
            {
                resultat = false;
                serviceEdition.RempliTamponEditionAnomalieDemFact(
                    typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                    vmEcheance, $"- {"Le comptable n'existe pas ou a été supprimé.".FormatSql()}");
            }
            //Test si tiers payeur existe
            if (vmEcheance.ECHE_TIER_PAYR != null)
            {
                VMContractant contractant = _serviceContractant.GetContractant(vmEcheance.ECHE_TIER_PAYR.GetDecimalValue());
                if (contractant != null
                    && contractant.CONT_SUPP_EFFE != null &&
                    contractant.CONT_SUPP_EFFE < DateTime.Now)
                {
                    resultat = false;
                    serviceEdition.RempliTamponEditionAnomalieDemFact(
                        typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                        vmEcheance, $"- {"Le Tiers payeur n'existe pas ou a été supprimé.".FormatSql()}");
                }
                else
                {
                    resultat = false;
                    serviceEdition.RempliTamponEditionAnomalieDemFact(
                        typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                        vmEcheance, $"- {"Le Tiers payeur n'existe pas ou a été supprimé.".FormatSql()}");
                }
            }
            else
            {
                //Test si contractant existe
                if (vmEcheance.CONT_ID != null)
                {
                    VMContractant contractant = _serviceContractant.GetContractant(vmEcheance.ECHE_TIER_PAYR.GetDecimalValue());
                    if (contractant != null
                        && contractant.CONT_SUPP_EFFE != null &&
                        contractant.CONT_SUPP_EFFE < DateTime.Now)
                    {
                        resultat = false;
                        serviceEdition.RempliTamponEditionAnomalieDemFact(
                            typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                            vmEcheance, $"- {"Le contractant n'existe pas ou a été supprimé.".FormatSql()}");
                    }
                    else
                    {
                        resultat = false;
                        serviceEdition.RempliTamponEditionAnomalieDemFact(
                            typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                            vmEcheance, $"- {"Le contractant n'existe pas ou a été supprimé.".FormatSql()}");
                    }
                }
            }

            ServiceAyantDroit _serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
            //Si tiers payé existe
            if (vmEcheance.ECHE_TIER_PAYE != null)
            {
                VMAyant_droit ayant_droit = _serviceAyantDroit.GetAyantDroit(vmEcheance.ECHE_TIER_PAYE);
                if (ayant_droit != null
                    && ayant_droit.AYAN_SUPP_EFFE != null &&
                    ayant_droit.AYAN_SUPP_EFFE < DateTime.Now)
                {
                    resultat = false;
                    serviceEdition.RempliTamponEditionAnomalieDemFact(
                        typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                        vmEcheance, $"- {"L'ayant droit n'existe pas ou a été supprimé.".FormatSql()}");
                }
            }
            //****************************
            VMTVA contractantItem = null;
            if (vmEcheance.ECHE_TIER_PAYR == null)
            {
                contractantItem = _serviceContractant.GetTvaContractant(vmEcheance.CONT_ID);
            }
            else
            {
                contractantItem = _serviceContractant.GetTvaContractant(vmEcheance.ECHE_TIER_PAYR);
            }
            CodeTVA = contractantItem.TVA_CODE;
            TauxTVA = contractantItem.TVA_TAUX;
            ComptVente = contractantItem.TVA_COMP_VENT;
            ComptTVAColl = contractantItem.TVA_COMP_TVA_COLL;
            ComptTVAPaye = contractantItem.TVA_COMP_TVA_PAYE;
            szLocaFiscCont = contractantItem.LOCA_FISC_CODE;
            //Si on a une modification de la loca fisc on prend la TVA par Defaut
            //Sinon on la TVA de l'échéance
            if (vmEcheance.LOCA_FISC_CODE != szLocaFiscCont)
            {
                vmEcheance.TVA_CODE = CodeTVA;
                vmEcheance.ECHE_COMM_TAUX_TVA = TauxTVA;
                vmEcheance.ECHE_FACO_COMP_TVA_COLL = ComptTVAColl;
                vmEcheance.ECHE_FACO_COMP_TVA_PAYE = ComptTVAPaye;
                vmEcheance.ECHE_FACO_COMP_VENT = ComptVente;
                vmEcheance.ECHE_COMM_MONT_TVA = vmEcheance.ECHE_COMM_MONT * TauxTVA / 100;
                vmEcheance.ECHE_COMM_TTC = vmEcheance.ECHE_COMM_MONT + vmEcheance.ECHE_COMM_MONT_TVA;
            }
            VMEcheance vmEcheanceContenantInfoRemuneration = _serviceCommun.GetTypeRemunerationInfo(vmEcheance.TYPE_REMU_CODE, vmEcheance.TALE_ID, vmEcheance.ECHE_TIER_PAYE, CodeTVA);
            vmEcheance.LOCA_FISC_CODE = szLocaFiscCont;
            vmEcheance.TYPE_REMU_CODE = vmEcheanceContenantInfoRemuneration.ECHE_TALE_TYPE_FACT;
            if (CodeTVA != null)
            {
                if (vmEcheanceContenantInfoRemuneration.ECHE_TALE_TYPE_FACT == CST_Factures.STI_FACTURE)
                {
                    vmEcheance.TYPE_REMU_CODE = CST_Factures.STI_FACTURE;
                    if (vmTalent.TALE_RESI_FRAN == "O")
                    {
                        vmEcheance.ECHE_TALE_ASSU_TVA = "O";
                        vmEcheance.TTVA_CODE = CodeTVA;
                        vmEcheance.ECHE_TALE_TAUX_TVA = TauxTVA;
                    }
                    else
                    {
                        vmEcheance.ECHE_TALE_ASSU_TVA = "N";
                        vmEcheance.TTVA_CODE = null;
                        vmEcheance.ECHE_TALE_TAUX_TVA = null;
                    }
                }
            }
            else
            {
                if (vmEcheanceContenantInfoRemuneration.ECHE_TALE_TYPE_FACT == CST_Factures.STI_FACTURE)
                {
                    vmEcheance.ECHE_TALE_ASSU_TVA = "O";
                }
                else
                {
                    vmEcheance.ECHE_TALE_ASSU_TVA = "N";
                }
                vmEcheance.TTVA_CODE = null;
                vmEcheance.ECHE_TALE_TAUX_TVA = null;
            }
            if (vmEcheanceContenantInfoRemuneration.LOCA_FISC_CODE != CST_Common.STI_FRANCE1 && vmEcheanceContenantInfoRemuneration.LOCA_FISC_CODE != CST_Common.STI_FRANCE2)
            {
                vmEcheance.ECHE_TALE_ASSU_TVA = "N";
                vmEcheance.TTVA_CODE = null;
                vmEcheance.ECHE_TALE_TAUX_TVA = null;
            }
            vmEcheance.ECHE_FARE_MONT_TVA = vmEcheance.ECHE_TALE_MONT * TauxTVA / 100;
            vmEcheance.ECHE_FARE_MONT_TTC = vmEcheance.ECHE_TALE_MONT + vmEcheance.ECHE_TALE_MONT;
            //*************************
            //Test si les code TVA existe
            _serviceCommun = new ServiceCommun(CurrentUser);
            if (vmEcheance.TVA_CODE != null)
            {
                VMTVA vmTVA = _serviceCommun.GetListTVA()
                    .FirstOrDefault(t => t.TVA_CODE == vmEcheance.TVA_CODE);
                if (vmTVA != null)
                {
                    if (vmTVA.TVA_SUPP_EFFE != null && vmTVA.TVA_SUPP_EFFE < DateTime.Now)
                    {
                        resultat = false;
                        serviceEdition.RempliTamponEditionAnomalieDemFact(
                            typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                            vmEcheance, $"- {"Le code TVA commission n'existe pas ou a été supprimé.".FormatSql()}");
                    }
                }
                else
                {
                    resultat = false;
                    serviceEdition.RempliTamponEditionAnomalieDemFact(
                        typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                        vmEcheance, $"- {"Le code TVA commission n'existe pas ou a été supprimé.".FormatSql()}");
                }

            }
            if (vmEcheance.TTVA_CODE != null)
            {
                VMTVA_Talent tva_Talent = _serviceTabRef.LoadTabRefFromDataStore<VMTVA_Talent>()
                    .FirstOrDefault(i => i.TTVA_CODE == vmEcheance.TTVA_CODE);
                if (tva_Talent != null)
                {
                    if (tva_Talent.TTVA_SUPP_EFFE != null
                    && tva_Talent.TTVA_SUPP_EFFE < DateTime.Now)
                    {
                        resultat = false;
                        serviceEdition.RempliTamponEditionAnomalieDemFact(
                            typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                            vmEcheance, $"- {"Le code TVA talent n'existe pas ou a été supprimé.".FormatSql()}");
                    }
                }
                else
                {
                    resultat = false;
                    serviceEdition.RempliTamponEditionAnomalieDemFact(
                        typeedition, 0, "01/01/2001", "31/12/2001", NomTalent, NomContractant, NomAffaire,
                        vmEcheance, $"- {"Le code TVA talent n'existe pas ou a été supprimé.".FormatSql()}");
                }
            }

            return resultat;
        }
        public VMFacture_Commission TypeEcheanceVersTypeFactureComm(VMEcheance vmEcheance, string StatFact)
        {
            string CompteVente;
            string ComptTVAcoll;
            string ComptTVAPaye;
            VMFacture_Commission vmFacture_Commission = new VMFacture_Commission();
            vmFacture_Commission.ECHE_ID = vmEcheance.ECHE_ID;
            vmFacture_Commission.FACO_STAT = StatFact;
            vmFacture_Commission.FACO_MONT_HT = vmEcheance.ECHE_COMM_MONT;
            vmFacture_Commission.LOCA_FISC_CODE = vmEcheance.LOCA_FISC_CODE;
            vmFacture_Commission.TVA_CODE = vmEcheance.TVA_CODE;
            vmFacture_Commission.FACO_TVA_TAUX = vmEcheance.ECHE_COMM_TAUX_TVA;
            vmFacture_Commission.FACO_MONT_TVA = vmEcheance.ECHE_COMM_MONT_TVA;
            vmFacture_Commission.FACO_MONT_TTC = vmEcheance.ECHE_COMM_TTC;
            vmFacture_Commission.FACO_MODE_REGL = "";
            vmFacture_Commission.FACO_DATE_EXIG = vmEcheance.ECHE_DATE;
            VMTVA vmTVA = _serviceCommun.GetListTVA()
                    .FirstOrDefault(t => t.TVA_CODE == vmEcheance.TVA_CODE);
            CompteVente = vmTVA.TVA_COMP_VENT;
            ComptTVAcoll = vmTVA.TVA_COMP_TVA_COLL;
            ComptTVAPaye = vmTVA.TVA_COMP_TVA_PAYE;
            vmFacture_Commission.FACO_COMP_VENT = CompteVente;
            vmFacture_Commission.FACO_COMP_TVA_COLL = ComptTVAcoll;
            vmFacture_Commission.FACO_COMP_TVA_PAYE = ComptTVAPaye;
            vmFacture_Commission.FACO_TIER_PAYR = vmEcheance.ECHE_TIER_PAYR;
            vmFacture_Commission.COMP_CODE = vmEcheance.COMP_CODE;
            vmFacture_Commission.FACO_COMM = "";
            vmFacture_Commission.FACO_REFE = $"{vmEcheance.AFFA_ID}/{vmEcheance.ECHE_RANG }/{vmEcheance.CONT_ID}";
            vmFacture_Commission.FACO_DATE_EDIT = null;
            vmFacture_Commission.FACO_COMP = "N";
            vmFacture_Commission.FACO_DATE_COMP = null;
            vmFacture_Commission.FACO_JNAL = "";
            vmFacture_Commission.FACO_DATE_RAPP = null;
            vmFacture_Commission.FACO_NOMB_RAPP = null;
            switch (CurrentSociete.SOCI_MODE)
            {
                case "T":
                    vmFacture_Commission.FACO_MODE_COMP = "ENCT";
                    break;
                case "G":
                    vmFacture_Commission.FACO_MODE_COMP = "ENGT";
                    break;
            }
            return vmFacture_Commission;
        }
        public VMFacture_Remuneration TypeEcheanceVersTypeFactureTalent(VMEcheance MonEcheance, string StatFact)
        {
            VMFacture_Remuneration vmFacture_Remuneration = new VMFacture_Remuneration();
            vmFacture_Remuneration.ECHE_ID = MonEcheance.ECHE_ID;
            vmFacture_Remuneration.FARE_STAT = StatFact;
            vmFacture_Remuneration.FARE_MODE_REGL = "";
            vmFacture_Remuneration.FARE_DATE_EXIG = MonEcheance.ECHE_DATE;
            vmFacture_Remuneration.FARE_TIER_PAYR = MonEcheance.ECHE_TIER_PAYR;
            vmFacture_Remuneration.FARE_TIER_PAYE = MonEcheance.ECHE_TIER_PAYE;
            vmFacture_Remuneration.COMP_CODE = MonEcheance.COMP_CODE;
            vmFacture_Remuneration.FARE_COMM = "";
            vmFacture_Remuneration.FARE_REFE = $"{MonEcheance.AFFA_ID}/{MonEcheance.ECHE_RANG}/{MonEcheance.CONT_ID}";
            vmFacture_Remuneration.FARE_DATE_EDIT = null;
            vmFacture_Remuneration.FARE_DATE_RAPP = null;
            vmFacture_Remuneration.FARE_NOMB_RAPP = null;
            vmFacture_Remuneration.FARE_MONT_BRUT_HT = MonEcheance.ECHE_TALE_MONT;
            vmFacture_Remuneration.FARE_ASSU_TVA = MonEcheance.ECHE_TALE_ASSU_TVA;
            vmFacture_Remuneration.TTVA_CODE = MonEcheance.TTVA_CODE;
            vmFacture_Remuneration.FARE_TVA_TAUX = MonEcheance.ECHE_TALE_TAUX_TVA;
            if (vmFacture_Remuneration.TTVA_CODE != null)
            {
                vmFacture_Remuneration.FARE_MONT_TVA =
                    vmFacture_Remuneration.FARE_TVA_TAUX * vmFacture_Remuneration.FARE_MONT_BRUT_HT / 100;
            }
            vmFacture_Remuneration.FARE_MONT_TTC = vmFacture_Remuneration.FARE_MONT_TVA + vmFacture_Remuneration.FARE_MONT_BRUT_HT;
            vmFacture_Remuneration.FARE_CSG_DEDU = null;
            vmFacture_Remuneration.FARE_CSG_NON_DEDU = null;
            vmFacture_Remuneration.FARE_RDS_NON_DEDU = null;
            vmFacture_Remuneration.FARE_RETE_SOUR = null;
            vmFacture_Remuneration.FARE_COTI_MALA_MAJO = null;
            vmFacture_Remuneration.FARE_PLLT_SOCI_CONT_ADDI = null;

            return vmFacture_Remuneration;
        }

        public decimal GetRecapRevenu(string idModele, string classCode,  string remuCode, DateTime? dateDebut, DateTime? dateFin,
                                                   decimal idTalent, decimal idAyantDroit)
        {
            string TypeTalentAyantDroit = "";
            decimal lColonneduModele;
            string ListeClasseRubrSens = "";
            List<KeyValuePair<string, string>> DicTemp = new List<KeyValuePair<string, string>>();
            ServiceRecapRevenu serviceRecapRevenu = new ServiceRecapRevenu(CurrentUser);
            StringBuilder szSQL = new StringBuilder();

            string szMontant = "";
            decimal? total = null;

            if (string.IsNullOrEmpty(idModele))
            {
                return 0;
            }

            using (EFDbContext _context = new EFDbContext())
            {
                TypeTalentAyantDroit = (idTalent != 0) ? "Talent" : ((idAyantDroit != 0) ? "AyantDroit" : "");
                ListeClasseRubrSens = "";
                //Recup le détail du modéle
                DicTemp = serviceRecapRevenu.RecupDetailModele(idModele.GetDecimalValue(), classCode);
                if (DicTemp?.Count > 0)
                {
                    lColonneduModele = 1;
                    foreach (KeyValuePair<string, string> dic in DicTemp)
                    {
                        string sz = dic.Key;
                        string szItem = dic.Value;
                        if (sz.Substring(0, sz.IndexOf("|")).GetDecimalValue() == lColonneduModele)
                        {

                            if (!string.IsNullOrEmpty(ListeClasseRubrSens))
                                // '# est le séparateur de rubrique
                                ListeClasseRubrSens += $"#{szItem}";
                            else
                                ListeClasseRubrSens += $"{szItem}";

                        }
                        else
                        {
                            lColonneduModele++;
                            //'; est le séparateur de colonne
                            ListeClasseRubrSens += $";{szItem}";
                        }
                    }
                    // Do Until lColonneduModele = 10
                    while (lColonneduModele < 2)
                    {
                        ListeClasseRubrSens += ";";
                        lColonneduModele++;
                    }
                }

                szSQL.AppendLine($" SELECT ");

                string[] TabListeRubr = ListeClasseRubrSens.Split(';');
                #region TabListeRubr Boucle sur la liste des colonnes
                for (int k = 0; k < TabListeRubr.Length - 1; k++)
                {
                    szMontant = $" CASE WHEN MVTF.MVTF_NATU='{CST_Mouvements.STI_NATURE_DEC}' THEN '-1' ELSE '1' END * ( ";
                    string[] TabModele = TabListeRubr[k].Split('#');
                    //http://nbconseil-helpdesk.com/cockpit/tickets/edit/395
                    if (TabModele.Count() > 0 && !string.IsNullOrEmpty(TabModele[0]))
                    {// 'Boucle sur la liste des rubriques
                        #region Boucle sur la liste des rubriques
                        for (int j = 0; j < TabModele.Length; j++)
                        {
                            //'Recup le contenu de la rubrique
                            string[] TabDetail = TabModele[j].Split('|');

                            // case CST_Common.STI_BRUT:
                            if (TabDetail[1] != "*")
                            {
                                // 'On Somme les rubriques de la classe Brut qui sont dans la ligne détail

                                szMontant += $" CASE WHEN ENCA_RUBR_BRU1_CODE ='{TabDetail[1]}' THEN  {serviceRecapRevenu.RecupSigneRubr(TabDetail[1])} { TabDetail[2]}  ENCA_BRU1_MONT " +
                                             $" WHEN ENCA_RUBR_BRU2_CODE ='{TabDetail[1]}' THEN {serviceRecapRevenu.RecupSigneRubr(TabDetail[1])} { TabDetail[2]}  ENCA_BRU2_MONT  ELSE '0' END ";
                            }
                            else
                            {
                                //'La classe Brut est égale au montant Brut de l'affectation
                                //'plus la somme des rubriques de la classe Ajustement
                                //'plus les somme des rubriques de la classe Brut
                                szMontant += $" {TabDetail[2]} (abs(AFFECTATION.ENCA_BRUT) + " +
                                              " (CASE WHEN RUBRBR1.RUBR_SENS = '-' then -1 else 1 end * ENCA_BRU1_MONT +" +
                                              " CASE WHEN RUBRBR2.RUBR_SENS = '-' then -1 else 1 end * ENCA_BRU2_MONT)) ";
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        szMontant += "0";
                    }
                    //if (szMontant.Substring(szMontant.Length - 1) == "+")
                    //    szMontant = szMontant.Substring(0, szMontant.Length - 1);
                    if (string.IsNullOrEmpty(szMontant))
                        szMontant += "'0'";
                    else
                        szMontant += ") ";
                    szSQL.AppendLine($" SUM({szMontant}) AS MONTANT");
                    szMontant = "";
                }
                #endregion
                //if (szSQL.ToString().ElementAt(szSQL.ToString().Length - 1) == '+')
                //{
                //    //vider la requete sql
                //    szSQL = new StringBuilder();
                //    szSQL.AppendLine(szSQL.ToString().Substring(0, szSQL.ToString().Length - 1));
                //}
                //if (szSQL.ToString().Trim().ElementAt(szSQL.ToString().Length - 1) == ',')
                //{     //vider la requete sql
                //    szSQL = new StringBuilder();
                //    szSQL.AppendLine(szSQL.ToString().Substring(0, szSQL.ToString().Length - 1));

                //}
                //'Jointure
                szSQL.AppendLine(" FROM AFFECTATION ");
                szSQL.AppendLine(" LEFT JOIN ECHEANCE ON AFFECTATION.AFFA_ID = ECHEANCE.AFFA_ID AND AFFECTATION.ECHE_RANG = ECHEANCE.ECHE_RANG AND AFFECTATION.SOCI_CODE = ECHEANCE.SOCI_CODE ");
                szSQL.AppendLine(" LEFT JOIN FACTURE_REMUNERATION ON AFFECTATION.FACT_NUME = replace(FACTURE_REMUNERATION.FARE_NUME, '*', '') AND ECHEANCE.SOCI_CODE = FACTURE_REMUNERATION.SOCI_CODE   and ECHEANCE.ECHE_ID=FACTURE_REMUNERATION.ECHE_ID");
                szSQL.AppendLine(" LEFT JOIN AFFAIRE ON AFFECTATION.AFFA_ID = AFFAIRE.AFFA_ID AND AFFECTATION.SOCI_CODE = AFFAIRE.SOCI_CODE ");
                szSQL.AppendLine(" LEFT JOIN CONTRACTANT ON ECHEANCE.CONT_ID = CONTRACTANT.CONT_ID ");
                //'En fonction de moment de la boucle on fait la jointure avec les AY

                if (TypeTalentAyantDroit != "Talent")
                    szSQL.AppendLine(" LEFT JOIN AYANT_DROIT ON  AYANT_DROIT.AYAN_ID = FACTURE_REMUNERATION.FARE_TIER_PAYE AND AYANT_DROIT.SOCI_CODE = FACTURE_REMUNERATION.SOCI_CODE ");

                szSQL.AppendLine(" LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID AND ECHEANCE.SOCI_CODE = TALENT.SOCI_CODE ");
                szSQL.AppendLine(" LEFT JOIN TYPE_REMUNERATION ON ECHEANCE.TYPE_REMU_CODE =TYPE_REMUNERATION.TYPE_REMU_CODE ");
                szSQL.AppendLine(" LEFT JOIN MVT_FOND AS MVTF ON MVTF.MVTF_NUME_OPER = AFFECTATION.MVTF_NUME_OPER AND MVTF.TYMO_CODE = AFFECTATION.TYMO_CODE AND MVTF.SOCI_CODE = AFFECTATION.SOCI_CODE");
                szSQL.AppendLine(" LEFT JOIN RUBRIQUE AS RUBRBR1 ON RUBRBR1.RUBR_CODE = AFFECTATION.ENCA_RUBR_BRU1_CODE ");
                szSQL.AppendLine(" LEFT JOIN RUBRIQUE AS RUBRBR2 ON RUBRBR2.RUBR_CODE = AFFECTATION.ENCA_RUBR_BRU2_CODE ");
                szSQL.AppendLine(" LEFT JOIN MVT_FOND AS MVTFCHA ON MVTFCHA.MVTF_NUME_OPER = MVTF.MVTF_CHA AND MVTFCHA.SOCI_CODE = MVTF.SOCI_CODE AND  MVTFCHA.TYMO_CODE='CHA'  ");

                szSQL.AppendLine($" WHERE AFFECTATION.ENCA_TYPE ='{CST_Common.STI_FACT_TALENT}' AND AFFECTATION.SOCI_CODE='{SocieteCode}'");
                szSQL.AppendLine($" AND ECHEANCE.TYPE_REMU_CODE ='{remuCode}'");
                szSQL.AppendLine($" AND CONVERT(DATE,AFFECTATION.ENCA_DATE, 103) >= CONVERT(DATE,{dateDebut.ToSqlValue()}, 103)");
                szSQL.AppendLine($" AND CONVERT(DATE,AFFECTATION.ENCA_DATE, 103) <=CONVERT(DATE,{dateFin.ToSqlValue()}, 103)");
                //'En fonction de moment de la boucle on travaille avec les talent ou avec les AY
                if (TypeTalentAyantDroit == "Talent")
                    szSQL.AppendLine(" AND (FACTURE_REMUNERATION.FARE_TIER_PAYE = 0 or FACTURE_REMUNERATION.FARE_TIER_PAYE is null) ");
                else
                    szSQL.AppendLine(" AND (FACTURE_REMUNERATION.FARE_TIER_PAYE <> 0 or not FACTURE_REMUNERATION.FARE_TIER_PAYE is null) ");
                //En fonction de moment de la boucle on travaille avec les talent ou avec les AY
                if (TypeTalentAyantDroit == "Talent")
                {
                    if (idTalent != 0)
                        szSQL.AppendLine($" AND ECHEANCE.TALE_ID ={idTalent}  ");
                }
                else
                {
                    if (idAyantDroit != 0)
                        szSQL.AppendLine($" AND FACTURE_REMUNERATION.FARE_TIER_PAYE = {idAyantDroit}  ");
                }
                //'Modifie les signe
                szSQL = szSQL.Replace("+ +", "+");
                szSQL = szSQL.Replace("- -", "+");
                szSQL = szSQL.Replace("+ -", "-");
                szSQL = szSQL.Replace("- +", "-");

                string sql = szSQL.ToString();
                total = _context.Database.SqlQuery<decimal?>(sql).FirstOrDefault();
            }

            if (total == null)
                return 0;
            return total.Value;


            //endUsing
        }
    }
}