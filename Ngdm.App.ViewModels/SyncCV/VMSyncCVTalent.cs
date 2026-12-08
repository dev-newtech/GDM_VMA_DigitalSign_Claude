using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.SyncCV
{
    public class VMSyncCVTalent : ViewModelBase
    {
        public Nullable<decimal> TALE_ID { get; set; }
        public Nullable<decimal> TALE_ARCH_ID { get; set; }
        public string TALE_PSEU_NOM { get; set; }
        public string TALE_PSEU_PREN { get; set; }
        public int TALE_SEXE { get; set; }
        public Nullable<decimal> AFFA_ID { get; set; }
        public Nullable<decimal> OEUV_ID { get; set; }
        public string RECV_TITR { get; set; }
        public Nullable<decimal> RECV_ANNE { get; set; }
        public string SEAC_CODE { get; set; }
        public string SEAC_LIBE { get; set; }
        public string CATE_OEUV_CODE { get; set; }
        public string CATE_OEUV_LIBE { get; set; }
        public string ACTI_CODE { get; set; }
        public string ACTI_LIBE { get; set; }
        public string RECV_REAL { get; set; }
        public string RECV_SCEN { get; set; }
        public string RECV_METT { get; set; }
        public string RECV_AUTE { get; set; }
        public bool CV_SUPP { get; set; }
        public string OEUV_TEXT_LIBE { get; set; }
        public string CHAI_LIBE { get; set; }
        public string TALE_SIGN_LIBR { get; set; }
        public string TALE_PARC_PROF { get; set; }

        //public string CHAP_LIBE { get; set; }
        //public string SEAC_LIBE { get; set; }
        //public string CATE_OEUV_LIBE { get; set; }
        //public string RECV_TITR { get; set; }
        //public Nullable<decimal> RECV_ANNE { get; set; }
        //public string RECV_REAL { get; set; }
        //public string RECV_COMM { get; set; }
    }
}