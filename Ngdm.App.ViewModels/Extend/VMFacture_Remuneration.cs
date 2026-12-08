using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMFacture_Remuneration
    {
        

        public bool IsNewFactureTalent
        {
            get
            {
                return FARE_ID == 0;
            }
        }
        public List<VMDataRule> DataRules { get; set; }

        public bool FARE_ASSU_TVA_BOOL { get; set; }

        // Le type de rémunération de l'échéance 
        // pour la cinématique de l'écran facture
        public string TYPE_REMU_CODE { get; set; }

        public EnumFactureTalentAction FactureAction { get; set; }

        public string FactureActionTitle
        {
            get
            {
                return FactureAction.ToString();
            }
        }

        public string LOCA_FISC_CODE { get; set; }

        public string ECHE_TALE_TYPE_FACT { get; set; }


        public decimal? CONT_ID { get; set; }
        public decimal? TALE_ID { get; set; }
        public string AYANT_FULL_NAME { get; set; }
        public string PAYEUR_FULL_NAME { get; set; }

        public string TALENT_FULL_NAME { get; set; }
        public string TALE_DCD { get; set; }
        public string TALE_RESI_FRAN { get; set; }
        public string AYAN_RESI_FRAN { get; set; }

        public bool TALE_DCD_BOOL { get; set; }
        public bool TALE_RESI_FRAN_BOOL { get; set; }
        public bool AYAN_RESI_FRAN_BOOL { get; set; }

    }
}
