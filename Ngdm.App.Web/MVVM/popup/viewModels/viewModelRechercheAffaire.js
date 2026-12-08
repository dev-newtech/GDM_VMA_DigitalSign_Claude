var viewModelRechercheAffaire = {};
var viewModelRechercheAffaireClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    numeroFactureComm:null,
    numeroFactureTalent: null,
    editFactCom: function () {
        this.set("numeroFactureTalent", "");
    },
    editFactTal: function () {
        this.set("numeroFactureComm", "");
    },
    valider: function ()
    {
        RefreshGrid("GridAffaire");
        navigationContext.closeKendoWindow();
    },
    reset() {
        this.set("numeroFactureComm", "");
        this.set("numeroFactureTalent", "");
    },
    close: function () {
        navigationContext.closeKendoWindow();
    }
});

