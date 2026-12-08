using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMComptage
    {
        public bool IsNewComptage
        {
            get
            {
                return CMPT_RANG == 0;
            }
        }

        public string CHAI_LIBELLE { get; set; }

        public bool CMPT_VERI_BOOL { get; set; }

        /// <summary>
        /// Type du compteur parent du comptage
        /// </summary>
        public string CPTR_TYCT_CODE { get; set; }
        /// <summary>
        /// DateDernierPassage: depuis le service RecupDateDernierPassage
        /// </summary>
        public DateTime?  DATE_COMPTE { get; set; }

    }
}
