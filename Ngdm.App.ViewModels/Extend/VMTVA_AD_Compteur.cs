using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMTVA_AD_Compteur
    {

        public string TVAAYAN_DROI_LIBE => $"{TVAA_ANNE} : {TVAA_MONT}";
        public string TVAAYAN_DROI_CLE
        {
            get
            {
                return $"{AYAN_ID}|{SOCI_CODE}|{TVAA_ANNE}";
            }
            set
            {
                if (string.IsNullOrEmpty(value) == false)
                {
                    var lst = value.Split('|');
                    TVAA_ID = decimal.Parse(lst[0]);
                    SOCI_CODE = lst[1];
                    TVAA_ANNE = decimal.Parse(lst[2]);
                }
            }
        }
    }
}
