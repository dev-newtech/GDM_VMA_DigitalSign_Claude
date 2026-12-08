var viewModelClauseCumul = {};
var viewModelClauseCumulClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    fermer() {
        navigationContext.closeKendoWindow(3);
    },
    reacDecompte() {
        // non null + undefined 
        //   ' on affiche l'alerte si la date de dernier compte est supérieure a la date de dernier decompte
        //lblAlerte.Visible = (vDateCompte > vDateDecompte)
        //  voir avec sst 14/03/2018 
        if (this.DecompteDate == null)
            return true;
        else return (this.CompteurDate > this.DecompteDate)

    }

})