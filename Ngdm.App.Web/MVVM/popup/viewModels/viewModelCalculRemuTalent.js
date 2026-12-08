var viewModelCalculRemuTalent = {};
var viewModelCalculRemuTalentClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    fermer() {
        navigationContext.closeKendoWindow(2); 
    },


})