bindReportListDeDetailDeVentilationDesMvtsDeFondsComptabilisablesViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTypeMvtsFonds", stiParam: "TymoCode", paramValue: this.paramTypeMvtsFonds },
                { paramName: "paramTriMajeur", stiParam: "TriMajeur", paramValue: boolToIntValue(this.paramTriMajeur) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "ED_LDVMFC",
                reportKendoTitle: "Liste de Détail des Ventilations des Mouvements de Fonds Comptabilisables",
                reportName: this.getReportName(),
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTypeMvtsFonds: null,
        paramTriMajeur: false,
        typeMvtsFondsDataSource: [
        { ItemCode: null, ItemLabel: 'Tous' },
        { ItemCode: 'CHV', ItemLabel: 'CHV' },
        { ItemCode: 'ODD', ItemLabel: 'ODD' },
        { ItemCode: 'ODA', ItemLabel: 'ODA' },
        { ItemCode: 'VIR', ItemLabel: 'VIR' },
        ],
        getReportName() {
            if (this.paramTriMajeur == false) {
                return 'EditListeDetailVentilationsMvtsFondsCompta';
            }
            else {
                return 'EditListeDetailVentilationsMvtsFondsCompta2';
            }
        },

        isInputValid() {
            // Validation de l'intervale de la date
            if (!this.paramDateDebut) {
                this.validationMessage = "Veuillez saisir une date de début";
                return false;
            }
            if (!this.paramDateFin) {
                this.validationMessage = "Veuillez saisir une date de fin";
                return false;
            }
            if (this.isDateValueInputValid() == false) {
                return false;
            }

            let excerciceDebut = currentUserProfile.SocieteExercieCourantDebut;
            let excerciceFin = currentUserProfile.SocieteExercieCourantFin;
            if (kendo.parseDate(this.paramDateDebut) < kendo.parseDate(excerciceDebut) || kendo.parseDate(this.paramDateDebut) > kendo.parseDate(excerciceFin)) {
                this.validationMessage = "Veuillez saisir un début de période compris dans l'exercice";
                return false;
            }
            if (kendo.parseDate(this.paramDateFin) < kendo.parseDate(excerciceDebut) || kendo.parseDate(this.paramDateFin) > kendo.parseDate(excerciceFin)) {
                this.validationMessage = "Veuillez saisir une fin de période compris dans l'exercice";
                return false;
            }

        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListDeDetailDeVentilationDesMvtsDeFondsComptabilisables");
}