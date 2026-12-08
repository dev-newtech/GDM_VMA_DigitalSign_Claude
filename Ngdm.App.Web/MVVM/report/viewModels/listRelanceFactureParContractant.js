bindReportRelanceFactureParContractantViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "Duplicata", stiParam: "Duplicata", paramValue: true },
                { paramName: "paramNumFacture", stiParam: "NumeFact", paramValue: this.paramNumFacture },
                //utilisé par la facture de Remuneration
                { paramName: "FARE_ID", stiParam: "FARE_ID", paramValue: this.Facture_ID },
                //utilisé par la facture de Commission
                { paramName: "FACO_ID", stiParam: "FACO_ID", paramValue: this.Facture_ID },
                { paramName: "paramtypeFacture", stiParam: "TypeFacture", paramValue: this.paramtypeFacture },
                { paramName: "ModReglement", stiParam: "ModReglement", paramValue: this.ModReglement },
                { paramName: "StatutFacture", stiParam: "StatutFacture", paramValue: this.StatutFacture },
                { paramName: "paramTypeRelance", stiParam: "TypeRelance", paramValue: this.getTypeRelanceIntValue(this.paramtypeFacture) },
                { paramName: "CONT_NOM", stiParam: "DebutContractant", paramValue: this.paramCONT_NOM() },
                { paramName: "CONT_ID", stiParam: "IdContractant", paramValue: this.paramCONT_ID() },
                { paramName: "OEUV_ID", stiParam: "DebutOeuvre", paramValue: this.paramOEUV_ID() },
                { paramName: "idAffaireDebut", stiParam: "DebutAffaire", paramValue: this.AFFA_ID },

                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: this.paramRecevoirMail },
                { paramName: "paramCommentaire", stiParam: "Commentaire", paramValue: this.paramCommentaire },

            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "ED_RELANCE",
                reportName: this.getReportName(),
                reportKendoTitle: "FICHE AFFAIRE",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramtypeFacture: "TAL",
        paramNumFacture: null,
        paramTaleFullName: null,
        paramContractantFullName: null,
        paramAvecLogo: false,
        paramCommentaire: null,
        selectedContractant: null,
        selectedOeuvre:null,
        Facture_ID: null,
        localisationFiscale: null,
        StatutFacture: null,
        SOCI_CODE: null,
        ModReglement: null,
        isToolbarFirstItemButton: false,
        tabstripTitle: 'relance contratctant - courrier',
        AFFA_ID: null,
        OEUV_ID: null,
        //CONT_NOM: null,
        //CONT_ID: null,
        paramRecevoirMail: false,
        getReportName() {
            switch (this.paramRecevoirMail) {
                case true:
                    return kendo.format("LettreRelanceContractant{0}", currentUserProfile.UserSocieteLoginCode);
                default:
                    return "LettreRelanceContractant";
            }
        },
        getTypeRelanceIntValue(typeRelance) {
            switch (typeRelance.toUpperCase()) {
                case 'TAL':
                    return 2;
                default:
                    return 1;
            }
        },
        numeroOrTypeFactureChanged() {
            if (!this.paramNumFacture)
                return;
            let typeFacture = this.get('paramtypeFacture');
            let factureUrl = urlWebApiServiceBaseUrl + '/GetFacture_Informations_In_Echeance';
            let self = this;
            setElemProgress("TALENT_FULL_NAME", true);
            setElemProgress("CONTRACTANT_NOM", true);
            this.getFactureId(this.paramNumFacture);
            $.get(
                url = factureUrl,
                data = {
                    numFacture: this.paramNumFacture,
                    typeFacture: typeFacture,
                },
                success = function (vmEcheance) {
                    setElemProgress("TALENT_FULL_NAME", false);
                    setElemProgress("CONTRACTANT_NOM", false);
                    //Recuperation des infos de la facture
                    if (!vmEcheance) {
                        showDialogOk("Numéro de facture inconnu !");
                    }
                    else {
                        self.set('paramTaleFullName', vmEcheance.TALENT_FULL_NAME);
                        self.set('paramContractantFullName', vmEcheance.CONTRACTANT_NOM);
                        self.set('localisationFiscale', vmEcheance.LOCA_FISC_CODE);
                        self.set('SOCI_CODE', vmEcheance.SOCI_CODE);
                        switch (self.paramtypeFacture.toUpperCase()) {
                            case 'TAL':
                                self.set('StatutFacture', vmEcheance.ECHE_FARE_STAT);
                                self.set('ModReglement', vmEcheance.ECHE_FARE_MODE_REGL);
                                break;
                            case 'COM':
                                self.set('StatutFacture', vmEcheance.ECHE_FACO_STAT);
                                self.set('ModReglement', vmEcheance.ECHE_FACO_MODE_REGL);
                                break;
                        }
                    }
                });
        },
        ContractantDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractant",
                    data: { avecPrenom: true },
                    dataType: "json"
                }
            }
        }),
        OeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiOeuvreBaseUrl + "/ListOeuvre",
                    dataType: "json"
                }
            }
        }),
        paramCONT_ID() {
            if (this.get("selectedContractant")) {
                return this.get("selectedContractant").ItemCode;
            } else {
                return null;
            }
        },
        paramCONT_NOM() {
            if (this.get("selectedContractant")) {
                return this.get("selectedContractant").ItemLabel;
            } else {
                return null;
            }
        },
        paramOEUV_ID(){
            if (this.get("selectedOeuvre")) {
                return this.get("selectedOeuvre").ItemCode;
        } else {
                return null;
        }},
        selectAffaireWithoutLab() {
            //j'ai besoin que du AFFA_ID, pas besoin de AFFA_LIB dans la vue listRelanceFactureParContractant.html
            this.selectAffaire("AFFA_ID", "");
        },
        getFactureId() {
            let typeFacture = this.get('paramtypeFacture');
            let factureUrl = urlWebApiServiceBaseUrl;
            switch (this.paramtypeFacture.toUpperCase()) {
                case 'TAL':
                    factureUrl += '/GetFacture_Remuneration';
                    break;
                case 'COM':
                    factureUrl += '/GetFacture_Commission';
                    break;
            }
            let self = this;
            $.get(
                url = factureUrl,
                data = {
                    numFacture: this.paramNumFacture,
                    typeFacture: typeFacture,
                },
                success = function (vmFacture) {
                    if (vmFacture) {
                        switch (self.paramtypeFacture.toUpperCase()) {
                            case 'TAL':
                                self.set('Facture_ID', vmFacture.FARE_ID);
                                break;
                            case 'COM':
                                self.set('Facture_ID', vmFacture.FACO_ID);
                                break;
                        }
                    }
                });
        },
        isInputValid: function () {
            //if (this.paramCONT_ID() == '0') {
            //    this.validationMessage = "Veuillez sélectionner un contractant";
            //    return false;
            //}
            if (this.tabstripTitle == 'relance facture - téléphone') {
                if (!this.paramNumFacture || this.paramNumFacture.toString().length < 7) {
                    this.validationMessage = "Numéro de facture non valide";
                    return false;
                }
            }
            else {
                if (!this.paramCONT_ID()  && !this.AFFA_ID && !this.paramOEUV_ID()) {
                    this.validationMessage = "Identifiant contractant ou numéro d'affaire  ou numéro d'oeuvre obligatoire";
                    return false;
                }
                // test pour la date d'échéance
                if (this.isDateValueInputValid() == false) {
                    generateWithModal(this.validationMessage, 'error');
                    return;
                }
            }

            return true;
        },
        isAvecLogoVisible() {
            if (!this.get('paramtypeFacture') || !this.get('tabstripTitle')) {
                return false;
            }
            return this.get('paramtypeFacture') == "COM" && this.get('tabstripTitle').toLowerCase().trim() == 'relance facture - téléphone';

        },
        supprimer() {
            if (this.isInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return;
            }
            let msgResponse = "Voulez-vous supprimer les relances pour cette facture?</br>";
            showDialogYesNo(msgResponse, fnSupprimerRelanceFacture_CallBack)
        },
        onSelectTabStrip(e) {
            let tabTitle = $(e.item).children(".k-link").text();
            if (tabTitle) {
                this.set('tabstripTitle', tabTitle.toLowerCase().trim());
            }
            //console.log(this.tabstripTitle);
            if (this.tabstripTitle == 'relance contratctant - courrier') {
                this.set('isToolbarFirstItemButton', false);
            }
            else {
                this.set('isToolbarFirstItemButton', true);
            }
            //RESET the viewModel
            this.set('paramtypeFacture', "TAL");
            this.set('paramNumFacture', null);
            this.set('paramTaleFullName', null);
            this.set('paramContractantFullName', null);
            this.set('paramAvecLogo', false);
            //this.set('paramCommentaire', null);
            this.set('Facture_ID', null);
            this.set('localisationFiscale', null);
            this.set('StatutFacture', null);
            this.set('SOCI_CODE', null);
            this.set('ModReglement', null);
            this.set('AFFA_ID', null);
            this.set('paramDateDebut', null);
            this.set('paramDateFin', null);
            //this.set('OEUV_ID', null);
            //this.set('CONT_NOM', null);
            //this.set('CONT_ID', null);
            this.set('paramRecevoirMail', null);
        },
        effectuerRelance() {
            if (this.isInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return;
            }
            //'Relance sur une facture
            if (this.tabstripTitle == 'relance facture - téléphone') {
                this.relanceFacture(this.paramNumFacture, this.paramtypeFacture, this.paramCommentaire, false);
            }
            else {
                //'Relance papier pour un contractant
                let reportConfig = this.getReportConfig();
                fnGetCrystalReport(reportConfig.reportFolder, reportConfig.reportName, reportConfig.reportAppCode, reportConfig.reportKendoTitle, reportConfig.reportParams)
            }
        },
        relanceFacture(NumFacture, typeFacture, Commentaire, Supprime) {
            let relanceUrl = urlWebApiServiceBaseUrl + '/RelanceFacture';
            $.get(
                url = relanceUrl,
                data = {
                    NumeroFact: NumFacture,
                    TypeFacture: typeFacture,
                    Commentaire: Commentaire,
                    Supprime: Supprime,
                },
                success = function (nbLignesAffectes) {
                    if (nbLignesAffectes == 0) {
                        showDialogOk("Numéro de facture inconnu !");
                    }
                    else {
                        let msgResponse = "Relance enregistrée. Voulez-vous effectuer une autre relance ?</br>";
                        showDialogYesNo(msgResponse, fnRelanceFacture_CallBack)
                    }
                });
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportRelanceFactureParContractant");
}

function fnRelanceFacture_CallBack(reponse) {
    if (reponse == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    bindReportRelanceFactureParContractantViewModel();
}

function fnSupprimerRelanceFacture_CallBack(reponse) {
    if (reponse == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    let self = bindingReportViewModelObject;
    self.relanceFacture(self.paramNumFacture, self.paramtypeFacture, "", true);
    bindReportRelanceFactureParContractantViewModel();
}