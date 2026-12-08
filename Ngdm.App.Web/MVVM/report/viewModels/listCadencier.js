function bindReportListCadencierViewModel() {

    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramProlongation", paramValue: this.paramProlongation },
                { paramName: "paramDateDebutDroit", paramValue: this.paramDateDebutDroit },
                { paramName: "paramDateFinDroit", paramValue: this.paramDateFinDroit },
                { paramName: "paramDateDebutCompte", paramValue: this.paramDateDebutCompte },
                { paramName: "paramDateFinCompte", paramValue: this.paramDateFinCompte },
                { paramName: "paramIdContractant", paramValue: this.paramIdContractant() },
                { paramName: "paramIdTalent", paramValue: this.paramIdTalent() },
                { paramName: "paramIdOeuvre", paramValue: this.paramIdOeuvre() },
                { paramName: "paramCategorieOeuvreCode", paramValue: this.paramCategorieOeuvreCode() },
                { paramName: "paramClause", paramValue: this.paramClause },
                { paramName: "paramTerminaison", paramValue: this.paramTerminaison },
                { paramName: "paramTriTalent", paramValue: this.paramTriTalent },
                { paramName: "paramTriContractant", paramValue: this.paramTriContractant },
                { paramName: "paramOeuvreTitre", paramValue: this.paramOeuvreTitre() },
                { paramName: "paramTalentName", paramValue: this.paramTalentName() },
                { paramName: "paramContractantName", paramValue: this.paramContractantName() },
                { paramName: "paramCatOeuvreLibe", paramValue: this.paramCatOeuvreLibe() }

            ];

            let objReportConfig = {}
            if (!this.paramTriTalent && !this.paramTriContractant) {
                objReportConfig = {
                    // Définition des membres de base
                    reportName: "listCadencier",
                    reportKendoTitle: "Cadencier",
                    reportParams: paramArray
                }
            }
            if (this.paramTriTalent && !this.paramTriContractant) {
                objReportConfig = {
                    // Définition des membres de base
                    reportName: "listCadencierTriMajParTalent",
                    reportKendoTitle: "Cadencier",
                    reportParams: paramArray
                }
            }
            if (!this.paramTriTalent && this.paramTriContractant) {
                objReportConfig = {
                    // Définition des membres de base
                    reportName: "listCadencierTriMajParContractant",
                    reportKendoTitle: "Cadencier",
                    reportParams: paramArray
                }
            }
            return objReportConfig;
        },

    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {

        selectedCategorieOeuvre: null,
        paramProlongation: '',
        paramClause: '',
        paramTerminaison: '',
        OeuvreCat: 'Oeuvre',
        isOeuvre: true,
        paramTriTalent: false,
        paramTriContractant: false,
        CONT_ID: "",
        CONT_NOM: "",
        TALE_ID: "",
        TALE_NOM: "",
        OEUV_ID: "",
        OEUV_TITR: "",
        paramIdContractant() {
            if (this.CONT_ID == "") {
                return "0"
            }
            else { return this.CONT_ID }
        },
        paramIdOeuvre: function () {
            if (this.OEUV_ID == "") {
                return "0"
            }
            else { return this.OEUV_ID }

        },
        paramIdTalent: function () {
            if (this.TALE_ID == "") {
                return "0"
            }
            else { return this.TALE_ID }

        },
        isDateDroitInputValid() {
            if (this.paramDateDebutDroit && !kendo.parseDate(this.paramDateDebutDroit)) {
                this.validationMessage = "Date de début de fin de droit invalide";
                return false;
            }

            if (this.paramDateDebutDroit && !this.paramDateFinDroit) {
                this.validationMessage = "Veuillez saisir une date de fin de fin de droit";
                return false;
            }

            if (this.paramDateFinDroit && !this.paramDateDebutDroit) {
                this.validationMessage = "Veuillez saisir une date de début de fin de droit";
                return false;
            }

            if (this.paramDateFinDroit && !kendo.parseDate(this.paramDateFinDroit)) {
                this.validationMessage = "Date de fin de fin de droit invalide";
                return false;
            }
            if (this.paramDateDebutDroit && this.paramDateFinDroit) {
                if (kendo.parseDate(this.paramDateDebutDroit) > kendo.parseDate(this.paramDateFinDroit)) {
                    this.validationMessage = "La date de début de fin de droit doit être antérieure à la date de fin";
                    return false;
                }
            }

            return true;
        },
        isDateCompteInputValid() {
            if (this.paramDateDebutCompte && !kendo.parseDate(this.paramDateDebutCompte)) {
                this.validationMessage = "Date de début de dernier compte invalide";
                return false;
            }

            if (this.paramDateDebutCompte && !this.paramDateFinCompte) {
                this.validationMessage = "Veuillez saisir une date de fin de dernier compte";
                return false;
            }

            if (this.paramDateFinCompte && !this.paramDateDebutCompte) {
                this.validationMessage = "Veuillez saisir une date de début de dernier compte";
                return false;
            }

            if (this.paramDateFinCompte && !kendo.parseDate(this.paramDateFinCompte)) {
                this.validationMessage = "Date de fin de dernier compte invalide";
                return false;
            }
            if (this.paramDateDebutCompte && this.paramDateFinCompte) {
                if (kendo.parseDate(this.paramDateDebutCompte) > kendo.parseDate(this.paramDateFinCompte)) {
                    this.validationMessage = "La date de début de dernier compte doit être antérieure à la date de fin";
                    return false;
                }
            }

            return true;
        },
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
        selectTalent: function () {
            /*
      viewModel, urlList, listMode, popupTitle,
    popupWidth, popupHeight, selectionDisabled,
    showSelectionText, dataItemSelector_Bindings           
            */
            MvvmListSelector_Picker(
                  this
                , urlTalentListe
                , "MvvmSelector_Talent"
                , "Talent : Sélection",
                "1150px",
                "600px",
                false,
                true,
                {
                    DataMember: "TALE_ID",
                    DataText: "TALE_NOM",
                    DataSelectionMember: "TALE_ID",
                    DataSelectionText: "TalentFullName"
                });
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

            if (this.isDateDroitInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return false;
            }
            if (this.isDateCompteInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return false;
            }

            return true;
        },
        isOeuvre() { return this.get('OeuvreCat') == 'Oeuvre' },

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
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListCadencier");

}
