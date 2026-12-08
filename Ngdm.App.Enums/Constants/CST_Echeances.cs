using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Constants
{
    public class CST_Echeances
    {
        //Constante d'echeance
        public const string STI_ECHE_FILTRE_STANDARD = "";
        public const string STI_ECHE_FILTRE_RECHERCHE = "Recherche";
        public const string STI_ECHE_FILTRE_OEUVRE = "Oeuvre";

        public const string STI_ECHE_FILTRE_STANDARD_LIB = "Standard";
        public const string STI_ECHE_FILTRE_RECHERCHE_LIB = "Recherche";
        public const string STI_ECHE_FILTRE_OEUVRE_LIB = "Oeuvre";

        public const string STI_ECHE_ENCAISSE = "Encaisse";
        public const string STI_ECHE_ESCOMPT_CERTAIN = "Escompte Certain";
        public const string STI_ECHE_ESCOMPT_POSSIBLE = "Escompte possible";
        public const string STI_ECHE_FACTURE = "Facture";

        public const string STI_ECHE_ENCAISSE_LIB = "Encaissée";
        public const string STI_ECHE_ESCOMPT_CERTAIN_LIB = "Escomptée certaine";
        public const string STI_ECHE_ESCOMPT_POSSIBLE_LIB = "Escomptée possible";
        public const string STI_ECHE_FACTURE_LIB = "Facturée";

        public const string STI_ECHE_ECHU_SOLDE = "Echues soldées";
        public const string STI_ECHE_ECHU_NON_SOLDE = "Echues non soldées";
        public const string STI_ECHE_A_ECHOIR = "Echues a échoir";

        public const string STI_ECHE_ECHU_SOLDE_LIB = "Echéances échues soldées";
        public const string STI_ECHE_ECHU_NON_SOLDE_LIB = "Echéances échues non soldées";
        public const string STI_ECHE_A_ECHOIR_LIB = "Echéances à échoir";

        //Echeances

        public const string STI_ECHE_MINIMUM_GARANTI = "MG";
        public const string STI_ECHE_POURCENTAGE = "%";
        public const string STI_ECHE_VALOIR_POURCENTAGE = "V%";


        public const string STI_ECHE_MINIMUM_GARANTI_LIB = "Minimum Garanti";
        public const string STI_ECHE_POURCENTAGE_LIB = "Pourcentage";
        public const string STI_ECHE_VALOIR_POURCENTAGE_LIB = "Valoir Pourcentage";

        // Etat des colonnes de la liste
        public const string STI_ECHE_AFFICHAGE_COMMISION = "Commission";
        public const string STI_ECHE_REMUNERATION = "Rémunération";
        public const string STI_ECHE_TOUS = "Tous";


        //Echeance Relancable ?
        public const string STI_RELANCABLE = "R";
        public const string STI_RELANCABLE_LIB = "Relançable";
        public const string STI_NON_RELANCABLE = "N";
        public const string STI_NON_RELANCABLE_LIB = "Non Relançable";
        public const string STI_DOUTEUX = "D";
        public const string STI_DOUTEUX_LIB = "Douteux";
        public const string STI_ABANDON = "A";
        public const string STI_ABANDON_LIB = "Abandonnée";
        public const string STI_LITIGE = "L";
        public const string STI_LITIGE_LIB = "Litige";

        public const string ECHU_FACTURE_IMPAYE = "Echu facturé impayé";
        public const string ECHU_NON_FACTURE = "Echu non facturé";
        public const string NON_ECHU_FACTURE_IMPAYE = "Non échu facturé impayé";
        public const string NON_ECHU_NON_FACTURE = "Non échu non facturé";
    }
}
