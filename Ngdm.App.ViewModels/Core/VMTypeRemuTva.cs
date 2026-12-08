using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMTypeRemuTva
    {
        public string TYPE_REMU_CODE { get; set; }
        public Nullable<decimal> TTVA_CODE { get; set; }
        public Nullable<decimal> ECHE_TALE_TAUX_TVA { get; set; }

        public Nullable<decimal> TVA_ANNE { get; set; }
        public Nullable<decimal> TVA_MONT { get; set; }
        public DateTime? TVA_DATE { get; set; }
        public string SOCI_CODE { get; set; }

    }
}
