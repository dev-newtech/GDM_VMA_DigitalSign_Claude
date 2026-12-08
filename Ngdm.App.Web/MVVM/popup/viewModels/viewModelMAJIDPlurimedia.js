var viewModelMAJIDPlurimedia = {};
var viewModelMAJIDPlurimediaClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    close() {
        navigationContext.closeKendoWindow();
    },
    nbHoursPlurimedia:false,
    CHAINEDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListChaineTV",
                dataType: "json"
            }
        }
    }),
    isIDPlurimediaFULL() {
        // if (undifined or null ) 
        //if(!this.get("ID_PLURIMEDIA"))
        //    return false;
        //else
        //    return true
        return !(!this.get("ID_PLURIMEDIA"));
    },
    isIDPlurimediaEmpty(){
        return !this.isIDPlurimediaFULL();
    },
    closeMAJIDPlurimedia() {
        navigationContext.closeKendoWindow();
    },
    findIdPlurimedia() {
        if (NeoValidate("#panelMAJIDPlurimedia") == false) {
            return;
        }
        let self = this;
        let item = this.getJSON();
        //items = { DATE_DIFFUSION: getJsonDate(item.DATE_DIFFUSION), TITRE_OEUV: item.TITRE_OEUV, CHAINE_CODE: item.CHAINE_CODE, ID_PLURIMEDIA: null };
        //console.log("item ==>  " + item);
        setElemProgress("panelMAJIDPlurimedia", true);

        $.post({
            url: urlWebApiOeuvreBaseUrl + "/FindIdPlurimedia",
            data: item,
            success: function (response) {
                setElemProgress("panelMAJIDPlurimedia", false);
                if (response != null) {
                    self.set("CHAINE_CODE", response.CHAINE_CODE);
                    self.set("ID_PLURIMEDIA", response.ID_PLURIMEDIA);
                    let lstHours = _.map(response.ID_PLURIMEDIA, function (index, item) { return { heure: moment(item).format("HH:mm"), idPlurimedia: index }; });
                    self.set("HourList", lstHours);
                    self.set("nbHoursPlurimedia", _.size(lstHours) > 1);
                    if (_.size(lstHours) == 1) {
                        self.set("selectedIdPlurimedia", lstHours[0]["idPlurimedia"]);
                    }
                }
                else
                    generateWithModal("Pas id Plurimédia pour les options choisies", "error")
            }
        });
    },
    HourList : [],
    setIdPlurimedia() {
        viewModelOeuvre.set("Plurimedia_Id", this.selectedIdPlurimedia);
        navigationContext.closeKendoWindow();
    },
    getJSON() {
        let item = this.toJSON();
        item = cloneObject(item);
        item = toJsonApiDates(item);
        //item.DATE_DIFFUSION= moment(item.DATE_DIFFUSION, "DD/MM/YYYY").format("DD/MM/YYYY")
        return item;
    },
});