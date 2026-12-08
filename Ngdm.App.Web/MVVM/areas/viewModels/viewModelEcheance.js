/// <reference path="D:\Google Drive\Projets\NGDM\Ngdm.App\Ngdm.App\Ngdm.App.Web\Scripts/Areas/Compta/FactureTalent.js" />
var viewModelEcheance = null;
var viewModelEcheanceClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isEditable: false,
    Monnaie: 'Euro',

    isBtnFactureTalentVisible: false,
    isBtnFactureCommVisible: false,

    //2.	Action « Affaire » et « Oeuvre » : Ne pas avoir ce bouton, expliquer à
    // NBA -> trops d’aller –retopur entre les écrans
    //isBtnAffaireVisible: false,
    //isBtnOeuvreVisible: false,

    isBtnSaveVisible: false,
    isBtnCancelVisible: false,

    isBtnCopyVisible: false,

    //isBtnCloseVisible: false,
    isLibelleEnabled: false,
    isTypeEcheanceEnabled: false,

    //recupTvaDefault sera true qu'apres le click sur le bouton de selection de Tiers Payeur
    //et revien vers false Apres le changement du contenu de ECHE_TIER_PAYR
    recupTvaDefault: false,
    isTalentCodeTVAEnabled: true,
    isCommissionCodeTVAEnabled: true,
    isMontantBrutEnabled: true,
    isMontantHtEnabled: true,

    //changement de l'onglet actif
    onSelectTabStrip: function (e) {
        let text = $(e.item).children(".k-link").text();
        console.log(text);
    },
    isEcheanceTalentNONFacturee() {
        /*
        Il n’est pas possible de modifier une échéance facturée. Il est possible 
        de modifier toute échéance qui n’a pas fait l’objet d’une facture. 
        Par échéance, on entend sous-partie de l’échéance (talent ou commission); on peut modifier
        indépendamment l’échéance commission ou l’échéance talent à partir du moment où 
        la sous-partie de l’échéance n’est pas facturée. Lorsqu’une échéance a fait l’objet 
        d’une facture puis d’un avoir, il est possible de modifier les éléments de cette échéance.
        Lorsque une affaire fait l’objet d’une mutation, les agents des échéances ouvertes ne sont 
        pas modifiés. Par contre, en modification d’une échéance, le système vérifie que les agents 
        présents sur l’échéance sont les mêmes que ceux présents sur l’affaire. 
        Dans le cas contraire, le système propose une synchronisation des données que l’utilisateur 
        est libre de refuser. Cette proposition sera faite chaque fois que l’utilisateur viendra 
        modifier l’échéance, dès lors qu’il y a une différence entre les agents de l’affaire et 
        de l’échéance.
        */
        // Il n’est pas possible de modifier une échéance facturée
        //MCA 19/06/2018
        // on a besoin du get ECHE_FACO_STAT 
        //car lorsqu'on clique su fermer depuis facture talent
        // on doit refresh le VM Echeance
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/501
        return (this.get("ECHE_FARE_STAT") == 'AVO' || this.get("ECHE_FARE_STAT") == 'AAE' || this.ECHE_FARE_NUME == null) && this.modeOuverture == 'MODIFICATION';
    },
    isEcheanceCommissionNONFacturee() {
        /*
        Il n’est pas possible de modifier une échéance facturée. Il est possible 
        de modifier toute échéance qui n’a pas fait l’objet d’une facture. 
        Par échéance, on entend sous-partie de l’échéance (talent ou commission); on peut modifier
        indépendamment l’échéance commission ou l’échéance talent à partir du moment où 
        la sous-partie de l’échéance n’est pas facturée. Lorsqu’une échéance a fait l’objet 
        d’une facture puis d’un avoir, il est possible de modifier les éléments de cette échéance.
        Lorsque une affaire fait l’objet d’une mutation, les agents des échéances ouvertes ne sont 
        pas modifiés. Par contre, en modification d’une échéance, le système vérifie que les agents 
        présents sur l’échéance sont les mêmes que ceux présents sur l’affaire. 
        Dans le cas contraire, le système propose une synchronisation des données que l’utilisateur 
        est libre de refuser. Cette proposition sera faite chaque fois que l’utilisateur viendra 
        modifier l’échéance, dès lors qu’il y a une différence entre les agents de l’affaire et 
        de l’échéance.
        */
        // Il n’est pas possible de modifier une échéance facturée
        //MCA 19/06/2018
        // on a besoin du get ECHE_FACO_STAT car lorsqu'on clique su fermer depuis facture comm
        //on doit refresh le VM Echeance
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/501
        return (this.get("ECHE_FACO_STAT") == 'AVO' || this.get("ECHE_FACO_NUME") == null || this.get("ECHE_FACO_NUME") == "") && this.modeOuverture == 'MODIFICATION';
    },
    paramEcran() {
        //mode d'ouverture de l'ecran , 
        // initialement on se base sur la methode echeanceViewModeOuverture() pour recuperer le mode d'ouverture 
        // mais apres l'instruction this.set('isEditable', false); cette methode retourne un resultat erroné
        // donc on utilise toujours la prop modeOuverture
        this.set('modeOuverture', this.echeanceViewModeOuverture());
        // permet d'initialiser les prop du viewModelEcheance 
        // avec les valeurs par défaut
        //initialisation de la prop ECHE_DATE_INIT utilisé lors de la validation des données par le serveur
        this.set('ECHE_DATE_INIT', this.ECHE_DATE);
        this.set('isLibelleEnabled', this.isEditable);
        this.set('isTypeEcheanceEnabled', this.isEditable);
        //un traitement initial groupé d'activation et de desactivation de cetrains controles 
        //selon le mode d'ouverture de l'ecran 
        switch (this.modeOuverture) {
            case 'CONSULTATION':
                this.set('isMontantHtEnabled', false);
                this.set('isCommissionCodeTVAEnabled', false);
                this.set('isMontantBrutEnabled', false);
                this.set('isTalentCodeTVAEnabled', false);
                break;
            case 'MODIFICATION':
                // dertermination des zones modifiables
                let modificationEcheanceCommission = !this.ECHE_FACO_STAT || this.ECHE_FACO_STAT == 'AVO';
                let modificationEcheanceTalent = !this.ECHE_FARE_STAT || this.ECHE_FARE_STAT == 'AVO' || this.ECHE_FARE_STAT == 'AAE';
                let modificationEcheanceTotalite = modificationEcheanceCommission && modificationEcheanceTalent;
                let hasDroitMoidfTypeEche = hasDroit(CST_Droits.STI_DROIT_MODIFICATION_LIB_TYP_ECHE);
                if (modificationEcheanceTotalite == false) {
                    /*
                        Il n’est pas possible de modifier une échéance facturée. Il est possible 
                        de modifier toute échéance qui n’a pas fait l’objet d’une facture. 
                        Par échéance, on entend sous-partie de l’échéance (talent ou commission); on peut modifier
                        indépendamment l’échéance commission ou l’échéance talent à partir du moment où 
                        la sous-partie de l’échéance n’est pas facturée. Lorsqu’une échéance a fait l’objet 
                        d’une facture puis d’un avoir, il est possible de modifier les éléments de cette échéance.
                        Lorsque une affaire fait l’objet d’une mutation, les agents des échéances ouvertes ne sont 
                        pas modifiés. Par contre, en modification d’une échéance, le système vérifie que les agents 
                        présents sur l’échéance sont les mêmes que ceux présents sur l’affaire. 
                        Dans le cas contraire, le système propose une synchronisation des données que l’utilisateur 
                        est libre de refuser. Cette proposition sera faite chaque fois que l’utilisateur viendra 
                        modifier l’échéance, dès lors qu’il y a une différence entre les agents de l’affaire et 
                        de l’échéance.
                    */
                    // Il n’est pas possible de modifier une échéance facturée
                    this.set('isEditable', false);
                    this.set('isMontantBrutEnabled', this.isEcheanceTalentNONFacturee());
                    this.set('isMontantHtEnabled', this.isEcheanceCommissionNONFacturee());
                    this.set('isCommissionCodeTVAEnabled', this.isEditable);

                    //Gestion des Droits
                    if (hasDroitMoidfTypeEche == false) {
                        // a voir avec SST a comptleter
                        this.set('isLibelleEnabled', false);
                        this.set('isTypeEcheanceEnabled', false);
                    } else {
                        this.set('isLibelleEnabled', true);
                        this.set('isTypeEcheanceEnabled', true);
                    }
                    if (modificationEcheanceTalent == true) {
                        this.set('isMontantBrutEnabled', this.isEcheanceTalentNONFacturee());
                    }
                    if (modificationEcheanceCommission == true) {
                        this.set('isMontantHtEnabled', this.isEcheanceCommissionNONFacturee());
                        this.set('isCommissionCodeTVAEnabled', this.isEditable);
                    }
                }
                this.set('isTalentCodeTVAEnabled', this.isEditable && hasDroit(CST_Droits.STI_DROIT_MODIF_TVA_TALENT));
                // verification des agents de l'affaire et des echeances
                this.synchronisationAgent();
                //'NBA fiche 1708 afficher un warning si l'échéance est affecter a un agent supprimer
                this.verifierAgentSupprime();
                break;

            case 'CREATION':
                this.set('isTalentCodeTVAEnabled', this.isEditable && hasDroit(CST_Droits.STI_DROIT_MODIF_TVA_TALENT));
                break;
        }
    },
    verifierAgentSupprime() {
        let self = this;
        $.get(
                         url = urlWebApiAgentBaseUrl + "/GetAgent",
                         data = {
                             id: self.ECHE_AGIN_COD1
                         },
                         success = function (data) {
                             //console.log('data', data);
                             if (data != null && data.AGEN_SUPP == 'O') {
                                 let message = "L'agent de l'échéance est supprimé.";
                                 message += "<br>Veuillez modifier l'agent de l'affaire.";
                                 showDialogOk(message);
                             }
                         });
    },
    synchronisationAgent() {

        setElemProgress("ECHE_AGIN_COD1", true);
        //recuperation des agents de l'affaire qui se trouvent sur frmEchance
        let self = this;
        $.get(
                         url = urlWebApiAffaireBaseUrl + "/GetAffaire",
                         data = {
                             id: self.AFFA_ID
                         },
                         success = function (data) {
                             //console.log('data', data);
                             setElemProgress("ECHE_AGIN_COD1", false);
                             self.getAffaire_success(data);
                         });
    },
    getAffaire_success(affaireItem) {
        //comparaison des agents de l'affaire et de l'echeance
        affaireAgents = [
            affaireItem.AFFA_AGIN_COUR_COD1,
            affaireItem.AFFA_AGIN_COUR_COD2,
            affaireItem.AFFA_AGIN_COUR_COD3,
            affaireItem.AFFA_AGEX_COUR_CODE
        ];
        // recuperation des agents de l'échéance
        echeanceAgents = [
            this.ECHE_AGIN_COD1,
            this.ECHE_AGIN_COD2,
            this.ECHE_AGIN_COD3,
            this.ECHE_AGEX_CODE];
        //comparaison
        let areDifferent = JSON.stringify(affaireAgents) != JSON.stringify(echeanceAgents);
        if (areDifferent == true) {
            //il y une différence
            let message = "Les agents de l'échéance sont différents de ceux de l'affaire.";
            message += "<br>Voulez-vous mettre à jour les agents de l'échéance ?<br>";
            message += "<br>Echéance : " + echeanceAgents.toString();
            message += "<br>Affaire : " + affaireAgents.toString();
            showDialogYesNo(message, synchronisationAgent_CallBack, affaireAgents);
        }
    },
    synchronisationAgent_CallBack_Yes(listAgents) {
        //recupereration des agents de l'affaire 
        this.set('ECHE_AGIN_COD1', listAgents[0]);
        this.set('ECHE_AGIN_COD2', listAgents[1]);
        this.set('ECHE_AGIN_COD3', listAgents[2]);
        this.set('ECHE_AGEX_CODE', listAgents[3]);
    },
    isBtnFactureEnabled() {
        if (this.IsNewEcheance)
            return false;
        else if (this.get("ECHE_DATE_STAT_CERT") == false)
            return false;
        else
            return true;
    },
    paramActions() {
        //selon le mode d'ouverture de l'ecran 
        switch (this.modeOuverture) {
            case 'CONSULTATION':

                this.set("isBtnFactureTalentVisible", true);
                this.set("isBtnFactureCommVisible", true);

                //2.	Action « Affaire » et « Oeuvre » : Ne pas avoir ce bouton, expliquer à
                // NBA -> trops d’aller –retopur entre les écrans
                //this.set("isBtnAffaireVisible", this.callingArea != "Affaire");
                //this.set("isBtnOeuvreVisible", this.callingArea != "Affaire");

                this.set("isBtnCopyVisible", false);

                this.set("isBtnCancelVisible", false);
                this.set("isBtnSaveVisible", false);

                //this.set("isBtnCloseVisible", true);

                break;

            case 'MODIFICATION':
                this.set("isBtnFactureTalentVisible", true);
                this.set("isBtnFactureCommVisible", true);

                //2.	Action « Affaire » et « Oeuvre » : Ne pas avoir ce bouton, expliquer à
                // NBA -> trops d’aller –retopur entre les écrans
                //this.set("isBtnAffaireVisible", this.callingArea != "Affaire");
                //this.set("isBtnOeuvreVisible", this.callingArea != "Affaire");

                this.set("isBtnCopyVisible", true);

                this.set("isBtnCancelVisible", true);
                this.set("isBtnSaveVisible", true);

                //this.set("isBtnCloseVisible", false);


                break;

            case 'CREATION':
                this.set("isBtnFactureTalentVisible", false);
                this.set("isBtnFactureCommVisible", false);

                //2.	Action « Affaire » et « Oeuvre » : Ne pas avoir ce bouton, expliquer à
                // NBA -> trops d’aller –retopur entre les écrans
                //this.set("isBtnAffaireVisible", this.callingArea != "Affaire");
                //this.set("isBtnOeuvreVisible", this.callingArea != "Affaire");

                this.set("isBtnCopyVisible", false);

                this.set("isBtnCancelVisible", true);
                this.set("isBtnSaveVisible", true);

                this.set("isBtnCloseEnabled", true);

                break;
        }
    },
    isNotEditable() {
        return !this.get('isEditable');
    },
    isTabstrip_Commission_Talent_Visible() {
        //A implementer
        let mode = this.modeOuverture;
        switch (mode) {
            case 'CONSULTATION':
                return true;
            case 'MODIFICATION':
                //A voir avec SST & NBA 
                //If IsNumeric(Me.Id) Then  --> frmEcheance.ParamEcran
                //return false;
                //Qu'est ce que cet Me.Id ?
                //mais pour le momnent en retourne false puisque  If IsNumeric(Me.Id) tj est vrai
                return false;
            case 'CREATION':
                return false;
        }
        return this.isNotEditable();
    },
    isMontantHtNotEnabled() {
        return !this.get('isMontantHtEnabled');
    },
    echeanceViewModeOuverture() {
        switch (this.IsNewEcheance) {
            case true:
                return "CREATION";
            case false:
                switch (this.isEditable) {
                    case true:
                        return "MODIFICATION";
                    case false:
                        return "CONSULTATION";
                }
        }
    },
    oeuvreTitre: null,
    montantTotalEcheanceCertain: true,
    //les DATA_SOURCES
    relanceDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiEcheanceBaseUrl + "/ListRelance",
                dataType: "json"
            }
        }
    }),
    typeEcheanceDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeEcheance",
                dataType: "json"
            }
        }
    }),
    talentCodeTVADataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiTalentBaseUrl + "/ListeTVATalent",
                data: { colonneTri: 'TTVA_CODE' },
                dataType: "json"
            }
        }
    }),
    commissionCodeTVADataSource() {
        let self = this;
        if (!self.LOCA_FISC_CODE) return new kendo.data.DataSource({});
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiServiceBaseUrl + "/GetListTVAByLocalisationFiscale",
                    data: { localisationFiscale: self.LOCA_FISC_CODE },
                    dataType: "json"
                }
            }
        });

    },
    comptableDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiContractantBaseUrl + "/ListContractantComptable",
                dataType: "json"
            }
        }
    }),
    typeRemunerationDataSource() {
        let self = this;
        let ds = new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeRemuneration",
                    data: { metier: self.METI_CODE },
                    dataType: "json"
                }
            }
        });
        return ds;
    }
    , modeCommissionnementDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListModeCommissionnement",
                dataType: "json"
            }
        }
    }),
    agentInterneDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiAgentBaseUrl + "/ListeAgentByType",
                data: { typeAgent: 'I' },
                dataType: "json"
            }
        }
    }),
    agentExterneDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiAgentBaseUrl + "/ListeAgentByType",
                data: { typeAgent: 'E' },
                dataType: "json"
            }
        }
    }),
    isActionSaveCancelEnabled() {
        if (this.modeOuverture == 'CONSULTATION')
            return false;

        return true;
    },
    isRelanceEnabled() {
        /*
    //REGION CODE VB6 
    If cboRelanceTal.Text = STI_DOUTEUX_LIB Then
        If Operateur.Type <> "HPR" Then
            cboRelanceTal.Enabled = False
        Else
            cboRelanceTal.Enabled = True
        End If
    End If
    */
        //le combo RelanceCommission est desactivé en mode consultation
        let mode = this.modeOuverture;
        if (mode == 'CONSULTATION')
            return false;

        if (this.get('ECHE_TALE_RELA') == "D") {
            if (currentUserProfile.OperateurType == "HPR") {
                return false;
            }
            else {
                return true;
            }
        }
    },
    echeanceViewTitle () {
        let mode = this.echeanceViewModeOuverture();
        let title = "";
        switch (mode) {
            case "CONSULTATION":
                //mode consultation normal ou doublons
                title += kendo.format(" Visualisation d'une échéance de l'affaire {0}, {1}, {2}", this.get('AFFA_ID'), this.get('TALENT_FULL_NAME'), this.get('CONTRACTANT_NOM'));
                break;
            case "MODIFICATION":
                //mode modification d'une echeance
                title += kendo.format(" Modification d'une échéance de l'affaire {0}, {1}, {2}", this.get('AFFA_ID'), this.get('TALENT_FULL_NAME'), this.get('CONTRACTANT_NOM'));
                break;
            case "CREATION":
                //mode ajout d'une echeance
                title += kendo.format(" Ajout d'une échéance à l'affaire {0}, {1}, {2}", this.get('AFFA_ID'), this.get('TALENT_FULL_NAME'), this.get('CONTRACTANT_NOM'));
                break;
        }
        if (this.get('OEUV_ID') && this.get('OEUV_ID') > 0) {
            //IdOeuvre <> ""
            title += kendo.format(" {0}, Oeuvre : {1}", this.get('AFFA_LIBE'), this.get('OEUV_ID'));
        }
        else {
            //IdOeuvre == ""
            title += kendo.format(" {0}", this.get('AFFA_LIBE'));
        }
        return title;
    },
    displayEncaissementTalent: function () {
        navigationContext.loadUrlPopup(urlEcheanceEncaTalent, { listMode: "ListEncaTalEcheance" },
                    "Liste des encaissements talent d'une échéance", 800, 380);
    },
    displayEncaissementCommission: function () {
        navigationContext.loadUrlPopup(urlEcheanceEncaComm, { listMode: "ListEncaCommEcheance" },
                    "Liste des encaissements commission d'une échéance", 800, 380);

    },
    calculCommision() {
        let montantCommission = 0;
        switch (this.ECHE_MODE_COMM) {
            case "P": // Mode commission Plus
                if (this.ECHE_SPLIT_TAUX == null) {
                    //Manque taux Comm
                    generateWithModal("Taux de commissionnement (Zone obligatoire)", 'error');
                    return;
                }
                montantCommission = toDecimalValue(this.ECHE_SPLIT_TAUX) * toDecimalValue(this.ECHE_TALE_MONT) / 100;
                this.set("ECHE_COMM_MONT", montantCommission);
                // dernière ligne importante pour provoquer recalcul tva based amounts
                this.MontantHtChanged();
                break;
            case "I": // Mode commission Incluse
                if (this.ECHE_SPLIT_TAUX == null) {
                    //Manque taux Comm
                    generateWithModal("Taux de commissionnement (Zone obligatoire)", 'error');
                    return;
                }
                montantCommission = toDecimalValue(this.ECHE_SPLIT_TAUX) * toDecimalValue(this.ECHE_TALE_MONT)
                    / (100 - toDecimalValue(this.ECHE_SPLIT_TAUX));
                this.set("ECHE_COMM_MONT", montantCommission);
                // dernière ligne importante pour provoquer recalcul tva based amounts
                this.MontantHtChanged();
                break;
        }


    },
    selectAyantDroit: function () {
        /*
    viewModel, urlList, ajaxParam, popupTitle,
    popupWidth, popupHeight, selectionDisabled,
    showSelectionText, dataItemSelector_Bindings           
    */
        MvvmListSelector_Picker(
          this
        , urlTalentAyDroit
        , "MvvmSelector_AyDroitEcheance"
        , kendo.format("Liste des ayants droits du talent \"{0}\": Sélection", this.TALENT_FULL_NAME)
        , "850px"
        , "350px"
        , false
        , true
        , {
            DataMember: "ECHE_TIER_PAYE",
            DataText: "AYANT_FULL_NAME",
            DataSelectionMember: "Ayant_droit.AYAN_ID",
            DataSelectionText: "Ayant_droit.AYANT_FULL_NAME"
        });
    },
    selectTiersPayeur: function () {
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
                DataMember: "ECHE_TIER_PAYR",
                DataText: "PAYEUR_NOM",
                DataSelectionMember: "CONT_ID",
                DataSelectionText: "CONT_FULL_NAME"
            });
        this.set('recupTvaDefault', true);
    },
    typeRemunerationChanged: function () {
        this.getTypeRemunerationInfo();
    },
    montantBrutChanged: function () {
        this.set('ECHE_MONT', toDecimalValue(toDecimalValue(this.ECHE_TALE_MONT) + toDecimalValue(this.ECHE_COMM_MONT)));
        this.set('ECHE_TALE_SOLD', toDecimalValue(toDecimalValue(this.ECHE_TALE_MONT) - toDecimalValue(this.ECHE_TALE_CUMU)));

    },
    // SST, MCA, SDA et AFA 17/08/17
    // dataItemSelected est passé âr le MVVMSelector
    // sera utilisé si jaais on veut mettre à jour
    // des champs supplémentaires sur l'échéance
    tiersPayeurChanged: function (dataItemSelected) {
        if (!this.ECHE_TIER_PAYR) {
            this.getTvaContractant(this.CONT_ID);
        }
        else {
            this.getTvaContractant(this.ECHE_TIER_PAYR);
        }
        this.set('recupTvaDefault', false);
    },
    talentCodeTVAChanged: function () {
        // a voir avec SST c'est quoi If Area = 2  ?
        let self = this;
        $.get(
                        url = urlWebApiTalentBaseUrl + "/GetTauxTvaTalent",
                        data = {
                            codeTVA: self.TTVA_CODE,
                        },
                        success = function (data) {
                            self.set('ECHE_TALE_TAUX_TVA', data);
                        });
        /*
        //REGION COE VB6
        On Error GoTo cboCodeTvaTalent_Click_Err
        
    MessageStatus ""
    
    If Area = 2 Then
        
       Dim cEcheance As New STIEcheance
        txtTauxTVATalent = cEcheance.RecupTauxTvaTalent(cboCodeTVATalent.BoundText)
    End If
    
    cboCodeTvaTalent_Click_Fin:
    On Error GoTo 0
    Err.Clear
    Exit Sub
    
    cboCodeTvaTalent_Click_Err:
    MsgBox "Erreur cboCodeTvaTalent_Click (" & Err.Number & ")" & vbCr & Err.Description, vbExclamation + vbOKOnly, App.ProductName
    Resume cboCodeTvaTalent_Click_Fin
    Resume
        */
    },
    commissionCodeTVAChanged: function () {
        //Si changement code TVA Recalcule des Montants
        //Desactivation des bouton 
        //Fact. Talent
        //Fact. Commission
        //RecupTauxTva Commission
        let self = this;
        let idTVA = this.TVA_CODE;
        setElemProgress("ECHE_COMM_TAUX_TVA", true);
        setElemProgress("ECHE_COMM_MONT_TVA", true);
        setElemProgress("ECHE_COMM_TTC", true);
        $.get(
                        url = urlWebApiServiceBaseUrl + "/GetTVA",
                        data = {
                            idTVA: idTVA,
                        },
                        success = function (data) {
                            //console.log('data', data);
                            setElemProgress("ECHE_COMM_TAUX_TVA", false);
                            setElemProgress("ECHE_COMM_MONT_TVA", false);
                            setElemProgress("ECHE_COMM_TTC", false);
                            self.set('ECHE_COMM_TAUX_TVA', toDecimalValue(data.TVA_TAUX));
                            self.set('ECHE_COMM_MONT_TVA', toDecimalValue(toDecimalValue(self.ECHE_COMM_MONT) * toDecimalValue(self.ECHE_COMM_TAUX_TVA) / 100));
                            self.set('ECHE_COMM_TTC', toDecimalValue(toDecimalValue(self.ECHE_COMM_MONT) + toDecimalValue(self.ECHE_COMM_MONT_TVA)));
                        });

    },
    MontantHtChanged: function () {

        /*
        //REGION CODE VB6 
        txtMontTotal = ConvertEnMontant(txtMontRemu) + ConvertEnMontant(txtMontComm)
        txtSoldComm = ConvertEnMontant(txtMontComm) - ConvertEnMontant(txtcumulComm)
        Call cboCodeTVA_Click(2)
        */
        this.set('ECHE_MONT', toDecimalValue(toDecimalValue(this.ECHE_TALE_MONT) + toDecimalValue(this.ECHE_COMM_MONT)));
        this.set('ECHE_COMM_SOLD', toDecimalValue(toDecimalValue(this.ECHE_COMM_MONT) - toDecimalValue(this.ECHE_COMM_CUMU)));
        this.commissionCodeTVAChanged();
    },
    tiersPayeChanged: function () {
        this.getTypeRemunerationInfo();
    },
    localisationFiscaleChanged: function () {
        /*
        //REGION CODE VB6
        ChargeCbo cboCodeTVA, cService.ServTVAPourLocalisationFiscale(CodeSociete, txtLocaFisc), "TVA_CODE", "TVA_CODE"
        */
        setElemProgress("TVA_CODE", true);
        let self = this;
        $.get(
                         url = urlWebApiServiceBaseUrl + "/GetListTVAByLocalisationFiscale",
                         data = {
                             localisationFiscale: self.LOCA_FISC_CODE
                         },
                         success = function (data) {
                             //console.log('data', data);
                             let item = data[0];
                             setElemProgress("TVA_CODE", false);
                             self.set('TVA_CODE', item.TVA_CODE);
                         });
    },
    AfficheTextBox: function (Valeur) {
        /*
        //REGION VB6
        ' si on a Null, on renvoit vide
    If IsNull(Valeur) Then
        txt = ""
    ElseIf TypeRetour = stiSeuil Then
        txt = Replace(Valeur, "-1", "+")
    ElseIf TypeRetour = stiDouble2Dec Then
        txt = Format(Valeur, "0.00")
    ElseIf TypeRetour = stiDouble3Dec Then
        txt = Format(Valeur, "0.000")
    ElseIf TypeRetour = stiDouble5Dec Then
        txt = Format(Valeur, "0.00000")
    ' si on une date, on la formate sans "/"
    ElseIf IsDate(Valeur) And Len(CStr(Valeur)) >= 8 And InStr(1, Valeur, "/") = 3 And InStr(4, Valeur, "/") = 6 Then
        txt = Format(Valeur, "ddmmyyyy")
    Else
    ' sinon on renvoit la valeur
        txt = Valeur
    End If
        */
    },
    relanceTalentSelected: function (e) {
        /*
        //Si changement de Relance Talent
            //Desactivation des boutons
            //Fact. Talent
            //Fact. Commission
            //Copier
            
         If tEcheance.EcheTaleRelance <> CodeRelance Then
            cmdFactComm.Enabled = False
            cmdFactRemu.Enabled = False
            cmdCopier.Enabled = False
        End If
        */

        // Ancienne valeur
        // SST 23/07/17 gestion vb6 trops compliquée
        // tant qu'on est en saisie, pas possible de facturer et copier
        //let relanceTalentOldValue = this.ECHE_TALE_RELA;
        //// Nouvelle valeur
        //let relanceTalentNewValue = e.dataItem.ItemCode;
        //if (relanceTalentOldValue != relanceTalentNewValue) {
        //    this.desactiverBtnCopyEtFactrer();
        //}

        if (e.dataItem.ItemCode == 'A') {
            // //http://nbconseil-helpdesk.com/cockpit/tickets/edit/468 (ajout du get(""))
            if (this.ECHE_FARE_STAT && this.get("ECHE_FARE_STAT") != 'AVO' && this.get("ECHE_FARE_STAT") != 'AAE') {
                generateWithModal("Impossible d'abandonner une échéance talent qui fait l'objet d'une facture.", 'error');
                //CANCEL CHANGE 
                e.preventDefault();
            }
            else {
                this.set('ECHE_TALE_MONT', 0);
                this.set('isMontantBrutEnabled', false);
                //ECHE_TALE_MONT-- > txtMontRemu
                //ECHE_COMM_MONT-- > txtMontComm
                //ECHE_TALE_CUMU --> txtCumulRemu
                //ECHE_MONT-- > txtMontTotal
                //ECHE_TALE_SOLD --> txtSoldRemu
                //txtMontTotal = ConvertEnMontant(txtMontRemu) + ConvertEnMontant(txtMontComm)
                //txtSoldRemu = ConvertEnMontant(txtMontRemu) - ConvertEnMontant(txtCumulRemu)
                let txtMontTotal = toDecimalValue(this.ECHE_TALE_MONT) + toDecimalValue(this.ECHE_COMM_MONT);
                let txtSoldRemu = toDecimalValue(this.ECHE_TALE_MONT) - toDecimalValue(this.ECHE_TALE_CUMU);
                this.set("ECHE_MONT", txtMontTotal);
                this.set("ECHE_TALE_SOLD", txtSoldRemu);
            }
        }
        else {
            this.set('isMontantBrutEnabled', this.isEcheanceTalentNONFacturee());
        }

        /*
        //REGION CODE VB6
    If tEcheance.EcheTaleRelance <> CodeRelance Then
        cmdFactComm.Enabled = False
        cmdFactRemu.Enabled = False
        cmdCopier.Enabled = False
        MessageStatus ""
    End If
    
    If cboRelanceTal.Text = STI_ABANDON_LIB Then
        If tEcheance.FactRemuStatut <> "" And tEcheance.FactRemuStatut <> "AVO" And tEcheance.FactRemuStatut <> "AAE" Then
            Call MsgBox("Impossible d'abandonner une échéance talent qui fait l'objet d'une facture.", vbCritical)
            txtMontRemu.Text = tEcheance.EcheMontRemu
            Select Case tEcheance.EcheTaleRelance
                Case STI_RELANCABLE
                    cboRelanceTal.Text = STI_RELANCABLE_LIB
                Case STI_NON_RELANCABLE
                    cboRelanceTal.Text = STI_NON_RELANCABLE_LIB
                Case STI_DOUTEUX
                    cboRelanceTal.Text = STI_DOUTEUX_LIB
                Case STI_ABANDON
                    cboRelanceTal.Text = STI_ABANDON_LIB
                Case STI_LITIGE
                    cboRelanceTal.Text = STI_LITIGE_LIB
            End Select
        
            
        Else
            txtMontRemu.Text = "0"
            txtMontRemu.Locked = True
            txtMontRemu.BackColor = STI_COULEUR_SOMMET_BOUTON
            txtMontRemu.TabStop = False
            Call txtMontRemu_KeyUp(0, 0)
        End If
    Else
        txtMontRemu.Locked = False
        txtMontRemu.BackColor = -2147483643
        txtMontRemu.TabStop = True
    End If
        */
    },
    //http://nbconseil-helpdesk.com/cockpit/tickets/edit/450
    databind() {
        //
        if (this.ECHE_COMM_RELA == 'A') {
            this.set('isMontantHtEnabled', false);
        }
        if (this.ECHE_TALE_RELA == 'A') {
            this.set('isMontantBrutEnabled', false);
        }

    },
    relanceCommissionSelected(e) {
        /*
        //Si changement de Relance Commission
            //Desactivation des boutons
            //Fact. Talent
            //Fact. Commission
            //Copier

         If tEcheance.EcheCommRela <> CodeRelance Then
            cmdFactComm.Enabled = False
            cmdFactRemu.Enabled = False
            cmdCopier.Enabled = False
        End If
        */
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/450
        if (e.dataItem.ItemCode == 'A') {
            //http://nbconseil-helpdesk.com/cockpit/tickets/edit/468 (ajout du get(""))
            if (this.ECHE_FACO_STAT && this.get("ECHE_FACO_STAT") != 'AVO') {
                generateWithModal("Impossible d'abandonner une échéance commission qui fait l'objet d'une facture", 'error');
                //CANCEL CHANGE 
                e.preventDefault();
            }
            else {
                this.set('ECHE_COMM_MONT', 0);
                this.set('isMontantHtEnabled', false);
                //ECHE_TALE_MONT-- > txtMontRemu
                //ECHE_COMM_MONT-- > txtMontComm
                //ECHE_TALE_CUMU --> txtCumulRemu
                //ECHE_MONT-- > txtMontTotal
                //ECHE_TALE_SOLD --> txtSoldRemu
                //txtMontTotal = ConvertEnMontant(txtMontRemu) + ConvertEnMontant(txtMontComm)
                //txtSoldComm = ConvertEnMontant(txtMontComm) - ConvertEnMontant(txtcumulComm)
                //Call cboCodeTVA_Click(2)
                this.MontantHtChanged()

            }
        }
        else {
            this.set('isMontantHtEnabled', this.isEcheanceCommissionNONFacturee());
            this.set('isRelanceCommissionEnabled', this.isEditable);
        }
    },
    getTypeRemunerationInfo: function () {

        if (!this.TYPE_REMU_CODE) {
            return;
        }

        setElemProgress("TTVA_CODE", true);
        setElemProgress("TVA_CODE", true);
        setElemProgress("ECHE_TALE_TAUX_TVA", true);
        setElemProgress("ECHE_TALE_TYPE_FACT", true);
        let self = this;
        $.get(
                         url = urlWebApiServiceBaseUrl + "/GetTypeRemunerationInfo",
                         data = {
                             typeRemu: self.TYPE_REMU_CODE,
                             idTalent: self.TALE_ID,
                             idAyantDroit: self.ECHE_TIER_PAYE,
                             codeTva: self.TTVA_CODE
                         },
                         success = function (data) {
                             //console.log('data', data);

                             self.getTypeRemunerationInfo_success(data);
                         });
    },
    getTypeRemunerationInfo_success: function (echeance) {
        setElemProgress("TTVA_CODE", false);
        setElemProgress("TVA_CODE", false);
        setElemProgress("ECHE_TALE_TAUX_TVA", false);
        setElemProgress("ECHE_TALE_TYPE_FACT", false);

        this.set('ECHE_TALE_TYPE_FACT', echeance.ECHE_TALE_TYPE_FACT);
        this.set('TTVA_CODE', echeance.TTVA_CODE);
        this.set('ECHE_TALE_TAUX_TVA', echeance.ECHE_TALE_TAUX_TVA);
        if (this.ECHE_TALE_TYPE_FACT == 'FAC') {
            this.set('ECHE_TALE_ASSU_TVA_BOOL', true);
        }
        else {
            this.set('ECHE_TALE_ASSU_TVA_BOOL', this.TTVA_CODE != null);
            this.set('ECHE_TALE_TYPE_FACT', 'AE');
        }
        if (this.modeOuverture == 'MODIFICATION') {
            if (this.ECHE_TALE_ASSU_TVA_BOOL == false) {
                this.set('isTalentCodeTVAEnabled', false);
            } else {
                this.set('isTalentCodeTVAEnabled', hasDroit(CST_Droits.STI_DROIT_MODIF_TVA_TALENT));
            }
        }
        if (this.ECHE_TALE_ASSU_TVA_BOOL == false) {
            this.set('TTVA_CODE', null);
            this.set('ECHE_TALE_TAUX_TVA', 0);
        }
        if (this.LOCA_FISC_CODE != 'FRA' && this.LOCA_FISC_CODE != 'FR') {
            this.set('ECHE_TALE_ASSU_TVA_BOOL', false);
            this.set('TTVA_CODE', null);
            this.set('ECHE_TALE_TAUX_TVA', null);
        }

    },
    getTvaContractant: function (idContractant) {
        let self = this;
        setElemProgress('LOCA_FISC_CODE', true);
        setElemProgress('LOCA_FISC_CODE', true);
        setElemProgress('TVA_CODE', true);
        setElemProgress('ECHE_COMM_TAUX_TVA', true);
        setElemProgress('ECHE_COMM_MONT_TVA', true);
        setElemProgress('ECHE_COMM_TTC', true);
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
    getTvaContractant_success: function (tvaItem) {
        setElemProgress('LOCA_FISC_CODE', false);
        setElemProgress('TVA_CODE', false);
        setElemProgress('ECHE_COMM_TAUX_TVA', false);
        setElemProgress('ECHE_COMM_MONT_TVA', false);
        setElemProgress('ECHE_COMM_TTC', false);
        //selon la methode appelante il y'a un traitement specifique
        this.set('LOCA_FISC_CODE', tvaItem.LOCA_FISC_CODE);

        if (this.PAYEUR_NOM && !this.recupTvaDefault) {

            this.set("TVA_CODE", tvaItem.TVA_CODE);
            this.set("ECHE_COMM_TAUX_TVA", toDecimalValue(tvaItem.TVA_TAUX));

            this.set("ECHE_COMM_MONT_TVA", toDecimalValue(toDecimalValue(this.ECHE_COMM_MONT) * (toDecimalValue(this.ECHE_COMM_TAUX_TVA) / 100)));
            this.set("ECHE_COMM_TTC", toDecimalValue(toDecimalValue(this.ECHE_COMM_MONT_TVA) + toDecimalValue(this.ECHE_COMM_MONT)));
        }
        else if (!this.PAYEUR_NOM && !this.recupTvaDefault) {

            this.set("TVA_CODE", tvaItem.TVA_CODE);
            this.set("ECHE_COMM_TAUX_TVA", toDecimalValue(tvaItem.TVA_TAUX));

            this.set("ECHE_COMM_MONT_TVA", toDecimalValue(toDecimalValue(this.ECHE_COMM_MONT) * (toDecimalValue(this.ECHE_COMM_TAUX_TVA) / 100)));
            this.set("ECHE_COMM_TTC", toDecimalValue(toDecimalValue(this.ECHE_COMM_MONT_TVA) + toDecimalValue(this.ECHE_COMM_MONT)));
        }
        this.set('recupTvaDefault', false);

        //If szLocaFiscCont <> STI_FRANCE1 And szLocaFiscCont <> STI_FRANCE2 
        if (this.LOCA_FISC_CODE != 'FRA' && this.LOCA_FISC_CODE != 'FR') {
            this.set('ECHE_TALE_ASSU_TVA_BOOL', false);
            this.set('TTVA_CODE', null);
            this.set('ECHE_TALE_TAUX_TVA', null);
        }
    },
    factureTalentAction() {
        // To DO pour AFA 24/07
        /*

Private Sub cmdFactRemu_Click()
    MessageStatus ""
    If UCase(CboRelanceComm.Text) = "DOUTEUX" Then
        If MsgBox("Ce Contractant est douteux, êtes vous sûr de vouloir facturer ?", vbYesNo + vbQuestion, App.ProductName) = vbNo Then Exit Sub
    End If

    'Facture Talent
    If cboRelanceTal.Text = STI_ABANDON_LIB And Action <> tacConsultation Then
        Call MessageStatus("Impossible de créer une facture car l'échéance talent a été abandonnée.", vbExclamation)
    Else
        If Action = tacConsultation And txtStat = "" Then
            Call MessageStatus("Pas de facture sur cette échéance.")
        ElseIf txtMontRemu = "" Or txtMontRemu = "0" Then
            Call MessageStatus("Impossible de créer une facture talent sur un montant nul.")
        Else
           'Charge Facture Talent
            With frmFactureTalent
                .EcheanceID = tEcheance.Id
                .socicode = frmAffaire.cboSociete
                Set .FeuilleAppelante = Me
                Load frmFactureTalent
                .lblBandeau = "  Facture talent de l'échéance N° " & tEcheance.Rang & " de l'affaire N° " & tEcheance.Affaire
                .Reference = FeuilleAppelante.IdAffaire & "/" & tEcheance.Rang & "/" & tEcheance.ContractantId
                .EncaissementTalent = CDbl(txtCumulRemu)
                .Show vbModal
            End With
        End If
    End If
End Sub
*/       if (this.get("ECHE_MONT") <= 0) {
    showDialogOk("Le montant total de l'échéance doit être renseigné");
    return;
}
        showListFactureTalentEcheance(this); // codédans FactureTalent.js
    },
    factureCommissionAction() {
        if (this.get("ECHE_MONT") <= 0) {
            showDialogOk("Le montant total de l'échéance doit être renseigné");
            return;
        }
        showListFactureCommissionEcheance(this);// codédans FactureCommission.js
    },
    copyAction() {
        let urlPopup = urlMvvmViewsPopupBaseUrl + "/copyEcheance.html";
        navigationContext.loadUrlPopupMvvm(urlPopup, "PopupCopyEcheance", this.getJSON(),
                    "Copie d'échéance", 320, 140);
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#echeanceView") == true) {

            //Test de saisie
            if ((this.ECHE_MODE_COMM == "I" && this.ECHE_SPLIT_TAUX == null) || // Mode commission Incluse
                (this.ECHE_MODE_COMM == "P" && this.ECHE_SPLIT_TAUX == null)) { // Mode commission Plus
                showValidationError("Taux de commissionnement obligatoire");
                return false
            }

            if ((this.ECHE_MONT == null || this.ECHE_MONT == "0") && // Aucun total
            (this.ECHE_TALE_RELA != "A" || this.ECHE_COMM_RELA != "A")) { // Relance non abondon
                showValidationError("Le montant total de l'échéance doit être renseigné");
                return false
            }

            // post json to save to server database
            this.controleSaisieAvecForcage();

        }




    },
    controleSaisieAvecForcage() {
        let item = this.getJSON();
        ShowSpinner()
        $.post({
            url: urlEcheanceSaisieForcage,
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
                    showDialogOkCancel(rulesSummary, saveEcheanceData, rules);
                } else {
                    // Si aucune règle de saisie avec forçage n'a été renvoyée
                    // Appeler le traitement d'écriture dans la base de données
                    saveEcheanceData();
                }
            }
        });
    },
    save: function (rules) {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        // affecter le membre rules 
        item.DataRules = rules;
        let currentSelectionId = item.ECHE_ID;
        $.post({
            url: urlEcheanceSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridEcheance", "SelectDataRowOnLoad", "ECHE_ID", currentSelectionId);
                    fnFermerEcheance(); // SST : codée dans Echeance.js
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        // si on était en création, rafraichir la grid
        // sinon çà sert à rien car la sélection de grille est encore en place
        if (this.IsNewEcheance) {
            RefreshGrid("GridEcheance");
        }
        fnFermerEcheance();
    },
    close() {
        fnFermerEcheance(); // SST : codée dans Echeance.js
    },
    getJSON: function () {

        // AFA  : Ne pas oublier tous les champs calculés de mettre à jour le vrai champs
        // Exemple :
        // 

        let item = this.toJSON(); //easy way to get a clean copy
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js


        // SST & NBA 07/07/2017
        // Cauchemar javascript decimal values lors du post ajax
        // sont à null côté Controller
        item.ECHE_COMM_MONT_TVA = toJsonDecimal(item.ECHE_COMM_MONT_TVA);
        item.ECHE_COMM_TTC = toJsonDecimal(item.ECHE_COMM_TTC);
        item.ECHE_MONT = toJsonDecimal(item.ECHE_MONT);
        item.ECHE_TALE_MONT = toJsonDecimal(item.ECHE_TALE_MONT);
        item.ECHE_TALE_SOLD = toJsonDecimal(item.ECHE_TALE_SOLD);
        item.ECHE_COMM_MONT = toJsonDecimal(item.ECHE_COMM_MONT);
        item.ECHE_COMM_CUMU = toJsonDecimal(item.ECHE_COMM_CUMU);

        item.ECHE_COMM_SOLD = toJsonDecimal(item.ECHE_COMM_SOLD);
        item.ECHE_COMM_TAUX_TVA = toJsonDecimal(item.ECHE_COMM_TAUX_TVA);
        item.ECHE_TALE_TAUX_TVA = toJsonDecimal(item.ECHE_TALE_TAUX_TVA);
        item.ECHE_FARE_TAUX_TVA = toJsonDecimal(item.ECHE_FARE_TAUX_TVA);
        item.ECHE_SPLIT_TAUX = toJsonDecimal(item.ECHE_SPLIT_TAUX);
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/468
        item.ECHE_FARE_CSG_DEDU = toJsonDecimal(item.ECHE_FARE_CSG_DEDU);
        item.ECHE_FARE_CSG_NON_DEDU = toJsonDecimal(item.ECHE_FARE_CSG_NON_DEDU);
        item.ECHE_FARE_RDS_NON_DEDU = toJsonDecimal(item.ECHE_FARE_RDS_NON_DEDU);
        item.ECHE_FARE_RETE_SOUR = toJsonDecimal(item.ECHE_FARE_RETE_SOUR);
        item.ECHE_FARE_PLLT_SOCI_CONT_ADDI = toJsonDecimal(item.ECHE_FARE_PLLT_SOCI_CONT_ADDI);
        item.ECHE_FARE_COTI_MALA_MAJO = toJsonDecimal(item.ECHE_FARE_COTI_MALA_MAJO);
        item.ECHE_FARE_TAUX_TVA = toJsonDecimal(item.ECHE_FARE_TAUX_TVA);
        item.ECHE_FARE_MONT_TVA = toJsonDecimal(item.ECHE_FARE_MONT_TVA);
        item.ECHE_FARE_MONT_TTC = toJsonDecimal(item.ECHE_FARE_MONT_TTC);
        item.ECHE_FARE_NOMB_RAPP = toJsonDecimal(item.ECHE_FARE_NOMB_RAPP);
        item.ECHE_FARE_TIER_PAYR = toJsonDecimal(item.ECHE_FARE_TIER_PAYR);
        item.ECHE_TALE_CUMU = toJsonDecimal(item.ECHE_TALE_CUMU);
        item.ECHE_FACO_NOMB_RAPP = toJsonDecimal(item.ECHE_FACO_NOMB_RAPP);
        item.ECHE_FARE_MONT_BRUT_HT = toJsonDecimal(item.ECHE_FARE_MONT_BRUT_HT);


        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});