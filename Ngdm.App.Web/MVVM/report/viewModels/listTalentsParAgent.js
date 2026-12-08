bindReportLisTalentsParAgentViewModel = function() {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {

            let paramArray = [
                { paramName: "paramAgentCode", paramValue: this.paramAgentCode() },
                { paramName: "paramSansFrais", paramValue: this.paramSansFrais },
                { paramName: "paramAgentFullName", paramValue: this.paramAgentFullName() },
               
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "listTalentsParAgent",
                reportKendoTitle: "Liste des talents par agent",
                reportParams: paramArray
            };
            return objReportConfig;
        },
        isInputValid: function () {
            if (!this.paramAgentCode()) {
                this.validationMessage = "Veuillez sélectionner un agent";
                return false;
            }
            return true;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        selectedAgent: {},

        // Edition params -  Start

        paramAgentCode: function () {
            if (this.selectedAgent) {
                return this.selectedAgent.ItemCode;
            } else {
                return "";
            }
        },
        changevalue: function () { console.log('selectedAgent', !this.paramAgentCode()) },
        paramAgentFullName: function () {
            if (this.selectedAgent) {
                return this.selectedAgent.ItemLabel;
            } else {
                return "";
            }
        },
        paramSansFrais: false,
        // Edition params -  End
        agentListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgent",
                    dataType: "json"
                }
            }
        }),

    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportLisTalentsParAgent");
}


