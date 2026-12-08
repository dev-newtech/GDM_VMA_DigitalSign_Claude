var viewModelBordereauDetail = null;
var viewModelBordereauDetailClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isEditable: false,
    codeAssistantePrec: null,
    formTitle: function () {
        return "";
    },
    isCallFromVisualiser:false,
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#BordereauDetailView")) {
            this.save();
        }
    },
    inclureMvtf(dataItemSelected)
    {
        let item = cloneObject(dataItemSelected);
        // besoin de cette instru car en mode update 
        // on doit affecter ce num(selectionner depuis la liste Bordereau)
        // au mvtF qu'on a deja selectionner 
        item.MVTF_NUME_BORD = currentDataItem("GridRemiseDeCheques").BORD_ID;
        ShowSpinner();
        $.post({
            url: urlInclureMvtf,
            data: { item: item },
            success: function (response) {
                HideSpinner();
                MAJbordereau(item.MVTF_NUME_BORD);
            //    RefreshGrid("GridBordereauDetail");
            }
        });
   },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewBordereau == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectBordereauDetail(); // codée dans Agent.js
        } else {
            RefreshGrid("GridBordereauDetail");
        }
    },
    getJSON: function () {

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js

        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});