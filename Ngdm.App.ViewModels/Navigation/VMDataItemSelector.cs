using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Ngdm.App.ViewModels.Navigation
{
    public class VMDataItemSelector
    {
        public VMDataItemSelector(EnumListMode targetListMode)
        {
            TargetListMode = targetListMode;
            Bindings = new VMDataItemSelectorBinding(targetListMode);
        }

        public string OnChangeHandler { get; set; }

        public EnumListMode TargetListMode { get; set; }

        /// <summary>
        /// Authoriser oui / non le click sur le bouton pickerDataItem "..."
        /// </summary>
        public bool SelectionDisabled { get; set; }

        /// <summary>
        /// Afficher oui ou non la zone de texte libellé de l'item sélectionnée
        /// à droite du bouton pickerDataItem  "..."
        /// </summary>
        public EnumDataItemPickerLayout Layout { get; set; }

        private bool ShowSelectionText
        {
            get
            {
                bool showText = false;
                switch (Layout)
                {
                    // 1 row avec DataMember, btn et DataText
                    case EnumDataItemPickerLayout.Default:
                        showText = true;
                        break;

                    // 1 row avec DataMember, btn et DataText avec libelle Long
                    case EnumDataItemPickerLayout.DefaultLong:
                        showText = true;
                        break;
                    // 1 row avec uniquement DataMember, btn
                    case EnumDataItemPickerLayout.OnlyId:
                        showText = false;
                        break;
                    // 1 row avec uniquement DataMember, btn et 1 row en-dessous avec DataText
                    case EnumDataItemPickerLayout.TowRows:
                        showText = true;
                        break;
                }
                return showText;
            }
        }

        /// <summary>
        /// Titre de la popup de sélection
        /// </summary>
        public string PopupTitle { get; set; }

        /// <summary>
        /// Largeur de la popup de sélection 
        /// </summary>
        public string PopupWidth { get; set; }

        /// <summary>
        /// Hauteur de la popup de sélection
        /// </summary>
        public string PopupHeight { get; set; }

        /// <summary>
        /// Binding Source <> Sélection pour le retour
        /// (C'est à dire au click sur le bouton "Sélectionner" de la popup
        /// </summary>
        public VMDataItemSelectorBinding Bindings { get; set; }

        /// <summary>
        /// Evènement clik du bouton de sélection : Doit être implémenté dans navigation.js
        /// </summary>
        public string SelectorBtnJSHandler
        {
            get
            {
                string serviceName = TargetListMode.ToString();
                return $"ListDataItem_Picker('{serviceName}', '{PopupTitle}', '{PopupWidth}', '{PopupHeight}', {SelectionDisabled.ToStringJsBoolean()}, {ShowSelectionText.ToStringJsBoolean()}, '{Bindings.ToString()}')";
            }
        }

        public string LabelText
        {
            get
            {
                string labelText = "";
                switch (TargetListMode)
                {

                    case EnumListMode.Selector_TalentAffaire:
                        labelText = "Talent";
                        break;

                    case EnumListMode.Selector_OeuvreTalentDistinction:
                    case EnumListMode.Selector_OeuvreAffaire:
                        labelText = "Oeuvre";
                        break;
                    case EnumListMode.Selector_AyantDroitTalent:
                        labelText = "ID ayant-droit ";
                        break;
                    case EnumListMode.Selector_AffairePlanning:
                        labelText = ""; // Pas de libellé 
                        break;
                    case EnumListMode.Selector_AffaireTalentCV:
                        labelText = "Code affaire ";
                        break;
                    case EnumListMode.Selector_OeuvreTalentCV:
                        labelText = "ID Oeuvre ";
                        break;
                    case EnumListMode.Selector_ContractantRegroupement:
                        labelText = "Contr. de regroup";
                        break;
                    case EnumListMode.Selector_ContractantTransfert:
                        labelText = "Contr. de transfert";
                        break;
                    case EnumListMode.Selector_ContractantCourantAffaire:
                        labelText = "Contractant courant ";
                        break;
                    case EnumListMode.Selector_ContractantCourantNewAffaire:
                        labelText = "Nouveau contractant courant ";
                        break;
                    case EnumListMode.Selector_ContractantSubAffaire:
                        labelText = "Contractant surborgé";
                        break;
                    case EnumListMode.Selector_OeuvreRegroupement:
                        labelText = "Code regroup.";
                        break;
                    case EnumListMode.Selector_AffaireOrigAffaire:
                        labelText = "Affaire origine";
                        break;
                    case EnumListMode.Selector_ContractantSACDAffaire:
                        labelText = "Contractant tiers payeur  SACD (géneration automatique des échéances)  ";
                        break;
                    case EnumListMode.Selector_ContractantInitialOeuvre:
                        labelText = "Producteur initial";
                        break;
                    case EnumListMode.Selector_ContractantCourantOeuvre:
                        labelText = "Nouveau producteur";
                        break;
                    case EnumListMode.Selector_AyanDroiMvtFond:
                        labelText = "Liste des ayanss droit";
                        break;
                    case EnumListMode.Selector_ContractantMvtFond:
                        labelText = "Liste des Contractant";
                        break;
                    case EnumListMode.Selector_TaleMvtFond:
                        labelText = "Liste des TALENTS";
                        break;
                }
                return labelText;
            }
        }
        public string ConfigErrorHeader
        {
            get
            {
                return string.Format(CST_Core.NEO_ITEMSELECTION_CONFIG_ERROR, TargetListMode);
            }
        }

        public string ConfigError
        {
            get
            {
                string configError = "";

                // Validation du list Mode
                if (TargetListMode.ToString().StartsWith(CST_Core.NEO_ITEMSELECTION_LISTMODE_PRIFEX) == false)
                {
                    configError += CST_Core.NEO_ITEMSELECTION_LISTMODE_NOT_SUPPORTED + "<br>";
                }

                // Validation du binding source Value
                if (string.IsNullOrEmpty(Bindings.DataMember))
                {
                    configError += CST_Core.NEO_ITEMSELECTION_MISSING_DATAMEMBER + "<br>";
                }
                // Validation du binding source Text
                if (ShowSelectionText && string.IsNullOrEmpty(Bindings.DataText))
                {
                    configError += CST_Core.NEO_ITEMSELECTION_MISSING_DATATEXT + "<br>";
                }

                // Validation du binding selection Value
                if (string.IsNullOrEmpty(Bindings.DataSelectionMember))
                {
                    configError += CST_Core.NEO_ITEMSELECTION_MISSING_DATA_SELECTION_MEMBER + "<br>";
                }
                // Validation du binding selection Text
                if (ShowSelectionText && string.IsNullOrEmpty(Bindings.DataSelectionText))
                {
                    configError += CST_Core.NEO_ITEMSELECTION_MISSING_DATA_SELECTION_TEXT;
                }
                return string.Format(configError, TargetListMode.ToString());
            }
        }

        public bool IsConfigurationValid
        {
            get
            {
                return string.IsNullOrEmpty(ConfigError);
            }
        }

    }
    public class VMDataItemService
    {

        public string ServiceName { get; set; }

        /// <summary>
        /// Pour renvoyer les bindings vers JavaScript
        /// </summary>
        /// <returns></returns>
        public new string ToString()
        {
            var serializer = new JavaScriptSerializer();
            return serializer.Serialize(this);
        }
    }


    public class VMDataItemSelectorBinding
    {
        public VMDataItemSelectorBinding(EnumListMode targetListMode)
        {
            _targetListMode = targetListMode;
        }

        private EnumListMode _targetListMode { get; set; }

        /// <summary>
        /// Détermine le sélector alimente quelle proriété Value (Code) du ViewModel de l'écran appelant
        /// </summary>
        public string DataMember
        {
            get
            {
                string dataMember = "";
                switch (_targetListMode)
                {
                    case EnumListMode.Selector_OeuvreTalentDistinction:
                    case EnumListMode.Selector_OeuvreAffaire:
                        dataMember = "OEUV_ID";
                        break;
                    case EnumListMode.Selector_AyantDroitTalent:
                        dataMember = "AYAN_ID";
                        break;
                    case EnumListMode.Selector_AffairePlanning:
                    case EnumListMode.Selector_AffaireTalentCV:
                        dataMember = "AFFA_ID";
                        break;
                    case EnumListMode.Selector_OeuvreTalentCV:
                        dataMember = "OEUV_ID";
                        break;

                    case EnumListMode.Selector_ContractantRegroupement:
                        dataMember = "CONT_STAT";
                        break;
                    case EnumListMode.Selector_ContractantTransfert:
                        dataMember = "CONT_TRAN";
                        break;
                    case EnumListMode.Selector_AffaireOrigAffaire:
                        dataMember = "AFFA_ORIG";
                        break;
                    case EnumListMode.Selector_TalentAffaire:
                        dataMember = "TALE_ID";
                        break;
                    case EnumListMode.Selector_ContractantCourantAffaire:
                        dataMember = "AFFA_CONT_COUR_ID";
                        break;
                    case EnumListMode.Selector_ContractantCourantNewAffaire:
                        dataMember = "AFFA_CONT_COUR_ID_NEW";
                        break;
                    case EnumListMode.Selector_ContractantSubAffaire:
                        dataMember = "AFFA_CONT_SUBR_ID";
                        break;
                    case EnumListMode.Selector_ContractantSACDAffaire:
                        dataMember = "AFFA_CONT_SACD";
                        break;

                    case EnumListMode.Selector_OeuvreRegroupement:
                        dataMember = "OEUV_REGR";
                        break;

                    case EnumListMode.Selector_ContractantInitialOeuvre:
                        dataMember = "OEUV_PROD_INIT";
                        break;
                    case EnumListMode.Selector_ContractantCourantOeuvre:
                        dataMember = "OEUV_PROD_DROI_NEW";
                        break;
                    case EnumListMode.Selector_AyanDroiMvtFond:
                        dataMember = "AYAN_ID";
                        break;
                    case EnumListMode.Selector_ContractantMvtFond:
                        dataMember = "CONT_ID";
                        break;
                    case EnumListMode.Selector_TaleMvtFond:
                        dataMember = "TALE_ID";
                        break;
                }
                return dataMember;
            }
        }

        /// <summary>
        /// Détermine le sélector alimente quelle proriété Text (Libe) du ViewModel de l'écran appelant
        /// </summary>
        public string DataText
        {
            get
            {
                string dataMember = "";
                switch (_targetListMode)
                {
                    case EnumListMode.Selector_OeuvreTalentDistinction:
                    case EnumListMode.Selector_OeuvreAffaire:
                        dataMember = "AFFA_LIBE";
                        break;
                    case EnumListMode.Selector_AyantDroitTalent:
                        dataMember = "Ayant_droit.AYAN_NOM";
                        break;
                    case EnumListMode.Selector_AffairePlanning:
                        dataMember = "PLAN_TITR";
                        break;
                    case EnumListMode.Selector_AffaireTalentCV:
                    case EnumListMode.Selector_OeuvreTalentCV:
                        dataMember = "RECV_TITR";
                        break;
                    case EnumListMode.Selector_ContractantRegroupement:
                        dataMember = "CONT_STAT_NAME";
                        break;

                    case EnumListMode.Selector_ContractantTransfert:
                        dataMember = "CONT_TRAN_NAME";
                        break;

                    case EnumListMode.Selector_ContractantCourantAffaire:
                        dataMember = "AFFA_CONT_COUR_NOM";
                        break;

                    case EnumListMode.Selector_ContractantCourantNewAffaire:
                        dataMember = "AFFA_CONT_COUR_NOM_NEW";
                        break;
                    case EnumListMode.Selector_ContractantSACDAffaire:
                        dataMember = "AFFA_CONT_SACD_NOM";
                        break;

                    case EnumListMode.Selector_ContractantSubAffaire:
                        dataMember = "AFFA_CONT_SUBR_NOM";
                        break;

                    case EnumListMode.Selector_TalentAffaire:
                        dataMember = "AFFA_TALE_NOM";
                        break;
                    case EnumListMode.Selector_OeuvreRegroupement:
                        dataMember = "OEUV_REGR_TITRE";
                        break;
                    case EnumListMode.Selector_AffaireOrigAffaire:
                        dataMember = "AFFA_ORIG_LIBE";
                        break;

                    case EnumListMode.Selector_ContractantInitialOeuvre:
                        dataMember = "OEUV_PROD_INIT_NOM";
                        break;

                    case EnumListMode.Selector_ContractantCourantOeuvre:
                        dataMember = "OEUV_PROD_DROI_NEW_NOM";
                        break;

                    case EnumListMode.Selector_AyanDroiMvtFond:
                        dataMember = "AYAN_NOM";
                        break;
                    case EnumListMode.Selector_ContractantMvtFond:
                        dataMember = "CONT_NOM";
                        break;
                    case EnumListMode.Selector_TaleMvtFond:
                        dataMember = "TALE_NOM";
                        break;

                }
                return dataMember;
            }
        }


        /// <summary>
        /// Détermine quelle est la colonne de la liste de sélection dont on doit récupérer la
        /// valeur pour alimenter le DataMember
        /// </summary>
        public string DataSelectionMember
        {
            get
            {
                string dataMember = "";
                switch (_targetListMode)
                {
                    case EnumListMode.Selector_OeuvreTalentDistinction:
                    case EnumListMode.Selector_OeuvreAffaire:
                        dataMember = "OEUV_ID";
                        break;
                    case EnumListMode.Selector_AyantDroitTalent:
                        dataMember = "AYAN_ID";
                        break;
                    case EnumListMode.Selector_AffairePlanning:
                    case EnumListMode.Selector_AffaireTalentCV:
                        dataMember = "AFFA_ID";
                        break;
                    case EnumListMode.Selector_OeuvreTalentCV:
                    case EnumListMode.Selector_OeuvreRegroupement:
                        dataMember = "OEUV_ID";
                        break;
                    case EnumListMode.Selector_ContractantRegroupement:
                    case EnumListMode.Selector_ContractantTransfert:
                    case EnumListMode.Selector_ContractantCourantAffaire:
                    case EnumListMode.Selector_ContractantCourantNewAffaire:
                    case EnumListMode.Selector_ContractantSubAffaire:
                   case EnumListMode.Selector_ContractantSACDAffaire:
                        dataMember = "CONT_ID";
                        break;
                    case EnumListMode.Selector_TalentAffaire:
                        dataMember = "TALE_ID";
                        break;
                    case EnumListMode.Selector_AffaireOrigAffaire:
                        dataMember = "AFFA_ID";
                        break;
                    case EnumListMode.Selector_ContractantInitialOeuvre:
                    case EnumListMode.Selector_ContractantCourantOeuvre:
                        dataMember = "CONT_ID";
                        break;
                    case EnumListMode.Selector_AyanDroiMvtFond:
                        dataMember = "AYAN_ID";
                        break;

                    case EnumListMode.Selector_ContractantMvtFond:
                        dataMember = "CONT_ID";
                        break;
                    case EnumListMode.Selector_TaleMvtFond:
                        dataMember = "TALE_ID";
                        break;
                }
                return dataMember;
            }
        }
        /// <summary>
        /// Détermine quelle est la colonne de la liste de sélection dont on doit récupérer la
        /// valeur pour alimenter le titre de l'item sélectionné
        /// </summary>
        public string DataSelectionText
        {
            get
            {
                string dataText = "";
                switch (_targetListMode)
                {
                    case EnumListMode.Selector_OeuvreTalentDistinction:
                    case EnumListMode.Selector_OeuvreAffaire:
                        dataText = "OEUV_TITR";
                        break;
                    case EnumListMode.Selector_AyantDroitTalent:
                        dataText = "AYAN_NOM";
                        break;
                    case EnumListMode.Selector_AffairePlanning:
                    case EnumListMode.Selector_AffaireTalentCV:
                        dataText = "AFFA_LIBE";
                        break;
                    case EnumListMode.Selector_OeuvreTalentCV:
                    case EnumListMode.Selector_OeuvreRegroupement:
                        dataText = "OEUV_TITR";
                        break;
                    case EnumListMode.Selector_ContractantRegroupement:
                    case EnumListMode.Selector_ContractantTransfert:
                    case EnumListMode.Selector_ContractantCourantAffaire:
                    case EnumListMode.Selector_ContractantCourantNewAffaire:
                    case EnumListMode.Selector_ContractantSubAffaire:
                    case EnumListMode.Selector_ContractantSACDAffaire:
                        dataText = "CONT_NOM";
                        break;
                    case EnumListMode.Selector_TalentAffaire:
                        dataText = "TALENT_DESCRIPTION";
                        break;
                    case EnumListMode.Selector_AffaireOrigAffaire:
                        dataText = "AFFA_LIBE";
                        break;
                    case EnumListMode.Selector_ContractantInitialOeuvre:
                    case EnumListMode.Selector_ContractantCourantOeuvre:
                        dataText = "CONT_NOM";
                        break;
                    case EnumListMode.Selector_AyanDroiMvtFond:
                        dataText = "AYAN_NOM";
                        break;
                    case EnumListMode.Selector_ContractantMvtFond:
                        dataText = "CONT_NOM";
                        break;
                    case EnumListMode.Selector_TaleMvtFond:
                        dataText = "TALE_NOM";
                        break;
                }
                return dataText;
            }
        }

        /// <summary>
        /// Pour renvoyer les bindings vers JavaScript
        /// </summary>
        /// <returns></returns>
        public new string ToString()
        {
            var serializer = new JavaScriptSerializer();
            return serializer.Serialize(this);
        }
    }
}
