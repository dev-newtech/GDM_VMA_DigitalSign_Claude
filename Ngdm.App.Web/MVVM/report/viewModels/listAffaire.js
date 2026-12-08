bindReportListAffaireViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramIdTalent", paramValue: this.paramIdTalent() },
                { paramName: "paramStatutAffaire", paramValue: this.paramStatutAffaire },
                { paramName: "paramTriMajeurAgent", paramValue: this.paramTriMajeurAgent },
                { paramName: "paramTriMajeurComptable", paramValue: this.paramTriMajeurComptable }
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: this.reportName(),
                reportKendoTitle: "Liste des affaires",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {

        reportName: function () {
            if (this.get("paramTriMajeurAgent"))
                return "ListAffaireTriMajAgent";
            else if (this.get("paramTriMajeurComptable"))
                return "ListAffaireTriMajComptable";
            else return 'ListAffaire'
        },

        TALE_ID: "",
        TALE_NOM: "",

        // Edition params -  Start
        paramStatutAffaire: 'AFF_NON_VALIDEES',
        paramTriMajeurAgent: false,
        paramTriMajeurComptable: false,
        // Edition params -  End

        paramIdTalent: function () {
            if (this.TALE_ID == "") {
                return "0"
            }
            else { return this.TALE_ID }

        },
        triMajeurAgentIsEnabled: function () {
            return !this.get("paramTriMajeurComptable");
        },
        triMajeurComptableIsEnabled: function () {
            return !this.get("paramTriMajeurAgent");
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListAffaire");
}

