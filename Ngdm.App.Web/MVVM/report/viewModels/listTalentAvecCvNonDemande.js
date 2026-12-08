bindReportListTalentAvecCvNonDemandeViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramMetier", stiParam: "Metier", paramValue: this.paramMetier },
                { paramName: "paramStatutTalent", stiParam: "Statut", paramValue: this.paramStatutTalent },
                { paramName: "paramAgent", stiParam: "Agent", paramValue: this.paramAgent },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'ListeDesTalentsAvecCvNonDemande',
                reportKendoTitle: "Liste du Planning",
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_LIS_TAC",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramStatutTalent: null,
        paramMetier: null,
        paramAgent: null,
        statutTalentListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListStatutTalent",
                    dataType: "json"
                }
            }
        }),
        metierDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListMetier",
                    dataType: "json"
                }
            }
        }),
        agentListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgent",
                    dataType: "json"
                }
            }
        }),
        isInputValid() {
            return true;
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportTalentAvecCvNonDemande");
}