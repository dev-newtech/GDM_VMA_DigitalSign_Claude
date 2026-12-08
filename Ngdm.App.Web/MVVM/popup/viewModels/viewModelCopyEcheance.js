var viewModelCopyEcheance = {};

var viewModelCopyEcheanceClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    echeance : null,
    nbCopy: 1,
    partageMontant: true,
    valider: function () {
        let gridSize = getGridRowsCount("GridEcheance");
        if (gridSize + this.nbCopy > 999) {
            generateWithModal("Vous ne pouvez pas avoir plus de 999 échéances par affaire.");
            return;
        }
        // post json to save to server database
        ShowSpinner()
        let copyConfig = {nbCopy:this.nbCopy,partageMontant:this.partageMontant};
        $.post({
            url: urlEcheanceCopy,
            data: { itemToCopy: this.echeance, copyParams: copyConfig },
            success: function (data) {
                HideSpinner();
                if (data == false) {
                    displaySaveErrors(response.errors);
                } else {
                    // Effectuer un refresh (read)
                    RefreshGrid("GridEcheance");
                    // Fermer la popup copy
                    navigationContext.closeKendoWindow();
                    // Fermer la div Echeance
                    fnFermerEcheance(); // SST : codée dans Echeance.js
                    DataSaved("L'échéance a été corrctement copiée");
                }
            }
        });
    },
    annuler: function () {
        // Fermer la popup copy
        navigationContext.closeKendoWindow();
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        return item; //return the copy to be serialized
    }
});