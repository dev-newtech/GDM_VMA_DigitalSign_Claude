using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Reports
{
    public class VMReportStatistiqueAgent
    {
        public decimal COMM_ORIG_MOIS { get; set; }
        public decimal COMM_REPR_MOIS { get; set; }
        public decimal COMM_TOTA_MOIS { get; set; }
        public decimal REVE_ORIG_MOIS { get; set; }
        public decimal REVE_REPR_MOIS { get; set; }
        public decimal REVE_TOTA_MOIS { get; set; }
        public decimal COMM_ORIG_ANNEE_PRECED { get; set; }
        public decimal COMM_REPR_ANNEE_PRECED { get; set; }
        public decimal COMM_TOTA_ANNEE_PRECED { get; set; }
        public decimal REVE_ORIG_ANNEE_PRECED { get; set; }
        public decimal REVE_REPR_ANNEE_PRECED { get; set; }
        public decimal REVE_TOTA_ANNEE_PRECED { get; set; }
        public string AGEN_CODE { get; set; }
        public string AGEN_LIBE { get; set; }
        public string MOIS { get; set; }
        public decimal ANNEE_RECAP { get; set; }
    }
}
