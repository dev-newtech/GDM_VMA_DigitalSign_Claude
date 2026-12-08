var viewModelMvtFond = null;
var viewModelMvtFondClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));

    },
    Mono_Affectation: false,
    TypeAffectationMono: null,
    dataValue: null,
    dataId: null,
    COUT_GENE_OD: null,
    AVECLOGO: true,
    MVTF_AUXI_NOM: null,
    ancienMontant: null,
    refe_tire() {
        if (this.isTypeVIR() == true || this.isTypeCHV() == true) {
            return this.get("MVTF_LIBE_OPE1");
        }
    },
    chkRemiseChqEnabled: false,
    numFactEnabled() {
        return ((this.get('Mono_Affectation') == true) && (this.get('TypeAffectationMono') != 'OD'))
    },
    AuxiliareNotEnabled: false,
    iscomboAffectaEnabled() {
        if (this.get('isEditable'))
            return this.get('Mono_Affectation')

        else return this.get('isEditable')
    },
    // ses methodes sont obligatoire car leurs valeur changent dans parametrageTypeMvtf
    isMonoAffEnabled: false,
    isMontantEnabled: false,
    isNatureEnabled: false,
    isLibe1Enabled: false,
    isLibe2Enabled: false,
    formTitle: function () {
        if (this.get("IsNewMvtFond"))
            return "Nouvelle Mvt de fond";
        else
            return kendo.format("Détail du Mvt du fond");
    },
    affectationListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeAffectationMono",
                dataType: "json"
            }
        }
    }),

    compteGeneListDataSource() {
        let typeMvtFond = this.TYMO_CODE;
        if (!typeMvtFond)
            return;
        let selection = "=";
        let typeCompte = "";
        switch (typeMvtFond) {
            case "CHA":
            case "CHV":
            case "VIR":
            case "REV":
                typeCompte = "BQ";
                break;
            case "ODA":
                typeCompte = "ATT";
                break;
            case "ODD":
                typeCompte = "BQ";
                selection = " <> ";
                break;
            default:
                break;
        }
        console.log("typeMvtFond", typeMvtFond)
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServCompteUtilType",
                    dataType: "json",
                    data: {
                        strTri: "COUT_LIBE",
                        typeCompte: typeCompte,
                        selection: selection
                    }
                }
            }
        })
    },

    comptableAffectaListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListCompta",
                dataType: "json"
            }
        }
    }),
    natureListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListNature",
                dataType: "json"
            }
        }
    }),
    compteGeneChanged() {
        this.viderComboAuxiliare();
        this.setCOUT_LIBE_And_Nom();
    },
    viderComboAuxiliare(){
        this.set("MVTF_AUXI", null);
        this.set("MVTF_AUXI_NOM", null);
    },
    setCOUT_LIBE_And_Nom() {
        let self = this;
        let propCoutLibe = "COUT_LIBE" + this.TYMO_CODE;
        let propCoutNom = "COUT_BANC_NOM" + this.TYMO_CODE;
        let propCoutRIB = "COUT_BANC_RIB" + this.TYMO_CODE;
        setElemProgress(propCoutLibe, true);
        setElemProgress(propCoutNom, true);
        setElemProgress(propCoutRIB, true);
        $.post({
            url: urlMvtFondsetCOUT_GENE,
            data: { coutGene: self.COUT_GENE },
            success: function (MvtFondItem) {
                setElemProgress(propCoutLibe, false);
                setElemProgress(propCoutNom, false);
                setElemProgress(propCoutRIB, false);
                if (MvtFondItem.COUT_BANC_RIB != null || MvtFondItem.COUT_BANC_RIB.trim().length > 0) {
                    MvtFondItem.COUT_BANC_RIB = MvtFondItem.COUT_BANC_RIB.split(" ")[0] + " - " + MvtFondItem.COUT_BANC_RIB.split(" ")[1] + " - " + MvtFondItem.COUT_BANC_RIB.split(" ")[2] + " - " + MvtFondItem.COUT_BANC_RIB.split(" ")[3]
                }
                self.set("COUT_LIBE", MvtFondItem.COUT_LIBE);
                self.set("COUT_BANC_NOM", MvtFondItem.COUT_BANC_NOM);
                self.set("COUT_BANC_RIB", MvtFondItem.COUT_BANC_RIB);
                self.set("TYCO_CODE", MvtFondItem.TYCO_CODE);
            }
        });
    },
    isVisibleByType() {
    },
    isTypeCHA() {
        let typeMvtFond = this.TYMO_CODE;
        if (!$("#GridMvtFondPopup").data("kendoGrid"))
        { return ("CHA" == typeMvtFond) }
        else
        { return true; }

    },
    isTypeCHV() {
        let typeMvtFond = this.TYMO_CODE;
        return ("CHV" == typeMvtFond)
    },
    isTypeCNE() {
        let typeMvtFond = this.TYMO_CODE;
        return ("CNE" == typeMvtFond)
    },
    isTypeODA() {
        let typeListModeMvtFond = this.TYMO_CODE;
        //si on ouvre le selector de mvtFond de type CHA 
        if (!$("#GridMvtFondPopup").data("kendoGrid"))
        { return ("ODA" == typeListModeMvtFond) }
        else
        { return false; }
    },
    isTypeEDT() {
        let typeMvtFond = this.TYMO_CODE;
        return ("EDT" == typeMvtFond)
    },
    isTypeODD() {
        let typeMvtFond = this.TYMO_CODE;
        return ("ODD" == typeMvtFond)
    },
    isTypeREV() {
        let typeMvtFond = this.TYMO_CODE;
        return ("REV" == typeMvtFond)
    },
    isTypeVDC() {
        let typeMvtFond = this.TYMO_CODE;
        return ("VDC" == typeMvtFond)
    },
    isTypeVIR() {
        let typeMvtFond = this.TYMO_CODE;
        return ("VIR" == typeMvtFond)
    },
    isCompteCTA() {
        let typeCpteUtili = this.get("TYCO_CODE");
        return ("CTA" == typeCpteUtili)
    },
    isCompteCCA() {
        let typeCpteUtili = this.get("TYCO_CODE");
        return ("CCA" == typeCpteUtili)
    },
    isCompteCCO() {
        let typeCpteUtili = this.get("TYCO_CODE");
        return ("CCO" == typeCpteUtili)
    },
    isCpteother() {
        let typeCpteUtili = this.get("TYCO_CODE");
        let cpteOther = ("CCO" != typeCpteUtili && "CCA" != typeCpteUtili && "CTA" != typeCpteUtili);
        return cpteOther;
    },
    isLogoEnabled() {
        let typeMvtFond = this.TYMO_CODE;
        return ((typeMvtFond == "CNE") || (typeMvtFond == "VDC") || (typeMvtFond == "EDT"))
    },
    selectEcheanceFacture() {
        let affectComboValue = this.get('TypeAffectationMono');
        // si la vl du combo du mono affecta est Talent 
        if (affectComboValue == 'TAL') {
            MvvmListSelector_Picker(
                  this
                , urlEcheanceList
                , "MvvmSelector_ListEcheanceFactureeRemuneration"
                , "Echéance facturé : Séléction",
                "1150px",
                "600px",
                false,
                false,
                {
                    DataMember: "FACT_NUME",
                    DataText: "FACT_NUME",
                    DataSelectionMember: "ECHE_FARE_NUME",
                    DataSelectionText: "ECHE_FARE_NUME"
                });
        }
        else {

            MvvmListSelector_Picker(
                     this
                   , urlEcheanceList
                   , "MvvmSelector_ListEcheanceFactureeCommission"
                   , "Echéance facturé : Séléction",
                   "1150px",
                   "600px",
                   false,
                   false,
                   {
                       DataMember: "FACT_NUME",
                       DataText: "FACT_NUME",
                       DataSelectionMember: "ECHE_FACO_NUME",
                       DataSelectionText: "ECHE_FACO_NUME"
                   });
        }
    },
    DoAfterGetInfoFacture(dataItemSelected) {
        let typeMvtFond = this.TYMO_CODE;
        if (typeMvtFond == "CNE" || typeMvtFond == "VDC") {
            if (dataItemSelected.TALE_FRAIS_REEL_REFU == "O") {
                showDialogOk("Attention, ce talent ne prend pas d’abattement", this.controleSaisie, this)
            } else {
                this.controleSaisie()
            }
        }
        else { this.controleSaisie() }
    },
    selectAuxiliaire() {
        let typeCpteUtili = this.get("TYCO_CODE");
        let serviceName;
        let dataBindings;
        switch (typeCpteUtili) {
            case "CCA":
                MvvmListSelector_Picker(
              this
            , urlAyDroitListe
            , "MvvmSelector_AyDroitEditionRelevDesOperCmptCour"
            , "Sélection d'un ayants droits"
            , "1150px"
            , "600px"
            , false
            , true
            , {
                DataMember: "MVTF_AUXI",
                DataText: "MVTF_AUXI_NOM",
                DataSelectionMember: "AYAN_ID",
                DataSelectionText: "AYANT_FULL_NAME"
            });

                break;
            case "CCO":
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
                                  DataMember: "MVTF_AUXI",
                                  DataText: "MVTF_AUXI_NOM",
                                  DataSelectionMember: "CONT_ID",
                                  DataSelectionText: "CONT_NOM"
                              });
                break;
            case "CTA":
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
                         DataMember: "MVTF_AUXI",
                         DataText: "MVTF_AUXI_NOM",
                         DataSelectionMember: "TALE_ID",
                         DataSelectionText: "TALENT_DESCRIPTION"
                     });

                break;

        }
    },
    AuxiliareNotEnabled() {
        let typeCpteUtili = this.get("TYCO_CODE");
        if (typeCpteUtili != "CCA" && typeCpteUtili != "CCO" && typeCpteUtili != "CTA")
        { return false }
        else
        { return true }
    },
    naturechanged() {
        let typeMvtFond = this.TYMO_CODE;
        let natureValue = this.get('MVTF_NATU');
        switch (typeMvtFond) {
            case "CHA":
                this.MVTF_SENS_fn();
                if (natureValue == 'N') {
                    this.set('MVTF_REMI_CHQ_BOOL', false)
                    if (this.get('isEditable') == true)
                        this.set('chkRemiseChqEnabled', true)
                }
                else {
                    this.set('MVTF_REMI_CHQ_BOOL', true)
                    if (this.get('isEditable') == true)
                        this.set('chkRemiseChqEnabled', false)
                }
                break;
        }

    },
    MVTF_SENS_fn() {
        let typeMvtFond = this.TYMO_CODE;
        if (typeMvtFond == "REV") {
            switch (this.get('MVTF_NATU')) {
                case 'N':
                    this.set("MVTF_SENS", "C")
                    return 'C';
                default:
                    this.set("MVTF_SENS", "D")
                    return 'D';
            }
        }
        switch (this.get('MVTF_NATU')) {
            case 'N':
                this.set("MVTF_SENS", "D")
                return 'D';
            default:
                this.set("MVTF_SENS", "C")
                return 'C';
        }
    },
    isMono_AffectationChecked() {
        let typeMvtFond = this.TYMO_CODE;
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/391
        if (this.MVTF_SOLD == 0) {
            this.set('Mono_Affectation', false);
            generateWithModal("Impossible d'effectuer une affectation sur un avoir ou une annulation d'appel d'échéance", "error");
            return;
        }
        //when checked
        if (this.get('Mono_Affectation')) {
            if (typeMvtFond == "CNE"
            || typeMvtFond == "EDT"
            || typeMvtFond == "VDC") {
                this.set('TypeAffectationMono', 'TAL')
                this.set('iscomboAffectaEnabled', false)
            }
            else {
                if (typeMvtFond == "VIR" || typeMvtFond == "CHV") {
                    this.set('TypeAffectationMono', "COM");
                }
                this.set('iscomboAffectaEnabled', true)
            }
        }
        else {
            this.set('TypeAffectationMono', '...')
            this.set('iscomboAffectaEnabled', false)
        }

    },

    //appeler en cas d'ajout MvtFond.js
    parametrageTypeMvtf() {
        let typeMvtFond = this.TYMO_CODE;
        if (this.get('isEditable') == true) {
            this.set('isNatureEnabled', true)
            this.set('isLibe1Enabled', true)
            this.set('isLibe2Enabled', true)
            this.set('isMonoAffEnabled', true)
            this.set('isMontantEnabled', true)
        } else {
            //aprés le save mette a jour l enabled des champs suivant
            this.set('isNatureEnabled', false);
            this.set('isLibe1Enabled', false);
            this.set('isLibe2Enabled', false);
            this.set('isMonoAffEnabled', false);
            this.set('isMontantEnabled', false);
            return;
        }
        switch (typeMvtFond) {
            case "EDT":
            case "VDC":
            case "VIR":
            case "ODD":
                this.set('chkRemiseChqEnabled', false);
                if (this.IsNewMvtFond == true)
                    this.set('MVTF_REMI_CHQ_BOOL', true);
                break;
            case "CNE":
            case "CHV":
                if (this.isEditable == true) {
                    this.set('chkRemiseChqEnabled', true)
                }
                break;
            case "CHA":
                if (this.isEditable == true) {
                    this.set('chkRemiseChqEnabled', true)
                }
                this.set('isMonoAffEnabled', false)
                break;
            case "ODA":
                this.set('chkRemiseChqEnabled', false);
                if (this.IsNewMvtFond == true)
                    this.set('MVTF_REMI_CHQ_BOOL', true);

                this.set('isMontantEnabled', false)
                this.set('isNatureEnabled', false)
                this.set('isLibe1Enabled', false)
                this.set('isLibe2Enabled', false)
                break;
            case "REV":
                this.set('chkRemiseChqEnabled', false);
                if (this.IsNewMvtFond == true)
                    this.set('MVTF_REMI_CHQ_BOOL', true);
                this.set('isMonoAffEnabled', false)
                break;
        }
    },
    selectMvtCHA() {
        MvvmListSelector_Picker(
            this
          , urlMvtFondList
          , "MvvmSelector_MvtFondCHA"
          , "Mouvement de fond CHA  : Séléction",
          "1150px",
          "820px",
          false,
          false,
          {
              DataMember: "MVTF_CHA",
              DataText: "MVTF_CHA",
              DataSelectionMember: "MVTF_NUME_OPER",
              DataSelectionText: "MVTF_NUME_OPER"
          });
    },
    fillMvtODAData(dataItem) {
        this.set("MVTF_LIBE_OPE1", dataItem.MVTF_LIBE_OPE1);
        this.set("MVTF_LIBE_OPE2", dataItem.MVTF_LIBE_OPE1);
        this.set("COMP_CODE", dataItem.COMP_CODE);
        this.set("MVTF_NATU", dataItem.MVTF_NATU);
        this.set("MVTF_MONT", dataItem.MVTF_MONT);
    },
    beforeSave: function () {

        // Validation par défaut (basée sur les attributs HTML required et validationMessage)
        let panelToValidateHeader = $("div#MvtFondView #panelBodyHeader");
        let panelToValidate = $("div#MvtFondView #panelFields_" + this.TYMO_CODE);
        let panelToValidateFooter = $("div#MvtFondView #panelBodyFooter");

        if (NeoValidate("div#MvtFondView #panelBodyHeader") == false) {
            return;
        }
        else if (NeoValidate(panelToValidate) == false) {
            return;
        }
        else if (NeoValidate(panelToValidateFooter) == false) {
            return;
        }
        else {
            // SST 26/03/2018
            if (this.Mono_Affectation && this.TypeAffectationMono == null) {
                generateWithModal("Saisir le type de facture", "error");
                return;
            }

            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/272
            if (this.Mono_Affectation && this.FACT_NUME == null && this.TypeAffectationMono != 'OD') {
                generateWithModal("Saisir un # de facture", "error");
                return;
            }
            else if (this.Mono_Affectation && this.TypeAffectationMono != 'OD') {
                this.set('FACT_NUME', this.FACT_NUME.trim());
            }


            // Correction de l'erreur JavaScript qi surgit lors du bainding de nouveau du viewModelMvtFond
            // "Uncaught TypeError  : Can not read property 0 of Undefined
            // at init.refresh (kendo.all.min.js:29)
            // Il faut enlever les data-role=Validator rajoutés par la commande 
            // .kendoValidator({ validateOnBlur: false })
            // pour que le bindng de nouveau marche.
            panelToValidateHeader.removeAttr("data-role");
            panelToValidate.removeAttr("data-role");
            panelToValidateFooter.removeAttr("data-role");

            if (this.get('Mono_Affectation') == true && this.get('TypeAffectationMono') != "OD") {
                viewModelContext.getInfofacture(this, this.FACT_NUME, "MvtFondView");
            }
            else { this.controleSaisie() }
        }
    },
    // callBack_ok : si on passe 
    controleSaisie(item) {      // post json to save to server database

        if (!item) {
            item = this.getJSON();
        }
        else {
            item = item.getJSON();
        }
        //let self = item;
        ShowSpinner()
        $.post({
            url: urlControleSaisie,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    viewModelMvtFond.controleSaisieAvecForcage();
                }
            }
        });

    },
    controleSaisieAvecForcage() {
        ShowSpinner()
        let item = this.getJSON();
        let self = this;

        $.post({
            url: urlMvtFondControleSaisieForcage,
            data: item,
            success: function (rules) {
                HideSpinner();
                if (rules && rules.length > 0) {
                    // S'il y a certaines règles de saisie avec forçage, 
                    // il faut les faire accepter toutes par l'utilisateur
                    // avant de procéder à la sauvegarde
                    let rulesSummary = "";
                    rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                    rulesSummary += "Voulez-vous forcer la sélection ?";
                    showDialogOkCancel(rulesSummary, saisieAffectation);
                } else {
                    // Si aucune règle de saisie avec forçage n'a été renvoyée
                    // Appeler le traitement d'écriture dans la base de données
                    self.saisieAffectation()
                }
            }
        });


    },
    saisieAffectation() {
        //récupéer le item affectation 
        if (this.isTypeVIR() == true || this.isTypeCHV() == true) {
            this.set("MVTF_REFE_TIRE", this.refe_tire())
        }
        let self = this;
        let typeMvtFond = self.TYMO_CODE;
        //voir avec sst
        /*
        If Action = tacCreation Then
    .solde = .montant
        Else
            .solde = .montant - MvtfEnCours.montant + MvtfEnCours.solde
        End If*/
        let soldeMvtFond;
        if (this.IsNewMvtFond == true) {
            soldeMvtFond = toDecimalValue(this.get("MVTF_MONT"))
            this.set("ancienMontant", this.MVTF_MONT)
        }
        else {
            soldeMvtFond = toDecimalValue(this.get("MVTF_MONT")) - toDecimalValue(this.get("ancienMontant")) + toDecimalValue(this.get("MVTF_SOLD"));
        }
        this.set("MVTF_SOLD", soldeMvtFond);
        // SST 28/11/2018
        // Trés important
        // this.getJSON(); doit être fait aprés le recalcul du solde car on l'envoie 
        // dans $.post rlGetAffectationFromMvtFond
        let item = this.getJSON();
        let dataItem;
        if (typeMvtFond == "REV") {
            dataItem = cloneObject(this);
            let urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationOD_REV.html";
            navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationOD_REV', dataItem, 'AffectationOD_REV', 900, 600);
        }
        else if (typeMvtFond != "CHA") {
            /** si mono affactation***/
            if (self.get('Mono_Affectation') == true) {

                $.post({
                    url: urlGetAffectationFromMvtFond,
                    data: item,
                    success: function (itemAffecta) {
                        console.log("itemAffecta à créer :", itemAffecta)
                        //si talent 
                        itemAffecta.callFrom = "MvtFond";
                        if (self.get('TypeAffectationMono') == 'TAL') {
                            let urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationTalent.html";
                            navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationTalent', itemAffecta, 'AffectationTalent', 1150, 900);

                        }  //si commission
                        else if (self.get('TypeAffectationMono') == 'COM') {
                            let urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationCommission.html";
                            navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationCommission', itemAffecta, 'AffectationCommission', 1150, 700);
                        }//si OD 
                        else {
                            let urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationOD.html";
                            navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationOD', itemAffecta, 'AffectationOD', 800, 300);
                        }
                    }
                });
            }
            else { /** si multi affactation ***/
                let popupTitle = kendo.format("Affectations multiples : Listes  ");

                navigationContext.loadUrlPopup(urlAffectationListe, { listMode: "ListModeAffectationMultiple" }, popupTitle, 1200, 680);
            }
        }
        else {//si On est en REV et CHA pas d'affectation
            self.save();
        }
    },
    visualiserAffectation() {

        let typeMvtFond = this.TYMO_CODE;
        if (typeMvtFond == "REV") {
            let dataItem = cloneObject(this);
            if (dataItem.MVTF_REV_RIB != null || dataItem.MVTF_REV_RIB.trim().length > 0) {
                this.set("banque_Num", dataItem.MVTF_REV_RIB.split(" ")[0])
                this.set("guichet_Num", dataItem.MVTF_REV_RIB.split(" ")[1])
                this.set("cpte_Num", dataItem.MVTF_REV_RIB.split(" ")[2])
                this.set("cle_Num", dataItem.MVTF_REV_RIB.split(" ")[3])
            }
            if (dataItem.MVTF_REV_IBAN != null || dataItem.MVTF_REV_IBAN.trim().length > 0) {
                this.set("iban1", dataItem.MVTF_REV_IBAN.substring(0, 4))
                this.set("iban2", dataItem.MVTF_REV_IBAN.substring(4, 8))
                this.set("iban3", dataItem.MVTF_REV_IBAN.substring(8, 12))
                this.set("iban4", dataItem.MVTF_REV_IBAN.substring(12, 16))
                this.set("iban5", dataItem.MVTF_REV_IBAN.substring(16, 20))
                this.set("iban6", dataItem.MVTF_REV_IBAN.substring(20, 24))
                this.set("iban7", dataItem.MVTF_REV_IBAN.substring(24, 27))
            }
            let urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationOD_REV.html";
            navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationOD_REV', dataItem, 'AffectationOD_REV', 900, 600);
        }
        else if (typeMvtFond != "CHA") {
            let popupTitle = kendo.format("Affectations multiples : Listes  ");
            navigationContext.loadUrlPopup(urlAffectationListe, { listMode: "ListModeAffectationMultiple" }, popupTitle, 1200, 680);
        }
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        $.post({
            url: urlMvtFondSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    console.log('response', response)

                    let currentSelectionId = response.itemId;

                    RefreshGridWithArgs("GridMvtFond", "SelectDataRowOnLoad", "MVTF_NUME_OPER", currentSelectionId);
                    viewModelMvtFond.set("isEditable", false)
                    DataSaved(null,true);
                }
            }
        });
    },
    setAuxiliaireInfo() {
        setElemProgress("MVTF_AUXI_NOM", true);
        let self = this;
        $.post({
            url: urlMvtFondSetAuxiliaireInfo,
            data: { coutGene: self.COUT_GENE, revAuxi: self.MVTF_AUXI },
            success: function (itemAuxi) {
                setElemProgress("MVTF_AUXI_NOM", false);
                self.set("MVTF_AUXI_NOM", itemAuxi.nomAuxiliare)
            }
        });
    },
    databind() {
        if (this.COUT_BANC_RIB != null) {
            this.set("COUT_BANC_RIB", this.COUT_BANC_RIB.split(" ")[0] + " - " + this.COUT_BANC_RIB.split(" ")[1] + " - " + this.COUT_BANC_RIB.split(" ")[2] + " - " + this.COUT_BANC_RIB.split(" ")[3])
        }
        this.setAuxiliaireInfo();
        //MCA 10/01/2018: pour parametrageTypeMvtf ,if rappeller le vm que isEditable=false 
        viewModelMvtFond.set("isEditable", false);
        viewModelMvtFond.set("AVECLOGO", true);
        this.parametrageTypeMvtf();
        this.naturechanged();
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewMvtFond == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectMvtFond(); // codée dns Clause.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridMvtFond");
            $("div#MvtFondDetail").fadeOut();
        }
        scrollUp();
    },
    btnPrevAndNextSelect() {
        return !this.get("isEditable");
    },
    getJSON: function () {
        // SST  : Ne pas oublier tous les champs calculés de mettre à jour le vrai champs
        // ....

        let item = this.toJSON(); //easy way to get a clean copy

        item = toJsonDates(item); // Voir implémentation dans common.js
        item.MVTF_SOLD = formatDecimal(item.MVTF_SOLD);
        item.MVTF_MONT = formatDecimal(item.MVTF_MONT);
        item.ECHE_TALE_MONT = formatDecimal(item.ECHE_TALE_MONT)
        item.ECHE_COMM_SOLD = formatDecimal(item.ECHE_COMM_SOLD)
        item.ECHE_COMM_MONT = formatDecimal(item.ECHE_COMM_MONT)
        item.ECHE_COMM_TAUX_TVA = formatDecimal(item.ECHE_COMM_TAUX_TVA)
        item.ECHE_TALE_CUMU = formatDecimal(item.ECHE_TALE_CUMU)
        item.ECHE_TALE_SOLD = formatDecimal(item.ECHE_TALE_SOLD)
        item.ENCA_NET = formatDecimal(item.ENCA_NET)
        return item; //return the copy to be serialized
    }
});