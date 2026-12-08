using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMDetail_Planning : ViewModelBase
    {
        [Required]
        [DisplayName("Mois")]
        public string EngaMonth { get; set; }

        [Required]
        [DisplayName("Année")]
        public int? EngaYear { get; set; }

        private DateTime? _eNGA_DATE  = null;
        public DateTime? ENGA_DATE
        {
            get
            {
                return _eNGA_DATE;
            }
            set
            {
                _eNGA_DATE = value;
                if (_eNGA_DATE != null)
                {
                    EngaMonth = _eNGA_DATE.Value.Month.ToString("00");
                    EngaYear = _eNGA_DATE.Value.Year;
                }
            }
        }
    }
}
