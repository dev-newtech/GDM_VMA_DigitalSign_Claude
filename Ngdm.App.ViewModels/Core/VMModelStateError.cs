using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMModelStateError
    {
        public string FieldName { get; set; }
        public string FieldError { get; set; }

        public bool IsValid
        {
            get
            {
                return string.IsNullOrEmpty(FieldError);
            }
        }
    }
}
