bindReportReleveDesOperationsEnCompteCourantViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTypeSelectionParticuliere", stiParam: "SelectionParticuliere", paramValue: this.getSelectionParticuliere(this.paramTypeSelectionParticuliere) },
                { paramName: "parambTalent", stiParam: "bTalent", paramValue: this.getBTalent(this.paramTypeSelection) },
                { paramName: "TALE_ID", stiParam: "TALE_ID", paramValue: this.getTaleId() },
                { paramName: "paramComptable", stiParam: "Comptable", paramValue: this.paramComptable },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "ED_REL_OCC",
                reportKendoTitle: "Relevé des opérations sur compte courant talent",
                reportName: "ReleveOpeComptCourant",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTypeSelection: 'TALENT',
        paramTypeSelectionParticuliere: 'TOUS',
        TALE_ID: null,
        AYAN_ID: null,
        paramComptable: null,
        comptableDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractantComptable",
                    dataType: "json"
                }
            }
        }),

        isTypeSelectionTalent() {
            return this.get('paramTypeSelection') == 'TALENT';
        },

        isNumCompte() {
            return this.get('paramTypeSelectionParticuliere') == 'NUM_COMPTE';
        },
        isComptableParticulier() {
            return this.get('paramTypeSelectionParticuliere') == 'COMPTABLE_PARTICULIER';
        },

        typeSelectionChanged() {
            if (this.get('paramTypeSelection') == 'AYANT_DROIT') {
                this.set('paramTypeSelectionParticuliere', 'TOUS');
                this.set('TALE_ID', null);
            }
            else {
                this.set('AYAN_ID', null);
            }
            this.set('paramComptable', null);
        },

        selectAyantDroit: function () {
            /*
        viewModel, urlList, ajaxParam, popupTitle,
        popupWidth, popupHeight, selectionDisabled,
        showSelectionText, dataItemSelector_Bindings           
        */
            MvvmListSelector_Picker(
              this
            , urlAyDroitListe
            , "MvvmSelector_AyDroitEditionRelevDesOperCmptCour"
            , "Sélection d'un ayants droits"
            , "850px"
            , "350px"
            , false
            , true
            , {
                DataMember: "AYAN_ID",
                DataText: "AYANT_FULL_NAME",
                DataSelectionMember: "AYAN_ID",
                DataSelectionText: "AYANT_FULL_NAME"
            });
        },
        isTalent() {
            return this.get('paramTypeSelection') == 'TALENT';
        },
        isAyantDroit() {
            return this.get('paramTypeSelection') == 'AYANT_DROIT';
        },
        panelTitle() {
            switch (this.get('paramTypeSelection')) {
                case 'TALENT':
                    return "Sélection particulière sur le talent"
                case 'AYANT_DROIT':
                    return "Sélection particulière sur l'ayant-droit"
            }
        },
        isComptableParticulierEnbled() {
            return this.get('paramTypeSelection') == 'TALENT';
        },
        getSelectionParticuliere(SelectionParticuliere) {
            switch (SelectionParticuliere.toUpperCase()) {
                case 'TOUS':
                    return "TOUS"
                case 'NUM_COMPTE':
                    return "O"
                default:
                    return "N";
            }
        },
        getBTalent(TypeSelection) {
            return TypeSelection.toUpperCase() == 'TALENT';
        },
        getTaleId() {
            if (this.paramTypeSelection == 'TALENT') {
                return this.TALE_ID;
            }
            else {
                return this.AYAN_ID;
            }
        },
        isInputValid() {
            // vérifiacation de la présence de l'Id du talent
            if (this.paramTypeSelection == 'TALENT' && this.paramTypeSelectionParticuliere == 'NUM_COMPTE' && !this.TALE_ID) {
                this.validationMessage = "Veuillez saisir un Id pour le talent";
                return false;
            }
            // vérifiacation de la présence de l'Id de l'ayant-droit
            if (this.paramTypeSelection == 'AYANT_DROIT' && this.paramTypeSelectionParticuliere == 'NUM_COMPTE' && !this.AYAN_ID) {
                this.validationMessage = "Veuillez saisir un Id pour l'ayant-droit";
                return false;
            }
            // vérification de la présence du comptable
            if (this.paramTypeSelectionParticuliere == 'COMPTABLE_PARTICULIER' && !this.paramComptable) {
                this.validationMessage = "Veuillez saisir un comptable";
                return false;
            }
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
        },
        fillTableTampon() {
            if (this.isDateValueInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return;
            }

            if (this.isInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return;
            }
            // Post fixer ReportGeneral
            let reportConfig = this.getReportConfig();

            // Récupérer les params du viewModel
            let reportConfigItem = JSON.stringify(reportConfig)
            setElemProgress("panelReportReleveDesOperationsEnCompteCourant", true);
            let self = this;
            $.post({
                url: urlRempliTableTampon,
                data: { reportConfig: reportConfigItem },
                success: function (response) {
                    setElemProgress("panelReportReleveDesOperationsEnCompteCourant", false);
                    self.displayReport(response);
                }
            });
        },
        displayReport(response) {
            if (!response || !response.ListId || response.ListId.length < 1) {
                generateWithModal("Aucune opération ne correspond à votre sélection", 'error');
            }
            else {
                let self = this;
                let reportConfig = self.getReportConfig();
                let TAMP_TEXT4Item = { paramName: "TAMP_TEXT4", stiParam: "TAMP_TEXT4", paramValue: null };
                reportConfig.reportParams.push(TAMP_TEXT4Item);
                let windowTitle = null;
                response.ListId.forEach(function (elemId) {
                    //set TAMP_TEXT4Item.paramValue
                    reportConfig.reportParams[reportConfig.reportParams.length - 1].paramValue = elemId;
                    // Ouverture de la fenêtre dans un nouvel onglet du navigateur 
                    let reportConfigItem = JSON.stringify(reportConfig);
                    self.displayReportCrystal(reportConfigItem, elemId);
                });
            }
        },

    };
    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportReleveDesOperationsEnCompteCourant");
}