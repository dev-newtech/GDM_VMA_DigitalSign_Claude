bindReportListAnniversaireViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", paramValue: getJsonDate(this.paramDateFin) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'ListeAnniversaire',
                reportKendoTitle: "Liste des anniversaires des talents",
                reportParams: paramArray
            };
            return objReportConfig;
        } 

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        isInputValid() {
            // Validation de la période
            if (!this.paramDateDebut) {
                this.validationMessage = "Date de début est obligatoire";
                return false;
            }

            if (!this.paramDateFin) {
                this.validationMessage = "Date de fin est obligatoire";
                return false;
            }

            //la période doit être au maximum de 1 an (on accepte des dates de même jour _
            // et de même mois avec une année différente
            let periode = Math.floor(kendo.parseDate(this.paramDateFin) - kendo.parseDate(this.paramDateDebut));
            //un an est egale a 31536000000
            if ((periode / 31536000000)>=1) {
                this.validationMessage = "Veuillez saisir 2 dates séparées de moins d'un an";
                return false;
            }
            return true;
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListAnniversaire");
}

