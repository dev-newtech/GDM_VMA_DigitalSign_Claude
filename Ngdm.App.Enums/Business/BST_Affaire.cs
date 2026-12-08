using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Business
{
    public class BST_Affaires
    {
        // Etat de l'affaire
        public const string STI_AFFAIRE_TERMINEE = "Terminées";
        public const string STI_AFFAIRE_EN_COURS = "En cours";
        public const string STI_AFFAIRE_TOUTES = "Toutes";
       //Affaire Societe
        public const string STI_AFFAIRE_SOCIETE_S001 = "001";
        public const string STI_AFFAIRE_SOCIETE_S002 = "002";
        public const string STI_AFFAIRE_SOCIETE_S003 = "003";
        public const string STI_AFFAIRE_SOCIETE_S004 = "004";
        public const string STI_AFFAIRE_SOCIETE_S006 = "006";
        //Affaire filtre Selection
        public const string STI_AFFAIRE_FILTRE_Standard = " Standard";
        public const string STI_AFFAIRE_FILTRE_Contractant = " Par Contractant";
        public const string STI_AFFAIRE_FILTRE_Talent = " Par Talent";
        public const string STI_AFFAIRE_FILTRE_Comptable = " Par Comptable";
        public const string STI_AFFAIRE_FILTRE_Relations_Extérieures = " Par Relations extérieures";
        public const string STI_AFFAIRE_FILTRE_Catégorie = " Par Catégorie";
        public const string STI_AFFAIRE_FILTRE_Pctg = " Affaire avec %";
        public const string STI_AFFAIRE_FILTRE_Commissionnement = " Commissionnement";
        public const string STI_AFFAIRE_FILTRE_Recherche = " Recherche";
    }

}
