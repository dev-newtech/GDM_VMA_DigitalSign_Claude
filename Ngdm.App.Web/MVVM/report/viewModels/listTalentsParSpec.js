bindReportLisTalentsParSpecViewModel = function() {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramSpecCode", paramValue: this.paramSpecCode() },
                
            ];
            
            let objReportConfig = {
                // Définition des membres de base
                reportName: "listTalentsParSpec",
                reportKendoTitle: "Liste des talents par spécialité",
                reportParams: paramArray
            };
            return objReportConfig;
        },
        isInputValid: function () {
           return true
        }
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        selectedSpecialite: {},
       
        // Edition params -  Start
        
        paramSpecCode: function () {
            if (this.selectedSpecialite) {
                return this.selectedSpecialite.SPEC_CODE;
            } else {
                return "";
            }
        },
       
        // Edition params -  End
        specialiteListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSpecialite",
                    dataType: "json"
                }
            }
        }),
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportLisTalentsParSpec");
}


