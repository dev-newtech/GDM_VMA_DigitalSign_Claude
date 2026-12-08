function bindReportAffairesNonTermineesSansContrat(popupArgs) {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            let paramArray = [
                { paramName: "paramAffaireAvecEcheance", stiParam: "paramAffaireAvecEcheance", paramValue: this.paramAffaireAvecEcheance },
                { paramName: "paramSelectionParAssistante", stiParam: "paramSelectionParAssistante", paramValue: this.paramSelectionParAssistante },
                { paramName: "paramAssistanteCode", stiParam: "paramAssistanteCode", paramValue: this.paramAssistanteCode },
                { paramName: "remplirTamponMethodName", stiParam: "remplirTamponMethodName", paramValue: popupArgs.remplirTamponMethodName },
            ];

            let objReportConfig = {}
            objReportConfig = {
                // Définition des membres de base
                reportName: "EditionListeContrats",
                reportKendoTitle: popupArgs.popupTitle,
                reportAppCode: "ED_LIS_CON",
                reportFolder: "ReportGeneral",
                reportParams: paramArray
            }
            return objReportConfig;
        },

    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramAffaireAvecEcheance: false,
        paramAssistanteCode: null,
        paramSelectionParAssistante: "TOUTES",

        assistanteDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAssistante",
                    dataType: "json",
                }
            }
        }),

        isInputValid: function () {
            if (this.paramSelectionParAssistante == "UNIQUEMENT" && this.paramAssistanteCode == null) {
                generateWithModal("Choisissez une assistante avant validation !!!", 'error');
                return false;
            }
            return true;
        },
        isSpecificAssistante() {
            return (this.get("paramSelectionParAssistante") == "UNIQUEMENT")
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportAffairesNonTermineesSansContrat");
}