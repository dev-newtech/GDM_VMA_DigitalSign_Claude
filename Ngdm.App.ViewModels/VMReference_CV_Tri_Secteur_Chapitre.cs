using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMReference_CV_Tri_Secteur_Chapitre : ViewModelBase
    {
        public int Id { get; set; }
        public decimal TALE_ID { get; set; }
        public string CHAP_CODE { get; set; }
        public string SEAC_CODE { get; set; }
        public int SORT { get; set; }
        public string SOCI_CODE { get; set; }
    }
}
