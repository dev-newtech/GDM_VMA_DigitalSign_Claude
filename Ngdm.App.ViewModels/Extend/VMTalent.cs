using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMTalent
    {
        public bool IsNewTalent
        {
            get
            {
                return TALE_ID == 0;
            }
        }
        public string TalentFullName => $"{TALE_PSEU_PREN} {TALE_PSEU_NOM}";
        public string TalentFullNameRib => $"{TALE_PSEU_NOM} {TALE_PSEU_PREN}";

        #region les booléens ajoutés

        public bool TALE_ADR_CORR_FISC_IDENTIQUE { get; set; }

        /// <summary>
        /// Retourne True si Talent partagé par activité.
        /// </summary>
        public bool TALE_FLAG_PART_BOOL { get; set; }
        public bool TALE_TRAN_WEB_BOOL { get; set; }
        /// <summary>
        /// Retourne True si le talent est résidant en France.
        /// </summary>
        public bool TALE_RESI_FRAN_BOOL { get; set; }
        public bool TALE_FACT_ADRE_FISC_BOOL { get; set; }
        public bool TALE_TVA_BOOL { get; set; }
        public bool TALE_CHQ_DIRE_BQ_BOOL { get; set; }

        public bool TALE_FRAIS_REEL_ACCE_BOOL { get; set; }
        public bool TALE_FRAIS_REEL_REFU_BOOL { get; set; }

        #endregion

        #region Les listes ajoutées
        public List<VMSport> TALE_SPOR { get; set; }
        public List<VMLangue> TALE_LANG { get; set; }
        public List<VMTVA_Talent_Compteur> TALE_HIST_LIST { get; set; }
        public List<VMHistorique_Transfere> TALE_HIST_TRAN { get; set; }
        #endregion

        #region Instances d'autres classes
        //  public string TALE_COMM_ADRE_CORR => $"{AGEN_CODE} {ASSI_CODE} {}";

        public VMAdresse TALE_ADRE_FISC { get; set; }

        public VMAdresse TALE_ADRE_CORR { get; set; }
        public VMDossier_Archive DOSS_ARCHIVE { get; set; }
        public VMDossier_Archive DOSS_ACT_NOT { get; set; }
        public bool hasDocumentActNotorite { get; set; }

        private const int _suffixLenth = 2;
        [StringLength(13)]
        public string SS_PREFIX { get; set; }
        public string SS_SUFFIX { get; set; }

        ///// <summary>
        ///// Retourne le suffixe et le prefix du numéro SS.
        ///// </summary>
        //public VMNumeroSS TALE_NUM_SS_NEW
        //{
        //    get
        //    {
        //        return new VMNumeroSS()
        //        {
        //            NUM_SS = TALE_NUM_SS
        //        };
        //    }
        //    set
        //    {
        //        TALE_NUM_SS = value?.NUM_SS;
        //    }
        //}

        //public VMBanqueRib BANC_RIB_NEW
        //{
        //    get
        //    {
        //        if (string.IsNullOrEmpty(TALE_BANC_RIB))
        //        {
        //            TALE_BANC_RIB = string.Empty;
        //            return new VMBanqueRib();
        //        }
        //        List<string> rib = TALE_BANC_RIB.Split(' ').ToList();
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
        //        TALE_BANC_RIB = value?.STRRIB;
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
        #endregion


        #region Propriétés simples
        /// <summary>
        /// Contient la clé (combinée) de TVA_Talent_CompteurVM;
        /// </summary>
        public string TALE_HIST_TVA { get; set; }

        public decimal? TALE_COMP_TVA_M { get; set; }
       
        public decimal? TALE_COMP_TVA_N { get; set; }

        public decimal? TALE_ARCH_ID { get; set; }

        public string TALENT_DESCRIPTION
        {
            get
            {
                string deces = "";
                if (TALE_DCD == "O")
                {
                    deces = " (Décédé)";
                }
                return $"{TALE_PSEU_NOM} {TALE_PSEU_PREN}{deces}";
            }
        }

        public string TALE_PHOTO_PATH { get; set; }


        public DateTime? DateRafr { get; set; }
        public DateTime? DateMAJWeb { get; set; }
        #endregion
    }
}
