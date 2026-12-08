using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMDecompte
    {

        public bool IsNewDecompte
        {
            get
            {
                return DECO_ID == 0;
            }
        }
        public string CLAU_TEXT { get; set; }

        public string STCO_CODE { get; set; }


        public string TYCT_CODE { get; set; }
        public bool DECO_ECHE_FAIT_BOOL { get; set; }
        public bool DECO_SUPP_BOOL { get; set; }
        //public DateTime? CMPT_DATE { get; set; }
        public Nullable<decimal> Somme { get; set; }

        public decimal TALE_ARCH_ID { get; set; }

        public decimal? OEUV_ID { get; set; }



    }
}
