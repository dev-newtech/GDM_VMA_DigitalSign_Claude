using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.SyncCV
{
    public class VMApiTalentActif
    {
        public int gdm_id { get; set; }
        public int? archive_id { get; set; }
        public string prenom { get; set; }
        public string nom { get; set; }
        public string genre { get; set; }
        public int? agent_id { get; set; }
    }
}
