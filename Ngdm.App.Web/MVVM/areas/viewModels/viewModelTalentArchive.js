var viewModelTalentArchive = null;
var viewModelTalentArchiveClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    formTitle: function () {
        return kendo.format("Détail du Talent  : {0}", this.TALE_ARCH_ID);
    },

    isStatuEnabled() {
        if (this.get("isEditable") == false)
            return false;
        else return !this.IsNewTalent_Archive
    },
    gestionAutoIndexChanged() {
        if (this.get("TALE_ARCH_AUTO") == "O") {
            this.set("TALE_ARCH_INDX", 1)
        } else {
            this.set("TALE_ARCH_INDX", null)
        }
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#TalentArchiveView")) {
            this.save();
        }
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        let currentSelectionId = item.TALE_ARCH_ID;
        $.post({
            url: urlTalentArchiveSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("Talent Archive displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    RefreshGridWithArgs("GridGDATalent", "SelectDataRowOnLoad", "TALE_ARCH_ID", currentSelectionId);

                    //RefreshGrid("GridGDATalent")
                    self.set("isEditable", false);
                    self.set("IsNewTalent_Archive", false);
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewTalent_Archive == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectGDATalent(); // codée dans Agent.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridGDATalent");
            $("div#TalentArchiveDetail").fadeOut();

        }
    },
    etendre(){
    },
    getJSON: function () {

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        return item; //return the copy to be serialized
    }
});