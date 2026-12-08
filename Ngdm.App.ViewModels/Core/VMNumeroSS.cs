using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMNumeroSS
    {
        private const int _suffixLenth = 2;
        public string SS_PREFIX { get; set; } = string.Empty;
        public string SS_SUFFIX { get; set; } = string.Empty;
        public string NUM_SS
        {
            get
            {
                return SS_PREFIX + SS_SUFFIX;
            }
            set
            {
                if (string.IsNullOrEmpty(value) == false)
                {
                    if (value.Length > 1)
                    {
                        SS_PREFIX = value?.Substring(0, value.Length - _suffixLenth);
                        SS_SUFFIX = value?.Substring(value.Length - _suffixLenth);
                    }
                    else { SS_PREFIX = value; }
                }
            }
        }
    }
}
