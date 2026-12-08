var viewModelPlafondTVA = {};
var viewModelPlafondTVAClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    close() {
        navigationContext.closeKendoWindow();
    },
    //beforeSave() {
    //    if (NeoValidate("div#panelPlafondTVA") == false) {
    //        return false;
    //    }
    //    return true;
    //},

    save() {
        //if (this.beforeSave() == false)
        //    return;
        setElemProgress("panelPlafondTVA", true);
        let item = this.getJSON();
        $.post({
            url: urlWebApiServiceBaseUrl + "/SaveParamPlafondTVA",
            data: item,
            success: function (response) {
                setElemProgress("panelPlafondTVA", false);
                if (response== false) {
                    generateWithModal("Les plafonds TVA n'ont pas été modifiés", "error");
                }
                else {
                    generateWithModal("Les plafonds TVA ont été modifiés", "success");
                }
            }
        });
    },

    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        item = toJsonDates(item); // Voir implémentation dans common.js
        return item; //return the copy to be serialized
    }
});