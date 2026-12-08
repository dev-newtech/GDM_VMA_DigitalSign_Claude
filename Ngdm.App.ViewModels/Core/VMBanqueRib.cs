using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMBanqueRib
    {
        [DisplayName("Banque")]
        [StringLength(5)]
       // [DataType(DataType.d)] pas de datatype.int 
        [Range(0,99999, ErrorMessage = "Entrez un numéro de banque valid")]
        public string BANQUE { get; set; } = string.Empty;
        [StringLength(5)]
        [Range(0, 99999, ErrorMessage = "Entrez un numéro de guichet valid")]
        public string GUICHET { get; set; } = string.Empty;
        [StringLength(12)]
        public string COMPTE { get; set; } = string.Empty;
        [StringLength(2)]
        [Range(0, 99, ErrorMessage = "Entrez un numéro de clé valid")]
        public string CLE { get; set; } = string.Empty;
        [StringLength(28)]
        public string IBAN { get; set; } = string.Empty;

        /// <summary>
        /// MMA : Renvoi le IBAN Splité en n chaine de taille 4.
        /// </summary>
        public List<string> IBAN_DATA
        {
            get
            {
                if (string.IsNullOrEmpty(IBAN))
                    return new List<string>();

                return IBAN.Select((c, i) => new { c, i })
                        .GroupBy(x => x.i / 4)
                        .Select(g => string.Join("", g.Select(y => y.c)))
                        .ToList();
            }
            set
            {
                if (value == null || value.Any() == false)
                    IBAN = string.Empty;
                IBAN = string.Join("", value);
            }
        }

        /// <summary>
        /// MMA: Renvoi le RIB en tant que chaine de caractères.
        /// </summary>
        public string STRRIB
        {
            get {
                //
                if (string.IsNullOrEmpty(BANQUE))
                    return null;
                if (string.IsNullOrEmpty(GUICHET))
                    return null;
                if (string.IsNullOrEmpty(COMPTE))
                    return null;
                if (string.IsNullOrEmpty(CLE))
                    return null;
                return $"{BANQUE} {GUICHET} {COMPTE} {CLE}";
            }
        }
    }
}
