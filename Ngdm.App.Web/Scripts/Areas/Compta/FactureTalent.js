let gridFactureTalentCtx = null;
let gridFactureTalentName = "GridFactureTalent";

function showListFactureTalentEcheance(vmEcheance) {

    if (!vmEcheance) {
        generateWithModal("Aucune échéance sélectionnée.", 'error');
        return;
    }
    if (vmEcheance.IsNewEcheance) {
        generateWithModal("L'échéance est en création.", 'error');
        return;
    }
    let popupTitle = kendo.format("Facture talent de l'échéance N° {0} de l'affaire N° {1}"
    , vmEcheance.ECHE_RANG
    , vmEcheance.AFFA_ID);
    navigationContext.loadUrlPopup(urlFactureTalentList, { listMode: "ListFactureTalentEcheance" }, popupTitle, 1200, 720);
}

//**********************************************************************************************************
// ************************    Donne l'ID de la dernière facture *******************************************
//**********************************************************************************************************
function GetLastFactureTalentId() {
    let grid = $("#GridFactureTalent").data("kendoGrid");
    // Dernier ID de facture (c'est à dire la dernière facture créée).
    let maxiID = 0;
    // Est ce qu'on a déjà des factures pour cette échéance ?
    if (grid.dataSource.total() > 0) {
        // Récupérer l'identifiant correspondant à la dernière facture crée sur cette échéance
        maxiID = grid.dataSource.aggregates().FARE_ID.max;
    }
    return maxiID;
}


//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridFactureTalent ********************************
// ************************    se déclenche au 1er chargement
//**********************************************************************************************************
function fnSetFactureTalentGrid(e) {
    /*
    If Not recFacturesTalent.EOF And Not recFacturesTalent.BOF Then
    recFacturesTalent.MoveFirst
    recFacturesTalent.Find ("FARE_ID='" & recFacturesTalent("MAXI_ID") & "'")
    MaxiRang = recFacturesTalent("FARE_RANG")
    DernStatutFact = recFacturesTalent("FARE_STAT")
    MaxiID = recFacturesTalent("MAXI_ID")
    Else
    MaxiRang = "0"
    DernStatutFact = ""
    End If
    Set ListeFacturesTalentPourUneEcheance = recFacturesTalent
    */
    // Dernier ID de facture (c'est à dire la dernière facture créée).
    let maxiID = GetLastFactureTalentId();
    // Le rang de cette dernière facture
    let maxiRang = 0;
    // Le staut de cette dernière facture
    let dernStatutFact = "";
    // Est ce qu'on a déjà des factures pour cette échéance ?
    if (maxiID > 0) {
        // Récupérer le dataItem correspondant à la dernière facture
        let lastFactureItem = getGridDataItemById(gridFactureTalentName, maxiID);
        if (lastFactureItem) {
            maxiRang = lastFactureItem.FARE_RANG;
            dernStatutFact = lastFactureItem.FARE_STAT;

        }
    }

    // Fabriquer le contexte de la grille
    gridFactureTalentCtx = initFactureTalentContext(dernStatutFact, maxiID, maxiRang, viewModelEcheance.getJSON());

    if (maxiID > 0) {
        // Sélectionner toujours la dernière facture dés le chargement de la liste
        selectDataRowByItemId(gridFactureTalentName, maxiID);
        // On scrolle en bas de liste
        GridShowBottom(gridFactureTalentName);
    } else {
        // sinon (dans ce cas, la grille est vide)
        // juste set des boutons action
        gridFactureTalentCtx.setContextActions();
    }
}

function initFactureTalentContext(dernStatutFact, maxiID, maxiRang, echeanceDataItem) {
    let toolbarBtns = {
        btnFactDemandeFacturation: GridToolbarBtnAction(gridFactureTalentName, "FactDemandeFacturation"),
        btnFactImpression: GridToolbarBtnAction(gridFactureTalentName, "FactImpression"),
        btnFactDuplicata: GridToolbarBtnAction(gridFactureTalentName, "FactDuplicata"),
        btnFactRevision: GridToolbarBtnAction(gridFactureTalentName, "FactRevision"),
        btnModifier: GridToolbarBtnAction(gridFactureTalentName, "Modifier"),
        btnSupprimer: GridToolbarBtnAction(gridFactureTalentName, "Supprimer"),
        btnFactReprise: GridToolbarBtnAction(gridFactureTalentName, "FactReprise"),
        // Sélecteur JQuery
        ElemFactDemandeFacturation: $("button[btn-action-id='FactDemandeFacturation']"),
        btnFactNDA: GridToolbarBtnAction(gridFactureTalentName, "FactNDA"),
        btnFermer: GridToolbarBtnAction(gridFactureTalentName, "Fermer"),
    };
    let ctx = {
        maxiID: maxiID,
        maxiRang: maxiRang,
        dernStatutFact: dernStatutFact,
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/644
        bFactureRevision: (viewModelFactureTalent == null) ? false : viewModelFactureTalent.bFactureRevision,
        toolbar: toolbarBtns,
        grid: function () {
            return $("#GridFactureTalent").data("kendoGrid");
        },
        totalFactures: function () {
            let nbRows = this.grid().dataSource.total();
            return nbRows;
        },
        echeanceItem: cloneObject(echeanceDataItem),
        // id courant de la facture sélectionnée
        currentFactureId: function () {
            let dataItem = currentDataItem(gridFactureTalentName, true);
            if (dataItem) {
                return dataItem.FARE_ID;
            } else {
                return 0;
            }
        },
        isLastFactureSelected: function () {
            return this.currentFactureId() == this.maxiID;
        },
        // Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
        setContextActions: function () {

            // Si on n'est pas sur la dernière facture, rien n'est possible
            if (this.isLastFactureSelected() == false) {
                this.disableAllActions();
                return;
            }

            /*
            
            paramAction() {
                // code VB6
                /*
        
        Public Function GereBouton()
                    Select Case DernStatut
                        Case "DFA", "DAE"
                            cmdFactAvoir.Enabled = False
                            cmdPremImpression.Enabled = True
                            cmdDuplicata.Enabled = False
                            cmdRevision.Enabled = False
                            cmdModifier.Enabled = True
                            cmdSupprimer.Enabled = True
                            fraDonnees.Enabled = False
                            cmdValider.Enabled = False
                            cmdAnnuler.Enabled = False
                            cmdReprise.Enabled = False
                        Case "FAC", "AE"
                            cmdFactAvoir.Enabled = True
                            If DernStatut = "FAC" Then
                                cmdFactAvoir.Caption = "Demande d'avoir"
                                cmdFactAvoir.ToolTipText = "Demande d'avoir"
                            Else
                                cmdFactAvoir.Caption = "Dem. d'annul. d'AE"
                                cmdFactAvoir.ToolTipText = "Demande d'annulation d'Appel d'échéance"
                            End If
                            cmdPremImpression.Enabled = bRevision
                            cmdDuplicata.Enabled = True
                            cmdRevision.Enabled = True
                            cmdModifier.Enabled = False
                            cmdSupprimer.Enabled = False
                            cmdValider.Enabled = False
                            cmdAnnuler.Enabled = False
                            fraDonnees.Enabled = False
                            cmdValider.Enabled = False
                            cmdAnnuler.Enabled = False
                            cmdReprise.Enabled = False
                        Case "DAA", "DAV"
                            cmdFactAvoir.Enabled = False
                            cmdPremImpression.Enabled = True
                            cmdDuplicata.Enabled = False
                            cmdRevision.Enabled = False
                            cmdModifier.Enabled = False
                            cmdSupprimer.Enabled = True
                            fraDonnees.Enabled = False
                            cmdValider.Enabled = False
                            cmdAnnuler.Enabled = False
                            cmdReprise.Enabled = False
                        Case "AAE", "AVO"
                            cmdFactAvoir.Enabled = True
                            If FeuilleAppelante.txtTypeRemu = STI_FACTURE Then
                                cmdFactAvoir.Caption = "Demande de facture"
                                cmdFactAvoir.ToolTipText = "Demande de facture"
                            Else
                                cmdFactAvoir.Caption = "Dem. d'AE"
                                cmdFactAvoir.ToolTipText = "Dem. d'AE"
                            End If
                            cmdPremImpression.Enabled = bRevision
                            cmdDuplicata.Enabled = True
                            cmdRevision.Enabled = True
                            cmdModifier.Enabled = False
                            cmdSupprimer.Enabled = False
                            fraDonnees.Enabled = False
                            cmdValider.Enabled = False
                            cmdAnnuler.Enabled = False
                            cmdReprise.Enabled = False
                        Case ""
                            cmdFactAvoir.Enabled = True
                            If FeuilleAppelante.txtTypeRemu = STI_FACTURE Then
                                cmdFactAvoir.Caption = "Demande de facture"
                                    cmdFactAvoir.ToolTipText = "Demande de facture"
                            Else
                                cmdFactAvoir.Caption = "Dem. d'AE"
                                cmdFactAvoir.ToolTipText = "Dem. d'AE"
                            End If
                            cmdPremImpression.Enabled = False
                            cmdDuplicata.Enabled = False
                            cmdRevision.Enabled = False
                            cmdModifier.Enabled = False
                            cmdSupprimer.Enabled = False
                            fraDonnees.Enabled = False
                            cmdValider.Enabled = False
                            cmdAnnuler.Enabled = False
                            cmdReprise.Enabled = True
                    End Select
                    If FeuilleAppelante.Action = 2 Then
                        cmdFactAvoir.Enabled = False
                        cmdPremImpression.Enabled = False
                        cmdDuplicata.Enabled = False
                        cmdRevision.Enabled = False
                        cmdModifier.Enabled = False
                        cmdSupprimer.Enabled = False
                        fraDonnees.Enabled = False
                        cmdValider.Enabled = False
                        cmdAnnuler.Enabled = False
                    End If
                    
            If frmSaisieEcheance.cboTypeRemu = "Droits d'auteur" And cmdDuplicata.Enabled = True Then
                NDA.Enabled = True
            Else
                NDA.Enabled = False
            End If
        
        End Function
        
        
                */
            this.toolbar.btnFermer.enable(true);
            /*
         Case "DFA", "DAE"
                            cmdFactAvoir.Enabled = False
                            cmdPremImpression.Enabled = True
                            cmdDuplicata.Enabled = False
                            cmdRevision.Enabled = False
                            cmdModifier.Enabled = True
                            cmdSupprimer.Enabled = True
                            cmdReprise.Enabled = False
            */

            // En cas de création, désactiver les boutons de la toolbar
            switch (this.dernStatutFact) {
                case "DFA":
                case "DAE":
                    this.toolbar.btnFactDemandeFacturation.enable(false);
                    this.toolbar.btnFactImpression.enable(true);
                    this.toolbar.btnFactDuplicata.enable(false);
                    this.toolbar.btnFactNDA.enable(false);
                    this.toolbar.btnFactRevision.enable(false);
                    this.toolbar.btnModifier.enable(true);
                    this.toolbar.btnSupprimer.enable(true);
                    this.toolbar.btnFactReprise.enable(false);
                    break;
                    /*
                        Case "FAC", "AE"
                            cmdFactAvoir.Enabled = True
                            If DernStatut = "FAC" Then
                                cmdFactAvoir.Caption = "Demande d'avoir"
                                cmdFactAvoir.ToolTipText = "Demande d'avoir"
                            Else
                                cmdFactAvoir.Caption = "Dem. d'annul. d'AE"
                                cmdFactAvoir.ToolTipText = "Demande d'annulation d'Appel d'échéance"
                            End If
                            cmdPremImpression.Enabled = bRevision
                            cmdDuplicata.Enabled = True
                            cmdRevision.Enabled = True
                            cmdModifier.Enabled = False
                            cmdSupprimer.Enabled = False
                            cmdReprise.Enabled = False
                    */
                case "FAC":
                case "AE":
                    this.toolbar.btnFactDemandeFacturation.enable(true);
                    if (this.dernStatutFact == "FAC") {
                        this.toolbar.ElemFactDemandeFacturation.text("Demande d'avoir");
                    } else {
                        this.toolbar.ElemFactDemandeFacturation.text("Dem. d'annul. d'AE");
                    }
                    this.toolbar.btnFactImpression.enable(this.bFactureRevision);
                    this.toolbar.btnFactDuplicata.enable(true);
                    this.toolbar.btnFactNDA.enable(this.echeanceItem.TYPE_REMU_CODE == "DA"); // "Droits d'auteur"
                    this.toolbar.btnFactRevision.enable(true);
                    this.toolbar.btnModifier.enable(false);
                    this.toolbar.btnSupprimer.enable(false);
                    this.toolbar.btnFactReprise.enable(false);
                    break;
                    /*
                        Case "DAA", "DAV"
                            cmdFactAvoir.Enabled = False
                            cmdPremImpression.Enabled = True
                            cmdDuplicata.Enabled = False
                            cmdRevision.Enabled = False
                            cmdModifier.Enabled = False
                            cmdSupprimer.Enabled = True
                            cmdReprise.Enabled = False
                */
                case "DAA":
                case "DAV":
                    this.toolbar.btnFactDemandeFacturation.enable(false);
                    this.toolbar.btnFactImpression.enable(true);
                    this.toolbar.btnFactDuplicata.enable(false);
                    this.toolbar.btnFactNDA.enable(false);
                    this.toolbar.btnFactRevision.enable(false);
                    this.toolbar.btnModifier.enable(false);
                    this.toolbar.btnSupprimer.enable(true);
                    this.toolbar.btnFactReprise.enable(false);
                    break;
                    /*
               Case "AAE", "AVO"
                            cmdFactAvoir.Enabled = True
                            If FeuilleAppelante.txtTypeRemu = STI_FACTURE Then
                                cmdFactAvoir.Caption = "Demande de facture"
                                cmdFactAvoir.ToolTipText = "Demande de facture"
                            Else
                                cmdFactAvoir.Caption = "Dem. d'AE"
                                cmdFactAvoir.ToolTipText = "Dem. d'AE"
                            End If
                            cmdPremImpression.Enabled = bRevision
                            cmdDuplicata.Enabled = True
                            cmdRevision.Enabled = True
                            cmdModifier.Enabled = False
                            cmdSupprimer.Enabled = False
                            cmdReprise.Enabled = False
                    */
                case "AAE":
                case "AVO":
                    this.toolbar.btnFactDemandeFacturation.enable(true);
                    if (this.dernStatutFact == "FAC") {
                        this.toolbar.ElemFactDemandeFacturation.text("Demande de facture");
                    } else {
                        this.toolbar.ElemFactDemandeFacturation.text("Dem. d'AE");
                    }
                    this.toolbar.btnFactImpression.enable(this.bFactureRevision);
                    this.toolbar.btnFactDuplicata.enable(true);
                    this.toolbar.btnFactNDA.enable(this.echeanceItem.TYPE_REMU_CODE == "DA"); // "Droits d'auteur"
                    this.toolbar.btnFactRevision.enable(true);
                    this.toolbar.btnModifier.enable(false);
                    this.toolbar.btnSupprimer.enable(false);
                    this.toolbar.btnFactReprise.enable(false);
                    break;
                case "":
                default:
                    /*
                    cmdFactAvoir.Enabled = True
                    If FeuilleAppelante.txtTypeRemu = STI_FACTURE Then
                    cmdFactAvoir.Caption = "Demande de facture"
                    cmdFactAvoir.ToolTipText = "Demande de facture"
                    Else
                    cmdFactAvoir.Caption = "Dem. d'AE"
                    cmdFactAvoir.ToolTipText = "Dem. d'AE"
                    End If
                    cmdPremImpression.Enabled = False
                    cmdDuplicata.Enabled = False
                    cmdRevision.Enabled = False
                    cmdModifier.Enabled = False
                    cmdSupprimer.Enabled = False
                    cmdReprise.Enabled = True
        
                    */
                    this.toolbar.btnFactDemandeFacturation.enable(true);
                    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/445
                    //   If FeuilleAppelante.txtTypeRemu = STI_FACTURE Then
                    // vb : txtTypeRemu --> web ECHE_TALE_TYPE_FACT (cshtml) 
                    if (viewModelEcheance.ECHE_TALE_TYPE_FACT == "FAC") {
                        this.toolbar.ElemFactDemandeFacturation.text("Demande de facture");
                    } else {
                        this.toolbar.ElemFactDemandeFacturation.text("Dem. d'AE");
                    }
                    this.toolbar.btnFactImpression.enable(false);
                    this.toolbar.btnFactDuplicata.enable(false);
                    this.toolbar.btnFactNDA.enable(false);
                    this.toolbar.btnFactRevision.enable(false);
                    this.toolbar.btnModifier.enable(false);
                    this.toolbar.btnSupprimer.enable(false);
                    this.toolbar.btnFactReprise.enable(true);
                    break;
            }
            /*
            If frmSaisieEcheance.cboTypeRemu = "Droits d'auteur" And cmdDuplicata.Enabled = True Then
                NDA.Enabled = True
            Else
                NDA.Enabled = False
            End If
            */ // --> c'est fait dans le switch en haut
        },
        disableAllActions: function () {
            this.toolbar.btnFactDemandeFacturation.enable(false);
            this.toolbar.btnFactImpression.enable(false);
            this.toolbar.btnFactDuplicata.enable(false);
            this.toolbar.btnFactNDA.enable(false);
            this.toolbar.btnFactRevision.enable(false);
            this.toolbar.btnModifier.enable(false);
            this.toolbar.btnSupprimer.enable(false);
            this.toolbar.btnFactReprise.enable(false);
        },

    };
    return ctx;
}

function SelectFactureTalent(e) {
    //MCA : 23/03/2018 =>  bug en cas click sur le bouton annuler 

    /*Uncaught TypeError: Cannot read property 'sender' of undefined
    at SelectFactureTalent
    */
    //let grid = e.sender;
    let grid = getKendoGrid(gridFactureTalentName);
    var model = gridFactureTalentCtx.grid().dataItem(grid.select());
    // Actions possible uniquement sur la dernière facture
    // Dernier ID de facture (c'est à dire la dernière facture créée).
    /*
                    If mshfFacture.TextMatrix(mshfFacture.RowSel, 0) <> MaxiID Then
                    cmdFactAvoir.Enabled = False
                    cmdModifier.Enabled = False
                    cmdSupprimer.Enabled = False
                    cmdRevision.Enabled = False
                    cmdDuplicata.Enabled = False 'True ATTENTION le passage à true, peut engendrer des bugs bien vicieux PAD le 10/02/2011
                    cmdPremImpression.Enabled = False
                    NDA.Enabled = False
                Else
                    Call GereBouton
                End If
            End If
        End If
    */
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_FactureTalent(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelFactureTalent.set("isEditable", false);
    //Appeler la gestion de l'écran
    viewModelFactureTalent.paramEcran();
    // Gestion des boutons Toobar de la Grid
    gridFactureTalentCtx.setContextActions();
    // Rendre visible la zone détails
    $("div#factureTalentDetail").fadeIn();
}

function fnModifierFactureTalent() {
    // Sélection obligatoire d'une ligne
    let idFactureTalent = gridFactureTalentCtx.currentFactureId();
    if (idFactureTalent == null)
        return;
    // Le viewModel devient éditable
    viewModelFactureTalent.set("isEditable", true);
    //Appeler la gestion de l'écran
    viewModelFactureTalent.paramEcran();
    /*
Private Sub cmdModifier_Click()

    On Error GoTo cmdModifier_Click_Err
    Call LabelStatus("", Me)
    fraDonnees.Caption = fraDonnees.Tag & " - Modification"
    taModeIntervention = tacModification
    Select Case DernStatut
        Case STI_DEMANDE_FACTURE
            MonAction = ModificationDemandeFacture
        Case STI_DEMANDE_AVOIR
            MonAction = ModificationDemandeAvoir
        Case STI_DEMANDE_ANNULATION_APPEL_ECHEANCE
            MonAction = ModificationDemandeAnnulationAppEche
        Case STI_DEMANDE_APPEL_ECHEANCE
            MonAction = ModificationDemandeAppEche

    */
    // Définir l'action à faire en fonction du dernier statut
    switch (gridFactureTalentCtx.dernStatutFact) {
        case "FAC":
        case "DFA":
            viewModelFactureTalent.set("FactureAction", "ModificationDemandeFacture");
            break;
        case "AVO":
            viewModelFactureTalent.set("FactureAction", "ModificationDemandeAvoir");
            break;
        case "DAA":
            viewModelFactureTalent.set("FactureAction", "ModificationDemandeAnnulationAppEche");
            break;
        case "DAE":
            viewModelFactureTalent.set("FactureAction", "ModificationDemandeAppEche");
            break;
    }

    // Désactiver les boutons Toobar de la Grid
    gridFactureTalentCtx.disableAllActions();
    //Appeler la gestion de l'écran
    viewModelFactureTalent.paramEcran();
    // Rendre visible la zone détails
    $("div#factureTalentDetail").fadeIn();

}

function fnFactDemandeFacturationFactureTalent(confirme) {
    // Demande d'avoir / d'annulation d'appel d'échéance : enregistrée immédiatement côté serveur
    let libelleDemande = gridFactureTalentCtx && gridFactureTalentCtx.toolbar && gridFactureTalentCtx.toolbar.ElemFactDemandeFacturation
        ? $.trim(gridFactureTalentCtx.toolbar.ElemFactDemandeFacturation.text()) : "";
    if (confirme !== true && /avoir|annul/i.test(libelleDemande)) {
        let estAvoir = /avoir/i.test(libelleDemande);
        // Même règle que le serveur (ControleCreate_FactureTalent) : inutile de demander confirmation si la demande sera refusée
        let cumulRegle = gridFactureTalentCtx.echeanceItem ? parseFloat(gridFactureTalentCtx.echeanceItem.ECHE_TALE_CUMU) : 0;
        if (cumulRegle && !isNaN(cumulRegle)) {
            showDialogOk("<div class=\"gdm-confirm\"><div class=\"gdm-confirm-titre\"><i class=\"fa fa-ban\"></i> "
                + (estAvoir ? "Avoir impossible" : "Annulation d&#39;appel d&#39;échéance impossible") + "</div>"
                + "<div>Des règlements ont déjà été effectués sur cette échéance (" + kendo.htmlEncode(fnConfirmMontant(cumulRegle)) + ").</div>"
                + "<div class=\"gdm-confirm-consequence\">Il faut d&#39;abord annuler ces règlements.</div></div>");
            return;
        }
        fnConfirmerIrreversible({
            titre: estAvoir ? "Créer une demande d'avoir" : "Créer une demande d'annulation d'appel d'échéance",
            lignes: [
                ["Échéance", gridFactureTalentCtx.echeanceItem ? gridFactureTalentCtx.echeanceItem.ECHE_ID : null],
                ["Facture concernée", viewModelFactureTalent ? viewModelFactureTalent.FARE_NUME : null],
                ["Montant TTC", viewModelFactureTalent ? fnConfirmMontant(viewModelFactureTalent.FARE_MONT_TTC) : null]
            ],
            consequence: estAvoir
                ? "La demande d'avoir est enregistrée tout de suite et annulera la facture une fois imprimée."
                : "La demande d'annulation est enregistrée tout de suite et annulera l'appel d'échéance une fois imprimée."
        }, function () { fnFactDemandeFacturationFactureTalent(true); });
        return;
    }
    setElemProgress("factureTalentList", true);;
    $.post({
        url: urlFactureTalentCreate,
        data: gridFactureTalentCtx.echeanceItem,
        success: function (response) {
            setElemProgress("factureTalentList", false);
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                let dataItem = response.factureItem;
                //dataItemFactureTalent.IsNewFactureTalent = true; // çà sert à rien vien déjà à true depuis le C#
                // isEditable a été définie dans la couche serveur, ne rien faire ici
                // car en mode CreationDemandeAvoir et CreationDemandeAnnulationAppEche
                // on sauvegarde à la volée
                // viewModelEcheance.set("isEditable", true);
                switch (dataItem.FactureActionTitle) {
                    // On binde l'objet reçu du serveur  sur l'html
                    // les boutons Valider et Annuler seront dans ce cas actifs
                    // Binding MVVM
                    // Dans ce cas, le click sur Valider de la part de l'utilisateur est requis
                    case "CreationDemandeFact":
                    case "CreationDemandeAppEche":
                        viewModelContext.bindViewModel_FactureTalent(dataItem);
                        // Désactiver les boutons Toobar de la Grid
                        gridFactureTalentCtx.disableAllActions();
                        //Appeler la gestion de l'écran
                        viewModelFactureTalent.paramEcran();
                        $("div#factureTalentDetail").fadeIn()
                        break;

                    case "CreationDemandeAvoir":
                    case "CreationDemandeAnnulationAppEche":
                        /*
                                       If DernStatut = STI_DEMANDE_AVOIR Then
                                           MsgBox "Demande d'avoir effectuée."
                                       Else
                                           MsgBox "Demande d'annulation d'échéance effectuée."
                                       End If
                                    */
                        if (gridFactureTalentCtx.dernStatutFact == "DAV") {
                            DataSaved("Demande d'avoir effectuée.");
                        } else {
                            DataSaved("Demande d'annulation d'échéance effectuée.");
                        }
                        // Si on est sur du  isEditable false, qui vient du serveur
                        // Typiquement quand l'opération est CreationDemandeAvoir
                        // ou CreationDemandeAnnulationAppEche
                        // la sauvegarde de la nouvelle facture s'est faite à la volée côté
                        // serveur \Ngdm.App.Business\Comptabilite\ServiceFactureTalent.cs
                        // dans ce cas il faut simplement rafraîchir la grille
                        RefreshGrid("GridFactureTalent");
                        break;
                }
            }
        }
    });
}

function fnFactNDAFactureTalent() {
    //si viewModelFactureTalent n'est pas pret (pas encore chargé)
    if (!viewModelFactureTalent) {
        return
    }
    let item = viewModelFactureTalent.getJSON();
    setElemProgress("factureTalentList", true);
    $.post({
        url: urlFactureNDA,
        data: item,
        success: function (response) {
            setElemProgress("factureTalentList", false);
            fnShowDialogReport('ndafacture', 2, response);
        }
    });
}

function fnFactRepriseFactureTalent() {
    setElemProgress("factureTalentList", true)
    $.post({
        url: urlFactureTalentReprise,
        data: { idEcheance: viewModelEcheance.ECHE_ID },
        success: function (response) {
            setElemProgress("factureTalentList", false)
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                let dataItem = response.factureItem;
                viewModelContext.bindViewModel_FactureTalent(dataItem);
                viewModelFactureTalent.set("isEditable", true);
                viewModelFactureTalent.set("isModeReprise", true);
                $("div#factureTalentDetail").fadeIn();
                //Appeler la gestion de l'écran
                viewModelFactureTalent.paramEcran();
                // Désactiver les boutons Toobar de la Grid
                gridFactureTalentCtx.disableAllActions();
            }
        }
    });
}

function fnFactImpressionFactureTalent(confirme) {
    // AFA 21/08/2017
    // parfois viewModelFactureTalent est null (si aucune ligne de la gride n'est selectionnée)
    // donc pour ne pas avoir une erreur dans la console 
    // il faut ajouter ce test

    if (!viewModelFactureTalent)
        return
    // Première impression = attribution définitive du numéro de facture : confirmation
    if (confirme !== true && !viewModelFactureTalent.FARE_NUME) {
        // Vérifications (montant, adresse du payeur, RIB, TVA) affichées dans la confirmation
        fnControlesFacture(typeof urlFactureTalentControles !== "undefined" ? urlFactureTalentControles : null,
            viewModelFactureTalent.FARE_ID, function (controles) {
            fnConfirmerIrreversible({
                controles: controles,
                titre: "Imprimer et numéroter la facture talent",
                lignes: [
                    ["Échéance", viewModelEcheance ? viewModelEcheance.ECHE_ID : null],
                    ["Montant TTC", fnConfirmMontant(viewModelFactureTalent.FARE_MONT_TTC)]
                ],
                consequence: "Un numéro de facture définitif va être attribué. Il ne pourra plus être modifié ni supprimé : "
                    + "seule une demande d'avoir (ou d'annulation d'appel d'échéance) permettra ensuite de l'annuler."
            }, function () { fnFactImpressionFactureTalent(true); });
        });
        return;
    }
    let currentSelectionId = viewModelFactureTalent.FARE_ID;
    setElemProgress("factureTalentDetail", true);
    $.post({
        url: urlFactureTalentPreImpremer,
        data: viewModelFactureTalent.getJSON(),
        success: function (response) {
            setElemProgress("factureTalentDetail", false);
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                viewModelFactureTalent.set('FARE_NUME', response.data.FARE_NUME);
                viewModelFactureTalent.set('FARE_STAT', response.data.FARE_STAT);
                viewModelFactureTalent.set('FARE_NOMB_RAPP', response.data.FARE_NOMB_RAPP);
                viewModelFactureTalent.set('FactureAction', response.data.FactureAction);
                viewModelFactureTalent.set('FARE_DATE_EDIT', response.data.FARE_DATE_EDIT);
                // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                // faire une sélection de dataRow une fois la grille chargée
                RefreshGridWithArgs("GridFactureTalent", "SelectDataRowOnLoad", "FARE_ID", currentSelectionId);
                DataSaved("La facture talent a été correctement imprimée. Chargement en cours de l'édition ...");
                viewModelFactureTalent.impressionFactureTalent();



            }
        }
    });
}

function fnFactDuplicataFactureTalent() {
    // AFA 21/08/2017
    // parfois viewModelFactureTalent est null (si aucune ligne de la gride n'est selectionnée)
    // donc pour ne pas avoir une erreur dans la console 
    // il faut ajouter ce test

    if (!viewModelFactureTalent)
        return
    viewModelFactureTalent.duplicataFactureTalent();
}

function fnFactRevisionFactureTalent() {
    // AFA 08/08/2017
    // parfois viewModelFactureTalent est null (si aucune ligne de la gride n'est selectionnée)
    // donc pour ne pas avoir une erreur dans la console 
    // il faut ajouter ce test

    if (!viewModelFactureTalent)
        return
    // Désactiver les boutons Toobar de la Grid
    gridFactureTalentCtx.disableAllActions();


    // Définir l'action à faire en fonction du dernier statut
    switch (gridFactureTalentCtx.dernStatutFact) {
        case "FAC":
            viewModelFactureTalent.set("FactureAction", "RevisionFacture");
            break;
        case "AE":
            viewModelFactureTalent.set("FactureAction", "RevisionAppEche");
            break;
        case "AVO":
            viewModelFactureTalent.set("FactureAction", "RevisionAvoirTalent");
            break;
        case "AAE":
            viewModelFactureTalent.set("FactureAction", "RevisionAnnuAppelEche");
            break;
    }
    // Le viewModel devient éditable
    viewModelFactureTalent.set("isEditable", true);

    //Appeler la gestion de l'écran
    viewModelFactureTalent.paramEcran();

    viewModelFactureTalent.set("isRetenueALaSourceEnabled", false);
    viewModelFactureTalent.set("isCotMaladieMajoreeEnabled", false);
    viewModelFactureTalent.set("isSelectTiersPayeurEnabled", false);
    viewModelFactureTalent.set("isSelectAyantDroitEnabled", false);

    viewModelFactureTalent.set("bFactureRevision", true);
    //  gridFactureTalentCtx.bFactureRevision = true;
}

function fnSupprimerFactureTalent() {

    // AFA 08/08/2017
    // parfois viewModelFactureTalent est null 
    // donc pour ne pas avoir une erreur dans la console 
    // il faut ajouter ce test

    if (!viewModelFactureTalent)
        return

    setElemProgress("factureTalentDetail", true);
    $.post({
        url: urlFactureTalentBeforeDestroy,
        data: viewModelFactureTalent.getJSON(),
        success: function (response) {
            setElemProgress("factureTalentDetail", false);
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                fnConfirmerIrreversible({
                    titre: "Supprimer la facture talent",
                    lignes: [
                        ["N° de facture", viewModelFactureTalent.FARE_NUME || "(non numérotée)"],
                        ["Montant TTC", fnConfirmMontant(viewModelFactureTalent.FARE_MONT_TTC)]
                    ],
                    consequence: "La facture sera supprimée définitivement."
                }, function () { fnSupprimerFactureTalent_CallBack(true); });
            }
        }
    });
}
function fnSupprimerFactureTalent_CallBack(reponse) {
    if (reponse == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    setElemProgress("factureTalentDetail", true);
    $.post({
        url: urlFactureTalentDestroy,
        data: viewModelFactureTalent.getJSON(),
        success: function (response) {
            setElemProgress("factureTalentDetail", false);
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("GridFactureTalent");
                // AFA 08/08/2017
                // la partie detail doit etre tj visible 
                //$('#factureTalentView').hide();
            }
        }
    });
}
function fnFermerFactureTalent(listMode) {
    if (viewModelFactureTalent) { //http://nbconseil-helpdesk.com/cockpit/tickets/edit/468
        viewModelEcheance.set("ECHE_FARE_STAT", viewModelFactureTalent.FARE_STAT);
        //MCA 19/06/2018
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/501
        // MCA : 26/06/2018 
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/537
        viewModelEcheance.set('isMontantBrutEnabled', viewModelEcheance.isEcheanceTalentNONFacturee());
    }
    if (!listMode)
        navigationContext.closeKendoWindow();
}

function saveFactureTalentData(rules) {
    viewModelFactureTalent.save(rules);
    //http://nbconseil-helpdesk.com/cockpit/tickets/edit/644
    //gridFactureTalentCtx.bFactureRevision = false;
    viewModelFactureTalent.set("isTvaEditable", false);
}


function editFactureTalent(resultText) {
    if (resultText == "gdm2018") {
        viewModelFactureTalent.set("isTvaEditable", true);
        viewModelFactureTalent.set("isEditable", true);
        viewModelFactureTalent.set("FactureAction", "CorrectionEcheance");
    } else {
        showOkMessage("invalid password!");
    }
}