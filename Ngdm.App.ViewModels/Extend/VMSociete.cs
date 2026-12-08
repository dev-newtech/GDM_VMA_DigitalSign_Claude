using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Core;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Ngdm.App.ViewModels
{
    public partial class VMSociete
    {
        public string SOCI_CODE_LIBE => $"{SOCI_CODE} : {SOCI_LIBE}";
        public bool SOCI_SUPP_BOOL
        {
            get { return SOCI_SUPP.IsTrue(); }

            set { SOCI_SUPP = value.ToStrBool(); }
        }
        public bool SOCI_MONT_SIGN_BOOL
        {
            get { return SOCI_MONT_SIGN.IsTrue(); }
            set { SOCI_MONT_SIGN = value.ToStrBool(); }
        }

        public bool SOCI_CHQ_BQ_TALE_BOOL
        {
            get { return SOCI_CHQ_BQ_TALE.IsTrue(); }
            set { SOCI_CHQ_BQ_TALE = value.ToStrBool(); }
        }

        public bool SOCI_EXCO_PREC_CLOS_BOOL
        {
            get { return SOCI_EXCO_PREC_CLOS.IsTrue(); }
            set { SOCI_EXCO_PREC_CLOS = value.ToStrBool(); }
        }
        public VMBanqueRib BANC_RIB_NEW
        {
            get
            {
                if (string.IsNullOrEmpty(SOCI_BANC_RIB))
                {
                    SOCI_BANC_RIB = string.Empty;
                    return null;
                }
                List<string> rib = SOCI_BANC_RIB.Split(' ').ToList();
                return new VMBanqueRib()
                {
                    BANQUE = rib[0],
                    GUICHET = rib[1],
                    COMPTE = rib[2],
                    CLE = rib[3]
                };
            }
            set
            {
                SOCI_BANC_RIB = value?.STRRIB;
            }
        }
    }
}
