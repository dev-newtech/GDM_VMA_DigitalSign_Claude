bindReportListOeuvresModifieesViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "debutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "finDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramCategorieOeuvre", stiParam: "CategorieOeuvre", paramValue: this.paramCategorieOeuvre },
                { paramName: "paramTitre", stiParam: "Titre", paramValue: this.paramTitre },
                { paramName: "paramTri", stiParam: "Tri", paramValue: this.paramTri },
                { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: this.paramRecevoirMail },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'EditListeOeuvresModifiees',
                reportKendoTitle: "Liste des oeuvres modifiées",
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_OEU_MOD",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTitre: null,
        paramTri: '0',
        paramRecevoirMail: false,
        paramCategorieOeuvre: null,

        categorieOeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCategorieOeuvre",
                    dataType: "json"
                }
            }
        }),
        isInputValid() {
            return this.isDateValueInputValid();
        },
        sendAndProcessCrystalReport() {
            if (this.paramRecevoirMail == true) {
                let reportConfig = this.getReportConfig();
                fnGetCrystalReport(reportConfig.reportFolder, reportConfig.reportName, reportConfig.reportAppCode, reportConfig.reportKendoTitle, reportConfig.reportParams)
            }
            else {
                this.processReportCrystal();
            }
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListOeuvresModifiees");
}