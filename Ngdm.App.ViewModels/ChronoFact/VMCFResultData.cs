using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.ChronoFact
{
    public class VMCFResultData : ViewModelBase
    {
        public string NUM_FACTURE { get; set; }
        public DateTime? DATE_EDITION { get; set; }
        public decimal AFFA_ID { get; set; }
        public string NOMPREN_TALE { get; set; }
        public DateTime? DATE_ECHEANCE { get; set; }
        public string ECHE_LIBE { get; set; }
        public string AFFA_LIBE { get; set; }
        public Nullable<decimal> MONTANT_HT { get; set; }
        public Nullable<decimal> TVA { get; set; }
        public Nullable<decimal> MONTANT_TTC { get; set; }
        public string FA_STAT { get; set; }
        public string LOCA_FISC_CODE { get; set; }
    }
}
