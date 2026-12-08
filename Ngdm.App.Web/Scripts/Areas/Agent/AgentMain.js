function GetCurrentAgent() {
    return { idAgent: currentDataField("GridAgent", "AGEN_ID") }
}

//***********************************************************************************************
// ************************    Crée une nouvelle instance de l'agent  ******************************
//***********************************************************************************************

// Crée une nouvelle instance de l'agent
function newAgent() {
    let item = {
        AGEN_ID: 0,
        AGEN_CODE: "",
        CIVI_CODE: "",
        ASSI_CODE: "",
        ASSI_COD2: null,
        AGEN_NOM: "",
        AGEN_PREN: null,
        AGEN_MAIL: null,
        AGEN_COMM: null,
        AGEN_STAT: null,
        AGEN_CLEF: null,
        AGEN_TYPE: 'I',
        AGEN_SUPP: 'N',
        AGEN_SUPP_EFFE: null,
        AGEN_OPER_CODE: currentUserProfile.UserLogin,
        AGEN_DATE_CREA: new Date(),
        AGEN_DATE_MODI: new Date(),

        IsNewAgent: true
    }
    return item;
}


//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridAgent ********************************
// ************************    se déclenche au 1er chargement
//**********************************************************************************************************
function fnSetAgentGrid(e) {
    // Affichage initial des boutons toolbar de la grid agent
    setGridAgentToolbar("READ")
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGridAgentToolbar(mode) {
    let grid = getKendoGrid("GridAgent");
    if (grid == null) {
        return;
    }

    let btnAjouter = GridToolbarBtnAction("GridAgent", "Ajouter");
    let btnSupprimer = GridToolbarBtnAction("GridAgent", "Supprimer");
    let btnModifier = GridToolbarBtnAction("GridAgent", "Modifier");
    let btnModifAgentCle = GridToolbarBtnAction("GridAgent", "ModifAgentCle");

    // Cas des selector
    if (btnAjouter != null && btnSupprimer != null && btnModifier != null && btnModifAgentCle != null) {
        // En cas de création, désactiver les boutons de la toolbar
        switch (mode) {
            case "READ":
                btnAjouter.enable(true);
                btnSupprimer.enable(true);
                btnModifier.enable(true);
                btnModifAgentCle.enable(true);
                break;
            case "ADD":
                btnAjouter.enable(false);
                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnModifAgentCle.enable(false);
                break;
            case "UPDATE":
                btnAjouter.enable(false);
                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnModifAgentCle.enable(false);
                break;
        }
    }
}


function SelectAgent(e) {
    //let gridName = e.sender.element.attr('id');
    let grid = getKendoGrid("GridAgent");

    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_Agent(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelAgent.set("isEditable", false);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridAgentToolbar("READ");
    // Rendre visible la zone détails
    $("div#agentDetail").fadeIn();
}

function fnAjouterAgent() {
    // Créer une nouvelle instance du comptage
    let model = newAgent();
    // Binding MVVM
    viewModelContext.bindViewModel_Agent(model);
    // Le viewModel devient éditable
    viewModelAgent.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridAgentToolbar("ADD");
    // scroller au début de la liste
    $("div#agentDetail").fadeIn();
    let grid = $("#GridAgent").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());
    scrollToDiv("agentDetail");
}

function fnModifierAgent() {
    // Sélection obligatoire d'une ligne
    let idAgent = currentDataField("GridAgent", "AGEN_ID");
    if (idAgent == null)
        return;
    // Le viewModel devient éditable
    viewModelAgent.set("isEditable", true);
    viewModelAgent.set("codeAssistantePrec", viewModelAgent.ASSI_CODE);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridAgentToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#agentDetail").fadeIn();
    scrollToDiv("agentDetail");
}

function fnSupprimerAgent() {
    showDialogYesNo("Voulez-vous supprimer l'agent sélectionné ?", fnSupprimerAgent_CallBack);
}
function fnSupprimerAgent_CallBack(userResponse) {
    if (userResponse == false) { // l'utilisateur a répondu par non, on sort
        return;
    }
    setElemProgress("agentView", true);
    $.post({
        url: urlAgentDestroy,
        data: viewModelAgent.getJSON(),
        success: function (response) {
            setElemProgress("agentView", false);
            DataDeleted();
            // Rafraîchir la liste
            RefreshGrid("GridAgent");
            $('#agentView').hide();
        }
    });

}
function fnModifAgentCleAgent() {
    //let urlDataCumul = urlClauseCumulsAffaire;
    let urlPopup = urlMvvmViewsPopupBaseUrl + "/AgentClefStat.html";
    navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAgentClefStat', viewModelAgent.getJSON(), 'Modification de la clef statistique agent', 450, 210);

}
function DisplayData_Agent(zone) {
    if (zone == "TabAgentListe") {
        navigationContext.fnSetTabContentGridTitle(zone, "GridAgent");
        return;  // Ne pas recharger la liste
    }

    let idAgent = GetCurrentAgent().idAgent;
    if (idAgent == null)
        return;

    // La div liste est toujours le premier enfant exemple TabContractantListe > contractantList
    let targetDivListSelector = "div#" + zone + " > div:eq(0)";
    // La div details est toujours le deuxième enfant exemple TabContractantListe > contractantDetails
    let targetDivDetailSelector = "div#" + zone + " > div:eq(1)";
    // Si pas de div liste imbriquée, le rendu sera directement  dans la zone
    if ($(targetDivListSelector).length == 0)
        targetDivListSelector = "div#" + zone;

    let serviceName = zone.replace("Tab", "");
    let urlList = eval("url" + serviceName);

    console.log("zone", zone);
    console.log("urlList", urlList);
    ShowSpinner();
    $.get(
    url = urlList,
    data = { idAgent: idAgent },
    success = function (data) {
        HideSpinner();
        $(targetDivListSelector).html(data);
    });
}
function FnEdit_Agent(idAgent) {

    var data = { id: idAgent };
    ShowSpinner();
    $.ajax({
        url: urlTalentData,
        data: data,
        success: function (talentRawDataItem) {
            // Cacher la zone liste
            $("div#talentList").slideUp();
            // Binding MVVM
            viewModelContext.bindViewModel_Talent(talentRawDataItem);
            // Autres intialisation des données aprés le bind
            viewModelTalent.dataBind();
            // Montrer la zone Détails
            $("div#talentDetails").slideDown();
            HideSpinner();
        }
    });
}
function fnVisualiserAgent() {
    console.log("TO-DO");
}
function fnShowPopupStatistique() {
    let data = viewModelAgent.getJSON()
    let urlPopup = urlMvvmViewsPopupBaseUrl + "/AgentStatistique.html";
    navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAgentStatistique', data, kendo.format("Statistique Agent  {0}", data.AGEN_CODE), 450, 470);

}