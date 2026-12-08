using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMMandat
    {
        public string TALE_PSEU_NOM { get; set; }
        public string TALE_PSEU_PREN { get; set; }
        public string AGEN_CODE { get; set; }
        public string Agent { get; set; }
        public string TALE_REPR { get; set; }
        public DateTime? TALE_DATE_CREA { get; set; }
        public bool MAND_TACI_RECO_BOOL { get; set; }
        public string STATUT { get; set; }
        public string SOCIETE_CODE { get; set; }
        public EnumMandatAction MandatAction { get; set; }
        public string MOCO_NOM { get; set; }

        public string TALE_DCD { get; set; }
        public string TALE_DCD_BOOL { get; set; }
        public decimal? szIdAnnexe1 { get; set; }
        public DateTime? TALE_DATE_DECE { get; set; }
        public DateTime? Date_Butoir { get; set; }
        public DateTime? DateTrMdt { get; set; }
        public DateTime? Date_Prochaine_Fin { get; set; }

        public bool FICHIER_CONTRAT_EXIST { get; set; }
        public string Doc_Virtual_Path { get; set; }


    }
}
