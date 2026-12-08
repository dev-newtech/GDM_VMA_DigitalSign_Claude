var viewModelCompteUtilisable = null;
var viewModelCompteUtilisableClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    dataBind() {
        var grid = $("#GridCompteUtilisable").data("kendoGrid");
        grid.bind("dataBound", FnKendoGridDataBound);
    },
    selectedCompte: null,
    isBtnGridToolbarEnabled() {
        return (!this.get("isEditable"));
    },
    onSelectBtnList: function (e) {
        underConstruction();
        //YTR TO-DO
        //if ($(e.item).children(".k-link").text() == "Liste des comptes")
        //    alert("Liste des comptes");
        //else
        //    if ($(e.item).children(".k-link").text() == "Liste des banques")
        //        alert("Liste des banques");
    },
    ListCompteUtilisableDatasource: new kendo.data.DataSource({
        type: "webapi",
        schema: {
            data: "Data",
            total: "Total",
            model: {
                id: "COUT_ID",
                fields: {
                    COUT_GENE: { type: "string" }
                }
            }
        },
        transport: {
            read: {
                url: urlWebApiCompteUtilisableBaseUrl + "/CompteUtilisable_Read",
                type: "GET",
                dataType: "json"
            }
        },
        pageSize: 6,
        serverPaging: true,
        serverSorting: true,
        serverFiltering: true,
    }),
    TypeCompteDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ServTypeCompte",
                dataType: "json"
            }
        }
    }),
    isTypeCompteBanque() {
        return (this.get("isEditable") && (this.get("selectedCompte.TYCO_CODE") == "BQ"));
    },
    onSelectCompteUti(e) {
        //let model = currentDataItem("GridCompteUtilisable");
        let item = e.sender.dataItem(e.sender.select());
        let viewModel = cloneObject(item);
        this.set("selectedCompte", viewModel);
        this.set("isEditable", false);
        if (this.selectedCompte.COUT_BANC_RIB != null && this.selectedCompte.COUT_BANC_RIB.trim() != "") {
            let rib = this.selectedCompte.COUT_BANC_RIB.split(' ');
            this.set("selectedCompte.BANQUE", rib[0]);
            this.set("selectedCompte.GUICHET", rib[1]);
            this.set("selectedCompte.COMPTE", rib[2]);
            this.set("selectedCompte.CLE", rib[3]);
        }
        $("#compteUtilsabletDetail").fadeIn();
    },
    onChangeTypeCompte() {
        if (this.get("selectedCompte.TYCO_CODE") != "BQ") {
            this.set("selectedCompte.BANQUE", null);
            this.set("selectedCompte.GUICHET", null);
            this.set("selectedCompte.COMPTE", null);
            this.set("selectedCompte.CLE", null);
            this.set("selectedCompte.COUT_BANC_NOM", null);
            this.set("selectedCompte.COUT_BANC_ADR1", null);
            this.set("selectedCompte.COUT_BANC_ADR2", null);
            this.set("selectedCompte.COUT_BANC_CP", null);
            this.set("selectedCompte.COUT_BANC_VILL", null);
        }
    },
    AjoutCompteUtil() {
        let newCompte = {
            COUT_ID: 0,
            COUT_OPER_CODE: currentUserProfile.UserLogin,
            COUT_DATE_CREA: new Date(),
            COUT_DATE_MODI: new Date()
        };
        this.set("selectedCompte", newCompte);
        this.set("isEditable", true);
        //Scroller vers la div detail
        scrollToDiv("compteUtilsabletDetail");
    },
    ModifCompteUtil() {
        this.selectedCompte = currentDataItem("GridCompteUtilisable");
        if (this.selectedCompte == null)
            return;
        this.set("isEditable", true);
        //Scroller vers la div detail
        scrollToDiv("compteUtilsabletDetail");
    },
    confirmSuppressionCompteUtil() {
        let msgSupp = kendo.format("Voulez-vous supprimer le code {0} ({1})", this.selectedCompte.COUT_GENE, this.selectedCompte.COUT_LIBE);
        showDialogYesNo(msgSupp, this.SupprCompteUtil);
    },
    SupprCompteUtil: function (response) {
        if (response == false)
            return;
        else {
            let item = currentDataItem("GridCompteUtilisable");
            if (item == null)
                return;
            let data = cloneObject(item);
            $.post({
                url: urlWebApiCompteUtilisableBaseUrl + "/CompteUtilisable_Destroy",
                data: data,
                success: function (response) {
                    if (response == false)
                        generateWithModal("Suppression impossible. Aucun élément listé !", "error");
                    else {
                        HideSpinner();
                        DataDeleted();
                        $("#compteUtilsabletDetail").fadeOut();
                        RefreshGrid("GridCompteUtilisable");
                    }
                }
            });
        }
    },
    beforeSave() {
        if (NeoValidate("div#compteUtilsabletDetail") == false) {
            return false;
        }
        if (this.selectedCompte.TYCO_CODE == "BQ") {
            if (this.selectedCompte.COUT_BANC_NOM == null) {
                showValidationError('Le nom de la banque est obligatoire.');
                return false;
            }
            if (this.selectedCompte.COUT_BANC_ADR1 == null) {
                showValidationError('L\'adresse de la banque est obligatoire.');
                return false;
            }
            if (this.selectedCompte.COUT_BANC_CP == null) {
                showValidationError('Le code postal de la banque est obligatoire.');
                return false;
            }
            if (this.selectedCompte.COUT_BANC_VILL == null) {
                showValidationError('La ville de la banque est obligatoire.');
                return false;
            }
        }
    },
    save() {
        if (this.beforeSave() == false) {
            return;
        }
        ShowSpinner();
        //let item = this.selectedCompte.toJSON();
        let item = this.getJSON();
        let currentSelectionId = item.COUT_ID;

        $.post({
            url: urlWebApiCompteUtilisableBaseUrl + "/CompteUtilisable_Save",
            data: item.selectedCompte,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("Compte Utilisables displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans la couche Business
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.COUT_ID;
                    }
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridCompteUtilisable", "SelectDataRowOnLoad", "COUT_ID", currentSelectionId);

                    viewModelCompteUtilisable.set("isEditable", false);
                    DataSaved();
                }
            }
        });
    },
    cancel() {
        RefreshGrid("GridCompteUtilisable");
        $("#compteUtilsabletDetail").fadeOut();
        this.set("isEditable", false);
        //Scroller vers le haut de la page
        scrollUp();
    },
    getJSON: function () {

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        //ne contient pas le prefixe _date  MCA 07/09/2017
        if (item.COUT_SUPP_EFFE != null) {
            let dateValue = kendo.parseDate(item.AGEN_SUPP_EFFE);
            item.COUT_SUPP_EFFE = kendo.format("{0:dd/MM/yyyy}", dateValue);
        }
        return item; //return the copy to be serialized
    }

});
