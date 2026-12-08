using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public partial class VMDossier_Archive_Financement : ViewModelBase
    {
        public string SOCI_CODE { get; set; }
        public decimal OEUVRE_ID { get; set; }
        public decimal DOSS_RANG { get; set; }
        [Key]
        public decimal DOSS_ID { get; set; }
        public string DOSS_TYPE { get; set; }
        public string DOSS_RANG_STAT { get; set; }
        public string DOSS_RANG_ARMO { get; set; }
        public Nullable<System.DateTime> DOSS_RANG_DATE { get; set; }
        public string DOSS_RANG_MOUV { get; set; }
        public Nullable<System.DateTime> DOSS_RANG_DATE_MOUV { get; set; }
        public string DOSS_ARCH_STAT { get; set; }
        public Nullable<int> BOIT_CODE { get; set; }
        public Nullable<decimal> CLASS_ID { get; set; }
        public Nullable<System.DateTime> DOSS_ARCH_DATE { get; set; }
        public string DOSS_ARCH_MOUV { get; set; }
        public Nullable<System.DateTime> DOSS_ARCH_DATE_MOUV { get; set; }
        public string DOSS_AFFA_GDM { get; set; }
        public Nullable<decimal> DOSS_AFFA_ID { get; set; }
        public string DOSS_CONT_LIBE { get; set; }
        public Nullable<decimal> DOSS_CONT_ID { get; set; }
        public string DOSS_TITR_OEUV { get; set; }
        public Nullable<decimal> DOSS_OEUV_ID { get; set; }
        public string CATE_OEUV_CODE { get; set; }
        public string ACTI_CODE { get; set; }
        public string DOSS_TITR_OEUV_REGR { get; set; }
        public Nullable<decimal> DOSS_OEUV_REGR_ID { get; set; }
        public string DOSS_POUR { get; set; }
        public string DOSS_TYPE_CLOT { get; set; }
        public string DOSS_ETIQ { get; set; }
        public string DOSS_HS { get; set; }
        public string DOSS_OPER_CODE { get; set; }
        public Nullable<System.DateTime> DOSS_DATE_CREA { get; set; }
        public Nullable<System.DateTime> DOSS_DATE_MODI { get; set; }
        //SST 25-02-2017 Ne plus mapper le champs TimeStamp qui ne sert à rien public byte[] DOSS_TS { get; set; }

        // SST & MMA 20170213 - Sinon StackOverflow car mappin dans 2 sens  public virtual Boite Boite { get; set; }
    }
}
