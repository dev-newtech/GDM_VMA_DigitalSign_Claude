bindReportListOeuvresSansAffaireViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.getDateFin(this.paramDateFin)) },
                { paramName: "paramSociete", stiParam: "SocieteCode", paramValue: this.paramSociete },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_LIS_OSA",
                reportKendoTitle: 'Liste des oeuvres sans affaires',
                reportName: 'EditListeOeuvresSansAffaires',
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramSociete: null,
        societeDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiServiceBaseUrl + "/GetListSocieteAccessible",
                    dataType: "json"
                }
            }
        }),
        getDateFin(dateDefin) {
            return new Date(dateDefin.setDate(dateDefin.getDate() + 1));
        },
        isInputValid() {
            // Validation de l'intervale de la date
            if (!this.paramDateDebut) {
                this.validationMessage = "Veuillez saisir une date de début";
                return false;
            }
            if (!this.paramDateFin) {
                this.validationMessage = "Veuillez saisir une date de fin";
                return false;
            }
            if (this.isDateValueInputValid() == false) {
                return false;
            }
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListOeuvresSansAffaire");
}