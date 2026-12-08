bindReportListOeuvreViewModel = function() {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTypeDate", paramValue: this.paramTypeDate },
                { paramName: "paramProducteurId", paramValue: this.paramProducteurId() },
                { paramName: "paramCategorieOeuvre", paramValue: this.paramCategorieOeuvre() },
                { paramName: "paramTri", paramValue: this.paramTri },
                { paramName: "paramPresentation", paramValue: this.paramPresentation }
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "listOeuvre",
                reportKendoTitle: "Liste des oeuvres",
                reportParams: paramArray
            };
            return objReportConfig;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        CONT_ID: "",
        CONT_NOM: "",
      
        selectedCategorieOeuvreItem: {},
        // Edition params -  Start
        paramTypeDate: "Creation",
        paramCategorieOeuvre: function () {
            if (this.selectedCategorieOeuvreItem) {
                return this.selectedCategorieOeuvreItem.CATE_OEUV_CODE;
            } else {
                return "";
            }
        },
        paramProducteurId: function () {
            if (this.CONT_ID=="") {
                return "";
            } else {
                return this.CONT_ID;
            }
        },
        paramTri: 'ALPH_TITR_OEUV',
        paramPresentation: false,
        // Edition params -  End
        selectContractant: function () {
            /*
      viewModel, urlList, listMode, popupTitle,
    popupWidth, popupHeight, selectionDisabled,
    showSelectionText, dataItemSelector_Bindings           
            */
            MvvmListSelector_Picker(
                  this
                , urlContractantListe
                , "MvvmSelector_Contractant"
                , "Contractants : Sélection",
                "1150px",
                "600px",
                false,
                true,
                {
                    DataMember: "CONT_ID",
                    DataText: "CONT_NOM",
                    DataSelectionMember: "CONT_ID",
                    DataSelectionText: "CONT_NOM"
                });
        },
        categorieOeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCategorieOeuvre",
                    dataType: "json"
                }
            }
        }),
        isInputValid: function () {
            if (!this.paramDateDebut) {
                this.validationMessage = "Veuillez saisir une date de début !!";
                return false;
            }

            if (!this.paramDateFin) {
                this.validationMessage = "Veuillez saisir une date de fin !!";
                return false;
            }
            return true;
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListOeuvre");

}

