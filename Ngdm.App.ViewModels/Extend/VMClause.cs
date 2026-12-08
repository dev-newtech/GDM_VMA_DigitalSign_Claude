using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMClause
    {
        public bool IsNewClause
        {
            get
            {
                return CLAU_ID == 0;
            }
        }

        public string CATE_OEUV_CODE { get; set; }
        public string OEUV_TITR { get; set; }
        public DateTime? OEUV_DATE_SORTIE { get; set; }

        public Nullable<decimal> CPTR_CUMU_ENTR { get; set; }
        //problem entre cumul et CPTR_CUMU_BENE
        public Nullable<decimal> CUMUL { get; set; }
        public Nullable<decimal> CPTR_CUMU_BENE { get; set; }

        public Nullable<decimal> CptPassages { get; set; }
        public decimal CPTR_CUMU_MONT_HERT { get; set; }
        public decimal CPTR_CUMU_HERT { get; set; }

        public Nullable<decimal> CPTR_CUMU_COUT { get; set; }


        public string AFFA_TALE_NOM { get; set; }
        public string METI_CODE { get; set; }
        public string ACTI_CODE { get; set; }
     
        public bool CLAU_REGL_AUTO_BOOL { get; set; }

        public decimal? OEUV_ID { get; set; }

        public string AFFA_CLAU_PCTG { get; set; }
        public string AFFA_VALI { get; set; }

        public string CLAUSE_STATUT { get; set; }
        public Nullable<decimal> AFFA_COMM_TAUX { get; set; }

        public decimal TALE_ID { get; set; }

    }
}
