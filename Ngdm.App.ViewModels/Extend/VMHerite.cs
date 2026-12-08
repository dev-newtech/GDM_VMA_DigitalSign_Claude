using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMHerite
    {

        public bool HERI_SUPP_BOOL
        {
            get
            {
                return HERI_SUPP.IsTrue();
            }
            set
            {
                HERI_SUPP = value.ToStrBool();
            }
        }


    }
}
