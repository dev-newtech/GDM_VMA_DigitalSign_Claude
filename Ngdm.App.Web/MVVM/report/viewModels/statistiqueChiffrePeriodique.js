function bindReportStatistiqueChiffrePeriodique() {

    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramMois", stiParam: "paramMois", paramValue: this.paramMois },
                { paramName: "paramDateChoisie", stiParam: "paramDateChoisie", paramValue: this.paramDateChoisie },
                { paramName: "paramAnnee", stiParam: "paramAnnee", paramValue: this.paramAnnee },
                { paramName: "paramChiffreQuotidienMensuel", stiParam: "paramChiffreQuotidienMensuel", paramValue: this.paramChiffreQuotidienMensuel },
                { paramName: "paramAvecDetailSecteurACTI", stiParam: "paramAvecDetailSecteurACTI", paramValue: this.paramAvecDetailSecteurACTI },
                { paramName: "paramFacturation", stiParam: "paramFacturation", paramValue: this.paramFacturation },
            ];

            let objReportConfig = {}
            objReportConfig = {
                // Définition des membres de base
                reportName: "EditionStatistiqueChiffre",
                reportKendoTitle: "",
                reportAppCode: "ED_STA_CHF",
                reportFolder: "ReportGeneral",
                reportParams: paramArray
            }
            return objReportConfig;
        },

    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {

        paramMois: null,
        paramAnnee: null,
        paramChiffreQuotidienMensuel: "quotidien",
        paramAvecDetailSecteurACTI: true,
        paramFacturation: true,
        paramDateChoisie: null,
        isInputValid: function () {


            return true;
        },
        isChiffreMensuel() {
            return (this.get("paramChiffreQuotidienMensuel") == "mensuel");
        },
        isChiffreQuotidien() {
            return (this.get("paramChiffreQuotidienMensuel") == "quotidien");
        },
        displayReportCrystal() {
            let reportConfig = this.getReportConfig();
            fnGetCrystalReport(reportConfig.reportFolder,
                               reportConfig.reportName,
                               reportConfig.reportAppCode,
                               reportConfig.reportKendoTitle,
                               reportConfig.reportParams);
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportStatistiqueChiffrePeriodique");

}
