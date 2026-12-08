using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.Extensions;

namespace Ngdm.App.ViewModels.Core
{
    public class VMPwdReset
    {
        public decimal OPER_ID { get; set; }

        [Required]
        [DisplayName("Mot de passe Web")]
        [StringLength(16, MinimumLength = 6, ErrorMessage = "{0} : Saisir au moins 6 caractères.")]
        [DataType(DataType.Password)]
        public string UserPassword { get; set; }

        [Required]
        [DisplayName("Confirmation de mot de passe web")]
        [DataType(DataType.Password)]
        [Compare("UserPassword", ErrorMessage = "Le mot de passe et la confirmation ne sont pas identiques.")]
        [StringLength(16, MinimumLength = 6, ErrorMessage = "{0} : Saisir au moins 6 caractères.")]
        public string UserPasswordConfirm { get; set; }

        public bool UserPasswordDisplay { get; set; }
    }
}
