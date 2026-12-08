using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMPlanning : ViewModelBase
    {
        public string ENGA_LIBE { get; set; }
        public DateTime? ENGA_DATE { get; set; }
        public string ENGA_PLAG { get; set; }
        public string ENGA_LIEU { get; set; }
        public string TALE_FULL_NAME { get; set; }

        public string ENGA_MONTH_YEAR
        {
            get
            {
                if (ENGA_DATE == null)
                    return null;
                return string.Format("{0:MMM yyyy}", ENGA_DATE);
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                    ENGA_DATE = null;
                DateTime dt;
                bool b = DateTime.TryParse(value, out dt);
                if (b) ENGA_DATE = dt;
                else ENGA_DATE = null;
            }
        }
    }
}
