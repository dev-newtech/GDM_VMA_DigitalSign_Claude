using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.SyncCV
{
    public class CheckTransfertCVWeb
    {
        public decimal TALE_ID { get; set; }
        public bool DoitEtreMisAjourSurLeWeb { get; set; }
        public string Message { get; set; }

        public DateTime? DateMAJWeb { get; set; }
        public DateTime? DateRafr { get; set; }
    }
}
