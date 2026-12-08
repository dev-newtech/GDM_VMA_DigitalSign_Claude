using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Base
{
    /// <summary>
    /// Méthode utilisées par le batch diffusion TV
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    
    public class BatchMethodAttribute : Attribute
    {
        public string STIClass { get; set; }
        public string Vb6Function { get; set; }

    }

    /// <summary>
    /// Méthode utilisées par l'interface STI(Stat + Compta)
    /// </summary>
    public class StiMethodAttribute : Attribute
    {
        public string STIClass { get; set; }
        public string Vb6Function { get; set; }

    }
}
