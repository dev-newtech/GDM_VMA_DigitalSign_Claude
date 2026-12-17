using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Ngdm.App.Business.Clauses
{
    /// <summary>
    /// Alertes « Bonus entrées » (cloche du bandeau GDM).
    /// Les alertes sont calculées à la volée, sans table dédiée : une alerte disparaît
    /// d'elle-même dès que le décompte correspondant est fait (montant déjà appelé)
    /// ou que le compteur est rattaché à la clause.
    /// Montant dû : un bonus à montant fixe est dû quand le cumul atteint SON seuil
    /// (CLAU_SEUi / CLAU_MONi) ; une valeur à l'entrée suit la règle du décompte
    /// (ServiceDecompte.CalculDetailLigne). Le déjà appelé vient de la clause
    /// (CLAU_DECO_REMU_APPE + CLAU_DECO_REMU_TALE).
    /// </summary>
    public class ServiceAlerteBonus : ServiceBase
    {
        /// <summary>Seuil (en %) à partir duquel un palier à montant fixe est signalé « bientôt atteint »</summary>
        public const decimal POURCENTAGE_BIENTOT_ATTEINT = 80m;

        public ServiceAlerteBonus(VMUserProfile currentUser) : base(currentUser)
        {
        }

        public VMAlerteBonusResultat Liste()
        {
            List<VMAlerteBonusSource> sources = LireClausesEntreesEnCours();
            List<VMAlerteBonus> alertes = new List<VMAlerteBonus>();

            foreach (VMAlerteBonusSource source in sources)
            {
                bool clauseAvecBareme = source.Seuils().Any(s => s != null)
                                        || source.Montants().Any(m => m.GetValueOrDefault() != 0)
                                        || source.Valeurs().Any(v => v.GetValueOrDefault() != 0);
                if (clauseAvecBareme == false)
                    continue;

                if (source.CPTR_ID == null)
                {
                    alertes.Add(NouvelleAlerte(source, VMAlerteBonus.TYPE_COMPTEUR_MANQUANT));
                    continue;
                }

                VMAlerteBonus palierFranchi = CalculPalierFranchi(source);
                if (palierFranchi != null)
                    alertes.Add(palierFranchi);

                VMAlerteBonus bientotAtteint = CalculBientotAtteint(source);
                if (bientotAtteint != null)
                    alertes.Add(bientotAtteint);
            }

            List<VMAlerteBonus> triees = alertes
                .OrderBy(a => OrdreType(a.TypeAlerte))
                .ThenByDescending(a => a.TypeAlerte == VMAlerteBonus.TYPE_BIENTOT_ATTEINT ? a.Pourcentage : a.Montant)
                .ThenBy(a => a.TalentNom)
                .ToList();

            return new VMAlerteBonusResultat
            {
                NbPaliersFranchis = triees.Count(a => a.TypeAlerte == VMAlerteBonus.TYPE_PALIER_FRANCHI),
                NbBientotAtteints = triees.Count(a => a.TypeAlerte == VMAlerteBonus.TYPE_BIENTOT_ATTEINT),
                NbCompteursManquants = triees.Count(a => a.TypeAlerte == VMAlerteBonus.TYPE_COMPTEUR_MANQUANT),
                NbATraiter = triees.Count(a => a.TypeAlerte != VMAlerteBonus.TYPE_BIENTOT_ATTEINT),
                DateCalcul = DateTime.Now,
                Alertes = triees
            };
        }

        private static int OrdreType(string typeAlerte)
        {
            switch (typeAlerte)
            {
                case VMAlerteBonus.TYPE_PALIER_FRANCHI: return 1;
                case VMAlerteBonus.TYPE_COMPTEUR_MANQUANT: return 2;
                default: return 3;
            }
        }

        private List<VMAlerteBonusSource> LireClausesEntreesEnCours()
        {
            StringBuilder strSQL = new StringBuilder();
            strSQL.AppendLine(" SELECT CLAUSE.CLAU_ID, CLAUSE.TYCT_CODE, CLAUSE.CLAU_DESI, CLAUSE.CPTR_ID, ");
            strSQL.AppendLine("        AFFAIRE.AFFA_ID, AFFAIRE.AFFA_LIBE, AFFAIRE.TALE_ID, TALENT.TALE_NOM, TALENT.TALE_PREN, ");
            strSQL.AppendLine("        AFFAIRE.OEUV_ID, OEUVRE.OEUV_TITR, COMPTEUR.CPTR_TITR, COMPTEUR.CPTR_CUMU_ENTR, COMPTEUR.CPTR_DATE_DERN_CMPT, ");
            strSQL.AppendLine("        CLAUSE.CLAU_DECO_REMU_APPE, CLAUSE.CLAU_DECO_REMU_TALE, ");
            strSQL.AppendLine("        CLAUSE.CLAU_SEU1, CLAUSE.CLAU_SEU2, CLAUSE.CLAU_SEU3, CLAUSE.CLAU_SEU4, ");
            strSQL.AppendLine("        CLAUSE.CLAU_SEU5, CLAUSE.CLAU_SEU6, CLAUSE.CLAU_SEU7, CLAUSE.CLAU_SEU8, ");
            strSQL.AppendLine("        CLAUSE.CLAU_MON1, CLAUSE.CLAU_MON2, CLAUSE.CLAU_MON3, CLAUSE.CLAU_MON4, ");
            strSQL.AppendLine("        CLAUSE.CLAU_MON5, CLAUSE.CLAU_MON6, CLAUSE.CLAU_MON7, CLAUSE.CLAU_MON8, ");
            strSQL.AppendLine("        CLAUSE.CLAU_VUN1, CLAUSE.CLAU_VUN2, CLAUSE.CLAU_VUN3, CLAUSE.CLAU_VUN4, ");
            strSQL.AppendLine("        CLAUSE.CLAU_VUN5, CLAUSE.CLAU_VUN6, CLAUSE.CLAU_VUN7, CLAUSE.CLAU_VUN8 ");
            strSQL.AppendLine(" FROM CLAUSE ");
            strSQL.AppendLine(" INNER JOIN AFFAIRE ON AFFAIRE.SOCI_CODE = CLAUSE.SOCI_CODE AND AFFAIRE.AFFA_ID = CLAUSE.AFFA_ID ");
            strSQL.AppendLine(" LEFT JOIN TALENT ON TALENT.SOCI_CODE = AFFAIRE.SOCI_CODE AND TALENT.TALE_ID = AFFAIRE.TALE_ID ");
            strSQL.AppendLine(" LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID ");
            strSQL.AppendLine(" LEFT JOIN COMPTEUR ON COMPTEUR.CPTR_ID = CLAUSE.CPTR_ID ");
            strSQL.AppendLine(" WHERE CLAUSE.SOCI_CODE = @SOCI_CODE ");
            strSQL.AppendLine("   AND CLAUSE.STCL_CODE = @STCL_CODE ");
            strSQL.AppendLine("   AND CLAUSE.TYCT_CODE = @TYCT_CODE ");
            // Talents à l'effectif ou en attente seulement (pas les talents partis, décédés ou à l'essai)
            strSQL.AppendLine("   AND TALENT.STAT_TALE_CODE IN (@STAT_TALE_EFF, @STAT_TALE_ATT) ");

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.SqlQuery<VMAlerteBonusSource>(strSQL.ToString(),
                    new SqlParameter("@SOCI_CODE", SocieteCode ?? string.Empty),
                    new SqlParameter("@STCL_CODE", BST_Clause.STI_CLAUSE_EN_COURS),
                    new SqlParameter("@TYCT_CODE", CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES),
                    new SqlParameter("@STAT_TALE_EFF", CST_Talents.STI_STATUT_TALENT_EFFECTIF),
                    new SqlParameter("@STAT_TALE_ATT", CST_Talents.STI_STATUT_TALENT_EN_ATTENTE)).ToList();
            }
        }

        private static VMAlerteBonus NouvelleAlerte(VMAlerteBonusSource source, string typeAlerte)
        {
            string nomTalent = $"{source.TALE_NOM} {source.TALE_PREN}".Trim();
            string titre = string.IsNullOrWhiteSpace(source.OEUV_TITR) ? source.CPTR_TITR : source.OEUV_TITR;
            return new VMAlerteBonus
            {
                TypeAlerte = typeAlerte,
                CLAU_ID = source.CLAU_ID,
                TYCT_CODE = source.TYCT_CODE,
                CLAU_DESI = source.CLAU_DESI,
                AFFA_ID = source.AFFA_ID,
                AFFA_LIBE = source.AFFA_LIBE,
                TALE_ID = source.TALE_ID,
                TalentNom = string.IsNullOrEmpty(nomTalent) ? source.AFFA_LIBE : nomTalent,
                OEUV_ID = source.OEUV_ID,
                OeuvreTitre = string.IsNullOrWhiteSpace(titre) ? source.AFFA_LIBE : titre,
                CPTR_ID = source.CPTR_ID,
                CumulEntrees = source.CPTR_CUMU_ENTR,
                DateDernierCompte = source.CPTR_DATE_DERN_CMPT
            };
        }

        /// <summary>
        /// Palier franchi : la rémunération due au cumul actuel du compteur dépasse
        /// ce qui a déjà été appelé par les décomptes de la clause.
        /// </summary>
        private static VMAlerteBonus CalculPalierFranchi(VMAlerteBonusSource source)
        {
            decimal? nbEntrees = source.CPTR_CUMU_ENTR;
            if (nbEntrees.GetValueOrDefault() <= 0)
                return null;

            decimal?[] seuils = source.Seuils();
            decimal?[] montants = source.Montants();
            decimal?[] valeurs = source.Valeurs();

            decimal remunerationTotale = 0;
            int dernierPalier = 0;
            decimal? seuilDernierPalier = null;
            for (int i = 0; i < 8; i++)
            {
                decimal? seuilPrecedent = i == 0 ? (decimal?)0 : seuils[i - 1];
                decimal ligne;
                decimal? seuilDeclencheur;
                if (montants[i].GetValueOrDefault() > 0)
                {
                    seuilDeclencheur = SeuilBonusFixe(seuils[i], seuilPrecedent);
                    bool atteint = seuilDeclencheur != null
                                   && (seuils[i] == -1 ? nbEntrees > seuilDeclencheur : nbEntrees >= seuilDeclencheur);
                    ligne = atteint ? montants[i].Value : 0;
                }
                else
                {
                    seuilDeclencheur = seuilPrecedent;
                    ligne = CalculDetailLigne(seuils[i], montants[i], valeurs[i], nbEntrees, seuilPrecedent);
                }

                if (ligne != 0)
                {
                    remunerationTotale += ligne;
                    dernierPalier = i + 1;
                    seuilDernierPalier = seuilDeclencheur;
                }
            }

            decimal dejaAppele = source.CLAU_DECO_REMU_APPE.GetValueOrDefault() + source.CLAU_DECO_REMU_TALE.GetValueOrDefault();
            decimal resteAAppeler = Math.Round(remunerationTotale - dejaAppele, 2);
            if (resteAAppeler < 0.01m || dernierPalier == 0)
                return null;

            VMAlerteBonus alerte = NouvelleAlerte(source, VMAlerteBonus.TYPE_PALIER_FRANCHI);
            alerte.Palier = dernierPalier;
            alerte.Seuil = seuilDernierPalier;
            alerte.Montant = resteAAppeler;
            return alerte;
        }

        /// <summary>
        /// Bientôt atteint : le prochain bonus à montant fixe non encore atteint a un seuil
        /// dont le cumul du compteur atteint déjà POURCENTAGE_BIENTOT_ATTEINT %.
        /// </summary>
        private static VMAlerteBonus CalculBientotAtteint(VMAlerteBonusSource source)
        {
            decimal nbEntrees = source.CPTR_CUMU_ENTR.GetValueOrDefault();
            decimal?[] seuils = source.Seuils();
            decimal?[] montants = source.Montants();

            for (int i = 0; i < 8; i++)
            {
                if (montants[i].GetValueOrDefault() <= 0)
                    continue;
                decimal? seuilPrecedent = i == 0 ? (decimal?)0 : seuils[i - 1];
                decimal? seuilDeclencheur = SeuilBonusFixe(seuils[i], seuilPrecedent);
                if (seuilDeclencheur == null || seuilDeclencheur <= 0)
                    continue;
                bool atteint = seuils[i] == -1 ? nbEntrees > seuilDeclencheur : nbEntrees >= seuilDeclencheur;
                if (atteint)
                    continue;

                // Premier bonus fixe non atteint
                decimal pourcentage = Math.Floor(nbEntrees * 100m / seuilDeclencheur.Value);
                if (pourcentage < POURCENTAGE_BIENTOT_ATTEINT)
                    return null;

                VMAlerteBonus alerte = NouvelleAlerte(source, VMAlerteBonus.TYPE_BIENTOT_ATTEINT);
                alerte.Palier = i + 1;
                alerte.Seuil = seuilDeclencheur;
                alerte.Montant = montants[i];
                alerte.Pourcentage = pourcentage;
                return alerte;
            }
            return null;
        }

        /// <summary>
        /// Seuil d'entrées qui déclenche un bonus à montant fixe :
        /// son propre seuil (ex. 45 000 € à 1 000 000 entrées), ou, pour une dernière
        /// tranche « -1 » (et plus), le seuil de la tranche précédente.
        /// </summary>
        private static decimal? SeuilBonusFixe(decimal? seuil, decimal? seuilPrecedent)
        {
            if (seuil == null)
                return null;
            if (seuil == -1)
                return seuilPrecedent;
            return seuil;
        }

        /// <summary>
        /// Même règle que ServiceDecompte.CalculDetailLigne (calcul du décompte).
        /// </summary>
        private static decimal CalculDetailLigne(decimal? seuil, decimal? montant, decimal? valeur, decimal? nbEntrees, decimal? seuilPrecedent)
        {
            if (seuil == null || nbEntrees == null || seuilPrecedent == null)
                return 0;
            if (nbEntrees <= seuilPrecedent)
                return 0;

            decimal diffSeuil;
            if (seuil == -1 || nbEntrees < seuil)
                diffSeuil = nbEntrees.Value - seuilPrecedent.Value;
            else
                diffSeuil = seuil.Value - seuilPrecedent.Value;

            if (montant == null || montant == 0)
                return Math.Round(diffSeuil * valeur.GetValueOrDefault() + 0.0001m, 2);

            return montant.Value;
        }
    }
}
