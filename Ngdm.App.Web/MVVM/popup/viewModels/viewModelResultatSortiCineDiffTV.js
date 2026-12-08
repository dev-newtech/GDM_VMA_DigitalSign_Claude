var viewModelResultatSortiCineDiffTV = {};
var viewModelResultatCineClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    databind() {
        switch (viewModelContext.ecranAppelant()) {
            case "TabOeuvreListe":
                this.set("labeldateDiffTvOrSortieCinema", "Date sortie cinéma");
                break;
            case "TabCompteurListe":
                this.set("labeldateDiffTvOrSortieCinema", "Date diffusion");
                break;
        }
    },
    close() {
        navigationContext.closeKendoWindow();
    },
    chercherResultatCine() {
        let dateSortie = this.Date_Sortie_Cine;
        switch (viewModelContext.ecranAppelant()) {
            case "TabOeuvreListe":
                // html sortie cinema
                //https://stackoverflow.com/questions/37842231/webapi-2-post-with-single-string-parameter-not-wokring
                let folderName = moment(dateSortie, "dd/MM/YYYY").format("YYYY") + "" + moment(dateSortie, "dd/MM/YYYY").format("MM") + "" + moment(dateSortie, "dd/MM/YYYY").format("DD");
                setElemProgress("panelResultatCine", true);
                $.post({
                    url: urlWebApiOeuvreBaseUrl + "/ChercherResultatSortieCine",
                    data: "=" + folderName,
                    success: function (response) {
                        setElemProgress("panelResultatCine", false)
                        if (!response) {
                            generateWithModal("Aucune sortie cinéma pour cette date n'est disponible !", "warning")
                        }
                        else {
                            window.open('SortieCine/' + folderName + '/GDMWeb_ListSortieCine.html ', '_blank')
                        }
                    }
                });
                break;
            case "TabCompteurListe":
                // diffusion TV
                let folderNameDiffusion = moment(dateSortie, "dd/MM/YYYY").format("DD_MM_YYYY");
                $.post({
                    url: urlWebApiCompteurBaseUrl + "/ChercherDiffusionTV",
                    data: "=" + folderNameDiffusion,
                    success: function (response) {
                        setElemProgress("panelResultatCine", false)
                        if (!response) {
                            generateWithModal("Aucune diffusion TV pour cette date n'est disponible !", "warning")
                        }
                        else {
                            window.open('DiffTv/' + response + '.html', '_blank');
                        }
                    }
                });
                break;
        }
    },
    getJSON() {
        let item = this.toJSON();
        item = cloneObject(item);
        //    item = toJsonApiDates(item);
        return item;
    },
});