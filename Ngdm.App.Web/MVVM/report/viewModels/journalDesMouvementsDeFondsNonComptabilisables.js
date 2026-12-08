bindReportJournalDesMouvementsDeFondsNonComptabilisablesViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTypeMvtsFonds", stiParam: "TymoCode", paramValue: this.paramTypeMvtsFonds },
                { paramName: "paramTotalisationsSeulement", stiParam: "Totalisations", paramValue: boolToIntValue(this.paramTotalisationsSeulement) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "ED_JMF_NC",
                reportKendoTitle: "Journal des Mouvements de Fonds Non Comptabilisables",
                reportName: "EditJournalMvtsFondsNonComptabilisables",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTypeMvtsFonds: null,
        paramTotalisationsSeulement: false,
        typeMvtsFondsDataSource: [
        { ItemCode: null, ItemLabel: 'Tous' },
        { ItemCode: 'CNE', ItemLabel: 'CNE' },
        { ItemCode: 'EDT', ItemLabel: 'EDT' },
        { ItemCode: 'VDC', ItemLabel: 'VDC' },
        ],

        isInputValid() {
            // Validation de l'intervale de la date
            return this.isDateValueInputValid();
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportJournalDesMouvementsDeFondsNonComptabilisables");
}