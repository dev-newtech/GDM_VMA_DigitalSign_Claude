var viewModelAgentClefStat = {};
var viewModelAgentClefStatClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isMDPConform: false,
    annuler() {
        navigationContext.closeKendoWindow();
    },

    isNotHyperviseur() {
        return (this.AGEN_OPER_CODE != 'sti');
    },
    //valider() {
    //    this.set('isMDPConform', this.get('AGEN_CLEF_NOUV') != this.get('AGEN_CLEF_CONFORM'))
    //    if (this.isMDPConform)
    //    {
    //        return ;
    //    }
    //},
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#agentclefstat")) {
            // verifier que les deux zones sont conformes
            this.set('isMDPConform', this.get('AGEN_CLEF_NOUV') != this.get('AGEN_CLEF_CONFORM'))
            if (this.isMDPConform) {
                generateWithModal("Erreur de saisie du mot de passe", "error");
                return;
            }
            // post json to save to server database
            this.save();
        }
    },
    save: function () {
        //  post json to save to server database
        setElemProgress("agentclefstat", true);
        let item = this.getJSON();
        let currentSelectionId = item.AGEN_ID;
        $.post({
            url: urlAgentEnregistreMDP,
            data: item,
            success: function (response) {
                setElemProgress("agentclefstat", false);
                if (response.success == false) {
                    console.log("compage displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridAgent", "SelectDataRowOnLoad", "AGEN_ID", currentSelectionId);
                    navigationContext.closeKendoWindow();
                    generateWithModal("Clef modifiée", "success");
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
        //ne contient pas le prefixe _date  MCA 07/09/2017
        if (item.AGEN_SUPP_EFFE != null) {
            let dateValue = kendo.parseDate(item.AGEN_SUPP_EFFE);
            item.AGEN_SUPP_EFFE = kendo.format("{0:dd/MM/yyyy}", dateValue);
        }
        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});