var viewModelRecapRevenu = {};
var viewModelRecapRevenuClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    formTitle() {
        return kendo.format("Detail du Modèle: {0}", this.MORE_NOM_MODE);
    },
    isBtnDetailEnabled() {
        return (this.get('isEditable') && this.get('IsNewModeleRecap') == false);
    },
    onClickDetailModel: function (e) {
        if (this.MORE_ID == 0) {
            generateWithModal("Veuillez enregistrer ce modéle avant de lui ajouter des details.", "warning");
            return;
        }

        let idLigne = $(e.target).data('parameter');
        this.set("DEMO_RANG", idLigne);
        let titre1 = this.get(kendo.format("MORE_TITR_{0}_1", idLigne));
        let titre2 = this.get(kendo.format("MORE_TITR_{0}_2", idLigne));
        let titre3 = this.get(kendo.format("MORE_TITR_{0}_3", idLigne));

        if (titre1 == null && titre2 == null && titre3 == null) {
            generateWithModal("Avant de saisir le détail de la colonne vous devez lui donner un titre.", "warning");
            return false;
        }
        else {
            urlPopup = urlMvvmViewsPopupBaseUrl + "/viewModelDetailModele.html";
            navigationContext.loadUrlPopupMvvm(urlPopup, "PopupRecapDetailModele", null,
               kendo.format("Détail de la colonne 1 :{0} {1} {2} du modéle {3}", titre1 ? titre1 : "", titre2 ? titre2 : "", titre3 ? titre3 : "", this.MORE_NOM_MODE), 860, 500, 1);
        }
    },
    cancel() {
        RefreshGrid("GridModelRecapRevenu");
        $("div#ModeleRecapRevenuDetail").fadeOut();
        setGridModelRecapRevenuToolbar("READ");
        //Scroller vers le haut de la page
        scrollUp();
    },
    controleSaisie() {

        let ctr = false;
        //'Verifie si le modele a au moin un une colonne
        for (let idLigne = 1; idLigne <= 10; idLigne++) {
            if (this.get(kendo.format("MORE_TITR_{0}_1", idLigne)) != null || this.get(kendo.format("MORE_TITR_{0}_2", idLigne)) != null || this.get(kendo.format("MORE_TITR_{0}_3", idLigne)) != null) {
                ctr = true;
            }
        }
        if (ctr == false) {
            generateWithModal("Le modèle doit contenir au moins une colonne.", "error");
            return ctr;
        }

        //'Verifie si il n'y a pas de trou dans le renseignement des colonnes 
        for (let i = 10; i >= 2; i--) {
            let titreCol1i = this.get(kendo.format("MORE_TITR_{0}_1", i));
            let titreCol2i = this.get(kendo.format("MORE_TITR_{0}_2", i));
            let titreCol3i = this.get(kendo.format("MORE_TITR_{0}_3", i));
            for (let j = i - 1; j >= 1; j--) {
                let titreCol1j = this.get(kendo.format("MORE_TITR_{0}_1", j));
                let titreCol2j = this.get(kendo.format("MORE_TITR_{0}_2", j));
                let titreCol3j = this.get(kendo.format("MORE_TITR_{0}_3", j));

                if (((titreCol1i != null && titreCol1i != "") || (titreCol2i != null && titreCol2i != "") || (titreCol3i != null && titreCol3i != ""))
                    && ((titreCol1j == null || titreCol1j == "") && (titreCol2j == null || titreCol2j == "") && (titreCol3j == null || titreCol3j == ""))) {
                    generateWithModal("Les colonnes doivent être renseignées dans l'ordre.", "error");
                    ctr = false;
                }
            }
        }
        return ctr;
    },
    beforeSave() {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#ModeleRecapRevenuDetail") && this.controleSaisie()) {
            this.save();
        }
    },
    save: function () {
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        //let currentSelectionId = item.MORE_ID;
        $.post({
            url: urlWebApiRecapRevenuBaseUrl + "/ModeleRecapRevenu_Save",
            data: item,
            success: function (response) {
                HideSpinner();
                if (!response) {
                    displaySaveErrors(response.errors);
                }
                else {
                    let currentSelectionId = response.MORE_ID;
                    RefreshGridWithArgs("GridModelRecapRevenu", "SelectDataRowOnLoad", "MORE_ID", currentSelectionId);
                    DataSaved();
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
        return item; //return the copy to be serialized
    }

})