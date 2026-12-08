bindReportTalentSoumisATVAViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "EDIT_TVA",
                reportKendoTitle: "Liste des Talents et AYD Soumis à TVA",
                reportName: "EditionTalentTVA",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        isDateValueInputValid(){
            return true;
        },
        isInputValid() {
            // Validation de l'intervale de la date
            if (!this.paramDateDebut) {
                this.validationMessage = "Veuillez saisir une date";
                return false;
            }
            if (this.paramDateDebut && !kendo.parseDate(this.paramDateDebut)) {
                this.validationMessage = "Veuillez saisir une date valide";
                return false;
            }
            return true;
        }

    };
    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportTalentSoumisATVA");
}