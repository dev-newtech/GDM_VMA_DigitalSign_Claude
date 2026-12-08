var viewModelOeuvre = {};
var viewModelOeuvreClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    hasSaisieContractant: function () {
        return this.OEUV_PROD_DROI_NEW != null && this.OEUV_PROD_DROI_NEW != ""
        && this.OEUV_PROD_DROI_NEW != this.OEUV_PROD_DROI;
    },
    hasSaisieTitre: function () {
        return this.OEUV_TITR_NEW != null && this.OEUV_TITR_NEW != ""
        && this.OEUV_TITR_NEW != this.OEUV_TITR;
    },
    setContCourFromContNew: function () {
        // on met la valeur de OEUV_PROD_DROI_NEW dans OEUV_PROD_DROIT_ID
        // et celle de OEUV_PROD_DROI_NEW_NOM dans OEUV_PROD_DROI_NOM
        this.set("OEUV_PROD_DROI", this.OEUV_PROD_DROI_NEW);
        this.set("OEUV_PROD_DROI_NOM", this.OEUV_PROD_DROI_NEW_NOM);
    },
    setTitreFromTitreNew: function () {
        // on met la valeur de OEUV_PROD_DROI_NEW dans OEUV_PROD_DROIT_ID
        // et celle de OEUV_PROD_DROI_NEW_NOM dans OEUV_PROD_DROI_NOM
        this.set("OEUV_TITR", this.OEUV_TITR_NEW);
    },
    fnOnchangeOeuvreReg() {
        let itemId = this.OEUV_REGR;
        let self=this;
        setElemProgress("OEUV_REGR_TITRE", true);
        $.get({
            url: urlWebApiPickerItemBaseUrl + "/GetPickerItem",
            data: { itemType: "oeuvre", itemId: itemId, itemMember: "OEUV_TITR" },
            success: function (response) {
                setElemProgress("OEUV_REGR_TITRE", false);
                if (response.LibellePicker == null)
                    generateWithModal("code de regroub. non valide ", "error");
                else
                    self.set("OEUV_REGR_TITRE", response.LibellePicker);
            }
        });
    },
    beforeSave() {
        if (NeoValidate("#divOeuvreDonnee") == false) {
            return false;
        }
        // Vérifier la modification du contratcant courant
        if (!this.IsNewOeuvre && this.hasSaisieContractant()) {
            showDialogOk("Vous avez saisi un nouveau producteur.\nVous devez choisir le bouton Modifier ou Muter.")
            return false;
        }
        // Vérifier la modification du tiytre (via saisie de nouveau titre)
        if (!this.IsNewOeuvre && this.hasSaisieTitre()) {
            showDialogOk("Vous avez saisi un nouveau titre.\nVous devez choisir le bouton Modifier ou Muter.")
            return false;
        }

        ShowSpinner();
        $.post({
            url: urlOeuvreSaisieForcage,
            data: this.getJSON(),
            success: function (rules) {
                HideSpinner();
                if (rules && rules.length > 0) {
                    // S'il y a certaines règles de saisie avec forçage, 
                    // il faut les faire accepter toutes par l'utilisateur
                    // avant de procéder à la sauvegarde
                    let rulesSummary = "";
                    rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                    rulesSummary += "Voulez-vous forcer la sélection ?";
                    showDialogOkCancel(rulesSummary, fnBeforeSaveOeuvreData);
                } else {
                    // Si aucune règle de saisie avec forçage n'a été renvoyée
                    // Appeler le traitement d'écriture dans la base de données
                    fnBeforeSaveOeuvreData();
                }
            }
        });
    },
    ////Check Oeuvre doublons
    checkOeuvreDoublon() {
        ShowSpinner();
        let result = false;
        $.post({
            url: urlOeuvreCheckDoublons,
            async: false,
            data: this.getJSON(),
            success: function (response) {
                HideSpinner();
                result = response.success
            }
        });
        return result;
    }


, close() {
    // MAC / SST : 14/02/2018
    // si on vient des Affaire, on doit fermer complètement la popup
    if (viewModelContextSearch.ListOeuvre && viewModelContextSearch.ListOeuvre.NavigationIsNewTabFromAffaire == true) {
        //femer la popup
        top.navigationContext.closeAreaPopup();
    }
    // Montrer la liste
    $("div#oeuvreList").slideDown();
    // Cacher la zone Détails
    $("div#oeuvreDetails").slideUp();
}
, save() {
    ShowSpinner();
    let self = this;
    $.post({
        url: urlOeuvreSave,
        data: this.getJSON(),
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log("displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            } else {
                // En mode création
                if (self.IsNewOeuvre) {
                    DataCreated("GridOeuvre", response.itemId)
                    // Rafraîchir et en même temps filtrer l'enregistrement qu'on vient de créér
                    filterGridByItemId("GridOeuvre", response.itemId)
                } else { // En mode modification
                    DataSaved();
                    // Rafraîchir et en même temps filtrer l'enregistrement qu'on vient de créér
                    filterGridByItemId("GridOeuvre", response.itemId)
                }
                // Fermer l'écran
                self.close();
            }
        }
    });
}
, getJSON: function () {
    let item = this.toJSON(); //easy way to get a clean copy
    // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
    //    kendo n'ont tjours pas de réponse 
    // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
    item = toJsonDates(item); // Voir implémentation dans common.js
    // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
    delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
    delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
    delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
    delete item.Dossier_Archive_Financement;
    return item; //return the copy to be serialized
},
    updateIDPlurimediaFromOeuvre() {
        let urlPurgePlanning = urlMvvmViewsAreaBaseUrl + "/MAJIDPlurimedia.html";
        navigationContext.loadUrlPopupMvvm(urlPurgePlanning, "PopupMAJIDPlurimedia", this.OEUV_TITR,
            "MAJ Id Plurimedia", 450, 400);
    },
});
