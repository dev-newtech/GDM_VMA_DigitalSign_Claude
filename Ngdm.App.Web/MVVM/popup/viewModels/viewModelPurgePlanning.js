var viewModelPurgePlanning = {};
var viewModelPurgePlanningClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    DATE_PURGE: null,

    close() {
        navigationContext.closeKendoWindow();
    },
    beforePurge() {
        if (NeoValidate("div#panelPurgePlanning") == false) {
            return false;
        }
        if (moment(new Date()).diff(moment(this.DATE_PURGE), 'days') < 180) {
            //generateWithModal("Date non valide", "error");
            showValidationError("La date doit être antérieure à la date du jour<strong> d'au moins 6 mois.</strong>");
            return false;
        }
        return true;
    },

    purge() {
        if (this.beforePurge() == false)
            return;
        setElemProgress("panelPurgePlanning", true);
        let item = this.getJSON();
        $.post({
            url: urlPurgePlanning,
            data: { datePurge: item.DATE_PURGE },
            success: function (response) {
                setElemProgress("panelPurgePlanning", false);
                if (response.success == false) {
                    generateWithModal("Suppressions impossibles", "error");
                }
                else {
                    generateWithModal("Suppressions effectuées", "success");
                }
            }
        });
    },

    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        item = toJsonDates(item); // Voir implémentation dans common.js
        return item; //return the copy to be serialized
    }
});