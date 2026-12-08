using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMAyant_droit
    {

        public string AYANT_FULL_NAME => $"{AYAN_NOM} {AYAN_PREN}";

        public string CIVI_SEXE { get; set; }
        public string TalentFullName { get; set; }
        /// <summary>
        /// Contient la clé (combinée) de TVA_AD_CompteurVM;
        /// </summary>
        public string AYAN_DROI_HIST_TVA { get; set; }

        //[StringLength(15)]
        public decimal? AD_COMP_TVA_M { get; set; }
        
        //[StringLength(15)]
        public decimal? AD_COMP_TVA_N { get; set;  }
       

        public bool AYAN_RESI_FRAN_BOOL { get; set; }

        public bool AYAN_TVA_BOOL { get; set; }

        public bool AYAN_SUPP_BOOL { get; set; }

        public bool AYAN_CHQ_DIRE_BQ_BOOL { get; set; }

        public VMCivilite AYAN_DROIT_CIVI { get; set; }
        public VMAdresse AYAN_DROIT_ADRE_CORR { get; set; }
        public VMAdresse AYAN_DROIT_ADRE_FISC { get; set; }
        private const int _suffixLenth = 2;
        [StringLength(13)]
        public string SS_PREFIX { get; set; }
        public string SS_SUFFIX { get; set; }
        /// <summary>
        /// Retourne le suffixe et le prefix du numéro SS.
        /// </summary>
        //public VMNumeroSS AYAN_NUM_SS_NEW
        //{
        //    get
        //    {
        //        return new VMNumeroSS()
        //        {
        //            NUM_SS = AYAN_NUM_SS
        //        };
        //    }
        //    set
        //    {
        //        AYAN_NUM_SS = value?.NUM_SS;
        //    }
        //}

        //public VMBanqueRib BANC_RIB_NEW
        //{
        //    get
        //    {
        //        if (string.IsNullOrEmpty(AYAN_BANC_RIB))
        //        {
        //            AYAN_BANC_RIB = string.Empty;
        //            return new VMBanqueRib();
        //        }
        //        List<string> rib = AYAN_BANC_RIB.Split(' ').ToList();
        //        return new VMBanqueRib()
        //        {
        //            BANQUE = rib[0],
        //            GUICHET = rib[1],
        //            COMPTE = rib[2],
        //            CLE = rib[3]
        //        };
        //    }
        //    set
        //    {
        //        AYAN_BANC_RIB = value?.STRRIB;
        //    }
        //}
        [StringLength(5)] 
        [Range(0, 99999, ErrorMessage = "Entrez un numéro de banque valid")]
        public string BANQUE { get; set; } = string.Empty;
        [StringLength(5)]
        [Range(0, 99999, ErrorMessage = "Entrez un numéro de guichet valid")]
        public string GUICHET { get; set; } = string.Empty;
        [StringLength(12)]
        public string COMPTE { get; set; } = string.Empty;
        [StringLength(2)]
        [Range(0, 99, ErrorMessage = "Entrez un numéro de clé valid")]
        public string CLE { get; set; } = string.Empty;

    }
}
