using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMDocument_Archive
    {


        public bool IsNewDoc_Archive
        {
            get
            {
                return DOAR_ID == 0;
            }
        }
        public string COTY_LIBE { get; set; }
        public EnumDocumentArchiveAction DocumentArchiveAction { get; set; }
        public string AncienTypeDocument { get; set; }
        public string DOSS_AFFA_GDM { get; set; }
        public Nullable<decimal> DOSS_AFFA_ID { get; set; }
        public bool isDocumentExisteGdm { get; set; }
        public Nullable<decimal> DOSS_OEUV_ID { get; set; }
        public Nullable<decimal> TALE_ID { get; set; }
    }
}
