using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.Security
{
    public class NeoPrincipal : IPrincipal
    {
        public NeoPrincipal(IIdentity identity)
        {
            Identity = identity;
        }
        public IIdentity Identity
        {
            get;
            private set;
        }
        public VMUserProfile User { get; set; }
        public bool IsInRole(string role)
        {
            return true;
        }
    }
}
