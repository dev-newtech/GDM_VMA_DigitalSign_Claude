using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMMAJIDPlurimedia
    {
        public  VMMAJIDPlurimedia()
        {
            ID_PLURIMEDIA = new Dictionary<string, string>();
        }

        public DateTime DATE_DIFFUSION { get; set; }
        public string TITRE_OEUV { get; set; }
        public string TITRE_OEUV_MODIF { get; set; }        
        public string CHAINE_CODE { get; set; }

        public Dictionary<string, string> ID_PLURIMEDIA { get; set; }
    }
}
