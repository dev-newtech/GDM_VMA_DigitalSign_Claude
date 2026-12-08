bindReportJournalDesFacturesEtDesAvoirsCommissionsViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramExerciceDebut", stiParam: "DebutExerciceDate", paramValue: getJsonDate(this.paramExerciceDebut) },
                { paramName: "paramExerciceFin", stiParam: "FinExerciceDate", paramValue: getJsonDate(this.paramExerciceFin) },
                { paramName: "paramSensTri", stiParam: "SensTri", paramValue: this.getSensTriIntValue(this.paramSensTri) },
                { paramName: "paramFacturesEtAvoirs", stiParam: "FacturesEtAvoirs", paramValue: this.getFacturesEtAvoirsIntValue(this.paramFacturesEtAvoirs) },
                { paramName: "paramType", stiParam: "Type", paramValue: this.getTypeIntValue(this.paramType) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "J_FACAVO_C",
                reportKendoTitle: "Journal des Factures et des Avoirs Commissions",
                reportName:"EditJournalFacturesAvoirsCommissions",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramExerciceDebut: moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantDebut).toDate(),
        paramExerciceFin: moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantFin).toDate(),
        paramFacturesEtAvoirs: 'Toutes',
        paramType: 'Tous',
        paramSensTri: 'ASC',

        getSensTriIntValue(sensTri) {
            switch (sensTri.toUpperCase()) {
                case "ASC":
                    return 0;
                case "DESC":
                    return 1;
            }
        },
        getFacturesEtAvoirsIntValue(facturesEtAvoirs) {
            switch (facturesEtAvoirs.toUpperCase()) {
                case "TOUTES":
                    return 0;
                case "TRANSFEREESENCOMPTABILITE":
                    return 1;
                default:
                    return "NONTRANSSFEREESENCOMPTABILITE";
            }
        },
        getTypeIntValue(type) {
            switch (type.toUpperCase()) {
                case "TOUS":
                    return 0;
                case "SURAVOIRSEULEMENT":
                    return 1;
                default:
                    return "SURFACTURESEULEMENT";
            }
        },
        isInputValid() {
            // Validation de l'intervale du contractant
            if (this.paramExerciceDebut && !kendo.parseDate(this.paramExerciceDebut)) {
                this.validationMessage = "Date de début d'exercice invalide";
                return false;
            }

            if (this.paramExerciceDebut && !this.paramExerciceFin) {
                this.validationMessage = "Veuillez saisir une date de fin d'exercice";
                return false;
            }

            if (this.paramExerciceFin && !this.paramExerciceDebut) {
                this.validationMessage = "Veuillez saisir une date de début d'exercice";
                return false;
            }

            if (this.paramExerciceFin && !kendo.parseDate(this.paramExerciceFin)) {
                this.validationMessage = "Date de fin d'exercice invalide";
                return false;
            }
            if (this.paramExerciceDebut && this.paramExerciceFin) {
                if (kendo.parseDate(this.paramExerciceDebut) > kendo.parseDate(this.paramExerciceFin)) {
                    this.validationMessage = "La date de début d'exercice doit être antérieure à la date de fin d'exercice";
                    return false;
                }
            }

            // Validation de l'intervale de la date
            if (this.isDateValueInputValid() == false) {
                return false;
            }

            if (kendo.parseDate(this.paramExerciceDebut) > kendo.parseDate(this.paramDateDebut) || kendo.parseDate(this.paramDateDebut) > kendo.parseDate(this.paramExerciceFin)) {
                this.validationMessage = "Veuillez saisir une date de début de période comprise dans l'exercice";
                return false;
            }
            
            if (kendo.parseDate(this.paramExerciceDebut) > kendo.parseDate(this.paramDateFin) || kendo.parseDate(this.paramDateFin) > kendo.parseDate(this.paramExerciceFin)) {
                this.validationMessage = "Veuillez saisir une date de début de période comprise dans l'exercice";
                return false;
            }
            return true;
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportJournalDesFacturesEtDesAvoirsCommissions");
}