using System;
using System.Collections.Generic;

namespace Ngdm.App.ViewModels.Core
{
    /// <summary>
    /// Résultat de la recherche globale du bandeau (Ctrl+K) : talents, affaires, œuvres et factures
    /// de toutes les sociétés autorisées de l'utilisateur, quel que soit leur statut.
    /// </summary>
    public class VMRechercheGlobaleResultat
    {
        public string Terme { get; set; }
        /// <summary>Société de connexion : seuls ses talents, affaires et factures peuvent être ouverts</summary>
        public string SocieteCourante { get; set; }
        /// <summary>Les factures ne sont cherchées qu'avec le droit de consultation comptable (ou hyperviseur)</summary>
        public bool FacturesAutorisees { get; set; }
        public List<VMRechercheGlobaleItem> Talents { get; set; } = new List<VMRechercheGlobaleItem>();
        public List<VMRechercheGlobaleItem> Affaires { get; set; } = new List<VMRechercheGlobaleItem>();
        public List<VMRechercheGlobaleItem> Oeuvres { get; set; } = new List<VMRechercheGlobaleItem>();
        public List<VMRechercheGlobaleItem> Factures { get; set; } = new List<VMRechercheGlobaleItem>();
    }

    /// <summary>
    /// Une ligne de résultat. Type : TAL (talent), AFF (affaire), OEU (œuvre), FAC (facture).
    /// Pour une facture, l'écran ouvert est celui de son affaire (AFFA_ID).
    /// </summary>
    public class VMRechercheGlobaleItem
    {
        public const string TYPE_TALENT = "TAL";
        public const string TYPE_AFFAIRE = "AFF";
        public const string TYPE_OEUVRE = "OEU";
        public const string TYPE_FACTURE = "FAC";

        public string Type { get; set; }
        public string Id { get; set; }
        public string Titre { get; set; }
        public string Detail { get; set; }
        public string Statut { get; set; }
        /// <summary>Le statut signale un élément inactif (terminé, parti, supprimé...)</summary>
        public bool StatutInactif { get; set; }
        public string SocieteCode { get; set; }
        public string SocieteLibelle { get; set; }
        /// <summary>Faux si l'élément appartient à une autre société que celle de connexion</summary>
        public bool Ouvrable { get; set; }
        public string AFFA_ID { get; set; }
    }

    /// <summary>Lignes brutes lues en base</summary>
    public class VMRechercheGlobaleTalentSource
    {
        public decimal TALE_ID { get; set; }
        public string TALE_PSEU_NOM { get; set; }
        public string TALE_PSEU_PREN { get; set; }
        public string TALE_NOM { get; set; }
        public string TALE_PREN { get; set; }
        public string STAT_TALE_CODE { get; set; }
        public string SOCI_CODE { get; set; }
    }

    public class VMRechercheGlobaleAffaireSource
    {
        public decimal AFFA_ID { get; set; }
        public string AFFA_LIBE { get; set; }
        public string AFFA_TYPE_CLOT { get; set; }
        public string SOCI_CODE { get; set; }
        public string TALE_PSEU_NOM { get; set; }
        public string TALE_PSEU_PREN { get; set; }
        public string OEUV_TITR { get; set; }
    }

    public class VMRechercheGlobaleOeuvreSource
    {
        public decimal OEUV_ID { get; set; }
        public string OEUV_TITR { get; set; }
        public decimal? OEUV_ANNE { get; set; }
        public string CATE_OEUV_CODE { get; set; }
        public string OEUV_REAL { get; set; }
        public string OEUV_SUPP { get; set; }
    }

    public class VMRechercheGlobaleFactureSource
    {
        public string TypeFacture { get; set; }
        public decimal FACT_ID { get; set; }
        public string FACT_NUME { get; set; }
        public DateTime? FACT_DATE { get; set; }
        public decimal? FACT_MONT_TTC { get; set; }
        public string SOCI_CODE { get; set; }
        public decimal? AFFA_ID { get; set; }
        public string AFFA_LIBE { get; set; }
    }
}
