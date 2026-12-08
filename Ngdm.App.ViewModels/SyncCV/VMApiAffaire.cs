using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.SyncCV
{
    public class VMApiAffaire
    {
        public Int64 gdm_id { get; set; }
        public string titre { get; set; }
        public int annee { get; set; }
        public string secteur { get; set; }
        public string secteur_libelle { get; set; }
        public string categorie { get; set; }
        public string categorie_libelle { get; set; }
        public string activite_code { get; set; }
        public string activite_libelle { get; set; }
        public string oeuv_text_libr { get; set; }
        public string chaine { get; set; }
        public VMApiPOI POI { get; set; }
    }
}
