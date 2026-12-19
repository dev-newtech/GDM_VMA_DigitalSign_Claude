using System.Collections.Generic;

namespace Ngdm.App.ViewModels
{
    /// <summary>Un point de la liste de vérifications affichée avant l'édition d'une facture.</summary>
    public class VMControleFacture
    {
        public const string NIVEAU_OK = "ok";
        public const string NIVEAU_ALERTE = "alerte";
        public const string NIVEAU_BLOQUANT = "bloquant";

        public string Code { get; set; }
        public string Libelle { get; set; }
        public string Niveau { get; set; }
        public string Detail { get; set; }
        /// <summary>Fiche à ouvrir pour corriger : TAL (talent) ou CON (contractant)</summary>
        public string LienType { get; set; }
        public string LienId { get; set; }
        public string LienLibelle { get; set; }
    }

    public class VMControleFactureResultat
    {
        public bool Trouvee { get; set; }
        public int NbBloquants { get; set; }
        public int NbAlertes { get; set; }
        public List<VMControleFacture> Controles { get; set; } = new List<VMControleFacture>();
    }

    /// <summary>Données lues en base pour les contrôles (facture talent ou commission).</summary>
    public class VMControleFactureSource
    {
        public decimal? MONTANT_TTC { get; set; }
        public decimal? MONTANT_HT { get; set; }
        public decimal? TAUX_TVA { get; set; }
        public string TVA_CODE { get; set; }
        public decimal? TALE_ID { get; set; }
        public string TALE_NOM { get; set; }
        public string TALE_PREN { get; set; }
        public string TALE_TVA { get; set; }
        public string TALE_BANC_IBAN { get; set; }
        public string TALE_BANC_RIB { get; set; }
        public decimal? PAYEUR_ID { get; set; }
        public string PAYEUR_NOM { get; set; }
        public string PAYEUR_PREN { get; set; }
        public int NB_ADRESSES { get; set; }
    }
}
