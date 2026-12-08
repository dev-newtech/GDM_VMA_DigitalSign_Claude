using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMBoite : VMBoiteArchive
    {

        public bool IsNewBoite
        {
            get
            {
                return BOIT_ID == 0;
            }
        }
       
    }
}
