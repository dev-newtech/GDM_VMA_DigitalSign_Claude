using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.SyncCV
{
    public class VMApiTalent
    {
        public int gdm_id { get; set; }
        public int archive_id { get; set; }
        public string nom { get; set; }
        public string prenom { get; set; }
        public int genre { get; set; }
        public int cv_supprime { get; set; }
        public string[] distinction_pro { get; set; }
        public string[] distinction_perso { get; set; }
        public string renseig_compl { get; set; }
        public string parcours_pro { get; set; }

    }
}
