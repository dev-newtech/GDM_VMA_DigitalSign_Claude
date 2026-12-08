using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMEcheance
    {
        public bool IsNewEcheance
        {
            get
            {
                return ECHE_ID == 0;
            }
        }

        public List<VMDataRule> DataRules { get; set; }
        ///// <summary>
        ///// AFA 06/07/2017 à utiliser avec la methode GetTypeRemunerationInfo du service ServiceCommun
        ///// </summary>
        //public decimal? TTVA_TAUX { get; set; }
        /// <summary>
        /// AFA 06/07/2017 à utiliser avec la methode GetTypeRemunerationInfo du service ServiceCommun
        /// </summary>
        public DateTime? TVAT_DATE { get; set; }
        /// <summary>
        /// AFA 06/07/2017 à utiliser avec la methode GetTypeRemunerationInfo du service ServiceCommun
        /// </summary>
        public DateTime? TVAA_DATE { get; set; }
        ///// <summary>
        ///// AFA 06/07/2017 à utiliser avec la methode GetTypeRemunerationInfo du service ServiceCommun
        ///// c'est le type du facture
        ///// </summary>
        //public string TYPE_FAC { get; set; }
        /// <summary>
        /// AFA 19/07/2017 contient la da valeur initiale de ECHE_DATE
        /// </summary>
        public DateTime? ECHE_DATE_INIT { get; set; }
        /// <summary>
        /// AFA 21/07/2017 contient pour tester si le talent est en vie en non
        /// </summary>
        public string TALE_DCD { get; set; }
        public string TALE_RESI_FRAN { get; set; }
        public string AYAN_RESI_FRAN { get; set; }

        public bool TALE_DCD_BOOL { get; set; }
        public bool TALE_RESI_FRAN_BOOL { get; set; }
        public bool AYAN_RESI_FRAN_BOOL { get; set; }

        public string TALE_PSEU_NOM { get; set; }
        public string CONTRACTANT_NOM { get; set; }
        public string PAYEUR_NOM { get; set; }
        public string TALENT_FULL_NAME { get; set; }

        public string AYANT_FULL_NAME { get; set; }

        public string AFFA_LIBE { get; set; }

        public decimal? AFFA_CONT_SUB_ID { get; set; }

        public bool ECHE_TALE_ASSU_TVA_BOOL { get; set; }

        public bool ECHE_DATE_STAT_CERT { get; set; }

        public bool ECHE_MONT_STAT_CERT { get; set; }

        public decimal lNbEcheCree { get; set; }

        public string TALE_FRAIS_REEL_ACCE { get; set; }
        public string TALE_FRAIS_REEL_REFU { get; set; }


        public Nullable<decimal> TVA_TAUX { get; set; }

        public string METI_CODE { get; set; }
    }
}
