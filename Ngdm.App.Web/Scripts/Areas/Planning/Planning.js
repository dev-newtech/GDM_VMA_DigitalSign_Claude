
// Sélection d'une ligne planning header
function OnSelectPlanning(e) {
    // Si on n'est pas en mode création
    let currentPlanning = currentDataItem("GridPlanning");
    if (currentPlanning == null)
        return;

    // Si on, est en création, pas possible d'éditer les détails
    if (currentPlanning.isNew())
        return;

    // On affiche la div de dessous
    $("div#engagementList").show();

    // On charge la liste des détails
    RefreshGrid("SubGridEngagementDetail_Planning");
}

function fnAjouterPlanning() {

}
function fnVisualiserPlanning(e) {
    FnGridPopupPreviewItem('GridPlanning')
}

function fnAjouterEngagementDetail_Planning() {

}

function fn_typl_code_planning_onchanged(e) {

    let planningTypeCode = this.value();
    switch (planningTypeCode) {
        case "AFF":  // STI_TYPE_PLANNING_AFFAIRE
            // Etat du sélecteur de l'affaire
            $("button#btnSelect_Selector_AffairePlanning").disable(false);
            // Etat des champs Input
            setInputState(true);
            break;

        case "PRO":  // STI_TYPE_PLANNING_PROJET
            //--> Les planning de type projet ne peuvent être liés à une affaire
            // Etat du sélecteur de l'affaire
            $("button#btnSelect_Selector_AffairePlanning").disable(true);
            // Etat des champs Input
            setInputState(false);
            break;

        case "EVE":
            // Etat du sélecteur de l'affaire
            $("button#btnSelect_Selector_AffairePlanning").disable(false);
            // Etat des champs Input
            setInputState(false);
            break;
    }
}

function setInputState(disabled) {
    // Etat des champs Input
    setTextAreaDisabled("textarea#PLAN_TITR", disabled);
    $("#CATE_OEUV_CODE").data("kendoDropDownList").enable(!disabled);
    setInputDisabled("input#PLAN_PROD", disabled);
    setInputDisabled("input#PLAN_REAL", disabled);
    $("#ACTI_CODE").data("kendoDropDownList").enable(!disabled);
    setInputDisabled("input#PLAN_AUTE", disabled);
    $("#CHAI_CODE").data("kendoDropDownList").enable(!disabled);
    $("#PLAN_DATE_SORT").data("kendoDatePicker").enable(!disabled);
}

// Quand on edite un master item ( c'e'st à dire planning)
function OnCustomEditPopupGridItem_Planning(dataItem, e) {
    // SST  / YTR 16/04/18
    // Désactiver le selector affaire en mode Visualiser
    if (dataItem.isEditable == false) {
        setButtonDisabled("#btnSelect_Selector_AffairePlanning", true);
    }
    if (dataItem.isNew()) {
        // Si on, est en création, pas possible d'éditer les détails
        // On cache la div de dessous
        $("div#engagementList").hide();
    } else if (dataItem.isEditable && DroitModifPlanning(dataItem)) {
        if (currentUserProfile.UserLogin != dataItem.PLAN_OPER_CODE) {
            // Récupérer la popup d'edition
            let editWindowElement = $(e.container);
            let editWindow = editWindowElement.data("kendoWindow");
            // Cacher la popup d'édition
            editWindowElement.parent().hide();
            // Message de confirmation
            let msgConfirmUpdate = kendo.format("Ce n'est pas vous qui avez créé cette fiche planning.\nCette fiche appartenant à \"{0}\".\nVoulez-vous vraiment la modifier ?  ", dataItem.PLAN_OPER_CODE);
            showDialogYesNo(msgConfirmUpdate, OnCustomEditPopupGridItem_Planning_Callback, editWindowElement.parent());
        }
    }
}
function OnCustomEditPopupGridItem_Planning_Callback(userResponse, editWindowPopup) {
    if (userResponse == false) { // L'utilisateur a répondu par "NON"
        // Message d'avertissement
        showDialogOk("Cette fiche n'est modifiable que par les engagements de l'affaire.");
    } else { // L'utilisateur a répondu par "OUI"
        // Reset de la visibilité de la popup
        editWindowPopup.show();
    }
}

function deletePlanning(e) {
    e.preventDefault(); //prevent page scroll reset
    var tr = $(e.target).closest("tr"); //get the row for deletion
    var dataItem = this.dataItem(tr); //get the row data so it can be referred later
    let msgConfirmDelete = "";
    if (currentUserProfile.UserLogin != dataItem.PLAN_OPER_CODE) {
        msgConfirmDelete = kendo.format("Ce n'est pas vous qui avez créé cette fiche planning.\nCette fiche appartenant à \"{0}\".\nVoulez-vous vraiment la supprimer ?  ", dataItem.PLAN_OPER_CODE);
    } else {
        msgConfirmDelete = "Etes-vous sûr de vouloir supprimer cette fiche planning ?"
    }
    showDialogYesNo(msgConfirmDelete, deletePlanning_Callback, dataItem);
}
function deletePlanning_Callback(userResponse, dataItem) {
    if (userResponse == true) { // L'utilisateur a répondu par OUINON"
        let grid = $("#GridPlanning").data("kendoGrid");
        grid.dataSource.remove(dataItem)  //prepare a "destroy" request
        grid.dataSource.sync()  //actually send the request (might be ommited if the autoSync option is enabled in the dataSource)
    }
}

/*
Dim FeuilleAactiver As Form  ' en cas d'erreur, force l'évènement activate dans gestion_err
On Error GoTo Gestion_err
    
Dim bModif As Boolean
    
bModif = True
Screen.MousePointer = vbHourglass
    
If DroitModifPlanning Then
    If Operateur.Code <> OperateurPlanning Then
        If MsgBox("Ce n'est pas vous qui avez créé cette fiche planning (fiche appartenant à " & OperateurPlanning & "). Voulez-vous vraiment la modifier?", vbYesNo + vbInformation, App.ProductName) = vbYes Then
            bModif = True
        Else
            bModif = False
        End If
End If
If bModif Then
    Load frmPlanningTalent
    With frmPlanningTalent
        Set FeuilleAactiver = frmPlanningTalent
        strFeuilleBloquante = frmPlanningTalent.Name
        Set .FeuilleAppelante = Me
        .Action = tacModification
        AfficheBandeau frmPlanningTalent, " Engagements de  '" & szNomTalent & "'"
        FeuilleBloquante frmPlanningTalent.Name
        .IdTalent = IdTalent
        .IdPlanning = IdPlanning
        .ChargeControle
        .ChargeListe
        .Show
        .txtCommentairePlanning.SetFocus
    End With

    frmNavigation.Accessible = False
    Me.Hide
            
End If
Else
    MsgBox "Cette fiche n'est modifiable que par les engagements de l'affaire.", vbInformation, App.ProductName
    'MsgBox "Vous n'avez pas le droit de modifier cette fiche planning qui n'a pas été créée par vous (fiche appartenant à " & OperateurPlanning & ").", vbInformation, App.ProductName
End If


*/


// Quand on edite un detail item ( c'e'st à dire planning detail ou engagement )
function OnCustomEditSubGridEngagementDetail_Planning(dataItem) {
    // Il faut affecter l'id du master , c'est à dire  PLAN_ID
    if (dataItem.isNew()) {
        console.log(" dataItem.PLAN_ID before", dataItem.PLAN_ID);
        let tabContent = getCurentTabDiv();
        console.log("Récupération de ID PLANNING  - analyse tabContent", tabContent);
        if (!tabContent)
            return;
        //depuis le menu: Autre objets/Planning
        if (tabContent.length == 0) {
            dataItem.PLAN_ID = currentDataField("GridPlanning", "PLAN_ID");
            console.log(" dataItem.PLAN_ID after", dataItem.PLAN_ID);
            return;
        }
        let tabContentId = tabContent.attr("id");
        switch (tabContentId) {
            // Si on est en mode engagement de planning (Ecran master / details)
            // Cad Liste des détails planning (engagements) d'un planning (talent, Oeuvre ou agent)
            case "TabTalentPlanning":
            case "TabOeuvrePlanning":
                //case "TabAgentPlanning":
            case "TabAgentPlannings":
                dataItem.PLAN_ID = currentDataField("GridPlanning", "PLAN_ID");
                break;
                // Si on est en mode engagement d'affaire (Ecran details sans le master)
            case "TabAffaireListe":
                // Ce champ extend a été préparé au niveau de la propriété Extend AFFA_PLAN_ID dans 
                // et alimenté dans "public VMAffaire GetAffaire(decimal id)" de ServiceAffaire.cs
                dataItem.PLAN_ID = $("#AFFA_PLAN_ID").val();
        }

        console.log("Affectation de PLA_ID réussie");
        console.log(" dataItem.PLAN_ID after", dataItem.PLAN_ID);
    }
}


function DroitModifPlanning(dataItem) {
    //***********************************
    //Modification du 06/05/2004 par VRD
    //Eric décide d'autoriser la modif d'un engagement d'affaire au niveau du planning Talent
    //Modif autorisé à tout le monde
    //*******************************

    //if (dataItem.PLAN_OPER_CODE == currentUserProfile.UserLogin)
    //    return true;
    //else if (curentUserProfileType.OperateurType == "HPR")
    //    return true;
    //    //(TypePlanning = STI_PLANNING_ORIGINE_SAISIE Then
    //else if( dataItem.PLAN_ORIG == "S")
    //    return true;
    //else 
    //    return false;

    return true;


    /* Code Vb6
    Private Function DroitModifPlanning() As Boolean

    On Error GoTo Gestion_err
    
    '***********************************
    'Modification du 06/05/2004 par VRD
    'Eric décide d'autoriser la modif d'un engagement d'affaire au niveau du planning Talent
    'Modif autorisé à tout le monde
    '*******************************
    'If Operateur.Code = OperateurPlanning Or Operateur.Type = STI_HYPERVISEUR Or TypePlanning = STI_PLANNING_ORIGINE_SAISIE Then
        DroitModifPlanning = True
    'Else
    '    DroitModifPlanning = False
    'End If
    
Gestion_fin:
    On Error GoTo 0
    Err.Clear
    Exit Function
Gestion_err:
    Select Case Err.Number
        Case 0
            '
        Case Else
            MessageStatus Err.Number & ":" & Err.Description, Err.Source, vbBlack
    End Select
    Resume Gestion_fin
    Resume
End Function

    */
}

function fn_critereitemcode_plannigagent_onchanged() {
    $("#PlanningAgentList").fadeIn();
    RefreshGrid("GridPlanning");
}