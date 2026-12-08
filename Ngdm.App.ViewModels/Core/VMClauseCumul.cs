using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMClauseCumul
    {
        public string NumCompteur { get; set; }
        public string TypeCompteur { get; set; }
        public string SousTypeCompteur { get; set; }
        public string Designation { get; set; }
        public DateTime? DecompteDate { get; set; }
        public decimal? DecompteEntrees { get; set; }
        public decimal? DecompteResultat { get; set; }
        public decimal? ClauseRemunerationCumulee { get; set; }
        public decimal? ClauseCommissionCumulee { get; set; }
        public DateTime? CompteurDate { get; set; }
        public decimal? CompteurEntrees { get; set; }
        public decimal? CompteurHertz { get; set; }
        public decimal? CompteurMontantHertz { get; set; }
        public decimal? CompteurNonHertz { get; set; }
        public decimal? CompteurMontantNonHertz { get; set; }
        public decimal? CompteurResultat { get; set; }
    }
}
