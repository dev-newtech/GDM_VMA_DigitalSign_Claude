bindReportDecompteMetterAJourViewModel = function() {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramCategorieOeuvreCode", paramValue: this.paramCategorieOeuvreCode() },
                { paramName: "paramTypeClause", paramValue: this.paramTypeClause() },
                { paramName: "paramCatOeuvreLibe", paramValue: this.paramCatOeuvreLibe() },


            ];
            let objReportConfig = {};
           
                    objReportConfig = {
                        // Définition des membres de base
                        reportName: "listDecompteAMAJ",
                        reportKendoTitle: "Liste des Décomptes à metter à jour",
                        reportParams: paramArray
                    }
                
               
            return objReportConfig;
        },
        isInputValid: function () {
            
            return true;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        selectedCategorieOeuvre: null,
        selectedTypeClause: null,
        TypeClauseListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeCompteur",
                    dataType: "json"
                }
            }
        }),
        categorieOeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCategorieOeuvre",
                    dataType: "json"
                }
            }
        }),
        paramCategorieOeuvreCode: function () {
            if (this.selectedCategorieOeuvre) {
                return this.selectedCategorieOeuvre.CATE_OEUV_CODE;
            } else {
                return "";
            }
        },
        paramCatOeuvreLibe() {
            if (this.selectedCategorieOeuvre) {
                return this.selectedCategorieOeuvre.CATE_OEUV_LIBE;
            } else {
                return "";
            }
        },
        paramTypeClause: function () {
            if (this.selectedTypeClause) {
                return this.selectedTypeClause.TYCT_CODE;
            } else {
                return "";
            }
        },
    };

        // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportLisDecompteMAJ");
}



