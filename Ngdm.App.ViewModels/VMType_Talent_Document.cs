using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMType_Talent_Document : ViewModelBase
    {
        public VMType_Talent_Document()
        {
            //this.Modele_recap_revenu = new List<VMModele_recap_revenu>();
            //this.Rubrique = new List<VMRubrique>();
        }

        public string TDTY_CODE { get; set; }
        public string TDTY_LIBE { get; set; }
        public Nullable<System.DateTime> TDTY_DATE_CREA { get; set; }
        public Nullable<System.DateTime> TDTY_DATE_MODI { get; set; }
        public string TDTY_OPER_CODE { get; set; }
        public int TDTY_ID { get; set; }
    }
}
