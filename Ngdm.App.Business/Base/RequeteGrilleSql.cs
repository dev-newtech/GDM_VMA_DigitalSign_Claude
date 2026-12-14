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

namespace Ngdm.App.Business.Base
{
    /// <summary>
    /// Traduit le tri et les filtres de colonne d'une grille Kendo en SQL, pour que SQL Server ne renvoie
    /// que la page affichée (au lieu de toute la table). La requête de la liste est utilisée comme
    /// sous-requête "Q" : les noms de colonnes sont ceux de son SELECT, et seules les colonnes de la
    /// liste blanche sont acceptées. Si un tri ou un filtre n'est pas traduisible, Initialiser renvoie
    /// false et l'appelant garde l'ancien fonctionnement (chargement complet puis tri/filtre en mémoire).
    /// </summary>
    public abstract class RequeteGrilleSql
    {
        private readonly HashSet<string> _colonnes;
        private readonly string _triParDefaut;
        private readonly string _colonneId;
        private readonly string _sensId;
        private readonly List<KeyValuePair<string, string>> _valeurs = new List<KeyValuePair<string, string>>();

        /// <summary>Clause WHERE sur la sous-requête Q (vide si aucun filtre)</summary>
        public string Where { get; private set; }

        /// <summary>Contenu de l'ORDER BY (sans le mot-clé), toujours renseigné</summary>
        public string OrderBy { get; private set; }

        /// <param name="colonnes">colonnes du SELECT autorisées pour le tri et les filtres</param>
        /// <param name="triParDefaut">tri quand la grille n'en demande pas, ex. "Q.[AFFA_DATE_CREA] DESC"</param>
        /// <param name="colonneId">identifiant ajouté en dernier au tri pour une pagination stable</param>
        /// <param name="sensId">"ASC" ou "DESC" pour l'identifiant</param>
        protected RequeteGrilleSql(HashSet<string> colonnes, string triParDefaut, string colonneId, string sensId)
        {
            _colonnes = colonnes;
            _triParDefaut = triParDefaut;
            _colonneId = colonneId;
            _sensId = sensId;
            Where = "";
            OrderBy = "";
        }

        protected bool Initialiser(DataSourceRequest dsRequest)
        {
            // Filtres de colonne : les filtres de premier niveau sont combinés par AND
            List<string> conditions = new List<string>();
            if (dsRequest != null && dsRequest.Filters != null)
            {
                foreach (IFilterDescriptor filtre in dsRequest.Filters)
                {
                    string condition;
                    if (!TraduireFiltre(filtre, out condition))
                        return false;
                    if (condition != "")
                        conditions.Add(condition);
                }
            }
            if (conditions.Count > 0)
                Where = " WHERE " + string.Join(" AND ", conditions);

            // Tri : celui de la grille, sinon le tri par défaut de la liste.
            // L'identifiant est ajouté en dernier pour que la pagination soit stable.
            List<string> tris = new List<string>();
            bool triSurId = false;
            if (dsRequest != null && dsRequest.Sorts != null)
            {
                foreach (SortDescriptor tri in dsRequest.Sorts)
                {
                    if (tri == null || !_colonnes.Contains(tri.Member ?? ""))
                        return false;
                    tris.Add($"Q.[{tri.Member}] {(tri.SortDirection == ListSortDirection.Descending ? "DESC" : "ASC")}");
                    if (tri.Member == _colonneId)
                        triSurId = true;
                }
            }
            if (tris.Count == 0)
                tris.Add(_triParDefaut);
            if (!triSurId)
                tris.Add($"Q.[{_colonneId}] {_sensId}");
            OrderBy = string.Join(", ", tris);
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
            if (simple == null || !_colonnes.Contains(simple.Member ?? "") || simple.Value == null)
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
