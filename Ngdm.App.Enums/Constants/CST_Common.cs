using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Constants
{
    public class CST_Common
    {

        public const string STI_TOUS = "Tous";
        public const string STI_TOUT = "Tout";
        public const string STI_TOUTES = "Toutes";

        public const string STI_SANS = "Sans";
        public const string STI_AUTRE = "Autre";

        //constantes génériques
        public const string STI_OUI = "O";
        public const string STI_NON = "N";
        public const string STI_INC = "INC";
        public const string STI_DECES = "dc";

        //symbole du sens de tri
        public const string STI_SYMB_ASC = " [+]";
        public const string STI_SYMB_DESC = " [-]";

        // sens du tri des requetes
        public const string STI_ASC = " ASC";
        public const string STI_DESC = " DESC";

        // agent interne ou externe
        public const string STI_INTERNE = "I";
        public const string STI_EXTERNE = "E";

        // contratant Personne ou Société
        public const string STI_PERSONNE = "P";
        public const string STI_SOCIETE = "S";
        public const string STI_PERSONNE_LIBELLE = "Personne";
        public const string STI_SOCIETE_LIBELLE = "Société";

        // Constante Sexe  Pour Société votre constante STI_SOCIETE
        public const string STI_HOMME = "H";
        public const string STI_FEMME = "F";

        //constantes adresse
        public const string STI_ADRESSE_CORRESP = "COR";
        public const string STI_ADRESSE_FISCAL = "FIS";
        public const string STI_REPERT_CONTRACTANT = "CON";

        //Comptabilite
        public const string STI_COMPTABILITE_IMPORT = "1";
        public const string STI_COMPTABILITE_UNIVERS = "2";

        //Mode de comptabilisation
        public const string STI_COMPTABILISATION_ENGAGEMENT = "G";
        public const string STI_COMPTABILISATION_ENCAISSEMENT = "T";

        //Type de gestion Remuneration
        public const string STI_JAMAIS_FACTURE = "JF";
        public const string STI_OPTION_FACTURE = "FO";
        public const string STI_ASSUJETI_FACTURE = "FA";

        //Constante Trimestre
        public const string STI_PREM_TRIM = "Janvier-Mars";
        public const string STI_DEUX_TRIM = "Avril-Juin";
        public const string STI_TROIS_TRIM = "Juillet-Septembre";
        public const string STI_QUATR_TRIM = "Octobre-Décembre";

        //Constante Mois
        public const string STI_MOIS_01 = "Janvier";
        public const string STI_MOIS_02 = "Février";
        public const string STI_MOIS_03 = "Mars";
        public const string STI_MOIS_04 = "Avril";
        public const string STI_MOIS_05 = "Mai";
        public const string STI_MOIS_06 = "Juin";
        public const string STI_MOIS_07 = "Juillet";
        public const string STI_MOIS_08 = "Août";
        public const string STI_MOIS_09 = "Septembre";
        public const string STI_MOIS_10 = "Octobre";
        public const string STI_MOIS_11 = "Novembre";
        public const string STI_MOIS_12 = "Décembre";

        //type de journal
        public const string STI_JOURNAL_BANQUE = "JBQ";
        public const string STI_JOURNAL_FACTURE_AVOIR = "JFA";
        public const string STI_JOURNAL_PROVISION = "JPR";
        public const string STI_JOURNAL_OD = "JOD";

        // chèques (place)
        public const string STI_SUR_PLACE = "S";
        public const string STI_HORS_PLACE = "H";

        //Sens Société
        public const string STI_CREDIT = "C";
        public const string STI_DEBIT = "D";

        //Classes
        public const string STI_AJUSTEMENT = "AJT";
        public const string STI_BRUT = "BRT";
        public const string STI_RETENUE = "RET";
        public const string STI_IMPOSABLE = "IMP";
        public const string STI_NET = "NET";

        public const string STI_FACT_COMMISSION = "COM";
        public const string STI_FACT_COMMISSION_LIB = "Commission";
        public const string STI_FACT_TALENT = "TAL";
        public const string STI_FACT_TALENT_LIB = "Talent";
        public const string STI_OD = "OD";

        // Exclusion mutuelle
        public const string STI_LECTEUR = "L";
        public const string STI_REDACTEUR = "R";
        public const string STI_RES_ECRITURE = "Mutex_Ecriture";
        public const string STI_BATCH_FACTURE = "Mutex_Fact";
        public const string STI_BATCH_COMPTA = "Mutex_Compta";

        // écritures comptables
        public const string STI_RUPTURE_NOUVELLE = "N";
        public const string STI_RUPTURE_SUITE = "S";

        // taux tva talent par defaut
        public const double STI_TAUX_TVA_TALENT_DEFAUT = 5.5;

        //Annuaire
        public const string STI_MOT_CLE = "MOT_CLE";
        public const string STI_ENTREPRISE = "ENTREPRISE";

        // constantes a employer pour parametrer l'usage de frmRepertoire
        public const string STI_FRMREP_REPERTOIRE = "REPE";
        public const string STI_FRMREP_TYPE_ADRESSE = "TYAD";

        // constantes à utiliser pour la récupération des versions
        public const string STI_VERSION_GDM = "GDM";
        public const string STI_VERSION_GDC = "GDC";
        public const string STI_VERSION_GDA = "GDA";
        public const string STI_VERSION_ANNU = "ANNU";

        // code qualité payeur du contractant
        public const string STI_QUAL_PAYEUR_BON = "B";

        //Code Pays France
        public const string STI_FRANCE1 = "FRA";
        public const string STI_FRANCE2 = "FR";

        //les chaines
        public const string STI_CHAINE_HERTZIEN = "Hertzien";
        public const string STI_CHAINE_NON_HERTZIEN = "Non hertzien";

        // les statuts de clause
        public const string STI_STATUT_CLAUSE_EN_COURS = "COU";
        public const string STI_STATUT_CLAUSE_TERMINE = "TER";

        //le signe du résultat pour les pourcentages
        public const string STI_POSITIF = "P";
        public const string STI_NEGATIF = "N";

        // libellé pour une affaire prolongée
        public const string STI_PROLONGATION_LIBELLE = "Prolongation";

        // Mail
        public const string STI_SELECTIONNE = "X";
        public const string STI_NON_SELECTIONNE = "";

        public const string STI_PlageAlpha1 = "[A-K]";
        public const string STI_PlageAlpha2 = "[L-Q]";
        public const string STI_PlageAlpha3 = "[R-Z]";


        //const pour les valeurs initiales de compteurs
        public const int C_COMPTEUR_VALINIT_DEFAUT = 1;
        public const int C_COMPTEUR_VALINIT_CONTRACTANT = 100000;
        public const int C_COMPTEUR_VALINIT_AYANTDROIT = 1;
        public const int C_COMPTEUR_VALINIT_MVTF = 1;
        public const int C_COMPTEUR_VALINIT_ECRITURE = 1;
        public const int C_COMPTEUR_VALINIT_BORDEREAU = 1;
        public const string C_COMPTEUR_OEUVRE = "3";


        public const string STI_ABANDON = "A";
    }
}
