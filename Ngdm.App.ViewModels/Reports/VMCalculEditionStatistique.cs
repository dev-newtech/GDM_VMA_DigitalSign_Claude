using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Reports
{
    public class VMCalculEditionStatistique
    {
        public string CODE { get; set; }
        public decimal SOMME { get; set; }
        public decimal SOMME_AGIN_COD1 { get; set; }
        public decimal SOMME_AGIN_COD2 { get; set; }
        public decimal SOMME_AGIN_COD3 { get; set; }
        public decimal MOIS { get; set; }
        public string NOM { get; set; }
    }
}
