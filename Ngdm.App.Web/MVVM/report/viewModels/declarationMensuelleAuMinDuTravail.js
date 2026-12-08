bindReportDeclarationMensuelleAuMinDuTravailViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateLimite", stiParam: "DateLimite", paramValue: this.getDateLimite() },
                { paramName: "paramDateLimiteAtferOneMonth", stiParam: "DateLimiteAtferOneMonth", paramValue: this.getDateLimiteAtferOneMonth() },
                { paramName: "paramEditionOfficielle", stiParam: "EditionOfficielle", paramValue: this.paramEditionOfficielle },
                { paramName: "paramAvecEtatDeRecup", stiParam: "AvecEtatDeRecup", paramValue: this.paramAvecEtatDeRecup },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'EditionDeclarationMensuelle',
                reportKendoTitle: "Relevé mensuel des opérations",
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_DEC_MEN",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramMois: null,
        paramAnnee: null,
        paramEditionOfficielle: false,
        paramAvecEtatDeRecup: false,
        getDateLimite() {
            let dateDecl = new Date(this.paramAnnee, this.paramMois - 1, 01);
            return getJsonDate(dateDecl);
        },
        getDateLimiteAtferOneMonth() {
            let dateDecl = new Date(this.paramAnnee, this.paramMois - 1, 01);
            dateDecl.setMonth(dateDecl.getMonth() + 1);
            return getJsonDate(dateDecl);
        },
        isInputValid() {
            if (!this.paramAnnee || !this.paramMois) {
                this.validationMessage = "la période choisie est incorrecte";
                return false;
            }
            let dateDecl = new Date(this.paramAnnee, this.paramMois - 1, 01);
            if (!kendo.parseDate(dateDecl)) {
                this.validationMessage = "la période choisie est incorrecte";
                return false;
            }
            return true;
        },
        displayReportCrystal() {
            if (this.isInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return;
            }
            let self = this;
            if (this.paramEditionOfficielle == true) {
                //AFA 2018/05/17 in js month starts from 0
                let monthNumber = this.paramMois - 1;
                let dateDecl = new Date(this.paramAnnee, monthNumber, 01);
                setElemProgress("panelReportDeclarationMensuelleAuMinDuTravail", true);
                $.get(
                    url = urlWebApiAffaireBaseUrl + "/RechercheMoisTraite",
                    data = {
                        dateDecl: getJsonDate(dateDecl)
                    },
                    success = function (AFFA_PLAN_TRAI) {
                        setElemProgress("panelReportDeclarationMensuelleAuMinDuTravail", false);
                        self.rechercheMoisTraite_success(AFFA_PLAN_TRAI);
                    });
            }
            else {
                rechercheMoisTraite_CallBack(true);
            }
        },
        rechercheMoisTraite_success(AFFA_PLAN_TRAI) {
            let months = ["janvier", "février", "mars", "avril", "mai", "juin",
                "juillet", "août", "septembre", "octobre", "novembre", "décembre"];
            let dateDecl = kendo.format('{0} {1}', months[this.paramMois - 1], this.paramAnnee);
            if (AFFA_PLAN_TRAI) {
                let message = kendo.format('La déclaration du mois de {0} a déjà été éditée. Voulez-vous la relancer ?', dateDecl);
                showDialogYesNo(message, rechercheMoisTraite_CallBack)
            }
            else {
                rechercheMoisTraite_CallBack(true);
            }
        },
        editionRecapitulationParCatProf() {
            if (this.paramAvecEtatDeRecup) {
                let reportAppCode = 'ED_REC_PCP';
                let reportName = 'EditionRecapitulationParCategoriesProfessionnelles';
                let reportKendoTitle = 'Récapitulation par catégories professionnelles';
                let reportParams = this.getReportConfig().reportParams;
                fnGetCrystalReport("ReportGeneral", reportName, reportAppCode, reportKendoTitle, reportParams);
            }
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportDeclarationMensuelleAuMinDuTravail");
}

function rechercheMoisTraite_CallBack(reponse) {
    if (reponse == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    bindingReportViewModelObject.processReportCrystal();
    //lancement de l'état de récapitulation par catégories professionnelles
    bindingReportViewModelObject.editionRecapitulationParCatProf();
}