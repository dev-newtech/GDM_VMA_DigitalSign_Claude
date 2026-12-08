var viewModelCalculEntree = {};
var viewModelCalculEntreeClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.viewModelSource = rawDataItem; // Qui est ce qui m'a appelé ?
    },
    viewModelSource: null,
    cumulActuel: 0,
    valeurToAdd: null,

    dataBind() {
        if (viewModelComptageClass.prototype.isPrototypeOf(this.viewModelSource)) {
            this.set("cumulActuel", this.viewModelSource.CMPT_ENTR);
        }
        console.log("viewModelSource = ", this.viewModelSource);
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/189

        if (this.viewModelSource.IsNewComptage)
        { this.set("cumulActuel", GetLastCumulEntreeDuComptage()); }
        else {
            this.set("cumulActuel", GetPreviousCumulEntreeDuComptage());
            this.set("valeurToAdd", toDecimalValue(GetLastCumulEntreeDuComptage() - GetPreviousCumulEntreeDuComptage()));
            //this.set("nouveauCumul", GetLastCumulEntreeDuComptage());
        }
    },
    nouveauCumul() {
        return (this.get('cumulActuel') + this.get('valeurToAdd'))
    },

    annuler() {
        navigationContext.closeKendoWindow(3);
    },
    valider() {
        if (viewModelComptageClass.prototype.isPrototypeOf(this.viewModelSource)) {
            this.viewModelSource.set('CMPT_ENTR', this.nouveauCumul());
        }
        navigationContext.closeKendoWindow(3);
    }
});