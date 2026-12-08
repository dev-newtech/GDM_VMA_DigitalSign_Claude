var viewModelBoite = null;
var viewModelBoiteClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isEditable: false,

    formTitle: function () {
        return kendo.format("Détail de la boite : {0}", this.BOIT_CODE);
    },
    CartonDataSource() {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCarton",
                    dataType: "json",
                }
            }
        });
    },
    boiteCodeExiste() {
        let allBoite = $("#GridGDABoite").data("kendoGrid").dataSource.data()
        for (var i = 1; i < allBoite.length - 1; i++) {
            var row = allBoite[i]["BOIT_CODE"];
            if (row == this.BOIT_CODE) {
                return true
            }
        }
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#BoiteView")) {
            if (this.boiteCodeExiste() && this.IsNewBoite) {
                generateWithModal("Le code du Boite saisi existe déja", "error");
            }
                // post json to save to server database
            else { this.save(); }
        }
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        $.post({
            url: urlBoiteSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("Boite displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGrid("GridGDABoite")
                    self.set("isEditable", false);
                    self.set("IsNewBoite", false);
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewBoite == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectBoite(); // codée dans Agent.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridGDABoite");
            $("div#BoiteDetail").fadeOut();

        }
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