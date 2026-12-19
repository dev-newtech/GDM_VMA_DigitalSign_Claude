using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Ngdm.App.Business.Echeances
{
    /// <summary>
    /// Alertes « Échéances » (onglet de la cloche du bandeau GDM).
    /// Calculées à la volée, sans table dédiée : une échéance disparaît de la cloche
    /// dès qu'elle est facturée (commission et rémunération) ou annulée.
    /// Échéance retenue : la même règle que la facturation par lot
    /// (ServiceEcheance.ListeecheancesPourBacthFact) : non annulée, date et montant certains,
    /// commission ou rémunération pas encore facturée ; talent à l'effectif ou en attente.
    /// </summary>
    public class ServiceAlerteEcheance : ServiceBase
    {
        /// <summary>Nombre de jours à venir couverts (le panneau laisse l'utilisateur choisir 7, 15 ou 30)</summary>
        public const int JOURS_A_VENIR = 30;
        /// <summary>Au-delà de ce retard, l'échéance n'est plus signalée (évite l'historique ancien)</summary>
        public const int JOURS_RETARD_MAX = 90;
        /// <summary>Nombre maximal d'alertes renvoyées</summary>
        public const int NB_MAX = 500;

        public ServiceAlerteEcheance(VMUserProfile currentUser) : base(currentUser)
        {
        }

        public VMAlerteEcheanceResultat Liste()
        {
            DateTime aujourdhui = DateTime.Today;
            List<VMAlerteEcheance> alertes = LireEcheancesAFacturer(aujourdhui)
                .Select(s => NouvelleAlerte(s, aujourdhui))
                .OrderBy(a => a.JoursRestants)
                .ThenBy(a => a.TalentNom)
                .ThenBy(a => a.ECHE_RANG)
                .ToList();

            return new VMAlerteEcheanceResultat
            {
                NbEnRetard = alertes.Count(a => a.Groupe == VMAlerteEcheance.GROUPE_EN_RETARD),
                NbAujourdhui = alertes.Count(a => a.Groupe == VMAlerteEcheance.GROUPE_AUJOURDHUI),
                NbSemaine = alertes.Count(a => a.Groupe == VMAlerteEcheance.GROUPE_SEMAINE),
                NbBientot = alertes.Count(a => a.Groupe == VMAlerteEcheance.GROUPE_BIENTOT),
                JoursAVenir = JOURS_A_VENIR,
                JoursRetardMax = JOURS_RETARD_MAX,
                DateCalcul = DateTime.Now,
                Alertes = alertes
            };
        }

        private List<VMAlerteEcheanceSource> LireEcheancesAFacturer(DateTime aujourdhui)
        {
            StringBuilder strSQL = new StringBuilder();
            strSQL.AppendLine($" SELECT TOP {NB_MAX} ECHEANCE.ECHE_ID, ECHEANCE.ECHE_RANG, ECHEANCE.ECHE_LIBE, ECHEANCE.ECHE_DATE, ECHEANCE.ECHE_MONT, ");
            strSQL.AppendLine("        ECHEANCE.ECHE_FACO_STAT, ECHEANCE.ECHE_FARE_STAT, ");
            strSQL.AppendLine("        AFFAIRE.AFFA_ID, AFFAIRE.AFFA_LIBE, TALENT.TALE_ID, TALENT.TALE_NOM, TALENT.TALE_PREN, ");
            strSQL.AppendLine("        OEUVRE.OEUV_ID, OEUVRE.OEUV_TITR ");
            strSQL.AppendLine(" FROM ECHEANCE ");
            strSQL.AppendLine(" INNER JOIN AFFAIRE ON AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE AND AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID ");
            strSQL.AppendLine(" INNER JOIN TALENT ON TALENT.SOCI_CODE = AFFAIRE.SOCI_CODE ");
            strSQL.AppendLine("        AND TALENT.TALE_ID = ISNULL(ECHEANCE.TALE_ID, AFFAIRE.TALE_ID) ");
            strSQL.AppendLine(" LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = ISNULL(ECHEANCE.OEUV_ID, AFFAIRE.OEUV_ID) ");
            strSQL.AppendLine(" WHERE ECHEANCE.SOCI_CODE = @SOCI_CODE ");
            strSQL.AppendLine("   AND ECHEANCE.ECHE_ANNU = @NON ");
            strSQL.AppendLine("   AND ECHEANCE.ECHE_DATE >= @DATE_MIN AND ECHEANCE.ECHE_DATE < @DATE_MAX ");
            strSQL.AppendLine("   AND ECHEANCE.ECHE_DATE_STAT = @CERTAIN AND ECHEANCE.ECHE_MONT_STAT = @CERTAIN ");
            // Commission ou rémunération restant à facturer (même règle que la facturation par lot)
            strSQL.AppendLine("   AND ( ECHEANCE.ECHE_FACO_STAT IS NULL OR ECHEANCE.ECHE_FACO_STAT IN (@AVO, @DFA, @DAV) ");
            strSQL.AppendLine("      OR ECHEANCE.ECHE_FARE_STAT IS NULL OR ECHEANCE.ECHE_FARE_STAT IN (@AVO, @DFA, @DAE, @DAV, @DAA, @AAE) ) ");
            // Talents à l'effectif ou en attente seulement (comme les alertes bonus)
            strSQL.AppendLine("   AND TALENT.STAT_TALE_CODE IN (@STAT_TALE_EFF, @STAT_TALE_ATT) ");
            strSQL.AppendLine(" ORDER BY ECHEANCE.ECHE_DATE, ECHEANCE.ECHE_ID ");

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.SqlQuery<VMAlerteEcheanceSource>(strSQL.ToString(),
                    new SqlParameter("@SOCI_CODE", SocieteCode ?? string.Empty),
                    new SqlParameter("@NON", CST_Common.STI_NON),
                    new SqlParameter("@DATE_MIN", aujourdhui.AddDays(-JOURS_RETARD_MAX)),
                    new SqlParameter("@DATE_MAX", aujourdhui.AddDays(JOURS_A_VENIR + 1)),
                    new SqlParameter("@CERTAIN", CST_Factures.STI_CERTAIN),
                    new SqlParameter("@AVO", CST_Factures.STI_AVOIR),
                    new SqlParameter("@DFA", CST_Factures.STI_DEMANDE_FACTURE),
                    new SqlParameter("@DAV", CST_Factures.STI_DEMANDE_AVOIR),
                    new SqlParameter("@DAE", CST_Factures.STI_DEMANDE_APPEL_ECHEANCE),
                    new SqlParameter("@DAA", CST_Factures.STI_DEMANDE_ANNULATION_APPEL_ECHEANCE),
                    new SqlParameter("@AAE", CST_Factures.STI_ANNULATION_APPEL_ECHEANCE),
                    new SqlParameter("@STAT_TALE_EFF", CST_Talents.STI_STATUT_TALENT_EFFECTIF),
                    new SqlParameter("@STAT_TALE_ATT", CST_Talents.STI_STATUT_TALENT_EN_ATTENTE)).ToList();
            }
        }

        private static readonly string[] STAT_COMMISSION_A_FACTURER =
        {
            CST_Factures.STI_AVOIR, CST_Factures.STI_DEMANDE_FACTURE, CST_Factures.STI_DEMANDE_AVOIR
        };

        private static readonly string[] STAT_REMUNERATION_A_FACTURER =
        {
            CST_Factures.STI_AVOIR, CST_Factures.STI_DEMANDE_FACTURE, CST_Factures.STI_DEMANDE_APPEL_ECHEANCE,
            CST_Factures.STI_DEMANDE_AVOIR, CST_Factures.STI_DEMANDE_ANNULATION_APPEL_ECHEANCE,
            CST_Factures.STI_ANNULATION_APPEL_ECHEANCE
        };

        private static VMAlerteEcheance NouvelleAlerte(VMAlerteEcheanceSource source, DateTime aujourdhui)
        {
            int jours = source.ECHE_DATE.HasValue ? (int)(source.ECHE_DATE.Value.Date - aujourdhui).TotalDays : 0;
            string nomTalent = $"{source.TALE_NOM} {source.TALE_PREN}".Trim();
            return new VMAlerteEcheance
            {
                Groupe = GroupeSelonJours(jours),
                ECHE_ID = source.ECHE_ID,
                ECHE_RANG = source.ECHE_RANG,
                ECHE_LIBE = source.ECHE_LIBE,
                ECHE_DATE = source.ECHE_DATE,
                ECHE_MONT = source.ECHE_MONT,
                AFFA_ID = source.AFFA_ID,
                AFFA_LIBE = source.AFFA_LIBE,
                TALE_ID = source.TALE_ID,
                TalentNom = string.IsNullOrEmpty(nomTalent) ? source.AFFA_LIBE : nomTalent,
                OEUV_ID = source.OEUV_ID,
                OeuvreTitre = string.IsNullOrWhiteSpace(source.OEUV_TITR) ? source.AFFA_LIBE : source.OEUV_TITR,
                JoursRestants = jours,
                CommissionAFacturer = string.IsNullOrEmpty(source.ECHE_FACO_STAT) || STAT_COMMISSION_A_FACTURER.Contains(source.ECHE_FACO_STAT),
                RemunerationAFacturer = string.IsNullOrEmpty(source.ECHE_FARE_STAT) || STAT_REMUNERATION_A_FACTURER.Contains(source.ECHE_FARE_STAT)
            };
        }

        private static string GroupeSelonJours(int jours)
        {
            if (jours < 0)
                return VMAlerteEcheance.GROUPE_EN_RETARD;
            if (jours == 0)
                return VMAlerteEcheance.GROUPE_AUJOURDHUI;
            if (jours <= 7)
                return VMAlerteEcheance.GROUPE_SEMAINE;
            return VMAlerteEcheance.GROUPE_BIENTOT;
        }
    }
}
