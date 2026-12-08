var viewModelRecapRevenuRubrique = {};
var viewModelRecapRevenuRubriqueClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    formTitle() {
        //return kendo.format("Detail du Modèle: {0}", this.MORE_NOM_MODE);
    },

    SensCumulListDataSource: ["+", "-"],
    ClasseModelRecapListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRecapRevenuBaseUrl + "Detail/ListClasseModelRecap",
                dataType: "json"
            }
        },
    }),
    RubriqueModelListDataSource() {
        let dataSource = new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRecapRevenuBaseUrl + "Detail/ListRubriqueParClasseParTypeRemu",
                    cache: false,
                    data: {
                        classCode: this.get("CLAS_CODE"),
                        typeRemu: viewModelRecapRevenuList.TYPE_REMU_CODE
                    },
                    dataType: "json"
                }
            },
        });
        return dataSource;
    },
    onChangeClasseModelRecap() {
        this.set("RUBR_LIBE", null);
        this.set("RUBR_CODE", null);
        this.set("CLAS_LIBE", $("#dropdownlistClasse").data("kendoDropDownList").dataItem().CLAS_LIBE);
        //$("#dropdownlistRubrique").data("kendoDropDownList").dataSource.read();
    },
    onChangeRubriqueModelRecap() {
        this.set("RUBR_LIBE", $("#dropdownlistRubrique").data("kendoDropDownList").dataItem().RUBR_LIBE);
    },

    cancel() {
        RefreshGrid("GridRecapRevenuDetail");
        $("div#RecapModeleRevenuRubrique").fadeOut();
        setGridRecapRevenuDetailToolbar("READ");

    },
    controleSaisie() {
        let itemsDetails = $("#GridRecapRevenuDetail").data("kendoGrid").dataSource.data();
        let ctr = true;
        _.each(itemsDetails, (item, index) => {
            if ((item.CLAS_CODE == viewModelRecapRevenuRubrique.CLAS_CODE) && (item.RUBR_CODE == viewModelRecapRevenuRubrique.RUBR_CODE) && (item.DEMO_ID != viewModelRecapRevenuRubrique.DEMO_ID)) {
                ctr = false;
            }
        });
        return ctr;
    },
    beforeSave() {
        if (NeoValidate("div#RecapModeleRevenuRubrique")) {
            if (this.controleSaisie()) {
                this.save();
            }
            else {
                showValidationError("Impossible de définir deux fois le même type de données.");
            }
        }
    },
    save: function () {
        setElemProgress("ModeleRevenuDetailView", true);
        let item = this.getJSON();
        let self = this;
        let currentSelectionId = item.DEMO_ID;
        $.post({
            url: urlWebApiRecapRevenuBaseUrl + "Detail/ModeleRecapDetail_Save",
            data: item,
            success: function (response) {
                setElemProgress("ModeleRevenuDetailView", false);
                if (!response) {
                    displaySaveErrors(response.errors);
                }
                else {
                    currentSelectionId = response.DEMO_ID;
                    RefreshGridWithArgs("GridRecapRevenuDetail", "SelectDataRowOnLoad", "DEMO_ID", currentSelectionId);
                    $("div#RecapModeleRevenuRubrique").fadeOut();
                    setGridRecapRevenuDetailToolbar("READ");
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