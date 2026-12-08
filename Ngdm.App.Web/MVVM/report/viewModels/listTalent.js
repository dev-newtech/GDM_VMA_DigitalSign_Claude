bindReportListTalentViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "paramDateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "paramDateFin", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramNomTalent", stiParam: "paramNomTalent", paramValue: this.paramNomTalent },
                { paramName: "paramPrenomTalent", stiParam: "paramPrenomTalent", paramValue: this.paramPrenomTalent },
                { paramName: "paramStatut", stiParam: "paramStatut", paramValue: this.paramStatut() },
                { paramName: "paramSexe", stiParam: "paramSexe", paramValue: this.paramSexe() },
                { paramName: "paramAgent", stiParam: "paramAgent", paramValue: this.paramAgent() },
                { paramName: "paramAssistant", stiParam: "paramAssistant", paramValue: this.paramAssistant() },
                { paramName: "paramPresse", stiParam: "paramPresse", paramValue: this.paramPresse() },
                { paramName: "paramComptable", stiParam: "paramComptable", paramValue: this.paramComptable() },
                { paramName: "paramSpecialite", stiParam: "paramSpecialite", paramValue: this.paramSpecialite() },
                { paramName: "paramInclusexclus", stiParam: "paramInclusexclus", paramValue: this.paramInclusexclus() },
                { paramName: "paramTri", stiParam: "paramTri", paramValue: this.paramTri },
                { paramName: "paramInclureNumTel", stiParam: "paramInclureNumTel", paramValue: boolToIntValue(this.paramInclureNumTel) },
                { paramName: "paramInclureNumPortable", stiParam: "paramInclureNumPortable", paramValue: boolToIntValue(this.paramInclureNumPortable) },
                { paramName: "paramInclureNomReel", stiParam: "paramInclureNomReel", paramValue: boolToIntValue(this.paramInclureNomReel) },
                { paramName: "paramInclureDonneeRIB", stiParam: "paramInclureDonneeRIB", paramValue: boolToIntValue(this.paramInclureDonneeRIB) },
                { paramName: "paramlisteSimplifie", stiParam: "paramlisteSimplifie", paramValue: this.listeSimplifie },
               // MCA :vu avec sst 05/06/2018 : ticket 458 : afficher l edition sans send mail
               // { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: this.isEditionList() == false },

            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportGeneral",
                reportAppCode: this.getReportAppCode(),
                reportName: this.getReportName(),
                reportKendoTitle: this.getReportTitle(),
                reportParams: paramArray
            };
            return objReportConfig;
        },
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        // Edition params -  Start
        paramInclureNumTel: false,
        paramInclureNumPortable: false,
        paramInclureNomReel: false,
        paramInclureDonneeRIB: false,

        paramSpecialite: function () {
            if (this.selectedSpecialite) {
                return this.selectedSpecialite.SPEC_CODE;
            } else {
                return "";
            }
        },
        paramInclusexclus: function () {
            if (this.selectedInclusExclus) {
                return this.selectedInclusExclus.ItemCode;
            } else {
                return "";
            }
        },
        paramAgent: function () {
            if (this.selectedAgent) {
                return this.selectedAgent.ItemCode;
            } else {
                return "";
            }
        },
        paramAssistant: function () {
            if (this.selectedAssistant) {
                return this.selectedAssistant.ASSI_CODE;
            } else {
                return "";
            }
        },
        paramStatut: function () {
            if (this.selectedStatuTalent) {
                return this.selectedStatuTalent.STAT_TALE_CODE;
            } else {
                return "";
            }
        },
        paramSexe: function () {
            if (this.selectedSexe) {
                return this.selectedSexe.ItemCode;
            } else {
                return "";
            }
        },
        paramPresse: function () {
            if (this.selectedPresse) {
                return this.selectedPresse.PRES_CODE;
            } else {
                return "";
            }
        },
        paramComptable: function () {
            if (this.selectedComptable) {
                return this.selectedComptable.COMP_CODE;
            } else {
                return "";
            }
        },
        paramNomTalent: '',
        paramPrenomTalent: '',
        paramTri: 'TALENT',
        // Edition params -  End

        //les object de binding des combobox
        sexeDataSource: [{ ItemCode: 'H', ItemLabel: 'Homme' }, { ItemCode: 'F', ItemLabel: 'Femme' }, { ItemCode: 'S', ItemLabel: 'Autre' }],
        statutTalentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListStatutTalent",
                    dataType: "json"
                }
            }
        }),
        agentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgent",
                    dataType: "json"
                }
            }
        }),
        assistantDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAssistante",
                    dataType: "json"
                }
            }
        }),
        presseDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListPresse",
                    dataType: "json"
                }
            }
        }),
        comptableDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCompta",
                    dataType: "json"
                }
            }
        }),
        specialiteDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSpecialite",
                    dataType: "json"
                }
            }
        }),
        inclusExclusDataSource: [{ ItemCode: 'Inclus', ItemLabel: 'Inclus' }, { ItemCode: 'Exclus', ItemLabel: 'Exclus' }],
        listeSimplifie: false,
        formatEdition: 'LISTE',
        isEditionList: function () {
            switch (this.get("formatEdition").toUpperCase()) {
                case 'LISTE':
                    return true;
                case 'FICHE_INDIVIDUELLE':
                    this.set("listeSimplifie", false);
                    return false;
            }
        },
        getReportName() {
            switch (this.get("formatEdition").toUpperCase()) {
                case 'LISTE':
                    return "EditListeTalents";
                case 'FICHE_INDIVIDUELLE':
                    //NBA: le 27/06/2019 fiche 789
                    return kendo.format("EditFicheTalents {0}", currentUserProfile.UserSocieteLoginCode);
                     //return kendo.format("EditFicheTalents {0}",  currentUserProfile.UserSocieteCode);
           }
        },
        getReportTitle() {
            switch (this.get("formatEdition").toUpperCase()) {
                case 'LISTE':
                    return "Liste des talents";
                case 'FICHE_INDIVIDUELLE':
                    return "";
            }
        },
        getReportAppCode: function () {
            switch (this.get("formatEdition").toUpperCase()) {
                case 'LISTE':
                    return 'ED_LIS_TAL';
                case 'FICHE_INDIVIDUELLE':
                    return 'ED_FIC_TAL';
            }
        },
        displayCrystallReport() {
            switch (this.get("formatEdition").toUpperCase()) {
                case 'LISTE':
                    this.processReportCrystal();
                    break;
                case 'FICHE_INDIVIDUELLE':
                    let reportConfig = this.getReportConfig();
                    fnGetCrystalReport(reportConfig.reportFolder, reportConfig.reportName, reportConfig.reportAppCode, reportConfig.reportKendoTitle, reportConfig.reportParams);
                    break;
            }
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListTalent");
}

