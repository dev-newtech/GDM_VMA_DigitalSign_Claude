bindReportListMandatViewModel = function() {

    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramMetierCode", paramValue: this.paramMetierCode() },
                { paramName: "paramAgentCode", paramValue: this.paramAgentCode() },
                { paramName: "paramStatutTalent", paramValue: this.paramStatutTalent() },
                { paramName: "paramTypeMandat", paramValue: this.paramTypeMandat() },
                { paramName: "paramTri", paramValue: this.paramTri },
                { paramName: "paramTriDirection", paramValue: this.paramTriDirection },

            ];
            let objReportConfig = {};
            if (this.mandatOption == 'AVEC_MANDAT') {
                objReportConfig = {
                    // Définition des membres de base
                    reportName: "listMandatAvec",
                    reportKendoTitle: "Liste des Mandats",
                    reportParams: paramArray
                }
            }
            else {
                objReportConfig = {
                    // Définition des membres de base
                    reportName: "listMandatSans",
                    reportKendoTitle: "Liste des Mandats",
                    reportParams: paramArray
                }
            }
            return objReportConfig;
        },
        isInputValid: function () {
           
            return true;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        
        paramTri: 'TALENT',
        paramTriDirection: 'ASC',

        mandatOption: 'AVEC_MANDAT',

        metierListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListMetier",
                    dataType: "json"
                }
            }
        }),
        typeMandatListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeMandat",
                    dataType: "json"
                }
            }
        }),
        activiteListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListActivite",
                    dataType: "json"
                }
            }
        }),   
        avecMandat() { return this.get('mandatOption') != 'AVEC_MANDAT' },
        paramMetierCode: function () {
            if (this.selectedMetier) {
                return this.selectedMetier.METI_CODE;
            } else {
                return "";
            }
        },
        metierLibele() {
            if (this.selectedMetier) {
                return this.selectedMetier.METI_LIBE;
            } else {
                return "";
            }
        },
        paramTypeMandat() {
            if (this.selectedTypeMandat) {
                return this.selectedTypeMandat.TYMA_CODE;
            } else {
                return "";
            }
        },
        typeMandatLibele() {
            if (this.selectedTypeMandat) {
                return this.selectedTypeMandat.TYMA_LIBE;
            } else {
                return "";
            }
        },
        paramAgentCode() {
            if (this.selectedAgent) {
                return this.selectedAgent.ItemCode;
            } else {
                return "";
            }
        },
        agentLibele() {
            if (this.selectedAgent) {
                return this.selectedAgent.ItemLabel;
            } else {
                return "";
            }
        },
        paramStatutTalent() {
            if (this.selectedStatuTalent) {
                return this.selectedStatuTalent.STAT_TALE_CODE;
            } else {
                return "";
            }
        },
        statutLibele() {
            if (this.selectedStatuTalent) {
                return this.selectedStatuTalent.STAT_TALE_LIBE;
            } else {
                return "";
            }
        },

        agentListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgent",
                    dataType: "json"
                }
            }
        }),
        statutTalentListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListStatutTalent",
                    dataType: "json"
                }
            }
        }),

    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListMandat");
}
