using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMContrat : ViewModelBase
    {
        public bool IsNewContrat {
            get
            {
                return COTR_ID == 0;
            }
        }
        public Nullable<decimal> TALE_ID { get; set; }
        public decimal? AGEN_ID { get; set; }
        public string TALE_PSEU_NOM { get; set; }
        public string TALE_PSEU_PREN { get; set; }
        public string ACTI_CODE { get; set; }
        public string AFFA_LIBE { get; set; }
        public string CATE_OEUV_CODE { get; set; }
        public string CONT_NOM { get; set; }
        /**********************************/
        public string COTY_LIBE { get; set; }
        public bool isDocAttachedTpContrat { get; set; }
        public string STTU_LIBE { get; set; }
        public string MOCO_NOM { get; set; }
        public string cheminFichierLocal { get; set; }
        public string contratAction { get; set; }
        public bool FICHIER_CONTRAT_EXIST { get; set; }
        public string Doc_Virtual_Path { get; set; }

        public bool COTR_IS_SELECTED { get; set; }
    }
}
