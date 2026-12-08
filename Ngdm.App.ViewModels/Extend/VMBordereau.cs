
namespace Ngdm.App.ViewModels
{
    public partial class VMBordereau
    {
        public string COUT_LIBE { get; set; }
        public bool IsNewBordereau
        {
            get
            {
                return BORD_ID == 0;
            }
        }
    }
}
