using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMAdresse
    {
        public bool ADRE_CONF_BOOL { get; set; }
        //{
        //    get
        //    {
        //        return ADRE_CONF.IsTrue();
        //    }
        //    set
        //    {
        //        ADRE_CONF = value.ToStrBool();
        //    }
        //}

        public int ADRE_ENTR_ID { get; set; }

        public string Cle1 { get; set; }
        public string Cle2 { get; set; }
        public string Cle3 { get; set; }
        public string Cle4 { get; set; }
    }
}
