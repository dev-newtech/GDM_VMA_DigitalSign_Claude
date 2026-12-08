var viewModelDocumentArchiveFinance = null;
var viewModelDocumentArchiveFinanceClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    formTitleDoc: function () {
        return kendo.format("Document N° {0}", this.DOAR_ID == 0 ? "" : this.DOAR_ID);
    },

    typeClasseurListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListClasseur",
                dataType: "json",
                data: { typeDocument: "FIN" }
            }
        }
    }),
    typeDocumentFinListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeDocumentFinanceOeuvre",
                dataType: "json"
            }
        }
    }),

    typeContratFinListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeContratFinanceOeuvre",
                dataType: "json"
            }
        }
    }),

    isTypeCop() {
        return (this.get('TYDF_CODE') == 'COP')
    },
    isTypeDocEnabled() {
        return (this.IsNewDoc_Archive_FIN && this.isEditable);
    },

    noClasseur() {
        return (this.get("DOAR_CLASS_ID") == 0);
    },

    onTypeDocChanged() {
        if (this.get("TYDF_CODE") != "COP")
            this.set("TYCF_CODE", "");
    },

    isNomFichElecFinVisible() {
        return (this.get("DOAR_NUME_STAT") == "E");
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#DocumentArchiveFinanceView") && this.controleSaisie()) {
            this.save();
        }
    },
    controleSaisie() {
        if ((this.get("TYDF_CODE") == "COP") && ((this.get("TYCF_CODE") == "") || (this.get("TYCF_CODE") == null))) {
            showValidationError("Le Type de contrat est obligatoire !");
            return false;
        }
        return true;
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        $.post({
            url: urlOeuvreArchiveSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("document Archive Finance displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    let doc = toJsonDates(response.document);
                    let dossArch = toJsonDates(response.dossier);
                    self.DOAR_ID = doc.DOAR_ID;
                    if (!self.IsNewDoc_Archive_FIN) {
                        //MAJ du document dans NBC GED
                        let appContext = ToGedAppContextDocumentFinance("UPDATE_DOCUMENT", dossArch, doc);
                        let result = CallGedAction(appContext);
                    } else {
                        //Ajout du Document dans NBC GED
                        let appContext = ToGedAppContextDocumentFinance("ADD_DOCUMENT", dossArch, doc);
                        let result = CallGedAction(appContext);
                    }
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridOeuvreArchive", "SelectDataRowOnLoad", "DOAR_ID", self.DOAR_ID);
                    //RefreshGrid("GridOeuvreArchive")
                    DataSaved();
                }
            }
        });
    },

    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewDoc_Archive_FIN == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectDocumentArchiveFinance(); // codée dans OeuvreArchiveFinancement.js
        } else {
            RefreshGrid("GridOeuvreArchive");
            $("div#DocumentArchiveFinanceDetail").fadeOut();
        }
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