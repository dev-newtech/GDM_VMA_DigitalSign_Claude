function bindReportEditionStatistiqueRecapitulation() {

    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            let paramArray = [
                { paramName: "paramAnnee", stiParam: "paramAnnee", paramValue: this.paramAnnee },
                { paramName: "paramOption", stiParam: "paramOption", paramValue: this.paramOption },
                { paramName: "paramEditionFormatComptable", stiParam: "paramEditionFormatComptable", paramValue: this.paramEditionFormatComptable },
                { paramName: "paramAgent", stiParam: "paramAgent", paramValue: this.paramAgent },
                { paramName: "paramAgentCode", stiParam: "paramAgentCode", paramValue: this.paramAgentCode },
                { paramName: "paramEtatSynthese", stiParam: "paramEtatSynthese", paramValue: this.paramEtatSynthese },
            ];

            let objReportConfig = {}
            objReportConfig = {
                // Définition des membres de base
                reportName: "",
                reportKendoTitle: "EditionStatistiqueRecapitulation",
                reportAppCode: "",
                reportFolder: "ReportGeneral",
                reportParams: paramArray
            }
            return objReportConfig;
        },

    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {

        paramOption: "FACTURATIONS",
        paramAnnee: moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantDebut).year(),
        paramEditionFormatComptable: false,
        paramAgent: "TOUS",
        paramAgentCode: null,
        paramEtatSynthese: "SANS_SYNTHESE",
        yearLabel: `   /  ${moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantDebut).year() +1} (aaaa)`,
        validationMessage : "",
        isInputValid: function () {
            if (NeoValidate("#panelReportEditionStatistiqueRecapitulation") == false) {
                this.set("validationMessage", "Entrées non valides"); 
                return false;
            }
            if (this.paramAnnee > moment(new Date(), "DD/MM/YYYY").year()) {
                this.set("validationMessage", "Année non valide!");
                return false;
            }
            //  ' vérification de la saisie de l'agent
            if (this.paramAgent == "SEULEMENT") {
                if (this.paramAgentCode == null) {
                    this.set("validationMessage", "Veuillez saisir un agent");
                    return false;
                }
            }
            this.set("validationMessage", ""); 
            return true;
        },
        nextYear() {

            // SI le mois de début de l'exercice en cours est Janvier, ne pas gérer la notion de Y+1
            if (moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantDebut).month() == 1){
                return null;
            }
            if (!this.get("paramAnnee")) {
                return null;
            }
            if (NeoValidate("#panelReportEditionStatistiqueRecapitulation") == false) {
                return null;
            }
            if (this.get("paramAnnee") > moment(new Date(), "DD/MM/YYYY").year()) {
                return null;
            }
            return moment(`01/01/${this.get("paramAnnee")}`, "DD/MM/YYYY").add(1, 'y').year();
        }
        , setYearData() {
            this.set("yearLabel", "(aaaa)");

            if (!this.isInputValid()) {
                return;
            }
            if (this.nextYear())
                this.set("yearLabel", `/  ${this.nextYear()} (aaaa)`);
        }
        ,isSeuelentChecked() {
            //if(this.get(""))
            return (this.get("paramAgent") == "SEULEMENT");
        },
        isEtatSynthese() {
            if (this.get("paramEtatSynthese") == "SANS_SYNTHESE") {
                return true;
            } else {
                this.set("paramAgent", "TOUS");
                return false;
            }
        },
        loadReport: function (windowName, reportTemplateName, appCode) {
            let reportConfig = this.getReportConfig();
            reportConfig.reportName = reportTemplateName;
            let reportConfigItem = JSON.stringify(reportConfig)
            fnGetCrystalReport(reportConfig.reportFolder, reportConfig.reportName, appCode, reportConfig.reportKendoTitle, reportConfig.reportParams, null, windowName);

        },
        getReportNamesAndAppCode() {
            let paramArray = [];
            if (this.paramEtatSynthese != "UNIQUEMENT_SYNTHESE") {
                paramArray.push({ reportName: 'EditionStatistiqueRecapitulation', appCode: 'ED_STA_REC' });
            }
            if (this.paramEtatSynthese != "SANS_SYNTHESE") {

                paramArray.push({ reportName: 'EditionStatistiqueRecapitulationSynthese', appCode: 'ED_STA_SYN' });
                paramArray.push({ reportName: 'EditionStatistiqueRecapitulationSyntheseMois', appCode: 'ED_SYN_MOI' });
            }
            return paramArray;
        },
        agentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiAgentBaseUrl + "/ListeAgentBySociete",
                    data: { sociCode: currentUserProfile.UserSocieteCode },
                    dataType: "json"
                }
            }
        }),
        displayReportCrystal() {
            let self = this;
            let reportNamesAndAppCode = this.getReportNamesAndAppCode();
            if (this.isInputValid()) {
                reportNamesAndAppCode.forEach(function (value, index) {
                    let windowName = kendo.format("editionWindow{0}", index);
                    self.loadReport(windowName, value.reportName, value.appCode);
                });
            }
        },
    };
    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportEditionStatistiqueRecapitulation");
}
