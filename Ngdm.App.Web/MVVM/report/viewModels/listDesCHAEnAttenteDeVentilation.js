bindReportlistDesCHAEnAttenteDeVentilationViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTypeSelectionComptable", stiParam: "TypeSelectionComptable", paramValue: this.getTypeComptIntValue(this.paramTypeSelectionComptable) },
                { paramName: "paramComptableDebut", stiParam: "ComptableDebut", paramValue: this.paramComptableDebutCHA },
                { paramName: "paramComptableFin", stiParam: "ComptableFin", paramValue: this.paramComptableFinCHA },
                { paramName: "paramTri", stiParam: "Tri", paramValue: this.getTriIntValue() },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "ED_LIS_CHA",
                reportKendoTitle: "Liste des CHA en attente de Ventilation",
                reportName: "EditListeCHAattenteVentilation",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTypeSelectionComptable: 'TOUS',
        paramComptableDebutCHA: 'AMC',
        paramComptableFinCHA: 'ZAE',
        comptableDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractantComptableStat",
                    dataType: "json"
                }
            }
        }),
        isTypeComptableInterval() {
            return this.get('paramTypeSelectionComptable') == 'INTERVAL';
        },
        triText() {
            switch (this.get('paramTypeSelectionComptable')) {
                case 'TOUS':
                    this.set('paramComptableDebut', null);
                    this.set('paramComptableFin', null);
                    return 'Tri sur comptable, n° de CHA';
                default:
                    //this.set('paramComptableDebut', 'AMC');
                    //this.set('paramComptableFin', 'ZAE');
                    return 'Tri sur n° de CHA';
            }
        },
        getTriIntValue() {
            switch (this.paramTypeSelectionComptable.toUpperCase()) {
                case 'TOUS':
                    return 0;
                default:
                    return 1;
            }
        },
        getTypeComptIntValue(TypeComptable) {
            switch (TypeComptable.toUpperCase()) {
                case 'TOUS':
                    return 0;
                case 'INTERVAL':
                    return 1;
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
            return this.isDateValueInputValid();
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportlistDesCHAEnAttenteDeVentilation");
}