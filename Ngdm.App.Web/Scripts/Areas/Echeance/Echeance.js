function DisplayData_Echeance(zone) {
    $("#TabEcheanceRetard > #echeanceRetardList").html(""); // SST le 18/04/17 pour ne pas avoir des ctrl kendo en double
    $("#TabEcheanceProduction > #echeanceProductionList").html(""); // SST le 18/04/17 pour ne pas avoir des ctrl kendo en double   
    switch (zone) {
        case "TabEcheanceProduction":
            $.get(
            url = urlEcheanceList,
            data = { listMode: "ListEcheanceEncaisses" },
            success = function (data) {

                $("div#echeanceProductionList").html(data);
            });
            break;

        case "TabEcheanceRetard":
            $.get(
            url = urlEcheanceList,
            data = { listMode: "ListEcheanceNonSoldees" },
            success = function (data) {

                $("div#echeanceRetardList").html(data);
            });
            break;

    }

}

// Region codeVb6UneEcheance
/* Region codeVb6UneEcheance
        If Not .EOF Then
            tEcheance.Id = .Fields("ECHE_ID")
            tEcheance.TalentID = .Fields("TALE_ID")
            tEcheance.ContractantId = .Fields("CONT_ID")
            tEcheance.Affaire = .Fields("AFFA_ID")
            tEcheance.OeuvreId = .Fields("OEUV_ID")
            tEcheance.Rang = .Fields("ECHE_RANG")
            tEcheance.Libelle = .Fields("ECHE_LIBE")
            tEcheance.TypeEche = .Fields("ECHE_TYPE")
            tEcheance.TypeRemu = .Fields("TYPE_REMU_CODE")
            tEcheance.DateEche = .Fields("ECHE_DATE")
            tEcheance.StatDateEche = .Fields("ECHE_DATE_STAT")
            tEcheance.Annulation = TesterNull(.Fields("ECHE_ANNU"), "N")
            tEcheance.MontEcheTot = .Fields("ECHE_MONT")
            tEcheance.StatMont = .Fields("ECHE_MONT_STAT")
            tEcheance.ModeComm = .Fields("ECHE_MODE_COMM")
            tEcheance.TauxComm = .Fields("ECHE_SPLIT_TAUX")
            tEcheance.EcheMontRemu = .Fields("ECHE_TALE_MONT")
            tEcheance.CumulEncRemu = .Fields("ECHE_TALE_CUMU")
            tEcheance.SoldeEcheRemu = .Fields("ECHE_TALE_SOLD")
            tEcheance.EcheCommRela = .Fields("ECHE_COMM_RELA")
            tEcheance.EcheTaleRelance = .Fields("ECHE_TALE_RELA")
            tEcheance.EcheRemuType = .Fields("ECHE_TALE_TYPE_FACT")
            tEcheance.EcheRemuTauxTVA = .Fields("ECHE_TALE_TAUX_TVA")
            tEcheance.EcheRemuCodeTVA = .Fields("TTVA_CODE")
            tEcheance.EcheRemuAssujeti = .Fields("ECHE_TALE_ASSU_TVA")
            tEcheance.EcheLocaFisc = .Fields("LOCA_FISC_CODE")
            tEcheance.EcheCommCodeTva = .Fields("TVA_CODE")
            tEcheance.EcheCommTauxTva = .Fields("ECHE_COMM_TAUX_TVA")
            tEcheance.EcheCommMontTva = .Fields("ECHE_COMM_MONT_TVA")
            tEcheance.EcheMontComm = .Fields("ECHE_COMM_MONT")
            tEcheance.MontEcheCommTTC = .Fields("ECHE_COMM_TTC")
            tEcheance.CumulEncComm = .Fields("ECHE_COMM_CUMU")
            tEcheance.SoldeEcheComm = .Fields("ECHE_COMM_SOLD")
            tEcheance.TiersPayeur = .Fields("ECHE_TIER_PAYR")
            tEcheance.FactCommTierPayeur = .Fields("ECHE_FACO_TIER_PAYR")
            tEcheance.FactRemuTierPayeur = .Fields("ECHE_FARE_TIER_PAYR")
            tEcheance.TiersPaye = .Fields("ECHE_TIER_PAYE")
            tEcheance.Comptable = .Fields("COMP_CODE")
            tEcheance.Agent1 = .Fields("ECHE_AGIN_COD1")
            tEcheance.Agent2 = .Fields("ECHE_AGIN_COD2")
            tEcheance.Agent3 = .Fields("ECHE_AGIN_COD3")
            tEcheance.AgentExterne = .Fields("ECHE_AGEX_CODE")
            tEcheance.Operateur = .Fields("ECHE_OPER_CODE")
            tEcheance.DateCreation = .Fields("ECHE_DATE_CREA")
            tEcheance.DateModif = .Fields("ECHE_DATE_MODI")
            
            tEcheance.FactCommCommentaire = .Fields("ECHE_FACO_COMM")
            tEcheance.FactCommRang = .Fields("ECHE_FACO_RANG")
            tEcheance.FactCommType = .Fields("ECHE_FACO_STAT")
            tEcheance.FactCommNumero = .Fields("ECHE_FACO_NUME")
            
            tEcheance.FactCommCompteVente = .Fields("ECHE_FACO_COMP_VENT")
            tEcheance.FactCommCompteTVAColl = .Fields("ECHE_FACO_COMP_TVA_COLL")
            tEcheance.FactCommCompteTVAPaye = .Fields("ECHE_FACO_COMP_TVA_PAYE")
            
            tEcheance.FactCommCommentaire = .Fields("ECHE_FACO_COMM")
            tEcheance.FactCommModeRegl = .Fields("ECHE_FACO_MODE_REGL")
            tEcheance.FactCommDateExig = .Fields("ECHE_FACO_DATE_EXIG")
            tEcheance.FactCommDateEdit = .Fields("ECHE_FACO_DATE_EDIT")
            tEcheance.FactCommDateCompta = .Fields("ECHE_FACO_DATE_COMP")
            tEcheance.FactCommModeCompta = .Fields("ECHE_FACO_MODE_COMP")
            tEcheance.FactCommDateRapp = .Fields("ECHE_FACO_DATE_RAPP")
            tEcheance.FactCommNombrRapp = .Fields("ECHE_FACO_NOMB_RAPP")
            tEcheance.FactCommComptable = .Fields("ECHE_FACO_COMP_CODE")
            
            
            tEcheance.FactRemuRang = .Fields("ECHE_FARE_RANG")
            tEcheance.FactRemuStatut = .Fields("ECHE_FARE_STAT")
            tEcheance.FactRemumontantHT = .Fields("ECHE_TALE_MONT")
            tEcheance.FactRemuCodeTva = .Fields("TTVA_CODE")
            tEcheance.FactRemuTva = .Fields("ECHE_TALE_TAUX_TVA")
            tEcheance.FactRemuMontantTva = .Fields("ECHE_FARE_MONT_TVA")
            tEcheance.FactRemuMontantTTC = .Fields("ECHE_FARE_MONT_TTC")
            tEcheance.FactRemuModeRegl = .Fields("ECHE_FARE_MODe_REGL")
            tEcheance.FactRemuDateExig = .Fields("ECHE_FARE_DATE_EXIG")
            tEcheance.FactRemuNume = .Fields("ECHE_FARE_NUME")
            tEcheance.FactRemuCsgDeductible = .Fields("ECHE_FARE_CSG_DEDU")
            tEcheance.FactRemuCsgnonDeductible = .Fields("ECHE_FARE_CSG_NON_DEDU")
            tEcheance.FactRemuRdsNonDeductible = .Fields("ECHE_FARE_RDS_NON_DEDU")
            tEcheance.FactRemuRetenueSource = .Fields("ECHE_FARE_RETE_SOUR")
            tEcheance.FactRemuCotisationMaladieMajorée = .Fields("ECHE_FARE_COTI_MALA_MAJO")
            tEcheance.FactRemuPlltSocialContribAddi = .Fields("ECHE_FARE_PLLT_SOCI_CONT_ADDI")
            tEcheance.FactRemuComptable = .Fields("ECHE_FARE_COMP_CODE")
            tEcheance.FactRemuCommentaire = .Fields("ECHE_FARE_COMM")
            tEcheance.FactRemuReference = .Fields("ECHE_FARE_REFE")
            tEcheance.FactRemuDateImpression = .Fields("ECHE_FARE_DATE_EDIT")
            tEcheance.FactRemuDateRappel = .Fields("ECHE_FARE_DATE_RAPP")
            tEcheance.FactRemuNombRapp = .Fields("ECHE_FARE_NOMB_RAPP")
        End If

*/

// Crée une nouvelle instance du Echecance
function newEchecance(idAffaire) {
    ShowSpinner();
    $.post(
         url = urlEcheanceCreate,
         data = {
             idAffaire: idAffaire
         },
         success = function (echeanceItem) {
             echeanceItem.IsNewEcheance = true;
             // Binding MVVM
             viewModelContext.bindViewModel_Echeance(echeanceItem);
             // Le viewModel devient éditable
             viewModelEcheance.set("isEditable", true);
             
             viewModelEcheance.paramEcran();
             viewModelEcheance.paramActions();
             // Gestion des boutons Toobar de la GridEchecance
             //setGridCompteurDetailToolbar("ADD");
             // Rendre visible la zone détails
             $("div#echeanceDetail").slideDown();
             // Cacher la zone liste
             $("div#echeanceListContainer").slideUp();
             // scroller au début de la liste
             let grid = $("#GridEcheance").data("kendoGrid");
             grid.content.scrollTop(grid.tbody.height());
             HideSpinner();
         });


    //Region codeVb6NewEcheance
    /* 


Public Sub ChargeControles(Identecheance As String, frm As Form)
    
    Dim l As Long
    Dim ModeComm As String
    Dim TauxComm As String
    Dim IdSubroge As String
    Dim CodeTVA  As String
    Dim TauxTVA  As String
    Dim LocaFisc As String
    Dim Nom As String
    Dim DCD As String
    Dim ResiFrance As String
    'NBA fiche 1807 initialisation a false la variable bTalentDCD
    bTalentDCD = False
    
    Screen.MousePointer = vbHourglass
    
    On Error GoTo Gestion_err
    
    ' remplit les DataCombos
    ChargeCbo cboTypeRemu, cService.ServTypeRemu(Feuille.Metier), "TYPE_REMU_CODE", "TYPE_REMU_LIBE"
    ChargeCbo cboAgentExt, cService.ServAgentExterne(CodeSociete), "AGEN_CODE", "AGEN_LIBE"
    ChargeCbo cboAgentInt1, cService.ServAgentInterne(CodeSociete), "AGEN_CODE", "AGEN_LIBE"
    ChargeCbo cboAgentInt2, cService.ServAgentInterne(CodeSociete), "AGEN_CODE", "AGEN_LIBE"
    ChargeCbo cboAgentInt3, cService.ServAgentInterne(CodeSociete), "AGEN_CODE", "AGEN_LIBE"
    tEcheance = frm.cEcheance.UneEcheance(Identecheance)
    
    CboRelanceComm.Clear
    CboRelanceComm.AddItem ""
    CboRelanceComm.AddItem STI_RELANCABLE_LIB
    CboRelanceComm.AddItem STI_NON_RELANCABLE_LIB
    CboRelanceComm.AddItem STI_DOUTEUX_LIB
    CboRelanceComm.AddItem STI_ABANDON_LIB
    CboRelanceComm.AddItem STI_LITIGE_LIB
    CboRelanceComm.ListIndex = 1
    
    cboRelanceTal.Clear
    cboRelanceTal.AddItem ""
    cboRelanceTal.AddItem STI_RELANCABLE_LIB
    cboRelanceTal.AddItem STI_NON_RELANCABLE_LIB
    cboRelanceTal.AddItem STI_DOUTEUX_LIB
    cboRelanceTal.AddItem STI_ABANDON_LIB
    cboRelanceTal.AddItem STI_LITIGE_LIB
    cboRelanceTal.ListIndex = 1
    
    If Not IsNull(tEcheance.EcheRemuCodeTVA) Then
    
        CodeTVA = tEcheance.EcheRemuCodeTVA
    End If
    If IdContractant <> "" Then
        Call FeuilleAppelante.cEcheance.RecupTvaContractant(CodeSociete, IdContractant, TauxTVA, CodeTVA, LocaFisc)
    End If
    If Action = tacCreation Then
        


        'txtLibelleTiersPayeur = FeuilleAppelante.cecheance.ContractantNom(FeuilleAppelante.IdContractant)
       

        cboCodeTVA.BoundText = CodeTVA
        TxtTauxTVAComm = TauxTVA
        
        txtLocaFisc = LocaFisc
        txtMontTvaComm = CDbl(txtMontComm) * CDbl(TesterChaineVide(TxtTauxTVAComm, "0")) / 100
        txtMontCommTTC = CDbl(txtMontTvaComm) + CDbl(txtMontComm)
        
        Call frm.cEcheance.RecupInfoAffaire(frmEcheances.IdAffaire, ModeComm, TauxComm, IdSubroge)
        
        szSubroge = IdSubroge
        
        If ModeComm = "" Then
            cboModeComm.ListIndex = -1
        Else
            Select Case ModeComm
                Case STI_MODE_COMM_INCLUSE
                    cboModeComm.Text = STI_MODE_COMM_INCLUSE_LIB
                Case STI_MODE_COMM_PLUS
                    cboModeComm.Text = STI_MODE_COMM_PLUS_LIB
                Case STI_MODE_COMM_SANS
                    cboModeComm.Text = STI_MODE_COMM_SANS_LIB
            End Select
        End If
        txtTauxComm.Text = TauxComm
        cboCompt.BoundText = frm.Comptable
        cboAgentInt1.BoundText = frm.Agen1
        cboAgentInt2.BoundText = frm.Agen2
        cboAgentInt3.BoundText = frm.Agen3
        cboAgentExt.BoundText = frm.AgenExt
    
        'txtTiersPaye = frm.IdTalent
        'Call txtTiersPaye_LostFocus
        txtTiersPayeur.Text = szSubroge
        'Call txtTiersPayeur_LostFocus
        'cboCompt.BoundText = frm.Comptable
    End If
    
    Call FeuilleAppelante.cEcheance.TalentDescription(FeuilleAppelante.IdTalent, , , , Nom, DCD, , ResiFrance)
    

    If DCD = STI_OUI Then
        If tEcheance.TiersPaye <> "" Then
            If cAyanDroit.AyantDroitIsResiFrance(tEcheance.TiersPaye) Then
                ResiFrance = "O"
            End If
        End If
        
        bTalentDCD = True
    Else
        bTalentDCD = False
    End If
    ResiFra = ResiFrance

    If ResiFra = STI_NON Then
        'NBA fiche 1785 le 17/02/2014
        cboCodeTVATalent = ""
        'txtCodeTvaTalent = ""
        txtTauxTVATalent = ""
        chkOptTVA = 0
    End If
    If FeuilleAppelante.FeuilleAppelante.Name <> "frmAffaire" Then
        cmdAffaire.Visible = True
        cmdOeuvre.Visible = True
    Else
        cmdAffaire.Visible = False
        cmdOeuvre.Visible = False
    End If
    
    sstEcheance.Tab = 0
    Screen.MousePointer = vbDefault
Gestion_fin:
    On Error GoTo 0
    Err.Clear
    Screen.MousePointer = vbDefault
Exit Sub
Gestion_err:
    Select Case Err.Number
        Case 0
            '
        Case Else
            MessageStatus Err.Number & ":" & Err.Description, Err.Source, vbBlack
    End Select
    Resume Gestion_fin
End Sub

    */
}


function fnVisualiserEcheance(e) {
    DisplayEcheance(false);
}
function fnModifierFacturerEcheance(e) {
    DisplayEcheance(true);
}

function saveEcheanceData(rules) {
    viewModelEcheance.save(rules);
}

function synchronisationAgent_CallBack(response,listAgents) {
    if (response == false) {
        return;
    }
    viewModelEcheance.synchronisationAgent_CallBack_Yes(listAgents);
}

function fnAjouterEcheance(e) {
    /* Vb6Code
        If AffaValid = STI_NON Then
            MsgBox "Impossible de créer une échéance pour une affaire non valide.", vbOKOnly + vbExclamation, App.ProductName
            cExclusion.Libere
        ElseIf AFFAIRE.AFFA_TYPE_CLOT <> "" Then
            MsgBox "Impossible de créer une échéance pour une affaire terminée (code de terminaison : " & AffaireCodeTerminaison & ").", vbOKOnly + vbExclamation, App.ProductName
            cExclusion.Libere
        Else
            bModificationEcheanceTotalite = True
            ParamEcran tacCreation
        End If
    */
    // Sélection obligatoire d'une ligne
    let affaireItem = currentDataItem("GridAffaire");
    if (affaireItem == null)
        return;

    if (affaireItem.AFFA_VALI == 'N') {
        generateWithModal("Impossible de créer une échéance pour une affaire non valide.", 'error');
        return;
    }
    if (affaireItem.AFFA_TYPE_CLOT && affaireItem.AFFA_TYPE_CLOT != '') {
        let message = kendo.format("Impossible de créer une échéance pour une affaire terminée (code de terminaison : {0}).", affaireItem.AFFA_TYPE_CLOT);
        generateWithModal(message, 'error');
        return;
    }

    //bModificationEcheanceTotalite = True


    // Créer une nouvelle instance du Echecance
    var model = newEchecance(affaireItem.AFFA_ID);
}
function fnSupprimerEcheance() {

    if(!viewModelEcheance.ECHE_FACO_STAT && !viewModelEcheance.ECHE_FARE_STAT ){
        fnConfirmerIrreversible({
            titre: "Supprimer l'échéance",
            lignes: [
                ["N° d'échéance", viewModelEcheance.ECHE_ID],
                ["Date", fnConfirmDate(viewModelEcheance.ECHE_DATE)],
                ["Montant", fnConfirmMontant(viewModelEcheance.ECHE_MONT)]
            ],
            consequence: "L'échéance sera supprimée définitivement."
        }, function () { fnSupprimerEcheance_CallBack(true); });
    }
    else{
        let msgValidation = "Impossible de supprimer une échéance qui fait l'objet d'une facture.";
        showDialogOk(msgValidation);
    }
}

function fnSupprimerEcheance_CallBack(reponse) {
    if (reponse == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    ShowSpinner()
    $.post({
        url: urlEcheanceDestroy,
        data: viewModelEcheance.getJSON(),
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("GridEcheance");
                $('#echeanceView').hide();
            }
        }
    });
}

function SelectEcheance(e) {
    //MCA 11/10/2017 : en cas du selector dans le module comptabilité
    //sous module Mvtde fond : selector numero de facture
    if (!$("#GridEcheance").data("kendoGrid")) {
        return
    }
    else {
        let grid = $("#GridEcheance").data("kendoGrid");
        var model = grid.dataItem(grid.select());
        // viewModelContext.bindViewModel_CompteurDetail(model);
        // Binding MVVM
        // SST 28/06/2017 : trés important : ne pas travailler avec le model
        // cad viewModelContext.bindViewModel_CompteurDetail(model);
        // sinon, n'importe quelle modification dans le viewModelCompteurDetail
        // par la suite déclenche à chaque fois l'event dataBind sur la grid
        // GridCompteurDetail --> Travailler donc sur un nouvel objet créé par simple copie
        let viewModel = cloneObject(model);
        viewModelContext.bindViewModel_Echeance(viewModel);
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/450
        viewModelEcheance.databind();
    }
}


function DisplayEcheance(isEditable) {
    // Sélection obligatoire d'une ligne
    let idEcheance = currentDataField("GridEcheance", "ECHE_ID");
    if (idEcheance == null)
        return;
    // Le viewModel devient éditable
    viewModelEcheance.set("isEditable", isEditable);
 //http://nbconseil-helpdesk.com/cockpit/tickets/edit/450
 viewModelEcheance.databind();
    viewModelEcheance.paramEcran();
    viewModelEcheance.paramActions();
    // Rendre visible la zone détails
    $("div#echeanceDetail").slideDown();
    // Cacher la zone liste
    $("div#echeanceListContainer").slideUp();

}

function fnFermerEcheance(e) {
    //http://nbconseil-helpdesk.com/cockpit/tickets/edit/579
    let gridName;
    if (e != null) {
         gridName = e.sender.element.attr('id');
    } else {
        gridName = "GridEcheance";
    }

    // Cacher le formulaire détail
    $("div#echeanceDetail").slideUp();
    // Montrer la liste des échéances
    $("div#echeanceListContainer").slideDown();
    RefreshGrid(gridName);
}