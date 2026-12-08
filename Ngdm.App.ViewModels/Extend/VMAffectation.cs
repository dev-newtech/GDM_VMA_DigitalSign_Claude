using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMAffectation
    {
        public bool IsNewAffectation
        {
            get
            {
                return ENCA_ID == 0;
            }
        }

        // public string TALE_PSEU_NOM { get; set; }
        public string CONT_NOM { get; set; }
        public decimal CONT_ID { get; set; }
        public string TYPE_REMU_CODE { get; set; }
        public string TYPE_REMU_LIBE { get; set; }
        public Nullable<decimal> ECHE_TALE_MONT { get; set; }
        public Nullable<decimal> MVTF_MONT { get; set; }
        public Nullable<decimal> MVTF_SOLD { get; set; }
        public string ECHE_LIBE { get; set; }
        public string TALENT_FULL_NAME { get; set; }
        public string PAYEUR_NOM { get; set; }
        public string AYANT_FULL_NAME { get; set; }
        public string AFFA_LIBE { get; set; }

        public decimal? OEUV_ID { get; set; }

        public DateTime? ECHE_FACO_DATE_EXIG { get; set; }

        public DateTime? MVTF_DATE_OPER { get; set; }
        public string MODL_CODE { get; set; }
        public string RUBR_CODE { get; set; }
        public string RUBR_LIBE { get; set; }
        public Nullable<decimal> echeDeb { get; set; }
        public Nullable<decimal> echeFin { get; set; }
        public Nullable<decimal> SumRETMontant { get; set; }
        public Nullable<decimal> ECHE_COMM_SOLD { get; set; }
        public Nullable<decimal> ECHE_COMM_MONT { get; set; }
        public Nullable<decimal> ECHE_FACO_TIER_PAYR { get; set; }
        public string TYCO_CODE { get; set; }
        public string MVTF_LIBE_OPE1 { get; set; }
        public Nullable<decimal> AYAN_ID { get; set; }
        public string AYAN_NOM { get; set; }

        public Nullable<decimal> TALE_ID { get; set; }
        public string TALE_NOM { get; set; }
        public Nullable<decimal> ECHE_TALE_CUMU { get; set; }
        public Nullable<decimal> ECHE_TALE_SOLD { get; set; }
        public string TypeAffectationMono { get; set; }
        public Nullable<decimal> soldeTTCPourODCalcule { get; set; }
        public Nullable<decimal> restDuTVACalcule { get; set; }
        public Nullable<decimal> restDuHTCalcule { get; set; }
        public bool solder_BOOL { get; set; }
        public Nullable<decimal> Mont { get; set; }
        public string MVTF_NATU { get; set; }
        public Nullable<decimal> soldeHT { get; set; }
        public Nullable<decimal> HTPaye { get; set; }
        public string COUT_LIBE { get; set; }
        /// <summary>
        /// besoin dans le cas de delete affectation : service affectation.delete.MAJAffectationForDelete 
        /// </summary>
        public string MVTF_SENS { get; set; }
        public string AuxNom { get; set; }
        
    }
}
