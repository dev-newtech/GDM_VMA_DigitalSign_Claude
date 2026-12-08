bindReportListTalentSansAffaireDepuisViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramNombreAns", stiParam: "NbrAnne", paramValue: this.paramNombreAns },
                { paramName: "paramStatutTalent", stiParam: "StatutTalent", paramValue: this.paramStatutTalent },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'EditionListeTalentsSansAffaire',
                reportKendoTitle: "Liste du Planning",
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_LIS_TSA",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramNombreAns: null,
        paramStatutTalent: null,
        nombreAnsDataSource() {
            let nombreAnsDS = [];
            for (i = 1; i < 31; i++) {
                nombreAnsDS.push({ ItemCode: i, ItemLabel: i });
            }

            return nombreAnsDS;
        },
        statutTalentListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListStatutTalent",
                    dataType: "json"
                }
            }
        }),
        isInputValid() {
            if (!this.paramNombreAns) {
                this.validationMessage = "Veuillez choisir le nombre d'année";
                return false;
            }
            return true;
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportTalentSansAffaireDepuis");
}