using Kendo.Mvc;
using Kendo.Mvc.UI;
using LinqKit;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Clauses;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Contrats;
using Ngdm.App.Business.Cv;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.GDA;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Plannings;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Talents;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Business;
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
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Affaires
{
    public class ServiceAffaire : ServiceBase
    {

        MappingContext<AutoMapperAffaireConfig> _mappingContext = null;
        MappingContext<AutoMapperAffaireListConfig> _mappingContextList = null;
        private ServiceTabRef _serviceTabRef = null;
        private ServiceTalent _serviceTalent = null;
        private ServiceCommun _serviceService = null;
        private ServiceOeuvre _serviceOeuvre = null;
        private ServiceReferenceCv _serviceReferenceCv = null;
        private ServiceContractant _serviceContractant = null;
        private ServiceEcheance _serviceEcheance = null;
        private ServiceMandat _serviceMandat = null;
        private ServiceFusion _serviceFusion = null;
        private ServicePlanning _servicePlanning = null;
        private ServiceDossierArchive _serviceDossierArchive = null;
        public ServiceAffaire(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperAffaireConfig>(SocieteCode);
            _mappingContextList = new MappingContext<AutoMapperAffaireListConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
            _serviceTalent = new ServiceTalent(CurrentUser);
            _serviceService = new ServiceCommun(CurrentUser);
            _serviceOeuvre = new ServiceOeuvre(CurrentUser);
            _serviceReferenceCv = new ServiceReferenceCv(CurrentUser);
            _serviceContractant = new ServiceContractant(CurrentUser);
            _serviceEcheance = new ServiceEcheance(CurrentUser);
            _serviceMandat = new ServiceMandat(CurrentUser);
            _servicePlanning = new ServicePlanning(CurrentUser);
            _serviceDossierArchive = new ServiceDossierArchive(CurrentUser);
        }

        public List<VMAffaire> Liste(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            using (EFDbContext _context = new EFDbContext())
            {

                List<VMAffaire> listViewModel = new List<VMAffaire>();
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");


                FilterDescriptor filter = dsRequest.GetFilterByFieldName("AFFA_LIBE");
                string strRecherche = "";
                if (filter != null)
                {
                    strRecherche = FiltreAffaire(filter.Value.GetStringValue(), "libelle");
                    dsRequest.RemoveFilter(filter);
                }

                StringBuilder strSQLOrderBY = new StringBuilder(" ORDER BY  ");
                strSQLSelect.AppendLine("SELECT AFFAIRE.AFFA_ID, Affaire.CATE_OEUV_CODE , ");
                strSQLSelect.AppendLine(" case Affaire.AFFA_PROL  when 'O' then 'P' ELSE '' end AS AFFA_PROL,");
                strSQLSelect.AppendLine(" AFFA_LIBE, AFFA_TALE_NOM, AFFAIRE.ACTI_CODE, Affaire.METI_CODE, ");
                strSQLSelect.AppendLine(" AFFA_CONT_ORIG_ID, AFFA_CONT_NOM, AFFA_CONT_COUR_ID, AFFA_AGIN_COUR_COD1, ");
                strSQLSelect.AppendLine(" AFFA_AGIN_ORIG_COD1, AFFA_AGIN_ORIG_COD2, AFFA_AGIN_ORIG_COD3, ");
                strSQLSelect.AppendLine(" AFFA_CONT_SUBR_ID, ");




                strSQLSelect.AppendLine(" AFFA_TYPE_CLOT, AFFA_COMM_MODE, AFFA_CLAU_PCTG, AFFA_PREV_GLOB, ");
                strSQLSelect.AppendLine(" case AFFA_TALE_DCD when 'O' then 'dc' end AS AFFA_TALE_DCD, ");
                strSQLSelect.AppendLine(" AFFA_AGIN_COUR_COD2, AFFA_AGIN_COUR_COD3, AFFA_AGEX_COUR_CODE, ");
                strSQLSelect.AppendLine(" Affaire.OEUV_ID, Oeuvre.OEUV_TITR, Affaire.MONN_CODE, AFFA_PREV_DEVI, ");
                strSQLSelect.AppendLine(" Affaire.AFFA_TERM_DATE, Affaire.AFFA_TERM_TEXT, ");
                strSQLSelect.AppendLine(" ASSI_CODE, AFFAIRE.COMP_CODE, ");
                strSQLSelect.AppendLine(" PRES_CODE, AFFA_OPER_CODE, AFFA_DATE_MODI, AFFA_ROLE_TENU, ");
                strSQLSelect.AppendLine(" AFFA_CTRT_INTE, Affaire.SOCI_CODE, AFFA_VALI, AFFA_DATE_CREA, ");
                // AFFA_COMM_MODE est déjà dans le SELECT plus haut : un doublon empêche l'utilisation en sous-requête
                strSQLSelect.AppendLine(" AFFA_COMM_TAUX, AFFAIRE.TALE_ID, AFFA_DATE_FIN_DROI, ");
                // champs oeuvre - begin
                strSQLSelect.AppendLine(" Oeuvre.OEUV_REAL, Oeuvre.OEUV_AUTE, Oeuvre.CHAI_CODE, Oeuvre.OEUV_ADAP ,Oeuvre.OEUV_COAU, ");
                strSQLSelect.AppendLine(" Oeuvre.OEUV_DATE_SORT, Oeuvre.OEUV_ANNE, Oeuvre.OEUV_TEXT_LIBR, Oeuvre.OEUV_REGR ");
                // champs oeuvre - end
                strSQLSelect.AppendLine(" ,AFFA_MG_INDEX ");
                strSQLFrom.AppendLine("FROM Affaire LEFT JOIN Oeuvre on Affaire.OEUV_ID = Oeuvre.OEUV_ID ");


                if (critere.ListMode != EnumListMode.ListAffaireAgent)
                {  // champs dossier archive - begin
                    strSQLSelect.AppendLine(" , Dossier_Archive_Aff.DOSS_ARCH_STAT, Dossier_Archive_Aff.DOSS_RANG_STAT, ");
                    // champs  dossier archive - end


                    strSQLSelect.AppendLine(" Categorie_Oeuvre.CATE_OEUV_WEB, Categorie_Oeuvre.CATE_OEUV_GEST, Categorie_Oeuvre.CATE_OEUV_TYPE ");

                    strSQLFrom.AppendLine(" LEFT JOIN Categorie_Oeuvre on Categorie_Oeuvre.CATE_OEUV_CODE = Affaire.CATE_OEUV_CODE ");
                    strSQLFrom.AppendLine(" LEFT JOIN (SELECT DISTINCT SOCI_CODE, DOSS_TYPE, DOSS_AFFA_ID,Dossier_Archive.DOSS_ARCH_STAT, Dossier_Archive.DOSS_RANG_STAT FROM Dossier_Archive )AS Dossier_Archive_Aff on Dossier_Archive_Aff.DOSS_AFFA_ID = Affaire.AFFA_ID  ");
                    strSQLFrom.AppendLine(" AND Dossier_Archive_Aff.DOSS_TYPE  = 'AFF' ");
                    //ticket 159
                    strSQLFrom.AppendLine("   and Dossier_Archive_Aff.SOCI_CODE = Affaire.SOCI_CODE ");

                }

                if (string.IsNullOrEmpty(critere.CritereFacturation) == false ||
                   string.IsNullOrEmpty(critere.CritereSelection) == false)
                {
                    strSQLFrom.AppendLine(" LEFT JOIN Echeance on Affaire.AFFA_ID = Echeance.AFFA_ID and affaire.soci_code = echeance.soci_code ");
                }


                strSQLWhere.AppendLine(critere.ToSqlClause<VMAffaire>());

                if (string.IsNullOrEmpty(SocieteCode) == false)
                {
                    strSQLWhere.AppendLine($" AND AFFAIRE.SOCI_CODE = '{SocieteCode}' ");
                }
                if (string.IsNullOrEmpty(strRecherche) == false)
                {
                    strSQLWhere.AppendLine($" AND  {strRecherche} ");
                }

                if (critere.CritereItemId != null)
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListAffaireMgOeuvre:
                            strSQLWhere.AppendLine($" AND Affaire.OEUV_ID = {critere.CritereItemId} ");
                            break;

                        case EnumListMode.ListAffairePrcOeuvre:
                            strSQLWhere.AppendLine($" AND Affaire.OEUV_ID = {critere.CritereItemId} ");
                            strSQLWhere.AppendLine("AND  AFFA_CLAU_PCTG = 'O' ");
                            break;

                        case EnumListMode.ListAffaireTalent:
                        case EnumListMode.Selector_AffairePlanning:
                        case EnumListMode.Selector_AffaireTalentCV:
                        case EnumListMode.MvvmSelector_Affaire:
                            strSQLWhere.AppendLine($" AND TALE_ID = {critere.CritereItemId} ");
                            break;

                        case EnumListMode.ListAffaireContractant:
                            strSQLWhere.AppendLine($" AND ");
                            strSQLWhere.AppendLine($" ( ");
                            strSQLWhere.AppendLine($"   AFFA_CONT_ORIG_ID = {critere.CritereItemId} ");
                            strSQLWhere.AppendLine($"   OR AFFA_CONT_COUR_ID = {critere.CritereItemId} ");
                            strSQLWhere.AppendLine($"   OR AFFA_CONT_SUBR_ID = {critere.CritereItemId} ");
                            strSQLWhere.AppendLine($"   OR AFFAIRE.AFFA_ID + AFFAIRE.soci_code");
                            strSQLWhere.AppendLine($"     IN  ");
                            strSQLWhere.AppendLine($"       (    ");
                            strSQLWhere.AppendLine($"         SELECT ");
                            strSQLWhere.AppendLine($"             AFFA_ID + soci_code ");
                            strSQLWhere.AppendLine($"         FROM  ");
                            strSQLWhere.AppendLine($"             Historique_Contractant_Affaire ");
                            strSQLWhere.AppendLine($"         WHERE ");
                            strSQLWhere.AppendLine($"             HCAF_CONT_COUR_ID = {critere.CritereItemId} ");
                            strSQLWhere.AppendLine($"             OR HCAF_CONT_SUBR_ID = {critere.CritereItemId} ");
                            strSQLWhere.AppendLine($"       )      ");
                            strSQLWhere.AppendLine($"  )  ");
                            break;

                        case EnumListMode.ListAffaireAgent:
                            strSQLWhere.AppendLine($"   AND ");
                            strSQLWhere.AppendLine($"       (     ");
                            strSQLWhere.AppendLine($"               AFFA_AGIN_ORIG_COD1 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"            OR AFFA_AGIN_ORIG_COD2 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"            OR AFFA_AGIN_ORIG_COD3 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"            OR AFFA_AGIN_COUR_COD1 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"            OR AFFA_AGIN_COUR_COD2 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"            OR AFFA_AGIN_COUR_COD3 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"            OR AFFA_AGEX_ORIG_CODE = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"            OR AFFA_AGEX_COUR_CODE = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine("        )  ");
                            break;
                    }
                }
                if (string.IsNullOrEmpty(critere.CritereFacturation) == false ||
                    string.IsNullOrEmpty(critere.CritereSelection) == false)
                {
                    if (string.IsNullOrEmpty(critere.CritereFacturation) == false)
                        strSQLWhere.AppendLine($" AND ( ECHE_FACO_NUME = '{critere.CritereFacturation.GetDecimalValue()}' OR  ECHE_FACO_NUME = '{critere.CritereFacturation.GetDecimalValue()}*' ) ");
                    else
                        strSQLWhere.AppendLine($" AND ( ECHE_FARE_NUME = '{critere.CritereSelection.GetDecimalValue()}' OR  ECHE_FARE_NUME = '{critere.CritereSelection.GetDecimalValue()}*' ) ");
                }
                strSQLOrderBY.AppendLine(" AFFA_DATE_CREA desc  ");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLOrderBY.ToString()}";
                if (critere.CriterePage != null && critere.CriterePageSize != null)
                {
                    // Pagination, tri et filtres de colonne faits par SQL Server :
                    // seules les lignes de la page demandée sont lues (avant : toute la table, deux fois)
                    AffaireRequeteSql requete;
                    if (!AffaireRequeteSql.TryCreer(dsRequest, out requete))
                        throw new InvalidOperationException("Tri ou filtre de la liste des affaires non traduisible en SQL");

                    int taillePage = Math.Max(1, critere.CriterePageSize.Value);
                    int numeroPage = Math.Max(1, critere.CriterePage.Value);
                    string sqlSousRequete = $" FROM ( {strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} ) AS Q {requete.Where} ";

                    critere.CritereTotalPage = _context.Database.SqlQuery<int>($"SELECT COUNT(*) {sqlSousRequete}", requete.CreerParametres()).Single();
                    listViewModel = _context.Database.SqlQuery<VMAffaire>(
                        $"SELECT Q.* {sqlSousRequete} ORDER BY {requete.OrderBy} OFFSET {(numeroPage - 1) * taillePage} ROWS FETCH NEXT {taillePage} ROWS ONLY",
                        requete.CreerParametres()).ToList();
                }
                else
                {
                    listViewModel = _context.Database.SqlQuery<VMAffaire>(sqlDb).ToList();
                }
                #region filtreFacture
                /*  SST & FJR 07/04/2015 avec paramètre facture 
                   et calcul Chiffre d'affaire A implémenter dans les futurs modules
                   apparemment batchFacture, module reprise
                  

                If NoFactureComm <> "" Or NoFactureTal <> "" Then
                    strSQL = strSQL & " LEFT JOIN Echeance on Affaire.AFFA_ID = Echeance.AFFA_ID and affaire.soci_code = echeance.soci_code "
                End If

                        If NoFactureComm <> "" Or NoFactureTal <> "" Then
                    If NoFactureComm <> "" Then
                        strSQL = strSQL & " AND ECHE_FACO_NUME = '" & NoFactureComm & "' OR  ECHE_FACO_NUME = '" & NoFactureComm & "*'"
                    Else
                        strSQL = strSQL & " AND ECHE_FARE_NUME = '" & NoFactureTal & "' OR  ECHE_FARE_NUME = '" & NoFactureTal & "*'"
                    End If
                End If

                ' calcul du total CA prévisionnel global
                strSQLtotal = ""
                strSQLtotal = "select sum(AFFA_PREV_GLOB) as TotalEstime from Affaire "
                If NoFactureComm <> "" Or NoFactureTal <> "" Then
                    strSQLtotal = strSQLtotal & " LEFT JOIN Echeance on Affaire.AFFA_ID = Echeance.AFFA_ID and affaire.soci_code = echeance.soci_code "
                End If
                strSQLtotal = strSQLtotal & " Where " & " " & strRecherche & " and Affaire.SOCI_CODE='" & strSociete & "'"
                ' recherche sur contractant
                If strContractant <> "" Then _
                    strSQLtotal = strSQLtotal & " AND AFFA_CONT_COUR_ID in (SELECT CONT_ID FROM Contractant " _
                                    & " WHERE CONT_NOM like '" & RemplaceCarGeneric(strContractant) & "')"
                ' recherche sur talent
                If strTalent <> "" Then _
                    strSQLtotal = strSQLtotal & " AND AFFAIRE.TALE_ID in (SELECT TALE_ID FROM Talent " _
                                    & " WHERE TALE_PSEU_NOM like '" & RemplaceCarGeneric(strTalent) & "')"


                If IdOeuvre <> "" Then strSQLtotal = strSQLtotal & " AND OEUV_ID=" & IdOeuvre
                If IdTalent <> "" Then strSQLtotal = strSQLtotal & " AND TALE_ID=" & IdTalent
                If IdContractant <> "" Then _
                    strSQLtotal = strSQLtotal & " AND (AFFA_CONT_ORIG_ID=" & IdContractant & " OR AFFA_CONT_COUR_ID=" _
                            & IdContractant & " OR AFFA_CONT_SUBR_ID=" & IdContractant & " OR AFFAIRE.AFFA_ID + AFFAIRE.soci_code IN " _
                            & "(SELECT AFFA_ID + soci_code FROM Historique_Contractant_Affaire WHERE HCAF_CONT_COUR_ID=" _
                            & IdContractant & " OR HCAF_CONT_SUBR_ID=" & IdContractant & "))"


                If idAgent <> "" Then strSQLtotal = strSQLtotal & " AND (AFFA_AGIN_ORIG_COD1='" & idAgent _
                        & "' OR AFFA_AGIN_ORIG_COD2='" & idAgent _
                        & "' OR AFFA_AGIN_ORIG_COD3='" & idAgent _
                        & "' OR AFFA_AGIN_COUR_COD1='" & idAgent _
                        & "' OR AFFA_AGIN_COUR_COD2='" & idAgent _
                        & "' OR AFFA_AGIN_COUR_COD3='" & idAgent _
                        & "' OR AFFA_AGEX_ORIG_CODE='" & idAgent _
                        & "' OR AFFA_AGEX_COUR_CODE='" & idAgent _
                        & "')"

                If NoFactureComm <> "" Or NoFactureTal <> "" Then
                    If NoFactureComm <> "" Then
                        strSQLtotal = strSQLtotal & " AND ECHE_FACO_NUME = '" & NoFactureComm & "' OR  ECHE_FACO_NUME = '" & NoFactureComm & "*'"
                    Else
                        strSQLtotal = strSQLtotal & " AND ECHE_FARE_NUME = '" & NoFactureTal & "' OR  ECHE_FARE_NUME = '" & NoFactureTal & "*'"
                    End If
                End If

        */
                #endregion
                return listViewModel;
            }
        }

        private string FiltreAffaire(string strTexte, string strCritere)
        {
            string strFind = "";
            if (!string.IsNullOrEmpty(strTexte))
            {
                if (strCritere == "libelle")
                {
                    strFind += " ( " + ("Affaire.AFFA_LIBE").ElimineAccentSQL() + " like '%" + strTexte.FormatSql().ElimineAccents() + "%' )";
                }
            }
            return strFind;
        }
        public DateTime? SetDateSortieOeuvre(decimal idOeuvre)
        {
            DateTime? dt = null;
            VMOeuvre vmOeuv = _serviceOeuvre.UneOeuvre(idOeuvre);
            if (vmOeuv != null)
                dt = vmOeuv.OEUV_DATE_SORT;
            return dt;
        }

        public DateTime? SetDateContrat(decimal idAffaire)
        {
            DateTime? dt = null;
            ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
            VMContrat vmContrat = _serviceContrat.GetContrat(idAffaire, CST_Contrats.STI_TYPE_CONTRAT_CONTRAT);
            if (vmContrat != null)
            {
                dt = vmContrat.COTR_DATE_DOCU;
            }
            return dt;
        }

        public List<VMSelectItem> ListAffaireByIdAffaireIdContractantIdTalant(string idAffaireDebut, string idAffaireFin, string idContractant, string idTalent, string idOeuvre)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLQuery = new StringBuilder();
                strSQLQuery.AppendLine("SELECT distinct CONVERT(VARCHAR,ECHEANCE.AFFA_ID) AS ItemCode, NULL AS ItemLabel from ECHEANCE ");

                if (!string.IsNullOrEmpty(idOeuvre) && idOeuvre != "0")
                {
                    strSQLQuery.AppendLine(" LEFT JOIN AFFAIRE ON AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE ");
                    strSQLQuery.AppendLine("AND AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID ");
                }
                strSQLQuery.AppendLine(" WHERE ");
                if (!string.IsNullOrEmpty(idAffaireDebut) && idAffaireDebut != "0" && !string.IsNullOrEmpty(idAffaireFin) && idAffaireFin != "0")
                {
                    strSQLQuery.AppendLine($" ECHEANCE.AFFA_ID >= '{idAffaireDebut}' ");
                    strSQLQuery.AppendLine($"AND ECHEANCE.AFFA_ID <= '{idAffaireFin}' AND ");
                }
                if (!string.IsNullOrEmpty(idContractant) && idContractant != "0")
                {
                    strSQLQuery.AppendLine($" ECHEANCE.CONT_ID = '{idAffaireDebut}' AND ");
                }
                if (!string.IsNullOrEmpty(idTalent) && idTalent != "0")
                {
                    strSQLQuery.AppendLine($" ECHEANCE.TALE_ID = '{idTalent}' AND ECHEANCE.SOCI_CODE='{SocieteCode}' AND ");
                }
                if (!string.IsNullOrEmpty(idOeuvre) && idOeuvre != "0")
                {
                    strSQLQuery.AppendLine($" AFFAIRE.OEUV_ID = '{idOeuvre}' AND ");
                }
                strSQLQuery.AppendLine($" ECHEANCE.SOCI_CODE = '{SocieteCode }' ");
                strSQLQuery.AppendLine($" ORDER BY ItemCode");
                string sqlDb = $"{strSQLQuery.ToString()}";
                List<VMSelectItem> lstViewModel = _context.Database.SqlQuery<VMSelectItem>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public List<VMSelectItem> ListAffaireByIdTalent(decimal idTalent, string sociCode)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLQuery = new StringBuilder();
                strSQLQuery.AppendLine(" SELECT ");
                strSQLQuery.AppendLine("    CONVERT(VARCHAR, AFFA_ID) AS ItemCode, AFFA_Libe AS ItemLabel ");
                strSQLQuery.AppendLine("    FROM Affaire ");
                strSQLQuery.AppendLine("    INNER JOIN Talent ON Affaire.SOCI_CODE = Talent.SOCI_CODE ");
                strSQLQuery.AppendLine("    AND Affaire.TALE_ID = Talent.TALE_ID ");
                strSQLQuery.AppendLine(" WHERE ");
                strSQLQuery.AppendLine($"   Affaire.TALE_ID = '{idTalent}' AND Affaire.SOCI_CODE='{sociCode}'  ");
                strSQLQuery.AppendLine($"   ORDER BY AFFA_ID");
                string sqlDb = $"{strSQLQuery.ToString()}";
                List<VMSelectItem> lstViewModel = _context.Database.SqlQuery<VMSelectItem>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public string GetAffaireLibelle(decimal id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Affaire.FirstOrDefault(a => a.AFFA_ID == id && a.SOCI_CODE == SocieteCode)?.AFFA_LIBE;
            }
        }

        public VMAffaire GetAffaire(decimal? id, bool loadExtraData = false)
        {
            if (id == 0 || id == null)
                return new VMAffaire()
                {
                    SOCI_CODE = SocieteCode,
                    AFFA_DATE_CREA = DateTime.Now,
                    AFFA_DATE_MODI = DateTime.Now,
                    AFFA_OPER_CODE = CurrentUser.UserLogin,
                    AFFA_COMM_TAUX = 10,
                    ANNEE_CV = -1,
                    AFFA_TYPE_CLOT = "",  // NBA et SST 10/04/208 bloque l'ouverture depuis vb6 des ffaires crées depuis web
                    ANNEE_FIN_CV = -1,
                    DOSS_ARCHIVE = new VMDossier_Archive(),
                };

            using (EFDbContext _context = new EFDbContext())
            {
                VMAffaire viewModel = new VMAffaire();
                Affaire model = _context.Affaire.FirstOrDefault(A => A.AFFA_ID == id && A.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Affaire, VMAffaire>(model);
                    viewModel.ANNEE_CV = -1;
                    viewModel.ANNEE_FIN_CV = -1;

                }

                if (loadExtraData && viewModel.IsNewAffaire == false)
                {
                    // Définir le statut des échéances car trés important pour les
                    // règles de cinématique d'écranb en MVVM
                    // surtout pour autoriser ou pas l'action terminer
                    viewModel.AFFA_ECHE_EXIST = _serviceEcheance.EcheanceExiste(viewModel.AFFA_ID);
                    viewModel.AFFA_ECHE_RELANCABLE_EXIST = _serviceEcheance.EcheanceRelancableExiste(viewModel.AFFA_ID);
                    viewModel.AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST = _serviceEcheance.EcheanceRelancableNonSoldeExiste(viewModel.AFFA_ID);
                    ServiceClauses serviceClause = new ServiceClauses(CurrentUser);
                    viewModel.AFFA_CLAUSES_NON_TERMINEES_EXIST = serviceClause.AffairePossedeClausesNonTerminees(viewModel.AFFA_ID);
                    viewModel.AFFA_CONTRAT_EXISTE = ContratExiste(viewModel.AFFA_ID);
                    viewModel.AFFA_RESUME = _context.Contrat.FirstOrDefault(contrat => contrat.AFFA_ID == id && contrat.SOCI_CODE == SocieteCode
                     && contrat.COTY_CODE == CST_Contrats.STI_TYPE_CONTRAT_RESUME)?.COTR_COMM;


                    //Recupérer le Dossier Archive de l'affaire
                    viewModel.DOSS_ARCHIVE = _serviceDossierArchive.GetDossierArchiveAffaire(CurrentUser.UserSocieteLoginCode, viewModel.AFFA_ID);

                    // Ne plus les faire côté serveur
                    // car ils sont appelé en ajaxlors du dataBind(viewModelAffaire.js)
                    //viewModel = SetMetierCode(viewModel);
                    //viewModel = SetSecteurActivite(viewModel);

                    // FJR & SST 10/05/2017
                    // Récupérer le planning de l'affaire
                    viewModel.AFFA_PLAN_ID = _servicePlanning.GetAffaireIdPlanning(viewModel.AFFA_ID, SocieteCode);

                    // Récupérer les noms des contractant origine, courant, subrogé and compta
                    if (viewModel.AFFA_CONT_ORIG_ID != null)
                    {
                        viewModel.AFFA_CONT_NOM = _serviceContractant.GetContractantName(viewModel.AFFA_CONT_ORIG_ID.Value);
                    }
                    if (viewModel.AFFA_CONT_COUR_ID != null)
                    {
                        viewModel.AFFA_CONT_COUR_NOM = _serviceContractant.GetContractantName(viewModel.AFFA_CONT_COUR_ID.Value);
                    }
                    if (viewModel.AFFA_CONT_SUBR_ID != null)
                    {
                        viewModel.AFFA_CONT_SUBR_NOM = _serviceContractant.GetContractantName(viewModel.AFFA_CONT_SUBR_ID.Value);
                    }
                    if (viewModel.AFFA_CONT_SACD != null)
                    {
                        viewModel.AFFA_CONT_SACD_NOM = _serviceContractant.GetContractantName(viewModel.AFFA_CONT_SACD.Value);
                    }

                    // Affaire origine
                    if (viewModel.AFFA_ORIG != null)
                    {
                        viewModel.AFFA_ORIG_LIBE = GetAffaireLibelle(viewModel.AFFA_ORIG.Value);
                    }
                }

                return viewModel;
            }
        }

        private bool ContratExiste(decimal idAffaire)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                #region
                /*
                 *Public Function ContratExiste(IdAffaire As String) As Boolean
    Dim strSQL As String
    Dim recCode As ADODB.Recordset
    
    On Error GoTo Gestion_Err
    
    Set recCode = New ADODB.Recordset
    strSQL = "SELECT AFFA_ID FROM CONTRAT 
WHERE AFFA_ID='" & IdAffaire & "' AND SOCI_CODE='" & gCodeSociete & "'"
    
    recCode.Open strSQL, cn, adOpenStatic, adLockReadOnly, adCmdText
    If recCode.RecordCount > 0 Then ContratExiste = True Else ContratExiste = False
        

                */
                #endregion
                return _context.Contrat.Any(e => e.AFFA_ID == idAffaire && e.SOCI_CODE == SocieteCode);
            }
        }

        public VMAffaire SetSecteurActivite(VMAffaire viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.CATE_OEUV_CODE))
            {
                viewModel.CATE_OEUV_GEST = "N";
                viewModel.CATE_OEUV_WEB = "N";
                viewModel.CATE_OEUV_TYPE = "";
                viewModel.SEAC_CODE = "";
                viewModel.SEAC_CODE_CATE_OEUV_CODE = "";
                return viewModel;
            }

            string seaLibelle = "";
            using (EFDbContext _context = new EFDbContext())
            {
                Categorie_Oeuvre modelCategorie_Oeuvre = _context.Categorie_Oeuvre.FirstOrDefault(c => c.CATE_OEUV_CODE == viewModel.CATE_OEUV_CODE);
                if (modelCategorie_Oeuvre != null)
                {
                    seaLibelle = $"Code secteur : {modelCategorie_Oeuvre?.SEAC_CODE} , Code type : {modelCategorie_Oeuvre?.CATE_OEUV_TYPE}";

                }
                viewModel.CATE_OEUV_GEST = modelCategorie_Oeuvre.CATE_OEUV_GEST;
                viewModel.CATE_OEUV_WEB = modelCategorie_Oeuvre.CATE_OEUV_WEB;
                viewModel.CATE_OEUV_TYPE = modelCategorie_Oeuvre.CATE_OEUV_TYPE;
                viewModel.SEAC_CODE = modelCategorie_Oeuvre?.SEAC_CODE;
                viewModel.SEAC_CODE_CATE_OEUV_CODE = seaLibelle;


                // Est ce que la frale Web est enabled ?
                viewModel = _setFrameWebEnabled(viewModel);

                return viewModel;
            }
        }
        private VMAffaire _setFrameWebEnabled(VMAffaire viewModel)
        {
            #region vb6Code
            /*
            Private Sub GestionFrameWeb()
    
                ' activation/desactivation de fraWeb en fonction de la saisie activite/categorie d'oeuvre
    
                Dim bActiviteWeb As Boolean
                Dim bCategorieOeuvreWeb As Boolean
    
                On Error GoTo GestionFrameWeb_Err
    
                ' activite geree sur le web ?
                If cboActivite.Text = "" Then
                    bActiviteWeb = False
                Else
                    bActiviteWeb = (RecupChampCbo(cboActivite, "ACTI_WEB") = STI_OUI)
                End If
    
                ' categorie d'oeuvre geree sur le web ?
                If cboCategorie.Text = "" Then
                    bCategorieOeuvreWeb = False
                Else
                    bCategorieOeuvreWeb = TesterNull(RecupChampCbo(cboCategorie, "CATE_OEUV_WEB") = STI_OUI, False)
                End If
        
                'on active le frame si la categorie d'oeuvre et l'activite sont gerees sur le web
                fraWeb.Enabled = (bActiviteWeb And bCategorieOeuvreWeb)             
             */
            #endregion
            bool bActiviteWeb = false;
            bool bCategorieOeuvreWeb = false;
            // activite geree sur le web ?
            if (string.IsNullOrEmpty(viewModel.ACTI_CODE))
                bActiviteWeb = false;
            else
                bActiviteWeb = GetActiviteIsWeb(viewModel.ACTI_CODE);
            using (EFDbContext _context = new EFDbContext())
            {
                if (string.IsNullOrEmpty(viewModel.CATE_OEUV_CODE))
                {
                    bCategorieOeuvreWeb = false;
                }
                else
                {
                    // categorie d'oeuvre geree sur le web ?
                    Categorie_Oeuvre modelCategorie_Oeuvre = _context.Categorie_Oeuvre.FirstOrDefault(c => c.CATE_OEUV_CODE == viewModel.CATE_OEUV_CODE);
                    bCategorieOeuvreWeb = modelCategorie_Oeuvre.CATE_OEUV_WEB.IsTrue();
                }
            }
            // on active le frame si la categorie d'oeuvre et l'activite sont gerees sur le web
            viewModel.TRANSFERT_WEB_FRAME_ENABLED = bActiviteWeb && bCategorieOeuvreWeb;
            return viewModel;
        }


        public VMAffaire SetMetierCode(VMAffaire viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.ACTI_CODE))
                return viewModel;

            DateTime? dtMandat = null;
            if (viewModel.AFFA_ID == 0)
            {
                dtMandat = DateTime.Now;
            }
            else
            {
                dtMandat = viewModel.AFFA_DATE_CREA;
            }
            // On renseigne le métier correspondant à l'activité
            viewModel.METI_CODE = GetActiviteMetier(viewModel.ACTI_CODE);

            bool isMandatValide = Mandatvalide(viewModel.TALE_ID, viewModel.METI_CODE, dtMandat);
            if (isMandatValide)
            {
                viewModel.METI_CODE_ACTI_WEB = $"Code métier : {viewModel.METI_CODE} (Mandat valide : Oui)";
            }
            else
            {
                viewModel.METI_CODE_ACTI_WEB = $"Code métier : {viewModel.METI_CODE} (Mandat valide : Non)";
            }

            // Est ce que la frale Web est enabled ?
            viewModel = _setFrameWebEnabled(viewModel);

            return viewModel;
        }
        public List<VMHistorique_Contractant_Affaire> Historique_Contractant_Affaire(decimal idAffaire)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMHistorique_Contractant_Affaire> listViewModel = new List<VMHistorique_Contractant_Affaire>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder();

                strSQLSelect.AppendLine("SELECT Cont_Cour.CONT_NOM AS HCAF_CONT_COUR_NOM, Cont_Subr.CONT_NOM AS HCAF_CONT_SUBR_NOM, ");
                strSQLSelect.AppendLine(" HCAF_DATE, HCAF_OPER_CODE, AFFA_ID, HCAF_DATE, SOCI_CODE, HCAF_CONT_COUR_ID, HCAF_CONT_SUBR_ID ");

                strSQLFrom.AppendLine(" FROM Historique_Contractant_Affaire ");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT Cont_Cour ON Historique_Contractant_Affaire.HCAF_CONT_COUR_ID = Cont_Cour.CONT_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT Cont_Subr ON Historique_Contractant_Affaire.HCAF_CONT_SUBR_ID = Cont_Subr.CONT_ID ");

                strSQLWhere.AppendLine($" WHERE Historique_Contractant_Affaire.AFFA_ID = {idAffaire} AND Historique_Contractant_Affaire.SOCI_CODE = '{SocieteCode}'");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";

                listViewModel = _context.Database.SqlQuery<VMHistorique_Contractant_Affaire>(sqlDb).ToList();

                return listViewModel;
            }

        }


        public List<VMHistorique_Agent_Affaire> Historique_Agent_Affaire(decimal idAffaire)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMHistorique_Agent_Affaire> listViewModel = new List<VMHistorique_Agent_Affaire>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder();
                strSQLSelect.AppendLine("SELECT HAAF_AGEN_INT1, HAAF_AGEN_TX1,HAAF_AGEN_INT2,HAAF_AGEN_TX2,HAAF_AGEN_INT3, ");
                strSQLSelect.AppendLine("HAAF_AGEN_TX3,HAAF_AGEN_EXTE,HAAF_AGEN_TXE,HAAF_DATE, ");
                strSQLSelect.AppendLine("HAAF_OPER_CODE,HAAF_DATE, AFFA_ID,SOCI_CODE ");
                strSQLFrom.AppendLine(" FROM Historique_Agent_Affaire ");
                strSQLWhere.AppendLine($" WHERE AFFA_ID = {idAffaire} AND SOCI_CODE = '{SocieteCode}'");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMHistorique_Agent_Affaire>(sqlDb).ToList();
                return listViewModel;
            }
        }
        public VMAffaire Affaire_Save(VMAffaire viewModelAffaire)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Set Char(1) Boolean Fields
                        viewModelAffaire.AFFA_CLAU_PCTG = viewModelAffaire.AFFA_CLAU_PCTG_BOOL.ToStrBool();
                        viewModelAffaire.AFFA_VALI = viewModelAffaire.AFFA_VALI_BOOL.ToStrBool();
                        viewModelAffaire.AFFA_TRAN_WEB = viewModelAffaire.AFFA_TRAN_WEB_BOOL.ToStrBool();
                        viewModelAffaire.AFFA_PROL = viewModelAffaire.AFFA_PROL_BOOL.ToStrBool();
                        viewModelAffaire.AFFA_PROT_LEGA = viewModelAffaire.AFFA_PROT_LEGA_BOOL.ToStrBool();
                        viewModelAffaire.AFFA_PLAN_PRIS_CPTE = viewModelAffaire.AFFA_PLAN_PRIS_CPTE_BOOL.ToStrBool();
                        viewModelAffaire.AFFA_MG_INDEX = viewModelAffaire.AFFA_MG_INDEX_BOOL.ToStrBool();
                        viewModelAffaire.AFFA_TYPE_CLOT = viewModelAffaire.AFFA_TYPE_CLOT.GetStringValue();

                        //NBA résoudre le probeleme de caractere dangereuse < ou >
                        if(viewModelAffaire.AFFA_COMM_CONT != null)
                            viewModelAffaire.AFFA_COMM_CONT = viewModelAffaire.AFFA_COMM_CONT.Replace("<", ": ").Replace(">", "");
                        if (viewModelAffaire.AFFA_COMM != null)
                            viewModelAffaire.AFFA_COMM = viewModelAffaire.AFFA_COMM.Replace("<", ": ").Replace(">", "");

                        if (viewModelAffaire.AFFA_ID == 0)
                        {
                            // Si on a généré automatiquement un ID côté client, on l'affecte
                            if (viewModelAffaire.AFFA_ID_GENERE != 0)
                            {
                                viewModelAffaire.AFFA_ID = viewModelAffaire.AFFA_ID_GENERE;
                            }
                            viewModelAffaire = AjoutAffaire(_context, viewModelAffaire);
                        }
                        else
                        {
                            VMAffaire itemAvantModif = GetAffaire(viewModelAffaire.AFFA_ID);
                            viewModelAffaire = ModifAffaire(_context, viewModelAffaire: viewModelAffaire, tAffaireAvantModif: itemAvantModif);
                        }
                        // Créer si elle ne l'a pas encore un planning pour l'affaire.
                        SaveAffairePlanning(_context, viewModelAffaire);

                        // Ecriture en base de données 
                        _context.SaveChanges();

                        // Valider la transaction de données 
                        dbContextTransaction.Commit();

                        // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                        VMAffaire itemSaved = GetAffaire(viewModelAffaire.AFFA_ID, loadExtraData: true);

                        return itemSaved;
                    }
                     catch (System.Exception ex)
                    {
                        string msg = ex.Message;
                        // Annuler la transaction de données 
                        dbContextTransaction.Rollback();
                        throw;
                    }

                }
            }
        }
        private void _ajoutHistoContractant(EFDbContext _context, VMAffaire affaire, string operateur)
        {
            string sql = " INSERT INTO Historique_Contractant_Affaire (AFFA_ID, HCAF_CONT_COUR_ID, HCAF_CONT_SUBR_ID, SOCI_CODE, HCAF_DATE, HCAF_DATE_CREA, HCAF_OPER_CODE)   ";
            sql = sql + $" VALUES ( {affaire.AFFA_ID}, {affaire.AFFA_CONT_COUR_ID.ToSqlValue()}, {affaire.AFFA_CONT_SUBR_ID.ToSqlValue()}, '{SocieteCode}', GETDATE(), GETDATE(), {operateur.ToSqlValue()} ) ";
            _context.Database.ExecuteSqlCommand(sql);
        }

        private void _ajoutHistoAgent(EFDbContext _context, VMAffaire affaire, string operateur)
        {
            string sql = " INSERT INTO Historique_Agent_Affaire (AFFA_ID, HAAF_AGEN_INT1, HAAF_AGEN_INT2, HAAF_AGEN_INT3, HAAF_AGEN_EXTE, ";
            sql = sql + "  HAAF_AGEN_TX1, HAAF_AGEN_TX2, HAAF_AGEN_TX3, HAAF_AGEN_TXE, SOCI_CODE, HAAF_DATE, HAAF_OPER_CODE ) ";
            sql = sql + " VALUES ( ";
            sql = sql + $" {affaire.AFFA_ID}, ";
            sql = sql + $" {affaire.AFFA_AGIN_COUR_COD1.ToSqlValue()}, ";
            sql = sql + $" {affaire.AFFA_AGIN_COUR_COD2.ToSqlValue()}, ";
            sql = sql + $" {affaire.AFFA_AGIN_COUR_COD3.ToSqlValue()}, ";
            sql = sql + $" {affaire.AFFA_AGEX_COUR_CODE.ToSqlValue()}, ";
            sql = sql + $" {affaire.AFFA_AGIN_COUR_PCT1.ToSqlValue()}, ";
            sql = sql + $" {affaire.AFFA_AGIN_COUR_PCT2.ToSqlValue()}, ";
            sql = sql + $" {affaire.AFFA_AGIN_COUR_PCT3.ToSqlValue()}, ";
            sql = sql + $" {affaire.AFFA_AGEX_COUR_PCTG.ToSqlValue()}, ";
            sql = sql + $" '{SocieteCode}', ";
            sql = sql + $" GETDATE(), ";
            sql = sql + $" '{operateur}' ";
            sql = sql + " ) ";
            _context.Database.ExecuteSqlCommand(sql);
        }
        private void SaveAffairePlanning(EFDbContext _context, VMAffaire item)
        {

            // si auncun planning alors rajouter  un nouveau planning
            if (item.AFFA_PLAN_ID == null)
            {
                VMPlanning planningAffaire = new VMPlanning();
                planningAffaire.SOCI_CODE = SocieteCode;
                planningAffaire.TYPL_CODE = CST_Plannings.STI_TYPE_PLANNING_AFFAIRE;
                planningAffaire.AFFA_ID = item.AFFA_ID;
                planningAffaire.TALE_ID = item.TALE_ID;
                planningAffaire.PLAN_TITR = "";
                planningAffaire.PLAN_AUTE = "";
                planningAffaire.PLAN_COMM = "";
                planningAffaire.PLAN_DATE_MODI = DateTime.Now;
                planningAffaire.PLAN_OPER_CODE = CurrentUser.UserLogin;
                planningAffaire.PLAN_MODI_OPER_CODE = CurrentUser.UserLogin;

                _servicePlanning.Save(planningAffaire, _context);
            }
        }

        public VMAffaire Affaire_Valider(VMAffaire viewModelAffaire, ref VMDataRule dataRule)
        {
            /*
                    If chkValide.Value = vbUnchecked Then
                    chkValide.Value = vbChecked
                    txtOperValidation.Text = Operateur.Code
                    txtDateValid = Format(Date, "ddmmyyyy")
                    cmdValider.Caption = "&Invalidation"
                    Else
                    If Not Feuille.cAffaire.EcheanceRelancableExiste(txtID.Text) Then
                        chkValide.Value = vbUnchecked
                        txtOperValidation.Text = ""
                        txtDateValid.Text = ""
                        cmdValider.Caption = "&Validation"
                    Else
                        MessageStatus "(1006) " & cService.RecupErreur(1006)
                    End If
                    End If
                    // Définir le statut des échéances car trés important pour les
                    // règles de cinématique d'écranb en MVVM
                    // surtout pour autoriser ou pas l'action terminer
                    viewModel.AFFA_ECHE_EXIST = _serviceEcheance.EcheanceExiste(viewModel.AFFA_ID);
                    viewModel.AFFA_ECHE_RELANCABLE_EXIST = _serviceEcheance.EcheanceRelancableExiste(viewModel.AFFA_ID);
                    viewModel.AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST = _serviceEcheance.EcheanceRelancableNonSoldeExiste(viewModel.AFFA_ID);
                    ServiceClauses serviceClause = new ServiceClauses(CurrentUser);
                    viewModel.AFFA_CLAUSES_NON_TERMINEES_EXIST = serviceClause.AffairePossedeClausesNonTerminees(viewModel.AFFA_ID);

        */
            if (viewModelAffaire.AFFA_VALI_BOOL == false)
            {
                viewModelAffaire.AFFA_VALI_BOOL = true;
                viewModelAffaire.AFFA_OPER_VALI = CurrentUser.UserLogin;
                viewModelAffaire.AFFA_DATE_VALI = DateTime.Now;
            }
            else
            {
                viewModelAffaire.AFFA_ECHE_RELANCABLE_EXIST = _serviceEcheance.EcheanceRelancableExiste(viewModelAffaire.AFFA_ID);
                if (viewModelAffaire.AFFA_ECHE_RELANCABLE_EXIST == false)
                {
                    viewModelAffaire.AFFA_VALI_BOOL = false;
                    viewModelAffaire.AFFA_OPER_VALI = "";
                    viewModelAffaire.AFFA_DATE_VALI = null;
                }
                else
                {
                    dataRule.Message = "Cette affaire ne peut pas être invalidée car elle a des échéances";
                }
            }
            return viewModelAffaire;
        }
        public VMAffaire Affaire_Terminer(VMAffaire viewModelAffaire, ref VMDataRule dataRule)
        {
            #region codeVb6
            /*
Dim cClause As New STIclausePourcentage


On Error GoTo Gestion_err


'Seul une personne appartenenant au groupe qui a terminé l'affaire peut modifier la terminaison
If cboTypeTerminaison <> "" And Operateur.Type <> STI_HYPERVISEUR Then
    If Operateur.Groupe = "A" And (cboTypeTerminaison = STI_TYPE_CLOT_COMPTABLE_LIB And cboTypeTerminaison = STI_TYPE_CLOT_POURCENTAGE_LIB) Then
        Call MsgBox("Vous n'avez pas le droit de modifier la terminaison de cette affaire.", vbCritical)
        Exit Sub
    End If
    If Operateur.Groupe = "C" And (cboTypeTerminaison = STI_TYPE_CLOT_SANS_LIB And cboTypeTerminaison = STI_TYPE_CLOT_POURCENTAGE_LIB) Then
        Call MsgBox("Vous n'avez pas le droit de modifier la terminaison de cette affaire.", vbCritical)
        Exit Sub
    End If
    If Operateur.Groupe = "%" And (cboTypeTerminaison = STI_TYPE_CLOT_COMPTABLE_LIB And cboTypeTerminaison = STI_TYPE_CLOT_COMPTABLE_LIB) Then
        Call MsgBox("Vous n'avez pas le droit de modifier la terminaison de cette affaire.", vbCritical)
        Exit Sub
    End If
End If

Select Case Operateur.Groupe
    Case "A"
        'test si il existe des échéances KO
        If Feuille.cAffaire.EcheanceExiste(txtID.Text) = True Then
            Call MsgBox("Vous n'avez pas le droit de terminer cette affaire car elle possède des échéances.", vbCritical)
            Exit Sub
        End If
        'test si il existe des clauses KO
        'Suite à FC 1338 seul les échances bloquent la cloture assistante
        cboTypeTerminaison.Clear
        cboTypeTerminaison.AddItem STI_TYPE_CLOT_SANS_LIB
    Case "C"
        'Test si il existe des échéances non soldés et relancable KO
        If Feuille.cAffaire.EcheanceRelancableNonSoldeExiste(txtID.Text) = True Then
            Call MsgBox("Vous n'avez pas le droit de terminer cette affaire car elle possède des échéances relançables non soldées.", vbCritical)
            Exit Sub
        End If
        'Test si il existe des clause % KO
        'Suite à FC 1338 le seul fait que la case soit coché bloque la cloture comptable
        If chkClause.Value = vbChecked Or Feuille.cAffaire.ClauseExiste("affaire=" & txtID.Text) Then
            Call MsgBox("Vous n'avez pas le droit de terminer cette affaire car elle possède ou possédera des clauses %.", vbCritical)
            Exit Sub
        End If
        cboTypeTerminaison.Clear
        cboTypeTerminaison.AddItem STI_TYPE_CLOT_COMPTABLE_LIB
    Case "%"
        'Test si il existe des échéances non soldés et relancable KO
        If Feuille.cAffaire.EcheanceRelancableNonSoldeExiste(txtID.Text) = True Then
            Call MsgBox("Vous n'avez pas le droit de terminer cette affaire car elle possède des échéances relançables non soldées.", vbCritical)
            Exit Sub
        End If
        'test si il existe des clauses non terminées KO
        If cClause.ClausesNonTerminees(txtID.Text) = True Then
            Call MsgBox("Vous n'avez pas le droit de terminer cette affaire car elle possède des clauses non terminées.", vbCritical)
            Exit Sub
        End If
        cboTypeTerminaison.Clear
        cboTypeTerminaison.AddItem STI_TYPE_CLOT_POURCENTAGE_LIB
    Case Else
        If Operateur.Type = STI_HYPERVISEUR Then
            'Si on est hyperviseur on peut effectuer toutes les terminaisons si l'affaire le permet
            If Feuille.cAffaire.EcheanceRelancableNonSoldeExiste(txtID.Text) = False And cClause.ClausesNonTerminees(txtID.Text) = False Then
                cboTypeTerminaison.Clear
            Else
                Call MsgBox("Vous n'avez pas le droit de terminer cette affaire car elle possède des clauses non terminées ou des échéances relançables non soldées.", vbCritical)
                Exit Sub
            End If
            If Feuille.cAffaire.EcheanceExiste(txtID.Text) = False And Feuille.cAffaire.ClauseExiste("affaire=" & txtID.Text) = False Then
                cboTypeTerminaison.AddItem STI_TYPE_CLOT_SANS_LIB
            End If
            If Feuille.cAffaire.EcheanceRelancableNonSoldeExiste(txtID.Text) = False And Feuille.cAffaire.ClauseExiste("affaire=" & txtID.Text) = False Then
                cboTypeTerminaison.AddItem STI_TYPE_CLOT_COMPTABLE_LIB
            End If
            If Feuille.cAffaire.EcheanceRelancableNonSoldeExiste(txtID.Text) = False And cClause.ClausesNonTerminees(txtID.Text) = False Then
                cboTypeTerminaison.AddItem STI_TYPE_CLOT_POURCENTAGE_LIB
            End If
        Else
            MsgBox "Vous n'êtes pas autorisés à terminé une affaire."
            Exit Sub
        End If
End Select


cboTypeTerminaison.AddItem ""
If tAffaire.TypeTerminaison = "" Then
    cboTypeTerminaison.ListIndex = 0
Else

    cboTypeTerminaison.ListIndex = 0

End If
txtOperateurTerminaison = Operateur.Code
fraTerminaison.Enabled = True
    */
            #endregion
            // Définir le statut des échéances car trés important pour les
            // règles de cinématique d'écrann en MVVM
            // surtout pour autoriser ou pas l'action terminer
            viewModelAffaire.AFFA_ECHE_EXIST = _serviceEcheance.EcheanceExiste(viewModelAffaire.AFFA_ID);
            viewModelAffaire.AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST = _serviceEcheance.EcheanceRelancableNonSoldeExiste(viewModelAffaire.AFFA_ID);
            ServiceClauses serviceClause = new ServiceClauses(CurrentUser);
            viewModelAffaire.AFFA_CLAUSES_NON_TERMINEES_EXIST = serviceClause.AffairePossedeClausesNonTerminees(viewModelAffaire.AFFA_ID);

            // Seul une personne appartenenant au groupe qui a terminé l'affaire peut modifier la terminaison
            if (viewModelAffaire.AFFA_TYPE_CLOT != null && CurrentUser.IsHyperviseur == false)
            {
                // SST : 19/089/2017  'est le top du top
                // Regarder ce ET Logique VB6 !!!!!  :  --> On fait pas la même erreur , on fait du || (or)
                // Une variable NE PEUT JAMAIS PRENDRE EN MËME TEMPS deux valeurs différentes
                // cboTypeTerminaison = STI_TYPE_CLOT_COMPTABLE_LIB And cboTypeTerminaison = STI_TYPE_CLOT_POURCENTAGE_LIB)
                if (CurrentUser.UserGroup == "A" && (viewModelAffaire.AFFA_TYPE_CLOT == CST_Affaires.STI_TYPE_CLOT_COMPTABLE || viewModelAffaire.AFFA_TYPE_CLOT == CST_Affaires.STI_TYPE_CLOT_POURCENTAGE))
                {
                    dataRule.Message = "Vous n'avez pas le droit de modifier la terminaison de cette affaire.";
                    return viewModelAffaire;
                }
                if (CurrentUser.UserGroup == "C" && (viewModelAffaire.AFFA_TYPE_CLOT == CST_Affaires.STI_TYPE_CLOT_SANS || viewModelAffaire.AFFA_TYPE_CLOT == CST_Affaires.STI_TYPE_CLOT_POURCENTAGE))
                {
                    dataRule.Message = "Vous n'avez pas le droit de modifier la terminaison de cette affaire.";
                    return viewModelAffaire;
                }
                if (CurrentUser.UserGroup == "%" && viewModelAffaire.AFFA_TYPE_CLOT == CST_Affaires.STI_TYPE_CLOT_COMPTABLE)
                {
                    dataRule.Message = "Vous n'avez pas le droit de modifier la terminaison de cette affaire.";
                    return viewModelAffaire;
                }
            }
            viewModelAffaire.AFFA_TYPE_CLOT_AUTORISES = new List<string>();
            switch (CurrentUser.UserGroup)
            {
                case "A":
                    // test si il existe des échéances KO
                    if (viewModelAffaire.AFFA_ECHE_EXIST == true)
                    {
                        dataRule.Message = "Vous n'avez pas le droit de terminer cette affaire car elle possède des échéances.";
                        return viewModelAffaire;
                    }
                    // test si il existe des clauses KO
                    // Suite à FC 1338 seul les échances bloquent la cloture assistante
                    viewModelAffaire.AFFA_TYPE_CLOT_AUTORISES.Add(CST_Affaires.STI_TYPE_CLOT_SANS);
                    break;
                case "C":
                    // Test si il existe des échéances non soldés et relancable KO
                    if (viewModelAffaire.AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST)
                    {
                        dataRule.Message = "Vous n'avez pas le droit de terminer cette affaire car elle possède des échéances relançables non soldées.";
                        return viewModelAffaire;
                    }
                    //Test si il existe des clause % KO
                    // Suite à FC 1338 le seul fait que la case soit coché bloque la cloture comptable
                    if (viewModelAffaire.AFFA_CLAU_PCTG_BOOL)
                    {
                        dataRule.Message = "Vous n'avez pas le droit de terminer cette affaire car elle possède ou possédera des clauses %.";
                        return viewModelAffaire;
                    }
                    viewModelAffaire.AFFA_TYPE_CLOT_AUTORISES.Add(CST_Affaires.STI_TYPE_CLOT_COMPTABLE);
                    break;
                case "%":
                    // Test si il existe des échéances non soldés et relancable KO
                    if (viewModelAffaire.AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST)
                    {
                        dataRule.Message = "Vous n'avez pas le droit de terminer cette affaire car elle possède des échéances relançables non soldées.";
                        return viewModelAffaire;
                    }
                    // test si il existe des clauses non terminées KO
                    if (viewModelAffaire.AFFA_CLAUSES_NON_TERMINEES_EXIST == true)
                    {
                        dataRule.Message = "Vous n'avez pas le droit de terminer cette affaire car elle possède des clauses non terminées.";
                        return viewModelAffaire;
                    }
                    viewModelAffaire.AFFA_TYPE_CLOT_AUTORISES.Add(CST_Affaires.STI_TYPE_CLOT_POURCENTAGE);
                    break;
                default:
                    if (CurrentUser.IsHyperviseur)
                    {
                        // Si on est hyperviseur on peut effectuer toutes les terminaisons si l'affaire le permet
                        if (viewModelAffaire.AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST
                            || viewModelAffaire.AFFA_CLAUSES_NON_TERMINEES_EXIST)
                        {
                            dataRule.Message = "Vous n'avez pas le droit de terminer cette affaire car elle possède des clauses non terminées ou des échéances relançables non soldées.";
                            return viewModelAffaire;
                        }
                        if (viewModelAffaire.AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST == false && viewModelAffaire.AFFA_CLAU_PCTG_BOOL == false)
                        {
                            viewModelAffaire.AFFA_TYPE_CLOT_AUTORISES.Add(CST_Affaires.STI_TYPE_CLOT_COMPTABLE);
                        }
                        if (viewModelAffaire.AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST == false && viewModelAffaire.AFFA_CLAUSES_NON_TERMINEES_EXIST == false)
                        {
                            viewModelAffaire.AFFA_TYPE_CLOT_AUTORISES.Add(CST_Affaires.STI_TYPE_CLOT_POURCENTAGE);
                        }
                        if (viewModelAffaire.AFFA_ECHE_EXIST == false && viewModelAffaire.AFFA_CLAU_PCTG_BOOL == false)
                        {
                            viewModelAffaire.AFFA_TYPE_CLOT_AUTORISES.Add(CST_Affaires.STI_TYPE_CLOT_SANS);
                        }
                        
                    }
                    else
                    {
                        dataRule.Message = "Vous n'êtes pas autorisés à terminé une affaire.";
                        return viewModelAffaire;
                    }
                    break;
            }
            /*
                txtOperateurTerminaison = Operateur.Code
                fraTerminaison.Enabled = True
            */
            viewModelAffaire.AFFA_TERM_OPER = CurrentUser.UserLogin;
            // On se positionnera par la suite dan sle type de terminaison sur la 1ere valeur
            viewModelAffaire.AFFA_TYPE_CLOT = viewModelAffaire.AFFA_TYPE_CLOT_AUTORISES.FirstOrDefault();
            return viewModelAffaire;
        }
        public VMDataRule Affaire_TransfertWeb_Confirm(VMAffaire viewModelAffaire)
        {
            VMDataRule dataRule = new VMDataRule();
            if (viewModelAffaire.AFFA_TRAN_WEB_BOOL)
            {
                viewModelAffaire.AFFA_TRAN_DATE_DEMA = DateTime.Now;
                VMAffaire affaireBeforeModif = GetAffaire(viewModelAffaire.AFFA_ID);
                if (affaireBeforeModif.AFFA_TRAN_WEB == CST_Common.STI_NON || viewModelAffaire.IsNewAffaire)
                {
                    VMOeuvre oeuvre = _serviceOeuvre.UneOeuvre(viewModelAffaire.OEUV_ID);
                    if (oeuvre == null)
                        return dataRule;
                    if (oeuvre.OEUV_ANNE != null && oeuvre.OEUV_ANNE.GetStringValue().Length != 3 || oeuvre.OEUV_ANNE_FIN.GetStringValue().Length != 3)
                    {
                        if (viewModelAffaire.IsNewAffaire)
                            viewModelAffaire.ANNEE = DateTime.Now.Year;
                        else
                            viewModelAffaire.ANNEE = Convert.ToInt32(viewModelAffaire.AFFA_ID.ToString().Substring(0, 4));
                        // sinon, on l'a déjà dans la prop ANNEE (aliméntée dans le read list par LEFT(AFFA_ID)
                        if (viewModelAffaire.ANNEE != oeuvre.OEUV_ANNE)
                        {
                            dataRule.Message = $"Cette action créera une ligne dans le CV du talent avec l'année de l'oeuvre ({oeuvre.OEUV_ANNE}), Etes-vous d'accord? \nDans le cas contraire l'année utilisée sera celle de l'affaire.";
                        }
                    }
                }
            }
            return dataRule;
        }

        public VMAffaire Affaire_TransfertWeb(VMAffaire viewModelAffaire)
        {
            #region codeVb6
            /*
        Private Sub chkWeb_Click()
            If Not bchargement Then
                ReinitCombo Me
                Select Case chkWeb.Value
                    Case vbChecked
                        txtDateTransDemande = Format(Date, "ddmmyyyy")
                        If tAffaireAvantModif.TransfertWeb = STI_NON Or Action = tacCreation Then
                            Set coeuvre = New STIoeuvre
                            Dim tOeuvre As Oeuvre
                            If Action = tacCreation Then
                                tOeuvre = coeuvre.UnOeuvre(txtOeuvre.Text)
                            Else
                                tOeuvre = coeuvre.UnOeuvre(tAffaire.OeuvreID)
                            End If
                            If Len(tOeuvre.annee) = 3 And Len(tOeuvre.anneeFin) = 3 Then
                                annee = tOeuvre.annee
                                anneeFin = tOeuvre.anneeFin
                            Else
                                If TesterNull(tOeuvre.annee) <> "" Then
                                    Dim anneeAffaire As Integer
                                    If Action = tacCreation Then
                                        anneeAffaire = Year(Date)
                                    Else
                                        anneeAffaire = Left(tAffaire.Id, 4)
                                    End If
                                    If Trim(tOeuvre.annee) <> anneeAffaire Then
                                        anneeFin = -1
                                        Dim secteuractivite As String
                                        secteuractivite = RecupChampCbo(cboCategorie, "SEAC_CODE")

                                        If MsgBox("Cette action créera une ligne dans le CV du talent avec l'année de l'oeuvre (" & tOeuvre.annee & "), Etes-vous d'accord? " & vbCrLf & "Dans le cas contraire l'année utilisée sera celle de l'affaire.", vbQuestion + vbYesNo) = vbYes Then
                                            annee = tOeuvre.annee

                                            If secteuractivite = STI_SECT_THEATRE Or secteuractivite = STI_CODE_DIV Then
                                                If IsNull(tOeuvre.anneeFin) Then
                                                    anneeFin = 0
                                                Else
                                                    anneeFin = tOeuvre.anneeFin
                                                End If
                                            End If
                                        Else
                                            annee = anneeAffaire
                                            If secteuractivite = STI_SECT_THEATRE Or cboCategorie.BoundText = STI_CODE_DIV Then
                                               ' anneeFin = anneeAffaire + 1
                                            End If
                                            anneeFin = 0
                                        End If
                                    Else
                                        annee = tOeuvre.annee
                                    End If
                                Else
                                    annee = 0
                                End If
                            End If
                        End If
                    Case vbUnchecked
                        txtDateTransDemande = ""
                        ' si on décoche transfert vers le web, on conserve quand même la date de transfert effectif
                        ' car elle indique qu'il existe (ou a existé) une reférence pour cette affaire dans le cv talent
                        ' et que cette information a été mise sur le web
                        ' txtDateTransEffectue = ""
                End Select
                Call Etat(False)
            End If
        End Sub

                */
            #endregion

            if (viewModelAffaire.AFFA_TRAN_WEB_BOOL)
            {
                viewModelAffaire.AFFA_TRAN_DATE_DEMA = DateTime.Now;
                VMAffaire affaireBeforeModif = GetAffaire(viewModelAffaire.AFFA_ID);
                if (affaireBeforeModif.AFFA_TRAN_WEB == CST_Common.STI_NON || viewModelAffaire.IsNewAffaire)
                {
                    VMOeuvre oeuvre = _serviceOeuvre.UneOeuvre(viewModelAffaire.OEUV_ID);
                    if (oeuvre == null)
                    {
                        return viewModelAffaire;
                    }
                    if (oeuvre.OEUV_ANNE.GetStringValue().Length == 3 && oeuvre.OEUV_ANNE_FIN.GetStringValue().Length == 3)
                    {
                        viewModelAffaire.ANNEE_CV = oeuvre.OEUV_ANNE.Value;
                        viewModelAffaire.ANNEE_FIN_CV = oeuvre.OEUV_ANNE_FIN.Value;
                    }
                    else if (oeuvre.OEUV_ANNE != null)
                    {
                        if (viewModelAffaire.IsNewAffaire)
                            viewModelAffaire.ANNEE = DateTime.Now.Year;
                        else
                            viewModelAffaire.ANNEE = Convert.ToInt32(viewModelAffaire.AFFA_ID.ToString().Substring(0, 4));
                        // sinon, on l'a déjà dans la prop ANNEE (aliméntée dans le read list par LEFT(AFFA_ID)
                        if (viewModelAffaire.ANNEE != oeuvre.OEUV_ANNE)
                        {
                            viewModelAffaire.ANNEE_FIN_CV = -1;
                            if (viewModelAffaire.AFFA_CONFIRM_CVANNEE)
                            {
                                viewModelAffaire.ANNEE_CV = oeuvre.OEUV_ANNE.Value;
                                if (viewModelAffaire.SEAC_CODE == CST_CvsDistinctions.STI_SECT_THEATRE
                                || viewModelAffaire.SEAC_CODE == CST_Oeuvres.STI_CODE_DIV)
                                {
                                    if (oeuvre.OEUV_ANNE_FIN == null)
                                        viewModelAffaire.ANNEE_FIN_CV = 0;
                                    else
                                        viewModelAffaire.ANNEE_FIN_CV = oeuvre.OEUV_ANNE_FIN.Value;
                                }
                            }
                            else
                            {
                                viewModelAffaire.ANNEE_CV = viewModelAffaire.ANNEE;
                                viewModelAffaire.ANNEE_FIN_CV = 0;
                            }
                        }
                        else
                        {
                            viewModelAffaire.ANNEE_CV = oeuvre.OEUV_ANNE.Value;
                        }
                    }
                }
            }
            else
            {
                //si on décoche transfert vers le web, on conserve quand même la date de transfert effectif
                //car elle indique qu'il existe (ou a existé) une reférence pour cette affaire dans le cv talent
                //et que cette information a été mise sur le web
                //txtDateTransEffectue = ""
                viewModelAffaire.AFFA_TRAN_DATE_DEMA = null;
                //viewModelAffaire.AFFA_TRAN_DATE_EFFE = null; SST Voir comentaire dessus, surtout pas RESET date effectuée
            }
            return viewModelAffaire;
        }

        //(tAffaire As Affaire, ByVal bReprise As Boolean, Optional anneeCV As Integer = -1, Optional anneeFinCV As Integer = -1) As String
        public VMAffaire AjoutAffaire(EFDbContext _context, VMAffaire viewModelAffaire)
        {
            string szMotCle = null;

            /*
            29. Save Affaire Uniquement lors de la création de l'affaire copier 
            AFFA_CONT_COUR_ID dans AFFA_CONT_ORIG_ID
            AFFA_AGIN_COUR_CODX dans AFFA_AGIN_ORIG_CODX
            AFFA_AGIN_COUR_PCTX dans AFFA_AGIN_ORIG_PCTX
             */

            viewModelAffaire.AFFA_CONT_ORIG_ID = viewModelAffaire.AFFA_CONT_COUR_ID;
            viewModelAffaire.AFFA_AGIN_ORIG_COD1 = viewModelAffaire.AFFA_AGIN_COUR_COD1;
            viewModelAffaire.AFFA_AGIN_ORIG_COD2 = viewModelAffaire.AFFA_AGIN_COUR_COD2;
            viewModelAffaire.AFFA_AGIN_ORIG_COD3 = viewModelAffaire.AFFA_AGIN_COUR_COD3;
            viewModelAffaire.AFFA_AGIN_ORIG_PCT1 = viewModelAffaire.AFFA_AGIN_COUR_PCT1.ToIntValue();
            viewModelAffaire.AFFA_AGIN_ORIG_PCT2 = viewModelAffaire.AFFA_AGIN_COUR_PCT2.ToIntValue();
            viewModelAffaire.AFFA_AGIN_ORIG_PCT3 = viewModelAffaire.AFFA_AGIN_COUR_PCT3.ToIntValue();

            VMTalent tTalent = _serviceTalent.GetTalent(Convert.ToDecimal(viewModelAffaire.TALE_ID));

            viewModelAffaire.SOCI_CODE = SocieteCode;
            viewModelAffaire.AFFA_ANNE = Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT));
            viewModelAffaire.AFFA_TALE_NOM = $"{tTalent?.TALE_PSEU_NOM} {tTalent?.TALE_PSEU_PREN}";
            viewModelAffaire.AFFA_TALE_DCD = (tTalent?.TALE_DCD == null ? tTalent?.TALE_DCD : "N");
            viewModelAffaire.METI_CODE = GetActiviteMetier(viewModelAffaire.ACTI_CODE);

            viewModelAffaire.AFFA_CONT_NOM = _serviceContractant.ContractantNom(_context, viewModelAffaire.AFFA_CONT_COUR_ID, ref szMotCle);

            if (string.IsNullOrEmpty(viewModelAffaire.AFFA_CONT_SACD.ToString()))
            { viewModelAffaire.AFFA_CONT_SACD = null; }

            viewModelAffaire.AFFA_DATE_CREA = DateTime.Now;
            viewModelAffaire.AFFA_DATE_MODI = DateTime.Now;
            viewModelAffaire.AFFA_OPER_CODE = CurrentUser.UserLogin;

            if (viewModelAffaire.AFFA_ID == 0)
            {
                viewModelAffaire.AFFA_ID = ServiceIdentification.IdentifiantAffaire(_context, viewModelAffaire.SOCI_CODE, Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT)), Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_MONTH_DATE_FORMAT)));
            }

            Affaire modelAffaire = GetModelForInsert<VMAffaire, Affaire>(_context, viewModelAffaire);

            CreationReferenceCV(_context, viewModelAffaire);

            if (viewModelAffaire.AFFA_CTRT_INTE == CST_Mandats.STI_CONTRAT_EXTERNE)
            {
                CreationContratExterne(_context, viewModelAffaire);
            }
            if (!string.IsNullOrEmpty(viewModelAffaire.AFFA_RESUME))
            {
                CreationResume(_context, viewModelAffaire);
            }

            return viewModelAffaire;
        }


        public VMAffaire ModifAffaire(EFDbContext _context, VMAffaire viewModelAffaire, VMAffaire tAffaireAvantModif)
        {

            string szMotCle = null;
            // Histo Contractant
            if (viewModelAffaire.MuterContractant)
                _ajoutHistoContractant(_context, tAffaireAvantModif, viewModelAffaire.AFFA_OPER_CODE);

            // Histo Agent
            if (viewModelAffaire.MuterAgent)
                _ajoutHistoAgent(_context, tAffaireAvantModif, viewModelAffaire.AFFA_OPER_CODE);

            VMTalent tTalent = new VMTalent();

            tTalent = _serviceTalent.GetTalent(Convert.ToDecimal(viewModelAffaire.TALE_ID));

            viewModelAffaire.AFFA_TALE_NOM = tTalent.TALE_PSEU_NOM + " " + tTalent.TALE_PSEU_PREN;
            viewModelAffaire.AFFA_TALE_DCD = tTalent.TALE_DCD;
            viewModelAffaire.METI_CODE = GetActiviteMetier(viewModelAffaire.ACTI_CODE);
            viewModelAffaire.AFFA_CONT_NOM = _serviceContractant.ContractantNom(_context, viewModelAffaire.AFFA_CONT_COUR_ID, ref szMotCle);
            if (string.IsNullOrEmpty(viewModelAffaire.AFFA_CONT_SACD.ToString()))
            { viewModelAffaire.AFFA_CONT_SACD = null; }

            viewModelAffaire.AFFA_DATE_MODI = DateTime.Now;
            viewModelAffaire.AFFA_OPER_CODE = CurrentUser.UserLogin;


            //        'Ajout Par VRD le 05/11/2003
            //'Fonction qui permet demettre à jour le contractant des échéances
            //'non facturées relancable ou qui on fait l'objet d'un avoir
            if (viewModelAffaire.MuterContractant)
            {
                _serviceEcheance.ModifContractantEcheanceNonFact(_context, viewModelAffaire.AFFA_ID, viewModelAffaire.AFFA_CONT_COUR_ID);
            }
            //            'Ajout Par VRD le 11/01/2002
            //'Fonction qui permet de dire si la modification de l'affaire
            //'Entraine une modification du CV

            ControleMAJWeb(_context, tAffaireAvantModif, viewModelAffaire);

            //        'Ajout Par VRD le 08/03/2002
            //'Fonction qui permet de dire si la modification de l'affaire
            //'Entraine une modification du CV
            ControleReeditionEtiquette(_context, tAffaireAvantModif, viewModelAffaire);

            CreationResume(_context, viewModelAffaire);

            if (!(viewModelAffaire.OEUV_ID == null))
            {
                _serviceReferenceCv.MAJCategorieOeuvre(_context, viewModelAffaire.CATE_OEUV_CODE, viewModelAffaire.SEAC_CODE, viewModelAffaire.AFFA_ID, viewModelAffaire.OEUV_ID, viewModelAffaire.TALE_ID);
            }
            if (!(viewModelAffaire.OEUV_ID == null))
            {
                _serviceReferenceCv.MAJActivite(_context, viewModelAffaire.ACTI_CODE, viewModelAffaire.METI_CODE, viewModelAffaire.AFFA_ID, viewModelAffaire.OEUV_ID, viewModelAffaire.TALE_ID);

            }
            Affaire modelAffaire = GetModelForUpdate<VMAffaire, Affaire>(_context, viewModelAffaire, a => a.AFFA_ID == viewModelAffaire.AFFA_ID && a.SOCI_CODE == viewModelAffaire.SOCI_CODE);
            return viewModelAffaire;
        }

        public string GetActiviteMetier(string CodeActivite)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Activite activite = _context.Activite.FirstOrDefault(c => c.ACTI_CODE == CodeActivite);
                return activite?.METI_CODE;
            }
        }

        public bool GetActiviteIsWeb(string CodeActivite)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Activite activite = _context.Activite.FirstOrDefault(c => c.ACTI_CODE == CodeActivite);
                if (activite == null)
                {
                    return false;
                }
                return activite.ACTI_WEB.IsTrue();
            }
        }

        public void ControleReeditionEtiquette(EFDbContext _context, VMAffaire tAffaireAvantChangement, VMAffaire tAffaire)
        {
            if ((tAffaire.OEUV_ID != tAffaireAvantChangement.OEUV_ID) || (tAffaire.ACTI_CODE != tAffaireAvantChangement.ACTI_CODE) || (tAffaire.CATE_OEUV_CODE != tAffaireAvantChangement.CATE_OEUV_CODE))
            {
                MAJReedition(_context: _context, IdAffaire: tAffaire.AFFA_ID);
            }

        }

        public void MAJReedition(EFDbContext _context, decimal IdTalent = 0, decimal IdAffaire = 0, decimal IdOeuvre = 0, string RangDossier = "", bool bEditer = false)
        {

            string ChaineSQL = null;
            if (RangDossier != "")
            {
                if (bEditer == true)
                {
                    ChaineSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='O' ";
                    ChaineSQL += $"WHERE TALE_ARCH_ID ={IdTalent }";
                    ChaineSQL += $"AND DOSS_RANG ={RangDossier }";
                }
                else
                {
                    ChaineSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='N' ";
                    ChaineSQL += $"WHERE TALE_ARCH_ID ={IdTalent }";
                    ChaineSQL += $"AND DOSS_RANG ={RangDossier }";
                }


            }
            else if (IdTalent != 0)
            {
                ChaineSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='O' ";
                ChaineSQL += $"WHERE TALE_ARCH_ID ";
                ChaineSQL += $"IN    (   ";
                ChaineSQL += $" SELECT TALE_ARCH_ID   ";
                ChaineSQL += $" FROM TALENT_ARCHIVE   ";
                ChaineSQL += $" WHERE TALE_ID = {IdTalent } ";
                ChaineSQL += $"     )   ";

            }
            else if (IdAffaire != 0)
            {
                ChaineSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='O' ";
                ChaineSQL += $"WHERE DOSS_AFFA_ID ={IdAffaire }";

            }
            else if (IdOeuvre != 0)
            {
                ChaineSQL = $"UPDATE DOSSIER_ARCHIVE SET DOSS_ETIQ='O' ";
                ChaineSQL += $"WHERE DOSS_OEUV_ID = {IdOeuvre }";
            }
            _context.Database.ExecuteSqlCommand(ChaineSQL);
        }
        //(tAffaire As Affaire, Optional anneeCV As Integer = -1, Optional anneeFinCV As Integer = -1)

        public void MAJTitreOeuvre(EFDbContext _context, decimal idOeuvre, string titre)
        {
            string sql = "";
            sql = $" UPDATE Affaire SET Affaire.AFFA_LIBE={titre.ToSqlValue()} ";
            sql += $" FROM Oeuvre WHERE Affaire.OEUV_ID={idOeuvre} ";
            sql += $"and Oeuvre.Oeuv_ID={idOeuvre} ";
            _context.Database.ExecuteSqlCommand(sql);
        }

        //NBA 22/06/2021 mise a jour de categorie oeuvre dans l'affaire
        public void MAJCategorieOeuvre(EFDbContext _context, decimal idOeuvre, string cateOeuvCode)
        {
            string sql = "";
            sql = $" UPDATE Affaire SET Affaire.CATE_OEUV_CODE={cateOeuvCode.ToSqlValue()} ";
            sql += $" FROM Oeuvre WHERE Affaire.OEUV_ID={idOeuvre} ";
            sql += $"and Oeuvre.Oeuv_ID={idOeuvre} ";
            _context.Database.ExecuteSqlCommand(sql);
        }
        public void CreationReferenceCV(EFDbContext _context, VMAffaire tAffaire)
        {
            string szSecteurActivite = null;
            string szMetier = null;
            string szCategorie = null;
            decimal? szContractantCourant = null;
            string szcodeChap = null;
            List<Categorie_Oeuvre> listCateOeuvre;
            VMOeuvre tOeuvre = new VMOeuvre();
            VMTalent tTalent = new VMTalent();
            VMReference_CV tReference = new VMReference_CV()
            {
                RECV_TITR = "",
                RECV_OEUV_REGR_TITR = "",
                RECV_REAL = "",
                RECV_SCEN = "",
                RECV_ADAP = "",
                RECV_AUTE = "",
                RECV_DIAL = "",
                RECV_EDIT = "",
                RECV_METT = "",
                RECV_LIEU = "",
                RECV_COMM = "",
                RECV_REPR = tTalent.TALE_REPR

            };
            //   'On crée une reference si le talent est à l'effectif
            tTalent = _serviceTalent.GetTalent(Convert.ToDecimal(tAffaire.TALE_ID));
            //if (tTalent.TALE_REPR == (CST_Common.STI_OUI))
            //NBA le 30/05/2021  Nouveau probleme talent a l'eaasi son affaire ne parait pas dans le cv
            //NBA Fiche 873 enregistrement de reférenceCV a la sauvegarde d'une affaire si le talent est a l'effectif OU a l'essai(j'ai commenté la ligne au dessus et j'ai rajouté la ligne en dessous)
            if (tTalent.STAT_TALE_CODE == "EFF" || tTalent.STAT_TALE_CODE == "ESS")
            {
                    //      'On crée une reference si l'activité du talent est gérée par le web
                    //List<VMActivite> listActivite = _serviceService.ServActivite(_context, true);
                    //VMActivite recActivite = listActivite.Find(a => a.ACTI_CODE == tAffaire.ACTI_CODE);
                    Activite activite = _context.Activite.FirstOrDefault(a => a.ACTI_CODE == tAffaire.ACTI_CODE);
                if (!(activite == null))
                {
                    if (activite.ACTI_WEB == (CST_Common.STI_OUI))
                    {
                        szMetier = activite.METI_CODE;


                        if (tAffaire.OEUV_ID == null)
                        {
                            szCategorie = tAffaire.CATE_OEUV_CODE;
                        }
                        else
                        {
                            _serviceOeuvre.OeuvreTitre(_context, tAffaire.OEUV_ID, ContractantCourant: ref szContractantCourant, Categorie: ref szCategorie);
                        }

                        listCateOeuvre = _serviceService.RecupCatOeuvreWeb(_context, true);

                        Categorie_Oeuvre recCateOeuvre = listCateOeuvre.Find(C => C.CATE_OEUV_CODE == szCategorie);
                        if (!(recCateOeuvre == null))
                        {
                            if ((recCateOeuvre.CATE_OEUV_WEB == CST_Common.STI_OUI) && (recCateOeuvre.CATE_OEUV_GEST == CST_Common.STI_OUI))
                            {
                                szSecteurActivite = recCateOeuvre.SEAC_CODE;
                                //On crée une reference si le tranfert vers le Web est demandé pour cette affaire
                                if (tAffaire.AFFA_TRAN_WEB == CST_Common.STI_OUI)
                                {
                                    tReference.ACTI_CODE = tAffaire.ACTI_CODE;
                                    tReference.AFFA_ID = tAffaire.AFFA_ID;

                                    if (tAffaire.OEUV_ID == null)
                                    {
                                        tReference.RECV_TITR = tAffaire.AFFA_LIBE;
                                    }
                                    else
                                    {
                                        tOeuvre = _serviceOeuvre.UneOeuvre(tAffaire.OEUV_ID);
                                    }

                                    // SST : 24/07/2019
                                    int anneeCv = 0;
                                    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/803
                                    if (tAffaire.AFFA_ID == 0)
                                        anneeCv = DateTime.Now.Year;
                                    else
                                        anneeCv = Convert.ToInt32(tAffaire.AFFA_ID.ToString().Substring(0, 4));

                                    if (tAffaire.ANNEE_CV == -1)
                                    {
                                        if ((tOeuvre.OEUV_ANNE.ToString() == null ? tOeuvre.OEUV_ANNE.ToString() : "") == "")
                                        {

                                            tReference.RECV_ANNE = anneeCv;
                                        }
                                        else
                                        {
                                            tReference.RECV_ANNE = tOeuvre.OEUV_ANNE;
                                        }
                                    }
                                    else
                                    {
                                        tReference.RECV_ANNE = tAffaire.ANNEE_CV;
                                    }
                                    if (tAffaire.ANNEE_FIN_CV == -1)
                                    {
                                        if ((tOeuvre.OEUV_ANNE_FIN == null ? tOeuvre.OEUV_ANNE_FIN.ToString() : "") == "")
                                        {
                                            tReference.RECV_FIN = 0;
                                        }
                                        else
                                        {
                                            tReference.RECV_FIN = tOeuvre.OEUV_ANNE_FIN;
                                        }
                                    }
                                    else
                                    {
                                        tReference.RECV_FIN = tAffaire.ANNEE_FIN_CV;
                                    }
                                    tReference.CATE_OEUV_CODE = szCategorie;

                                    _serviceReferenceCv.RecupChapitre(_context, tReference.ACTI_CODE, szMetier, ref szcodeChap);
                                    tReference.CHAP_CODE = szcodeChap;

                                    tReference.RECV_DATE_CREA = DateTime.Now;
                                    tReference.RECV_DATE_MODI = DateTime.Now;
                                    tReference.RECV_DATE_RAFR = DateTime.Now;
                                    tReference.RECV_OPER_CODE = tAffaire.AFFA_OPER_CODE;
                                    tReference.RECV_ORIG = "A";

                                    tReference.RECV_RANG = _serviceReferenceCv.RecupRangMaxi(ChapitreCode: tReference.CHAP_CODE, SectActiCode: szSecteurActivite, CateOeuvreCode: szCategorie, Annee: tReference.RECV_ANNE, IdTalent: tAffaire.TALE_ID) + 1;
                                    tReference.SEAC_CODE = szSecteurActivite;
                                    tReference.SOCI_CODE = tAffaire.SOCI_CODE;
                                    tReference.TALE_ID = tAffaire.TALE_ID;
                                    tReference.OEUV_ID = tAffaire.OEUV_ID;
                                    //YTR: dejà définie lors du save de la ReferenceCV
                                    //_serviceReferenceCv.MAJDateWebAffaire(_context, DateTime.Now, tReference.AFFA_ID);
                                    _serviceReferenceCv.Save(_context, tReference);
                                }
                            }
                        }
                    }
                }
            }
        }
        public void CreationContratExterne(EFDbContext _context, VMAffaire tAffaire)
        {
            VMTalent tTalent = new VMTalent();
            Contrat recContrat = new Contrat();

            tTalent = _serviceTalent.GetTalent(Convert.ToDecimal(tAffaire.TALE_ID));
            //???
            //recContrat = _context.Contrat.FirstOrDefault();

            recContrat.AFFA_ID = tAffaire.AFFA_ID;
            recContrat.COTY_CODE = CST_Contrats.STI_TYPE_CONTRAT_CONTRAT;

            recContrat.SOCI_CODE = SocieteCode;
            recContrat.STTU_CODE = CST_Contrats.STI_CONTRAT_STATUT_EN_COURS;

            recContrat.COTR_TALE_CODE = (tTalent.TALE_CODE == null ? tTalent.TALE_CODE : "");
            recContrat.STTU_CODE = CST_Contrats.STI_CONTRAT_STATUT_EN_COURS;


            recContrat.COTR_REDA = CST_Mandats.STI_CONTRAT_EXTERNE_LIB;
            recContrat.COTR_DATE_CREA = DateTime.Now;

            recContrat.COTR_DATE_MODI = DateTime.Now;
            recContrat.COTR_OPER_CODE = tAffaire.AFFA_OPER_CODE;

            _context.Contrat.Add(recContrat);
        }
        public void CreationResume(EFDbContext _context, VMAffaire tAffaire)
        {
            VMTalent tTalent = new VMTalent();
            Contrat recContrat = new Contrat();
            List<Contrat> listContrat = new List<Contrat>();
            //VMContrat recVMContrat =null;
            tTalent = _serviceTalent.GetTalent(Convert.ToDecimal(tAffaire.TALE_ID));
            //     MotCle = (listTalent.TALE_CODE == null ? listTalent.TALE_CODE : "");

            StringBuilder strSQLSelect = new StringBuilder();
            StringBuilder strSQLFrom = new StringBuilder();
            StringBuilder strSQLWhere = new StringBuilder();

            strSQLSelect.AppendLine("SELECT * ");
            strSQLFrom.AppendLine(" FROM CONTRAT");
            strSQLWhere.AppendLine($"  WHERE AFFA_ID ={tAffaire.AFFA_ID}");
            strSQLWhere.AppendLine($"  AND COTY_CODE='{CST_Contrats.STI_TYPE_CONTRAT_RESUME}'");
            strSQLWhere.AppendLine($"  AND SOCI_CODE ={SocieteCode}");
            string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
            recContrat = _context.Database.SqlQuery<Contrat>(sqlDb).ToList().FirstOrDefault();
            listContrat = _context.Database.SqlQuery<Contrat>(sqlDb).ToList();
            if (listContrat.Count > 0)
            {//tAffaire.AFFA_RESUME ???
                if (string.IsNullOrEmpty(tAffaire.AFFA_RESUME))
                {
                    //  _context.Contrat.Remove(recContrat);
                    _context.SaveChanges();
                }
                else
                {

                    //tAffaire.AFFA_RESUME ???
                    //recContrat.COTR_COMM = tAffaire.AFFA_RESUME;
                    //MCA 20/02/2018 :http://nbconseil-helpdesk.com/cockpit/tickets/edit/186
                    updateContratFromAffaire(_context, tAffaire);
                    _context.SaveChanges();

                }
            }
            else
            {
                //tAffaire.AFFA_RESUME ???
                if (!string.IsNullOrEmpty(tAffaire.AFFA_RESUME))
                {
                    recContrat = new Contrat();
                    //GetModelForInsert<VMContrat, Contrat>(recVMContrat);
                    recContrat.AFFA_ID = tAffaire.AFFA_ID;
                    recContrat.COTY_CODE = CST_Contrats.STI_TYPE_CONTRAT_RESUME;

                    recContrat.SOCI_CODE = SocieteCode;
                    recContrat.STTU_CODE = CST_Contrats.STI_CONTRAT_STATUT_EN_COURS;

                    recContrat.COTR_TALE_CODE = (tTalent.TALE_CODE == null ? tTalent.TALE_CODE : "");
                    recContrat.STTU_CODE = CST_Contrats.STI_CONTRAT_STATUT_EN_COURS;


                    recContrat.COTR_REDA = "";
                    recContrat.COTR_DATE_CREA = DateTime.Now;

                    recContrat.COTR_DATE_MODI = DateTime.Now;
                    recContrat.COTR_OPER_CODE = tAffaire.AFFA_OPER_CODE;
                    recContrat.COTR_COMM = tAffaire.AFFA_RESUME;
                    _context.Contrat.Add(recContrat);
                }
            }
        }

        private void updateContratFromAffaire(EFDbContext _context, VMAffaire tAffaire)
        {
            StringBuilder strSQLSelect = new StringBuilder();
            strSQLSelect.AppendLine("update CONTRAT ");
            strSQLSelect.AppendLine($"  set COTR_COMM = {tAffaire.AFFA_RESUME.ToSqlValue()} ");
            strSQLSelect.AppendLine($"  WHERE AFFA_ID ={tAffaire.AFFA_ID}");
            strSQLSelect.AppendLine($"  AND COTY_CODE='{CST_Contrats.STI_TYPE_CONTRAT_RESUME}'");
            strSQLSelect.AppendLine($"  AND SOCI_CODE = '{SocieteCode}' ");
            _context.Database.ExecuteSqlCommand(strSQLSelect.ToString());
        }

        public void ControleMAJWeb(EFDbContext _context, VMAffaire tAffaireAvantChangement, VMAffaire tAffaire)
        {
            bool Rafraichissement = false;
            bool Repris = false;
            bool bCreationRef = true;
            VMReference_CV unRef = new VMReference_CV();
            //    'Si un de ces éléments a changé on MAJ la date de rafraichissement du CV
            if ((tAffaireAvantChangement.ACTI_CODE != tAffaire.ACTI_CODE) || (tAffaireAvantChangement.CATE_OEUV_CODE != tAffaire.CATE_OEUV_CODE) || (tAffaireAvantChangement.OEUV_ID != tAffaire.OEUV_ID) || (tAffaireAvantChangement.AFFA_TRAN_WEB != tAffaire.AFFA_TRAN_WEB) || (tAffaireAvantChangement.AFFA_LIEU != tAffaire.AFFA_LIEU))
            {
                _serviceReferenceCv.MAJDateRafraichissement(_context: _context, dateMAJ: DateTime.Now, affaireId: tAffaire.AFFA_ID);
                _serviceReferenceCv.MAJDateWebAffaire(_context, DateTime.Now, tAffaire.AFFA_ID);
                //NBA 04/03/2021 fiche 869 modification date effectué le (du transfert cV)
                tAffaire.AFFA_TRAN_DATE_EFFE = DateTime.Now;
            }
            //    'Si On coche le transfert Web en modification d'une affaire
            //'On crée la réference si elle n'existe pas
           
            //NBA le 03/06/2021  probleme de creation de reference cv
            //NBA le 13/09/2021 nouvelle modif
            List<VMReference_CV> recRef = _serviceReferenceCv.ListeReference(_context, IdTalent: Convert.ToDecimal(tAffaire.TALE_ID), strSociete: SocieteCode, Rafraichissement: out Rafraichissement, Repris: out Repris);

            if (recRef.Count > 0)
            {  // recRef.MoveFirst
                unRef = recRef.FirstOrDefault();
                foreach (VMReference_CV Ref in recRef)
                {
                    if (Ref.AFFA_ID == tAffaire.AFFA_ID)
                    {
                        bCreationRef = false;
                    }
                }
            }
            if (bCreationRef && tAffaire.AFFA_TRAN_WEB.IsTrue())
            {
                CreationReferenceCV(_context, tAffaire);
                


            }
            //NBA le 13/09/2021 fin nouvelle modif

            if ((tAffaireAvantChangement.AFFA_TRAN_WEB != tAffaire.AFFA_TRAN_WEB) && (tAffaire.AFFA_TRAN_WEB == CST_Common.STI_OUI))
           {
            //List<VMReference_CV> 
                                recRef = _serviceReferenceCv.ListeReference(_context, IdTalent: Convert.ToDecimal(tAffaire.TALE_ID), strSociete: SocieteCode, Rafraichissement: out Rafraichissement, Repris: out Repris);

                if (recRef.Count > 0)
                {  // recRef.MoveFirst
                    unRef = recRef.FirstOrDefault();
                    foreach (VMReference_CV Ref in recRef)
                    {
                        if (Ref.AFFA_ID == tAffaire.AFFA_ID)
                        {
                            bCreationRef = false;
                            VMReference_CV tRefCvUpdate = new VMReference_CV();
                            tRefCvUpdate = _serviceReferenceCv.UneReference(_context, Ref.RECV_ID);
                             
                            tRefCvUpdate = Ref;
                            //NBA 29/06/2021 mise en commentaire de la ligne en dessous et ajout de la ligne au dessus a cause d'un bug
                             //tRefCvUpdate = _serviceReferenceCv.UneReference(Ref.RECV_ID);
                            /*if(tAffaire.ANNEE_CV > 0)
                                tRefCvUpdate.RECV_ANNE = tAffaire.ANNEE_CV;
                            if (tAffaire.ANNEE_FIN_CV > 0)
                                tRefCvUpdate.RECV_FIN = tAffaire.ANNEE_FIN_CV;*/
                            _serviceReferenceCv.ModifReference(_context, tRefCvUpdate);
                        }
                    }
                    if (bCreationRef && tAffaire.AFFA_TRAN_WEB.IsTrue())
                    {
                        CreationReferenceCV(_context, tAffaire);
                    }
                }
                else if (tAffaire.AFFA_TRAN_WEB.IsTrue())
                {
                    CreationReferenceCV(_context, tAffaire);
                }
            }
            
            if ((tAffaireAvantChangement.AFFA_TRAN_WEB != tAffaire.AFFA_TRAN_WEB) && (tAffaire.AFFA_TRAN_WEB == CST_Common.STI_NON))
            {
                //     'En cas de décochage de l'option transfert sur le Web on supprime le référence CV
                //'Modif effectué par VRD le 31/08/2006 sur demande d'EL sans Fiche de Cas
                
                //List<VMReference_CV> 
                    recRef = _serviceReferenceCv.ListeReference(_context, IdTalent: Convert.ToDecimal(tAffaire.TALE_ID), strSociete: SocieteCode, Rafraichissement: out Rafraichissement, Repris: out Repris);
                if (recRef.Count > 0)
                {  // recRef.MoveFirst
                    unRef = recRef.FirstOrDefault();
                    foreach (VMReference_CV Ref in recRef)
                    {
                        if (Ref.AFFA_ID == tAffaire.AFFA_ID)
                        {
                            //        public void Delete(decimal idRefCv, decimal idTalent = 0, decimal idOeuvre = 0, string refCvType = "", decimal idAffaire = 0)
                            //_serviceReferenceCv.Delete(_context, idRefCv: Ref.RECV_ID, idAffaire: Convert.ToDecimal(Ref.AFFA_ID));
                            // SST : 06/09/2021
                            // Na pas passer IdAffaire pour ne pas MAJ l'affaire car sinon bug EF
                            _serviceReferenceCv.Delete(_context, idRefCv: Ref.RECV_ID);
                        }
                    }
                }
            }
        }

        public bool Mandatvalide(decimal? idTalent, string metier, DateTime? dtValidite)
        {
            long Result;
            bool returnValue = false;

            if (idTalent == null || string.IsNullOrEmpty(metier))
                return false;

            Result = _serviceMandat.MandatValide2(idTalent, metier, dtValidite);
            if (Result == 1)
            {
                returnValue = false;
            }
            else
            {
                returnValue = true;
            }
            return returnValue;
        }
        public bool AffaireExiste(string numero)
        {
            decimal idAffaire = 0;
            if (decimal.TryParse(numero, out idAffaire) == false)
            {
                return false;
            }
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Affaire.Any(a => a.AFFA_ID == idAffaire && a.SOCI_CODE == SocieteCode);
            }
        }

        public bool ContratExisteType(decimal idAffaire, string TypeContrat)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Contrat.Any(c => c.AFFA_ID == idAffaire && c.SOCI_CODE == SocieteCode && c.COTY_CODE == TypeContrat);
            }
        }
        public string AffaireEtat(VMAffaire affaire)
        {
            #region codeVb6
            /*
                Public Function Etat(bmessage As Boolean) As Boolean
                'If taAction <> tacCreation Then
                    Etat = True
                    txtEtat.Text = ""
                    If chkWeb.Value = False And fraWeb.Enabled = True Then
                        txtEtat.Text = " - Absence de transfert sur le CV" & vbCrLf
                    End If
                    If txtResume.Text = "" Then
                        txtEtat.Text = txtEtat.Text & " - Absence de résumé" & vbCrLf
                    End If
                    If txtEngagement(0) = "" And txtDate(0) = "" Then
                        txtEtat.Text = txtEtat.Text & " - Absence d'engagement" & vbCrLf
                    End If
                    If taAction <> tacCreation Then
                        If Feuille.cAffaire.ContratExisteType(tAffaire.Id, STI_TYPE_CONTRAT_CONTRAT) = False Then
                            txtEtat.Text = txtEtat.Text & " - Absence de Contrat" & vbCrLf
                        End If
                    Else
                        If tAffaire.ContratInterne = "I" Then
                            txtEtat.Text = txtEtat.Text & " - Absence de Contrat" & vbCrLf
                        End If
                    End If
                    If taAction <> tacCreation Then
                        If Feuille.cAffaire.ContratExisteType(tAffaire.Id, STI_TYPE_CONTRAT_LETTRE_COMMISSION_A) = False And _
                            Feuille.cAffaire.ContratExisteType(tAffaire.Id, STI_TYPE_CONTRAT_LETTRE_COMMISSION_B) = False Then
                            txtEtat.Text = txtEtat.Text & " - Absence de Lettre de commission" & vbCrLf
                        End If
                    Else
                        txtEtat.Text = txtEtat.Text & " - Absence de Lettre de commission" & vbCrLf
                    End If
                    If txtEtat.Text <> "" And bmessage = True Then
                        MsgBox txtEtat.Text
                    End If
                'End If

                End Function
             
             */
            #endregion
            /*
      */

            string txtEtat = "";
            if (affaire.AFFA_TRAN_WEB_BOOL == false && affaire.TRANSFERT_WEB_FRAME_ENABLED == true)
            {
                txtEtat += " - Absence de transfert sur le CV \n";
            }

            if (string.IsNullOrEmpty(affaire.AFFA_RESUME))
            {
                txtEtat += " - Absence de résumé \n";
            }
            if (_servicePlanning.PlanningHasEngagements(affaire.AFFA_PLAN_ID))
            {
                txtEtat += " - Absence d'engagement \n";
            }
            if (affaire.IsNewAffaire == false)
            {
                if (!ContratExisteType(affaire.AFFA_ID, CST_Contrats.STI_TYPE_CONTRAT_CONTRAT))
                {
                    txtEtat += "- Absence de Contrat \n";
                }
            }
            else
            {
                if (affaire.AFFA_CTRT_INTE == "I")
                {
                    txtEtat += "- Absence de Contrat \n";
                }
            }
            if (affaire.IsNewAffaire == false)
            {
                if ((!ContratExisteType(affaire.AFFA_ID, CST_Contrats.STI_TYPE_CONTRAT_LETTRE_COMMISSION_A)) && (!ContratExisteType(affaire.AFFA_ID, CST_Contrats.STI_TYPE_CONTRAT_LETTRE_COMMISSION_B)))
                {
                    txtEtat += " - Absence de Lettre de commission";
                }
            }
            else
            {
                txtEtat += " - Absence de Lettre de commission";
            }


            return txtEtat;
        }



        public void Delete(decimal id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Affaire item = _context.Affaire.FirstOrDefault(i => i.AFFA_ID == id && i.SOCI_CODE == SocieteCode);
                if (item == null)
                    return;
                _context.Affaire.Remove(item);
                _context.SaveChanges();
            }
        }
        public VMModelStateError ControleSaisie(VMAffaire item)
        {
            VMModelStateError modelStateError = new VMModelStateError();

            using (EFDbContext _context = new EFDbContext())
            {

                string szCategorie = null;
                decimal? szContractantCourant = null;
                if (item.TALE_ID != null)
                {
                    if (_serviceTalent.TalentExiste(item.TALE_ID) == false)
                    {
                        modelStateError.FieldName = "Talent";
                        modelStateError.FieldError = "Ce talent n'existe pas";
                        return modelStateError;
                    }
                }

                if (item.OEUV_ID != null)
                {
                    _serviceOeuvre.OeuvreTitre(_context, item.OEUV_ID, ContractantCourant: ref szContractantCourant, Categorie: ref szCategorie);
                    if (!(szCategorie == item.CATE_OEUV_CODE))
                    {
                        //' si c'est une oeuvre gérée (textbox pas accessible) et que la catégorie est diff. alors message
                        modelStateError.FieldName = "Oeuvre";
                        modelStateError.FieldError = "La catégorie sélectionnée doit être identique à la catégorie de l'oeuvre";
                        return modelStateError;
                    }
                }
                if (!string.IsNullOrEmpty(item.ACTI_CODE))
                {
                    DateTime? dtMandat = null;
                    if (item.IsNewAffaire)
                    {
                        dtMandat = DateTime.Now;
                    }
                    else
                    {
                        dtMandat = item.AFFA_DATE_CREA;
                    }
                    /*  SST : 17/08/2017 - Pour pouvoir créer une affaie et valider le test  Pas de mandat valide pour ce talent avec ce métier 
                    Voici un scénario de mandat valide : TALE_ID : 401935, Activité : Comédien
                    --> Le mandat en cours est  : Artiste interprète du 2017-01-01 2019-12-31
                    Sinon, voici la requête pour le jeu de test
                    select talent.tale_id, talent.TALE_PSEU_NOM, Mandat.METI_CODE, 
                    Metier.METI_LIBE, Activite.ACTI_LIBE,    Mandat.MAND_DATE_DEBU, Mandat.MAND_DATE_FIN, Mandat.MAND_TACI_RECO from Mandat
                   inner join talent on talent.tale_id = Mandat.TALE_ID
                   inner join Metier on Metier.METI_CODE = Mandat.METI_CODE
                   inner join Activite on Metier.METI_CODE = Activite.METI_CODE
                   where MAND_DATE_DEBU >= '01/01/2017' and Mandat.SOCI_CODE = '001'
                   order by Mandat.MAND_DATE_FIN desc
    */
                    //' on controle la validite du mandat % date de creation de l'affaire
                    if (item.IsNewAffaire && !Mandatvalide(item.TALE_ID, item.METI_CODE, dtMandat))
                    {
                        modelStateError.FieldName = "Mandat";
                        modelStateError.FieldError = "Pas de mandat valide pour ce talent avec ce métier";
                        return modelStateError;
                    }
                }

                /*
                 *     ' si la catégorie est gérée alors l'oeuvre est obligatoire
            If txtOeuvre.Text = "" And bl And RecupChampCbo(cboCategorie, "CATE_OEUV_GEST") = STI_OUI Then
                    MessageStatus "L'oeuvre est obligatoire", vbRed
                    bl = False
                    tabAffaire.Tab = 0
                    txtOeuvre.SetFocus
            End If
                 */
                if (item.OEUV_ID == null)
                {
                    if (item.CATE_OEUV_GEST == CST_Common.STI_OUI)
                    {
                        modelStateError.FieldName = "Oeuvre";
                        modelStateError.FieldError = "Ce champs est obligatoire";
                        return modelStateError;
                    }
                    else if (string.IsNullOrEmpty(item.AFFA_LIBE))
                    {
                        // SST 17/08/2047
                        /*
                         Pour teser ce cas, prendre la catégorie d'oeuvre "Chanson" par exemple 
                         SInon cet SQL remonte les catégories CATE_OEUV_GEST  'N'
                            select  * from Categorie_Oeuvre where CATE_OEUV_GEST = 'N'
                         */
                        modelStateError.FieldName = "Libellé";
                        modelStateError.FieldError = "Ce champs est obligatoire";
                        return modelStateError;
                    }
                }

                //'Impossible de créer une affaire avec une oeuvre de regroupement
                if (item.OEUV_ID != null)
                {
                    if (_serviceOeuvre.HasOeuvreDependante(item.OEUV_ID))
                    {
                        modelStateError.FieldName = "Oeuvre";
                        modelStateError.FieldError = "Impossible de sélectionner cette oeuvre car elle est une oeuvre de regroupement.";
                        return modelStateError;
                    }

                    VMOeuvre viewModelOeuvre = _serviceOeuvre.UneOeuvre(item.OEUV_ID);
                    if (viewModelOeuvre.OEUV_PILO == CST_Common.STI_OUI)
                    {
                        modelStateError.FieldName = "Oeuvre";
                        modelStateError.FieldError = "Impossible de sélectionner cette oeuvre car elle est une oeuvre pilote.";
                        return modelStateError;
                    }
                }
                if ((item.AFFA_COMM_TAUX.GetDecimalValue() > 100))
                {
                    modelStateError.FieldName = "Affaire";
                    modelStateError.FieldError = "La taux de commisionnement doit être inférieur à 100.";
                    return modelStateError;
                }

                //' la somme des pct doit être égale à 100
                // tester d'abord s'il y a des agents saisis
                if (string.IsNullOrEmpty(item.AFFA_AGIN_COUR_COD1) == false
                    || string.IsNullOrEmpty(item.AFFA_AGIN_COUR_COD2) == false
                    || string.IsNullOrEmpty(item.AFFA_AGIN_COUR_COD3) == false
                    || string.IsNullOrEmpty(item.AFFA_AGEX_COUR_CODE) == false)
                {

                    if (((item.AFFA_AGIN_COUR_PCT1.ToIntValue(false) + item.AFFA_AGIN_COUR_PCT2.ToIntValue(false)
                        + item.AFFA_AGIN_COUR_PCT3.ToIntValue(false) + item.AFFA_AGEX_COUR_PCTG.ToIntValue(false))) != 100)
                    {
                        modelStateError.FieldName = "Affaire";
                        modelStateError.FieldError = "La somme des commissions doit valoir 100";
                        return modelStateError;
                    }
                }
                //'les pcts des agents ne peuvent pas être à 0
                if (!string.IsNullOrEmpty(item.AFFA_AGIN_ORIG_COD1)
                    && item.AFFA_AGIN_ORIG_PCT1.GetDecimalValue() == 0)
                {
                    modelStateError.FieldName = "Agent 1 Orig.";
                    modelStateError.FieldError = "L'agent et son taux de commission doivent être indiqués et différents de 0.";
                    return modelStateError;
                }
                // 'Impossible de partager une affaire sur le même agent
                if (((!string.IsNullOrEmpty(item.AFFA_AGIN_ORIG_COD1) && ((item.AFFA_AGIN_ORIG_COD1 == item.AFFA_AGIN_ORIG_COD2) || (item.AFFA_AGIN_ORIG_COD1 == item.AFFA_AGIN_ORIG_COD3))) || (!string.IsNullOrEmpty(item.AFFA_AGIN_ORIG_COD2) && (item.AFFA_AGIN_ORIG_COD2 == item.AFFA_AGIN_ORIG_COD3))))
                {
                    modelStateError.FieldName = "Agent 1 Orig.";
                    modelStateError.FieldError = "Il est impossible de partager une affaire sur le même agent.";
                    return modelStateError;
                }
                //'les pcts des agents ne peuvent pas être à 0
                if (!string.IsNullOrEmpty(item.AFFA_AGIN_ORIG_COD2)
                    && item.AFFA_AGIN_ORIG_PCT2.GetDecimalValue() == 0)
                {
                    modelStateError.FieldName = "Agent 2 Orig.";
                    modelStateError.FieldError = "L'agent et son taux de commission doivent être indiqués et différents de 0.";
                    return modelStateError;
                }
                if (!string.IsNullOrEmpty(item.AFFA_AGIN_ORIG_COD3)
                    && item.AFFA_AGIN_ORIG_PCT3.GetDecimalValue() == 0)
                {
                    modelStateError.FieldName = "Agent 3 Orig.";
                    modelStateError.FieldError = "L'agent et son taux de commission doivent être indiqués et différents de 0.";
                    return modelStateError;
                }
                if (!string.IsNullOrEmpty(item.AFFA_AGEX_ORIG_CODE)
                    && item.AFFA_AGEX_ORIG_PCTG.GetDecimalValue() == 0)
                {
                    modelStateError.FieldName = "Agent Ext.";
                    modelStateError.FieldError = "L'agent et son taux de commission doivent être indiqués et différents de 0.\n";
                    return modelStateError;
                }
                if (!string.IsNullOrEmpty(item.AFFA_TYPE_CLOT) && item.AFFA_TERM_DATE == null)
                {
                    modelStateError.FieldName = "Affaire";
                    modelStateError.FieldError = $"Date de terminaison ({_serviceService.GetLibelleException(801)})";
                    return modelStateError;
                }

                /*
            If bl And fraDeclaration.Enabled = True And txtDateDeclaration.Text <> "" Then
                If IsDate("01/" & txtDateDeclaration.Text) Then
                    If cboCatProfessionnelle.BoundText = "" Then
                        MessageStatus "801  Catégorie professionnelle (" & cService.RecupErreur(801) & ")"
                        bl = False

                        tabAffaire.Tab = 2
                        cboCatProfessionnelle.SetFocus
                    End If
                Else
                    MessageStatus "La date de déclaration n'est pas valide.", vbRed
                    bl = False
                    tabAffaire.Tab = 2
                    txtDateDeclaration.SetFocus
                End If
            End If
                 */
                if (CurrentUser.DroitDomaines.Contains(CST_Droits.STI_DROIT_MAIN_D_OEUVRE) == true // c'est à dire fraDeclaration.Enabled = True 
                    && item.AFFA_PLAN_DECL != null && string.IsNullOrEmpty(item.CATE_OEUV_CODE))
                {
                    modelStateError.FieldName = "Date de déclaration";
                    modelStateError.FieldError = $"La date a été saisie sans que la catégorie professionnelle soit renseignée";
                    return modelStateError;
                }
                /* Call MsgBox("Impossible de créer ou modifier cette affaire." & vbCrLf & _
                "Une affaire existe déjà avec le même talent, la même activité, la même oeuvre et le même contratactant. (" & szDoublonAffaire & ")", vbCritical)
                bOK = False
                */
                string szDoublonAffaire = null;
                if (item.AFFA_PROL == CST_Common.STI_NON
                  && item.SEAC_CODE != CST_Oeuvres.STI_CODE_THEA.Substring(0, 3)
                  && item.OEUV_ID != null)
                {
                    szDoublonAffaire = DoublonAffaire(item);
                }
                if (string.IsNullOrEmpty(szDoublonAffaire) == false)
                {
                    if (CurrentUser.DroitDomaines.Contains(CST_Droits.STI_DROIT_VALIDATION_AFFAIRE) == false)
                    {
                        modelStateError.FieldName = "Affaire ";
                        modelStateError.FieldError = $"Impossible de créer ou modifier cette affaire.Une affaire existe déjà avec le même talent, la même activité, la même oeuvre et le même contratactant {szDoublonAffaire}";
                        return modelStateError;
                    }
                }
                return modelStateError;

            }
        }
        public List<VMDataRule> ControleSaisieAvecForcage(VMAffaire item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();

            using (EFDbContext _context = new EFDbContext())
            {

                VMItemDeleted itemDeleted = null;

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContractant>(item.AFFA_CONT_COUR_ID?.ToString());
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le contractant courant est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                // Contractant douteux
                /*

                If txtContCour <> "" And bl Then
                    If Feuille.cAffaire.ContractantDouteux(txtContCour) Then
                        If MsgBox("Le contractant courant est douteux." & vbCrLf & _
                                    "Voulez vous forcer son utilisation ?", vbQuestion + vbYesNo) = vbYes Then
                            Forcage = True
                        Else
                            Forcage = False
                            tabAffaire.Tab = 0
                            txtContCour.SetFocus
                            bl = False
                        End If
                    End If
                End If                  
                */
                if (item.AFFA_CONT_COUR_ID != null)
                {
                    if (_serviceContractant.IsContractantDouteux(item.AFFA_CONT_COUR_ID.Value))
                    {
                        modelStateErrorList.Add(new VMDataRule("Le contractant courant est douteux."));
                    }
                }

                /*
                    If txtOeuvre.Text <> "" And bl Then
                        Call Feuille.cAffaire.OeuvreTitre(txtOeuvre.Text, ContractantCourantDeLOeuvre)
                        If txtNouveauContCourant <> "" Then
                            If ContractantCourantDeLOeuvre <> txtNouveauContCourant.Text And Trim(ContractantCourantDeLOeuvre) <> "" Then
                                'tabAffaire.Tab = 1
                                If MsgBox("Le contractant de l'oeuvre est différent du contractant courant, souhaitez-vous continuer ?", vbYesNo, App.ProductName) = vbNo Then bl = False
                            End If
                        Else
                            If ContractantCourantDeLOeuvre <> txtContCour.Text And Trim(ContractantCourantDeLOeuvre) <> "" Then
                                'tabAffaire.Tab = 1
                                If MsgBox("Le contractant de l'oeuvre est différent du contractant courant, souhaitez-vous continuer ?", vbYesNo, App.ProductName) = vbNo Then bl = False
                            End If
                        End If
                    End If* 
                */

                if (item.OEUV_ID != null)
                {
                    string szCategorie = null;
                    decimal? szContractantCourant = null;
                    _serviceOeuvre.OeuvreTitre(_context, item.OEUV_ID, ContractantCourant: ref szContractantCourant, Categorie: ref szCategorie);

                    if (item.AFFA_CONT_COUR_ID != null && item.AFFA_CONT_COUR_ID != szContractantCourant)
                    {
                        modelStateErrorList.Add(new VMDataRule("Le contractant de l'oeuvre est différent du contractant courant de l'affaire"));
                    }
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContractant>(item.AFFA_CONT_SUBR_ID?.ToString());
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le contractant subrogé est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }
                if (item.AFFA_CONT_SUBR_ID != null)
                {
                    if (_serviceContractant.IsContractantDouteux(item.AFFA_CONT_SUBR_ID.Value))
                    {
                        modelStateErrorList.Add(new VMDataRule("Le contractant subrogé est douteux."));
                    }
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMOeuvre>(item.OEUV_ID?.ToString());
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"L'oeuvre sélectionnée est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMActivite>(item.ACTI_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"L'activité sélectionnée est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMCategorie_Oeuvre>(item.CATE_OEUV_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"La catégorie d'oeuvre sélectionnée est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMAgent>(item.AFFA_AGIN_COUR_COD1);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"L'agent int 1 sélectionné est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMAgent>(item.AFFA_AGIN_COUR_COD2);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"L'agent int 2 sélectionné est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMAgent>(item.AFFA_AGIN_COUR_COD3);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"L'agent int 3 sélectionné est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMAgent>(item.AFFA_AGEX_COUR_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"L'agent ext. sélectionné est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContact_compta>(item.COMP_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le comptable sélectionné est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMAssistante>(item.ASSI_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"L'assistante sélectionnée est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContact_presse>(item.PRES_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"La relation extérieure sélectionnée est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContact_juridique>(item.JURI_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le contact juridique sélectionné est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }
                /*
                     If bl And fraDeclaration.Enabled = True And txtDateDeclaration.Text <> "" Then
                         If bl Then
                             If TesterNull(tAffaire.DateDeclaration, "0") <> CDate("01/" & txtDateDeclaration.Text) Or TesterNull(tAffaire.DateDeclaration, "") = "" Then
                                 If Feuille.cAffaire.RechercheMoisTraite(txtDateDeclaration) <> "" Then
                                     tabAffaire.Tab = 2
                                     If MsgBox("La déclaration du mois de " & Format(CDate("01/" & txtDateDeclaration.Text), "mmmm yyyy") & " a déjà été édité." & vbCrLf & "Voulez-vous forcer la saisie de " & txtDateDeclaration & "?", vbYesNo) = vbYes Then
                                         bl = True
                                     Else
                                         bl = False
                                     End If
                                 End If
                             End If
                         End If
                     End If
                */

                if (CurrentUser.DroitDomaines.Contains(CST_Droits.STI_DROIT_MAIN_D_OEUVRE) == true // c'est à dire fraDeclaration.Enabled = True 
              && item.AFFA_PLAN_DECL != null)
                {
                    // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                    VMAffaire itemExisting = GetAffaire(item.AFFA_ID, loadExtraData: false);

                    if (itemExisting.AFFA_PLAN_DECL != item.AFFA_PLAN_DECL)
                    {
                        if (RechercheMoisTraite(item.AFFA_PLAN_DECL) != null)
                        {
                            modelStateErrorList.Add(new VMDataRule($"La déclaration du mois de {item.AFFA_PLAN_DECL.ToShortDate()} a déjà été éditée"));
                        }
                    }
                }
                //'Test les doublon de l'affaire
                string szDoublonAffaire = "";
                #region szDoublonAffaire
                /* If tAffaire.Prolongation = STI_NON And tAffaire.secteuractivite <> Left(STI_CODE_THEA, 3) And Not IsNull(tAffaire.OeuvreID) Then
                szDoublonAffaire = Feuille.cAffaire.DoublonAffaire(CStr(tAffaire.TalentID), CStr(tAffaire.OeuvreID), CStr(tAffaire.ContCourant), CStr(tAffaire.Activite), CStr(tAffaire.Id))
        End If
        If szDoublonAffaire <> "" Then
            If DicDroit(CStr(STI_DROIT_VALIDATION_AFFAIRE)) Then
                If MsgBox("Une affaire existe déjà avec le même talent, la même activité, la même oeuvre et le même contratactant (" & szDoublonAffaire & ")." & vbCrLf & _
                "Voulez-vous continuer l'enregistrement de cette affaire?", vbCritical + vbYesNo) = vbYes Then
                    bOK = True
                Else
                    bOK = False
                End If
            Else
                Call MsgBox("Impossible de créer ou modifier cette affaire." & vbCrLf & _
                "Une affaire existe déjà avec le même talent, la même activité, la même oeuvre et le même contratactant. (" & szDoublonAffaire & ")", vbCritical)
                bOK = False
            End If
        Else
            bOK = True
        End If*/
                #endregion
                if (item.AFFA_PROL == CST_Common.STI_NON
                    && item.SEAC_CODE != CST_Oeuvres.STI_CODE_THEA.Substring(0, 3)
                    && item.OEUV_ID != null)
                {
                    szDoublonAffaire = DoublonAffaire(item);
                }
                if (string.IsNullOrEmpty(szDoublonAffaire) == false)
                {
                    if (CurrentUser.DroitDomaines.Contains(CST_Droits.STI_DROIT_VALIDATION_AFFAIRE) == true)
                    {
                        modelStateErrorList.Add(new VMDataRule($"Une affaire existe déjà avec le même talent, la même activité, la même oeuvre et le même contratactant {szDoublonAffaire} Voulez-vous continuer l'enregistrement de cette affaire "));
                    }
                }
            }
            return modelStateErrorList;
        }

        private string DoublonAffaire(VMAffaire item)
        {


            StringBuilder szSQL = new StringBuilder(" ");
            string doublonAffaire = null;
            if (item.AFFA_ID != 0)
                szSQL.AppendLine($" SELECT AFFA_ID FROM AFFAIRE WHERE AFFA_ID <> {item.AFFA_ID} AND ");
            else
                szSQL.AppendLine(" SELECT AFFA_ID FROM AFFAIRE WHERE ");

            szSQL.AppendLine($" TALE_ID = {item.TALE_ID}");
            if (item.OEUV_ID != null)
                szSQL.AppendLine($" AND OEUV_ID ={item.OEUV_ID} ");
            if (item.AFFA_CONT_COUR_ID != null)
                szSQL.AppendLine($" AND AFFA_CONT_COUR_ID ={item.AFFA_CONT_COUR_ID} ");
            szSQL.AppendLine($" AND ACTI_CODE ='{item.ACTI_CODE}'");
            szSQL.AppendLine($" AND AFFA_PROL <>'{CST_Common.STI_OUI}'");
            using (EFDbContext _context = new EFDbContext())
            {

                // SST : Il ne faut pas de check de doublons lors de la terminaison d'affaire
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/813
                // On vérifie si l'affaire n'était pas clôturée
                if (!string.IsNullOrEmpty(item.AFFA_TERM_OPER))
                {
                    string isAffaireDbColutree = _context.Database.SqlQuery<string>("SELECT ISNULL(LTRIM(RTRIM(AFFA_TERM_OPER)), '') " +
                        "FROM AFFAIRE WHERE AFFA_ID = " + item.AFFA_ID).FirstOrDefault();
                    if (string.IsNullOrEmpty(isAffaireDbColutree))
                    {
                        // C'est à dire que l'utilisateur courant a demandé une terminaison de l'affaire
                        return string.Empty; // aps de doublons
                    }
                }




                List<VMAffaire> listItem = _context.Database.SqlQuery<VMAffaire>(szSQL.ToString())?.ToList();
                if (listItem.Any() == false)
                    return doublonAffaire;
                foreach (VMAffaire vmAffaire in listItem)
                {
                    doublonAffaire += vmAffaire.AFFA_ID + " ";
                }
                return doublonAffaire;
            }
            //If rec.RecordCount > 0 Then
            //    rec.MoveFirst
            //    Do Until rec.EOF
            //        DoublonAf faire = DoublonAffaire & " " & rec.Fields("AFFA_ID")
            //        rec.MoveNext
            //    Loop
            //End If
        }

        public DateTime? RechercheMoisTraite(DateTime? dateDecl)
        {
            /*
    Public Function RechercheMoisTraite(MoisAnnee As String) As String

    On Error GoTo Gestion_err

    Dim szSQL As String
    Dim recDateTrai As ADODB.Recordset

    Set recDateTrai = New ADODB.Recordset
    szSQL = " SELECT AFFA_PLAN_TRAI FROM AFFAIRE " & _
           " WHERE AFFA_PLAN_DECL = '" & CDate("01 " & MoisAnnee) & "'" & _
           " AND NOT AFFA_PLAN_TRAI IS NULL "
    With recDateTrai
        .Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
        If Not .EOF And Not .BOF Then
            .MoveFirst
            RechercheMoisTraite = CStr(.Fields("AFFA_PLAN_TRAI"))
        Else
            RechercheMoisTraite = ""
        End If             
             */
            using (EFDbContext _context = new EFDbContext())
            {

                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT AFFA_PLAN_TRAI FROM AFFAIRE ");
                strSQL.AppendLine($" WHERE AFFA_PLAN_DECL = '{dateDecl.ToSqlDate()}'");
                strSQL.AppendLine(" AND NOT AFFA_PLAN_TRAI IS NULL ");
                List<VMAffaire> listItem = _context.Database.SqlQuery<VMAffaire>(strSQL.ToString())?.ToList();
                if (listItem.Any())
                {
                    VMAffaire item = listItem.FirstOrDefault();
                    return item?.AFFA_PLAN_TRAI;
                }
            }
            return null;
        }

        [BatchMethod(STIClass = "STIaffaire", Vb6Function = "ListeAffairesByOeuvre")]
        public List<VMAffaire> GetListeAffairesByOeuvre(decimal idOeuvre)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMAffaire> listItem = new List<VMAffaire>();
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine("SELECT AFFAIRE.AFFA_ID,Affaire.CATE_OEUV_CODE as Categorie, ");
                strSQL.AppendLine($" case Affaire.AFFA_PROL  when '{CST_Common.STI_OUI}' then 'P' ELSE '' end as Prolongation,AFFA_LIBE as Libelle,AFFA_TALE_NOM,");
                strSQL.AppendLine(" ACTI_CODE as Activite,METI_CODE as Metier,AFFA_CONT_NOM as ContCourant,");
                strSQL.AppendLine(" AFFA_AGIN_COUR_COD1 as Agent1,AFFA_TYPE_CLOT as Terminaison,AFFA_COMM_MODE as ModeCommission,");
                strSQL.AppendLine(" AFFA_CLAU_PCTG as Clauses,AFFA_PREV_GLOB as MtEstime,");
                strSQL.AppendLine($" case AFFA_TALE_DCD when '{CST_Common.STI_OUI}' then '{CST_Common.STI_DECES}' end, ");
                strSQL.AppendLine(" AFFA_AGIN_COUR_COD2 as Agent2,AFFA_AGIN_COUR_COD3 as Agent3,AFFA_AGEX_COUR_CODE as AgentExt,");
                strSQL.AppendLine(" Affaire.OEUV_ID as Oeuvre,MONN_CODE as Monnaie,AFFA_PREV_DEVI as MtGlobal,");
                strSQL.AppendLine(" CONVERT(char(10), AFFA_DATE_CREA,103) as Creation,ASSI_CODE as Assistante, AFFAIRE.COMP_CODE as Comptable,");
                strSQL.AppendLine(" PRES_CODE as Presse,AFFA_OPER_CODE as Operateur, CONVERT(char(10), AFFA_DATE_MODI,103) as Modif,");
                strSQL.AppendLine(" AFFA_CTRT_INTE as Interne,Affaire.soci_code,AFFA_VALI,AFFA_DATE_CREA, AFFA_DATE_MODI,");
                strSQL.AppendLine(" AFFA_COMM_MODE,AFFA_COMM_TAUX,AFFAIRE.TALE_ID,AFFA_CONT_COUR_ID,AFFA_ROLE_TENU,AFFA_DATE_FIN_DROI,AFFA_PROL,OEUV_DATE_SORT, Oeuvre.Oeuv_Titr ");
                strSQL.AppendLine(" FROM Affaire LEFT JOIN Oeuvre on Affaire.OEUV_ID=Oeuvre.OEUV_ID");
                strSQL.AppendLine($" where Affaire.OEUV_ID ={idOeuvre}");
                strSQL.AppendLine(" and ( AFFA_CLAU_PCTG = 'O' )");
                strSQL.AppendLine(" AND  ( AFFA_TYPE_CLOT = '' OR AFFA_TYPE_CLOT IS NULL )");
                strSQL.AppendLine(" AND  Affaire.SOCI_CODE <> '003'");

                listItem = _context.Database.SqlQuery<VMAffaire>(strSQL.ToString())?.ToList();
                return listItem;
            }
        }
        public List<VMAffaire> GetLstAffaireP(decimal? idTalent, decimal? idOeuvre)
        {
            string ChaineSQL = "SELECT AFFA_ID " +
                "FROM Affaire " +
                $"WHERE OEUV_ID='{idOeuvre}' " +
                    $"AND tale_id IN (SELECT '{idTalent}' AS TALE_ID " +
                                    "UNION " +
                                    "SELECT rtrim(ltrim(t1.TALE_ID)) " +
                                    "FROM talent t1 LEFT JOIN talent t2 ON t1.TALE_STAT=t2.tale_id AND t1.SOCI_CODE=t2.SOCI_CODE " +
                                    $"WHERE t1.SOCI_CODE='{SocieteCode}' AND t1.STAT_TALE_CODE='SOC' AND t2.TALE_ID='{idTalent}')";

            using (EFDbContext _context = new EFDbContext())
            {
                List<VMAffaire> lstAffairePhysic = _context.Database.SqlQuery<VMAffaire>(ChaineSQL).ToList();
                return lstAffairePhysic;
            }
        }
        public List<VMAffaire> GetLstAffaireM(decimal? idTalent, decimal? idOeuvre)
        {
            string ChaineSQL = "SELECT AFFA_ID " +
                                "FROM Affaire " +
                                $"WHERE OEUV_ID='{idOeuvre}' " +
                                $"AND tale_id IN (SELECT '{idTalent}' AS TALE_ID " +
                                "UNION " +
                                "SELECT rtrim(ltrim(t2.TALE_ID)) " +
                                "FROM talent t1 LEFT JOIN talent t2 ON t1.TALE_STAT=t2.tale_id AND t1.SOCI_CODE=t2.SOCI_CODE " +
                                $"WHERE t1.SOCI_CODE='{SocieteCode}' AND t1.tale_id='{idTalent}')";
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMAffaire> lstAffairePhysic = _context.Database.SqlQuery<VMAffaire>(ChaineSQL).ToList();
                return lstAffairePhysic;
            }
        }

        public List<VMDataRule> ControleSuppressionAffaire(decimal idAffaire)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            using (EFDbContext _context = new EFDbContext())
            {
                if (_context.Echeance.Any(m => m.AFFA_ID == idAffaire))
                {
                    modelStateErrorList.Add(new VMDataRule("Vous ne pouvez pas supprimer une affaire ayant des echeances !"));
                }
                return modelStateErrorList;
            }
        }
        public void DeleteAffaire(decimal idAffaire)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        int nbrRowsAffaireDeleted = _context.PS_DELETE_AFFAIRE(idAffaire, SocieteCode);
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

        //public void DeleteAffaire(decimal idAffaire)
        //{
        //    string sqlConnection = ConfigurationManager.ConnectionStrings["EFDbContext"].ConnectionString.ToSqlConnection();
        //    using (SqlConnection connection = new SqlConnection(sqlConnection))
        //    {
        //        connection.Open();
        //        using (SqlTransaction transaction = connection.BeginTransaction())
        //        {
        //            try
        //            {
        //                //connection.ConnectionString = ConfigurationManager.ConnectionStrings["EFDbContext"].ConnectionString.ToSqlConnection();
        //                //connection.Open();
        //                SqlCommand cmd = new SqlCommand();
        //                cmd.Connection = connection;
        //                cmd.Transaction = transaction;
        //                cmd.CommandText = "PS_DELETE_AFFAIRE";
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.Add("@Affa_ID", SqlDbType.Decimal).Value = idAffaire;
        //                cmd.Parameters.Add("@sociCode", SqlDbType.VarChar).Value = SocieteCode;
        //                cmd.ExecuteNonQuery();

        //                transaction.Commit();
        //                connection.Close();
        //            }
        //            catch (System.Exception ex)
        //            {
        //                transaction.Rollback();
        //                throw;
        //            }
        //        }
        //    }
        //}

        //public void DeleteAffaire(decimal idAffaire)
        //{

        //    using (EFDbContext _context = new EFDbContext())
        //    {
        //        using (var dbContextTransaction = _context.Database.BeginTransaction())
        //        {
        //            try
        //            {
        //                string ChaineSQL = " DELETE FROM  Affaire ";
        //                ChaineSQL += $" WHERE AFFA_ID ={idAffaire.GetDecimalValue()}";
        //                _context.Database.ExecuteSqlCommand(ChaineSQL);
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
        public VMAffaire SaveValidationAffaire(VMAffaire vm)
        {
            StringBuilder strUpdate = new StringBuilder();
            using (EFDbContext _context = new EFDbContext())
            {
                strUpdate.AppendLine(" UPDATE Affaire ");
                strUpdate.AppendLine($" set AFFA_OPER_VALI = {vm.AFFA_OPER_VALI.ToSqlValue()} ");
                strUpdate.AppendLine($" , AFFA_VALI = {vm.AFFA_VALI_BOOL.ToStrBool().ToSqlValue()} ");
                strUpdate.AppendLine($" , AFFA_DATE_VALI   = {vm.AFFA_DATE_VALI.ToSqlValue()} ");
                strUpdate.AppendLine($" where AFFA_ID = {vm.AFFA_ID}");
                _context.Database.ExecuteSqlCommand(strUpdate.ToString());
            }
            return vm;
        }
    }
}

