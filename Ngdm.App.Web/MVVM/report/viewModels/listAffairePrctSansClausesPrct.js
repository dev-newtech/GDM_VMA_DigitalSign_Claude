bindReportListAffairePrctSansClausesPrctViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateSortie", paramValue: getJsonDate(this.paramDateSortie) },
                { paramName: "paramOeuvreCode", paramValue: this.paramOeuvreId() },
                { paramName: "paramCategorieOeuvre", paramValue: this.paramCategorieOeuvre() },
                { paramName: "paramTypeClause", paramValue: this.paramTypeClause() },
                { paramName: "paramSousTypeClause", paramValue: this.paramSousTypeClause() },
                { paramName: "paramTypeClauseLib", paramValue: this.paramTypeClauseLib() },
                { paramName: "paramSousTypeClauseLib", paramValue: this.paramSousTypeClauseLib() }
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "ListAffairePrctSansClausesPrct",
                reportKendoTitle: "Liste des Affaires % sans clauses de pourcentage",
                reportParams: paramArray
            };
            return objReportConfig;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramDateSortie: null,
        selectedOeuvre: null,
        selectedCategorieOeuvreItem: null,
        selectedTypeClause: null,
        selectedSousTypeClause: null,
        oeuvre: "",
        OEUV_ID: "",
        OEUV_TITR: "",
        // Edition params -  Start
        paramCategorieOeuvre: function () {
            if (this.selectedCategorieOeuvreItem) {
                return this.selectedCategorieOeuvreItem.CATE_OEUV_CODE;
            } else {
                return "";
            }
        },
        paramOeuvreId: function () {
            return this.OEUV_ID;

        },
        paramTypeClause: function () {
            if (this.selectedTypeClause) {
                return this.selectedTypeClause.TYCT_CODE;
            } else {
                return "";
            }
        },
        paramSousTypeClause: function () {
            if (this.selectedSousTypeClause) {
                return this.selectedSousTypeClause.STCO_CODE;
            } else {
                return "";
            }
        },
        paramTypeClauseLib: function () {
            if (this.selectedTypeClause) {
                return this.selectedTypeClause.TYCT_LIBE;
            } else {
                return "Tous";
            }
        },
        paramSousTypeClauseLib: function () {
            if (this.selectedSousTypeClause) {
                return this.selectedSousTypeClause.STCO_LIBE;
            } else {
                return "Tous";
            }
        },
        // Edition params -  End
       
        categorieOeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCategorieOeuvre",
                    dataType: "json"
                }
            }
        }),
        TypeClauseDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeCompteur",
                    dataType: "json"
                }
            }
        }),
        SousTypeClauseDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSousTypeCompteur",
                    dataType: "json"
                }
            }
        }),
        isToutesOeuvres: true,
        toutesOeuvresChanged: function () {
            this.set("OEUV_ID", "");
            switch (this.oeuvre.toUpperCase()) {
                case '':
                    this.set("isToutesOeuvres", true);
                    break;
                case 'SEULEMENT':
                    this.set("isToutesOeuvres", false);
                    break;
            }
        },
        typeClauseChanged: function () {
            this.set('SousTypeClauseDataSource', new kendo.data.DataSource({
                transport: {
                    read: {
                        url: urlWebApiRefDataBaseUrl + "/ListSousTypeCompteurByType",
                        data: { typeCompteur: this.selectedTypeClause.TYCT_CODE },
                        dataType: "json"
                    }
                }
            }))
        },
            selectOeuvre: function () {
            /*
      viewModel, urlList, listMode, popupTitle,
    popupWidth, popupHeight, selectionDisabled,
    showSelectionText, dataItemSelector_Bindings           
            */
            MvvmListSelector_Picker(
                  this
                , urlOeuvreListe
                , "MvvmSelector_Oeuvre"
                , "Oeuvres : Sélection",
                "1150px",
                "600px",
                false,
                true,
                {
                    DataMember: "OEUV_ID",
                    DataText: "OEUV_TITR",
                    DataSelectionMember: "OEUV_ID",
                    DataSelectionText: "OEUV_TITR"
                });
        },
        isInputValid: function () {
            if (this.isToutesOeuvres == false && this.paramOeuvreId() == "") {
                this.validationMessage = "Veuillez saisir une oeuvre";
                return false;
            }
            //tester la validité de la date de sortie si toutes 
            if (this.isToutesOeuvres == true && this.paramDateSortie && !kendo.parseDate(this.paramDateSortie)) {
                this.validationMessage = "Date de sortie invalide";
                return false;
            }
            return true;
        }
    };
    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListAffairePrctSansClausesPrct");

}

