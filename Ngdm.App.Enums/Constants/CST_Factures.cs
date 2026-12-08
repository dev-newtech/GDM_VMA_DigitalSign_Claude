using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Constants
{
    public class CST_Factures
    {
        // Token de marquage d'un numéro facture
        public const char STI_FACTURE_REF_ASTERIX = '*';

        //Type de facture
        public const string STI_FACTURE_COMMISSION = "COM";
        public const string STI_FACTURE_TALENT = "TAL";

        public const string STI_FACTURE = "FAC";
        public const string STI_AVOIR = "AVO";
        public const string STI_APPEL_ECHEANCE = "AE";
        public const string STI_ANNULATION_APPEL_ECHEANCE = "AAE";

        public const string STI_DEMANDE_FACTURE = "DFA";
        public const string STI_DEMANDE_AVOIR = "DAV";
        public const string STI_DEMANDE_APPEL_ECHEANCE = "DAE";
        public const string STI_DEMANDE_ANNULATION_APPEL_ECHEANCE = "DAA";

        public const string STI_CERTAIN = "C";
        public const string STI_INCERTAIN = "I";

        //Type de réglement
        public const string STI_CHEQUE = "C";
        public const string STI_VIREMENT = "V";

        public const string STI_CHEQUE_LIB = "Chèque";
        public const string STI_VIREMENT_LIB = "Virement";

    }
}
