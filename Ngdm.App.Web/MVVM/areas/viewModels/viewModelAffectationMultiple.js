var viewModelAffectationMultiple = null;
var viewModelAffectationMultipleClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    TypeAffectationMono: false,
    typeAffectaEnabled: false,
    modeSelection: "fact",
    callFromSelectorFacture: false,
    affectationTypeListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeAffectationMono",
                dataType: "json"
            }
        }
    }),
    databind() {
        this.set('TypeAffectationMono', false)
        let typeMvtFond = viewModelMvtFond.get('TYMO_CODE')
        if (this.IsNewAffectation) {
            switch (typeMvtFond) {
                case "CNE":
                case "EDT":
                case "VDC":
                    this.set('ENCA_TYPE', 'TAL')
                    this.set('typeAffectaEnabled', false)
                    break;
                default:
                    this.set('ENCA_TYPE', null)
                    this.set('typeAffectaEnabled', this.get('isEditable'));
                    break;

            }
        }
    }, 
    radioModeSelectionEnabled() {
        // ajouter && this.get('isEditable')
        return (this.get('ENCA_TYPE') != "OD" && this.get('isEditable'))
    },

    selectEcheanceFactureAffecMulti() {
        let affectComboValue = this.get('ENCA_TYPE');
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
    echeanceFacture(strMvvmSelector) {
        MvvmListSelector_Picker(
                       this
                     , urlEcheanceList
                     , strMvvmSelector
                     , "Echéance facturé : Séléction",
                     "1150px",
                     "600px",
                     false,
                     true,
              {
                  DataMember: "AFFA_ID",
                  DataText: "AFFA_ID",
                  DataSelectionMember: "AFFA_ID",
                  DataSelectionText: "AFFA_ID"
              });
    },
    factureChangedAfterSelection: function (dataItemSelected) {
        this.set("TALENT_FULL_NAME", dataItemSelected.TALENT_FULL_NAME)
        this.set("CONT_NOM", dataItemSelected.CONTRACTANT_NOM)
        this.set("PAYEUR_NOM", dataItemSelected.PAYEUR_NOM)
        this.set("AYANT_FULL_NAME", dataItemSelected.AYANT_FULL_NAME)
        this.set("TYPE_REMU_CODE", dataItemSelected.TYPE_REMU_CODE)
        this.set("ECHE_TALE_MONT", dataItemSelected.ECHE_TALE_MONT)
        this.set("AFFA_LIBE", dataItemSelected.AFFA_LIBE)
        this.set("ECHE_LIBE", dataItemSelected.ECHE_LIBE)
        this.set("AFFA_ID", dataItemSelected.AFFA_ID)
        this.set("AFFA_LIBE", dataItemSelected.AFFA_LIBE)
        this.set("ECHE_COMM_SOLD", dataItemSelected.ECHE_COMM_SOLD)
        this.set("ECHE_COMM_MONT", dataItemSelected.ECHE_COMM_MONT)
        this.set("ECHE_COMM_TAUX_TVA", dataItemSelected.ECHE_COMM_TAUX_TVA)
        this.set("ECHE_FACO_TIER_PAYR", dataItemSelected.ECHE_FACO_TIER_PAYR)
        this.set("CONT_ID", dataItemSelected.CONT_ID)
        this.set("ECHE_RANG", dataItemSelected.ECHE_RANG)
        this.set("ECHE_LIBE", dataItemSelected.ECHE_LIBE)
        this.set("ECHE_TALE_SOLD", dataItemSelected.ECHE_TALE_SOLD)
        this.set("ECHE_TALE_CUMU", dataItemSelected.ECHE_TALE_CUMU)
        this.set("ECHE_FARE_NUME", dataItemSelected.ECHE_FARE_NUME)
        this.set("ECHE_FACO_NUME", dataItemSelected.ECHE_FACO_NUME)
        /* http://nbconseil-helpdesk.com/cockpit/tickets/edit/240 */
        let compteAuxi = (dataItemSelected.ECHE_FACO_TIER_PAYR == null) ? dataItemSelected.CONT_ID : dataItemSelected.ECHE_FACO_TIER_PAYR;
        this.set("ENCA_COMP_AUXI", compteAuxi)
        if (this.ENCA_TYPE == "TAL")
            this.set("FACT_NUME", dataItemSelected.ECHE_FARE_NUME)
        else
            this.set("FACT_NUME", dataItemSelected.ECHE_FACO_NUME)

        switch (this.TYPE_REMU_CODE) {
            case "SL":
                this.set("TYPE_REMU_LIBE", "Salaire");
                break;
            case "RA":
                this.set("TYPE_REMU_LIBE", "Redevances");
                break;
            case "RD":
                this.set("TYPE_REMU_LIBE", "Redevances disques");
                break;
            case "RM":
                this.set("TYPE_REMU_LIBE", "Redevances mannequin");
                break;
            case "PF":
                this.set("TYPE_REMU_LIBE", "Produits financiers");
                break;
            case "IT":
                this.set("TYPE_REMU_LIBE", "Indemnités");
                break;
            case "DA":
                this.set("TYPE_REMU_LIBE", "Droits d'auteur");
                break;
        }
        this.set("callFromSelectorFacture", true)
    },
    DoAfterGetInfoFacture(dataItemSelected, vmAffecta) {
        switch (dataItemSelected.TYPE_REMU_CODE) {
            case "SL":
                vmAffecta.set("TYPE_REMU_LIBE", "Salaire");
                break;
            case "RA":
                vmAffecta.set("TYPE_REMU_LIBE", "Redevances");
                break;
            case "RD":
                vmAffecta.set("TYPE_REMU_LIBE", "Redevances disques");
                break;
            case "RM":
                vmAffecta.set("TYPE_REMU_LIBE", "Redevances mannequin");
                break;
            case "PF":
                vmAffecta.set("TYPE_REMU_LIBE", "Produits financiers");
                break;
            case "IT":
                vmAffecta.set("TYPE_REMU_LIBE", "Indemnités");
                break;
            case "DA":
                vmAffecta.set("TYPE_REMU_LIBE", "Droits d'auteur");
                break;
        }
        this.loadDestinationPopup();
    },
    loadDestinationPopup() {
        let dataItem;
        let urlPopup;
        switch (this.get('ENCA_TYPE')) {
            case 'TAL':

                urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationTalent.html";
                dataItem = cloneObject(this);
                dataItem.level = "2";
                navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationTalent', dataItem, 'AffectationTalent', 1150, 900, 2);

                break;
            case 'COM':
                dataItem = cloneObject(this);
                dataItem.level = "2";
                urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationCommission.html";
                navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationCommission', dataItem, 'AffectationCommission', 1150, 700, 2);

                break;
            case 'OD':
                dataItem = cloneObject(this);
                dataItem.level = "2";
                urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationOD.html";
                navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationOD', dataItem, 'AffectationOD', 800, 300, 2);

                break
        }
    },
    selectEcheanceParAffaire() {
        this.echeanceFacture("MvvmSelector_EcheanceFactureesParAffaire");
    },
    selectEcheanceParTalent() {
        this.echeanceFacture("MvvmSelector_EcheanceFactureesParTalent");
    },
    selectEcheanceParContractant() {
        this.echeanceFacture("MvvmSelector_EcheanceFactureesParContractant");
    },
    numFactEnabled() {
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/289
        return (this.get('modeSelection') == 'fact' && this.get('isEditable') && this.get('ENCA_TYPE') != 'OD')
    },
    isEcheAffaire() {
        return (this.get('modeSelection') == 'Affaire')
    },

    isEcheTalent() {
        return (this.get('modeSelection') == 'Talent')
    },
    isEcheContractant() {
        return (this.get('modeSelection') == 'Contractant')
    },
    visualiserAffectationTalent(itemAffecta) {
        urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationTalent.html";
        itemAffecta.VisualiserCall = true;
        navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationTalent', itemAffecta, 'AffectationTalent', 1150, 900, 2);
    },
    visualiserAffectationCommission(itemAffecta) {
        urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationCommission.html";
        navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationCommission', itemAffecta, 'AffectationCommission', 1150, 700, 2);
    },
    visualiserAffectationOD(itemAffecta) {
        urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationOD.html";
        navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationOD', itemAffecta, 'AffectationOD', 800, 300, 2);
    },
    controleSaisie() {
        switch (this.modeSelection) {
            case "fact":
                if (!this.FACT_NUME && this.ENCA_TYPE != 'OD') {
                    generateWithModal("Saisir un # de facture", "error");
                    return false;
                } else {
                    if (this.ENCA_TYPE != 'OD')
                        // SST 26/03/2018
                        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/272
                    { this.set('FACT_NUME', this.FACT_NUME.trim()); }
                }
                break;
        }

        return true
    },
    beforeSave() {

        if (this.controleSaisie() == false) {
            return;
        }

        let soldeMvtFond;
        soldeMvtFond = toDecimalValue(viewModelMvtFond.get("MVTF_SOLD"));

        this.set("MVTF_SOLD", soldeMvtFond);
        this.set("MVTF_MONT", soldeMvtFond);
        //this.set("MVTF_SOLD", soldeMvtFond);

        if (NeoValidate("div#AffectationMultipleDetail")) {
            if (this.callFromSelectorFacture == false && (this.get('modeSelection') == 'fact') && this.get('ENCA_TYPE') != "OD") {
                viewModelContext.getInfofacture(this, this.FACT_NUME, "AffectationMultipleDetail");
            }
            else {
                this.set('callFromSelectorFacture', false);
                this.loadDestinationPopup();
            }
        }
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewAffectation == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectAffectationMultiple(); // codée dns Clause.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridAffectation");
            // Cacher la zoe détails
            $("div#AffectationMultipleDetail").fadeOut();
        }
    },
    getJSON: function () {
        // SST  : Ne pas oublier tous les champs calculés de mettre à jour le vrai champs
        // ....

        let item = this.toJSON(); //easy way to get a clean copy
        item = toJsonDates(item); // Voir implémentation dans common.js    
        item.MVTF_MONT = formatDecimal(item.MVTF_MONT);
        item.ECHE_TALE_MONT = formatDecimal(item.ECHE_TALE_MONT);
        item.brutPaye = formatDecimal(item.brutPaye);
        item.soldeBrut = formatDecimal(item.soldeBrut);
        item.ECHE_COMM_CUMU = formatDecimal(item.ECHE_COMM_CUMU)
        item.ECHE_COMM_SOLD = formatDecimal(item.ECHE_COMM_SOLD)
        item.ECHE_COMM_MONT = formatDecimal(item.ECHE_COMM_MONT)
        item.ECHE_COMM_TAUX_TVA = formatDecimal(item.ECHE_COMM_TAUX_TVA)
        item.ECHE_TALE_CUMU = formatDecimal(item.ECHE_TALE_CUMU)
        item.ECHE_TALE_SOLD = formatDecimal(item.ECHE_TALE_SOLD)
        item.ENCA_NET = formatDecimal(item.ENCA_NET)
        item.MVTF_SOLD = formatDecimal(item.MVTF_SOLD);
        item.Mont = formatDecimal(item.Mont)
        /**************************/
        item.ENCA_TVA = formatDecimal(item.ENCA_TVA);
        item.ENCA_HT = formatDecimal(item.ENCA_HT);
        item.ENCA_TTC = formatDecimal(item.ENCA_TTC);
        item.soldeTTCPourODCalcule = formatDecimal(item.soldeTTCPourODCalcule)
        item.restDuTVACalcule = formatDecimal(item.restDuTVACalcule)
        item.restDuHTCalcule = formatDecimal(item.restDuHTCalcule)
        item.soldeHT = formatDecimal(item.soldeHT)
        item.HTPaye = formatDecimal(item.HTPaye)
        item.ENCA_BRUT = formatDecimal(item.ENCA_BRUT)

        item.ENCA_AJT_MONT = formatDecimal(item.ENCA_AJT_MONT);

        item.ENCA_BRU1_MONT = formatDecimal(item.ENCA_BRU1_MONT);
        item.ENCA_BRU2_MONT = formatDecimal(item.ENCA_BRU2_MONT);
        item.ENCA_BRU3_MONT = formatDecimal(item.ENCA_BRU3_MONT);

        item.ENCA_IMP1_MONT = formatDecimal(item.ENCA_IMP1_MONT);
        item.ENCA_IMP2_MONT = formatDecimal(item.ENCA_IMP2_MONT);



        item.ENCA_RET1_MONT = formatDecimal(item.ENCA_RET1_MONT);
        item.ENCA_RET2_MONT = formatDecimal(item.ENCA_RET2_MONT);
        item.ENCA_RET3_MONT = formatDecimal(item.ENCA_RET3_MONT);
        item.ENCA_RET4_MONT = formatDecimal(item.ENCA_RET4_MONT);
        item.ENCA_RET5_MONT = formatDecimal(item.ENCA_RET5_MONT);



        item.ENCA_DIV1_MONT = formatDecimal(item.ENCA_DIV1_MONT);
        item.ENCA_DIV2_MONT = formatDecimal(item.ENCA_DIV2_MONT);
        item.ENCA_DIV3_MONT = formatDecimal(item.ENCA_DIV3_MONT);
        item.ENCA_DIV4_MONT = formatDecimal(item.ENCA_DIV4_MONT);
        item.ENCA_DIV5_MONT = formatDecimal(item.ENCA_DIV5_MONT);
        item.ENCA_DIV6_MONT = formatDecimal(item.ENCA_DIV6_MONT);
        item.ENCA_DIV7_MONT = formatDecimal(item.ENCA_DIV7_MONT);
        item.SumRETMontant = formatDecimal(item.SumRETMontant);
        return item; //return the copy to be serialized
    }
});