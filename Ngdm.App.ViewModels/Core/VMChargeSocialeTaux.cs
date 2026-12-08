using System;

namespace Ngdm.App.ViewModels.Core
{
    public partial class VMChargeSocialeTaux : ViewModelBase
    {
        public VMChargeSocialeTaux()
        {
        }

        public decimal? CSGDRSociTaux { get; set; }
        public decimal? CSGDR_POUR_BRUT { get; set; }
        public decimal? CSGRSociTaux { get; set; }
        public decimal? CSGR_POUR_BRUT { get; set; }
        public decimal? CRDSRSociTaux { get; set; }
        public decimal? CRDSR_POUR_BRUT { get; set; }
        public decimal? PSCARSociTaux { get; set; }
        public decimal? PSCAR_POUR_BRUT { get; set; }
    }
}
