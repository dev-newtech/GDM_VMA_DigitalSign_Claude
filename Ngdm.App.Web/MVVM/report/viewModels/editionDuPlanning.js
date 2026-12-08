bindReportEditionDuPlanningViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "TALE_ID", stiParam: "TALE_ID", paramValue: this.TALE_ID },
                { paramName: "selectionParTalent", stiParam: "selectionParTalent", paramValue: this.isSelectionParTalent() },
                { paramName: "paramAgent", stiParam: "Agent", paramValue: this.paramAgent },
                { paramName: "paramFicheComplete", stiParam: "FicheComplete", paramValue: this.paramFicheComplete },
                { paramName: "paramTypePeriodeInterval ", stiParam: "PeriodeInterval", paramValue: this.isTypePeriodeInterval() },
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramDateSelection", stiParam: "DateSelection", paramValue: getJsonDate(this.paramDateSelection) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'ListePlanning',
                reportKendoTitle: "",
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_LIS_PLA",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTypeSelection: 'PAR_TALENT',
        TALE_ID: null,
        paramAgent: null,
        paramFicheComplete: false,
        paramTypePeriode: 'INTERVAL',
        paramDateSelection: null,
        agentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgent",
                    dataType: "json"
                }
            }
        }),
        isSelectionParTalent() {
            return this.get('paramTypeSelection') == 'PAR_TALENT'
        },
        isTypePeriodeInterval() {
            return this.get('paramTypePeriode') == 'INTERVAL'
        },
        isInputValid() {
            //vérifiacation de la présence de l'Id du talent
            if (this.isSelectionParTalent() == true && !this.TALE_ID) {
                this.validationMessage = "Veuillez saisir un Id pour le talent";
                return false;
            }
            //vérification de la présence de l'agent
            if (this.isSelectionParTalent() == false && !this.paramAgent) {
                this.validationMessage = "Veuillez saisir un agent ";
                return false;
            }
            //si période mois années choisie
            if (this.paramTypePeriode == 'INTERVAL') {
                if (!this.paramDateDebut || !this.paramDateFin) {
                    this.validationMessage = "les dates indiquées sont incorrectes";
                    return false;
                }
                let dateIsValide = this.isDateValueInputValid();
                if (dateIsValide == true) {
                    this.set('paramDateDebut', new Date(this.paramDateDebut.getFullYear(), this.paramDateDebut.getMonth(), 01));
                    this.set('paramDateFin', new Date(this.paramDateFin.getFullYear(), this.paramDateFin.getMonth(), 01));
                }
                return dateIsValide;
            }
            else {
                //this.paramTypePeriode == 'VALEUR_UNIQUE'
                if (!this.paramDateSelection) {
                    this.validationMessage = "Veuillez saisir une date";
                    return false;
                }
                if (this.paramDateSelection && !kendo.parseDate(this.paramDateSelection)) {
                    this.validationMessage = "Date invalide";
                    return false;
                }
            }

            return true;
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportEditionDuPlanning");
}