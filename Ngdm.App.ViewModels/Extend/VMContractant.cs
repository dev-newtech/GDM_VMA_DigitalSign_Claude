using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMContractant
    {
        public bool IsNewContractant
        {
            get
            {
                return CONT_ID == 0;
            }
        }

        public bool CONT_SUPP_BOOL { get; set; }

        public string CONT_FULL_NAME => $"{CONT_NOM} {CONT_PREN}";

        public string CONT_STAT_NAME { get; set; }
        public string CONT_TRAN_NAME { get; set; }

        #region Instances d'autres classes
        //  public string CONT_COMM_ADRE_CORR => $"{AGEN_CODE} {ASSI_CODE} {}";
        public VMAdresse CONT_ADRE_FISC { get; set; }
        public VMAdresse CONT_ADRE_CORR { get; set; }

        #endregion
    }
}
