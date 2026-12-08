using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Queries
{
    /// <summary>
    /// Résultat de la requête SELECT sur Idx_Adresse avec jointure avec Talent, Contractant & Adresse.
    /// Source http://www.binaryintellect.net/articles/fbc96859-8a31-4735-baeb-7adcbc521b30.aspx
    /// </summary>
    public class QR_Idx_Adresse
    {
        public string IDX_ADRE_MOT { get; set; }
        //ADRE_CP
        public string ADRE_CP { get; set; }
        //ADRE_VILL
        public string ADRE_VILL { get; set; }
        //IDX_ADRE_ID
        public Nullable<decimal> IDX_ADRE_ID { get; set; }
        //CONT_ID
        public Nullable<decimal> CONT_ID { get; set; }
        //TALE_ID
        public Nullable<decimal> TALE_ID { get; set; }
        public string IDX_ADRE_CODE { get; set; }
        //TYPE_ADRE_CODE
        public string TYPE_ADRE_CODE { get; set; }
    }
}
