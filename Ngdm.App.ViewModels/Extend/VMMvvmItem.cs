using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Extend
{
    public class VMMvvmItem
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Libelle { get; set; }
        public string Supp { get; set; }
        public string OPER_CODE { get; set; }
        public DateTime? DATE_SUPP { get; set; }
        public DateTime? DATE_CREA { get; set; }
        public DateTime? DATE_MODIF { get; set; }
    }
}
