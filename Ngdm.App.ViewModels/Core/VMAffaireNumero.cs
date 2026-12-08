using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMAffaireNumero :ViewModelBase
    {

        [Required]
        [StringLength(5)]
        [Range(0, 99999, ErrorMessage = "Vous devez saisir le numéro de l'affaire ")]
        public int Numero { get; set; }
        [Required]
        [StringLength(2)]
        [Range(0, 12, ErrorMessage = "Vous devez saisir le mois de l'affaire ")]
        public int Mois { get; set; }
        [Required]
        [StringLength(4)]
        [Range(1900, 9999, ErrorMessage = "Vous devez saisir le année de l'affaire ")]
        public int Annee { get; set; }



    }
}
