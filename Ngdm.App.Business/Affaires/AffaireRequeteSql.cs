using Kendo.Mvc;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Ngdm.App.Business.Affaires
{
    /// <summary>
    /// Traduit le tri et les filtres de colonne de la grille des affaires en SQL,
    /// pour que SQL Server ne renvoie que la page affichée (au lieu de toute la table).
    /// La requête des affaires est utilisée comme sous-requête "Q" : les noms de colonnes
    /// sont ceux du SELECT, et seules les colonnes de la liste blanche sont acceptées.
    /// Si un tri ou un filtre n'est pas traduisible, TryCreer renvoie false et l'appelant
    /// garde l'ancien fonctionnement (chargement complet puis tri/filtre en mémoire).
    /// </summary>
    public class AffaireRequeteSql
    {
        // Colonnes présentes dans le SELECT de ServiceAffaire.Liste (tous modes de liste)
        private static readonly HashSet<string> ColonnesAutorisees = new HashSet<string>(StringComparer.Ordinal)
        {
            "AFFA_ID", "CATE_OEUV_CODE", "AFFA_PROL", "AFFA_LIBE", "AFFA_TALE_NOM", "ACTI_CODE", "METI_CODE",
            "AFFA_CONT_ORIG_ID", "AFFA_CONT_NOM", "AFFA_CONT_COUR_ID", "AFFA_CONT_SUBR_ID",
            "AFFA_AGIN_ORIG_COD1", "AFFA_AGIN_ORIG_COD2", "AFFA_AGIN_ORIG_COD3",
            "AFFA_AGIN_COUR_COD1", "AFFA_AGIN_COUR_COD2", "AFFA_AGIN_COUR_COD3", "AFFA_AGEX_COUR_CODE",
            "AFFA_TYPE_CLOT", "AFFA_COMM_MODE", "AFFA_CLAU_PCTG", "AFFA_PREV_GLOB", "AFFA_TALE_DCD",
            "OEUV_ID", "OEUV_TITR", "MONN_CODE", "AFFA_PREV_DEVI", "AFFA_TERM_DATE",
            "ASSI_CODE", "COMP_CODE", "PRES_CODE", "AFFA_OPER_CODE", "AFFA_DATE_MODI", "AFFA_ROLE_TENU",
            "SOCI_CODE", "AFFA_VALI", "AFFA_DATE_CREA", "AFFA_COMM_TAUX", "TALE_ID", "AFFA_DATE_FIN_DROI"
        };

        private readonly List<KeyValuePair<string, string>> _valeurs = new List<KeyValuePair<string, string>>();

        /// <summary>Clause WHERE sur la sous-requête Q (vide si aucun filtre)</summary>
        public string Where { get; private set; }

        /// <summary>Contenu de l'ORDER BY (sans le mot-clé), toujours renseigné</summary>
        public string OrderBy { get; private set; }

        private AffaireRequeteSql()
        {
            Where = "";
            OrderBy = "";
        }

        public static bool TryCreer(DataSourceRequest dsRequest, out AffaireRequeteSql requete)
        {
            requete = new AffaireRequeteSql();

            // Filtres de colonne : les filtres de premier niveau sont combinés par AND
            List<string> conditions = new List<string>();
            if (dsRequest != null && dsRequest.Filters != null)
            {
                foreach (IFilterDescriptor filtre in dsRequest.Filters)
                {
                    string condition;
                    if (!requete.TraduireFiltre(filtre, out condition))
                    {
                        requete = null;
                        return false;
                    }
                    if (condition != "")
                        conditions.Add(condition);
                }
            }
            if (conditions.Count > 0)
                requete.Where = " WHERE " + string.Join(" AND ", conditions);

            // Tri : celui de la grille, sinon le tri historique (date de création décroissante).
            // L'identifiant est ajouté en dernier pour que la pagination soit stable.
            List<string> tris = new List<string>();
            bool triSurId = false;
            if (dsRequest != null && dsRequest.Sorts != null)
            {
                foreach (SortDescriptor tri in dsRequest.Sorts)
                {
                    if (tri == null || !ColonnesAutorisees.Contains(tri.Member ?? ""))
                    {
                        requete = null;
                        return false;
                    }
                    tris.Add($"Q.[{tri.Member}] {(tri.SortDirection == ListSortDirection.Descending ? "DESC" : "ASC")}");
                    if (tri.Member == "AFFA_ID")
                        triSurId = true;
                }
            }
            if (tris.Count == 0)
                tris.Add("Q.[AFFA_DATE_CREA] DESC");
            if (!triSurId)
                tris.Add("Q.[AFFA_ID] DESC");
            requete.OrderBy = string.Join(", ", tris);
            return true;
        }

        /// <summary>
        /// Nouveaux paramètres SQL à chaque appel (un SqlParameter ne peut servir qu'à une seule requête)
        /// </summary>
        /// <summary>
        /// Paramètres des filtres (nouvelles instances à chaque appel : un SqlParameter ne peut servir qu'à une commande).
        /// Taille fixe NVARCHAR(200) : sinon ADO.NET déclare la longueur du texte saisi et SQL Server compile un plan par longueur.
        /// </summary>
        public object[] CreerParametres()
        {
            return _valeurs.Select(v => (object)new SqlParameter(v.Key, SqlDbType.NVarChar, 200) { Value = v.Value }).ToArray();
        }

        /// <summary>
        /// Paramètres des filtres + pagination (@pDecalage, @pTaillePage) : un seul plan SQL réutilisé quelle que soit la page.
        /// </summary>
        public object[] CreerParametres(int decalage, int taillePage)
        {
            List<object> parametres = CreerParametres().ToList();
            parametres.Add(new SqlParameter("@pDecalage", SqlDbType.Int) { Value = decalage });
            parametres.Add(new SqlParameter("@pTaillePage", SqlDbType.Int) { Value = taillePage });
            return parametres.ToArray();
        }

        private bool TraduireFiltre(IFilterDescriptor filtre, out string condition)
        {
            condition = "";
            CompositeFilterDescriptor composite = filtre as CompositeFilterDescriptor;
            if (composite != null)
            {
                List<string> parties = new List<string>();
                foreach (IFilterDescriptor enfant in composite.FilterDescriptors)
                {
                    string partie;
                    if (!TraduireFiltre(enfant, out partie))
                        return false;
                    if (partie != "")
                        parties.Add(partie);
                }
                if (parties.Count > 0)
                {
                    string liaison = composite.LogicalOperator == FilterCompositionLogicalOperator.Or ? " OR " : " AND ";
                    condition = "(" + string.Join(liaison, parties) + ")";
                }
                return true;
            }

            FilterDescriptor simple = filtre as FilterDescriptor;
            if (simple == null || !ColonnesAutorisees.Contains(simple.Member ?? "") || simple.Value == null)
                return false;

            string valeur = Convert.ToString(simple.Value, CultureInfo.InvariantCulture);
            string motif;
            switch (simple.Operator)
            {
                case FilterOperator.StartsWith:
                    motif = EchapperLike(valeur) + "%";
                    break;
                case FilterOperator.Contains:
                    motif = "%" + EchapperLike(valeur) + "%";
                    break;
                default:
                    return false;
            }

            string nom = "@pFiltre" + _valeurs.Count;
            _valeurs.Add(new KeyValuePair<string, string>(nom, motif));
            condition = $"CONVERT(NVARCHAR(200), Q.[{simple.Member}]) LIKE {nom}";
            return true;
        }

        private static string EchapperLike(string valeur)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in valeur)
            {
                if (c == '[' || c == '%' || c == '_')
                    sb.Append('[').Append(c).Append(']');
                else
                    sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
