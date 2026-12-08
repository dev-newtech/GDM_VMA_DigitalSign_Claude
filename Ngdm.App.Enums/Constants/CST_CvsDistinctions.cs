using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Constants
{
    public class CST_CvsDistinctions
    {

        //Cv Reference Distinction
        public const string STI_CV_TALENT = "TAL";
        public const string STI_CV_OEUVRE = "OEU";
        public const string STI_DIST_PERSO = "P";
        public const string STI_DIST_ROLE = "R";
        public const string STI_DIST_OEUVRE = "O";

        public const string STI_CHAP_AUTEUR = "AUT";
        public const string STI_CHAP_REALISATEUR = "REA";
        public const string STI_CHAP_METTEUR_EN_SCENE = "MET";
        public const string STI_CHAP_ARTISTE = "ART";
        public const string STI_CHAP_PARCOURS = "PAR";
        public const string STI_CHAP_RENSEIGNEMENT_COMP = "REN";
        public const string STI_CHAP_DISTINCTIONS_PER = "DIS";
        public const string STI_CHAP_RECIT_LIVRE_AUDIO = "RLA";

        public const string STI_SECT_CINEMA = "CIN";
        public const string STI_SECT_THEATRE = "THE";
        public const string STI_SECT_TV = "TV";
        public const string STI_SECT_LITTERATURE = "LIT";
        public const string STI_SECT_RADIO = "RAD";

        //Mise en forme CV
        public const string STI_BALISE_OUV_ANNEE = "<span class='annee'>";
        public const string STI_BALISE_OUV_PRIX = "<span class='prix'>";
        public const string STI_BALISE_FER_ANNEE = "</span>";
        public const string STI_BALISE_FER_PRIX = "</span>";

        //Choix origine référence CV
        public const string STI_RECV_AFFAIRE_LIBE = "Affaire";
        public const string STI_RECV_OEUVRE_LIBE = "Oeuvre";
        public const string STI_RECV_SAISIE_LIBE = "Saisie";
        public const string STI_RECV_AFFAIRE_CODE = "A";
        public const string STI_RECV_OEUVRE_CODE = "O";
        public const string STI_RECV_SAISIE_CODE = "S";
    }
}
