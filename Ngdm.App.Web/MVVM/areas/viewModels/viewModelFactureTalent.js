var viewModelFactureTalent = null;
var viewModelFactureTalentClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isCommentEnabled() {
        return this.get("IsNewFactureTalent") == false && this.get("isEditable") == false;
    },
    editComment() {
        let urlPopup = urlMvvmViewsPopupBaseUrl + "/factureComment.html";
        // SST : 27/07/2018
        // Ticket 594
        // Créer à la volée extend FACTURE_COMMENT comme valeur initiale le 
        // FACO_COMM
        this.set("FACTURE_COMMENT", this.FARE_COMM);
        navigationContext.loadUrlPopupMvvm(urlPopup, "FAREComment", null, "GDM Web", 620, 185, 2);
    },
    saveComment() {
        let self = this;
        // post json to save to server database
        setElemProgress("panelFactureComment", true);
        $.post({
            url: urlFactureTalentSaveComment,
            data: { idFact: self.FARE_ID, comment: self.FACTURE_COMMENT },
            success: function (response) {
                setElemProgress("factureCommissionView", false);
                if (response.success == false) {
                    generateWithModal(response.error, 'error');
                } else {
                    self.set("FARE_COMM", self.FACTURE_COMMENT);
                    DataSaved("Le commentaire de la facture a été correctement enregistré.");
                    navigationContext.closeKendoWindow(2);
                }
            }
        });
    },
    cancelComment() {
        navigationContext.closeKendoWindow(2);
    },
    REPORT_SENDMAIL: false,
    isEditable: false,
    isCSGControlGroupVisible: false,
    isCSGControlGroupEnabled: false,
    isRetenueALaSourceVisible: false,
    isRetenueALaSourceEnabled: false,
    isCotMaladieMajoreeVisible: false,
    isCotMaladieMajoreeEnabled: false,
    isModeReprise: false,
    isDateFactureEnabled: false,
    isSelectAyantDroitEnabled: false,
    isSelectTiersPayeurEnabled: false,
    bFactureRevision: false,
    Monnaie: 'Euro',
    comptableDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiContractantBaseUrl + "/ListContractantComptable",
                dataType: "json"
            }
        }
    }),
    isTvaEditable : false,
    isAdminEditable(){
        return currentUserProfile.OperateurType == "HPR";
    },
    edit(){
        showDialogInputTextBox("Saisir le mot de passe :", editFactureTalent);
    }

    /*
    Mapping des champs
   
    
                IdFACTURE = .Fields("FARE_ID")
                txtRang = .Fields("FARE_RANG")
                txtStat = .Fields("FARE_STAT")
                IdEcheance = .Fields("ECHE_ID")
                txtMontHT = .Fields("FARE_MONT_BRUT_HT")
                txtTVA = .Fields("FARE_TVA_TAUX")
                txtCodeTVA = .Fields("TTVA_CODE")
                chkOptTVA = .Fields("FARE_ASSU_TVA")
                txtMontTVA = .Fields("FARE_MONT_TVA")
                txtTTC = .Fields("FARE_MONT_TTC")
                txtCSGNon = .Fields("FARE_CSG_NON_DEDU")
                txtCSG = .Fields("FARE_CSG_DEDU")
                txtRDSNon = .Fields("FARE_RDS_NON_DEDU")
                txtRetenueSource = .Fields("FARE_RETE_SOUR")
                txtCotMaladieMajorée = .Fields("FARE_COTI_MALA_MAJO")
                txtPlltSocialContAdd = .Fields("FARE_PLLT_SOCI_CONT_ADDI")
                
                txtModeReg = .Fields("FARE_MODE_REGL")
                txtDateEXig = Format(.Fields("FARE_DATE_EXIG"), "ddmmyyyy")
                txtNume = TesterNull(.Fields("FARE_NUME"))
                NumeroFactPrec = NumeroFactPrecTalent(actFactureTalentEnCours)
                txtmonnaie = .Fields("FARE_MONN_CODE")
                txtTiersPayeur = .Fields("FARE_TIER_PAYR")
                txtTiersPaye= .Fields("FARE_TIER_PAYE")
               cboCompt.BoundText = .Fields("COMP_CODE")
                txtComm = .Fields("FARE_COMM")
                txtRef = .Fields("FARE_REFE")
                txtDateImpression = .Fields("FARE_DATE_EDIT")
                txtModif = .Fields("FARE_DATE_MODI")
                txtCreation = .Fields("FARE_DATE_CREA")
                txtOperateur = .Fields("FARE_OPER_CODE")
                txtDateRapp = .Fields("FARE_DATE_RAPP")
                txtNmbRapp.NombRapp = .Fields("FARE_NOMB_RAPP")
                
                actFactureTalentEnCours.AnneeCompta = .Fields("ANNEE_COMPTA")
              
                actFactureTalentEnCours.IdTalent = getIdTalentByCodeEcherance(.Fields("ECHE_ID"))

    */

    ,paramEcran() {
        this.enableDisableControls("PARAM_ECRAN");
        //Select Case DernStatut
        switch (this.FARE_STAT) {
            case "DFA":
            case "DAE":
                this.set('isSelectAyantDroitEnabled', this.isEditable);
                this.set('isSelectTiersPayeurEnabled', this.isEditable);
                break;
            case "FAC":
            case "AE":
                this.set('isSelectAyantDroitEnabled', false);
                break;
            case "DAA":
            case "DAV":
                this.set('isSelectAyantDroitEnabled', false);
                this.set('isSelectTiersPayeurEnabled', false);

                break;
            case "AAE":
            case "AVO":
                this.set('isSelectAyantDroitEnabled', false);
                break;
            default:
                this.set('isSelectAyantDroitEnabled', this.isEditable);
                this.set('isSelectTiersPayeurEnabled', this.isEditable);
                break;
        }
        // code Vb6
        /*
        Private Sub GestionEcran(ByVal Saisie As Boolean)
        txtTiersPayeur.Enabled = True
        txtTiersPayeur.Locked = False
        txtTiersPaye.Enabled = True
        'txtTiersPaye.Locked = False
        txtCSG.Locked = False
        txtCSGNon.Locked = False
        txtRDSNon.Locked = False
        txtRetenueSource.Locked = False
        txtCotMaladieMajorée.Locked = False
        txtPlltSocialContAdd.Locked = False
        
        Call FeuilleAppelante.FeuilleAppelante.cEcheance.TalentDescription(FeuilleAppelante.FeuilleAppelante.IdTalent, "", "", "", , , , ResiFraTalent)
        
        Dim cAyantDroit As STIgdm.STIAyantDroit
        Dim Nom As String
        
        
        Set cAyantDroit = New STIgdm.STIAyantDroit
        
        If frmSaisieEcheance.txtTiersPaye <> "" Then
        Call cAyantDroit.AyantDroitNom(frmSaisieEcheance.txtTiersPaye, Nom, ResiFraAyDr)
        End If
        
        If FeuilleAppelante.cboTypeRemu.BoundText = STI_REDEVANCE_DISQUE _
        Or FeuilleAppelante.cboTypeRemu.BoundText = STI_REDEVANCE _
        Or FeuilleAppelante.cboTypeRemu.BoundText = STI_REDEVANCE_MANNEQUIN Then
        If frmSaisieEcheance.txtTiersPayeur = "" Then
            Call FeuilleAppelante.FeuilleAppelante.cEcheance.RecupTvaContractant(CodeSociete, FeuilleAppelante.FeuilleAppelante.IdContractant, "", "", szLocaFiscCont)
        Else
            Call FeuilleAppelante.FeuilleAppelante.cEcheance.RecupTvaContractant(CodeSociete, frmSaisieEcheance.txtTiersPayeur, "", "", szLocaFiscCont)
        End If
        
        If szLocaFiscCont = STI_FRANCE1 Or szLocaFiscCont = STI_FRANCE2 Then
            'Cas contractant français
            If Trim(frmSaisieEcheance.txtTiersPaye) = "" Then
                'Non prise en compte de l'ayant-droit
                If ResiFraTalent = "O" Then
                    'Talent resident Français
                    lblCsg.Visible = True
                    txtCSG.Visible = True
                    txtCSG = ""
                    
                    lblCSGNon.Visible = True
                    txtCSGNon.Visible = True
                    txtCSGNon = ""
                    
                    lblRds.Visible = True
                    txtRDSNon.Visible = True
                    txtRDSNon = ""
                    
                    lblPlltSocialContAdd.Visible = True
                    txtPlltSocialContAdd.Visible = True
                    txtPlltSocialContAdd = ""
                    
                    lblRetSource.Visible = False
                    txtRetenueSource.Visible = False
                    
                    lblCotMaladieMajorée.Visible = False
                    txtCotMaladieMajorée.Visible = False
                    
                    If txtMontHT <> "" And bSaisieEnCours Then CalculChargeSociale
                Else
                    'Talent non résident Français
                    lblCsg.Visible = False
                    txtCSG.Visible = False
                    txtCSG = ""
                    
                    lblCSGNon.Visible = False
                    txtCSGNon.Visible = False
                    txtCSGNon = ""
                    
                    lblRds.Visible = False
                    txtRDSNon.Visible = False
                    txtRDSNon = ""
                    
                    lblPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd = ""
                    
                    lblRetSource.Visible = True
                    txtRetenueSource.Visible = True
                    
                    lblCotMaladieMajorée.Visible = True
                    txtCotMaladieMajorée.Visible = True
                End If
            Else
                'Prise en compte de l'ayan-droit
                If ResiFraAyDr = "O" Then
                    'Ayant-droit resident Français
                    lblCsg.Visible = True
                    txtCSG.Visible = True
                    txtCSG = ""
                    
                    lblCSGNon.Visible = True
                    txtCSGNon.Visible = True
                    txtCSGNon = ""
                    
                    lblRds.Visible = True
                    txtRDSNon.Visible = True
                    txtRDSNon = ""
                    
                    lblPlltSocialContAdd.Visible = True
                    txtPlltSocialContAdd.Visible = True
                    txtPlltSocialContAdd = ""
                    
                    lblRetSource.Visible = False
                    txtRetenueSource.Visible = False
                    
                    lblCotMaladieMajorée.Visible = False
                    txtCotMaladieMajorée.Visible = False
                    
                    'If txtMontHT <> "" And bSaisieEnCours Then CalculChargeSociale
                Else
                    'Ayant-droit non résident Français
                    lblCsg.Visible = False
                    txtCSG.Visible = False
                    txtCSG = ""
                    
                    lblCSGNon.Visible = False
                    txtCSGNon.Visible = False
                    txtCSGNon = ""
                    
                    lblRds.Visible = False
                    txtRDSNon.Visible = False
                    txtRDSNon = ""
                    
                    lblPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd = ""
                    
                    lblRetSource.Visible = True
                    txtRetenueSource.Visible = True
                    
                    lblCotMaladieMajorée.Visible = True
                    txtCotMaladieMajorée.Visible = True
                End If
            End If
        Else
            'Cas contractant etranger
            If Trim(frmSaisieEcheance.txtTiersPaye) = "" Then
                'Non prise en compte de l'ayant-droit
                If ResiFraTalent = "O" Then
                    'Talent resident Français
                    lblCsg.Visible = False
                    txtCSG.Visible = False
                    txtCSG = ""
                    
                    lblCSGNon.Visible = False
                    txtCSGNon.Visible = False
                    txtCSGNon = ""
                    
                    lblRds.Visible = False
                    txtRDSNon.Visible = False
                    txtRDSNon = ""
                    
                    lblPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd = ""
                    
                    lblRetSource.Visible = True
                    txtRetenueSource.Visible = True
                    
                    lblCotMaladieMajorée.Visible = False
                    txtCotMaladieMajorée.Visible = False
        
                Else
                    'Talent non résident Français
                    lblCsg.Visible = False
                    txtCSG.Visible = False
                    txtCSG = ""
                    
                    lblCSGNon.Visible = False
                    txtCSGNon.Visible = False
                    txtCSGNon = ""
                    
                    lblRds.Visible = False
                    txtRDSNon.Visible = False
                    txtRDSNon = ""
                    
                    lblPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd = ""
                    
                    lblRetSource.Visible = True
                    txtRetenueSource.Visible = True
                    
                    lblCotMaladieMajorée.Visible = False
                    txtCotMaladieMajorée.Visible = False
                End If
            Else
                'Prise en compte de l'ayan-droit
                If ResiFraAyDr = "O" Then
                    'Ayant-droit resident Français
                    lblCsg.Visible = False
                    txtCSG.Visible = False
                    txtCSG = ""
                    
                    lblCSGNon.Visible = False
                    txtCSGNon.Visible = False
                    txtCSGNon = ""
                    
                    lblRds.Visible = False
                    txtRDSNon.Visible = False
                    txtRDSNon = ""
                    
                    lblPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd = ""
                    
                    lblRetSource.Visible = True
                    txtRetenueSource.Visible = True
                    
                    lblCotMaladieMajorée.Visible = False
                    txtCotMaladieMajorée.Visible = False
                Else
                    'Ayant-droit non résident Français
                    lblCsg.Visible = False
                    txtCSG.Visible = False
                    txtCSG = ""
                    
                    lblCSGNon.Visible = False
                    txtCSGNon.Visible = False
                    txtCSGNon = ""
                    
                    lblRds.Visible = False
                    txtRDSNon.Visible = False
                    txtRDSNon = ""
                    
                    lblPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd.Visible = False
                    txtPlltSocialContAdd = ""
                    
                    lblRetSource.Visible = True
                    txtRetenueSource.Visible = True
                    
                    lblCotMaladieMajorée.Visible = False
                    txtCotMaladieMajorée.Visible = False
                End If
            End If
        End If
        Else
        lblRds.Visible = False
        lblCsg.Visible = False
        lblCSGNon.Visible = False
        lblPlltSocialContAdd.Visible = False
        txtCSG.Visible = False
        txtCSGNon.Visible = False
        txtRDSNon.Visible = False
        txtPlltSocialContAdd.Visible = False
        txtCSG = ""
        txtCSGNon = ""
        txtRDSNon = ""
        txtPlltSocialContAdd = ""
        txtRetenueSource.Visible = False
        txtCotMaladieMajorée.Visible = False
        lblRetSource.Visible = False
        lblCotMaladieMajorée.Visible = False
        End If
        
        txtNume.Locked = True
        txtDateImpression.Locked = True
        cmdDateFact.Enabled = False
        
        GestionEcran_Fin:
        On Error GoTo 0
        Err.Clear
        Exit Sub
        GestionEcran_Err:
        Select Case Err.Number
        Case Else
            MessageStatus Err.Number & ":" & Err.Description, Err.Source, vbBlack
        End Select
        
        Resume GestionEcran_Fin
        Resume
        End Sub
        
        */


        /*
        Select Case DernStatut
                Case "DFA", "DAE"
                    fraDonnees.Enabled = False
                    txtTiersPayeur.Enabled = True
                    cmdAyantDroit.Enabled = True
                    txtTiersPaye.Enabled = True
                    cmdReprise.Enabled = False
                Case "FAC", "AE"
                    fraDonnees.Enabled = False
                    txtTiersPayeur.Enabled = False
                    cmdAyantDroit.Enabled = False
                    txtTiersPaye.Enabled = False
                Case "DAA", "DAV"
                    fraDonnees.Enabled = False
                    cmdTiersPayeur.Enabled = False
                    txtTiersPayeur.Enabled = False
                    cmdAyantDroit.Enabled = False
                    txtTiersPaye.Enabled = False
                Case "AAE", "AVO"
                    fraDonnees.Enabled = False
                    txtTiersPayeur.Enabled = False
                    cmdAyantDroit.Enabled = False
                    txtTiersPaye.Enabled = False
                Case ""
                    fraDonnees.Enabled = False
                    cmdTiersPayeur.Enabled = True
                    txtTiersPayeur.Enabled = True
                    cmdAyantDroit.Enabled = True
                    txtTiersPaye.Enabled = True
            End Select
        */


    }
, calculChargesSociales() {
    if (!this.FARE_TIER_PAYE) {
        let self = this;
        $.post({
            url: urlFactureChargesSocialesTaux,
            data: this.getJSON(),
            success: function (itemChargeSocialeTaux) {
                let value = (toDecimalValue(self.FARE_MONT_BRUT_HT) * toDecimalValue(itemChargeSocialeTaux.CSGDR_POUR_BRUT) * toDecimalValue(itemChargeSocialeTaux.CSGDRSociTaux, 3)).toFixed(2);
                self.set('FARE_CSG_DEDU', value);

                value = (toDecimalValue(self.FARE_MONT_BRUT_HT) * toDecimalValue(itemChargeSocialeTaux.CSGR_POUR_BRUT) * toDecimalValue(itemChargeSocialeTaux.CSGRSociTaux, 3)).toFixed(2);
                self.set('FARE_CSG_NON_DEDU', value);

                value = (toDecimalValue(self.FARE_MONT_BRUT_HT) * toDecimalValue(itemChargeSocialeTaux.CRDSR_POUR_BRUT) * toDecimalValue(itemChargeSocialeTaux.CRDSRSociTaux, 3)).toFixed(2);
                self.set('FARE_RDS_NON_DEDU', value);

                value = (toDecimalValue(self.FARE_MONT_BRUT_HT) * toDecimalValue(itemChargeSocialeTaux.PSCAR_POUR_BRUT) * toDecimalValue(itemChargeSocialeTaux.PSCARSociTaux, 3)).toFixed(2);
                self.set('FARE_PLLT_SOCI_CONT_ADDI', value);
            }
        });
    }
    else {
        this.set('FARE_CSG_DEDU', 0);
        this.set('FARE_CSG_NON_DEDU', 0);
        this.set('FARE_RDS_NON_DEDU', 0);
        this.set('FARE_PLLT_SOCI_CONT_ADDI', 0);
    }
}
    , enableDisableControls(mode) {
        if (this.TYPE_REMU_CODE == 'RD' || this.TYPE_REMU_CODE == 'RA' || this.TYPE_REMU_CODE == 'RM') {
            if (this.LOCA_FISC_CODE == 'FRA' || this.LOCA_FISC_CODE == 'FR') {
                //Cas contractant français
                //MCA 28/03/2018
                //correction objet mail :Bug detail Fact REMU
                if (!this.FARE_TIER_PAYE || this.FARE_TIER_PAYE.toString().trim() == "") {
                    //Non prise en compte de l'ayant-droit
                    if (this.TALE_RESI_FRAN_BOOL) {
                        //Talent resident Français
                        this.set('isCSGControlGroupVisible', true);
                        this.set('FARE_CSG_DEDU', 0);
                        this.set('FARE_CSG_NON_DEDU', 0);
                        this.set('FARE_RDS_NON_DEDU', 0);
                        this.set('FARE_PLLT_SOCI_CONT_ADDI', 0);
                        this.set('isRetenueALaSourceVisible', false);
                        this.set('isCotMaladieMajoreeVisible', false);
                        //If txtMontHT <> "" And bSaisieEnCours Then CalculChargeSociale
                        if (mode == 'PARAM_ECRAN' && this.FARE_MONT_BRUT_HT) {
                            this.calculChargesSociales();
                        }
                    }
                    else {
                        //Talent non résident Français
                        this.set('isCSGControlGroupVisible', false);
                        this.set('FARE_CSG_DEDU', 0);
                        this.set('FARE_CSG_NON_DEDU', 0);
                        this.set('FARE_RDS_NON_DEDU', 0);
                        this.set('FARE_PLLT_SOCI_CONT_ADDI', 0);
                        this.set('isRetenueALaSourceVisible', true);
                        this.set('isCotMaladieMajoreeVisible', true);
                    }
                }
                else {
                    //Prise en compte de l'ayan-droit
                    if (this.AYAN_RESI_FRAN_BOOL) {
                        //Ayant-droit resident Français
                        this.set('isCSGControlGroupVisible', true);
                        this.set('FARE_CSG_DEDU', 0);
                        this.set('FARE_CSG_NON_DEDU', 0);
                        this.set('FARE_RDS_NON_DEDU', 0);
                        this.set('FARE_PLLT_SOCI_CONT_ADDI', 0);
                        this.set('isRetenueALaSourceVisible', false);
                        this.set('isCotMaladieMajoreeVisible', false);
                    }
                    else {
                        //Ayant-droit non résident Français
                        this.set('isCSGControlGroupVisible', false);
                        this.set('FARE_CSG_DEDU', 0);
                        this.set('FARE_CSG_NON_DEDU', 0);
                        this.set('FARE_RDS_NON_DEDU', 0);
                        this.set('FARE_PLLT_SOCI_CONT_ADDI', 0);
                        this.set('isRetenueALaSourceVisible', true);
                        this.set('isCotMaladieMajoreeVisible', true);
                    }
                }
            }
            else {
                //MCA 28/03/2018
                //correction objet mail :Bug detail Fact REMU
                //Cas contractant etranger
                if (!this.FARE_TIER_PAYE || this.FARE_TIER_PAYE.toString().trim() == "") {
                    //Non prise en compte de l'ayant-droit
                    //if (this.TALE_RESI_FRAN_BOOL) {
                    //Talent resident Français
                    this.set('isCSGControlGroupVisible', false);
                    this.set('FARE_CSG_DEDU', 0);
                    this.set('FARE_CSG_NON_DEDU', 0);
                    this.set('FARE_RDS_NON_DEDU', 0);
                    this.set('FARE_PLLT_SOCI_CONT_ADDI', 0);
                    this.set('isRetenueALaSourceVisible', true);
                    this.set('isCotMaladieMajoreeVisible', false);
                    //}
                    //else {
                    //    //Talent non résident Français
                    //    this.set('isCSGControlGroupVisible', false);
                    //    this.set('FARE_CSG_DEDU', '');
                    //    this.set('FARE_CSG_NON_DEDU', '');
                    //    this.set('FARE_RDS_NON_DEDU', '');
                    //    this.set('FARE_PLLT_SOCI_CONT_ADDI', '');
                    //    this.set('isRetenueALaSourceVisible', true);
                    //    this.set('isCotMaladieMajoreeVisible', false);
                    //}
                }
                else {
                    //Prise en compte de l'ayan-droit
                    //if (this.AYAN_RESI_FRAN_BOOL) {
                    //Ayant-droit resident Français
                    this.set('isCSGControlGroupVisible', false);
                    this.set('FARE_CSG_DEDU', 0);
                    this.set('FARE_CSG_NON_DEDU', 0);
                    this.set('FARE_RDS_NON_DEDU', 0);
                    this.set('FARE_PLLT_SOCI_CONT_ADDI', 0);
                    this.set('isRetenueALaSourceVisible', true);
                    this.set('isCotMaladieMajoreeVisible', false);
                    //}
                    //else {
                    //    //Ayant-droit non résident Français
                    //    this.set('isCSGControlGroupVisible', false);
                    //    this.set('FARE_CSG_DEDU', '');
                    //    this.set('FARE_CSG_NON_DEDU', '');
                    //    this.set('FARE_RDS_NON_DEDU', '');
                    //    this.set('FARE_PLLT_SOCI_CONT_ADDI', '');
                    //    this.set('isRetenueALaSourceVisible', true);
                    //    this.set('isCotMaladieMajoreeVisible', false);
                    //}
                }
            }
        }
        else {
            this.set('isCSGControlGroupVisible', false);
            this.set('FARE_CSG_DEDU', 0);
            this.set('FARE_CSG_NON_DEDU', 0);
            this.set('FARE_RDS_NON_DEDU', 0);
            this.set('FARE_PLLT_SOCI_CONT_ADDI', 0);
            if (mode == 'TIERS_PAYEUR_CHANGED') {
                this.set('FARE_RETE_SOUR', 0);
                this.set('FARE_COTI_MALA_MAJO', 0);
            }
            this.set('isRetenueALaSourceVisible', false);
            this.set('isCotMaladieMajoreeVisible', false);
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
        , "MvvmSelector_AyDroitFacture"
        , kendo.format("Liste des ayants droits du talent \"{0}\": Sélection", this.TALENT_FULL_NAME)
        , "850px"
        , "350px"
        , false
        , true
        , {
            DataMember: "FARE_TIER_PAYE",
            DataText: "AYANT_FULL_NAME",
            DataSelectionMember: "Ayant_droit.AYAN_ID",
            DataSelectionText: "Ayant_droit.AYANT_FULL_NAME"
        });
    },
    tiersPayeChanged: function () {
        this.getTypeRemunerationInfo();
    },
    getTypeRemunerationInfo: function () {
        let self = this;
        $.get(
                         url = urlWebApiServiceBaseUrl + "/GetTypeRemunerationInfo",
                         data = {
                             typeRemu: self.TYPE_REMU_CODE,
                             idTalent: self.TALE_ID,
                             idAyantDroit: self.FARE_TIER_PAYE,
                             codeTva: self.TTVA_CODE
                         },
                         success = function (data) {
                             //console.log('data', data);
                             self.getTypeRemunerationInfo_success(data);
                         });
    },
    getTypeRemunerationInfo_success: function (echeance) {
        //pour avoir le TYPE_REMU_CODE de l'echeance,
        //on a besoin de cette prop pour la cénématique de l'ecran 
        //c'est FeuilleAppelante.cboTypeRemu
        this.set('TYPE_REMU_CODE', echeance.TYPE_REMU_CODE);
        //Mise a jour de la LOCA_FISC_CODE depuis l'echeance retenue 
        //pour pouvoir la consulter dans la methode 
        this.set('LOCA_FISC_CODE', echeance.LOCA_FISC_CODE);
        //update les props du viewModel
        this.set('TTVA_CODE', echeance.TTVA_CODE);
        this.set('FARE_TVA_TAUX', echeance.ECHE_TALE_TAUX_TVA);
        if (this.FARE_STAT == 'FAC') {
            this.set('FARE_ASSU_TVA_BOOL', true);
            this.set('TTVA_CODE', echeance.TVA_CODE);
            this.set('FARE_TVA_TAUX', echeance.TVA_TAUX);
        }
        else {
            this.set('TTVA_CODE', echeance.TVA_CODE);
            this.set('FARE_ASSU_TVA_BOOL', this.TTVA_CODE != null);
            this.set('FARE_TVA_TAUX', echeance.TVA_TAUX);
        }
        /*
          // TO_DO AFA 30/08/2017 avec Support SST
    If szLocaFiscCont <> STI_FRANCE1 And szLocaFiscCont <> STI_FRANCE2 Then
        chkOptTVA.Value = 0
        txtCodeTVA = ""
        txtTVA = ""
    End If
    */
        if (this.LOCA_FISC_CODE != 'FRA' && this.LOCA_FISC_CODE != 'FR') {
            this.set('FARE_ASSU_TVA_BOOL', false);
            this.set('TTVA_CODE', null);
            this.set('FARE_TVA_TAUX', null);
        }

        // recalcul des montants
        this.calculMontants();

    },
    calculMontants() {

        /*
    If txtTVA <> "" Then
        txtMontTVA = ConvertEnMontant(CDbl(TesterChaineVide(txtMontHT, "0")) * CDbl(TesterChaineVide(txtTVA, "0")) / 100)
        txtTTC = ConvertEnMontant(CDbl(TesterChaineVide(txtMontTVA, "0")) + CDbl(TesterChaineVide(txtMontHT, "0")) - TesterChaineVide(txtCSG, "0") - TesterChaineVide(txtCSGNon, "0") - TesterChaineVide(txtRDSNon, "0") - TesterChaineVide(txtPlltSocialContAdd, "0") - TesterChaineVide(txtCotMaladieMajorée, "0"))
    Else
        txtMontTVA = ""
        txtTTC = ConvertEnMontant(CDbl(TesterChaineVide(txtMontTVA, "0")) + CDbl(TesterChaineVide(txtMontHT, "0")) - TesterChaineVide(txtCSG, "0") - TesterChaineVide(txtCSGNon, "0") - TesterChaineVide(txtRDSNon, "0") - TesterChaineVide(txtPlltSocialContAdd, "0") - TesterChaineVide(txtCotMaladieMajorée, "0"))
    End If
        */
        let montantTVA = null;
        let montantTTC = null;
        if (this.FARE_TVA_TAUX != null) {
            montantTVA = toDecimalValue(this.FARE_MONT_BRUT_HT) * toDecimalValue(this.FARE_TVA_TAUX) / 100;
        }
        else {
            //c'est deja initialisé a null
            //montantTVA = null;
        }
        montantTTC = toDecimalValue(montantTVA) + toDecimalValue(this.FARE_MONT_BRUT_HT) - toDecimalValue(this.FARE_CSG_DEDU) - toDecimalValue(this.FARE_CSG_NON_DEDU) - toDecimalValue(this.FARE_RDS_NON_DEDU) - toDecimalValue(this.FARE_PLLT_SOCI_CONT_ADDI) - toDecimalValue(this.FARE_COTI_MALA_MAJO);
        this.set('FARE_MONT_TVA', montantTVA);
        this.set('FARE_MONT_TTC', montantTTC);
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
                DataMember: "FARE_TIER_PAYR",
                DataText: "PAYEUR_FULL_NAME",
                DataSelectionMember: "CONT_ID",
                DataSelectionText: "CONT_FULL_NAME"
            });
        this.set('recupTvaDefault', true);
    },
    tiersPayeurChanged: function () {
        if (!this.FARE_TIER_PAYR) {
            this.getTvaContractant(this.CONT_ID);
        }
        else {
            this.getTvaContractant(this.FARE_TIER_PAYR);
        }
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
    getTvaContractant_success: function (tvaItem) {
        this.enableDisableControls("TIERS_PAYEUR_CHANGED");
    },
    VerifieSaisie() {
        if (this.FactureAction != 11//"CreationDemandeAnnulationAppEche"
            && this.FactureAction != 3// "CreationDemandeAvoir"
            && this.FactureAction != 7// "EditionAvoirTalent"
            && this.FactureAction != 16) {//"EditionAnnulationAppelEcheTalent") {

            if (this.FARE_DATE_EXIG == null) {
                showValidationError('Date d\'exigibilite : Zone obligatoire');
                return false;
            }
            if (this.COMP_CODE == null) {
                showValidationError('Comptable : Zone obligatoire');
                return false;
            }
            //NBA FICHE 726 FACTURE TALENT A ZERO 
            if (toDecimalValue(this.FARE_MONT_BRUT_HT) == 0) {
                showValidationError('Montant : impossible de générer une facture à zéro');
                return false;
            }
            if (this.FactureAction == 17) { //17= reprise
                /*'Reprise
        If MonAction = Reprise And bContinuer Then
            If txtDateImpression = "" Then
                Call LabelStatus(801 + sti_erreur & " Date de la facture (" & cService.RecupErreur(801) & ")", Me)
                bContinuer = False
                txtDateImpression.SetFocus
            ElseIf Not IsDate(Left(txtDateImpression, 2) & "/" & Mid(txtDateImpression, 3, 2) & "/" & Right(txtDateImpression, 4)) Then
                Call LabelStatus(802 + sti_erreur & " Date de la facture (" & cService.RecupErreur(802) & ")", Me)
                bContinuer = False
                txtDateImpression.SetFocus
            ElseIf CDate(Left(txtDateImpression, 2) & "/" & Mid(txtDateImpression, 3, 2) & "/" & Right(txtDateImpression, 4)) >= STI_DATE_REPRISE Then
                Call LabelStatus(cService.RecupErreur(837) & " " & STI_DATE_REPRISE, Me)
                bContinuer = False
                txtDateImpression.SetFocus
            ElseIf txtNume = "" Then
                Call LabelStatus(801 + sti_erreur & " Numéro de facture (" & cService.RecupErreur(801) & ")", Me)
                bContinuer = False
                txtNume.SetFocus
            ElseIf Len(txtNume) < 6 Then
                Call LabelStatus(838 + sti_erreur & " " & cService.RecupErreur(838), Me)
                bContinuer = False
                txtNume.SetFocus
            ElseIf CLng(Left(txtNume, 4)) >= CLng(Right(STI_DATE_REPRISE, 4)) Then
                Call LabelStatus(839 + sti_erreur & " " & cService.RecupErreur(839) & " " & CLng(Right(STI_DATE_REPRISE, 4)), Me)
                bContinuer = False
                txtNume.SetFocus
            End If
        End If
    */
                if (this.FARE_DATE_EDIT == null) {
                    showValidationError('Date de facture : Zone obligatoire');
                    return false;
                }
                if (this.FARE_NUME == null) {
                    showValidationError('N° de facture : Zone obligatoire');
                    return false;
                }
                if (this.FARE_NUME.length < 6) {
                    showValidationError('Numéro de facture non valide.');
                    return false;
                }
                //STI_DATE_REPRISE=2002
                if (this.FARE_NUME.substring(0, 4) >= "2002") {
                    showValidationError('L\'année du numéro de facture doit être inférieure à 2002');
                    return false;
                }
            }
        }
        return true;
    },
    beforeSave: function () {
    
    // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#factureTalentView")) {
            if (this.VerifieSaisie()) {
                if (this.ECHE_TALE_TYPE_FACT == "FAC") {
                    switch (this.FactureAction) {
                        case "CreationDemandeAppEche":
                            this.set("FactureAction", "CreationDemandeFact");
                            break;
                        case "ModificationDemandeAppEche":
                            this.set("FactureAction", "ModificationDemandeFacture");
                            break;
                        case "RevisionAppEche":
                            this.set("FactureAction", "RevisionFacture");
                            break;
                    }
                    //if (!this.AYAN_RESI_FRAN_BOOL && !this.TALE_RESI_FRAN_BOOL) {
                    //    this.set('FARE_ASSU_TVA_BOOL', false);
                    //    this.set('TTVA_CODE', null);
                    //    this.set('FARE_TVA_TAUX', 0);
                    //}

                } else {
                    switch (this.FactureAction) {
                        case "CreationDemandeFact":
                            this.set("FactureAction", "CreationDemandeAppEche");
                            break;
                        case "ModificationDemandeFacture":
                            this.set("FactureAction", "ModificationDemandeAppEche");
                            break;
                        case "RevisionFacture":
                            this.set("FactureAction", "RevisionAppEche");
                            break;
                    }

                    //this.set('FARE_ASSU_TVA_BOOL', false);
                    //this.set('TTVA_CODE', null);
                    //this.set('FARE_TVA_TAUX', 0);

                }
                // recalcul des montants
                this.calculMontants();
                /*
        
                           If szTypeFacture = STI_FACTURE Then
                               If MonAction = CreationDemandeAppEche Then
                                   MonAction = CreationDemandeFact
                               End If
                               If MonAction = ModificationDemandeAppEche Then
                                   MonAction = ModificationDemandeFacture
                               End If
                               If MonAction = RevisionAppEche Then
                                   MonAction = RevisionFacture
                               End If
        
                               If ResiFraAyDr = "O" Or (ResiFraTalent = "O" And ResiFraAyDr = "") Then
                                   chkOptTVA.Value = 1
                                   txtCodeTVA = CodeTVA
                                   txtTVA = TauxTVA
                               Else
                                   chkOptTVA.Value = 0
                                   txtCodeTVA = ""
                                   txtTVA = ""
                               End If
                           Else
                               If MonAction = CreationDemandeFact Then
                                   MonAction = CreationDemandeAppEche
                               End If
                               If MonAction = ModificationDemandeFacture Then
                                   MonAction = ModificationDemandeAppEche
                               End If
                               If MonAction = RevisionFacture Then
                                   MonAction = RevisionAppEche
                               End If

                                                   
                                    txtCodeTVA = ""
                                    If txtCodeTVA = "" Then
                                        chkOptTVA.Value = 0
                                    Else
                                        chkOptTVA.Value = 1
                                    End If
                                    txtTVA = ""
                   End If
                */

                // post json to save to server database
                this.controleSaisieAvecForcage();
            }
        }
    },
    controleSaisieAvecForcage() {
            setElemProgress("factureTalentDetail", true);
        let item = this.getJSON();
        $.post({
            url: urlFactureTalentSaisieForcage,
            data: item,
            success: function (rules) {
                if (rules && rules.length > 0) {
                    // S'il y a certaines règles de saisie avec forçage, 
                    // il faut les faire accepter toutes par l'utilisateur
                    // avant de procéder à la sauvegarde
                    let rulesSummary = "";
                    rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                    rulesSummary += "Voulez-vous forcer la sélection ?";
                    setElemProgress("factureTalentDetail", false);
                    showDialogOkCancel(rulesSummary, saveFactureTalentData);
                } else {
                    // Si aucune règle de saisie avec forçage n'a été renvoyée
                    // Appeler le traitement d'écriture dans la base de données
                    saveFactureTalentData();
                }
            }
        });
    },
    save: function (rules) {
        // post json to save to server database
        setElemProgress("factureTalentDetail", true);
        let item = this.getJSON();
        // affecter le membre rules 
        item.DataRules = rules;
        let currentSelectionId = item.FARE_ID;
        $.post({
            url: urlFactureTalentSave,
            data: item,
            success: function (response) {
                setElemProgress("factureTalentDetail", false);
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    currentSelectionId = response.itemId;
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridFactureTalent", "SelectDataRowOnLoad", "FARE_ID", currentSelectionId);
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewFactureTalent == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectFactureTalent(); // codée dns FactureTalent.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridFactureTalent");
            // Cacher la zoe détails
            $("div#factureTalentDetail").fadeOut();
        }
    },
    close() {
        fnFermerFactureTalent(); // SST : codée dans FactureTalent.js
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
        item.FARE_MONT_BRUT_HT = toJsonDecimal(item.FARE_MONT_BRUT_HT);
        item.FARE_TVA_TAUX = toJsonDecimal(item.FARE_TVA_TAUX);
        item.FARE_MONT_TVA = toJsonDecimal(item.FARE_MONT_TVA);
        item.FARE_MONT_TTC = toJsonDecimal(item.FARE_MONT_TTC);

        item.ECHE_COMM_TAUX_TVA = toJsonDecimal(item.ECHE_COMM_TAUX_TVA);
        item.ECHE_COMM_MONT_TVA = toJsonDecimal(item.ECHE_COMM_MONT_TVA);
        item.ECHE_COMM_TTC = toJsonDecimal(item.ECHE_COMM_TTC);


        item.FARE_CSG_DEDU = toJsonDecimal(item.FARE_CSG_DEDU);
        item.FARE_CSG_NON_DEDU = toJsonDecimal(item.FARE_CSG_NON_DEDU);
        item.FARE_RDS_NON_DEDU = toJsonDecimal(item.FARE_RDS_NON_DEDU);
        item.FARE_RETE_SOUR = toJsonDecimal(item.FARE_RETE_SOUR);
        item.FARE_PLLT_SOCI_CONT_ADDI = toJsonDecimal(item.FARE_PLLT_SOCI_CONT_ADDI);
        item.FARE_COTI_MALA_MAJO = toJsonDecimal(item.FARE_COTI_MALA_MAJO);
        item.FARE_TIER_PAYE = toJsonDecimal(item.FARE_TIER_PAYE);
        item.FARE_NOMB_RAPP = toJsonDecimal(item.FARE_NOMB_RAPP);
        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    },
    imprimerFactureOrDuplicata(duplicata) {
        this.set("duplicata", duplicata);
        let reportDefintion = this.getReportConfig();
        //Heriter de viewModelReportBaseClass pour avoir la methode processReportCrystal()
        // extend la classe viewModel prédéfinie avec l'interface reportDefinition
        //var bindingViewModelClass = viewModelReportBaseClass.extend(reportDefintion);
        //let vmodel = new bindingViewModelClass(this);
        //vmodel.processReportCrystal();
        fnGetCrystalReport(reportDefintion.reportFolder, reportDefintion.reportName, reportDefintion.reportAppCode, reportDefintion.reportKendoTitle, reportDefintion.reportParams)

    },
    impressionFactureTalent() {
        this.imprimerFactureOrDuplicata(false);
    },
    duplicataFactureTalent() {
        this.imprimerFactureOrDuplicata(true);
    },
    paramtypeFacture: 'TAL',
    paramAvecLogo: false,
    statutFacture() {
        return this.FARE_STAT;
    },
    getReportAppCode() {
        switch (this.paramtypeFacture.toUpperCase()) {
            case 'TAL':
                return 'EDIT_FACTA';
            case 'COM':
                if (this.statutFacture() == 'FAC') {
                    if (this.localisationFiscale == 'FRA' || this.localisationFiscale == 'FR') {
                        return 'FCOMM_FRA';
                    }
                    else {
                        return 'FCOMM_ETR';
                    }
                }
                else {
                    if (this.localisationFiscale == 'FRA' || this.localisationFiscale == 'FR') {
                        return 'ACOMM_FRA';
                    }
                    else {
                        return 'ACOMM_ETR';
                    }
                }
        }
    },
    getReportName() {

        switch (this.paramtypeFacture.toUpperCase()) {
            case 'TAL':
                return "FactureTalent";
            case 'COM':
                if (this.StatutFacture != 'AE' && this.paramAvecLogo) {
                    return kendo.format("Facture{0}", this.SOCI_CODE);
                }
                else {
                    return "Facture";
                }
        }
    },
    duplicata: true,
    getReportConfig() {
        // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
        let paramArray = [
            { paramName: "Duplicata", stiParam: "Duplicata", paramValue: this.duplicata },
            { paramName: "paramNumFacture", stiParam: "NumeFact", paramValue: this.FARE_NUME },
            //utilisé par la facture de Remuneration
            { paramName: "FARE_ID", stiParam: "FARE_ID", paramValue: this.FARE_ID },
            //utilisé par la facture de Commission
            { paramName: "FACO_ID", stiParam: "FACO_ID", paramValue: this.FACO_ID },
            { paramName: "paramtypeFacture", stiParam: "TypeFacture", paramValue: this.paramtypeFacture },
            { paramName: "ModReglement", stiParam: "ModReglement", paramValue: this.FARE_MODE_REGL },
            { paramName: "StatutFacture", stiParam: "StatutFacture", paramValue: this.statutFacture() },
            { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: this.REPORT_SENDMAIL }
        ];
        let objReportConfig = {
            // Définition des membres de base
            reportFolder: "ReportCompta",
            reportAppCode: this.getReportAppCode(),
            reportName: this.getReportName(),
            reportKendoTitle: "Edition facture",
            reportParams: paramArray
        };
        return objReportConfig;
    }
});