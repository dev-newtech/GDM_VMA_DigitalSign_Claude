var viewModelEcrituresComptables = {};
var viewModelEcrituresComptablesClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.viewModelSource = rawDataItem; // Qui est ce qui m'a appelé ?
    },
    importDownloaded : false,
    viewModelSource: null,
    isProcessingEcriture: false,
    isEcriturePrepared: false,
    isEcritureExportedU2000: false,
    isEcritureExportedCsv: false,
    isRepriseEngagement: false,
    processSelectFacture: false,
    processSelectMvtFond: false,
    processSelectProvision: false,
    sociCode: null,
    numeroLot: null,
    numeroLotCancel: null,
    isPrintMode: false,
    soldeEquilibre: false,
    nbrFacture: 0,
    nbrMvtFond: 0,
    nbrProvision: 0,
    exportMode : "louma",
    processBalanceText() {
        if (this.get("soldeEquilibre") == true) {
            return "Ecritures équilibrées";
        }
        else {
            return "Ecritures non équilibrées";
        }
    },
    soldeNonEquilibre() {
        return !this.get("soldeEquilibre");
    }
    , dataBind() {
        //if (viewModelComptageClass.prototype.isPrototypeOf(this.viewModelSource)) {
        //    this.set("cumulActuel", this.viewModelSource.CMPT_ENTR);
        //}
    },
    printMvtFond(typeMvtFond, avecChequeDirectBanque) {
        let mvtNumOper = null;
        let sociCode = currentUserProfile.UserSocieteLoginCode;
        switch (typeMvtFond) {
            case "CNE":
                let reportName = "AvisEnvoiCNE";
                let reportParams = [
                { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: null },
                { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: false },
                { paramName: "AVECLOGO", stiParam: "AVECLOGO", paramValue: false },
                { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: false },
                { paramName: "AvecChequeDirectBanque", stiParam: "AvecChequeDirectBanque", paramValue: avecChequeDirectBanque }, ]
                fnGetCrystalReport('ReportCompta', reportName, 'ED_AET_CNE', null, reportParams)
                break;
            case "REV":
                let reportNameREV = "AvisEnvoiREV";
                let reportParamsREV = [
                    { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: null },
                    { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: false }, ]
                fnGetCrystalReport('ReportCompta', reportNameREV, 'ED_AE_REV', null, reportParamsREV)
                break;
            case "VDC":
                let reportNameVDC = "AvisEnvoiVDC";
                let reportParamsVDC = [
                       { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: null },
                       { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: false },
                       { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: false },
                       { paramName: "AVECLOGO", stiParam: "AVECLOGO", paramValue: false }]
                fnGetCrystalReport('ReportCompta', reportNameVDC, 'ED_AET_VDC', null, reportParamsVDC)
                break;
        }
    }
    , processEcritureEditionMvtf() {

        underConstruction();
        return;

        // Si on n'a pas choisit l'option Imprimer, on ne génère pas les editions des MvtFonds
        if (!this.isPrintMode) {
            return;
        }
        printMvtFond("CNE", true);
        printMvtFond("CNE", false);
        printMvtFond("VDC");
        printMvtFond("REV");
    }
    , numeroLotTitle() {
        return kendo.format("Lot n°{0}", this.get("numeroLot"));
    }
    , txtNbrFacture() {
        return kendo.format("{0} écritures", this.get("nbrFacture"));
    }
    , txtNbrMvtFond() {
        return kendo.format("{0} écritures", this.get("nbrMvtFond"));
    }
    , txtNbrProvision() {
        return kendo.format("{0} écritures", this.get("nbrProvision"));
    }
    , processEcriturePrepare() {
        let self = this;
        setElemProgress("panelEcrituresComptables", true);
        $.post({
            url: urlBatchComptaPrepEcritures,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (viewModel) {
                // Enlever l'indicateur de processing
                setElemProgress("panelEcrituresComptables", false);
                if (!viewModel.hasError) {
                    // Les écritures maintenant sont préparées, on ne peut plus
                    // les re-préparer de nouveau
                    self.set("isEcriturePrepared", true);
                    // On affiche le résultat de la préparation des écritures
                    // Les écritures sont préparées
                    generateWithModal("Les écritures sont préparées", "success");
                    // On récupère le# de factures comptabilisées
                    self.set("nbrFacture", viewModel.nbrFacture);
                    // On récupère le# de MvtFonds comptabilisées
                    self.set("nbrMvtFond", viewModel.nbrMvtFond);
                    // On récupère le# de fact provisions comptabilisées
                    self.set("nbrProvision", viewModel.nbrProvision);
                    // On récupère le # du lot
                    self.set("numeroLot", viewModel.numeroLot);
                    // On récupère la balance
                    self.set("soldeEquilibre", viewModel.soldeEquilibre)
                } else {
                    generateWithModal("Des erreurs se sont produites ", "error");
                    self.set("anomalie", viewModel.anomalie);
                }
            }
        });
    }
    , annulationLot() {
        if (!this.numeroLotCancel) {
            generateWithModal("Saisissez un numéro de lot à décomptabiliser", "error");
            return false;
        }
        let self = this;
        setElemProgress("panelEcrituresComptables", true);
        $.post({
            url: urlBatchComptaAnnulationLot,
            data: { numeroLot: this.numeroLotCancel },
            success: function (data) {
                setElemProgress("panelEcrituresComptables", false);
                if (data.nbLignes == 0) {
                    generateWithModal("Aucune écriture pour ce numéro de lot", "warning");
                } else if (data.nbLignes == -1) {
                    generateWithModal("Impossible d'annuler ce lot", "error");
                } else if (data.nbLignes > 0) {
                    let msgSuccess = kendo.format("Annulation réussie : {0} lignes décomptabilisées", data.nbLignes);
                    generateWithModal(msgSuccess, "success");
                    // reset de certains champs
                    self.set("numeroLotCancel", null);
                }
            }

        });
    }
    , processEcriturePrint() {
        //underConstruction();
        //return;
        fnGetCrystalReport('ReportCompta', 'EditListeEcriture', 'ED_ECRIT', 'Brouillard des écritures comptables');
    },
    processComptaU2000() {
        this.set("exportMode", "u2000" );
        //if (this.isEcritureExportedU2000) {
        //    generateWithModal("Le lot de comptabilité en cours a été déjà exporté vers Univers 2000", "error");
        //    return;
        //}

        this.set("isProcessingEcriture", true);
        let self = this;
        setElemProgress("panelEcrituresComptables", true);
        $.post({
            url: urlBatchComptaU2000,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (viewModel) {
                // Enlever l'indicateur de processing
                self.set("isProcessingEcriture", false);
                setElemProgress("panelEcrituresComptables", false);
                // Les écritures maintenant sont exportées
                self.set("isEcritureExportedU2000", true);  // gérérées dans U2000
                if (!viewModel.hasError) {
                    // On affiche le résultat de l'export des écritures
                    //generateWithModal("Les écritures ont été correctement exportées vers Univers 2000", "success");
                    // On affiche le résultat de l'export des écritures
                    generateWithModal("Le fichier des écritures comptables a été correctement généré.", "success");
                        //Pour le récupérer, cliquez sur le bouton \"Télécharger\"", "success");downlo

                } else {
                    generateWithModal("Des erreurs se sont produites ", "error");
                    self.set("anomalie", viewModel.anomalie);
                }
            }
        });
    },
    processComptaCsv() {
        this.set("exportMode", "csv" );

        //if (this.isEcritureExportedCsv) {
        //    generateWithModal("Le lot de comptabilité en cours a été déjà exporté en CSV", "error");
        //    return;
        //}

        this.set("isProcessingEcriture", true);
        let self = this;
        setElemProgress("panelEcrituresComptables", true);
        $.post({
            url: urlBatchComptaCsv,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (viewModel) {
                // Enlever l'indicateur de processing
                self.set("isProcessingEcriture", false);
                setElemProgress("panelEcrituresComptables", false);
                // Les écritures sont générées dans U2000
                self.set("isEcritureExportedCsv", true);  // gérérées en CSV
                if (!viewModel.hasError) {
                    // Les écritures CSV maintenant sont exportées
                    self.set("csvFileName", viewModel.csvFileName);  // gérérées en CSV
                    // On affiche le résultat de l'export des écritures
                    generateWithModal("Le fichier Excel (.csv) a été correctement généré. Pour le récupérer, cliquez sur le bouton \"Télécharger\"", "success");
                } else {
                    generateWithModal("Des erreurs se sont produites ", "error");
                    self.set("anomalie", viewModel.anomalie);
                }
            }
        });
    }
    ,
    processComptaLouma() {

        this.set("exportMode", "louma" );
        this.set("isProcessingEcriture", true);
        let self = this;
        setElemProgress("panelEcrituresComptables", true);
        $.post({
            url: urlBatchComptaLOUMA,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (viewModel) {
                // Enlever l'indicateur de processing
                self.set("isProcessingEcriture", false);
                setElemProgress("panelEcrituresComptables", false);
                // Les écritures sont générées dans U2000
                self.set("isEcritureExportedCsv", true);  // gérérées en CSV
                if (!viewModel.hasError) {
                    // Les écritures CSV maintenant sont exportées
                    self.set("csvFileName", viewModel.csvFileName);  // gérérées en CSV
                    self.set("excelFileName", viewModel.excelFileName);  // gérérées en EXCEL
                    // On affiche le résultat de l'export des écritures
                    generateWithModal("Le fichier Excel LOUMA \"" + viewModel.excelFileName  + "\" a été correctement généré. Pour le récupérer, cliquez sur le bouton \"Télécharger\"", "success");
                } else {
                    generateWithModal("Des erreurs se sont produites ", "error");
                    self.set("anomalie", viewModel.anomalie);
                }
            }
        });
    }

    ,processComptaValidation() {
        let message = kendo.format("Cette action va valider définitivement les écritures du lot {0}.\nConfirmer ?", this.numeroLot);
        showDialogYesNo(message, processComptaValidation_CallBack);
    }
    ,processComptaValidation_Process() {
        this.set("isProcessingEcriture", true);
        let self = this;
        setElemProgress("panelEcrituresComptables", true);
        $.post({
            url: urlBatchComptaValidation,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (viewModel) {
                // Enlever l'indicateur de processing
                self.set("isProcessingEcriture", false);
                // écupérer le statut de validation
                self.set("EcrituresValidees", viewModel.EcrituresValidees);
                setElemProgress("panelEcrituresComptables", false);
                if (!viewModel.hasError) {
                    // On affiche le résultat de l'export des écritures
                    generateWithModal("Les écritues comptables ont été validées", "success");
                } else {
                    generateWithModal("Des erreurs se sont produites ", "error");
                    self.set("anomalie", viewModel.anomalie);
                }
            }
        });
    }

    , downloadBtnVisible() {
        switch (this.get("exportMode")) {
            case "louma":
                return this.get("COMPTA_LOUMA_ACTIF") && this.get("csvFileName") != null && this.get("csvFileName") != "";
            case "csv":
                return this.get("COMPTA_CSV_ACTIF") && this.get("csvFileName") != null && this.get("csvFileName") != "";
            case "u2000":
                return false;
                //return this.get("COMPTA_U2000_ACTIF") && this.get("isEcritureExportedU2000");
        }
        
    }
    , validerBtnVisible() {
        switch (this.get("exportMode")) {
            case "louma":
            case "csv":
                return this.get("EcrituresValidees") == false && this.get("importDownloaded")
                    && this.get("csvFileName") != null && this.get("csvFileName") != "";
            case "u2000":
                return this.get("EcrituresValidees") == false && this.get("isEcritureExportedU2000");
        }
    }
    , downLoadFile() {
        let url = "";
        switch (this.get("exportMode")) {
            case "louma":
                url = kendo.format(urlBatchComptaExcelDownload, this.get("excelFileName"));
                navigationContext.downloadFile(url);
                break;
            case "csv":
                url = kendo.format(urlBatchComptaCsvDownload, this.get("csvFileName"));
                navigationContext.downloadFile(url);
                break;
            case "u2000":
                url = urlBatchComptaU2000Download;
                navigationContext.downloadFile(url);
                break;
        }
        this.set("importDownloaded", true);
    }
    , anomalieContent() {
        let msgAnomalie = this.get("anomalie");
        if (msgAnomalie)
            return unescapeHtml(msgAnomalie);
        else
            return "";
    }
    , close() {
        /*
          Dim Reponse As Long
    Dim nbLignes As Long

    On Error GoTo Gestion_err
    
    If TraitementEnCours Then ---> SST remplacer par isProcessingEcritureU2000
        Reponse = MsgBox("L'annulation de la comptabilisation sera effective dans la chaine auxiliaire." & _
            vbCrLf & "Vous devrez vous assurer de l'annulation des écritures dans la chaine comptable" & _
            vbCrLf & "Confirmer l'annulation ?", vbYesNo, App.ProductName)
        If Reponse = vbYes Then
            Call Ccomptabilite.DemandeAnnulation(tSociete, nbLignes)
            Set Ccomptabilite = Nothing
            Unload frmMessage
            Unload Me
        End If
    Else
        Unload frmMessage
        Unload Me
    End If
        
        */
        navigationContext.closeKendoWindow();
    }

    , getJSON: function () {
        // Avant chaqu epost, vider l'anomalie, sinon 
        // Le post ajax serveur qui suit plante à cause des caractères 
        // spéciaux. La solution est de purger l’anomalie REQUEST.FORM POTENTIELLEMENT DANGEREUSE
        this.set("anomalie", "");


        let item = this.toJSON(); //easy way to get a clean copy
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        return item; //return the copy to be serialized
    }

});

function processComptaValidation_CallBack(rep) {
    // rep : C'est la réponse de l'utilisateur
    if (rep) {
        viewModelEcrituresComptables.processComptaValidation_Process();
    }
}