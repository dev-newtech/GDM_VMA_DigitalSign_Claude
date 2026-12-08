using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public class VMReference_CV_Tri_CategOeuv : ViewModelBase
    {
        public int Id { get; set; }
        public decimal TALE_ID { get; set; }
        public string SEAC_CODE { get; set; }
        public string OEUV_CAT_CODE { get; set; }
        public int SORT { get; set; }
        public string SOCI_CODE { get; set; }
    }
}
