using Ngdm.App.Business.Base;
using DataSourceRequest = Kendo.Mvc.UI.DataSourceRequest;
using DataSourceResult = Kendo.Mvc.UI.DataSourceResult;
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
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Compteurs
{
    public class ServiceCompteurs : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        private ServiceComptages _serviceComptages = null;
        MappingContext<AutoMapperCompteurConfig> _mappingContext = null;

        public ServiceCompteurs(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperCompteurConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
            _serviceComptages = new ServiceComptages(CurrentUser);
        }

        public List<VMCompteur> Liste(ISearchCritere critere)
        {
            return (List<VMCompteur>)ListeGrille(critere, null).Data;
        }

        // Colonnes du SELECT de ListeGrille utilisables pour le tri et les filtres de la grille faits par SQL Server
        // (les colonnes ajoutées selon le mode de liste sont ajoutées dans ListeGrille)
        private static readonly string[] ColonnesGrille =
        {
            "CPTR_ID", "TYCT_CODE", "STCO_CODE", "CPTR_DESI", "CPTR_CUMU_ENTR", "CPTR_CUMU_HERT", "CPTR_CUMU_MONT_HERT",
            "CPTR_CUMU_NHER", "CPTR_CUMU_MONT_NHER", "CPTR_CUMU_BENE", "CPTR_DATE_SORT", "CPTR_APPE_COUT", "CPTR_ACTI",
            "CPTR_APPE_COMP", "CPTR_APPE_DATE", "PERI_LIBE", "DATE_APPEL_PROCHAINE", "STCO_LIBE", "CPTR_OPER_CODE",
            "CPTR_DATE_CREA", "CPTR_DATE_MODI", "CATE_OEUV_CODE"
        };

        /// <summary>
        /// Liste des compteurs pour la grille : seule la page affichée est lue (tri, filtres de colonne et pagination
        /// faits par SQL Server, voir RequeteGrilleSql.LirePage). Si la grille demande un tri ou un filtre non traduisible
        /// en SQL, ou si dsRequest est null : liste complète, triée/filtrée en mémoire par Kendo (ancien fonctionnement).
        /// </summary>
        public DataSourceResult ListeGrille(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMCompteur> listViewModel = new List<VMCompteur>();
                HashSet<string> colonnesGrille = new HashSet<string>(ColonnesGrille, StringComparer.Ordinal);

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLOrder = new StringBuilder(" Order by ");
                strSQLSelect.AppendLine(" SELECT COMPTEUR.CPTR_ID, COMPTEUR.TYCT_CODE, COMPTEUR.STCO_CODE, COMPTEUR.CPTR_DESI, ");
                strSQLSelect.AppendLine(" COMPTEUR.CPTR_CUMU_ENTR, COMPTEUR.CPTR_CUMU_HERT, COMPTEUR.CPTR_CUMU_MONT_HERT, COMPTEUR.CPTR_CUMU_NHER, ");
                strSQLSelect.AppendLine(" COMPTEUR.CPTR_CUMU_MONT_NHER, COMPTEUR.CPTR_CUMU_BENE, COMPTEUR.CPTR_DATE_SORT, COMPTEUR.CPTR_APPE_COUT,  ");
                strSQLSelect.AppendLine(" COMPTEUR.CPTR_ACTI, COMPTEUR.CPTR_APPE_COMP, COMPTEUR.CPTR_APPE_DATE, PEAP.PERI_LIBE,  ");
                strSQLSelect.AppendLine(" DATEADD(M, PERI_MOIS, CPTR_APPE_DATE) as DATE_APPEL_PROCHAINE , STCO.STCO_LIBE,  ");
                strSQLSelect.AppendLine(" CPTR_OPER_CODE, CPTR_DATE_CREA, CPTR_DATE_MODI ");
                strSQLSelect.AppendLine(" ,COMPTEUR.CATE_OEUV_CODE ");


                strSQLFrom.AppendLine(" FROM COMPTEUR  ");
                strSQLFrom.AppendLine(" LEFT JOIN PERIODICITE_APPEL PEAP ON PEAP.PERI_CODE = COMPTEUR.PERI_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN SOUS_TYPE_COMPTEUR STCO ON STCO.STCO_CODE = COMPTEUR.STCO_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN CATEGORIE_OEUVRE CAOE ON CAOE.CATE_OEUV_CODE = COMPTEUR.CATE_OEUV_CODE ");

                strSQLWhere.AppendLine($" AND COMPTEUR.TYCT_CODE = '{critere.CritereType}'");

                // on cherche un sous-type précis si précisé
                if (string.IsNullOrEmpty(critere.CritereSousType) == false)
                {
                    strSQLWhere.AppendLine($" AND COMPTEUR.STCO_CODE = '{critere.CritereSousType}'");
                }
                // on spécifie le statut (actif/inactif) si précisé
                if (string.IsNullOrEmpty(critere.CritereEtat) == false)
                {
                    strSQLWhere.AppendLine($" AND COMPTEUR.CPTR_ACTI = '{critere.CritereEtat}'");
                }

                switch (critere.ListMode)
                {
                    case EnumListMode.ListCompteurOeuvre:
                        #region CodeVb6 - VB6 Equivalent frmCompteurs
                        /*
                             szSQL = ""
                        szSQL = " SELECT CPTR_ID, COMPTEUR.TYCT_CODE, COMPTEUR.STCO_CODE, CPTR_DESI, CPTR_CUMU_ENTR, CPTR_CUMU_HERT, " & _
                                " CPTR_CUMU_MONT_HERT, CPTR_CUMU_NHER, CPTR_CUMU_MONT_NHER, CPTR_CUMU_BENE, CPTR_DATE_SORT, CPTR_APPE_COUT, " & _
                                " CPTR_ACTI, CPTR_APPE_COMP, CPTR_APPE_DATE, PERI_LIBE, DATEADD(M, PERI_MOIS, CPTR_APPE_DATE), " & _
                                " *, STCO_LIBE FROM COMPTEUR " & _
                                " LEFT JOIN PERIODICITE_APPEL PEAP ON PEAP.PERI_CODE = COMPTEUR.PERI_CODE " & _
                                " LEFT JOIN SOUS_TYPE_COMPTEUR STCO ON STCO.STCO_CODE = COMPTEUR.STCO_CODE " & _
                                " WHERE COMPTEUR.TYCT_CODE = '" & TypeCompteur & "' AND OEUV_ID = '" & IdOeuvre & "' "

                    'on cherche un sous-type précis si précisé
                        If SousTypeCompteur <> "" Then
                            szSQL = szSQL & " AND COMPTEUR.STCO_CODE = '" & SousTypeCompteur & "' "
                        End If
                        */

                        #endregion
                        strSQLWhere.AppendLine($" AND COMPTEUR.OEUV_ID = {critere.CritereItemId} ");
                        break;
                    case EnumListMode.MvvmSelector_ListCompteurClause:
                        strSQLWhere.AppendLine($" AND AFFAIRE.AFFA_ID = {critere.CritereItemId} ");
                        strSQLFrom.AppendLine(" LEFT JOIN AFFAIRE ON AFFAIRE.OEUV_ID = COMPTEUR.OEUV_ID ");
                        break;
                    case EnumListMode.ListCompteur:
                        #region codeVb6 Equivalent frmListeCompteur 
                        /*
                             Select Case TypeCompteur
    Case STI_TYPE_COMPTEUR_ENTREES
        szSQL = ""
        szSQL = " SELECT CPTR_DATE_DERN_CMPT, CPTR_TITR, CPTR_CUMU_ENTR, CPTR_DATE_DERN_CMPT, CPTR_DATE_SORT, OEUV.OEUV_ID, CONT.CONT_NOM, " & _
                " CPTR_ID, TYCT_CODE, STCO_CODE, CPTR_DESI, CPTR_ACTI, OEUV.CATE_OEUV_CODE "
    Case STI_TYPE_COMPTEUR_PASSAGES
        szSQL = ""
        szSQL = " SELECT CPTR_DATE_DERN_CMPT, CPTR_TITR, CPTR_CUMU_HERT, CPTR_DATE_DERN_HERT, CPTR_CUMU_NHER, CPTR_DATE_DERN_NHER, " & _
                " CPTR_DATE_SORT, OEUV.OEUV_ID, CONT.CONT_NOM, CPTR_ID, TYCT_CODE, STCO_CODE, CPTR_DESI, CPTR_ACTI, " & _
                " OEUV.CATE_OEUV_CODE "
    Case STI_TYPE_COMPTEUR_RESULTATS
        szSQL = ""
        szSQL = " SELECT CPTR_DATE_DERN_CMPT, CPTR_TITR, CPTR_CUMU_BENE, CPTR_DATE_DERN_CMPT, CPTR_DATE_SORT, OEUV.OEUV_ID, CONT.CONT_NOM, " & _
                " CPTR_ID, TYCT_CODE, STCO_CODE, CPTR_DESI, CPTR_ACTI, OEUV.CATE_OEUV_CODE "
    End Select

    szSQL = szSQL & " FROM COMPTEUR " & _
        " LEFT JOIN OEUVRE OEUV ON OEUV.OEUV_ID = COMPTEUR.OEUV_ID " & _
        " LEFT JOIN CONTRACTANT CONT ON CONT.CONT_ID = OEUV.OEUV_PROD_DROI " & _
        " WHERE TYCT_CODE = '" & TypeCompteur & "' "

    'on cherche un sous-type précis si précisé
    If SousTypeCompteur <> "*" Then
    szSQL = szSQL & " AND STCO_CODE = '" & SousTypeCompteur & "' "
    End If

    'on spécifie le statut (actif/inactif) si précisé
    If Statut <> "" And Statut <> STI_TOUS Then
    szSQL = szSQL & " AND CPTR_ACTI = '" & Statut & "' "
    End If

    'on spécifie la categorie d'oeuvre si précisée
    If CategorieOeuvre <> "" And CategorieOeuvre <> "*" Then
    szSQL = szSQL & " AND OEUV.CATE_OEUV_CODE = '" & CategorieOeuvre & "' "
    End If

    'suivant la sélection
    Select Case Selection
    Case 1
        szSQL = szSQL & " AND CPTR_DATE_SORT = '" & Replace(ValeurSelection, "date=", "") & "' "
    Case 2
        szSQL = szSQL & ValeurSelection
    End Select


    'tri et sens du tri
    szSQL = szSQL & " ORDER BY " & ColonneTri + 1 & " " & Sens

                         */
                        #endregion

                        strSQLSelect.AppendLine(" , COMPTEUR.CPTR_DATE_DERN_CMPT,  COMPTEUR.CPTR_TITR, OEUV.OEUV_ID , CONT.CONT_NOM ");
                        // OEUV.CATE_OEUV_CODE retirée : CATE_OEUV_CODE est déjà lue (COMPTEUR.CATE_OEUV_CODE, la valeur que lisait
                        // Entity Framework) et un nom en double est interdit dans la sous-requête de LirePage
                        strSQLSelect.AppendLine(" , COMPTEUR.CPTR_DATE_DERN_NHER, COMPTEUR.CPTR_DATE_DERN_HERT  ");
                        colonnesGrille.UnionWith(new[] { "CPTR_DATE_DERN_CMPT", "CPTR_TITR", "OEUV_ID", "CONT_NOM", "CPTR_DATE_DERN_NHER", "CPTR_DATE_DERN_HERT" });

                        strSQLFrom.AppendLine(" LEFT JOIN OEUVRE OEUV ON OEUV.OEUV_ID = COMPTEUR.OEUV_ID ");
                        strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT CONT ON CONT.CONT_ID = OEUV.OEUV_PROD_DROI ");


                        // on spécifie la categorie d'oeuvre si précisée
                        if (string.IsNullOrEmpty(critere.CritereFiltre) == false
                            && critere.CritereFiltre != CST_Oeuvres.STI_TOUTES)
                        {
                            strSQLWhere.AppendLine($" AND OEUV.CATE_OEUV_CODE = '{critere.CritereFiltre}'");
                            /*
                         SST : 30/06/2017
                         Trés important, si le client remonte une anomalie de différence entre
                         le nbrRows de listCompteurs et listCompteurDetails c'est à cause de ce filtre
                              strSQLWhere.AppendLine($" AND OEUV.CATE_OEUV_CODE = '{critere.CritereFiltre}'");
                          qui est impléménté différemment dans le useCase EnumListMode.ListCompteurDetail : 
                            strSQLWhere.AppendLine($" AND COMPTEUR.CATE_OEUV_CODE = '{critere.CritereFiltre}'");
                          ceci a été transcrit du vb6 donc fausse anomalie
                          s'il veut aligner les 2 résultats, il suffit dans EnumListMode.ListCompteur
                          utiliser strSQLWhere.AppendLine($" AND COMPTEUR.CATE_OEUV_CODE = '{critere.CritereFiltre}'");
                         */
                        }
                        if (critere.CritereItemId != null)
                        {
                            strSQLWhere.AppendLine($" AND COMPTEUR.CPTR_ID = {critere.CritereItemId} ");
                        }
                        if (critere.CritereItemCode != null)
                        {
                            strSQLWhere.AppendLine($" AND COMPTEUR.OEUV_ID = {critere.CritereItemCode} ");
                        }
                        break;

                    case EnumListMode.ListCompteurDetail:
                    case EnumListMode.ListClauseCompteurWithSelection:
                        #region codeVb6 Equivanlent frmDetailCompteur
                        /*
                             szSQL = ""
    szSQL = " SELECT COMPTEUR.CATE_OEUV_CODE AS CATE_OEUV_CODE, CPTR_TITR, CPTR_DATE_SORT, CPTR_ID, COMPTEUR.TYCT_CODE " & _
            " AS TYCT_CODE, STCO.STCO_CODE AS STCO_CODE, CPTR_DESI, CPTR_CUMU_ENTR, " & _
            " CPTR_CUMU_HERT, CPTR_CUMU_MONT_HERT, CPTR_CUMU_NHER, CPTR_CUMU_MONT_NHER, CPTR_CUMU_BENE, " & _
            " CPTR_APPE_COUT, CPTR_ACTI, CPTR_APPE_COMP, CPTR_APPE_DATE, PERI_LIBE, DATEADD(M, PERI_MOIS, CPTR_APPE_DATE), " & _
            " *, STCO_LIBE, CATE_OEUV_LIBE FROM COMPTEUR " & _
            " LEFT JOIN PERIODICITE_APPEL PEAP ON PEAP.PERI_CODE = COMPTEUR.PERI_CODE " & _
            " LEFT JOIN CATEGORIE_OEUVRE CAOE ON CAOE.CATE_OEUV_CODE = COMPTEUR.CATE_OEUV_CODE " & _
            " LEFT JOIN SOUS_TYPE_COMPTEUR STCO ON STCO.STCO_CODE = COMPTEUR.STCO_CODE " & _
            " WHERE COMPTEUR.TYCT_CODE = '" & TypeCompteur & "' "

    'on cherche un sous-type précis si précisé
    If SousTypeCompteur <> "*" Then
        szSQL = szSQL & " AND STCO.STCO_CODE = '" & SousTypeCompteur & "' "
    End If

    'on spécifie le statut (actif/inactif) si précisé
    If Statut <> "" And Statut <> STI_TOUS Then
        szSQL = szSQL & " AND CPTR_ACTI = '" & Statut & "' "
    End If

    'on spécifie la categorie d'oeuvre si précisée
    If CategorieOeuvre <> "" And CategorieOeuvre <> "*" Then
        szSQL = szSQL & " AND COMPTEUR.CATE_OEUV_CODE = '" & CategorieOeuvre & "' "
    End If

                         */
                        #endregion

                        // champs important, voir raison jointure avec CLAUSE dan le strSQLFrom plus bas)
                        strSQLSelect.AppendLine(" , ISNULL(COMPTEUR_CLAUSE.NbCptrClause, 0) AS CPTR_NBR_CLAUSES ");

                        strSQLSelect.AppendLine(" , COMPTEUR.PERI_CODE ");
                        strSQLSelect.AppendLine(" , COMPTEUR.OEUV_ID ");  // COMPTEUR.CATE_OEUV_CODE déjà lue (doublon retiré)
                        strSQLSelect.AppendLine(" , COMPTEUR.CPTR_DATE_DERN_CMPT, COMPTEUR.CPTR_CUMU_RESU ");
                        strSQLSelect.AppendLine(" , COMPTEUR.CPTR_TITR, CAOE.CATE_OEUV_LIBE ");
                        colonnesGrille.UnionWith(new[] { "CPTR_NBR_CLAUSES", "PERI_CODE", "OEUV_ID", "CPTR_DATE_DERN_CMPT", "CPTR_CUMU_RESU", "CPTR_TITR", "CATE_OEUV_LIBE" });

                        // SST - Jointure pour déterminer si  le compteur est attaché ou non à des clauses
                        // polus tard dans le MVVM permet de gérer la règle de getion VB6  : 
                        // "Modifié par VRD le 10/06/2003 pour pemettre la modification de l'oeuvre si le compteur n'est rattaché
                        // à aucune clause, par contre il peut y avoir des comptes de fait"
                        strSQLFrom.AppendLine(" LEFT JOIN ");
                        strSQLFrom.AppendLine(" (SELECT CLAUSE.CPTR_ID, COUNT(distinct CLAUSE.CLAU_ID) AS NbCptrClause FROM CLAUSE GROUP BY CLAUSE.CPTR_ID) AS COMPTEUR_CLAUSE ");
                        strSQLFrom.AppendLine(" ON COMPTEUR_CLAUSE.CPTR_ID = COMPTEUR.CPTR_ID ");

                        // on spécifie la categorie d'oeuvre si précisée
                        if (string.IsNullOrEmpty(critere.CritereFiltre) == false
                            && critere.CritereFiltre != CST_Oeuvres.STI_TOUTES)
                        {
                            strSQLWhere.AppendLine($" AND COMPTEUR.CATE_OEUV_CODE = '{critere.CritereFiltre}'");
                        }
                        if (critere.CritereItemCode != null)
                        {
                            strSQLWhere.AppendLine($" AND COMPTEUR.OEUV_ID = {critere.CritereItemCode} ");
                        }
                        break;
                }
                string sqlListe = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                DataSourceResult page = RequeteGrilleSql.LirePage<VMCompteur>(_context.Database, sqlListe, dsRequest, colonnesGrille,
                    "Q.[CPTR_DATE_SORT] DESC", "CPTR_ID", "DESC");
                if (page != null)
                    return page;

                strSQLOrder.AppendLine(" CPTR_DATE_SORT desc ");
                string sqlDb = $"{sqlListe} {strSQLOrder.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMCompteur>(sqlDb).ToList();

                return RequeteGrilleSql.ResultatComplet(listViewModel, dsRequest);
            }
        }

        /// <summary>
        /// Diffusions TV enregistrées par le batch pour la société de l'utilisateur et la date de traitement donnée
        /// (table DIFFUSION_TV), triées par date de diffusion puis chaîne, les lignes d'erreur en bas.
        /// Les lignes d'erreur ne sont renvoyées qu'à l'opérateur hyperviseur (elles sont aussi dans le rapport d'erreurs du batch).
        /// </summary>
        /// <param name="temp">true : table DIFFUSION_TV_TEMP (page Relance diff. TV, tous les utilisateurs).</param>
        /// <param name="tous">true (case « Afficher tout ») : toutes les dates de traitement, les plus récentes en premier.</param>
        /// <param name="dateFin">« Date fin traitement » : si renseignée (après dateTraitement), toutes les dates de traitement de l'intervalle.</param>
        public List<VMDiffusionTv> ListeDiffusionsTv(DateTime dateTraitement, bool temp = false, bool tous = false, DateTime? dateFin = null)
        {
            bool intervalle = !tous && dateFin.HasValue && dateFin.Value.Date > dateTraitement.Date;
            bool avecErreurs = CurrentUser != null && CurrentUser.IsHyperviseur;
            // Lignes « Non retenue » des cas éliminés (popup « Cas des non retenues ») masquées
            string filtreCasElimines = CasNonRetenuDiffusionTv.FiltreSqlCasElimines(CasNonRetenuDiffusionTv.CodesElimines());
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.SqlQuery<VMDiffusionTv>(
                    "SELECT DITV_ID, DITV_DATE_TRAIT, SOCI_CODE, CHAI_CODE, DITV_CHAINE, DITV_DATE_DIFF, DITV_TITRE, DITV_TYPE_PROG, "
                    + "DITV_SAISON, DITV_EPISODE, DITV_CLEEMI, OEUV_ID, DITV_OEUV_TITRE, CPTR_ID, DITV_MODE, DITV_STATUT, DITV_MESSAGE, DITV_AFFAIRES "
                    + "FROM " + (temp ? "DIFFUSION_TV_TEMP" : "DIFFUSION_TV") + " WHERE SOCI_CODE = @soci " + (tous ? "" : intervalle ? "AND DITV_DATE_TRAIT BETWEEN @date AND @fin " : "AND DITV_DATE_TRAIT = @date ")
                    + (avecErreurs ? "" : "AND DITV_STATUT <> 'ERREUR' ")
                    + filtreCasElimines
                    + (tous || intervalle
                        ? "ORDER BY DITV_DATE_TRAIT DESC, CASE WHEN DITV_STATUT = 'ERREUR' THEN 1 ELSE 0 END, DITV_DATE_DIFF, DITV_CHAINE, DITV_ID"
                        : "ORDER BY CASE WHEN DITV_STATUT = 'ERREUR' THEN 1 ELSE 0 END, DITV_DATE_DIFF, DITV_CHAINE, DITV_ID"),   // erreurs en bas de la liste (de chaque date)
                    new System.Data.SqlClient.SqlParameter("@soci", (object)SocieteCode ?? DBNull.Value),
                    new System.Data.SqlClient.SqlParameter("@date", dateTraitement.Date),
                    new System.Data.SqlClient.SqlParameter("@fin", (dateFin ?? dateTraitement).Date)).ToList();
            }
        }

        /// <summary>
        /// Compteurs > Diff. TV, bouton « Valider la sélection » : pour chaque diffusion cochée au statut « À valider »
        /// (œuvre trouvée par le titre par le batch) :
        /// - incrémente le compteur de l'œuvre comme IncrementeCompteurOeuvreSur du batch (DiffusionTvMain.cs) :
        ///   compteur de l'œuvre pour la saison et le type de programme, créé s'il n'existe pas, puis comptage
        ///   (AjoutCmp, sans commentaire) si ce passage (date, chaîne) n'est pas déjà compté ;
        /// - met le code CLEEMI de la diffusion dans Oeuvre.Plurimedia_Id ;
        /// - passe la ligne DIFFUSION_TV au statut « Compté » (ou « Déjà compté »).
        /// Les autres statuts sont ignorés. Seules les lignes de la société de l'utilisateur sont prises en compte.
        /// temp : page Relance diff. TV, « Intégrer la sélection » : même traitement sur les lignes de DIFFUSION_TV_TEMP.
        /// </summary>
        public VMDiffusionTvValidation ValiderDiffusionsTv(List<decimal> idsDiffusion, bool temp = false)
        {
            VMDiffusionTvValidation resultat = new VMDiffusionTvValidation();
            if (idsDiffusion == null || idsDiffusion.Count == 0)
            {
                return resultat;
            }
            string table = temp ? "DIFFUSION_TV_TEMP" : "DIFFUSION_TV";
            ServiceComptages serviceComptages = new ServiceComptages(CurrentUser);

            foreach (decimal idDiffusion in idsDiffusion.Distinct())
            {
                VMDiffusionTv ligne;
                using (EFDbContext _context = new EFDbContext())
                {
                    ligne = _context.Database.SqlQuery<VMDiffusionTv>(
                        "SELECT DITV_ID, DITV_DATE_TRAIT, SOCI_CODE, CHAI_CODE, DITV_CHAINE, DITV_DATE_DIFF, DITV_TITRE, DITV_TYPE_PROG, "
                        + "DITV_SAISON, DITV_EPISODE, DITV_CLEEMI, OEUV_ID, DITV_OEUV_TITRE, CPTR_ID, DITV_MODE, DITV_STATUT, DITV_MESSAGE, DITV_AFFAIRES "
                        + "FROM " + table + " WHERE DITV_ID = @id AND SOCI_CODE = @soci",
                        new System.Data.SqlClient.SqlParameter("@id", idDiffusion),
                        new System.Data.SqlClient.SqlParameter("@soci", (object)SocieteCode ?? DBNull.Value)).FirstOrDefault();
                }
                // « À valider » et « Non retenue » (diffusion écartée par le batch, validée à la main par l'utilisateur)
                if (ligne == null || (ligne.DITV_STATUT != "A_VALIDER" && ligne.DITV_STATUT != "NON_RETENU"))
                {
                    resultat.Ignorees++;
                    continue;
                }
                string libelle = $"« {ligne.DITV_TITRE} » du {ligne.DITV_DATE_DIFF:dd/MM/yyyy HH:mm} ({ligne.DITV_CHAINE})";
                if (!ligne.OEUV_ID.HasValue || !ligne.DITV_DATE_DIFF.HasValue || string.IsNullOrEmpty(ligne.CHAI_CODE))
                {
                    resultat.Erreurs.Add($"{libelle} : œuvre, date de diffusion ou chaîne manquante");
                    continue;
                }
                try
                {
                    decimal idOeuvre = ligne.OEUV_ID.Value;
                    DateTime dateDiffusion = ligne.DITV_DATE_DIFF.Value;
                    string stDateheureDifFr = dateDiffusion.ToString("dd/MM/yyyy HH:mm:ss");
                    string stSaison = ligne.DITV_SAISON ?? "";
                    string stTypeProg = ligne.DITV_TYPE_PROG ?? "";

                    // --- Même traitement que IncrementeCompteurOeuvreSur (batch Diffusions TV) ---
                    List<VMCompteur> recListe = RecupDonneesCompteurListeByOeuvre(idOeuvre, stSaison, stTypeProg);
                    if (recListe == null || recListe.Any() == false)
                    {
                        // pour le 1er passage on rajoute un nouveau compteur
                        VMOeuvre oeuvre;
                        using (EFDbContext _context = new EFDbContext())
                        {
                            oeuvre = _context.Database.SqlQuery<VMOeuvre>(
                                "SELECT OEUV_ID, OEUV_TITR, CATE_OEUV_CODE FROM Oeuvre WHERE OEUV_ID = @id",
                                new System.Data.SqlClient.SqlParameter("@id", idOeuvre)).FirstOrDefault();
                        }
                        if (oeuvre == null)
                        {
                            resultat.Erreurs.Add($"{libelle} : œuvre {idOeuvre} introuvable");
                            continue;
                        }
                        AjoutCompteur(oeuvre.OEUV_ID, oeuvre.OEUV_TITR, oeuvre.CATE_OEUV_CODE, dateDiffusion);
                        recListe = RecupDonneesCompteurListeByOeuvre(idOeuvre, stSaison, stTypeProg);
                    }
                    decimal idCompteur = recListe.First().CPTR_ID;

                    string nouveauStatut;
                    if (serviceComptages.IsCompteurTraiter(idCompteur, stDateheureDifFr, ligne.CHAI_CODE))
                    {
                        nouveauStatut = "DEJA_COMPTE";
                        resultat.DejaComptees++;
                    }
                    else
                    {
                        serviceComptages.AjoutCmp(idCompteur, dateDiffusion, ligne.CHAI_CODE, commentaire: "");
                        nouveauStatut = "COMPTE";
                        resultat.Validees++;
                    }
                    // --- Fin IncrementeCompteurOeuvreSur ---

                    using (EFDbContext _context = new EFDbContext())
                    {
                        // Code CLEEMI de la diffusion dans Oeuvre.Plurimedia_Id : la prochaine diffusion sera reconnue par le code
                        if (!string.IsNullOrEmpty(ligne.DITV_CLEEMI))
                        {
                            _context.Database.ExecuteSqlCommand(
                                "UPDATE Oeuvre SET Plurimedia_Id = @cleemi WHERE OEUV_ID = @oeuv",
                                new System.Data.SqlClient.SqlParameter("@cleemi", ligne.DITV_CLEEMI),
                                new System.Data.SqlClient.SqlParameter("@oeuv", idOeuvre));
                        }
                        _context.Database.ExecuteSqlCommand(
                            "UPDATE " + table + " SET DITV_STATUT = @statut, CPTR_ID = @cptr, "
                            + "DITV_MESSAGE = LEFT(@validee + ISNULL(' ; ' + DITV_MESSAGE, ''), 1000) WHERE DITV_ID = @id AND SOCI_CODE = @soci",
                            new System.Data.SqlClient.SqlParameter("@statut", nouveauStatut),
                            new System.Data.SqlClient.SqlParameter("@validee", "Validée manuellement le " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
                            new System.Data.SqlClient.SqlParameter("@cptr", idCompteur),
                            new System.Data.SqlClient.SqlParameter("@id", idDiffusion),
                            new System.Data.SqlClient.SqlParameter("@soci", (object)SocieteCode ?? DBNull.Value));
                    }
                }
                catch (System.Exception ex)
                {
                    resultat.Erreurs.Add($"{libelle} : {ex.Message}");
                }
            }
            return resultat;
        }

        // Relances du batch Diffusions TV en cours, par société (processus lancés par ce serveur web)
        private static readonly Dictionary<string, System.Diagnostics.Process> _relancesEnCours = new Dictionary<string, System.Diagnostics.Process>();
        private static readonly object _verrouRelances = new object();

        /// <summary>Processus de relance encore actif pour la société, null sinon (les processus terminés sont oubliés).</summary>
        private static System.Diagnostics.Process RelanceActive(string sociCode)
        {
            lock (_verrouRelances)
            {
                System.Diagnostics.Process batch;
                if (sociCode == null || !_relancesEnCours.TryGetValue(sociCode, out batch))
                {
                    return null;
                }
                bool termine;
                try { termine = batch.HasExited; }
                catch (System.Exception) { termine = true; }
                if (termine)
                {
                    _relancesEnCours.Remove(sociCode);
                    return null;
                }
                return batch;
            }
        }

        // Clé de l'intégration de l'historique dans _relancesEnCours (à côté de la relance temp de la société)
        private string CleIntegration(bool temp) { return (SocieteCode ?? "") + (temp ? "|INTEGRATION_TEMP" : "|INTEGRATION"); }

        /// <summary>Compteurs > Diff. TV (hyperviseur) : l'intégration de l'historique lancée depuis GDM Web est-elle encore en cours ?</summary>
        /// <param name="temp">true : intégration de la page Relance diff. TV (table temporaire).</param>
        public bool IntegrationDiffusionsTvEnCours(bool temp = false)
        {
            // page Relance diff. TV (temp) : tous les utilisateurs ; liste Diff. TV : hyperviseur
            return CurrentUser != null && (temp || CurrentUser.IsHyperviseur) && RelanceActive(CleIntegration(temp)) != null;
        }

        /// <summary>
        /// Compteurs > Diff. TV (hyperviseur), bouton « Relancer le batch » : lance en arrière-plan
        /// « Ngdm.App.Batch.exe IntegrationDiffusionTV &lt;société&gt; [Recommencer] » : tous les zips du dossier Traités,
        /// du plus récent au plus ancien, écrits dans DIFFUSION_TV sans comptage ni mail, avec reprise après un arrêt.
        /// ToutIntegre : rien à faire (toutes les dates déjà intégrées).
        /// </summary>
        /// <param name="temp">true : page Relance diff. TV, résultat dans DIFFUSION_TV_TEMP.</param>
        /// <param name="chaiCode">Une seule chaîne (CHAI_CODE), toutes si vide.</param>
        public VMDiffusionTvRelance IntegrerDiffusionsTv(bool recommencer, bool temp = false, string chaiCode = null)
        {
            VMDiffusionTvRelance resultat = new VMDiffusionTvRelance();
            chaiCode = string.IsNullOrWhiteSpace(chaiCode) ? null : chaiCode.Trim();
            if (chaiCode != null && !System.Text.RegularExpressions.Regex.IsMatch(chaiCode, "^[A-Za-z0-9_+-]{1,10}$"))
            {
                resultat.Message = $"Code chaîne invalide : {chaiCode}.";
                return resultat;
            }
            if (CurrentUser == null || (!temp && !CurrentUser.IsHyperviseur))   // page Relance diff. TV (temp) : tous les utilisateurs
            {
                resultat.Message = "Intégration réservée à l'opérateur hyperviseur.";
                return resultat;
            }
            if (string.IsNullOrEmpty(SocieteCode))
            {
                resultat.Message = "Société de l'utilisateur inconnue : intégration impossible.";
                return resultat;
            }
            if (RelanceActive(CleIntegration(temp)) != null)
            {
                resultat.Lancee = true;
                resultat.Message = "L'intégration est déjà en cours : attendez la fin ou arrêtez-la.";
                return resultat;
            }
            if (temp && RelanceActive(SocieteCode) != null)
            {
                resultat.Message = "Une relance du batch est en cours sur la table temporaire : attendez la fin ou arrêtez-la.";
                return resultat;
            }
            string cheminBatch = ConfigTools.GetSetting("CheminBatchExe");
            if (string.IsNullOrWhiteSpace(cheminBatch) || !File.Exists(cheminBatch))
            {
                resultat.Message = "Batch introuvable : renseigner dans le Web.config la clé CheminBatchExe avec le chemin de Ngdm.App.Batch.exe"
                    + (string.IsNullOrWhiteSpace(cheminBatch) ? "." : $" (actuellement : {cheminBatch}).");
                return resultat;
            }
            try
            {
                System.Diagnostics.ProcessStartInfo infos = new System.Diagnostics.ProcessStartInfo(cheminBatch,
                    $"IntegrationDiffusionTV {SocieteCode}" + (recommencer ? " Recommencer" : "") + (temp ? " Temp" : "")
                        + (chaiCode != null ? $" \"Chaine={chaiCode}\"" : ""))
                {
                    WorkingDirectory = Path.GetDirectoryName(cheminBatch),
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                // Seules les premières lignes de la sortie sont gardées (bilan affiché si le batch s'arrête tout de suite)
                StringBuilder sortie = new StringBuilder();
                System.Diagnostics.Process batch = new System.Diagnostics.Process { StartInfo = infos };
                batch.OutputDataReceived += (o, e) => { if (e.Data != null) { lock (sortie) { if (sortie.Length < 4000) { sortie.AppendLine(e.Data); } } } };
                batch.ErrorDataReceived += (o, e) => { if (e.Data != null) { lock (sortie) { if (sortie.Length < 4000) { sortie.AppendLine(e.Data); } } } };
                batch.Start();
                batch.BeginOutputReadLine();
                batch.BeginErrorReadLine();

                if (batch.WaitForExit(5000))
                {
                    batch.WaitForExit();
                    string texte;
                    lock (sortie) { texte = sortie.ToString().Trim(); }
                    resultat.Lancee = false;
                    if (batch.ExitCode == 2)
                    {
                        resultat.ToutIntegre = true;
                        resultat.Message = temp
                            ? "Tous les fichiers du dossier « Traités temp » sont déjà intégrés dans la table temporaire. " + texte
                            : "Tous les fichiers du dossier Traités sont déjà intégrés dans la liste. " + texte;
                        return resultat;
                    }
                    resultat.Message = $"Le batch s'est arrêté au bout de quelques secondes (code retour {batch.ExitCode}). "
                        + (string.IsNullOrEmpty(texte) ? "Il n'a rien affiché." : "Sortie du batch : " + (texte.Length > 1500 ? texte.Substring(0, 1500) + "…" : texte))
                        + $" Exe lancé : {cheminBatch}. Voir aussi le log Ngdm.App.Batch.IntegrationDiffusionTV.log du batch.";
                    return resultat;
                }
                lock (_verrouRelances)
                {
                    _relancesEnCours[CleIntegration(temp)] = batch;   // pour « Arrêter le batch »
                }
                string debut;
                lock (sortie) { debut = sortie.ToString().Trim(); }
                resultat.Lancee = true;
                resultat.Message = (recommencer ? "Intégration relancée depuis le zip le plus récent. " : "Intégration lancée (reprise à la dernière date non terminée). ")
                    + (string.IsNullOrEmpty(debut) ? "" : debut.Split('\n')[0].Trim() + " ")
                    + (chaiCode != null ? $"Chaîne {chaiCode} seulement. " : "Toutes les chaînes. ")
                    + (temp ? "Les diffusions sont écrites dans la table temporaire" : "Les diffusions sont écrites dans la liste")
                    + " date par date, du plus récent au plus ancien.";
            }
            catch (System.Exception ex)
            {
                resultat.Message = "Lancement du batch impossible : " + ex.Message;
            }
            return resultat;
        }

        /// <summary>Compteurs > Diff. TV (hyperviseur), « Arrêter le batch » : arrête l'intégration en cours (la date en cours sera reprise).</summary>
        public VMDiffusionTvRelance ArreterIntegrationDiffusionsTv(bool temp = false)
        {
            VMDiffusionTvRelance resultat = new VMDiffusionTvRelance();
            if (CurrentUser == null || (!temp && !CurrentUser.IsHyperviseur))   // page Relance diff. TV (temp) : tous les utilisateurs
            {
                resultat.Message = "Arrêt du batch réservé à l'opérateur hyperviseur.";
                return resultat;
            }
            System.Diagnostics.Process batch = RelanceActive(CleIntegration(temp));
            if (batch == null)
            {
                resultat.Message = "Aucune intégration n'est en cours : le traitement est peut-être déjà terminé.";
                return resultat;
            }
            try
            {
                batch.Kill();
                batch.WaitForExit(10000);
                lock (_verrouRelances)
                {
                    _relancesEnCours.Remove(CleIntegration(temp));
                }
                resultat.Message = "Batch arrêté. Au prochain lancement, il reprendra à la date qui était en cours.";
            }
            catch (System.Exception ex)
            {
                resultat.Message = "Arrêt du batch impossible : " + ex.Message;
                resultat.Lancee = RelanceActive(CleIntegration(temp)) != null;
            }
            return resultat;
        }

        /// <summary>Compteurs > Relance diff. TV : une relance lancée depuis GDM Web est-elle encore en cours ?</summary>
        public bool RelanceDiffusionsTvEnCours()
        {
            return CurrentUser != null && RelanceActive(SocieteCode) != null;
        }

        /// <summary>
        /// Compteurs > Relance diff. TV, bouton « Arrêter le batch » : arrête la relance en cours de la société.
        /// La table temporaire n'est pas modifiée (le batch l'écrit seulement à la fin du traitement).
        /// </summary>
        public VMDiffusionTvRelance ArreterRelanceDiffusionsTv()
        {
            VMDiffusionTvRelance resultat = new VMDiffusionTvRelance();
            if (CurrentUser == null)
            {
                resultat.Message = "Utilisateur non connecté : arrêt impossible.";
                return resultat;
            }
            System.Diagnostics.Process batch = RelanceActive(SocieteCode);
            if (batch == null)
            {
                resultat.Message = "Aucune relance du batch n'est en cours : le traitement est peut-être déjà terminé.";
                return resultat;
            }
            try
            {
                batch.Kill();
                batch.WaitForExit(10000);
                lock (_verrouRelances)
                {
                    _relancesEnCours.Remove(SocieteCode);
                }
                resultat.Message = "Batch arrêté. La table temporaire n'a pas été modifiée par ce traitement.";
            }
            catch (System.Exception ex)
            {
                resultat.Message = "Arrêt du batch impossible : " + ex.Message;
                resultat.Lancee = RelanceActive(SocieteCode) != null;
            }
            return resultat;
        }

        /// <summary>
        /// Compteurs > Relance diff. TV, bouton « Relancer le batch » : lance en arrière-plan
        /// « Ngdm.App.Batch.exe RelanceDiffusionTV &lt;société&gt; &lt;date&gt; » (chemin de l'exe : clé CheminBatchExe du Web.config).
        /// Le batch reprend le zip déjà traité (Traités\GDMWeb_aaaammjj.ZIP), sans téléchargement, écrit ses fichiers dans Relances
        /// et son résultat uniquement dans DIFFUSION_TV_TEMP : aucun compteur, comptage ni œuvre modifiés, pas de mail.
        /// </summary>
        /// <param name="purger">Case « Purger avant relance » : vide la table temporaire (toutes les dates, toutes les sociétés) avant de lancer le batch.</param>
        /// <param name="dateFin">« Date fin traitement » : si renseignée (après dateTraitement), le batch relance chaque date de l'intervalle.</param>
        public VMDiffusionTvRelance RelancerBatchDiffusionsTv(DateTime dateTraitement, string chaiCode = null, bool purger = false, DateTime? dateFin = null)
        {
            VMDiffusionTvRelance resultat = new VMDiffusionTvRelance();
            dateTraitement = dateTraitement.Date;
            DateTime? fin = dateFin.HasValue && dateFin.Value.Date > dateTraitement ? dateFin.Value.Date : (DateTime?)null;
            string periode = fin.HasValue ? $"du {dateTraitement.ToString("dd/MM/yyyy")} au {fin.Value.ToString("dd/MM/yyyy")}" : $"le {dateTraitement.ToString("dd/MM/yyyy")}";
            chaiCode = string.IsNullOrWhiteSpace(chaiCode) ? null : chaiCode.Trim();
            if (chaiCode != null && !System.Text.RegularExpressions.Regex.IsMatch(chaiCode, "^[A-Za-z0-9_+-]{1,10}$"))
            {
                resultat.Message = $"Code chaîne invalide : {chaiCode}.";
                return resultat;
            }
            if (CurrentUser == null)
            {
                resultat.Message = "Utilisateur non connecté : relance impossible.";
                return resultat;
            }
            if (string.IsNullOrEmpty(SocieteCode))
            {
                resultat.Message = "Société de l'utilisateur inconnue : relance impossible.";
                return resultat;
            }
            if (RelanceActive(SocieteCode) != null)
            {
                resultat.Lancee = true;
                resultat.Message = "Une relance du batch est déjà en cours : attendez la fin ou arrêtez-la.";
                return resultat;
            }
            if (RelanceActive(CleIntegration(true)) != null)
            {
                resultat.Message = "« Intégrer tout » est en cours sur la table temporaire : attendez la fin ou arrêtez-le.";
                return resultat;
            }
            string cheminBatch = ConfigTools.GetSetting("CheminBatchExe");
            if (string.IsNullOrWhiteSpace(cheminBatch) || !File.Exists(cheminBatch))
            {
                resultat.Message = "Batch introuvable : renseigner dans le Web.config la clé CheminBatchExe avec le chemin de Ngdm.App.Batch.exe"
                    + (string.IsNullOrWhiteSpace(cheminBatch) ? "." : $" (actuellement : {cheminBatch}).");
                return resultat;
            }

            // Le zip de la date (ou au moins un zip de l'intervalle) doit déjà avoir été traité
            // (contrôle seulement si le dossier est accessible depuis le serveur web)
            string nomZip = fin.HasValue
                ? $"GDMWeb_{dateTraitement.ToString("yyyyMMdd")}.ZIP à GDMWeb_{fin.Value.ToString("yyyyMMdd")}.ZIP"
                : $"GDMWeb_{dateTraitement.ToString("yyyyMMdd")}.ZIP";
            string rootCheminDifTV = new ServiceCommun(CurrentUser).RecupereParametreSysteme(ParametresSysteme.psysCheminDifTV_Web);
            if (!string.IsNullOrEmpty(rootCheminDifTV))
            {
                string folderTraite = Path.Combine(rootCheminDifTV, "Traités");
                bool zipTrouve = false;
                for (DateTime d = dateTraitement; d <= (fin ?? dateTraitement) && !zipTrouve; d = d.AddDays(1))
                {
                    zipTrouve = File.Exists(Path.Combine(folderTraite, $"GDMWeb_{d.ToString("yyyyMMdd")}.ZIP"));
                }
                if (Directory.Exists(folderTraite) && !zipTrouve)
                {
                    resultat.Message = (fin.HasValue ? $"Aucun fichier {nomZip} dans le dossier Traités" : $"Fichier {nomZip} introuvable dans le dossier Traités")
                        + $" : relance impossible {periode}.";
                    return resultat;
                }
            }

            int lignesPurgees = -1;
            if (purger)
            {
                try
                {
                    lignesPurgees = PurgerDiffusionsTvTemp();
                }
                catch (System.Exception ex)
                {
                    resultat.Message = "Purge de la table temporaire impossible, batch non relancé : " + ex.Message;
                    return resultat;
                }
            }

            try
            {
                System.Diagnostics.ProcessStartInfo infos = new System.Diagnostics.ProcessStartInfo(cheminBatch,
                    $"RelanceDiffusionTV {SocieteCode} {dateTraitement.ToString("yyyy-MM-dd")}" + (chaiCode != null ? $" \"{chaiCode}\"" : "")
                    + (fin.HasValue ? $" Fin={fin.Value.ToString("yyyy-MM-dd")}" : ""))
                {
                    WorkingDirectory = Path.GetDirectoryName(cheminBatch),
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                // Sortie du batch (console) : affichée si le batch s'arrête tout de suite (exe trop ancien, plantage au démarrage...)
                StringBuilder sortie = new StringBuilder();
                System.Diagnostics.Process batch = new System.Diagnostics.Process { StartInfo = infos };
                batch.OutputDataReceived += (o, e) => { if (e.Data != null) { lock (sortie) { sortie.AppendLine(e.Data); } } };
                batch.ErrorDataReceived += (o, e) => { if (e.Data != null) { lock (sortie) { sortie.AppendLine(e.Data); } } };
                batch.Start();
                batch.BeginOutputReadLine();
                batch.BeginErrorReadLine();

                if (batch.WaitForExit(5000))
                {
                    batch.WaitForExit();   // fin de lecture de la sortie
                    string texte;
                    lock (sortie) { texte = sortie.ToString().Trim(); }
                    resultat.Lancee = false;   // message affiché en avertissement
                    resultat.Message = $"Le batch s'est arrêté au bout de quelques secondes (code retour {batch.ExitCode}). "
                        + (string.IsNullOrEmpty(texte) ? "Il n'a rien affiché." : "Sortie du batch : " + (texte.Length > 1500 ? texte.Substring(0, 1500) + "…" : texte))
                        + $" Exe lancé : {cheminBatch}. Voir aussi le log Ngdm.App.Batch.RelanceDiffusionTV.log du batch.";
                    return resultat;
                }
                lock (_verrouRelances)
                {
                    _relancesEnCours[SocieteCode] = batch;   // pour « Arrêter le batch »
                }
                resultat.Lancee = true;
                resultat.Message = $"Relance du batch lancée {periode} ({nomZip}), "
                    + (chaiCode != null ? $"chaîne {chaiCode} seulement. " : "toutes les chaînes. ")
                    + (lignesPurgees >= 0 ? $"Table temporaire purgée ({lignesPurgees} ligne(s) supprimée(s)). " : "")
                    + "Le résultat sera dans la table temporaire à la fin du traitement, dans quelques minutes.";
            }
            catch (System.Exception ex)
            {
                resultat.Message = "Lancement du batch impossible : " + ex.Message;
            }
            return resultat;
        }

        /// <summary>
        /// Compteurs > Relance diff. TV, bouton « Fichier HTML » : contenu de la liste HTML produite par la relance
        /// (Relances\GDMWeb_ListDiffusions_jj_mm_aaaa.html), null si absente.
        /// </summary>
        public string LireHtmlRelanceDiffusionsTv(DateTime dateTraitement)
        {
            if (CurrentUser == null)
            {
                return null;
            }
            string rootCheminDifTV = new ServiceCommun(CurrentUser).RecupereParametreSysteme(ParametresSysteme.psysCheminDifTV_Web);
            if (string.IsNullOrEmpty(rootCheminDifTV))
            {
                return null;
            }
            string fichier = Path.Combine(rootCheminDifTV, "Relances", $"GDMWeb_ListDiffusions_{dateTraitement.ToString("dd_MM_yyyy")}.html");
            return File.Exists(fichier) ? File.ReadAllText(fichier, Encoding.UTF8) : null;
        }

        /// <summary>
        /// Compteurs > Relance diff. TV, bouton « Purge Temp » et case « Purger avant relance » :
        /// vide entièrement DIFFUSION_TV_TEMP, pour les deux sociétés. Renvoie le nombre de lignes supprimées.
        /// </summary>
        public int PurgerDiffusionsTvTemp()
        {
            if (CurrentUser == null)
            {
                return 0;
            }
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.ExecuteSqlCommand("DELETE FROM DIFFUSION_TV_TEMP");
            }
        }

        public string getNameFileHtml(string strdateDiffusion)
        {
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            string rootCheminDifTV = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminDifTV_Web);
            string folderDiffusion = Path.Combine(rootCheminDifTV, @"Diffusions");
            string diffusionTVFile = $"GDMWeb_ListDiffusions_{strdateDiffusion}";
            List<string> lstFiles = FileSytemTools.GetDirectoryFiles(folderDiffusion, $"{diffusionTVFile}*.html");
            if (lstFiles != null)
                return Path.GetFileNameWithoutExtension(lstFiles?.FirstOrDefault());
            return null;
        }

        public bool ExisteClause(decimal? IdCptr)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Clause.Any(e => e.CPTR_ID == IdCptr);
            }
        }

        public List<VMCategorie_Oeuvre> AddOeuvCategoriesSpecialValues(List<VMCategorie_Oeuvre> listCateg)
        {
            if (listCateg.Any(c => c.CATE_OEUV_CODE == CST_Oeuvres.STI_TOUTES) == false)
            {
                // Ajouter la catégorie toutes au début
                listCateg.Insert(0, new VMCategorie_Oeuvre()
                {
                    CATE_OEUV_CODE = CST_Oeuvres.STI_TOUTES,
                    CATE_OEUV_LIBE = CST_Oeuvres.STI_TOUTES_LIB
                });
            }
            return listCateg;
        }
        public VMCompteur Detail(decimal? idCompteur)
        {
            if (idCompteur == null || idCompteur == 0)
                return null;
            using (EFDbContext _context = new EFDbContext())
            {
                Compteur model = _context.Compteur.FirstOrDefault(o => o.CPTR_ID == idCompteur);
                VMCompteur viewModel = _mappingContext.GetViewModel<Compteur, VMCompteur>(model);

                // Compléter les infos autres
                // ......

                return viewModel;
            }
        }
        public VMModelStateError ControleSaisie(VMCompteur item)
        {
            VMModelStateError modelStateError = new VMModelStateError();

            using (EFDbContext _context = new EFDbContext())
            {

                #region codeVb6
                /*
                        'modif dans la base des données récupérées
        dDatePremierComptage = cCompte.RecupDatePremierCompte(IdCompteur)
        If bOK Then
            If dDatePremierComptage <> "01/01/1900" Then
                If .DateSortie <= dDatePremierComptage Or txtDateSortie.Enabled = False Then
                    Modif = cCompteur.ModifCompteur(tCompteur, IdCompteur)
                Else
                    MessageStatus "La date de sortie est supérieure à la date du premier compte (" & _
                                                                                    dDatePremierComptage & ")."
                End If
            Else
                Modif = cCompteur.ModifCompteur(tCompteur, IdCompteur)
            End If
        End If

                 */
                #endregion

                // Un use case par exemple de TEST de cette règle : 
                // affecter une date de début d'effet > au 2013-07-15 11:45:00.000
                // sur le compteur 12696 -  "Scènes de ménages - Saison 3" 
                // (type  =  Passage CATEGORIE = STV, OEUV_ID = 30110000697) 
                // et enregistrer
                if (item.IsNewCompteur == false // car en création, on sait qu'il y aaucuncompage sur ce compteur
                    && item.CPTR_DATE_SORT != null) // si on a saisi une date de sortie
                {
                    // récupérer la date du premier comptage
                    DateTime? datePremierComptage = _serviceComptages.RecupDatePremierCompte(item.CPTR_ID);
                    if (datePremierComptage != null &&  // si aucun comptage, aucun check n'est à faire
                        item.TYCT_CODE != CST_Compteurs.STI_TYPE_COMPTEUR_RESULTATS // cad champs enabled (car en js bindé enabled: Compteur_Not_RES)
                        && item.CPTR_DATE_SORT > datePremierComptage) // comparer le dates
                    {
                        modelStateError.FieldName = "Date début d'effet";
                        modelStateError.FieldError = $"La date est supérieure à la date du premier compte ({datePremierComptage.ToShortDate()})";
                        return modelStateError;
                    }


                }

                return modelStateError;

            }
        }

        public VMCompteur SaveCompteur(VMCompteur viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Set Char(1) Boolean Fields
                        viewModel.CPTR_APPE_COMP = viewModel.CPTR_APPE_COMP_BOOL.ToStrBool();
                        viewModel.CPTR_APPE_COUT = viewModel.CPTR_APPE_COUT_BOOL.ToStrBool();

                        Compteur model = null;
                        if (viewModel.CPTR_ID == 0)
                        {
                            model = GetModelForInsert<VMCompteur, Compteur>(_context, viewModel);
                            model.CPTR_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            model = GetModelForUpdate<VMCompteur, Compteur>(_context, viewModel, item => item.CPTR_ID == viewModel.CPTR_ID);
                        }
                        model.CPTR_DATE_MODI = DateTime.Now;
                        model.CPTR_OPER_CODE = CurrentUser.UserLogin;

                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();

                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de CPTR_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Compteur, VMCompteur>(model, viewModel);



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


        public VMCompteur Delete(VMCompteur item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " DELETE FROM COMPTEUR ";
                ChaineSQL += $" WHERE CPTR_ID = {item.CPTR_ID}";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }
        public void Delete(EFDbContext _context, decimal? idCompteur)
        {
            string ChaineSQL = " DELETE FROM COMPTEUR ";
            ChaineSQL += $" WHERE CPTR_ID = {idCompteur}";
            _context.Database.ExecuteSqlCommand(ChaineSQL);

        }
        public void SuppressionComptes(VMCompteur item)
        {
            #region
            /*
             Public Sub SuppressionComptes(ByVal id As String)
    
    Dim szSQL As String
    
    On Error GoTo SuppressionComptes_ERR
            
    szSQL = "DELETE FROM COMPTAGE WHERE CPTR_ID = " & id
    cn.Execute szSQL
    
SuppressionComptes_FIN:
    On Error GoTo 0
    Err.Clear
    Exit Sub
SuppressionComptes_ERR:
    Select Case Err.Number
        Case sys_ErreurIntegriteRef
            RaiseError 3200, "STICompteur.SuppressionCompteur"
        Case sti_erreur To sti_erreur_max
            Err.Raise Err.Number, Err.Source, Err.Description
        Case Else
            RaiseError 9999, "STICompteur.SuppressionCompteur" & vbLf & Err.Number & vbLf & Err.Description
    End Select
    Resume SuppressionComptes_FIN
    Resume
    
End Sub
             */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " DELETE FROM COMPTAGE ";
                ChaineSQL += $" WHERE CPTR_ID = {item.CPTR_ID}";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
        }
        #region LettreCompteurCRUD
        // GET wapi/WebApiRefData/ListMois
        public List<VMTexte_Lettre> LettreCompteur_Liste()
        {
            List<VMTexte_Lettre> itemList = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = " SELECT ";
                szSQL += " TELE_ID, TELE_INTI, TELE_TEXT, TELE_DATE_CREA, ";
                szSQL += " TELE_DATE_MODI, TELE_OPER_CODE ";
                szSQL += " FROM Texte_Lettre ";
                szSQL += " ORDER BY 1  ASC";
                itemList = _context.Database.SqlQuery<VMTexte_Lettre>(szSQL)?.ToList();
                return itemList;
            }
        }


        public VMTexte_Lettre LettreCompteur_Save(VMTexte_Lettre item)
        {
            if (item == null)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                Texte_Lettre model = null;
                if (item.TELE_ID == 0)
                {
                    // Si on est en cas de création
                    model = GetModelForInsert<VMTexte_Lettre, Texte_Lettre>(_context, item);
                    model.TELE_DATE_CREA = DateTime.Now;
                    model.TELE_DATE_MODI = DateTime.Now;
                    model.TELE_OPER_CODE = CurrentUser.UserLogin;
                }
                else
                {
                    model = GetModelForUpdate<VMTexte_Lettre, Texte_Lettre>(_context, item, i => i.TELE_ID == item.TELE_ID);
                    model.TELE_DATE_MODI = DateTime.Now;
                    model.TELE_OPER_CODE = CurrentUser.UserLogin;
                }
                // Ecriture dans la base de données Sql server
                _context.SaveChanges();
                // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                item = _mappingContext.GetViewModel<Texte_Lettre, VMTexte_Lettre>(model);
                return item;
            }
        }
        public VMTexte_Lettre LettreCompteur_Destroy(VMTexte_Lettre item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Texte_Lettre model = _context.Texte_Lettre.FirstOrDefault(i => i.TELE_ID == item.TELE_ID);
                // Supprimer l'objet
                _context.Texte_Lettre.Remove(model);
                // Ecriture dans la base de données Sql server
                _context.SaveChanges();
            }
            return item;
        }
        #endregion



        public List<VMSelectItem> ListCompteurByTypeClause(string typeClause, decimal? idOeuvre)
        {
            List<VMSelectItem> listItem = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = $" SELECT ";
                szSQL += " CONVERT(VARCHAR,CPTR_ID) AS ItemCode, COMPTEUR.TYCT_CODE, COMPTEUR.STCO_CODE, ";
                szSQL += " CPTR_DESI AS ItemLabel, CPTR_CUMU_ENTR, CPTR_CUMU_HERT,";
                szSQL += " CPTR_CUMU_MONT_HERT, CPTR_CUMU_NHER, CPTR_CUMU_MONT_NHER, CPTR_CUMU_BENE,";
                szSQL += " CPTR_DATE_SORT, CPTR_APPE_COUT,";
                szSQL += " CPTR_ACTI, CPTR_APPE_COMP, CPTR_APPE_DATE, PERI_LIBE,";
                szSQL += " DATEADD(M, PERI_MOIS, CPTR_APPE_DATE),  *,";
                szSQL += " STCO_LIBE ";
                szSQL += " FROM COMPTEUR";
                szSQL += " LEFT JOIN PERIODICITE_APPEL PEAP ON PEAP.PERI_CODE = COMPTEUR.PERI_CODE ";
                szSQL += " LEFT JOIN SOUS_TYPE_COMPTEUR STCO ON STCO.STCO_CODE = COMPTEUR.STCO_CODE ";
                szSQL += $" WHERE COMPTEUR.TYCT_CODE = '{typeClause}'";
                szSQL += $" AND OEUV_ID ={idOeuvre}";
                szSQL += " ORDER BY 1 ";

                listItem = _context.Database.SqlQuery<VMSelectItem>(szSQL)?.ToList();
                return listItem;
            }
        }
        [BatchMethod(STIClass = "STICompteur", Vb6Function = "RecupDonneesCompteurListeByOeuvre")]
        public List<VMCompteur> RecupDonneesCompteurListeByOeuvre(decimal? idOeuv, string stSaison, string stTypeProg)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMCompteur> listItem = new List<VMCompteur>();
                StringBuilder strSQL = new StringBuilder();
                string saison = "";
                strSQL.AppendLine(" SELECT CPTR_DATE_DERN_CMPT, CPTR_TITR, CPTR_CUMU_HERT, CPTR_DATE_DERN_HERT, CPTR_CUMU_NHER, CPTR_DATE_DERN_NHER, ");
                strSQL.AppendLine(" CPTR_DATE_SORT, OEUV.OEUV_ID,OEUV.cate_oeuv_code,OEUV.OEUV_TITR, CONT.CONT_NOM, CPTR_ID, TYCT_CODE, STCO_CODE, CPTR_DESI, CPTR_ACTI, ");
                strSQL.AppendLine(" OEUV.CATE_OEUV_CODE ");

                strSQL.AppendLine(" FROM COMPTEUR ");
                strSQL.AppendLine(" LEFT JOIN OEUVRE OEUV ON OEUV.OEUV_ID = COMPTEUR.OEUV_ID ");
                strSQL.AppendLine(" LEFT JOIN CONTRACTANT CONT ON CONT.CONT_ID = OEUV.OEUV_PROD_DROI ");
                strSQL.AppendLine(" WHERE TYCT_CODE = 'PAS' ");
                strSQL.AppendLine($" and OEUV.OEUV_ID = {idOeuv} ");
                if (stTypeProg == "Série")
                {
                    strSQL.AppendLine(" AND  OEUV.cate_oeuv_code = 'STV'");
                    if (!String.IsNullOrEmpty(stSaison))
                    {
                        saison = "saison " + stSaison;
                        if (stSaison != "0" && stSaison != "1")
                        {
                            strSQL.AppendLine($" AND  LOWER(OEUV.OEUV_TITR) like '%{saison}%'");
                        }
                        else
                        {
                            strSQL.AppendLine(" AND  ((Lower(OEUV.OEUV_TITR) like '%saison 1%') or (Lower(OEUV.OEUV_TITR) Not like '%saison%'))");
                        }
                    }
                }
                listItem = _context.Database.SqlQuery<VMCompteur>(strSQL.ToString())?.ToList();
                return listItem;
            }
        }
        [BatchMethod(STIClass = "STICompte", Vb6Function = "getCodeChaine")]
        public string GetCodeChaine(string chaineName)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine($" SELECT CHAI_CODE FROM  CHAINE where CHAI_LIBE = '{chaineName.FormatSql()}'");
                //int codeChaine = _context.Database.ExecuteSqlCommand(strSQL.ToString());
                //return codeChaine.ToString();
                //YTR 03/09/2018
                //Recuperer le code chaine et non le nombre de ligne 
                string code = _context.Database.SqlQuery<String>(strSQL.ToString())?.FirstOrDefault();
                if (code == null && !string.IsNullOrWhiteSpace(chaineName))
                {
                    // Nom du fichier et libellé de la table qui ne diffèrent que par les accents (« Ushuaïa TV » / « Ushuaia TV »)
                    code = _context.Database.SqlQuery<String>(
                        "SELECT CHAI_CODE FROM CHAINE WHERE LOWER([dbo].[FN_ElimineAccentSQL](CHAI_LIBE)) = @nom",
                        new System.Data.SqlClient.SqlParameter("@nom", chaineName.ElimineAccents())).FirstOrDefault();
                }
                return code;
            }
        }

        [BatchMethod(STIClass = "frmListeCompters.FRM", Vb6Function = "AjoutCompteur")]
        public VMCompteur AjoutCompteur(decimal? OeuvreID, string oeuvreTitre, string oeuvCategory, DateTime datePassage)
        {
            #region vb6Code
            /*
        Private Function AjoutCompteur(IdOeuvre As String, Titre As String, cat As String, datePassage As String) As Boolean
            AjoutCompteur = False
            With tCompteur2
            'données communes aux différents types de compteur
                .OeuvreID = TesterChaineVide(IdOeuvre, Null)
                .Type = "PAS"
                .SousType = "PAS"
                .Categorie = cat
                .Titre = Titre
                .Designation = ""
                .DateSortie = datePassage
                .DateDernierCompte = datePassage
                .CumulEntree = 0
                .CumulHertzien = 0
                .CumulNonHertzien = 0
                .CumulMontantHertzien = 0
                .CumulMontantNonHertzien = 0
                .CumulResultat = 0
                .DateCreation = Date
                .DateModification = Date
                .Operateur = Operateur.Code
                ' Ajout dans la base des données récupérées
                AjoutCompteur = cCompteur.AjoutCompteur(tCompteur2)
        End Function     
             */
            #endregion
            VMCompteur viewModel = new VMCompteur();
            viewModel.OEUV_ID = OeuvreID;
            viewModel.TYCT_CODE = "PAS";
            viewModel.STCO_CODE = "PAS";
            viewModel.CATE_OEUV_CODE = oeuvCategory;
            viewModel.CPTR_TITR = oeuvreTitre;
            viewModel.CPTR_DESI = "";
            viewModel.CPTR_DATE_SORT = datePassage;
            viewModel.CPTR_DATE_DERN_CMPT = datePassage;
            viewModel.CPTR_CUMU_ENTR = 0;
            viewModel.CPTR_CUMU_HERT = 0;
            viewModel.CPTR_CUMU_NHER = 0;
            viewModel.CPTR_CUMU_MONT_HERT = 0;
            viewModel.CPTR_CUMU_MONT_NHER = 0;
            viewModel.CPTR_CUMU_RESU = 0;

            viewModel = SaveCompteur(viewModel);
            return viewModel;
        }

        public void MAJDateAppelByIdCpt(EFDbContext _context, decimal? idCptr, DateTime? DateAppel)
        {
            #region
            /*
         Public Function MAJDateAppelByIdCpt(idCpt As String, ByVal DateAppel As String) As Long
    Dim strSQL As String

    On Error GoTo Gestion_err

    strSQL = "UPDATE COMPTEUR SET COMPTEUR.CPTR_DATE_DERN_CMPT = '" & DateAppel & "', COMPTEUR.CPTR_APPE_DATE = DATEADD(year,1," & "'" & DateAppel & "')" _
            & " WHERE COMPTEUR.CPTR_ID = " & idCpt

     cn.Execute strSQL, MAJDateAppelByIdCpt

         */
            #endregion

            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine(" UPDATE COMPTEUR ");
            strSQL.AppendLine($" SET COMPTEUR.CPTR_DATE_DERN_CMPT = {DateAppel.ToSqlValue()}");
            strSQL.AppendLine($" , COMPTEUR.CPTR_APPE_DATE = DATEADD(year,1,{DateAppel.ToSqlValue()})");

            strSQL.AppendLine($" WHERE COMPTEUR.CPTR_ID ={idCptr}");
            int nbrUpdate = _context.Database.ExecuteSqlCommand(strSQL.ToString());

        }
        public void MAJTitreOeuvre(EFDbContext _context, decimal idOeuvre, string titre)
        {
            string sql = "";
            sql = $" UPDATE COMPTEUR SET COMPTEUR.CPTR_TITR = {titre.ToSqlValue()} ";
            sql += $" FROM OEUVRE WHERE COMPTEUR.OEUV_ID ={idOeuvre} ";
            sql += $"and Oeuvre.Oeuv_ID={idOeuvre} ";
            _context.Database.ExecuteSqlCommand(sql);
        }
        public VMLettreDeCompteur RecupDonneesContractantOeuvre(VMCompteur item)
        {
            //ajouter le oeuv id et son titre 
            //pour ne pas faire un service qui recupére le libelle
            //RecupLibelleOeuvre
            VMLettreDeCompteur vmLettreDeCptr = new VMLettreDeCompteur();
            StringBuilder strSQL = new StringBuilder();
            StringBuilder strSQLSelect = new StringBuilder();
            StringBuilder strSQLFrom = new StringBuilder();
            StringBuilder strSQLWhere = new StringBuilder();
            #region
            /*
             Public Function RecupDonneesContractantOeuvre(IdOeuvre As String) As String

        Dim szSQL As String
        Dim recOeuvre As Recordset

        On Error GoTo RecupDonneesOeuvre_Err

        szSQL = ""
        szSQL = " SELECT (CASE CONT.CONT_TYPE WHEN '" & STI_SOCIETE & "' THEN CONT.CONT_NOM ELSE CONT.CIVI_CODE + ' ' + " & _
                " CONT.CONT_PREN + ' ' + CONT.CONT_NOM END) AS NOM, ADRE.ADRE_ADR1 AS ADR1, ADRE.ADRE_ADR2 AS ADR2, " & _
                " ADRE.ADRE_ADR3 AS ADR3, ADRE.ADRE_CP AS CODE_POSTAL, ADRE.ADRE_VILL AS VILLE, PAYS.PAYS_LIBE AS NOM_PAYS, " & _
                " ADRE.ADRE_CORR AS DESTINATAIRE FROM OEUVRE " & _
                " LEFT JOIN CONTRACTANT CONT ON CONT.CONT_ID = OEUVRE.OEUV_PROD_DROI " & _
                " LEFT JOIN ADRESSE ADRE ON ADRE.CONT_ID = CONT.CONT_ID AND TYPE_ADRE_CODE = '" & STI_ADRESSE_CORRESP & "'" & _
                " LEFT JOIN PAYS ON PAYS.PAYS_CODE = ADRE.PAYS_CODE " & _
                " WHERE OEUV_ID = '" & IdOeuvre & "' "
             */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                strSQLSelect.AppendLine(" Select C.OEUV_ID,O.OEUV_TITR,");
                strSQLSelect.AppendLine($" (CASE CONT.CONT_TYPE WHEN '{CST_Common.STI_SOCIETE}' THEN CONT.CONT_NOM ELSE CONT.CIVI_CODE + ' ' + CONT.CONT_PREN + ' ' + CONT.CONT_NOM END) AS paramNomRaisonSociale, ");
                strSQLSelect.AppendLine(" ADRE.ADRE_ADR1 AS paramAdresseLigne1, ADRE.ADRE_ADR2 AS paramAdresseLigne2,ADRE.ADRE_ADR3 AS paramAdresseLigne3, ");
                strSQLSelect.AppendLine(" ADRE.ADRE_CP AS paramCodePostal, ADRE.ADRE_VILL AS paramBureauDistributeur, PAYS.PAYS_LIBE AS paramPays,");
                strSQLSelect.AppendLine(" ADRE.ADRE_CORR AS paramDestinataire ");
                strSQLFrom.AppendLine(" from Compteur C");
                strSQLFrom.AppendLine(" left join Oeuvre O ON C.OEUV_ID = O.OEUV_ID");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT CONT ON CONT.CONT_ID = O.OEUV_PROD_DROI ");
                strSQLFrom.AppendLine($" LEFT JOIN ADRESSE ADRE ON ADRE.CONT_ID = CONT.CONT_ID AND TYPE_ADRE_CODE ='{CST_Common.STI_ADRESSE_CORRESP}'");
                strSQLFrom.AppendLine(" LEFT JOIN PAYS ON PAYS.PAYS_CODE = ADRE.PAYS_CODE");
                strSQLWhere.AppendLine($" WHERE C.OEUV_ID={item.OEUV_ID}");
                // strSQLWhere.AppendLine($" and C.CPTR_ID={item.CPTR_ID}");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                vmLettreDeCptr = _context.Database.SqlQuery<VMLettreDeCompteur>(sqlDb).FirstOrDefault();

                return vmLettreDeCptr;
            }
        }
        public VMLettreDeCompteur LettreDeCompteurFromBTN(VMCompteur item)
        {
            #region cmdLettres_Click()
            /*
             Private Sub cmdLettres_Click()

    Dim szLibelle() As String
    Dim szContractant() As String
    
    On Error GoTo cmdLettres_Click_Err
    
    Load frmLettresCompteur
    Tag = "frmLettresCompteur"
    Set frmLettresCompteur.FeuilleAppelante = Me
'on renseigne l'œuvre

    frmLettresCompteur.txtOeuvre.Text = txtOeuvre.Text

'si une oeuvre est liée, on recherche son libellé, puis le contractant courant correspondant (nom, adresse)

    If txtOeuvre.Text <> "" Then

    'libellé

        szLibelle = Split(cCompteur.RecupLibelleOeuvre(txtOeuvre.Text), ";")
        frmLettresCompteur.txtLibelleOeuvre.Text = szLibelle(0)

    'contractant

szContractant = Split(cCompteur.RecupDonneesContractantOeuvre(txtOeuvre.Text), ";")
        frmLettresCompteur.txtNom.Text = szContractant(0)
        frmLettresCompteur.txtAdresse1.Text = szContractant(1)
        frmLettresCompteur.txtAdresse2.Text = szContractant(2)
        frmLettresCompteur.txtAdresse3.Text = szContractant(3)
        frmLettresCompteur.txtCodePostal.Text = szContractant(4)
        frmLettresCompteur.txtBureauDistributeur.Text = szContractant(5)
        frmLettresCompteur.txtPays.Text = szContractant(6)
        frmLettresCompteur.txtDestinataire.Text = szContractant(7)
        If IdCompteur <> "" Then
           
            frmLettresCompteur.cboType.Text = cboTypeCompteur.Text
            frmLettresCompteur.ValeurCompteur (IdCompteur)
       
       End If
       End If
    frmLettresCompteur.Show
             */
            #endregion
            #region ValeurCompteur(Valeur As String)
            /*
             Public Sub ValeurCompteur(Valeur As String)

    On Error GoTo ValeurCompteur_Err

    txtNumCompteur.Text = Valeur
'remplissage de la liste des talents avec tous les talents liés à ce compteur si renseigné
    If txtNumCompteur.Text <> "" Then
        Set cComboListeTalents = New STIgestionCombo
        Set recServListeTalents = cService.ServListeTalents("NUMERO_COMPTEUR", txtNumCompteur.Text, tSociete.Code)
        Set recServListeTousTalents = cService.ServListeTousTalents("NUMERO_COMPTEUR", txtNumCompteur.Text, tSociete.Code)
        cComboListeTalents.ChargeComboBox cboListeTalents, recServListeTalents, "ID_TALENT", "NOM_TALENT", True, Debut
        Call cComboListeTalents.AfficheComboBox("*")
    End If*/
            #endregion
            ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
            VMLettreDeCompteur vmLettreDeCptr = new VMLettreDeCompteur();
            vmLettreDeCptr.OEUV_ID = item.OEUV_ID;

            if (item.OEUV_ID != null)
            {
                vmLettreDeCptr = RecupDonneesContractantOeuvre(item);
                if (item.CPTR_ID != 0)
                {
                    vmLettreDeCptr.selectedTypeClause = _serviceTabRef.LoadTabRefFromDataStore<VMType_Compteur>(p => p.TYCT_CODE == item.TYCT_CODE)?.FirstOrDefault();
                    //frmLettresCompteur.ValeurCompteur(IdCompteur)
                    vmLettreDeCptr.selectedCompteur = ListCompteurByTypeClause(item.TYCT_CODE, item.OEUV_ID).FirstOrDefault();
                    vmLettreDeCptr.selectedTalent = _serviceTalent.GetTalentByTypeClause(item.TYCT_CODE, item.OEUV_ID).FirstOrDefault();
                }
            }
            //vmLettreDeCptr.paramLieu = "Paris";
            //vmLettreDeCptr.paramDate = DateTime.Now;
            return vmLettreDeCptr;
        }

        /// <summary>
        /// Popup « Cas des non retenues » (Compteurs > Diff. TV et Relance diff. TV) : tous les cas de non-retenue, avec pour chacun
        /// s'il est éliminé et le nombre de lignes « Non retenue » de la société de l'utilisateur dans DIFFUSION_TV et DIFFUSION_TV_TEMP.
        /// </summary>
        public List<VMCasNonRetenuDiffusionTv> ListeCasNonRetenusDiffusionsTv()
        {
            List<string> elimines = CasNonRetenuDiffusionTv.CodesElimines();
            List<VMCasNonRetenuDiffusionTv> liste = new List<VMCasNonRetenuDiffusionTv>();
            using (EFDbContext _context = new EFDbContext())
            {
                foreach (CasNonRetenuDiffusionTv cas in CasNonRetenuDiffusionTv.Tous)
                {
                    VMCasNonRetenuDiffusionTv vm = new VMCasNonRetenuDiffusionTv { Code = cas.Code, Libelle = cas.Libelle, Elimine = elimines.Contains(cas.Code) };
                    foreach (bool temp in new[] { false, true })
                    {
                        int nb = 0;
                        try
                        {
                            nb = _context.Database.SqlQuery<int>(
                                "SELECT COUNT(*) FROM " + (temp ? "DIFFUSION_TV_TEMP" : "DIFFUSION_TV")
                                + " WHERE SOCI_CODE = @soci AND DITV_STATUT = 'NON_RETENU' AND DITV_MESSAGE LIKE @debut",
                                new System.Data.SqlClient.SqlParameter("@soci", (object)SocieteCode ?? DBNull.Value),
                                new System.Data.SqlClient.SqlParameter("@debut", CasNonRetenuDiffusionTv.PrefixeMessage + cas.Debut + "%")).FirstOrDefault();
                        }
                        catch (System.Exception)
                        {
                            nb = 0;   // table absente : pas de compte
                        }
                        if (temp) { vm.NbTemp = nb; } else { vm.NbOfficiel = nb; }
                    }
                    liste.Add(vm);
                }
            }
            return liste;
        }

        /// <summary>
        /// Popup « Cas des non retenues » : élimine (elimine = true) ou rétablit un cas, pour les deux sociétés (table DIFFUSION_TV_CAS_ELIMINE).
        /// Renvoie un message d'erreur, ou null si c'est fait.
        /// </summary>
        public string EliminerCasNonRetenuDiffusionsTv(string code, bool elimine)
        {
            if (CurrentUser == null)
            {
                return "Utilisateur non connecté.";
            }
            CasNonRetenuDiffusionTv cas = CasNonRetenuDiffusionTv.Tous.FirstOrDefault(c => c.Code == code);
            if (cas == null)
            {
                return $"Cas inconnu : {code}.";
            }
            try
            {
                using (EFDbContext _context = new EFDbContext())
                {
                    if (elimine)
                    {
                        _context.Database.ExecuteSqlCommand(
                            "IF NOT EXISTS (SELECT 1 FROM DIFFUSION_TV_CAS_ELIMINE WHERE CAS_CODE = @code) "
                            + "INSERT INTO DIFFUSION_TV_CAS_ELIMINE (CAS_CODE, CAS_DATE_ELIM, CAS_UTIL) VALUES (@code, GETDATE(), @util)",
                            new System.Data.SqlClient.SqlParameter("@code", cas.Code),
                            new System.Data.SqlClient.SqlParameter("@util", (object)CurrentUser.UserLogin ?? DBNull.Value));
                    }
                    else
                    {
                        _context.Database.ExecuteSqlCommand("DELETE FROM DIFFUSION_TV_CAS_ELIMINE WHERE CAS_CODE = @code",
                            new System.Data.SqlClient.SqlParameter("@code", cas.Code));
                    }
                }
                return null;
            }
            catch (System.Exception ex)
            {
                return "Enregistrement impossible (la table DIFFUSION_TV_CAS_ELIMINE existe-t-elle ? script Sql PROD\\DIFFUSION_TV_CAS_ELIMINE_CREATE.sql) : " + ex.Message;
            }
        }
    }

    /// <summary>Ligne du popup « Cas des non retenues ».</summary>
    public class VMCasNonRetenuDiffusionTv
    {
        public string Code { get; set; }
        public string Libelle { get; set; }
        public bool Elimine { get; set; }
        /// <summary>Lignes « Non retenue » de ce cas dans DIFFUSION_TV (société de l'utilisateur).</summary>
        public int NbOfficiel { get; set; }
        /// <summary>Lignes « Non retenue » de ce cas dans DIFFUSION_TV_TEMP (société de l'utilisateur).</summary>
        public int NbTemp { get; set; }
    }

    /// <summary>
    /// Cas de non-retenue des diffusions TV : chaque cas est reconnu au début de la cause écrite par le batch
    /// (TracerNonRetenue de DiffusionTvMain.cs) dans DITV_MESSAGE, après « Non retenue parce que ».
    /// Un cas éliminé (table DIFFUSION_TV_CAS_ELIMINE, deux sociétés) n'est plus tracé par le batch et ses lignes sont masquées des listes.
    /// </summary>
    public class CasNonRetenuDiffusionTv
    {
        public const string PrefixeMessage = "Non retenue parce que ";
        public string Code { get; private set; }
        public string Libelle { get; private set; }
        /// <summary>Début de la cause (texte exact écrit par le batch).</summary>
        public string Debut { get; private set; }

        private CasNonRetenuDiffusionTv(string code, string libelle, string debut)
        {
            Code = code; Libelle = libelle; Debut = debut;
        }

        public static readonly List<CasNonRetenuDiffusionTv> Tous = new List<CasNonRetenuDiffusionTv>
        {
            new CasNonRetenuDiffusionTv("AFFAIRES_CLOTUREES", "Toutes les affaires de l'œuvre sont clôturées", "toutes les affaires de l'œuvre sont clôturées"),
            new CasNonRetenuDiffusionTv("CLAUSES_POURCENT", "« Clauses pourcent. » cochée sur aucune affaire de l'œuvre", "« Clauses pourcent. » n'est cochée sur aucune affaire"),
            new CasNonRetenuDiffusionTv("SANS_PERSONNES", "Le fichier ne donne ni acteur ni réalisateur", "le fichier ne donne ni acteur ni réalisateur"),
            new CasNonRetenuDiffusionTv("PILOTE", "Œuvre marquée « pilote » dans GDM", "l'œuvre est marquée « pilote »"),
            new CasNonRetenuDiffusionTv("CATEGORIE", "Catégorie de l'œuvre différente du type de programme du fichier", "la catégorie de l'œuvre ("),
            new CasNonRetenuDiffusionTv("REALISATEUR_NON_RENSEIGNE", "Réalisateur de l'œuvre non renseigné dans GDM", "le réalisateur de l'œuvre n'est pas renseigné"),
            new CasNonRetenuDiffusionTv("REALISATEUR", "Réalisateur du fichier différent de celui de l'œuvre", "le réalisateur du fichier ("),
            new CasNonRetenuDiffusionTv("TITRE_REALISATEUR", "Titre ou réalisateur pas assez proches de ceux du fichier", "le titre ou le réalisateur de l'œuvre ne correspondent pas assez"),
            new CasNonRetenuDiffusionTv("SAISON_EPISODE", "Saison ou épisode du fichier différents du titre de l'œuvre", "la saison ou l'épisode du fichier"),
            new CasNonRetenuDiffusionTv("SANS_COMPTEUR", "Aucun compteur pour l'œuvre (œuvre non confirmée par le fichier)", "aucun compteur n'existe pour l'œuvre"),
        };

        /// <summary>Code du cas d'une cause écrite par le batch (sans « Non retenue parce que »), null si aucun cas ne correspond.</summary>
        public static string CodeDeCause(string cause)
        {
            CasNonRetenuDiffusionTv cas = Tous.FirstOrDefault(c => (cause ?? "").StartsWith(c.Debut, StringComparison.Ordinal));
            return cas?.Code;
        }

        /// <summary>Codes des cas éliminés (table DIFFUSION_TV_CAS_ELIMINE) ; liste vide si la table n'existe pas encore.</summary>
        public static List<string> CodesElimines()
        {
            try
            {
                using (EFDbContext _context = new EFDbContext())
                {
                    return _context.Database.SqlQuery<string>(
                        "IF OBJECT_ID(N'[dbo].[DIFFUSION_TV_CAS_ELIMINE]', N'U') IS NOT NULL SELECT CAS_CODE FROM DIFFUSION_TV_CAS_ELIMINE").ToList();
                }
            }
            catch (System.Exception)
            {
                return new List<string>();
            }
        }

        /// <summary>Condition SQL (« AND NOT (...) ») qui masque les lignes « Non retenue » des cas éliminés ; vide si aucun.</summary>
        public static string FiltreSqlCasElimines(List<string> codesElimines)
        {
            List<string> conditions = Tous.Where(c => codesElimines != null && codesElimines.Contains(c.Code))
                .Select(c => "DITV_MESSAGE LIKE N'" + (PrefixeMessage + c.Debut).Replace("'", "''").Replace("[", "[[]") + "%'")
                .ToList();
            return conditions.Count == 0 ? "" : "AND NOT (DITV_STATUT = 'NON_RETENU' AND (" + string.Join(" OR ", conditions) + ")) ";
        }
    }
}
