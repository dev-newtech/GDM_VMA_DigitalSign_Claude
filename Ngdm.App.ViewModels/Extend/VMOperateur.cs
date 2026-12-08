using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMOperateur
    {
        public string OperateurFullName => $"{OPER_PREN} {OPER_NOM}";
    }
}
