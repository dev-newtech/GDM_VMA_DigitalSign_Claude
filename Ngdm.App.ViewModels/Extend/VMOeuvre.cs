using Ngdm.App.Enums.Constants;
using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMOeuvre
    {
        public bool IsNewOeuvre
        {
            get
            {
                return OEUV_ID == 0;
            }
        }
        public bool IsFilmTV
        {
            get
            {
                return CATE_OEUV_CODE == CST_Oeuvres.STI_FITV;
            }
        }
        public bool IsOeuvreRegroupee
        {
            get
            {
                return OEUV_REGR != null && OEUV_REGR != 0;
            }
        }
        public bool UserHasDroitMuter { get; set; }

        public bool IsOeuvreDansAffaire { get; set; }

        public bool InsertHistoTitre { get; set; }
        public bool InsertHistoProducteur { get; set; }

        /// <summary>
        /// Nom du producteur initial 
        /// </summary>
        public string OEUV_PROD_INIT_NOM { get; set; }
        /// <summary>
        /// Nom du producteur courant
        /// </summary>
        public string OEUV_PROD_DROI_NOM { get; set; }

        // Pour pouvoir écrire dans l'historique l'ancien producteur courant
        public decimal? OEUV_PROD_DROI_OLD { get; set; }
        // Pour pouvoir rensigner un un nouveau producteur courant
        public decimal? OEUV_PROD_DROI_NEW { get; set; }
        public string OEUV_PROD_DROI_NEW_NOM { get; set; }
        // Pour pouvoir écrire dans l'historique l'ancien titre
        public string OEUV_TITR_OLD { get; set; }
        // Pour pouvoir rensigner un nouveau titre
        public string OEUV_TITR_NEW { get; set; }


        public string OEUV_REGR_TITRE { get; set; }

        #region IntrefaceTextDynamic
        public string LabelProducteur
        {
            get
            {
                string returnValue = "";

                switch (OEUV_TYPE)
                {
                    case CST_Oeuvres.STI_CODE_LIVRE:
                        returnValue = "Editeur";
                        break;
                    default:
                        returnValue = "Producteur";
                        break;
                }
                return returnValue;
            }
        }
        public string LabelProducteurNouveau
        {
            get
            {
                string returnValue = "";

                switch (OEUV_TYPE)
                {
                    case CST_Oeuvres.STI_CODE_LIVRE:
                        returnValue = "Nouvel Editeur";
                        break;
                    default:
                        returnValue = "Nouveau Producteur";
                        break;
                }
                return returnValue;
            }
        }
        #endregion

        public bool OEUV_PILO_BOOL { get; set; }

        public bool OEUV_SUPP_BOOL { get; set; }
        //Pour pouvoir recuperer le dossier des document archive financement
        public VMDossier_Archive_Financement Dossier_Archive_Financement { get; set; }
    }
}
