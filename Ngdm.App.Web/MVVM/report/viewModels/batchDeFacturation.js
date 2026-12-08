bindBatchDeFacturationViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "debutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "finDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramCPT_DEND_ECHE_FACT_AVOI", stiParam: "CPT_DEND_ECHE_FACT_AVOI", paramValue: this.paramCPT_DEND_ECHE_FACT_AVOI },
                { paramName: "paramCPT_DEND_ECHE_FACT", stiParam: "CPT_DEND_ECHE_FACT", paramValue: this.paramCPT_DEND_ECHE_FACT },
                { paramName: "paramCPT_DEND_ECHE_NON_TRAIT", stiParam: "CPT_DEND_ECHE_NON_TRAIT", paramValue: this.paramCPT_DEND_ECHE_NON_TRAIT },
                { paramName: "paramAFFA_SACD", stiParam: "AFFA_SACD", paramValue: this.paramAFFA_SACD },

                { paramName: "paramStatut", stiParam: "Statut", paramValue: 1 },
                { paramName: "paramDebutAffaire", stiParam: "DebutAffaire", paramValue: this.paramAFFA_LIBE },
                { paramName: "paramFinAffaire", stiParam: "FinAffaire", paramValue: this.paramAFFA_LIBE },
                { paramName: "paramComptable", stiParam: "CodeComptable", paramValue: this.paramComptable },
                { paramName: "paramFromBatch", stiParam: "FromBatch", paramValue: true },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: '',
                reportKendoTitle: "",
                reportFolder: "ReportCompta",
                reportAppCode: "",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramDateDebut: new Date(),
        paramDateFin: getDateLastDayForNextMonths(1),
        paramCPT_DEND_ECHE_FACT_AVOI: true,
        paramCPT_DEND_ECHE_FACT: true,
        paramCPT_DEND_ECHE_NON_TRAIT: false,
        paramAFFA_SACD: false,
        paramAFFA_LIBE: null,
        paramComptable: null,
        popupEtape: 1,
        paramNbrCopie: 1,
        //Zone de l'activation des boutons 
        btnToutIsEnabled: true,
        btnFactureEtAvoirCommIsEnabled: true,
        btnFactureEtAvoirTalIsEnabled: true,
        btnAppEcheEtAnnulAppEcheTalIsEnabled: true,

        comptableDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractantComptable",
                    dataType: "json"
                }
            }
        }),
        etape1() {
            return this.get('popupEtape') == 1;
        },
        etape2() {
            return this.get('popupEtape') == 2;
        },
        textBtnAnnuler() {
            switch (this.get('popupEtape')) {
                case 2:
                    return 'Fermer';
                default:
                    return 'Annuler';
            }
        },
        TextPeriodeEcheance() {
            return kendo.format('Echéance du {0} au {1}', getJsonDate(this.paramDateDebut), getJsonDate(this.paramDateFin));
        },
        TextComptable() {
            if (!this.paramComptable) {
                return 'Comptable Tous';
            }
            return kendo.format('Comptable {0}', this.paramComptable);
        },
        TextAffaireTitle() {
            if (!this.get('paramAFFA_LIBE')) {
                return '';
            }
            return kendo.format('Affaire N°{0}', this.paramAFFA_LIBE);
        },
        btnToutAction() {
            this.btnFactureEtAvoirCommAction();
            this.btnFactureEtAvoirTalAction();
            this.btnAppEcheEtAnnulAppEcheTalAction(true);
            this.set('btnToutIsEnabled', false);
        },
        btnFactureEtAvoirCommAction() {
            if (!this.paramNbrCopie) {
                generateWithModal("Le nombre d'exemplaires est obligatoire", 'error');
                return;
            }
            this.displayProcessedReportCrystal(urlFacturationCommission, 'Facture', "Edition_factures_commissions");
            //EditBonComptabiliseComm
            let reportParams = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramExerciceDebut", stiParam: "DebutExerciceDate", paramValue: getJsonDate(currentUserProfile.SocieteExercieCourantDebut) },
                { paramName: "paramExerciceFin", stiParam: "FinExerciceDate", paramValue: getJsonDate(currentUserProfile.SocieteExercieCourantFin) },
                { paramName: "paramSensTri", stiParam: "SensTri", paramValue: 0 },
                { paramName: "paramFacturesEtAvoirs", stiParam: "FacturesEtAvoirs", paramValue: 2 },
                { paramName: "paramType", stiParam: "Type", paramValue: 0 },
                { paramName: "paramBatch", stiParam: "Batch", paramValue: true },
            ];
            let reportTitle = 'Factures et avoirs Commission générés';
            fnGetCrystalReport("ReportCompta", "EditJournalFacturesAvoirsCommissions", "J_FACAVO_C", reportTitle, reportParams);
            this.set('btnFactureEtAvoirCommIsEnabled', false);
        },
        btnFactureEtAvoirTalAction() {
            if (!this.paramNbrCopie) {
                generateWithModal("Le nombre d'exemplaires est obligatoire", 'error');
                return;
            }
            this.displayProcessedReportCrystal(urlFacturationFactTalent, 'FactureTalent', "Edition_factures_Talent");
            //EditBonComptabiliseTal
            let reportParams = [
                { paramName: "paramExerciceDebut", stiParam: "DebutExerciceDate", paramValue: getJsonDate(currentUserProfile.SocieteExercieCourantDebut) },
                { paramName: "paramExerciceFin", stiParam: "FinExerciceDate", paramValue: getJsonDate(currentUserProfile.SocieteExercieCourantFin) },
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramNumFactureDebut", stiParam: "NumFactureDebut", paramValue: '000000000000' },
                { paramName: "paramNumFactureFin", stiParam: "NumFactureFin", paramValue: '999999999999' },
                { paramName: "paramSensTri", stiParam: "SensTri", paramValue: 0 },
                { paramName: "paramBatch", stiParam: "Batch", paramValue: true },
            ];
            let reportTitle = 'Factures et avoirs Talent générés';
            fnGetCrystalReport("ReportCompta", "EditJournalFacturesAvoirsTalents", "J_FACAVO_T", reportTitle, reportParams);
            this.set('btnFactureEtAvoirTalIsEnabled', false);
        },
        btnAppEcheEtAnnulAppEcheTalAction(fromBtnTous) {
            if (!this.paramNbrCopie) {
                generateWithModal("Le nombre d'exemplaires est obligatoire", 'error');
                return;
            }
            this.displayProcessedReportCrystal(urlFacturationAETalent, 'FactureTalent', "Edition_factures_Appels_Echéance_Talent");
            //EditBonComptabiliseTal
            if (!fromBtnTous || fromBtnTous == false) {
                let reportParams = [
                    { paramName: "paramExerciceDebut", stiParam: "DebutExerciceDate", paramValue: getJsonDate(currentUserProfile.SocieteExercieCourantDebut) },
                    { paramName: "paramExerciceFin", stiParam: "FinExerciceDate", paramValue: getJsonDate(currentUserProfile.SocieteExercieCourantFin) },
                    { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                    { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                    { paramName: "paramNumFactureDebut", stiParam: "NumFactureDebut", paramValue: '000000000000' },
                    { paramName: "paramNumFactureFin", stiParam: "NumFactureFin", paramValue: '999999999999' },
                    { paramName: "paramSensTri", stiParam: "SensTri", paramValue: 0 },
                    { paramName: "paramBatch", stiParam: "Batch", paramValue: true },
                ];
                let reportTitle = 'Factures et avoirs Talent générés';
                fnGetCrystalReport("ReportCompta", "EditJournalFacturesAvoirsTalents", "J_FACAVO_T", reportTitle, reportParams);
            }
            this.set('btnAppEcheEtAnnulAppEcheTalIsEnabled', false);
        },
        displayProcessedReportCrystal(urlAction, reportName, windowName) {
            let self = this;
            setElemProgress("panelBatchDeFacturation", true);
            $.post({
                url: urlAction,
                data: {
                    AFFA_LIBE: self.paramAFFA_LIBE,
                    debutDate: getJsonDate(self.paramDateDebut),
                    finDate: getJsonDate(self.paramDateFin),
                    Comptable: self.paramComptable,
                    AFFA_SACD: self.paramAFFA_SACD,
                },
                success: function (response) {
                    setElemProgress("panelBatchDeFacturation", false);
                    //DIRECTEMENT IMPRIMER LE RESULTAT ET NE PAS ALLEZ VERS REMPLIR TAMPON 
                    let reportConfig = {
                        reportName: reportName,
                        reportKendoTitle: "",
                        reportFolder: "ReportCompta",
                        reportAppCode: "ED_BATCHFA",
                        reportParams: [
                            { paramName: "paramAFFA_SACD", stiParam: "AFFA_SACD", paramValue: self.paramAFFA_SACD },
                        ]
                    };
                    let reportConfigItem = JSON.stringify(reportConfig);
                    self.displayReportCrystal(reportConfigItem, windowName);
                }
            });
        },
        isInputValid() {
            return this.isDateValueInputValid();
        },
        sendAndProcessCrystalReport() {
            //validation des inputs
            if (this.isInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return;
            }
            let self = this;
            setElemProgress("panelBatchDeFacturation", true);
            $.post({
                url: urlCreationDesDemandesFact,
                data: {
                    AFFA_LIBE: self.paramAFFA_LIBE,
                    debutDate: getJsonDate(self.paramDateDebut),
                    finDate: getJsonDate(self.paramDateFin),
                    Comptable: self.paramComptable,
                    AFFA_SACD: self.paramAFFA_SACD,
                },
                success: function (response) {
                    //Edition des échéances incertaine si nécessaire
                    if (self.paramCPT_DEND_ECHE_NON_TRAIT) {
                        let reportConfig = self.getReportConfig();
                        let reportTitle = "Etat des Echéances non transformées en facture car incertaine.";
                        fnGetCrystalReport(reportConfig.reportFolder, "EditEcheNonFactTri1", "EDIT_ECHE", reportTitle, reportConfig.reportParams);
                    }
                    //Edition des anomalies
                    let reportConfig = self.getReportConfig();
                    let reportTitle = "ETAT DES ANOMALIES DU BATCH DE FACTURATION";
                    fnGetCrystalReport(reportConfig.reportFolder, "EditionAnomalieBatchFacturation", "ED_ANOMALI", reportTitle, reportConfig.reportParams);
                    setElemProgress("panelBatchDeFacturation", false);
                    self.set('popupEtape', 2);
                }
            });
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelBatchDeFacturation");
}