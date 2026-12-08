using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMTalent_Archive : ViewModelBase
    {

        public bool IsNewTalent_Archive
        {
            get
            {
                return TALE_ARCH_ID == 0;
            }
        }
    }
}
