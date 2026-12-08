var viewModelPlurimedia = {};
var viewModelPlurimediaClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    SelectedOeuvre: null,
    newIdPlurimedia: null,
    close() {
        navigationContext.closeKendoWindow();
    },
    isNewIdPlurEnabled() {
        return (this.get("SelectedOeuvre.OEUV_ID") != null);
    },
    ListOeuvreDataSource() {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiOeuvreBaseUrl + "/ListOeuvrePlurimedia",
                    dataType: "json"
                }
            }
        })
    },

    save() {
        if (this.SelectedOeuvre == null || this.SelectedOeuvre.OEUV_ID == null) {
            generateWithModal("Veuillez saisir une Oeuvre", "warning");
            return;
        }

        if (this.newIdPlurimedia == null) {
            generateWithModal("Veuillez saisir un nouveau Id plurimédia", "warning");
            return;
        }
        setElemProgress("panelOeuvrePlurimedia", true);
        let oeuvreID = this.SelectedOeuvre.OEUV_ID;
        let newIdPlur = this.newIdPlurimedia;
        let item = { idOeuvre: oeuvreID, newIdPlurimedia: newIdPlur };
        let self = this;
        $.post({
            url: urlWebApiOeuvreBaseUrl + "/UpdateIdPlurimedia",
            data: item,
            success: function (response) {
                setElemProgress("panelOeuvrePlurimedia", false);
                if (response == false) {
                    generateWithModal("Erreur Lors de la modification de l'id plurimédia", "error");
                }
                else {
                    generateWithModal("l'id plurimédia a été modifié", "success");
                    self.set("newIdPlurimedia", null);
                    self.set("SelectedOeuvre.Plurimedia_Id", newIdPlur);
                    let autocompletOeuvre = $("#OeuvreAutcomplete").data("kendoAutoComplete");
                    autocompletOeuvre.dataSource.read();
                    //autocompletOeuvre.refresh();
                }
            }
        });
    },
});