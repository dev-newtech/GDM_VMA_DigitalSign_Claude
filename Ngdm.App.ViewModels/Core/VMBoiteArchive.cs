using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMBoiteArchive : ViewModelBase
    {
        public string SOCI_CODE { get; set; }
        public int BOIT_CODE { get; set; }
        public string CART_CODE { get; set; }
        public DateTime? BOIT_DATE_CART { get; set; }
        public string BOIT_COMM { get; set; }
        public string BOIT_OPER_CODE { get; set; }
        public DateTime? BOIT_DATE_CREA { get; set; }
        public DateTime? BOIT_DATE_MODI { get; set; }
        public string CART_LIEU_STOC { get; set; }


    }
}
