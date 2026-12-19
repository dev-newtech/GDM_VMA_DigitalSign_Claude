using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Ngdm.App.Business.Recherche
{
    /// <summary>
    /// Recherche globale du bandeau (Ctrl+K) : talents, affaires, œuvres et factures,
    /// dans toutes les sociétés autorisées de l'utilisateur et quel que soit leur statut
    /// (une affaire terminée ou d'une autre société est trouvée, avec un badge qui le signale).
    /// Recherche par mots (tous les mots doivent être trouvés, sans tenir compte des accents ni de la casse)
    /// ou par début d'identifiant / numéro de facture.
    /// </summary>
    public class ServiceRechercheGlobale : ServiceBase
    {
        /// <summary>Nombre maximal de résultats par catégorie</summary>
        public const int NB_MAX_PAR_TYPE = 8;
        public const int LONGUEUR_MIN = 2;
        private const int NB_MOTS_MAX = 5;
        private const string COLLATION = "Latin1_General_CI_AI";

        private static readonly Dictionary<string, string> LIBELLES_STATUT_TALENT = new Dictionary<string, string>
        {
            { CST_Talents.STI_STATUT_TALENT_EFFECTIF, "Effectif" },
            { CST_Talents.STI_STATUT_TALENT_ESSAI, "Essai" },
            { CST_Talents.STI_STATUT_TALENT_DCD, "Décédé" },
            { CST_Talents.STI_STATUT_TALENT_DCD_GERE, "Décédé géré" },
            { CST_Talents.STI_STATUT_TALENT_PARTI, "Parti" },
            { CST_Talents.STI_STATUT_TALENT_PARTI_GERE, "Parti géré" },
            { CST_Talents.STI_STATUT_TALENT_EN_ATTENTE, "En attente" },
            { CST_Talents.STI_STATUT_TALENT_EN_ATTENTE_PARTI, "En attente parti" }
        };

        private static readonly HashSet<string> STATUTS_TALENT_INACTIFS = new HashSet<string>
        {
            CST_Talents.STI_STATUT_TALENT_DCD, CST_Talents.STI_STATUT_TALENT_DCD_GERE,
            CST_Talents.STI_STATUT_TALENT_PARTI, CST_Talents.STI_STATUT_TALENT_PARTI_GERE,
            CST_Talents.STI_STATUT_TALENT_EN_ATTENTE_PARTI
        };

        public ServiceRechercheGlobale(VMUserProfile currentUser) : base(currentUser)
        {
        }

        public VMRechercheGlobaleResultat Chercher(string terme, bool toutesSocietes)
        {
            terme = (terme ?? string.Empty).Trim();
            VMRechercheGlobaleResultat resultat = new VMRechercheGlobaleResultat
            {
                Terme = terme,
                SocieteCourante = SocieteCode,
                FacturesAutorisees = DroitFactures()
            };
            if (terme.Length < LONGUEUR_MIN)
                return resultat;

            List<string> mots = terme.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                     .Take(NB_MOTS_MAX).ToList();
            bool numerique = terme.All(char.IsDigit);
            bool contientChiffre = terme.Any(char.IsDigit);

            using (EFDbContext _context = new EFDbContext())
            {
                Dictionary<string, string> societes = SocietesAutorisees(_context, toutesSocietes);
                if (societes.Count == 0)
                    return resultat;

                resultat.Talents = Talents(_context, societes, mots, numerique ? terme : null);
                resultat.Affaires = Affaires(_context, societes, mots, numerique ? terme : null);
                resultat.Oeuvres = Oeuvres(_context, mots, numerique ? terme : null);
                if (resultat.FacturesAutorisees && contientChiffre)
                    resultat.Factures = Factures(_context, societes, terme);
            }
            return resultat;
        }

        private bool DroitFactures()
        {
            return CurrentUser != null
                && (CurrentUser.IsHyperviseur
                    || (CurrentUser.DroitDomaines != null && CurrentUser.DroitDomaines.Contains(CST_Droits.STI_DROIT_CONS_COMPT)));
        }

        /// <summary>Sociétés (code → libellé) auxquelles l'utilisateur a droit, ou seulement la société de connexion</summary>
        private Dictionary<string, string> SocietesAutorisees(EFDbContext context, bool toutesSocietes)
        {
            var societes = context.Database.SqlQuery<SocieteCodeLibelle>(
                "SELECT SOCI_CODE, SOCI_LIBE FROM SOCIETE ORDER BY SOCI_CODE").ToList();
            Dictionary<string, string> autorisees = new Dictionary<string, string>();
            foreach (var societe in societes)
            {
                if (string.IsNullOrEmpty(societe.SOCI_CODE) || autorisees.ContainsKey(societe.SOCI_CODE))
                    continue;
                bool courante = societe.SOCI_CODE == SocieteCode;
                if (courante || (toutesSocietes && DroitSociete(societe.SOCI_CODE)))
                    autorisees.Add(societe.SOCI_CODE, societe.SOCI_LIBE);
            }
            return autorisees;
        }

        private bool DroitSociete(string codeSociete)
        {
            if (CurrentUser == null)
                return false;
            if (CurrentUser.StrDroitSocietes == "*")
                return true;
            int code;
            return CurrentUser.DroitSocietes != null
                && int.TryParse(codeSociete, NumberStyles.Integer, CultureInfo.InvariantCulture, out code)
                && CurrentUser.DroitSocietes.Contains(code);
        }

        private class SocieteCodeLibelle
        {
            public string SOCI_CODE { get; set; }
            public string SOCI_LIBE { get; set; }
        }

        //------------------------------------------------------------------ Talents
        private List<VMRechercheGlobaleItem> Talents(EFDbContext context, Dictionary<string, string> societes, List<string> mots, string identifiant)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            string inSocietes = ClauseIn("TALENT.SOCI_CODE", societes.Keys, "s", parametres);
            string texte = "ISNULL(TALENT.TALE_PSEU_PREN,'') + ' ' + ISNULL(TALENT.TALE_PSEU_NOM,'') + ' ' + ISNULL(TALENT.TALE_PREN,'') + ' ' + ISNULL(TALENT.TALE_NOM,'')";
            string condition = ConditionMotsOuId(texte, mots, "CAST(TALENT.TALE_ID AS varchar(20))", identifiant, parametres);
            parametres.Add(new SqlParameter("@SOCI_COURANTE", SocieteCode ?? string.Empty));

            StringBuilder sql = new StringBuilder();
            sql.AppendLine($" SELECT TOP {NB_MAX_PAR_TYPE} TALENT.TALE_ID, TALENT.TALE_PSEU_NOM, TALENT.TALE_PSEU_PREN, TALENT.TALE_NOM, TALENT.TALE_PREN, ");
            sql.AppendLine("        TALENT.STAT_TALE_CODE, TALENT.SOCI_CODE ");
            sql.AppendLine(" FROM TALENT ");
            sql.AppendLine($" WHERE {inSocietes} AND ({condition}) ");
            sql.AppendLine(" ORDER BY CASE WHEN TALENT.SOCI_CODE = @SOCI_COURANTE THEN 0 ELSE 1 END, ");
            sql.AppendLine($"          CASE WHEN TALENT.STAT_TALE_CODE IN ('{CST_Talents.STI_STATUT_TALENT_EFFECTIF}', '{CST_Talents.STI_STATUT_TALENT_EN_ATTENTE}') THEN 0 ELSE 1 END, ");
            sql.AppendLine("          TALENT.TALE_PSEU_NOM, TALENT.TALE_PSEU_PREN ");

            return context.Database.SqlQuery<VMRechercheGlobaleTalentSource>(sql.ToString(), parametres.ToArray()).ToList()
                .Select(t =>
                {
                    string pseudo = Joindre(" ", t.TALE_PSEU_PREN, t.TALE_PSEU_NOM);
                    string civil = Joindre(" ", t.TALE_PREN, t.TALE_NOM);
                    string statut = t.STAT_TALE_CODE != null && LIBELLES_STATUT_TALENT.ContainsKey(t.STAT_TALE_CODE)
                        ? LIBELLES_STATUT_TALENT[t.STAT_TALE_CODE] : t.STAT_TALE_CODE;
                    return Item(VMRechercheGlobaleItem.TYPE_TALENT, t.TALE_ID, string.IsNullOrEmpty(pseudo) ? civil : pseudo,
                        Joindre(" · ", "Talent " + Id(t.TALE_ID),
                            !string.IsNullOrEmpty(civil) && !string.Equals(civil, pseudo, StringComparison.OrdinalIgnoreCase) ? "état civil : " + civil : null),
                        statut, t.STAT_TALE_CODE != null && STATUTS_TALENT_INACTIFS.Contains(t.STAT_TALE_CODE),
                        t.SOCI_CODE, societes);
                }).ToList();
        }

        //------------------------------------------------------------------ Affaires
        private List<VMRechercheGlobaleItem> Affaires(EFDbContext context, Dictionary<string, string> societes, List<string> mots, string identifiant)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            string inSocietes = ClauseIn("AFFAIRE.SOCI_CODE", societes.Keys, "s", parametres);
            string texte = "ISNULL(AFFAIRE.AFFA_LIBE,'') + ' ' + ISNULL(TALENT.TALE_PSEU_PREN,'') + ' ' + ISNULL(TALENT.TALE_PSEU_NOM,'') + ' ' + ISNULL(OEUVRE.OEUV_TITR,'')";
            string condition = ConditionMotsOuId(texte, mots, "CAST(AFFAIRE.AFFA_ID AS varchar(20))", identifiant, parametres);
            parametres.Add(new SqlParameter("@SOCI_COURANTE", SocieteCode ?? string.Empty));

            StringBuilder sql = new StringBuilder();
            sql.AppendLine($" SELECT TOP {NB_MAX_PAR_TYPE} AFFAIRE.AFFA_ID, AFFAIRE.AFFA_LIBE, AFFAIRE.AFFA_TYPE_CLOT, AFFAIRE.SOCI_CODE, ");
            sql.AppendLine("        TALENT.TALE_PSEU_NOM, TALENT.TALE_PSEU_PREN, OEUVRE.OEUV_TITR ");
            sql.AppendLine(" FROM AFFAIRE ");
            sql.AppendLine(" LEFT JOIN TALENT ON TALENT.SOCI_CODE = AFFAIRE.SOCI_CODE AND TALENT.TALE_ID = AFFAIRE.TALE_ID ");
            sql.AppendLine(" LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID ");
            sql.AppendLine($" WHERE {inSocietes} AND ({condition}) ");
            sql.AppendLine(" ORDER BY CASE WHEN AFFAIRE.SOCI_CODE = @SOCI_COURANTE THEN 0 ELSE 1 END, ");
            sql.AppendLine("          CASE WHEN ISNULL(AFFAIRE.AFFA_TYPE_CLOT, '') = '' THEN 0 ELSE 1 END, AFFAIRE.AFFA_ID DESC ");

            return context.Database.SqlQuery<VMRechercheGlobaleAffaireSource>(sql.ToString(), parametres.ToArray()).ToList()
                .Select(a =>
                {
                    bool terminee = !string.IsNullOrWhiteSpace(a.AFFA_TYPE_CLOT);
                    VMRechercheGlobaleItem item = Item(VMRechercheGlobaleItem.TYPE_AFFAIRE, a.AFFA_ID,
                        string.IsNullOrWhiteSpace(a.AFFA_LIBE) ? "Affaire " + Id(a.AFFA_ID) : a.AFFA_LIBE,
                        Joindre(" · ", "Affaire " + Id(a.AFFA_ID), Joindre(" ", a.TALE_PSEU_PREN, a.TALE_PSEU_NOM), a.OEUV_TITR),
                        terminee ? "Terminée" : "En cours", terminee, a.SOCI_CODE, societes);
                    item.AFFA_ID = Id(a.AFFA_ID);
                    return item;
                }).ToList();
        }

        //------------------------------------------------------------------ Œuvres (communes à toutes les sociétés)
        private List<VMRechercheGlobaleItem> Oeuvres(EFDbContext context, List<string> mots, string identifiant)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            string texte = "ISNULL(OEUVRE.OEUV_TITR,'') + ' ' + ISNULL(OEUVRE.OEUV_REAL,'')";
            string condition = ConditionMotsOuId(texte, mots, "CAST(OEUVRE.OEUV_ID AS varchar(20))", identifiant, parametres);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine($" SELECT TOP {NB_MAX_PAR_TYPE} OEUVRE.OEUV_ID, OEUVRE.OEUV_TITR, OEUVRE.OEUV_ANNE, OEUVRE.CATE_OEUV_CODE, OEUVRE.OEUV_REAL, OEUVRE.OEUV_SUPP ");
            sql.AppendLine(" FROM OEUVRE ");
            sql.AppendLine($" WHERE {condition} ");
            sql.AppendLine(" ORDER BY CASE WHEN ISNULL(OEUVRE.OEUV_SUPP, 'N') = 'O' THEN 1 ELSE 0 END, OEUVRE.OEUV_TITR ");

            return context.Database.SqlQuery<VMRechercheGlobaleOeuvreSource>(sql.ToString(), parametres.ToArray()).ToList()
                .Select(o =>
                {
                    bool supprimee = o.OEUV_SUPP == CST_Common.STI_OUI;
                    VMRechercheGlobaleItem item = Item(VMRechercheGlobaleItem.TYPE_OEUVRE, o.OEUV_ID, o.OEUV_TITR,
                        Joindre(" · ", "Œuvre " + Id(o.OEUV_ID), o.OEUV_ANNE.HasValue ? Id(o.OEUV_ANNE.Value) : null,
                            o.OEUV_REAL, o.CATE_OEUV_CODE),
                        supprimee ? "Supprimée" : null, supprimee, null, null);
                    item.Ouvrable = true;
                    return item;
                }).ToList();
        }

        //------------------------------------------------------------------ Factures (commission et talent)
        private List<VMRechercheGlobaleItem> Factures(EFDbContext context, Dictionary<string, string> societes, string terme)
        {
            List<SqlParameter> parametres = new List<SqlParameter>();
            string inCommission = ClauseIn("FACTURE_COMMISSION.SOCI_CODE", societes.Keys, "s", parametres);
            string inRemuneration = ClauseIn("FACTURE_REMUNERATION.SOCI_CODE", societes.Keys, "r", parametres);
            parametres.Add(new SqlParameter("@NUME", "%" + EchapperLike(terme) + "%"));
            parametres.Add(new SqlParameter("@SOCI_COURANTE", SocieteCode ?? string.Empty));

            StringBuilder sql = new StringBuilder();
            sql.AppendLine($" SELECT TOP {NB_MAX_PAR_TYPE} * FROM ( ");
            sql.AppendLine("   SELECT 'COM' AS TypeFacture, FACTURE_COMMISSION.FACO_ID AS FACT_ID, FACTURE_COMMISSION.FACO_NUME AS FACT_NUME, ");
            sql.AppendLine("          FACTURE_COMMISSION.FACO_DATE AS FACT_DATE, FACTURE_COMMISSION.FACO_MONT_TTC AS FACT_MONT_TTC, ");
            sql.AppendLine("          FACTURE_COMMISSION.SOCI_CODE, AFFAIRE.AFFA_ID, AFFAIRE.AFFA_LIBE ");
            sql.AppendLine("   FROM FACTURE_COMMISSION ");
            sql.AppendLine("   LEFT JOIN ECHEANCE ON ECHEANCE.ECHE_ID = FACTURE_COMMISSION.ECHE_ID ");
            sql.AppendLine("   LEFT JOIN AFFAIRE ON AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE AND AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID ");
            sql.AppendLine($"   WHERE {inCommission} AND FACTURE_COMMISSION.FACO_NUME LIKE @NUME ");
            sql.AppendLine("   UNION ALL ");
            sql.AppendLine("   SELECT 'TAL', FACTURE_REMUNERATION.FARE_ID, FACTURE_REMUNERATION.FARE_NUME, ");
            sql.AppendLine("          FACTURE_REMUNERATION.FARE_DATE_EDIT, FACTURE_REMUNERATION.FARE_MONT_TTC, ");
            sql.AppendLine("          FACTURE_REMUNERATION.SOCI_CODE, AFFAIRE.AFFA_ID, AFFAIRE.AFFA_LIBE ");
            sql.AppendLine("   FROM FACTURE_REMUNERATION ");
            sql.AppendLine("   LEFT JOIN ECHEANCE ON ECHEANCE.ECHE_ID = FACTURE_REMUNERATION.ECHE_ID ");
            sql.AppendLine("   LEFT JOIN AFFAIRE ON AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE AND AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID ");
            sql.AppendLine($"   WHERE {inRemuneration} AND FACTURE_REMUNERATION.FARE_NUME LIKE @NUME ");
            sql.AppendLine(" ) F ");
            sql.AppendLine(" ORDER BY CASE WHEN F.SOCI_CODE = @SOCI_COURANTE THEN 0 ELSE 1 END, F.FACT_DATE DESC, F.FACT_NUME ");

            return context.Database.SqlQuery<VMRechercheGlobaleFactureSource>(sql.ToString(), parametres.ToArray()).ToList()
                .Select(f =>
                {
                    string type = f.TypeFacture == "COM" ? "commission" : "talent";
                    VMRechercheGlobaleItem item = Item(VMRechercheGlobaleItem.TYPE_FACTURE, f.FACT_ID,
                        $"Facture {type} n° {f.FACT_NUME}",
                        Joindre(" · ",
                            f.FACT_DATE.HasValue ? f.FACT_DATE.Value.ToString("dd/MM/yyyy") : null,
                            f.FACT_MONT_TTC.HasValue ? f.FACT_MONT_TTC.Value.ToString("N2", CultureInfo.GetCultureInfo("fr-FR")) + " € TTC" : null,
                            f.AFFA_ID.HasValue ? Joindre(" ", "Affaire " + Id(f.AFFA_ID.Value), f.AFFA_LIBE) : "sans affaire"),
                        null, false, f.SOCI_CODE, societes);
                    item.AFFA_ID = f.AFFA_ID.HasValue ? Id(f.AFFA_ID.Value) : null;
                    item.Ouvrable = item.Ouvrable && f.AFFA_ID.HasValue;
                    return item;
                }).ToList();
        }

        //------------------------------------------------------------------ Outils
        private VMRechercheGlobaleItem Item(string type, decimal id, string titre, string detail, string statut, bool inactif,
            string codeSociete, Dictionary<string, string> societes)
        {
            return new VMRechercheGlobaleItem
            {
                Type = type,
                Id = Id(id),
                Titre = titre,
                Detail = detail,
                Statut = statut,
                StatutInactif = inactif,
                SocieteCode = codeSociete,
                SocieteLibelle = codeSociete != null && societes != null && societes.ContainsKey(codeSociete) ? societes[codeSociete] : codeSociete,
                Ouvrable = codeSociete == SocieteCode
            };
        }

        private static string Id(decimal valeur)
        {
            return valeur.ToString("0", CultureInfo.InvariantCulture);
        }

        private static string Joindre(string separateur, params string[] parties)
        {
            return string.Join(separateur, parties.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()));
        }

        /// <summary>Tous les mots doivent être trouvés dans le texte, ou bien l'identifiant commence par le nombre saisi</summary>
        private static string ConditionMotsOuId(string texte, List<string> mots, string colonneId, string identifiant, List<SqlParameter> parametres)
        {
            List<string> conditions = new List<string>();
            for (int i = 0; i < mots.Count; i++)
            {
                string nom = "@m" + i;
                parametres.Add(new SqlParameter(nom, "%" + EchapperLike(mots[i]) + "%"));
                conditions.Add($"({texte}) COLLATE {COLLATION} LIKE {nom}");
            }
            string conditionMots = conditions.Count > 0 ? "(" + string.Join(" AND ", conditions) + ")" : "1=0";
            if (string.IsNullOrEmpty(identifiant))
                return conditionMots;
            parametres.Add(new SqlParameter("@ID_DEBUT", EchapperLike(identifiant) + "%"));
            return $"{conditionMots} OR {colonneId} LIKE @ID_DEBUT";
        }

        private static string ClauseIn(string colonne, IEnumerable<string> valeurs, string prefixe, List<SqlParameter> parametres)
        {
            List<string> noms = new List<string>();
            int i = 0;
            foreach (string valeur in valeurs)
            {
                string nom = "@" + prefixe + i++;
                parametres.Add(new SqlParameter(nom, valeur));
                noms.Add(nom);
            }
            return noms.Count == 0 ? "1=0" : $"{colonne} IN ({string.Join(", ", noms)})";
        }

        /// <summary>Les caractères spéciaux de LIKE saisis par l'utilisateur sont cherchés tels quels</summary>
        private static string EchapperLike(string valeur)
        {
            return (valeur ?? string.Empty).Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }
    }
}
