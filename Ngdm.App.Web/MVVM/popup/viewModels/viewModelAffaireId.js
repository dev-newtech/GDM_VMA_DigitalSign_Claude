var viewModelAffaireId = {};

var viewModelAffaireIdClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    affaire: null,
    mois: null,
    annee: null,
    numero: null,
    isValidateEnabled() {
        return this.get("mois") != null && this.get("annee") != null && this.get("numero") != null;
    },
    affaireNumero: function () {
        return kendo.format("{0:0000}{1:00}{2:00000}", this.annee, this.mois, this.numero);
    },
    moisListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListMois",
                dataType: "json"
            }
        }
    }),

    save: function () {
        /*
            ElseIf txtAnnee.Text >= Year(STI_DATE_REPRISE) Then
        MsgBox "L'année de l'affaire doit être antérieure à " & Year(STI_DATE_REPRISE), , App.ProductName
        txtAnnee.SetFocus
        */
        
        let DateReprise =  kendo.parseDate("01/01/2002");
        if (this.annee >= DateReprise.getFullYear()) {
            generateWithModal(kendo.format("L'année de l'affaire doit être antérieure à {0}", DateReprise.getFullYear()), 'error');
            return;
        }
        let self = this;
        $.get({
            url: urlWebApiAffaireBaseUrl + "/AffaireExist",
            contentType: "application/json",
            data: { id: self.affaireNumero() },
            success: function (data) {
                if (!data) { // cad si le numéro d'affaire n'existe pas 
                    // On affecte le numéro de l'affaire
                    generateWithModal("Numéro d'affaire correctement généré !", 'success');
                    self.affaire.set("AFFA_ID_GENERE", self.affaireNumero());
                    // Fermer la boîte de dialogue
                    self.close();
                } else {
                    generateWithModal("Ce numéro d'affaire existe déjà !", 'error');
                }
            }
        });
    },
    close: function () {
        navigationContext.closeKendoWindow();
    }
});

