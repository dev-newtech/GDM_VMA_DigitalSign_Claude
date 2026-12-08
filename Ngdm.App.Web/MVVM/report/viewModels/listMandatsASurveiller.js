bindReportListMandatsASurveillerViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTypeMandat", stiParam: "TypeMandat", paramValue: this.paramTypeMandat },
                { paramName: "paramAgentInterne", stiParam: "AgentInterne", paramValue: this.paramAgentInterne },
                { paramName: "paramAvecTaciteReconduction", stiParam: "SelectionSeulTacRecond", paramValue: this.paramAvecTaciteReconduction },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_LIS_MAS",
                reportKendoTitle: "Liste des mandats à surveiller",
                reportName: "EditListeMandatsRenouveler",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTypeMandat: null,
        paramAgentInterne: null,
        paramAvecTaciteReconduction: false,
        agentInterneDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgentInterne",
                    dataType: "json"
                }
            }
        }),
        typeMandatDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeMandatForEditionListMandatsASurveiller",
                    dataType: "json"
                }
            }
        }),

        isInputValid() {
            if (!this.paramDateFin) {
                this.set("paramDateFin", moment(new Date(), "DD/MM/YYYY").toDate());
            }
            if (!this.paramDateDebut) {
                generateWithModal("Veuillez saisir une date de début", 'error');
                return false;
            }
            if (this.paramDateDebut && this.paramDateFin) {
                if (kendo.parseDate(this.paramDateDebut) > kendo.parseDate(this.paramDateFin)) {
                    generateWithModal("La date de début doit être antérieure à la date de fin", 'error');
                    return false;
                }
            }
            return true;
        },
        displayReport: function () {
            if (this.isInputValid() == true) {
                let reportConfig = this.getReportConfig();
                fnGetCrystalReport(reportConfig.reportFolder,
                                   reportConfig.reportName, reportConfig.reportAppCode,
                                   reportConfig.reportKendoTitle, reportConfig.reportParams);
            }
        }
    };
    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListMandatsASurveiller");
}