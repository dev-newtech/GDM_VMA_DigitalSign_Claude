using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Core
{
    public class CST_Kendo
    {
        /* Kendo Display CONSTANTS*/

        // Kendo default grid height
        // Correction hauteur des grid kendo (la référence est 480 
        // et a été proposée suite à la résolution de 1366*768 des 
        // postes clients de Artmedia et NBA)
        public const int NEO_DefaultGridHeight = 480;
        public const int NEO_DefaultGridOffsetScroll = 130;
        public const int NEO_DefaultGridSelectorHeight = 420;

        // Taille de Page de grille affichée en mode nomal
        public const int NEO_DefaultGridPageSize = 20;
        public const int NEO_DefaultSubGridPageSize = 5;
        public const int NEO_DefaultSubGridHeight = 280;
        // Taille de Page de grille affichée dans une popup
        public const int NEO_DefaultGridSmallPageSize = 10;

        // On opte par défaut pour une pagination, grouping, filtring, sorting, aggregating côté client
        // beaucoup plus performant que côté serveur
        // en plus le dsRequest dans les method read rentre côté
        // controlleur et on l'utilise pas du tout
        // on se cntente de le ré-envoyer au client (js) qui va fait l'opération dur l'objet 
        // grid.dataSource côté navigateur donc c'est une perte de tempos énorme
        public const bool NEO_DefaultGridServerOperation = true;
        // Les grid popup et subgrid ont en général des données moins volumineuses
        // donc risque trés faible d'exception  maxJsonLength exceeded
        public const bool NEO_DefaultGridPopupServerOperation = false;

        public const int NEO_DefaultGridPopupHeight = 500;
        public const int NEO_DefaultGridPopupWidth = 600;

        // Kendo default paging texts
        public const string NEO_GridPagingDisplay = "{0} à {1} parmis {2} ";
        public const string NEO_GridPagingEmpty = "Aucun(e) {0}";
        public const string NEO_GridPagingFirst = "Première page";
        public const string NEO_GridPagingLast = "Dernière page";
        public const string NEO_GridPagingNext = "Page suivante";
        public const string NEO_GridPagingPrevious = "Page précédente";
        public const string NEO_GridPagingRefresh = "Cliquez pour rafraîchir";

        // Kendo default grid delete confirmation text
        public const string NEO_GridConfirmDeleteMessage = "{0} : Confirmer la suppression ? ";




    }
}
