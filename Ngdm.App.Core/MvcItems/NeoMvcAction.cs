using Ngdm.App.Enums.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.MvcItems
{
    internal class NeoMvcAction
    {
        internal string ActionName;
        internal List<CST_Droits> ListDroit = null;
        internal NeoMvcAction(string actionName, params CST_Droits[] args)
        {
            ActionName = actionName;
            ListDroit = new List<CST_Droits>();
            foreach(CST_Droits droit in args)
            {
                ListDroit.Add(droit);
            }
        }

    }
}
