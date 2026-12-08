var viewModelFactureCommission = null;
var viewModelFactureCommissionClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isCommentEnabled() {
        return this.get("IsNewFactureCommission") == false && this.get("isEditable") == false;
    },
    editComment() {
        let urlPopup = urlMvvmViewsPopupBaseUrl + "/factureComment.html";
        // SST : 27/07/2018
        // Ticket 594
        // Créer à la volée extend FACTURE_COMMENT comme valeur initiale le 
        // FACO_COMM
        this.set("FACTURE_COMMENT", this.FACO_COMM);
        navigationContext.loadUrlPopupMvvm(urlPopup, "FACOComment", null, "GDM Web", 620, 185, 2);
    },
    saveComment() {
        let self = this;
        // post json to save to server database
        setElemProgress("panelFactureComment", true);
        $.post({
            url: urlFactureCommissionSaveComment,
            data: { idFact: self.FACO_ID, comment: self.FACTURE_COMMENT },
            success: function (response) {
                setElemProgress("factureCommissionView", false);
                if (response.success == false) {
                    generateWithModal(response.error, 'error');
                } else {
                    self.set("FACO_COMM", self.FACTURE_COMMENT);
                    DataSaved("Le commentaire de la facture a été correctement enregistré.");
                    navigationContext.closeKendoWindow(2);
                }
            }
        });
    },
    cancelComment() {
        navigationContext.closeKendoWindow(2);
    },
    Monnaie: 'Euro',
    AVECLOGO: true,
    ADRE_FISC: false,
    REPORT_SENDMAIL: true,
    isTiersPayeurEnabled: true,
    isCodeTVAEnabled: true,
    isNumeroFACOEnabled: false,
    isDateFactEnabled: false,
    isSelectTiersPayeurEnabled: false,
    isComboTvaEnabled: false,
    isExigiEnabled: false,
    bFactureRevision: false,
    TVADataSource() {
        let self = this;
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiServiceBaseUrl + "/GetListTVAByLocalisationFiscale",
                    data: { localisationFiscale: self.get('LOCA_FISC_CODE') },
                    dataType: "json"
                }
            }
        })
    },
    selectTiersPayeur: function () {
        MvvmListSelector_Picker(
            this
            , urlContractantListe
            , "MvvmSelector_Contractant"
            , "Contractants : Liste",
            "1150px",
            "600px",
            false,
            true,
            {
                DataMember: "FACO_TIER_PAYR",
                DataText: "PAYEUR_FULL_NAME",
                DataSelectionMember: "CONT_ID",
                DataSelectionText: "CONT_FULL_NAME"
            });
    },
    tiersPayeurChanged: function () {
        this.getTvaContractant(this.FACO_TIER_PAYR);
    },
    getTvaContractant: function (idContractant) {
        let self = this;
        $.get(
            url = urlWebApiContractantBaseUrl + "/GetTvaContractant",
            data = {
                idContractant: idContractant
            },
            success = function (tvaItem) {
                //console.log('data', tvaItem);
                self.getTvaContractant_success(tvaItem);
            });
    },
    //NBA FICHE 726 FACTURE TALENT A ZERO 
    VerifieSaisie() {
        //NBA FICHE 726 FACTURE TALENT A ZERO 
        if (toDecimalValue(this.FACO_MONT_HT) == 0) {
            showValidationError('Montant : impossible de générer une facture à zéro');
            return false;
        }
        return true;
    },

    getTvaContractant_success: function (tvaItem) {
        // SST : 25/03/2019
        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/754
        // Suite au changement de contractant, et au rechargement de la combo TVA
        // Initialiser le code TVA pour le recalcul
        this.set("TVA_CODE", null);
        this.set("isTvaEditable", true);
        this.set("isEditable", true);
        this.set("FactureAction", "CorrectionEcheance");
        this.set("FACO_TVA_TAUX", 0);
        let dropDown = $("#drpDownTVA_CODE").data("kendoDropDownList");
        // Auto-déployer la combobox
        dropDown.open()

        this.set("LOCA_FISC_CODE", tvaItem.LOCA_FISC_CODE);
        let montantTVA = toDecimalValue(this.FACO_MONT_HT) * toDecimalValue(this.FACO_TVA_TAUX) / 100;
        let montantTTC = toDecimalValue(montantTVA) + toDecimalValue(this.FACO_MONT_HT);

        this.set("FACO_MONT_TVA", montantTVA);
        this.set("FACO_MONT_TTC", montantTTC);
        this.set("FACO_COMP_VENT", tvaItem.TVA_COMP_VENT);
        this.set("FACO_COMP_TVA_COLL", tvaItem.TVA_COMP_TVA_COLL);
        this.set("FACO_COMP_TVA_PAYE", tvaItem.TVA_COMP_TVA_PAYE);


    },
    codeTVAchanged() {
        let self = this;
        setElemProgress("FACO_COMP_VENT", true);
        setElemProgress("FACO_COMP_TVA_COLL", true);
        setElemProgress("FACO_COMP_TVA_PAYE", true);

        $.get(url = urlWebApiServiceBaseUrl + "/GetTVA",
            data = { idTVA: self.TVA_CODE },
            success = function (tvaItem) {
                setElemProgress("FACO_COMP_VENT", false);
                setElemProgress("FACO_COMP_TVA_COLL", false);
                setElemProgress("FACO_COMP_TVA_PAYE", false);
                self.getTauxTva_success(tvaItem);
            });
    },
    getTauxTva_success(tvaItem) {
        let montantTVA = toDecimalValue(this.FACO_MONT_HT) * toDecimalValue(tvaItem.TVA_TAUX) / 100;
        let montantTTC = toDecimalValue(montantTVA) + toDecimalValue(this.FACO_MONT_HT);

        this.set("FACO_TVA_TAUX", tvaItem.TVA_TAUX);
        this.set("FACO_MONT_TVA", montantTVA);
        this.set("FACO_MONT_TTC", montantTTC);
        this.set("FACO_COMP_VENT", tvaItem.TVA_COMP_VENT);
        this.set("FACO_COMP_TVA_COLL", tvaItem.TVA_COMP_TVA_COLL);
        this.set("FACO_COMP_TVA_PAYE", tvaItem.TVA_COMP_TVA_PAYE);
    },
    ComptableDataSource() {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCompta",
                    dataType: "json"
                }
            }
        })
    },
    paramEcran() {
        this.set("isComboTvaEnabled", true)
        this.set("isSelectTiersPayeurEnabled", true)
        this.set("isNumeroFACOEnabled", false)
        this.set("isDateFactEnabled", false)
        this.set('isExigiEnabled', this.isEditable);
    },
    isEditable: false,
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#factureCommissionView")) {
            //NBA FICHE 726 FACTURE TALENT A ZERO 
            if (this.VerifieSaisie()) {
                this.controleSaisieAvecForcage();
            }
        }
    },
    controleSaisieAvecForcage() {
        let item = this.getJSON();
        setElemProgress("factureCommissionView", true);
        $.post({
            url: urlFactureCommissionSaisieForcage,
            data: item,
            success: function (rules) {
                setElemProgress("factureCommissionView", false);
                if (rules && rules.length > 0) {
                    // S'il y a certaines règles de saisie avec forçage, 
                    // il faut les faire accepter toutes par l'utilisateur
                    // avant de procéder à la sauvegarde
                    let rulesSummary = "";
                    rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                    rulesSummary += "Voulez-vous forcer la sélection ?";
                    showDialogOkCancel(rulesSummary, saveFactureCommissionData);
                } else {
                    // Si aucune règle de saisie avec forçage n'a été renvoyée
                    // Appeler le traitement d'écriture dans la base de données
                    saveFactureCommissionData();
                }
            }
        });
    },
    save: function (rules) {
        // post json to save to server database
        setElemProgress("factureCommissionView", true);
        let item = this.getJSON();
        let self = this;
        if (item.ADRE_FISC == false) { item.FACO_TYPE_ADR = 'COR' }
        else { item.FACO_TYPE_ADR = 'FIS' }
        // affecter le membre rules 
        item.DataRules = rules;
        let currentSelectionId = item.FACO_ID;
        $.post({
            url: urlFactureCommissionSave,
            data: item,
            success: function (response) {
                setElemProgress("factureCommissionView", false);
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    //if (currentUserProfile.SocieteExerciePrecedentClos == false) {
                    //    let msgWarnin = "Attention! Vous venez de saisir un avoir, exceptionnellement avant la clôture de l'exercice précédent, Veuillez ne pas refacturer avant son transfert en compta, la personne habilitée pour cette opération a été alertée par mail.";
                    //    generateWithModal(msgWarnin, "warning");
                    //}
                    //else {
                    //    generateWithModal("Un avoir a été saisi", "success");
                    //}
                    //if (currentSelectionId == 0) {
                    currentSelectionId = response.itemId;
                    //}
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridFactureCommission", "SelectDataRowOnLoad", "FACO_ID", currentSelectionId);

                    //self.paramEcran();
                    //gridFactureCommissionCtx.toolbar.btnFactImpression.enable(true);
                    DataSaved();
                }
            }
        });
    },
    duplicataFactureCommission() {
        let duplicata = true;
        this.imprimerFactureOrDuplicataCommission(duplicata);
    },
    impressionFactureCommission() {
        let duplicata = false;
        this.imprimerFactureOrDuplicataCommission(duplicata);
    },
    imprimerFactureOrDuplicataCommission(duplicata) {

        let reportDefintion = this.getReportConfig(duplicata);
        fnGetCrystalReport(reportDefintion.reportFolder, reportDefintion.reportName, reportDefintion.reportAppCode, reportDefintion.reportKendoTitle, reportDefintion.reportParams)
    },
    getReportConfig(duplicata) {
        let reportName;
        let reportAppCode;
        let reportKendoTitle;
        if (viewModelFactureCommission.AVECLOGO) {
            reportName = kendo.format("Facture{0}", viewModelFactureCommission.SOCI_CODE);
        }
        else {
            reportName = "Facture";
        }
        switch (viewModelFactureCommission.FACO_STAT) {
            case "FAC":
                if ((viewModelFactureCommission.LOCA_FISC_CODE == "FRA")
                    || (viewModelFactureCommission.LOCA_FISC_CODE == "FR")) {
                    reportAppCode = "FCOMM_FRA";
                }
                else {
                    reportAppCode = "FCOMM_ETR";

                }
                break;
            default:
                if ((viewModelFactureCommission.LOCA_FISC_CODE == "FRA")
                    || (viewModelFactureCommission.LOCA_FISC_CODE == "FR")) {
                    reportAppCode = "ACOMM_FRA"
                }
                else { reportAppCode = "ACOMM_ETR" }
                break;
        }
        switch (duplicata) {
            case false:
                reportKendoTitle = "Edition facture de commission";
                break;
            case true:
                reportKendoTitle = "Duplicata facture de commission";
                break;
        }
        // reportKendoTitle = "Edition facture.";
        let paramArray = [
            { paramName: "Duplicata", stiParam: "Duplicata", paramValue: duplicata },
            { paramName: "paramNumFacture", stiParam: "NumeFact", paramValue: viewModelFactureCommission.FACO_NUME },
            { paramName: "FACO_ID", stiParam: "FACO_ID", paramValue: viewModelFactureCommission.FACO_ID },
            { paramName: "paramtypeFacture", stiParam: "TypeFacture", paramValue: "COM" },
            { paramName: "ModReglement", stiParam: "ModReglement", paramValue: viewModelFactureCommission.FACO_MODE_REGL },
            { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: viewModelFactureCommission.REPORT_SENDMAIL },
            { paramName: "AdrFiscal", stiParam: "AdrFiscal", paramValue: this.ADRE_FISC },];

        let objReportConfig = {
            // Définition des membres de base
            reportName: reportName,
            reportKendoTitle: reportKendoTitle,
            reportFolder: "ReportCompta",
            reportAppCode: reportAppCode,
            reportParams: paramArray
        };
        return objReportConfig;
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewFactureCommission == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectFactureCommission(); // codée dns FactureCommission.js
            //DisplayFactureCommission(false);
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridFactureCommission");
            $("div#factureCommissionDetail").fadeOut()
            //fnFermerFactureCommission(); // SST : codée dans FactureCommission.js
        }
    },
    isTvaEditable: false,
    isAdminEditable() {
        return currentUserProfile.OperateurType == "HPR";
    },
    edit() {
        showDialogInputTextBox("Saisir le mot de passe :", editFactureCommission);
    },
    getJSON: function () {

        // SST  : Ne pas oublier tous les champs calculés de mettre à jour le vrai champs
        // Exemple :
        // 

        let item = this.toJSON(); //easy way to get a clean copy
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js


        // SST & NBA 07/07/2017
        // Cauchemar javascript decimal values lots du post ajax
        // sont à null côté Controller
        item.FACO_MONT_BRUT_HT = toJsonDecimal(item.FACO_MONT_BRUT_HT);
        item.FACO_TVA_TAUX = toJsonDecimal(item.FACO_TVA_TAUX);
        item.FACO_MONT_TVA = toJsonDecimal(item.FACO_MONT_TVA);
        item.FACO_MONT_TTC = toJsonDecimal(item.FACO_MONT_TTC);
        item.FACO_MONT_HT = toJsonDecimal(item.FACO_MONT_HT);
        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});