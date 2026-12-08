bindReportJournalDesAutresMouvementsDeFondsComptabilisablesViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramExerciceDebut", stiParam: "DebutExerciceDate", paramValue: getJsonDate(this.paramExerciceDebut) },
                { paramName: "paramExerciceFin", stiParam: "FinExerciceDate", paramValue: getJsonDate(this.paramExerciceFin) },
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTransfert", stiParam: "Transfert", paramValue: this.paramTransfert },
                { paramName: "paramTypeMvtsFonds", stiParam: "TymoCode", paramValue: this.paramTypeMvtsFonds },
                { paramName: "paramTotalisationsSeulement", stiParam: "Totalisations", paramValue: boolToIntValue(this.paramTotalisationsSeulement) },
                { paramName: "paramTri", stiParam: "Tri", paramValue: this.getTriIntValue(this.paramTri) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "E_JAMF_BC",
                reportKendoTitle: "Journal des Autres Mouvements de Fonds Comptabilisables",
                reportName: this.getReportName(),
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramExerciceDebut: moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantDebut).toDate(),
        paramExerciceFin: moment(toJsonApiDates(currentUserProfile).SocieteExercieCourantFin).toDate(),
        paramTransfert: 'T_NT',
        paramTypeMvtsFonds: null,
        paramTri: 'TYPE_DATE',
        paramTotalisationsSeulement: false,
        typeMvtsFondsDataSource: [
        { ItemCode: null, ItemLabel: 'Tous' },
        { ItemCode: 'ODD', ItemLabel: 'ODD' },
        { ItemCode: 'ODA', ItemLabel: 'ODA' },
        ],
        getReportName() {
            switch (this.getTriIntValue(this.paramTri)) {
                case 0:
                    return 'EditJournalAutresMvtsFondsComptabilisables';
                default:
                    return 'EditJournalAutresMvtsFondsComptabilisablesTriParDate';
            }
        },
        getTriIntValue(paramTri) {
            switch (paramTri.toUpperCase()) {
                case 'TYPE_DATE':
                    return 0;
                default:
                    return 1;
            }
        },

        isInputValid() {
            // Validation de l'intervale du d'exercice 
            if (!this.paramExerciceDebut) {
                this.validationMessage = "Veuillez saisir une date de début d'exercice";
                return false;
            }
            if (this.paramExerciceDebut && !kendo.parseDate(this.paramExerciceDebut)) {
                this.validationMessage = "Date de début d'exercice invalide";
                return false;
            }
            if (!this.paramExerciceFin) {
                this.validationMessage = "Veuillez saisir une date de fin d'exercice";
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
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportJournalDesAutresMouvementsDeFondsComptabilisables");
}