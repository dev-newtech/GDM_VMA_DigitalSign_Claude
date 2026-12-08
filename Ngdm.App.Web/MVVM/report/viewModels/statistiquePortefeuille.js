function bindReportStatistiquePortefeuille() {

    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramMois", stiParam: "paramMois", paramValue: this.paramMois },
                { paramName: "paramNomMois", stiParam: "paramNomMois", paramValue: this.paramNomMois },
                { paramName: "paramAnnee", stiParam: "paramAnnee", paramValue: this.paramAnnee },
                { paramName: "paramSociete", stiParam: "paramSociete", paramValue: this.paramSociete },
                { paramName: "paramSocieteCode", stiParam: "paramSocieteCode", paramValue: this.paramSocieteCode },
                { paramName: "paramAffaireCheck", stiParam: "paramAffaireCheck", paramValue: this.paramAffaireCheck },
                { paramName: "paramEcheanceAbandonnees", stiParam: "paramEcheanceAbandonnees", paramValue: this.paramEcheanceAbandonnees }
                           ];

            let objReportConfig = {}
            objReportConfig = {
                // Définition des membres de base
                reportName: "EditionStatistiquePortefeuille",
                reportKendoTitle: "Portefeuille mensuel",
                reportAppCode: "ED_STA_POR",
                reportFolder: "ReportGeneral",
                reportParams: paramArray
            }
            return objReportConfig;
        },

    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {

        paramMois: null,
        paramNomMois: "",
        paramAnnee: null,
        paramSociete: "Toutes",
        paramSocieteCode: null,
        paramAffaireCheck: false,
        paramEcheanceAbandonnees: false,
        isInputValid: function () {

            if (this.paramSociete == "Uniquement" && this.paramSocieteCode == null) {
                generateWithModal("Veuillez saisir une société!!", 'error');
                return false;
            }

            return true;
        },
        isSpecificSociete(paramSociete) {

            return (this.get("paramSociete") == "Uniquement")
        },
        societeDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSocieteAccessible",
                    dataType: "json"
                }
            }
        }),
        displayReportCrystal() {

            let self = this;
            //processReportCrystal();
            let reportConfig = this.getReportConfig();
            if (this.paramSociete == "Toutes") {
                fnGetCrystalReport(reportConfig.reportFolder,
                        reportConfig.reportName, reportConfig.reportAppCode,
                        reportConfig.reportKendoTitle, reportConfig.reportParams,
                        null, reportConfig.reportName);

                let listSociete = this.societeDataSource.data();
                console.log("listSociete ", listSociete);
                listSociete.forEach(function (item, index) {
                    console.log("item", item);
                    console.log("index", index);
                    self.set("paramSocieteCode", item.SOCI_CODE);
                    reportConfig = self.getReportConfig();
                    fnGetCrystalReport(reportConfig.reportFolder,
                        reportConfig.reportName, reportConfig.reportAppCode,
                        reportConfig.reportKendoTitle, reportConfig.reportParams,
                        null, reportConfig.reportName + item.SOCI_CODE);

                });
                self.set("paramSocieteCode",null);
            }
            else {
                fnGetCrystalReport(reportConfig.reportFolder,
                       reportConfig.reportName, reportConfig.reportAppCode,
                       reportConfig.reportKendoTitle, reportConfig.reportParams);
            }
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportStatistiquePortefeuille");

}
