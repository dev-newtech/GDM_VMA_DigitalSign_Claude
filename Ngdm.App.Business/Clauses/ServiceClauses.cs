using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.AutresObjets;
using Ngdm.App.Business.Base;
using DataSourceRequest = Kendo.Mvc.UI.DataSourceRequest;
using DataSourceResult = Kendo.Mvc.UI.DataSourceResult;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Oeuvres;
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

namespace Ngdm.App.Business.Clauses
{
    public class ServiceClauses : ServiceBase
    {
        MappingContext<AutoMapperClauseConfig> _mappingContext = null;
        private ServiceTabRef _serviceTabRef = null;
        private ServiceDecompte _serviceDecompte = null;
        private ServiceComptages _serviceComptages = null;
        private ServiceCompteurs _serviceCompteurs = null;
        private ServiceAffaire _serviceAffaire = null;
        private ServiceOeuvre _serviceOeuvre = null;
        public ServiceClauses(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperClauseConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);

        }
        public List<VMClause> Liste(ISearchCritere critere)
        {
            return (List<VMClause>)ListeGrille(critere, null).Data;
        }

        // Colonnes du SELECT de ListeGrille utilisables pour le tri et les filtres de la grille faits par SQL Server
        // (CLAU_TEXT exclue : colonne text, non triable par SQL Server)
        private static readonly HashSet<string> ColonnesGrille = new HashSet<string>(StringComparer.Ordinal)
        {
            "CATE_OEUV_CODE", "OEUV_TITR", "TYCT_CODE", "STCO_CODE", "CUMUL", "OEUV_DATE_SORTIE", "AFFA_TALE_NOM", "METI_CODE",
            "ACTI_CODE", "AFFA_ID", "CLAU_ID", "AFFA_CLAU_PCTG", "AFFA_VALI", "OEUV_ID", "CPTR_CUMU_ENTR", "CLAU_DECO_NOMB",
            "CptPassages", "CPTR_CUMU_BENE", "CLAU_DECO_BENE", "CPTR_CUMU_COUT", "CPTR_ID", "CLAU_DESI", "TYPE_REMU_CODE",
            "CLAU_DATE_EFFE", "STCL_CODE", "CLAU_SEU1", "CLAU_SEU2", "CLAU_SEU3", "CLAU_SEU4", "CLAU_SEU5", "CLAU_SEU6",
            "CLAU_SEU7", "CLAU_SEU8", "CLAU_MON1", "CLAU_MON2", "CLAU_MON3", "CLAU_MON4", "CLAU_MON5", "CLAU_MON6", "CLAU_MON7",
            "CLAU_MON8", "CLAU_VUN1", "CLAU_VUN2", "CLAU_VUN3", "CLAU_VUN4", "CLAU_VUN5", "CLAU_VUN6", "CLAU_VUN7", "CLAU_VUN8",
            "CLAU_DATE_TERM", "CLAU_COMM_TERM", "CLAU_REGL_AUTO", "CLAU_DATE_CREA", "CLAU_OPER_CODE", "CLAU_DATE_MODI",
            "AFFA_COMM_TAUX", "SOCI_CODE", "TALE_ID", "CLAUSE_STATUT"
        };

        /// <summary>
        /// Liste des clauses pour la grille : seule la page affichée est lue (tri, filtres de colonne et pagination
        /// faits par SQL Server, voir RequeteGrilleSql.LirePage). Si la grille demande un tri ou un filtre non traduisible
        /// en SQL, ou si dsRequest est null : liste complète, triée/filtrée en mémoire par Kendo (ancien fonctionnement).
        /// </summary>
        public DataSourceResult ListeGrille(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            #region vb6CodListeClauseAffaire
            /*
            strSQL = ""
    strRecherche = Filtre(strFiltre, societe)


    strSQL = "SELECT Clause.CLAU_ID as ID, Clause.TYCT_CODE as Type, Clause.STCO_CODE as SousType, Clause.CLAU_TEXT," _
        & " 'CUMULS' = " _
        & " CASE" _
        & " WHEN Clause.TYCT_CODE='ENT' THEN Compteur.CPTR_CUMU_ENTR " _
        & " WHEN Clause.TYCT_CODE='PAS' THEN Compteur.CPTR_CUMU_HERT " _
        & " ELSE Compteur.CPTR_CUMU_BENE " _
        & " END , " _
        & " Clause.CPTR_ID, CLAU_DESI, Clause.CLAU_ID " _
        & " FROM Clause LEFT JOIN Compteur ON Clause.CPTR_ID = Compteur.CPTR_ID "


    If Not strRecherche = "" Then strSQL = strSQL & " WHERE " & strRecherche
    If strTri <> "" Then strSQL = strSQL & " ORDER BY " & strTri & " " & strSens & IIf(Trim(strTri) = "CLAU_ID" Or Trim(strTri) = "Titre" Or Val(Trim(strTri)) = "1", "", " ,1 ASC")


    If recClauses.State<> adStateClosed Then recClauses.Close
    recClauses.Open strSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
    Set ListeClausesParAffaire = recClauses
    */
            #endregion

            #region vb6CodeListeClause
            /*
             Public Function ListeClauses(strSociete As String, _
                                            ByVal strTypeCompteur As String, _
                                            ByRef strNomsColonnes As String, _
                                            Optional ByVal strIdCompteur As String = "", _
                                            Optional ByVal strFiltre As String = "", _
                                            Optional ByVal strCritere As String = "", _
                                            Optional ByVal strTri As String = "CLAU_ID", _
                                            Optional ByVal strSens As String = "ASC" _
                                            ) As ADODB.Recordset

                Dim strSQL As String, strRecherche As String

                On Error GoTo Gestion_Err

                strSQL = ""
                strRecherche = Filtre(strFiltre, strSociete)

                Const strClauseSELECT_Compteur = "SELECT Oeuvre.CATE_OEUV_CODE, Oeuvre.OEUV_TITR, " _
                    & " CONVERT(char(10),Oeuvre.OEUV_DATE_SORT,103), Affaire.AFFA_TALE_NOM," _
                    & " Affaire.METI_CODE, Affaire.ACTI_CODE, Affaire.AFFA_ID, " _
                    & " Clause.CLAU_ID as ID, "

                Const strClauseSELECT_Toutes = "SELECT Oeuvre.CATE_OEUV_CODE, Oeuvre.OEUV_TITR, " _
                    & " CONVERT(char(10),Oeuvre.OEUV_DATE_SORT,103) as DateSortie, Affaire.AFFA_TALE_NOM, Affaire.METI_CODE, " _
                    & " Affaire.ACTI_CODE, Affaire.AFFA_ID,  Clause.CLAU_ID as ID,"

                Const strSelectionEntrees = "CPTR_CUMU_ENTR, CLAU_DECO_NOMB"
                Const strSelectionPassages = "(CPTR_CUMU_MONT_HERT + CPTR_CUMU_MONT_NHER) as CptPassages "
                Const strSelectionResultat = "CPTR_CUMU_BENE , CLAU_DECO_BENE, CPTR_CUMU_COUT"
                Const strSelectionCout = "CPTR_CUMU_COUT, CLAU_DESI, CLAU_TEXT "

                Const strClauseFROM = " FROM Clause LEFT JOIN Compteur ON Clause.CPTR_ID = Compteur.CPTR_ID LEFT JOIN " _
                    & " Affaire ON Clause.SOCI_CODE = Affaire.SOCI_CODE AND Clause.AFFA_ID = Affaire.AFFA_ID LEFT JOIN " _
                    & " Oeuvre ON Compteur.OEUV_ID = Oeuvre.OEUV_ID AND Affaire.OEUV_ID = Oeuvre.OEUV_ID "

                ' les 3 infos  doivent être données


                If strIdCompteur = "" Then
                    Select Case strTypeCompteur
                        Case STI_TYPE_COMPTEUR_ENTREES
                            strSQL = strClauseSELECT_Toutes & strSelectionEntrees & "," & strSelectionCout & strClauseFROM
                            strNomsColonnes = "^Catég.|<Titre oeuvre|^Sortie|<Talent|^Mét.|" & _
                                "^Acti.|>N° Aff.|>N° Clause|>Cpteurs Ent.|>Décpt. Ent."

                        Case STI_TYPE_COMPTEUR_PASSAGES
                            strSQL = strClauseSELECT_Toutes & strSelectionPassages & "," & strSelectionCout & strClauseFROM
                            strNomsColonnes = "^Catég.|<Titre oeuvre|^Sortie|<Talent|^Mét.|" & _
                                "^Acti.|>N° Aff.|>N° Clause|>Pass. cumuls"

                        Case STI_TYPE_COMPTEUR_RESULTATS
                            strSQL = strClauseSELECT_Toutes & strSelectionResultat & "," & strSelectionCout & strClauseFROM
                            strNomsColonnes = "^Catég.|<Titre oeuvre|^Sortie|<Talent|^Mét.|" & _
                                "^Acti.|>N° Aff.|>N° Clause|>Rés. Cpteur|>Rés. Décpt.|>CDF"
                        Case Else
                            ' il manque des paramètres : on renvoi un recordset sans enregisrement
                            strSQL = strClauseSELECT_Toutes & strSelectionEntrees & "," & strSelectionCout & strClauseFROM
                            strNomsColonnes = "^Catég.|<Titre oeuvre|^Sortie|<Talent|^Mét.|" & _
                                "^Acti.|>N° Aff.|>N° Clause|>Cpteurs Ent.|>Diff. Ent.|>CDF"
                            strIdCompteur = "0"
                    End Select
                Else
                    'strSQL = strClauseSELECT_Compteur & strSelectionEntrees & "," & strSelectionPassages & "," _
                        & strSelectionResultat & "," & strSelectionCout & strClauseFROM
                    'strNomsColonnes = "<Talent|<Mét.|<Acti.|<N° clause|^N° affaire|>Entrées|>Cpteurs Ent.|>Diff. Ent.|" & _
                        ">Mont. réf.|>Cpteurs rés.|>Diff. rés.|>Passages|>Cpteurs pass.|>Diff pass.|>CDF"

                    Select Case strTypeCompteur
                        Case STI_TYPE_COMPTEUR_ENTREES
                            strSQL = strClauseSELECT_Compteur & strSelectionEntrees & "," & strSelectionCout & strClauseFROM
                            strNomsColonnes = "^Catég.|<Titre oeuvre|^Sortie|<Talent|^Mét.|" & _
                                "^Acti.|>N° Aff.|>N° Clause|>Cpteurs Ent.|>Décpt. Ent."

                        Case STI_TYPE_COMPTEUR_PASSAGES
                            strSQL = strClauseSELECT_Compteur & strSelectionPassages & "," & strSelectionCout & strClauseFROM
                            strNomsColonnes = "^Catég.|<Titre oeuvre|^Sortie|<Talent|^Mét.|" & _
                                "^Acti.|>N° Aff.|>N° Clause|>Pass. cumuls"

                        Case STI_TYPE_COMPTEUR_RESULTATS
                            strSQL = strClauseSELECT_Compteur & strSelectionResultat & "," & strSelectionCout & strClauseFROM
                            strNomsColonnes = "^Catég.|<Titre oeuvre|^Sortie|<Talent|^Mét.|" & _
                                "^Acti.|>N° Aff.|>N° Clause|>Rés. Cpteur|>Rés. Décpt.|>CDF"
                        Case Else
                            ' il manque des paramètres : on renvoi un recordset sans enregisrement
                            strSQL = strClauseSELECT_Toutes & strSelectionEntrees & "," & strSelectionCout & strClauseFROM
                            strNomsColonnes = "^Catég.|<Titre oeuvre|^Sortie|<Talent|^Mét.|" & _
                                "^Acti.|>N° Aff.|>N° Clause|>Cpteurs Ent.|>Diff. Ent.|>CDF"
                            strIdCompteur = "0"
                    End Select

                End If

                strSQL = strSQL & " WHERE Clause.SOCI_CODE='" & strSociete & "'"
                If Not strRecherche = "" Then strSQL = strSQL & " AND " & strRecherche
                If Not strIdCompteur = "" Then strSQL = strSQL & " AND Clause.CPTR_ID = '" & strIdCompteur & "'"
                If Not strTypeCompteur = "" Then strSQL = strSQL & " AND Clause.TYCT_CODE = '" & strTypeCompteur & "'"
                If strTri <> "" Then strSQL = strSQL & " ORDER BY " & strTri & " " & strSens & IIf(Trim(strTri) = "CLAU_ID" Or Trim(strTri) = "Titre" Or Val(Trim(strTri)) = "1", "", " ,1 ASC")

                         */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMClause> listViewModel = new List<VMClause>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder();
                StringBuilder strSQLSort = new StringBuilder();

                strSQLSelect.AppendLine(" SELECT Oeuvre.CATE_OEUV_CODE, Oeuvre.OEUV_TITR, ");
                strSQLSelect.AppendLine(" Clause.TYCT_CODE, Clause.STCO_CODE, Clause.CLAU_TEXT, ");


                strSQLSelect.AppendLine(" CASE WHEN Clause.TYCT_CODE='ENT' THEN Compteur.CPTR_CUMU_ENTR ");
                strSQLSelect.AppendLine(" WHEN Clause.TYCT_CODE='PAS' THEN Compteur.CPTR_CUMU_HERT ");
                strSQLSelect.AppendLine(" ELSE Compteur.CPTR_CUMU_BENE END AS CUMUL, ");

                strSQLSelect.AppendLine(" Oeuvre.OEUV_DATE_SORT as OEUV_DATE_SORTIE, Affaire.AFFA_TALE_NOM, Affaire.METI_CODE,  ");
                strSQLSelect.AppendLine(" Affaire.ACTI_CODE, Affaire.AFFA_ID,  Clause.CLAU_ID, ");
                strSQLSelect.AppendLine(" Affaire.AFFA_CLAU_PCTG, Affaire.AFFA_VALI, Affaire.OEUV_ID, ");

                strSQLSelect.AppendLine(" Compteur.CPTR_CUMU_ENTR, CLAU_DECO_NOMB ,");
                strSQLSelect.AppendLine(" (CPTR_CUMU_MONT_HERT + CPTR_CUMU_MONT_NHER) as CptPassages  ,");
                strSQLSelect.AppendLine(" CPTR_CUMU_BENE , CLAU_DECO_BENE, CPTR_CUMU_COUT ,");
                // CPTR_CUMU_COUT et CLAU_TEXT retirées ici : déjà lues plus haut (doublons, interdits dans la sous-requête de LirePage)
                strSQLSelect.AppendLine(" Clause.CPTR_ID, CLAU_DESI,  ");

                strSQLSelect.AppendLine(" Clause.TYPE_REMU_CODE, Clause.CLAU_DATE_EFFE, Clause.STCL_CODE,");
                strSQLSelect.AppendLine(" CLAU_SEU1,CLAU_SEU2,CLAU_SEU3,CLAU_SEU4,CLAU_SEU5,CLAU_SEU6,CLAU_SEU7,CLAU_SEU8,");
                strSQLSelect.AppendLine(" CLAU_MON1,CLAU_MON2,CLAU_MON3,CLAU_MON4,CLAU_MON5,CLAU_MON6,CLAU_MON7,CLAU_MON8,");
                strSQLSelect.AppendLine(" CLAU_VUN1,CLAU_VUN2,CLAU_VUN3,CLAU_VUN4,CLAU_VUN5,CLAU_VUN6,CLAU_VUN7,CLAU_VUN8,");
                strSQLSelect.AppendLine(" CLAU_DATE_TERM,CLAU_COMM_TERM,CLAU_REGL_AUTO,CLAU_DATE_CREA,CLAU_OPER_CODE,CLAU_DATE_MODI,");
                strSQLSelect.AppendLine(" Affaire.AFFA_COMM_TAUX,Clause.SOCI_CODE,Affaire.TALE_ID, ");
                strSQLSelect.AppendLine(" CASE CLAUSE.STCL_CODE WHEN 'COU' THEN 'En cours' ElSE 'Terminée' END  AS CLAUSE_STATUT ");

                strSQLFrom.AppendLine(" FROM CLAUSE ");
                strSQLFrom.AppendLine(" LEFT JOIN Compteur ON Clause.CPTR_ID = Compteur.CPTR_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN Affaire ON Clause.SOCI_CODE = Affaire.SOCI_CODE AND Clause.AFFA_ID = Affaire.AFFA_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN Oeuvre ON Compteur.OEUV_ID = Oeuvre.OEUV_ID AND Affaire.OEUV_ID = Oeuvre.OEUV_ID ");

                // Where
                if (string.IsNullOrEmpty(critere.SocieteCode) == false)
                {
                    // Société séletcionnée dans la combo (SearchCriteria.cshtml)
                    strSQLWhere.AppendLine($" WHERE CLAUSE.SOCI_CODE = '{critere.SocieteCode}'");
                }
                else
                {
                    // Société de login
                    strSQLWhere.AppendLine($" WHERE CLAUSE.SOCI_CODE = '{SocieteCode}'");
                }

                if (string.IsNullOrEmpty(critere.CritereType) == false)
                {
                    // Type de compteur
                    strSQLWhere.AppendLine($" AND CLAUSE.TYCT_CODE = '{critere.CritereType}' ");
                }

                if (string.IsNullOrEmpty(critere.CritereSousType) == false)
                {
                    // Sous-Type de compteur
                    strSQLWhere.AppendLine($" AND CLAUSE.STCO_CODE = '{critere.CritereSousType}' ");
                }
                if (string.IsNullOrEmpty(critere.CritereEtat) == false)
                {
                    // Etat de la clause 'COUR' ou 'TERM'
                    strSQLWhere.AppendLine($" AND CLAUSE.STCL_CODE = '{critere.CritereEtat}' ");
                }

                if (critere.CritereItemId != null)
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListClause:
                            strSQLWhere.AppendLine($" AND CLAUSE.CLAU_ID = '{critere.CritereItemId}' ");
                            break;

                        case EnumListMode.ListClauseTalent:
                            strSQLWhere.AppendLine($" AND AFFAIRE.TALE_ID = '{critere.CritereItemId}' ");
                            break;

                        case EnumListMode.ListClauseContractant:
                            strSQLWhere.AppendLine($" AND AFFAIRE.AFFA_CONT_COUR_ID = '{critere.CritereItemId}' ");
                            break;

                        case EnumListMode.ListClauseAffaire:
                            strSQLWhere.AppendLine($" AND AFFAIRE.AFFA_ID = '{critere.CritereItemId}' ");
                            break;

                        case EnumListMode.ListClauseCompteur:
                            strSQLWhere.AppendLine($" AND Compteur.CPTR_ID = '{critere.CritereItemId}' ");
                            break;
                    }
                }

                // Gestion du tri
                // Where
                switch (critere.ListMode)
                {
                    case EnumListMode.ListClause:
                    case EnumListMode.ListClauseTalent:
                    case EnumListMode.ListClauseCompteur:
                    case EnumListMode.ListClauseContractant:
                        strSQLSort.AppendLine($" ORDER BY CATE_OEUV_CODE ASC ");
                        break;

                    case EnumListMode.ListClauseAffaire:
                    case EnumListMode.ListClauseAffaireNav:
                        // Pas de tri (reverse effectué 19/07/07 SST et MCA
                        break;
                }

                string sqlListe = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                DataSourceResult page = RequeteGrilleSql.LirePage<VMClause>(_context.Database, sqlListe, dsRequest, ColonnesGrille,
                    "Q.[CATE_OEUV_CODE] ASC", "CLAU_ID", "ASC");
                if (page != null)
                    return page;

                string sqlDb = $"{sqlListe} {strSQLSort.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMClause>(sqlDb).ToList();

                return RequeteGrilleSql.ResultatComplet(listViewModel, dsRequest);
            }
        }

        public VMModelStateError ControleSaisie(VMClause item)
        {
            VMModelStateError modelStateError = new VMModelStateError();

            using (EFDbContext _context = new EFDbContext())
            {
                /*
            5108  Le compteur doit avoir une oeuvre
            5109 -> L'oeuvre du compteur et de la clause doivent être identiques
            5111 -> La date de début d'effet doit être <= à la date du 1er compte du compteur de la clause
            5112 -> Le compteur doit être actif    
             
             */
                _serviceCompteurs = new ServiceCompteurs(CurrentUser);
                _serviceOeuvre = new ServiceOeuvre(CurrentUser);
                _serviceComptages = new ServiceComptages(CurrentUser);
                VMCompteur vmCompteur = new VMCompteur();
                VMOeuvre vmOeuvre = new VMOeuvre();
                if (item.TYCT_CODE != CST_Compteurs.STI_TYPE_COMPTEUR_RESULTATS)
                {
                    vmCompteur = _serviceCompteurs.Detail(item.CPTR_ID);
                    vmOeuvre = _serviceOeuvre.UneOeuvre(item.OEUV_ID);

                    if (vmCompteur.OEUV_ID == null)
                    {
                        modelStateError.FieldName = "Type Compteur";
                        modelStateError.FieldError = "Le compteur doit avoir une oeuvre";
                        return modelStateError;
                    }
                    if (vmCompteur.OEUV_ID != vmOeuvre.OEUV_ID)

                    {
                        modelStateError.FieldName = "Oeuvre ID";
                        modelStateError.FieldError = "L'oeuvre du compteur et de la clause doivent être identiques";
                        return modelStateError;
                    }
                    if (vmCompteur.CPTR_ACTI == CST_Compteurs.STI_STATUT_COMPTEUR_INACTIF)
                    {
                        modelStateError.FieldName = "Le champ CPTR_ACTI";
                        modelStateError.FieldError = "Le compteur doit être actif";
                        return modelStateError;
                    }
                }
                if (item.CPTR_ID != null)
                {
                    DateTime? dateDernierCompte = _serviceComptages.RecupDateDernierCompte(item.CPTR_ID);
                    if (dateDernierCompte != null
                      && item.CLAU_DATE_EFFE > dateDernierCompte) // comparer le dates
                    {
                        modelStateError.FieldName = "Date début d'effet";
                        modelStateError.FieldError = $"La date de début d'effet ({item.CLAU_DATE_EFFE.ToShortDate()}) doit être <= à la date du dernier compte du compteur de la clause ({dateDernierCompte.ToShortDate()})";
                        return modelStateError;
                    }
                }

            }
            return modelStateError;
        }


        public List<VMDataRule> ControleSaisieAvecForcage(VMClause item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();

            using (EFDbContext _context = new EFDbContext())
            {
                VMItemDeleted itemDeleted = null;


                //if (item.CLAU_DATE > DateTime.Today)
                //{
                //    modelStateErrorList.Add(new VMDataRule("Date d'échéance inférieure à la date du jour.\nConfirmez vous cette date ?"));
                //}



                return modelStateErrorList;
            }
        }

        public VMClause SaveClause(VMClause viewModel)
        {
            _serviceAffaire = new ServiceAffaire(CurrentUser);
            _serviceCompteurs = new ServiceCompteurs(CurrentUser);
            _serviceOeuvre = new ServiceOeuvre(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Set Char(1) Boolean Fields
                        viewModel.CLAU_REGL_AUTO = viewModel.CLAU_REGL_AUTO_BOOL.ToStrBool();

                        Clause model = null;
                        VMCompteur vmCompteur=new VMCompteur();
                        if (viewModel.CLAU_ID == 0)
                        {
                            if (viewModel.TYCT_CODE == CST_Compteurs.STI_TYPE_COMPTEUR_RESULTATS)
                            {
                                /*
                                   VMCompteur vmCompteur = new VMCompteur();
                                VMAffaire vmAffaire = new VMAffaire();
                                VMOeuvre vmOeuvre = new VMOeuvre();
                                */

                                VMAffaire vmAffaire = _serviceAffaire.GetAffaire(viewModel.AFFA_ID);
                                if (vmAffaire.OEUV_ID == null)
                                {
                                    vmCompteur.CATE_OEUV_CODE = vmAffaire.CATE_OEUV_CODE;
                                    vmCompteur.OEUV_ID = vmAffaire.OEUV_ID;
                                    vmCompteur.CPTR_TITR = vmAffaire.AFFA_LIBE;
                                    vmCompteur.CPTR_DATE_SORT = null;
                                }
                                else
                                {
                                    VMOeuvre vmOeuvre = _serviceOeuvre.UneOeuvre(vmAffaire.OEUV_ID);
                                    vmCompteur.CATE_OEUV_CODE = vmOeuvre.CATE_OEUV_CODE;
                                    vmCompteur.OEUV_ID = vmOeuvre.OEUV_ID;
                                    vmCompteur.CPTR_TITR = vmOeuvre.OEUV_TITR;
                                    vmCompteur.CPTR_DATE_SORT = vmOeuvre.OEUV_DATE_SORT;
                                }

                                vmCompteur.CPTR_APPE_COMP = CST_Compteurs.STI_STATUT_COMPTEUR_ACTIF;
                                vmCompteur.CPTR_APPE_COUT = CST_Compteurs.STI_STATUT_COMPTEUR_ACTIF;
                                vmCompteur.CPTR_CUMU_ENTR = 0;
                                vmCompteur.CPTR_CUMU_HERT = 0;
                                vmCompteur.CPTR_CUMU_MONT_HERT = 0;
                                vmCompteur.CPTR_CUMU_MONT_NHER = 0;
                                vmCompteur.CPTR_CUMU_NHER = 0;
                                vmCompteur.CPTR_CUMU_RESU = 0;
                                vmCompteur.CPTR_APPE_DATE = null;
                                vmCompteur.CPTR_DATE_DERN_CMPT = null;
                                //probleme foreign key 
                                vmCompteur.PERI_CODE = "1";
                                vmCompteur.CPTR_ACTI = CST_Compteurs.STI_STATUT_COMPTEUR_ACTIF;
                                vmCompteur.TYCT_CODE = viewModel.TYCT_CODE;
                                vmCompteur.STCO_CODE = viewModel.STCO_CODE;
                                vmCompteur.CPTR_DESI = viewModel.CLAU_DESI;
                                vmCompteur.CPTR_OPER_CODE = viewModel.CLAU_OPER_CODE;
                                vmCompteur.CPTR_DATE_CREA = DateTime.Now;
                                vmCompteur.CPTR_DATE_MODI = DateTime.Now;
                                //creation d'un compteur 
                                vmCompteur =_serviceCompteurs.SaveCompteur(vmCompteur);
                                //Ticket N° 151 du 22-01-2018 :Création Clause dans Affaire
                                viewModel.CPTR_ID = vmCompteur.CPTR_ID;
                            }
                            model = GetModelForInsert<VMClause, Clause>(_context, viewModel);
                            model.CLAU_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            model = GetModelForUpdate<VMClause, Clause>(_context, viewModel, item => item.CLAU_ID == viewModel.CLAU_ID);
                        }
                        model.CLAU_DATE_MODI = DateTime.Now;
                        model.CLAU_OPER_CODE = CurrentUser.UserLogin;

                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();


                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de CPTR_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Clause, VMClause>(model, viewModel);


                        //Commit de la transaction
                        dbContextTransaction.Commit();

                        return viewModel;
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

        public List<VMDataRule> ControleSuppression(VMClause item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            #region codeVb6
            /*
            */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                _serviceDecompte = new ServiceDecompte(CurrentUser);
                if (_serviceDecompte.HasAnyDecompte(item.CLAU_ID))
                {
                    modelStateErrorList.Add(new VMDataRule("Vous ne pouvez pas supprimer une clause ayant des décomptes"));
                }
                return modelStateErrorList;
            }
        }
        public VMClause Delete(VMClause item)
        {
            _serviceComptages = new ServiceComptages(CurrentUser);
            _serviceCompteurs = new ServiceCompteurs(CurrentUser);

            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string ChaineSQL = " DELETE FROM  Clause ";
                        ChaineSQL += $" WHERE CLAU_ID ={item.CLAU_ID}";
                        _context.Database.ExecuteSqlCommand(ChaineSQL);

                        //delete compte compteur si le type compteur est resultat
                        if (item.TYCT_CODE == CST_Compteurs.STI_TYPE_COMPTEUR_RESULTATS)
                        {
                            _serviceComptages.Delete(_context, item.CPTR_ID);
                            _serviceCompteurs.Delete(_context, item.CPTR_ID);
                        }

                        // Valider la transaction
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

        public VMClause GetClause(decimal idClause)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Clause model = _context.Clause.FirstOrDefault(c => c.CLAU_ID == idClause);
                VMClause viewModel = _mappingContext.GetViewModel<Clause, VMClause>(model);
                return viewModel;
            }
        }

        public bool AffairePossedeClausesNonTerminees(decimal idAffaire)
        {
            /*
Public Function ClausesNonTerminees(ByVal idAffaire As String) As Boolean
'   renvoi true si aucune clause terminée pour une affaire
    Dim recCNT As New ADODB.Recordset
    Dim strSQL As String
    
    On Error GoTo Gestion_Err
    
    strSQL = ""
    strSQL = "SELECT Clause.CLAU_ID FROM Clause Where AFFA_ID=" & idAffaire _
            & " AND SOCI_CODE='" & gCodeSociete & "' AND NOT STCL_CODE='" & STI_STATUT_CLAUSE_TERMINE & "'"
    
    recCNT.Open strSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
    If recCNT.RecordCount = 0 Then ClausesNonTerminees = False Else ClausesNonTerminees = True
 */

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Clause.Any(c => c.AFFA_ID == idAffaire && c.SOCI_CODE == SocieteCode
                 && c.STCL_CODE != CST_Common.STI_STATUT_CLAUSE_TERMINE);
            }
        }

        public VMClauseCumul ClauseCumuls(decimal idClause)
        {
            VMClause item = GetClause(idClause);

            VMClauseCumul vmClauseCumul = new VMClauseCumul();

            _serviceCompteurs = new ServiceCompteurs(CurrentUser);
            _serviceDecompte = new ServiceDecompte(CurrentUser);
            _serviceComptages = new ServiceComptages(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                VMCompteur vmCompteur = _serviceCompteurs.Detail(item.CPTR_ID);
                // tDecompte = cDecompte.UnDecompte(TesterChaineVide(strIdClause, "0"), cDecompte.DernierDecompte(TesterChaineVide(strIdClause, "0")))
                decimal? rangDecimal = _serviceDecompte.RecupDernierClauseDecompte(_context, item.CLAU_ID)?.DECO_RANG ;
                VMDecompte vmDecompte = _serviceDecompte.GetDecompte(idClause, rangDecimal.GetDecimalValue());
                VMComptage vmcompte = _serviceComptages.UnCompte(item.CPTR_ID, vmDecompte?.CMPT_RANG);


            List<VMType_Compteur> listType = _serviceTabRef.LoadTabRefFromDataStore<VMType_Compteur>();
            List<VMSous_Type_Compteur> listSousType = _serviceTabRef.LoadTabRefFromDataStore<VMSous_Type_Compteur>();

            vmClauseCumul.NumCompteur = item.CPTR_ID.ToString();
            vmClauseCumul.TypeCompteur = listType.FirstOrDefault(c => c.TYCT_CODE == vmCompteur.TYCT_CODE)?.TYCT_LIBE;
            vmClauseCumul.SousTypeCompteur = listSousType.FirstOrDefault(c => c.STCO_CODE == vmCompteur.STCO_CODE)?.STCO_LIBE;
            vmClauseCumul.Designation = item.CLAU_DESI;
            vmClauseCumul.DecompteDate = vmDecompte?.DECO_DATE;
            vmClauseCumul.DecompteEntrees = vmcompte?.CMPT_ENTR;
            vmClauseCumul.DecompteResultat = vmcompte?.CMPT_BENE;
            vmClauseCumul.ClauseRemunerationCumulee = item.CLAU_DECO_REMU_APPE + item.CLAU_DECO_REMU_TALE;
            vmClauseCumul.ClauseCommissionCumulee = item.CLAU_DECO_COMM_APPE + item.CLAU_DECO_COMM_MONT;
            vmClauseCumul.CompteurDate = vmCompteur.CPTR_DATE_DERN_CMPT;
            vmClauseCumul.CompteurEntrees = vmCompteur.CPTR_CUMU_ENTR;
            vmClauseCumul.CompteurHertz = vmCompteur.CPTR_CUMU_HERT;
            vmClauseCumul.CompteurMontantHertz = vmCompteur.CPTR_CUMU_MONT_HERT;
            vmClauseCumul.CompteurNonHertz = vmCompteur.CPTR_CUMU_NHER;
            vmClauseCumul.CompteurMontantNonHertz = vmCompteur.CPTR_CUMU_MONT_NHER;
            vmClauseCumul.CompteurResultat = vmCompteur.CPTR_CUMU_BENE;

            return vmClauseCumul;
            }

        }

        public VMClause MAJClauseFromDernierDecompte(EFDbContext _context,decimal idClause)
        {
            #region
            /*
          Private Function MiseAJourClause(ByVal strIdClause As String, ByVal strRang As String)
    Dim strSQL As String
    Dim cClause As New STIclausePourcentage
    Dim tClause As Clause
    Dim recDeco As New ADODB.Recordset
    Dim cDeco As New STIdecompte
    Dim tDeco As Decompte
    Dim strDernierRang As String

    On Error GoTo Gestion_Err

    If strIdClause = "" Then strIdClause = "0"
    strSQL = "SELECT DECO_RANG FROM Decompte WHERE CLAU_ID=" & strIdClause _
            & " AND DECO_RANG IN (SELECT MAX(DECO_RANG) FROM Decompte WHERE CLAU_ID=" & strIdClause & " ) "

    With recDeco

        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open strSQL, cn, adOpenForwardOnly, adLockReadOnly, adCmdText

        tClause = cClause.UneClause(strIdClause)
        If .RecordCount = 0 Then
            ' il n'y a plus de décompte, on remet les cumuls à zéro
            tClause.DecompteRang = 0                
            tClause.DecompteDate = Null             
            tClause.DecompteNombre = 0                         
            tClause.DecompteBase = 0                
            tClause.DecompteReference = 0           
            tClause.DecompteBenefice = 0            
            tClause.DecompteRemuAppel = 0           
            tClause.DecompteRemuTalent = 0          
            tClause.DecompteCommissionAppel = 0     
        Else
            .MoveFirst
            strDernierRang = !DECO_RANG
            ' on duplique les infos du dernier décompte
            tDeco = cDeco.UnDecompte(strIdClause, strDernierRang)
            tClause.DecompteRang = tDeco.Rang
         **   tClause.DecompteDate = tDeco.Date
            tClause.DecompteNombre = tDeco.Nombre
            tClause.DecompteBase = tDeco.Base
            tClause.DecompteReference = tDeco.Reference
        **    tClause.DecompteBenefice = tDeco.Benefice
            tClause.DecompteRemuAppel = tDeco.RemunerationAppel
            tClause.DecompteRemuTalent = tDeco.RemunerationTalent
            tClause.DecompteCommissionAppel = tDeco.CommissionAppel
            tClause.DecompteCommissionMontant = tDeco.MontantCommission
        End If
        Call cClause.ModifClause(tClause)
    End With

         */
            #endregion
            _serviceDecompte = new ServiceDecompte(CurrentUser);
            VMDecompte dernierDecompte = _serviceDecompte.RecupDernierClauseDecompte(_context,idClause);
            VMClause uneClause = GetClause(idClause);

            if (dernierDecompte == null)
            {
                uneClause.CLAU_DECO_RANG = 0;
                uneClause.CLAU_DECO_DATE        = null;
                uneClause.CLAU_DECO_NOMB        = 0;
                uneClause.CLAU_DECO_BASE        = 0;
                uneClause.CLAU_DECO_REFE        = 0;
                uneClause.CLAU_DECO_BENE        = 0;
                uneClause.CLAU_DECO_REMU_APPE = 0;
                uneClause.CLAU_DECO_REMU_TALE = 0;
                uneClause.CLAU_DECO_COMM_MONT = 0;
                uneClause.CLAU_DECO_COMM_APPE = 0;

            }
            else
            {
                #region
                /*
                  Else
            .MoveFirst
            strDernierRang = !DECO_RANG
            ' on duplique les infos du dernier décompte
            tDeco = cDeco.UnDecompte(strIdClause, strDernierRang)
            tClause.DecompteRang = tDeco.Rang
         **   tClause.DecompteDate = tDeco.Date
            tClause.DecompteNombre = tDeco.Nombre
            tClause.DecompteBase = tDeco.Base
            tClause.DecompteReference = tDeco.Reference
        **    tClause.DecompteBenefice = tDeco.Benefice
            tClause.DecompteRemuAppel = tDeco.RemunerationAppel
            tClause.DecompteRemuTalent = tDeco.RemunerationTalent
            tClause.DecompteCommissionAppel = tDeco.CommissionAppel
            tClause.DecompteCommissionMontant = tDeco.MontantCommission
               dernierDecompte  */
                #endregion
                decimal dernierRang = dernierDecompte.DECO_RANG;
                uneClause.CLAU_DECO_RANG = dernierDecompte.DECO_RANG;
                uneClause.CLAU_DECO_DATE = dernierDecompte.DECO_DATE ;
                uneClause.CLAU_DECO_NOMB =dernierDecompte.DECO_NOMB;
                uneClause.CLAU_DECO_BASE =dernierDecompte.DECO_BASE;
                uneClause.CLAU_DECO_REFE =dernierDecompte.DECO_REFE;
                uneClause.CLAU_DECO_BENE = dernierDecompte.DECO_BENE;
                uneClause.CLAU_DECO_REMU_APPE =dernierDecompte.DECO_REMU_APPE;
                uneClause.CLAU_DECO_REMU_TALE =dernierDecompte.DECO_REMU_TALE;
                uneClause.CLAU_DECO_COMM_MONT =dernierDecompte.DECO_COMM_MONT;
                uneClause.CLAU_DECO_COMM_APPE = dernierDecompte.DECO_COMM_APPE;
            }
            VMClause clauseMAJ = SaveClause(uneClause);
            return clauseMAJ;
        }
    }
}