var viewModelAgent = null;
var viewModelAgentClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isEditable: false,
    codeAssistantePrec: null,
    formTitle: function () {
        return kendo.format("Détail de l'agent : {0}", this.AGEN_CODE);
    },
    setCurrentDate() {
        if (this.AGEN_SUPP_BOOL == true) {
            this.set('AGEN_SUPP_EFFE', new Date());
            return true
        }
        else {
            this.set('AGEN_SUPP_EFFE', '');
            return false
        }
    },
    civiliteDataSource() {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCivilite",
                    dataType: "json",
                }
            }
        });
    },
    assistantDataSource() {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAssistante",
                    dataType: "json",
                }
            }
        });
    },
    //    assistant2DataSource() {

    //    return new kendo.data.DataSource({
    //        transport: {
    //            read: {
    //                url: urlWebApiRefDataBaseUrl + "/ListAssistante",
    //                dataType: "json",
    //            }
    //        }
    //    });
    //},
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#agentView")) {

            // post json to save to server database
            this.save();
        }
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let currentSelectionId = item.AGEN_ID;
        $.post({
            url: urlAgentSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("Agent displaySaveErrors", response.errors);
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
                    RefreshGridWithArgs("GridAgent", "SelectDataRowOnLoad", "AGEN_ID", currentSelectionId);

                    viewModelAgent.set("isEditable", false);
                    viewModelAgent.set("IsNewAgent", false);
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewAgent == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectAgent(); // codée dans Agent.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridAgent");
        }
        scrollUp();
    },
    getJSON: function () {

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        //ne contient pas le prefixe _date  MCA 07/09/2017
        if (item.AGEN_SUPP_EFFE != null) {
            let dateValue = kendo.parseDate(item.AGEN_SUPP_EFFE);
            item.AGEN_SUPP_EFFE = kendo.format("{0:dd/MM/yyyy}", dateValue);
        }
        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});