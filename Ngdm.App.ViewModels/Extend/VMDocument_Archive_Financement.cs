using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMDocument_Archive_Financement
    {
        [Required]
        [DisplayName("Nom du classeur")]
        public decimal DOAR_CLASS_ID { get; set; }

        public bool IsNewDoc_Archive_FIN
        {
            get
            {
                return DOAR_ID == 0;
            }
        }

        public bool Is_Doc_Fin_Electronique
        {
            get
            {
                if (this.DOAR_NUME_STAT == "E")
                    return true;
                else
                    return false;
            }
        }
    }
}
