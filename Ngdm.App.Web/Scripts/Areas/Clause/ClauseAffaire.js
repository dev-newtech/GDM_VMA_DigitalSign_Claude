
//***********************************************************************************************
// ************************    Crée une nouvelle instance de la clause  ******************************
//***********************************************************************************************

// Crée une nouvelle instance de la clause
function newClause(vmAffaire) {
    let item = {
        //CLAU_ID: null,
        AFFA_ID: vmAffaire.AFFA_ID,
        SOCI_CODE: currentUserProfile.SOCI_CODE,
        OEUV_ID: vmAffaire.OEUV_ID,
        STCL_CODE: null,
        TYCT_CODE: null,
        STCO_CODE: null,
        CPTR_ID: viewModelClause.CPTR_ID,
        TYPE_REMU_CODE: null,
        CLAU_DESI: null,
        CLAU_REGL_AUTO: 'N',
        CLAU_SEU1: null,
        CLAU_SEU2: null,
        CLAU_SEU3: null,
        CLAU_SEU4: null,
        CLAU_SEU5: null,
        CLAU_SEU6: null,
        CLAU_SEU7: null,
        CLAU_SEU8: null,
        CLAU_MON1: null,
        CLAU_MON2: null,
        CLAU_MON3: null,
        CLAU_MON4: null,
        CLAU_MON5: null,
        CLAU_MON6: null,
        CLAU_MON7: null,
        CLAU_MON8: null,
        CLAU_VUN1: null,
        CLAU_VUN2: null,
        CLAU_VUN3: null,
        CLAU_VUN4: null,
        CLAU_VUN5: null,
        CLAU_VUN6: null,
        CLAU_VUN7: null,
        CLAU_VUN8: null,
        CLAU_TEXT: "",
        CLAU_DATE_EFFE: null,
        CLAU_DATE_TERM: null,
        CLAU_COMM_TERM: "",
        CLAU_DECO_RANG: null,
        CLAU_DECO_DATE: null,
        CLAU_DECO_NOMB: null,
        CLAU_DECO_BASE: null,
        CLAU_DECO_REFE: null,
        CLAU_DECO_BENE: null,
        CLAU_DECO_REMU_APPE: null,
        CLAU_DECO_REMU_TALE: null,
        CLAU_DECO_COMM_APPE: null,
        CLAU_DECO_COMM_MONT: null,

        CLAU_OPER_CODE: currentUserProfile.UserLogin,
        CLAU_DATE_CREA: new Date(),
        CLAU_DATE_MODI: new Date(),

        IsNewClause: true
    }
    return item;
}

//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridClauseAffaire ********************************
// ************************    se déclenche au chargement
//**********************************************************************************************************
function fnSetClauseAffaireGrid(e) {

    // Affichage initial des boutons toolbar de la grid clauseDetails
    setGridClauseAffaireToolbar("READ")
}

// Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
function setGridClauseAffaireToolbar(mode) {

    let btnAjouter = GridToolbarBtnAction("GridClauseAffaire", "Ajouter");
    let btnSupprimer = GridToolbarBtnAction("GridClauseAffaire", "Supprimer");
    let btnModifier = GridToolbarBtnAction("GridClauseAffaire", "Modifier");
    let btnDecompte = GridToolbarBtnAction("GridClauseAffaire", "Decompte");
    let btnCumuls = GridToolbarBtnAction("GridClauseAffaire", "Cumuls");

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if (btnAjouter)
                btnAjouter.enable(true);
            btnSupprimer.enable(true);
            btnModifier.enable(true);
            btnDecompte.enable(true);
            btnCumuls.enable(true);
            break;
        case "ADD":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnDecompte.enable(false);
            btnCumuls.enable(false);
            break;
        case "UPDATE":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnDecompte.enable(false);
            btnCumuls.enable(false);
            break;
    }
}


function SelectClauseAffaire(e) {
    let grid = $("#GridClauseAffaire").data("kendoGrid");
    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_Clause(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelClause.set("isEditable", false);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridClauseAffaireToolbar("READ");
    // Rendre visible la zone détails
    $("div#clauseAffaireDetail").fadeIn();


}

function fnAjouterClauseAffaire() {
    // Récupérer l'affaire en cours
    let affaireItem = currentDataItem("GridAffaire");
    if (affaireItem == null)
        return;
    if (affaireItem.AFFA_CLAU_PCTG != "O" ||
        affaireItem.AFFA_VALI != "O" ||
        affaireItem.OEUV_ID == null) {
        let msgError = "Les conditions pour qu'une clause puisse être créée sont :</br>";
        msgError += "- L'affaire doit être validée.</br>"
        msgError += "- L'affaire ne doit pas être terminée.</br>"
        msgError += "- L'affaire doit gérer une oeuvre.</br>"
        msgError += "- L'affaire doit gérer les clauses poucentage.</br>"
        showDialogOk(msgError)

        return
    }
    else {
        // Créer une nouvelle instance de clause
        let model = newClause(affaireItem);
        // Binding MVVM
        viewModelContext.bindViewModel_Clause(model);
        //récupérer les données
        viewModelClause.set('CLAU_DATE_EFFE', affaireItem.OEUV_DATE_SORT);
        viewModelClause.set('AFFA_TERM_DATE', affaireItem.AFFA_TERM_DATE);
        //cboStatut = STI_STATUT_CLAUSE_EN_COURS
        viewModelClause.set('STCL_CODE', 'COU');

        viewModelClause.set('AFFA_TERM_TEXT', affaireItem.AFFA_TERM_TEXT);
        // Le viewModel devient éditable
        viewModelClause.set("isEditable", true);
        viewModelClause.set('AFFA_TALE_NOM', affaireItem.AFFA_TALE_NOM);
        viewModelClause.set('AFFA_ID', affaireItem.AFFA_ID);
        // Gestion des boutons Toobar de la GridCompteurDetail
        setGridClauseAffaireToolbar("ADD");
        // Rendre visible la zone détails
        $("div#clauseAffaireDetail").fadeIn();
        scrollToDiv("clauseAffaireDetail");
        // scroller au début de la liste
        let grid = $("#GridClauseAffaire").data("kendoGrid");
        grid.content.scrollTop(grid.tbody.height());

    }
}
function fnModifierClauseAffaire() {
    // Sélection obligatoire d'une ligne
    let idClause = currentDataField("GridClauseAffaire", "CLAU_ID");
    if (idClause == null)
        return;
    // Le viewModel devient éditable
    viewModelClause.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridClauseAffaireToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#clauseAffaireDetail").fadeIn();
    scrollToDiv("clauseAffaireDetail");
}

function fnSupprimerClauseAffaire() {
    $.post({
        url: urlClauseAffaireBeforeDestroy,
        data: viewModelClause.getJSON(),
        success: function (rules) {
            if (rules && rules.length > 0) {
                // S'il y a certaines règles de validation de suppression, 
                // il faut les faire accepter toutes par l'utilisateur
                // avant de procéder à la supression
                let rulesSummary = "";
                rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                showDialogOk(rulesSummary);
                return;
            } else {
                // Si aucune règle de validation de suppression n'a été renvoyée
                // Appeler le traitement d'écriture dans la base de données
                let msgValidation = "Voulez-vous supprimer cette clause?</br>";

                if (viewModelClause.TYCT_CODE == "RES") {
                    msgValidation += "Sa suppression entrainera celle du compteur et des comptes associés.";
                }
                //probleme : suppression avant la validation du client 
                showDialogYesNo(msgValidation, fnSupprimerClauseAffaire_CallBack)
                //return;
                //DeleteClauseAffaire();
            }
        }
    });
}
function fnSupprimerClauseAffaire_CallBack(reponse) {
    if (reponse == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    ShowSpinner()
    $.post({
        url: urlClauseAffaireDestroy,
        data: viewModelClause.getJSON(),
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                DataDeleted();
                // Rafraîchir la liste
                //$('#clauseView').hide();
                $("div#clauseAffaireDetail").fadeOut();
                RefreshGrid("GridClauseAffaire");
            }
        }
    });
}

function fnDecompteClauseAffaire() {
    showListDecompte(viewModelClause);
}

function fnCumulsClauseAffaire() {
    let itemId = currentDataField("GridClauseAffaire", "CLAU_ID");
    if (itemId == null) {
        return;
    }
    showListCumulsClause(itemId);
}

function showListCumulsClause(itemId) {
    let urlDataCumul = urlClauseCumulsAffaire;
    let urlPopup = urlMvvmViewsPopupBaseUrl + "/ClauseCumuls.html";
    $.post({
        url: urlClauseCumulsAffaire,
        data: { idClause: itemId },
        success: function (response) {
            navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupCumuls', response, 'Cumuls', 760, 580, 3);
        }
    });

}
