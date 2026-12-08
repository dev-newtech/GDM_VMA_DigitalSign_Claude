using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Constants
{
    public class CST_Operateurs
    {
        public const string STI_ROLE_OPERATEUR = "operateur";

        //Type Operateur
        public const string STI_HYPERVISEUR_LIB = "Hyperviseur";
        public const string STI_SUPERVISEUR_LIB = "Superviseur";
        public const string STI_OPERATEUR_LIB = "Opérateur";
        public const string STI_HYPERVISEUR = "HPR";
        public const string STI_SUPERVISEUR = "SPR";
        public const string STI_OPERATEUR = "OPR";

        //Groupe d'opérateur
        public const string STI_ASSISTANTE_LIB = "Assistante";
        public const string STI_COMPTABLE_LIB = "Comptable";
        public const string STI_POURCENTAGE_LIB = "Pourcentage";
        public const string STI_ASSISTANTE = "A";
        public const string STI_COMPTABLE = "C";
        public const string STI_POURCENTAGE = "%";

        public const string STI_OPERATEUR_STATUT_ACTIF = "A";
        public const string STI_OPERATEUR_STATUT_SUPPRIME = "S";

    }
}
