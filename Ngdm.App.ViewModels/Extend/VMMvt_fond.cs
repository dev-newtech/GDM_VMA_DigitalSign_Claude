using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMMvt_fond
    {
        public bool IsNewMvtFond
        {
            get
            {
                return MVTF_NUME_OPER == 0;
            }
        }
        public bool MVTF_IMPORTED { get; set; }

        public bool MVTF_REMI_CHQ_BOOL { get; set; }
        public bool MVTF_ETAT_REMI_BOOL { get; set; }
        public string COUT_LIBE { get; set; }
        /// <summary>
        ///ismodeActionCreation == true => Ajout 
        ///ismodeActionCreation == false =>  modif
        /// </summary>
        public bool ismodeActionCreation { get; set; }
        public string COUT_BANC_NOM { get; set; }
        public string TYCO_CODE { get; set; }
        public Nullable<decimal> AYAN_ID { get; set; }
        public string AYAN_NOM { get; set; }
        public Nullable<decimal> CONT_ID { get; set; }
        public string CONT_NOM { get; set; }
        public string PAYEUR_NOM { get; set; }
        public string TALENT_FULL_NAME { get; set; }
        public string AYANT_FULL_NAME { get; set; }
        public Nullable<decimal> TALE_ID { get; set; }
        public string TALE_NOM { get; set; }
        public bool Mono_Affectation { get; set; }
        public string TypeAffectationMono { get; set; }
        public string ECHE_FACO_NUME { get; set; }
        public string ECHE_FARE_NUME { get; set; }
        public string FACT_NUME { get; set; }
        
        public Nullable<decimal> ECHE_TALE_MONT { get; set; }
        public Nullable<decimal> ECHE_COMM_SOLD { get; set; }
        public bool AVECLOGO { get; set; }
        public string TYPE_REMU_CODE { get; set; }
        public string AFFA_LIBE { get; set; }
        public string ECHE_LIBE { get; set; }
        public decimal AFFA_ID{ get; set; }
        public Nullable<decimal> ECHE_COMM_MONT { get; set; }
        public Nullable<decimal> ECHE_COMM_TAUX_TVA { get; set; }
        public Nullable<decimal> ECHE_FACO_TIER_PAYR { get; set; }
        public Nullable<decimal> ECHE_RANG { get; set; }
        public Nullable<decimal> ECHE_TALE_CUMU { get; set; }
        public Nullable<decimal> ECHE_TALE_SOLD { get; set; }
        /// <summary>
        /// sert dans la fonction SetAuxiliaireInfo 
        /// pour que dans le retour js ,on n'a pas besoin du switch selon talent ou ayant droit ou contractant
        /// </summary>
        public string consign { get; set; }
        /// <summary>
        /// sert dans la fonction SetAuxiliaireInfo 
        /// pour que dans le retour js ,on n'a pas besoin du switch selon talent ou ayant droit ou contractant
        /// </summary>
        public string nomAuxiliare { get; set; }
        public string COUT_BANC_RIB { get; set; }
        public string MVTF_NATU_LIBE { get; set; }
        //iban
        public string iban1 { get; set; } = string.Empty;
        public string iban2 { get; set; } = string.Empty;
        public string iban3 { get; set; } = string.Empty;
        public string iban4 { get; set; } = string.Empty;
        public string iban5 { get; set; } = string.Empty;
        public string iban6 { get; set; } = string.Empty;
        public string iban7 { get; set; } = string.Empty;

        //rib
        [StringLength(5)]
        [Range(0, 99999, ErrorMessage = "Entrez un numéro de banque valid")]
        public string banque_Num { get; set; } = string.Empty;
        [StringLength(5)]
        [Range(0, 99999, ErrorMessage = "Entrez un numéro de guichet valid")]
        public string guichet_Num { get; set; } = string.Empty;
        [StringLength(12)]
        public string cpte_Num { get; set; } = string.Empty;
        [StringLength(2)]
        [Range(0, 99, ErrorMessage = "Entrez un numéro de clé valid")]
        public string cle_Num { get; set; } = string.Empty;

    }
}
