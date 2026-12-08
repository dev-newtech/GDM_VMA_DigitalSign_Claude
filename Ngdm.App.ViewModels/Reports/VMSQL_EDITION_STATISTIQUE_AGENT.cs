using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Reports
{
    public partial class VMSQL_EDITION_STATISTIQUE_AGENT : ViewModelBase
    {
        public int ID_EDITION_STAT_AGENT { get; set; }
        public string AGEN_CODE { get; set; }
        public string AGEN_LIBE { get; set; }
        public string MOIS { get; set; }
        public Nullable<decimal> ANNEE_RECAP { get; set; }
        public Nullable<decimal> COMM_ORIG_MOIS { get; set; }
        public Nullable<decimal> COMM_REPR_MOIS { get; set; }
        public Nullable<decimal> COMM_TOTA_MOIS { get; set; }
        public Nullable<decimal> REVE_ORIG_MOIS { get; set; }
        public Nullable<decimal> REVE_REPR_MOIS { get; set; }
        public Nullable<decimal> REVE_TOTA_MOIS { get; set; }
        public Nullable<decimal> COMM_ORIG_ANNEE_PRECED { get; set; }
        public Nullable<decimal> COMM_REPR_ANNEE_PRECED { get; set; }
        public Nullable<decimal> COMM_TOTA_ANNEE_PRECED { get; set; }
        public Nullable<decimal> REVE_ORIG_ANNEE_PRECED { get; set; }
        public Nullable<decimal> REVE_REPR_ANNEE_PRECED { get; set; }
        public Nullable<decimal> REVE_TOTA_ANNEE_PRECED { get; set; }
    }
}
