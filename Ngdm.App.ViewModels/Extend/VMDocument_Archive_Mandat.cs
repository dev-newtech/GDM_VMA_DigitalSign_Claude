using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMDocument_Archive_Mandat
    {
        public bool IsNewDocMandat
        {
            get
            {
                return DOAR_ID == 0;
            }
        }
        public string TYDM_LIBE { get; set; }
        public string METI_LIBE { get; set; }
        public bool isExistGDA { get; set; }

    }
}
