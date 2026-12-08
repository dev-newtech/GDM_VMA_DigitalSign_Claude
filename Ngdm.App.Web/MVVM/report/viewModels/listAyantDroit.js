bindReportAyantDroitViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramSupp", paramValue: this.paramSupp },
                { paramName: "parambTalent", paramValue: this.parambTalent },
                

            ];
            let objReportConfig = {};
            if (this.paramSupp) {
                if (!this.parambTalent) {
                    objReportConfig = {
                        // Définition des membres de base
                        reportName: "listAyantDroitNonSupp",
                        reportKendoTitle: "Liste des Ayants Droits",
                        reportParams: paramArray
                    }
                }
                else {
                    objReportConfig = {
                        // Définition des membres de base
                        reportName: "listAyantDroitDetail",
                        reportKendoTitle: "Liste des Ayants Droits",
                        reportParams: paramArray
                    }
                }
                ;
            }
            else {
                objReportConfig = {
                    // Définition des membres de base
                    reportName: "listAyantDroitDetail",
                    reportKendoTitle: "Liste des Ayants Droits",
                    reportParams: paramArray
                }
            }
            return objReportConfig;
        },
        isInputValid: function () {
            
            return true;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {

        paramSupp: false,
        parambTalent: true,
       
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportLisAyantDroit");

}



