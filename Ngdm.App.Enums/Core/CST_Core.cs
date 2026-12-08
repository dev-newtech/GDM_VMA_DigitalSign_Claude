using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Core
{
    public class CST_Core
    {
        public const string SOCIETE_CODE_FIELD = "SOCI_CODE";

        public const string NEO_DROIT_ALL = "*";

        public const string NEO_MVC_MAIN_AREA = "MainApp";

        public const string NEO_PWD_PHRASE = "_hg7654%564!$32416&_+-/*sf12";

        public const string NEO_MSG_FIELD_LENGTH = "Max. {0} car. alphanumériques.";
        public const string NEO_MSG_REQUIRED = "{0} : Saisie obligatoire";
        public const string NEO_MSG_INVALID_DATE = "{0} : Date non valide";

        public const string REGEXP_MSG_EMAIL = "Saisir une adresse de messagerie valide";
        public const string REGEXP_MSG_NUMBER = "Saisir uniquement des car. numériques";
        public const string REGEXP_MSG_DROIT = "Format de chaîne de droit nom valide.";
        public const string REGEXP_MSG_PLAGE_DATE = "Plage de dates non valide.";
        public const string REGEXP_MSG_INVALID_YEAR = "Année non valide.";

        public const string REGEXP_TOKEN_EMAIL = "^[_A-Za-z0-9-]+(\\.[_A-Za-z0-9-]+)*@[A-Za-z0-9-]+(\\.[A-Za-z0-9-]+)*(\\.[A-Za-z]{2,4})$";
        public const string REGEXP_TOKEN_NUMBER = "[0-9]*[\\.,]?[0-9]+";
        public const string REGEXP_TOKEN_YEAR = @"^(19\d\d|20\d\d)$";

        public const string REGEXP_DROIT_ACCESS = @"(^\*{1}$)|(^\d{1,2}$)|^\d{1,2}(([-;]{1}\d{1,2})+)$";
        public const string REGEXP_DROIT_SOCIETE = @"(^\*{1}$)|^[0]{1,2}[1-9]{1}(([-;]{1}[0]{1,2}[1-9]{1})*)$";
        public const string REGEXP_PLAGE_DATE = @"(^([1-9]|[12]\d|3[01])$)|^([1-9]|[12]\d|3[01])(([-;]{1}([1-9]|[12]\d|3[01]))+)$";
        
        public const string NEO_ITEMSELECTION_LISTMODE_PRIFEX = "Selector_";
        public const string NEO_ITEMSELECTION_CONFIG_ERROR = "Erreur de configuration DataItemSelector Mode : {0}";
        public const string NEO_ITEMSELECTION_LISTMODE_NOT_SUPPORTED  = "LISTMODE_NOT_SUPPORTED : Le mode {0} est invalide pour la navigation par sélection";
        public const string NEO_ITEMSELECTION_MISSING_DATAMEMBER = "MISSING_DATAMEMBER : la champs clé source pour la DataBinding est absent.";
        public const string NEO_ITEMSELECTION_MISSING_DATATEXT = "MISSING_DATATEXT : le champs texte source pour la DataBinding est absent.";
        public const string NEO_ITEMSELECTION_MISSING_DATA_SELECTION_MEMBER = "MISSING_DATA_SELECTION_MEMBER : la champs clé de sélection pour la DataBinding est absent.";
        public const string NEO_ITEMSELECTION_MISSING_DATA_SELECTION_TEXT = "MISSING_DATA_SELECTION_TEXT : la champs texte de sélection pour la DataBinding est absent.";

        public const int NEO_MIN_DATE_YEAR = 1900;

        public const string NEO_SQL_DATE_FORMAT = "dd-MM-yyyy HH:mm:ss";
        public const string NEO_MONTH_YEAR_DATE_FORMAT = "MMM yyyy";
        public const string NEO_SHORT_DATE_FORMAT = "dd/MM/yyyy";
        public const string NEO_DATE_TIME_FORMAT = "dd/MM/yyyy HH:mm:ss";
        public const string NEO_SHORT_DATE_BATCH_FORMAT = "dd/MM/yyyy";
        public const string NEO_SHORT_DATE_FILE_NAME_FORMAT = "yyyyMMddHHmmss";
        public const string NEO_YEAR_DATE_FORMAT = "yyyy";
        public const string NEO_MONTH_DATE_FORMAT = "MM";
        public const string NEO_MONTH_NAME_DATE_FORMAT = "MMMM";
        public const int C_COMPTEUR_VALINIT_DEFAUT=1;
        public const string NEO_SQL_DATE_FORMAT_HH_MM_SS = "HH:mm:ss";

        public const string NEO_BTN_MISSING_TEXT = "BTN_MISSING_TEXT";
    }
}
