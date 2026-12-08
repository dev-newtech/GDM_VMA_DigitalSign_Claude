using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    /// <summary>
    /// Utilisée dans les opérations de save avec forçage (Affaire, ..)
    /// </summary>
    public class VMDataRule
    {
        public VMDataRule()
        {
        }
        public VMDataRule(string message) : this()
        {
            _message = message;
        }
        public bool IsValid
        {
            get
            {
                return string.IsNullOrEmpty(Message);
            }
        }
        private string _message;
        public string Message
        {
            get
            {
                return _message;
            }
            set
            {
                _message = value;
            }
        }

        /// <summary>
        ///  Pour forçage oui / non
        /// </summary>
        public bool Ignore { get; set; }

    }
}
