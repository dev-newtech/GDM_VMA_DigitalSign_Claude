using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMLettreDeCompteur
    {
        public decimal? OEUV_ID { get; set; }
        [StringLength(100)]
        public string OEUV_TITR { get; set; }
        //CONT_NOM  <=> paramNomRaisonSociale
        public string paramNomRaisonSociale { get; set; }
        /* ADRE_ADR1,ADRE_ADR2,ADRE_ADR3 <=> Adresse */
        public string paramAdresseLigne1 { get; set; }
        public string paramAdresseLigne2 { get; set; }
        public string paramAdresseLigne3 { get; set; }
        [StringLength(8)]
        public string paramCodePostal { get; set; }
        [StringLength(30)]
        public string paramBureauDistributeur { get; set; }
        public string paramPays { get; set; }
        // ADRE_CORR <=> paramDestinataire
        public string paramDestinataire { get; set; }
        public VMType_Compteur selectedTypeClause { get; set; }

        //public string paramLieu { get; set; }
        //public DateTime paramDate { get; set; }
        //selectedCompteur
        public VMSelectItem selectedCompteur  { get; set; }
        public VMSelectItem selectedTalent { get; set; }
        //paramListeDesTalents
        //paramNumTexte
        //paramListeDesPassages

    }
}
