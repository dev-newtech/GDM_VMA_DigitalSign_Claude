bindReportListTalentsDecedesViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramSautDePage", stiParam: "SautDePage", paramValue: this.paramSautDePage },
                { paramName: "paramTypeSelection", stiParam: "TypeSelection", paramValue: this.paramTypeSelection },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'EditionListeTalentDCD',
                reportKendoTitle: "Liste des Talents Décédés",
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_TAL_DCD",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramSautDePage: false,
        paramTypeSelection: '0',
        isInputValid() {
            return true;
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListTalentsDecedes");
}