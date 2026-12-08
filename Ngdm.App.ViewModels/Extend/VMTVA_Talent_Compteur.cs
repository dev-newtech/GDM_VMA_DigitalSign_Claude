using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMTVA_Talent_Compteur
    {
        public string TVAT_LIBE => $"{TVAT_ANNE} : {TVAT_MONT}";
        public string TVAT_CLE
        {
            get
            {
                return $"{TALE_ID}|{SOCI_CODE}|{TVAT_ANNE}";
            }
            set
            {
                if (string.IsNullOrEmpty(value) == false)
                {
                    var lst = value.Split('|');
                    TALE_ID = decimal.Parse(lst[0]);
                    SOCI_CODE = lst[1];
                    TVAT_ANNE = decimal.Parse(lst[2]);
                }
            }
        }
    }
}
