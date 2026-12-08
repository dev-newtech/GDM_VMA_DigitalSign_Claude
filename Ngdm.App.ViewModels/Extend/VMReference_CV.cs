using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMReference_CV : ViewModelBase
    {
        public string CHAP_LIBE { get; set; }
        public string SEAC_LIBE { get; set; }
        public string ACTI_LIBE { get; set; }
        public bool RECV_REPR_BOOL
        {
            get { return RECV_REPR.IsTrue(); }
            set { RECV_REPR = value.ToStrBool(); }
        }

        public string OEUV_TEXT_LIBE { get; set; }
        public string CATE_OEUV_LIBE { get; set; }

    }
}
