using System;
using System.Collections.Generic;

namespace Ngdm.App.ViewModels.Core
{
    /// <summary>
    /// Alerte « Échéance » affichée dans la cloche du bandeau GDM.
    /// Échéance certaine, non annulée, pas encore facturée (commission ou rémunération),
    /// dont la date est dépassée (en retard) ou arrive dans les prochains jours.
    ///  - RET : en retard (date dépassée) ;
    ///  - AUJ : aujourd'hui ;
    ///  - SEM : dans les 7 prochains jours ;
    ///  - BIE : plus tard (jusqu'à ServiceAlerteEcheance.JOURS_A_VENIR jours).
    /// </summary>
    public class VMAlerteEcheance
    {
        public const string GROUPE_EN_RETARD = "RET";
        public const string GROUPE_AUJOURDHUI = "AUJ";
        public const string GROUPE_SEMAINE = "SEM";
        public const string GROUPE_BIENTOT = "BIE";

        public string Groupe { get; set; }
        public decimal ECHE_ID { get; set; }
        public decimal? ECHE_RANG { get; set; }
        public string ECHE_LIBE { get; set; }
        public DateTime? ECHE_DATE { get; set; }
        public decimal? ECHE_MONT { get; set; }
        public decimal AFFA_ID { get; set; }
        public string AFFA_LIBE { get; set; }
        public decimal? TALE_ID { get; set; }
        public string TalentNom { get; set; }
        public decimal? OEUV_ID { get; set; }
        public string OeuvreTitre { get; set; }
        /// <summary>Nombre de jours avant l'échéance (négatif : jours de retard)</summary>
        public int JoursRestants { get; set; }
        /// <summary>La facture de commission reste à faire</summary>
        public bool CommissionAFacturer { get; set; }
        /// <summary>La facture / l'appel d'échéance de rémunération reste à faire</summary>
        public bool RemunerationAFacturer { get; set; }
    }

    /// <summary>
    /// Ligne brute lue en base pour le calcul des alertes échéances.
    /// </summary>
    public class VMAlerteEcheanceSource
    {
        public decimal ECHE_ID { get; set; }
        public decimal? ECHE_RANG { get; set; }
        public string ECHE_LIBE { get; set; }
        public DateTime? ECHE_DATE { get; set; }
        public decimal? ECHE_MONT { get; set; }
        public string ECHE_FACO_STAT { get; set; }
        public string ECHE_FARE_STAT { get; set; }
        public decimal AFFA_ID { get; set; }
        public string AFFA_LIBE { get; set; }
        public decimal? TALE_ID { get; set; }
        public string TALE_NOM { get; set; }
        public string TALE_PREN { get; set; }
        public decimal? OEUV_ID { get; set; }
        public string OEUV_TITR { get; set; }
    }

    /// <summary>
    /// Réponse JSON de l'onglet Échéances de la cloche.
    /// </summary>
    public class VMAlerteEcheanceResultat
    {
        public int NbEnRetard { get; set; }
        public int NbAujourdhui { get; set; }
        public int NbSemaine { get; set; }
        public int NbBientot { get; set; }
        /// <summary>Nombre de jours couverts par la requête (le panneau peut en afficher moins)</summary>
        public int JoursAVenir { get; set; }
        /// <summary>Nombre de jours de retard au-delà desquels une échéance n'est plus signalée</summary>
        public int JoursRetardMax { get; set; }
        public DateTime DateCalcul { get; set; }
        public List<VMAlerteEcheance> Alertes { get; set; }
    }
}
