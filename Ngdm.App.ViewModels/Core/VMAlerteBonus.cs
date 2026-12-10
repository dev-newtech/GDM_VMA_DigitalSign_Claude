using System;
using System.Collections.Generic;

namespace Ngdm.App.ViewModels.Core
{
    /// <summary>
    /// Alerte « Bonus entrées » affichée dans la cloche du bandeau GDM.
    /// Calculée à la volée à partir des clauses % de type Entrées en cours :
    ///  - PAL : palier franchi, un montant reste à appeler (décompte / échéance à faire) ;
    ///  - PRO : le prochain palier à montant fixe est bientôt atteint ;
    ///  - CPT : la clause n'a pas de compteur rattaché, le bonus ne peut pas être calculé.
    /// </summary>
    public class VMAlerteBonus
    {
        public const string TYPE_PALIER_FRANCHI = "PAL";
        public const string TYPE_BIENTOT_ATTEINT = "PRO";
        public const string TYPE_COMPTEUR_MANQUANT = "CPT";

        public string TypeAlerte { get; set; }
        public decimal CLAU_ID { get; set; }
        public string TYCT_CODE { get; set; }
        public string CLAU_DESI { get; set; }
        public decimal? AFFA_ID { get; set; }
        public string AFFA_LIBE { get; set; }
        public decimal? TALE_ID { get; set; }
        public string TalentNom { get; set; }
        public decimal? OEUV_ID { get; set; }
        public string OeuvreTitre { get; set; }
        public decimal? CPTR_ID { get; set; }
        public decimal? CumulEntrees { get; set; }
        public DateTime? DateDernierCompte { get; set; }
        /// <summary>N° de la tranche atteinte (palier franchi) ou visée (bientôt atteint)</summary>
        public int? Palier { get; set; }
        /// <summary>Seuil d'entrées qui déclenche la tranche</summary>
        public decimal? Seuil { get; set; }
        /// <summary>Palier franchi : montant restant à appeler ; bientôt atteint : montant fixe de la tranche visée</summary>
        public decimal? Montant { get; set; }
        /// <summary>Bientôt atteint : pourcentage du seuil déjà atteint</summary>
        public decimal? Pourcentage { get; set; }
    }

    /// <summary>
    /// Ligne brute lue en base pour le calcul des alertes (une clause % Entrées en cours).
    /// </summary>
    public class VMAlerteBonusSource
    {
        public decimal CLAU_ID { get; set; }
        public string TYCT_CODE { get; set; }
        public string CLAU_DESI { get; set; }
        public decimal? CPTR_ID { get; set; }
        public decimal? AFFA_ID { get; set; }
        public string AFFA_LIBE { get; set; }
        public decimal? TALE_ID { get; set; }
        public string TALE_NOM { get; set; }
        public string TALE_PREN { get; set; }
        public decimal? OEUV_ID { get; set; }
        public string OEUV_TITR { get; set; }
        public string CPTR_TITR { get; set; }
        public decimal? CPTR_CUMU_ENTR { get; set; }
        public DateTime? CPTR_DATE_DERN_CMPT { get; set; }
        public decimal? CLAU_DECO_REMU_APPE { get; set; }
        public decimal? CLAU_DECO_REMU_TALE { get; set; }
        public decimal? CLAU_SEU1 { get; set; }
        public decimal? CLAU_SEU2 { get; set; }
        public decimal? CLAU_SEU3 { get; set; }
        public decimal? CLAU_SEU4 { get; set; }
        public decimal? CLAU_SEU5 { get; set; }
        public decimal? CLAU_SEU6 { get; set; }
        public decimal? CLAU_SEU7 { get; set; }
        public decimal? CLAU_SEU8 { get; set; }
        public decimal? CLAU_MON1 { get; set; }
        public decimal? CLAU_MON2 { get; set; }
        public decimal? CLAU_MON3 { get; set; }
        public decimal? CLAU_MON4 { get; set; }
        public decimal? CLAU_MON5 { get; set; }
        public decimal? CLAU_MON6 { get; set; }
        public decimal? CLAU_MON7 { get; set; }
        public decimal? CLAU_MON8 { get; set; }
        public decimal? CLAU_VUN1 { get; set; }
        public decimal? CLAU_VUN2 { get; set; }
        public decimal? CLAU_VUN3 { get; set; }
        public decimal? CLAU_VUN4 { get; set; }
        public decimal? CLAU_VUN5 { get; set; }
        public decimal? CLAU_VUN6 { get; set; }
        public decimal? CLAU_VUN7 { get; set; }
        public decimal? CLAU_VUN8 { get; set; }

        public decimal?[] Seuils()
        {
            return new decimal?[] { CLAU_SEU1, CLAU_SEU2, CLAU_SEU3, CLAU_SEU4, CLAU_SEU5, CLAU_SEU6, CLAU_SEU7, CLAU_SEU8 };
        }
        public decimal?[] Montants()
        {
            return new decimal?[] { CLAU_MON1, CLAU_MON2, CLAU_MON3, CLAU_MON4, CLAU_MON5, CLAU_MON6, CLAU_MON7, CLAU_MON8 };
        }
        public decimal?[] Valeurs()
        {
            return new decimal?[] { CLAU_VUN1, CLAU_VUN2, CLAU_VUN3, CLAU_VUN4, CLAU_VUN5, CLAU_VUN6, CLAU_VUN7, CLAU_VUN8 };
        }
    }

    /// <summary>
    /// Réponse JSON de la cloche : le nombre d'alertes à traiter et la liste.
    /// </summary>
    public class VMAlerteBonusResultat
    {
        public int NbATraiter { get; set; }
        public int NbPaliersFranchis { get; set; }
        public int NbBientotAtteints { get; set; }
        public int NbCompteursManquants { get; set; }
        public DateTime DateCalcul { get; set; }
        public List<VMAlerteBonus> Alertes { get; set; }
    }
}
