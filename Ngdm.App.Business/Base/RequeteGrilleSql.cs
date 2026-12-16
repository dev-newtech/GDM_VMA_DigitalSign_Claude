using Kendo.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.Infrastructure;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection;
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
        private readonly List<KeyValuePair<string, object>> _valeurs = new List<KeyValuePair<string, object>>();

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
        /// Paramètres des filtres (nouvelles instances à chaque appel : un SqlParameter ne peut servir qu'à une commande).
        /// Types et tailles fixes, NVARCHAR(200) ou DECIMAL(38, 10) : sinon ADO.NET déclare la longueur du texte saisi
        /// et SQL Server compile un plan par longueur.
        /// </summary>
        public object[] CreerParametres()
        {
            return _valeurs.Select(v => v.Value is decimal
                ? (object)new SqlParameter(v.Key, SqlDbType.Decimal) { Precision = 38, Scale = 10, Value = v.Value }
                : new SqlParameter(v.Key, SqlDbType.NVarChar, 200) { Value = v.Value }).ToArray();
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

        /// <summary>
        /// Lit une page de grille par SQL Server : sqlListe (requête de la liste, sans ORDER BY) devient la sous-requête Q,
        /// puis COUNT(*) (et les sommes demandées par la grille) et la page seule (OFFSET / FETCH).
        /// Renvoie null si la grille n'est pas paginée côté serveur (dsRequest absent, PageSize 0 : serverOperations false),
        /// si elle groupe les lignes, ou si un tri, un filtre ou un agrégat n'est pas traduisible :
        /// l'appelant garde alors l'ancien fonctionnement (liste complète puis ToDataSourceResult).
        /// </summary>
        /// <param name="colonnes">colonnes du SELECT de sqlListe autorisées pour le tri, les filtres et les sommes</param>
        public static DataSourceResult LirePage<T>(Database db, string sqlListe, DataSourceRequest dsRequest,
            HashSet<string> colonnes, string triParDefaut, string colonneId, string sensId)
        {
            if (dsRequest == null || dsRequest.PageSize <= 0 || (dsRequest.Groups != null && dsRequest.Groups.Count > 0))
                return null;

            // Agrégats du pied de grille : seules les sommes de colonnes autorisées sont traduites
            List<AggregateFunction> sommes = new List<AggregateFunction>();
            if (dsRequest.Aggregates != null)
            {
                foreach (AggregateDescriptor descripteur in dsRequest.Aggregates)
                {
                    foreach (AggregateFunction fonction in descripteur.Aggregates)
                    {
                        if (string.IsNullOrEmpty(fonction.SourceField))
                            fonction.SourceField = descripteur.Member;
                        if (!(fonction is SumFunction) || !colonnes.Contains(fonction.SourceField ?? ""))
                            return null;
                        sommes.Add(fonction);
                    }
                }
            }

            RequeteGrilleSimple requete = new RequeteGrilleSimple(colonnes, triParDefaut, colonneId, sensId);
            if (!requete.Initialiser(dsRequest))
                return null;

            string sqlSousRequete = $" FROM ( {sqlListe} ) AS Q {requete.Where} ";
            DataSourceResult resultat = new DataSourceResult();
            if (sommes.Count == 0)
            {
                resultat.Total = db.SqlQuery<int>($"SELECT COUNT(*) {sqlSousRequete}", requete.CreerParametres()).Single();
            }
            else
            {
                // Une seule lecture pour le total et les sommes : une ligne (Numero, Valeur) par résultat
                StringBuilder calculs = new StringBuilder("COUNT(*) AS A0");
                StringBuilder valeurs = new StringBuilder("(0, CAST(T.A0 AS DECIMAL(38, 6)))");
                for (int i = 0; i < sommes.Count; i++)
                {
                    calculs.Append($", SUM(CAST(Q.[{sommes[i].SourceField}] AS DECIMAL(38, 6))) AS A{i + 1}");
                    valeurs.Append($", ({i + 1}, T.A{i + 1})");
                }
                Dictionary<int, decimal?> lus = db.SqlQuery<ValeurAgregat>(
                    $"SELECT V.Numero, V.Valeur FROM (SELECT {calculs} {sqlSousRequete}) AS T CROSS APPLY (VALUES {valeurs}) AS V (Numero, Valeur)",
                    requete.CreerParametres()).ToDictionary(v => v.Numero, v => v.Valeur);

                resultat.Total = (int)(lus[0] ?? 0);
                List<AggregateResult> agregats = new List<AggregateResult>();
                for (int i = 0; i < sommes.Count; i++)
                {
                    // Même type que la propriété du modèle (comme la somme calculée par Kendo), 0 s'il n'y a aucune valeur
                    agregats.Add(new AggregateResult(ConvertirSomme(typeof(T), sommes[i].SourceField, lus[i + 1] ?? 0m), resultat.Total, sommes[i]));
                }
                resultat.AggregateResults = agregats;
            }

            int taillePage = dsRequest.PageSize;
            int numeroPage = Math.Max(1, dsRequest.Page);
            resultat.Data = db.SqlQuery<T>(
                $"SELECT Q.* {sqlSousRequete} ORDER BY {requete.OrderBy} OFFSET @pDecalage ROWS FETCH NEXT @pTaillePage ROWS ONLY",
                requete.CreerParametres((numeroPage - 1) * taillePage, taillePage)).ToList();
            return resultat;
        }

        /// <summary>
        /// Ancien fonctionnement : liste complète, puis tri, filtres, pagination et sommes faits en mémoire par Kendo
        /// (dsRequest null : liste complète sans traitement)
        /// </summary>
        public static DataSourceResult ResultatComplet<T>(List<T> liste, DataSourceRequest dsRequest)
        {
            if (dsRequest == null)
                return new DataSourceResult { Data = liste, Total = liste.Count };

            // Kendo ne sait pas appliquer « commence par / contient / finit par / ne contient pas » à une colonne
            // qui n'est pas du texte (ex. recherche rapide sur un ID) : « Provided expression should have string type ».
            // Ces filtres sont appliqués ici sur le texte de la valeur (comme CONVERT(NVARCHAR) dans la version SQL),
            // les autres restent faits par Kendo.
            if (dsRequest.Filters == null || !dsRequest.Filters.Any(f => ContientFiltreTexteHorsTexte(typeof(T), f)))
                return liste.ToDataSourceResult(dsRequest);

            List<IFilterDescriptor> filtresKendo = new List<IFilterDescriptor>();
            List<Func<T, bool>> predicats = new List<Func<T, bool>>();
            foreach (IFilterDescriptor filtre in dsRequest.Filters)
                SeparerFiltre(filtre, filtresKendo, predicats);

            DataSourceRequest requeteKendo = new DataSourceRequest
            {
                Page = dsRequest.Page,
                PageSize = dsRequest.PageSize,
                Sorts = dsRequest.Sorts,
                Groups = dsRequest.Groups,
                Aggregates = dsRequest.Aggregates,
                Filters = filtresKendo
            };
            return liste.Where(ligne => predicats.All(p => p(ligne))).ToList().ToDataSourceResult(requeteKendo);
        }

        private static bool EstOperateurTexte(FilterOperator operateur)
        {
            return operateur == FilterOperator.StartsWith || operateur == FilterOperator.Contains
                || operateur == FilterOperator.EndsWith || operateur == FilterOperator.DoesNotContain;
        }

        /// <summary>Vrai si le filtre (ou un de ses sous-filtres) est un filtre texte sur une propriété qui n'est pas du texte</summary>
        private static bool ContientFiltreTexteHorsTexte(Type modele, IFilterDescriptor filtre)
        {
            CompositeFilterDescriptor composite = filtre as CompositeFilterDescriptor;
            if (composite != null)
                return composite.FilterDescriptors.Any(f => ContientFiltreTexteHorsTexte(modele, f));
            FilterDescriptor simple = filtre as FilterDescriptor;
            if (simple == null || !EstOperateurTexte(simple.Operator))
                return false;
            PropertyInfo propriete = modele.GetProperty(simple.Member ?? "");
            return propriete != null && propriete.PropertyType != typeof(string);
        }

        /// <summary>
        /// Répartit un filtre : ce que Kendo sait faire reste dans filtresKendo, le reste devient un prédicat.
        /// Un groupe « ET » est découpé ; un groupe « OU » qui contient un filtre texte sur un nombre devient un seul prédicat.
        /// </summary>
        private static void SeparerFiltre<T>(IFilterDescriptor filtre, List<IFilterDescriptor> filtresKendo, List<Func<T, bool>> predicats)
        {
            if (!ContientFiltreTexteHorsTexte(typeof(T), filtre))
            {
                filtresKendo.Add(filtre);
                return;
            }
            CompositeFilterDescriptor composite = filtre as CompositeFilterDescriptor;
            if (composite != null && composite.LogicalOperator == FilterCompositionLogicalOperator.And)
            {
                foreach (IFilterDescriptor enfant in composite.FilterDescriptors)
                    SeparerFiltre(enfant, filtresKendo, predicats);
                return;
            }
            predicats.Add(Predicat<T>(filtre));
        }

        private static Func<T, bool> Predicat<T>(IFilterDescriptor filtre)
        {
            if (!ContientFiltreTexteHorsTexte(typeof(T), filtre))
            {
                // Filtre ordinaire dans un groupe « OU » : évalué par Kendo, ligne par ligne
                IFilterDescriptor[] filtres = { filtre };
                return ligne => new[] { ligne }.AsQueryable().Where(filtres).Cast<T>().Any();
            }
            CompositeFilterDescriptor composite = filtre as CompositeFilterDescriptor;
            if (composite != null)
            {
                List<Func<T, bool>> enfants = composite.FilterDescriptors.Select(Predicat<T>).ToList();
                if (composite.LogicalOperator == FilterCompositionLogicalOperator.Or)
                    return ligne => enfants.Any(p => p(ligne));
                return ligne => enfants.All(p => p(ligne));
            }

            FilterDescriptor simple = (FilterDescriptor)filtre;
            PropertyInfo propriete = typeof(T).GetProperty(simple.Member);
            string cherche = Convert.ToString(simple.Value, CultureInfo.InvariantCulture) ?? "";
            FilterOperator operateur = simple.Operator;
            return ligne =>
            {
                object valeur = propriete.GetValue(ligne, null);
                if (valeur == null)
                    return false; // comme LIKE / NOT LIKE sur NULL en SQL
                string texte = Convert.ToString(valeur, CultureInfo.InvariantCulture) ?? "";
                switch (operateur)
                {
                    case FilterOperator.StartsWith: return texte.StartsWith(cherche, StringComparison.OrdinalIgnoreCase);
                    case FilterOperator.EndsWith: return texte.EndsWith(cherche, StringComparison.OrdinalIgnoreCase);
                    case FilterOperator.Contains: return texte.IndexOf(cherche, StringComparison.OrdinalIgnoreCase) >= 0;
                    default: return texte.IndexOf(cherche, StringComparison.OrdinalIgnoreCase) < 0; // DoesNotContain
                }
            };
        }

        private static object ConvertirSomme(Type modele, string colonne, decimal somme)
        {
            somme = somme / 1.000000000000000000000000000000000m; // retire les zéros ajoutés par DECIMAL(38, 6)
            PropertyInfo propriete = modele.GetProperty(colonne);
            Type type = propriete == null ? typeof(decimal) : (Nullable.GetUnderlyingType(propriete.PropertyType) ?? propriete.PropertyType);
            return type == typeof(decimal) ? somme : Convert.ChangeType(somme, type, CultureInfo.InvariantCulture);
        }

        /// <summary>Ligne lue par LirePage pour le total et les sommes (public : instanciée par Entity Framework)</summary>
        public sealed class ValeurAgregat
        {
            public int Numero { get; set; }
            public decimal? Valeur { get; set; }
        }

        /// <summary>Requête de grille décrite par ses seuls paramètres (utilisée par LirePage)</summary>
        private sealed class RequeteGrilleSimple : RequeteGrilleSql
        {
            public RequeteGrilleSimple(HashSet<string> colonnes, string triParDefaut, string colonneId, string sensId)
                : base(colonnes, triParDefaut, colonneId, sensId) { }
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

            string nom = "@pFiltre" + _valeurs.Count;
            string valeur = Convert.ToString(simple.Value, CultureInfo.InvariantCulture);
            switch (simple.Operator)
            {
                case FilterOperator.StartsWith:
                    _valeurs.Add(new KeyValuePair<string, object>(nom, EchapperLike(valeur) + "%"));
                    condition = $"CONVERT(NVARCHAR(200), Q.[{simple.Member}]) LIKE {nom}";
                    return true;
                case FilterOperator.Contains:
                    _valeurs.Add(new KeyValuePair<string, object>(nom, "%" + EchapperLike(valeur) + "%"));
                    condition = $"CONVERT(NVARCHAR(200), Q.[{simple.Member}]) LIKE {nom}";
                    return true;
                case FilterOperator.IsEqualTo:
                    if (simple.Value is string)
                    {
                        _valeurs.Add(new KeyValuePair<string, object>(nom, valeur));
                        condition = $"CONVERT(NVARCHAR(200), Q.[{simple.Member}]) = {nom}";
                        return true;
                    }
                    // Nombre (recherche rapide sur un identifiant, filtre « égal à ») : comparaison numérique, comme Kendo.
                    // Kendo n'envoie un nombre que pour une propriété numérique, donc une colonne numérique.
                    // Autres types (date, booléen) : non traduits, ancien fonctionnement.
                    decimal nombre;
                    if (!EnDecimal(simple.Value, out nombre))
                        return false;
                    _valeurs.Add(new KeyValuePair<string, object>(nom, nombre));
                    condition = $"Q.[{simple.Member}] = {nom}";
                    return true;
                default:
                    return false;
            }
        }

        private static bool EnDecimal(object valeur, out decimal nombre)
        {
            nombre = 0;
            if (valeur is double || valeur is float)
            {
                double d = Convert.ToDouble(valeur, CultureInfo.InvariantCulture);
                if (double.IsNaN(d) || double.IsInfinity(d) || Math.Abs(d) >= 1e27)
                    return false;
                nombre = Convert.ToDecimal(d, CultureInfo.InvariantCulture);
                return true;
            }
            if (valeur is decimal || valeur is int || valeur is long || valeur is short)
            {
                nombre = Convert.ToDecimal(valeur, CultureInfo.InvariantCulture);
                return true;
            }
            return false;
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
