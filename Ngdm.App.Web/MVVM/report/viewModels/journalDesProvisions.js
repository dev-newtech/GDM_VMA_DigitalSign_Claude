bindReportJournalDesProvisionsViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramExerciceDebut", stiParam: "DebutExerciceDate", paramValue: getJsonDate(this.paramExerciceDebut) },
                { paramName: "paramExerciceFin", stiParam: "FinExerciceDate", paramValue: getJsonDate(this.paramExerciceFin) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "J_PREVISIO",
                reportKendoTitle: "Journal des Provisions",
                reportName: "EditJournalProvision",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramExerciceDebut: moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantDebut).toDate(),
        paramExerciceFin: moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantFin).toDate(),

        isInputValid() {
            // Validation de l'intervale du d'exercice 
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

            return true;
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportJournalDesProvisions");
}