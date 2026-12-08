using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMFacture_Commission
    {
        public bool IsNewFactureCommission
        {
            get
            {
                return FACO_ID == 0;
            }
        }

        public bool FACO_COMP_BOOL { get; set; }
        public decimal? CONT_ID { get; set; }
        public string PAYEUR_FULL_NAME { get; set; }
        public EnumFactureCommissionAction FactureAction { get; set; }

        public string FactureActionTitle
        {
            get
            {
                return FactureAction.ToString();
            }
        }

    }
}
