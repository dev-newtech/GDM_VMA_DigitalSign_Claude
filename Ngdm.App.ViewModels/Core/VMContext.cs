using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMContext
    {
        private static VMContext _instance;
        private VMContext() { }

        /// <summary>
        /// The corrent instance of the VMs context.
        /// </summary>
        public static VMContext Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new VMContext();
                    _instance.CurrentSelectedTalent = new VMTalent();
                }
                return _instance;
            }
        }

        /// <summary>
        /// Gets and sets the current selected talent.
        /// </summary>
        public VMTalent CurrentSelectedTalent { get; set; }
    }
}
