using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMCartonArchive : ViewModelBase
    {
        public string SOCI_CODE { get; set; }
        public string CART_CODE { get; set; }
        public string CART_LIEU_STOC { get; set; }
        public DateTime? CART_DATE_STOC { get; set; }
        public string CART_COMM { get; set; }
        public string CART_OPER_CODE { get; set; }
        public DateTime? CART_DATE_CREA { get; set; }
        public DateTime? CART_DATE_MODI { get; set; }
    }
}
