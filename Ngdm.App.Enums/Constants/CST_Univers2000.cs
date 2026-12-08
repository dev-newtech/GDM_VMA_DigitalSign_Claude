using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Constants
{
    public class CST_Univers2000
    {

        // paramètres pour le shell du logiciel compta univers 2000
        public const string paramDLL = "CGCALLU2";
        //public const string paramFicImport = "import.rot";
        public const string paramSortie = "*PREV"; //Pour Univers 2000 -> "VIDEO" & Pour Univers II -> "*prev"
        public const string paramComptabilisation = "N";
        public const string paramVersion = "4";
    }
}
