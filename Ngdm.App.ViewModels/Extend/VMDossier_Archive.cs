using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMDossier_Archive
    {
        public string DOSS_RANG_STAT_NEW
        {
            get
            {
                if (string.IsNullOrEmpty(DOSS_RANG_STAT))
                    return "NO"; //signefi ni N ni O
                return DOSS_RANG_STAT;
            }
            set
            {
                if (string.IsNullOrEmpty(value) || value == "NO")
                {
                    DOSS_RANG_STAT = "";
                }
                else
                {
                    DOSS_RANG_STAT = value;
                }
            }
        }
        public string DOSS_RANG_ARCH_STAT
        {
            get
            {
                if (this.DOSS_RANG_STAT == "O")
                    return "RANGE";
                else if (this.DOSS_ARCH_STAT == "O")
                    return "ARCHIVE";
                else
                    return "ENCOURS";
            }
        }

        public bool IsNewDoss_Archive
        {
            get
            {
                return DOSS_ID == 0;
            }
        }
        public string CART_CODE { get; set; }
        /// <summary>
        /// champs calculé depuis la requete liste 
        /// sert pour l'affichage de la liste 
        /// </summary>
        public string titre_Oeuv { get; set; }

      //  public string cont_Nom { get; set; }

        public string rangement { get; set; }

        public string rang_Armo_Boit { get; set; }
        public string doss_Hors_Seq { get; set; }


        /************************************/

        public string TALE_ARCH_NOM { get; set; }
        public string TALE_ARCH_PREN { get; set; }
        public string DossierArchiveAction { get; set; }
        public bool DOSS_HS_BOOL { get; set; }


        public VMBoiteArchive BoiteArchive { get; set; }
        public VMCartonArchive CartonArchive { get; set; }

        public string AllComments { get; set; }

        //pour le champs Date dernier decompte dossier archive Decompte
        public DateTime? DateDernierDecompte { get; set; }


    }
}

