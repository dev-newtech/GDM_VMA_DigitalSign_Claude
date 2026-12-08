var viewModelContractant = {};
// cet objet sert à garder les anviennes prop values de l'objet avant
// le bindong et avant la saisie utilisateur
// peut aider bcp si on veut annuler une valeur
// ou la comparer par rapport à l'ancienne valeur
var contractantRawDataItem = {};
var viewModelContractantClass = kendo.data.ObservableObject.extend({

    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    dataBind: function (rawDataItem) {
    },

    isTypeSocieteFR() { return ((this.IsNewContractant == false) && this.CONT_TYPE == 'S' && this.LOCA_FISC_CODE == 'FRA'); }
    ,
    openSiteSociete() {
        window.open(kendo.format("https://www.societe.com/cgi-bin/search?champs={0}", (this.CONT_SIRE != null) ? this.CONT_SIRE : this.CONT_NOM));
    }
    , selectTab(e) {
        let text = $(e.item).children(".k-link").text();
        //let libelleSaveNew = "{0} : Vous devez d'abord enregistrer le nouveau contractant";
        //// Au click sur l'onglet Etat on déclenche la fonction etat
        //switch (text) {
        //    case "Adresse de correspondance":
        //    case "Adresse Fiscale":
        //        if (this.IsNewContractant) {
        //            generateWithModal(kendo.format(libelleSaveNew, text), "error");
        //            e.preventDefault();
        //        }
        //        break;
        //}
    }
    , ecranDetailTitle: function () {
        let title = "";
        if (this.IsNewContractant) {
            title = "Ajout d'un contractant"
        } else {
            title = kendo.format("Modification de {0}", this.get("CONT_FULL_NAME"));
        }
        return title;
    },
    close() {
        // Montrer la liste
        $("div#contractantList").slideDown();
        // Cacher la zone Détails
        $("div#contractantDetails").slideUp();
    },
    beforeSave() {
        if (NeoValidate("#contractantDetailView") == false) {
            return;
        };
        //YTR:16/07/2018 ticket 576
        if (this.checkDoublon()) {
            showDialogYesNo("Attention d'autres contractants existent avec le même nom ou le même N° de SIRET, voulez-vous les visualiser ?", this.confirmDoublon_CallBack);
        } else {
            this.save();
        }
    },
    checkDoublon() {
        ShowSpinner();
        let self = this;
        let result = false;
        $.post({
            url: urlContractantCheckDoublon,
            async: false,
            data: { nomContractant: self.CONT_NOM, numSIREN: self.CONT_SIRE, contId: self.CONT_ID },
            success: function (response) {
                HideSpinner();
                result = response.success;
            }
        });
        return result;
    },
    confirmDoublon_CallBack(response) {
        if (response) {
            let dataBindings = { DataMember: "AFFA_CONT_DOUB_ID", DataText: "AFFA_CONT_DOUB_NOM", DataSelectionMember: "CONT_ID", DataSelectionText: "CONT_NOM" };
            ListDataItem_Picker("Selector_ListContractantDoublons", 'Doublons contractant', '1200px', '500px', false, false, dataBindings, true);
        } else {
            showDialogYesNo("Confirmer la validation de ce contractant ?", viewModelContractant.validerContractant_CallBack);
        }
    },
    validerContractant_CallBack(response) {
        if (response) {
            viewModelContractant.save();
        } else
            return;
    }
    , save() {
        //if (NeoValidate("#contractantDetailView") == false) {
        //    return;
        //}
        ShowSpinner()
        let self = this;
        $.post({
            url: urlContractantSave,
            data: this.getJSON(),
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En mode création
                    if (self.IsNewContractant) {
                        // Message success création de donnée
                        DataCreated("GridContractant", response.itemId)
                        // Rafraîchir et en même temps filtrer l'enregistrement qu'on vient de créér
                        filterGridByItemId("GridContractant", response.itemId)
                    } else { // En mode modification
                        DataSaved();
                        // Rafraîchir et en même temps filtrer l'enregistrement qu'on vient de mettre à jour
                        filterGridByItemId("GridContractant", response.itemId)
                    }
                    // Fermer l'écran
                    self.close();
                }
            }
        });
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        if (item.CONT_SUPP_EFFE != null)
            item.CONT_SUPP_EFFE = moment(item.CONT_SUPP_EFFE, "DD/MM/YYYY").format("DD/MM/YYYY");
        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        delete item.CONT_ADRE_CORR.ADRE_CREA;
        delete item.CONT_ADRE_FISC.ADRE_CREA;
        delete item.CONT_ADRE_CORR.ADRE_MODI;
        delete item.CONT_ADRE_FISC.ADRE_MODI;

        return item; //return the copy to be serialized
    }
});
