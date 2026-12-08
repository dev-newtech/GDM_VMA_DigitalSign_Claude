using Ngdm.App.Extensions;

namespace Ngdm.App.ViewModels
{
    public partial class VMTVA_Talent
    {
        public string TTVA_LIBE_TTVA_TAUX
        {
            get
            {
                return $"{TTVA_LIBE} {TTVA_TAUX.ToIntValue()} %";
            }
        }
    }
}
