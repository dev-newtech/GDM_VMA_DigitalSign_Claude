using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public  class VMItemDeleted:ViewModelBase {
        public VMItemDeleted()
        {

        }

        public bool IsDeleted { get; set; }
        public DateTime? DeleteDate { get; set; }

    }
}
