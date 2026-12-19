using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Ngdm.App.Business.Comptabilite
{
    /// <summary>
    /// Vérifications affichées avant l'édition (1re impression / numérotation) d'une facture :
    /// montant non nul, adresse du payeur, RIB du talent, cohérence de la TVA.
    /// Ce sont des avertissements : l'utilisateur garde la main pour éditer.
    /// </summary>
    public class ServiceControleFacture : ServiceBase
    {
        public ServiceControleFacture(VMUserProfile currentUser) : base(currentUser)
        {
        }

        // Adresse exploitable du payeur : au moins une ligne d'adresse et une ville
        private const string SQL_NB_ADRESSES =
            " (SELECT COUNT(*) FROM ADRESSE A WHERE A.CONT_ID = P.CONT_ID " +
            "   AND LTRIM(RTRIM(ISNULL(A.ADRE_ADR1, ''))) <> '' AND LTRIM(RTRIM(ISNULL(A.ADRE_VILL, ''))) <> '') AS NB_ADRESSES ";

        public VMControleFactureResultat ControlerFactureTalent(decimal idFacture)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT F.FARE_MONT_TTC AS MONTANT_TTC, F.FARE_MONT_BRUT_HT AS MONTANT_HT, F.FARE_TVA_TAUX AS TAUX_TVA, ");
            sql.AppendLine("        CAST(NULL AS varchar(10)) AS TVA_CODE, ");
            sql.AppendLine("        T.TALE_ID, T.TALE_NOM, T.TALE_PREN, T.TALE_TVA, T.TALE_BANC_IBAN, T.TALE_BANC_RIB, ");
            sql.AppendLine("        P.CONT_ID AS PAYEUR_ID, P.CONT_NOM AS PAYEUR_NOM, P.CONT_PREN AS PAYEUR_PREN, ");
            sql.AppendLine(SQL_NB_ADRESSES);
            sql.AppendLine(" FROM FACTURE_REMUNERATION F ");
            sql.AppendLine(" INNER JOIN ECHEANCE E ON E.ECHE_ID = F.ECHE_ID ");
            sql.AppendLine(" LEFT JOIN AFFAIRE AF ON AF.SOCI_CODE = E.SOCI_CODE AND AF.AFFA_ID = E.AFFA_ID ");
            sql.AppendLine(" LEFT JOIN TALENT T ON T.SOCI_CODE = E.SOCI_CODE AND T.TALE_ID = ISNULL(E.TALE_ID, AF.TALE_ID) ");
            sql.AppendLine(" LEFT JOIN CONTRACTANT P ON P.CONT_ID = ISNULL(F.FARE_TIER_PAYR, E.CONT_ID) ");
            sql.AppendLine(" WHERE F.FARE_ID = @ID AND F.SOCI_CODE = @SOCI_CODE ");
            return Controler(Lire(sql.ToString(), idFacture), true);
        }

        public VMControleFactureResultat ControlerFactureCommission(decimal idFacture)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT F.FACO_MONT_TTC AS MONTANT_TTC, F.FACO_MONT_HT AS MONTANT_HT, F.FACO_TVA_TAUX AS TAUX_TVA, ");
            sql.AppendLine("        CAST(F.TVA_CODE AS varchar(10)) AS TVA_CODE, ");
            sql.AppendLine("        CAST(NULL AS decimal(18,0)) AS TALE_ID, CAST(NULL AS varchar(1)) AS TALE_NOM, CAST(NULL AS varchar(1)) AS TALE_PREN, ");
            sql.AppendLine("        CAST(NULL AS varchar(1)) AS TALE_TVA, CAST(NULL AS varchar(1)) AS TALE_BANC_IBAN, CAST(NULL AS varchar(1)) AS TALE_BANC_RIB, ");
            sql.AppendLine("        P.CONT_ID AS PAYEUR_ID, P.CONT_NOM AS PAYEUR_NOM, P.CONT_PREN AS PAYEUR_PREN, ");
            sql.AppendLine(SQL_NB_ADRESSES);
            sql.AppendLine(" FROM FACTURE_COMMISSION F ");
            sql.AppendLine(" INNER JOIN ECHEANCE E ON E.ECHE_ID = F.ECHE_ID ");
            sql.AppendLine(" LEFT JOIN CONTRACTANT P ON P.CONT_ID = ISNULL(F.FACO_TIER_PAYR, E.CONT_ID) ");
            sql.AppendLine(" WHERE F.FACO_ID = @ID AND F.SOCI_CODE = @SOCI_CODE ");
            return Controler(Lire(sql.ToString(), idFacture), false);
        }

        private VMControleFactureSource Lire(string sql, decimal idFacture)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.SqlQuery<VMControleFactureSource>(sql,
                    new SqlParameter("@ID", idFacture),
                    new SqlParameter("@SOCI_CODE", SocieteCode ?? string.Empty)).FirstOrDefault();
            }
        }

        private static string Nom(string prenom, string nom)
        {
            return ((prenom ?? "").Trim() + " " + (nom ?? "").Trim()).Trim();
        }

        private VMControleFactureResultat Controler(VMControleFactureSource s, bool factureTalent)
        {
            VMControleFactureResultat resultat = new VMControleFactureResultat { Trouvee = s != null };
            if (s == null)
            {
                return resultat;
            }

            // 1. Montant
            bool montantNul = (s.MONTANT_TTC ?? 0) == 0 && (s.MONTANT_HT ?? 0) == 0;
            resultat.Controles.Add(new VMControleFacture
            {
                Code = "MONTANT",
                Libelle = "Montant de la facture",
                Niveau = montantNul ? VMControleFacture.NIVEAU_BLOQUANT : VMControleFacture.NIVEAU_OK,
                Detail = montantNul ? "Le montant est à 0 : vérifiez le montant de l'échéance." : null
            });

            // 2. Adresse du payeur (contractant ou tiers payeur)
            string payeur = Nom(s.PAYEUR_PREN, s.PAYEUR_NOM);
            if (s.PAYEUR_ID == null)
            {
                resultat.Controles.Add(new VMControleFacture
                {
                    Code = "PAYEUR",
                    Libelle = "Contractant payeur",
                    Niveau = VMControleFacture.NIVEAU_BLOQUANT,
                    Detail = "Aucun contractant (ni tiers payeur) n'est rattaché à l'échéance."
                });
            }
            else
            {
                bool sansAdresse = s.NB_ADRESSES == 0;
                resultat.Controles.Add(new VMControleFacture
                {
                    Code = "ADRESSE",
                    Libelle = "Adresse du payeur" + (payeur != "" ? " (" + payeur + ")" : ""),
                    Niveau = sansAdresse ? VMControleFacture.NIVEAU_ALERTE : VMControleFacture.NIVEAU_OK,
                    Detail = sansAdresse ? "Aucune adresse complète (adresse et ville) : la facture partira sans adresse." : null,
                    LienType = sansAdresse ? "CON" : null,
                    LienId = sansAdresse ? s.PAYEUR_ID.Value.ToString("0") : null,
                    LienLibelle = sansAdresse ? "Ouvrir le contractant" : null
                });
            }

            if (factureTalent)
            {
                string talent = Nom(s.TALE_PREN, s.TALE_NOM);
                string idTalent = s.TALE_ID?.ToString("0");

                // 3. RIB du talent
                bool sansRib = string.IsNullOrWhiteSpace(s.TALE_BANC_IBAN) && string.IsNullOrWhiteSpace(s.TALE_BANC_RIB);
                resultat.Controles.Add(new VMControleFacture
                {
                    Code = "RIB",
                    Libelle = "RIB du talent" + (talent != "" ? " (" + talent + ")" : ""),
                    Niveau = sansRib ? VMControleFacture.NIVEAU_ALERTE : VMControleFacture.NIVEAU_OK,
                    Detail = sansRib ? "Ni IBAN ni RIB renseigné : le règlement du talent ne pourra pas être fait." : null,
                    LienType = sansRib && idTalent != null ? "TAL" : null,
                    LienId = sansRib ? idTalent : null,
                    LienLibelle = sansRib ? "Ouvrir la fiche talent" : null
                });

                // 4. TVA : option du talent cohérente avec le taux de la facture
                bool optionTva = s.TALE_TVA.IsTrue();
                bool avecTva = (s.TAUX_TVA ?? 0) != 0;
                string detailTva = null;
                if (optionTva && !avecTva)
                {
                    detailTva = "Le talent a opté pour la TVA mais la facture est sans TVA.";
                }
                else if (!optionTva && avecTva)
                {
                    detailTva = "La facture porte de la TVA alors que le talent n'a pas opté pour la TVA.";
                }
                resultat.Controles.Add(new VMControleFacture
                {
                    Code = "TVA",
                    Libelle = "Statut TVA du talent",
                    Niveau = detailTva != null ? VMControleFacture.NIVEAU_ALERTE : VMControleFacture.NIVEAU_OK,
                    Detail = detailTva,
                    LienType = detailTva != null && idTalent != null ? "TAL" : null,
                    LienId = detailTva != null ? idTalent : null,
                    LienLibelle = detailTva != null ? "Ouvrir la fiche talent" : null
                });
            }
            else
            {
                // 4. TVA de la facture de commission
                bool sansTva = string.IsNullOrWhiteSpace(s.TVA_CODE);
                resultat.Controles.Add(new VMControleFacture
                {
                    Code = "TVA",
                    Libelle = "Code TVA de la facture",
                    Niveau = sansTva ? VMControleFacture.NIVEAU_ALERTE : VMControleFacture.NIVEAU_OK,
                    Detail = sansTva ? "Aucun code TVA : choisissez la TVA dans la facture avant de l'éditer." : null
                });
            }

            resultat.NbBloquants = resultat.Controles.Count(c => c.Niveau == VMControleFacture.NIVEAU_BLOQUANT);
            resultat.NbAlertes = resultat.Controles.Count(c => c.Niveau == VMControleFacture.NIVEAU_ALERTE);
            return resultat;
        }
    }
}
