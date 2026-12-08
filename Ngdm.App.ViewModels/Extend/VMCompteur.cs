using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMCompteur
    {
        public bool IsNewCompteur
        {
            get
            {
                return CPTR_ID == 0;
            }
        }
        public int CPTR_NBR_CLAUSES { get; set; }

        public string PERI_LIBE { get; set; }

        public DateTime? DATE_APPEL_PROCHAINE { get; set; }

        public string STCO_LIBE { get; set; }
        public string TYCT_LIBE { get; set; }
        public string CONT_NOM { get; set; }

        public string CATE_OEUV_LIBE { get; set; }

        public bool CPTR_APPE_COMP_BOOL { get; set; }

        public bool CPTR_APPE_COUT_BOOL { get; set; }

    }
}
