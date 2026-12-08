var viewModelRemiseDeCheques = null;
var viewModelRemiseDeChequesClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    codeAssistantePrec: null,
    formTitle: function () {
        return "";
    },

    banqueChanged() {
        let listBanques = new kendo.data.DataSource({
            data: this.banqueListDataSource.data()
        });
        listBanques.filter({ field: "COUT_GENE", operator: "eq", value: this.BORD_BANQ });
        let selectedBanqueCode = listBanques.view();
        this.set('COUT_LIBE', selectedBanqueCode[0].COUT_LIBE);
    },
    banqueListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ServCompteUtilType",
                dataType: "json",
                data: {
                    // type_Mvt_Fond: typeMvtFond,
                    strTri: "COUT_LIBE",
                    typeCompte: "BQ",
                    selection: "="
                }
            }
        }
    }),
    controleSaisie() {
        if (currentUserProfile.SOCI_DATE_ARRE && this.BORD_DATE < currentUserProfile.SOCI_DATE_ARRE) {
            showValidationError('La date doit être supérieure à la date d\'arrêté!');
            return false;
        }

        let dateCourante = new Date();
        //Initialiser le nbr de jours a 1 
        dateCourante.setDate(01);
        //Ajouter un mois
        dateCourante.setMonth(dateCourante.getMonth() + 1);
        //retvire one day from the end date
        dateCourante.setDate(dateCourante.getDate() - 1);
        if (this.BORD_DATE > dateCourante) {
            showValidationError('La date doit être inférieure à la fin du mois en cours!');
            return false;
        }
        return true;
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#BorderauView")) {
            if (this.controleSaisie()) {
                this.save();
            }
        }
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let currentSelectionId = item.BORD_ID;
        $.post({
            url: urlRemiseDeChequesSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("Remise de Cheques displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridRemiseDeCheques", "SelectDataRowOnLoad", "BORD_ID", currentSelectionId);

                    viewModelRemiseDeCheques.set("isEditable", false);
                    viewModelRemiseDeCheques.set("IsNewAgent", false);
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewBordereau == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectRemiseDeCheques(); // codée dans RemiseDeCheuques.js
        } else {
            RefreshGrid("GridRemiseDeCheques");
        }
    },
    getJSON: function () {

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js

        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});