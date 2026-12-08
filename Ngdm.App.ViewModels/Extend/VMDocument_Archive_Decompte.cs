using System;

namespace Ngdm.App.ViewModels
{
    public partial class VMDocument_Archive_Decompte
    {
        public bool IsNewDoc_Archive_DEC
        {
            get
            {
                return DOAR_ID == 0;
            }
        }
        public string TYDD_LIBE { get; set; }
        public Nullable<decimal> CLASS_ID { get; set; }
        public bool Is_Doc_Electronique
        {
            get
            {
                if (this.DOAA_NUME_STAT == "E")
                    return true;
                else
                    return false;
            }
        }

        public string OptTypeDoc { get; set; }

        public string CLASS_CODE { get; set; }

        public decimal? AFFA_ID{ get; set; }

    }
}
