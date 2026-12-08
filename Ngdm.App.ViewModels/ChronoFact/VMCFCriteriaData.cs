using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.ChronoFact
{
    public class VMCFCriteriaData : ViewModelBase
    {
        public string Type_Facture_Data { get; set; }
        public string Annee_Data { get; set; }
        public string Mois_Data { get; set; }
        public string Categorie_Data { get; set; }
        public string ItemFilter_Data { get; set; }
        public string Affa_Id_Data { get; set; }
        public string TypeEch_Data { get; set; }
        public bool Prologation_Data { get; set; }
        public bool Logo_Data { get; set; }
        public string FACO_NUME_DATA { get; set; }

        public string Reglee { get; set; } = "";

        public DateTime? Date_Debut_Data { get; set; }
        public DateTime? Date_Fin_Data { get; set; }

    }
}
