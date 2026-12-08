bindReportLisTalentsTransViewModel = function() {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramSociOrigineCode", paramValue: this.paramSociOrigineCode() },
                { paramName: "paramAvecMandat", paramValue: this.paramAvecMandat },

            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "listTalentsTrans",
                reportKendoTitle: "Liste des talents transférés",
                reportParams: paramArray
            };
            return objReportConfig;
        },
        isInputValid: function () {
         
            return true;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {

        paramSociOrigineCode: function () {
            if (this.selectedSociOrigine) {
                return this.selectedSociOrigine.SOCI_CODE;
            } return "";
        },
        paramAvecMandat: false,
        societeListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSociete",
                    dataType: "json"
                }
            }
        }),

    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportLisTalentsTrans");
}

