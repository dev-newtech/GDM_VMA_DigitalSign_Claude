bindReportTableauDeSuiviEcheancesViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "DateFin", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramAgent", stiParam: "Agent", paramValue: this.paramAgent },
                { paramName: "paramMetier", stiParam: "Metier", paramValue: this.paramMetier },
                { paramName: "paramTypeEcheance", stiParam: "TypeEcheance", paramValue: this.paramTypeEcheance },
                { paramName: "paramTalent", stiParam: "Talent", paramValue: this.paramTalent },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'EditSuiviEcheNonFactAndFactImp',
                reportKendoTitle: this.getReportTitle(),
                reportFolder: "ReportGeneral",
                reportAppCode: "EDIT_ECHE",
                RemplirTamponMethodName: 'RempliTamponEditionEcheancesNonFactureesCertAndNotCert',
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramAgent: null,
        paramMetier: null,
        paramTypeEcheance: null,
        paramTalent: null,
        agentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgent",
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
        typeEcheanceDataSource: [
        { ItemCode: 0, ItemLabel: 'Echéances non facturées et facturées impayées' },
        { ItemCode: 1, ItemLabel: 'Echéances non facturées' },
        { ItemCode: 2, ItemLabel: 'Echéances non facturées certaines' },
        { ItemCode: 3, ItemLabel: 'Echéances non facturées incertaines' },
        { ItemCode: 4, ItemLabel: 'Echéances facturées impayées' },
        ],
        listTalentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiTalentBaseUrl + "/ListTalentPseuNomPren",
                    dataType: "json"
                }
            }
        }),
        getReportTitle() {
            if (!this.paramTypeEcheance) {
                return '';
            }
            else {
                return kendo.format('Etat des {0}', this.typeEcheanceDataSource.find(i => i.ItemCode == this.paramTypeEcheance).ItemLabel);
            }
        },
        isInputValid() {
            if (this.paramTailleMin > this.paramTailleMax) {
                this.validationMessage = "La taille minimum doit être inférieure à la taille maximun";
                return false;
            }
            return true;
        },
        displayReportCrystal() {
            this.processReportCrystal();
            let reportConfig = this.getReportConfig();
            let reportAppCode = kendo.format('{0}I', reportConfig.reportAppCode);
            fnGetCrystalReport(reportConfig.reportFolder, reportConfig.reportName, reportAppCode, reportConfig.reportKendoTitle, reportConfig.reportParams, "RempliTamponEditionEcheancesFactureesNonpayees");
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportTableauDeSuiviEcheances");
}