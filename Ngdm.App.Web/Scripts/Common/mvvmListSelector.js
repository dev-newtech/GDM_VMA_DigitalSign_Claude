var MvvmListSelector = null;

// SST SDA 19/06/2017 Version Picker pour les popup MVVM
function MvvmListSelector_Picker(viewModel, urlList, listMode, popupTitle,
    popupWidth, popupHeight, selectionDisabled,
    showSelectionText, dataItemSelector_Bindings, sourceCritere) {

    // Configurer l'objet contexte de la sélectionen cours
    MvvmListSelector = {};
    MvvmListSelector.ListMode = listMode;
    // L'objet viewModel source à mettre à jour
    MvvmListSelector.viewModel = viewModel;
    // Mettre en global scope le current selecor Bindings
    MvvmListSelector.Bindings = dataItemSelector_Bindings;
    MvvmListSelector.ShowSelectionText = showSelectionText;

    if (selectionDisabled) {
        generateWithModal('Selection Access Denied', 'error');
        return;
    }

    let ajaxParam = {
        listMode: listMode,  // C'est la la valeur véhiculée depuis Ngdm.App.Enums\Core\EnumListMode.cs
        filterValue: sourceCritere    // Filtre de la popup si passé
    }
    // Ouvrir popup ajax - La div selector-content est cachée et chargée une fois pour toutes
    // Dans l'application dans ~/Shared/_Layout.cshtml
    // Elle sert à ouvrir toutes les listes de l'app en mode dataItemPicker
    let windowSelection = $("div#selector-content").kendoWindow({
        content: {
            url: urlList,
            type: "POST",
            data: ajaxParam,
            error: function (xhr, status, error) {
                AjaxError(xhr, status, error);
                windowSelection.data("kendoWindow").center().close();
            }
        },
        close: function () {
            MvvmListSelector = null;
            $("div#selector-content").html("");
        },
        draggable: true,
        height: popupHeight,
        modal: true,
        resizable: false,
        width: popupWidth,
        visible: false /*don't show it yet*/
    });
    $("div#selector-content").data("kendoWindow").title(popupTitle);
    // Montrer la zone pour sélectionner
    $("div#selector-content").removeClass("hidden");
    // Ouvrir la fenêtre
    windowSelection.data("kendoWindow").center().open();
}

function MvvmListSelector_OnSelected(gridNameSelection) {

    // Récupérer le DataItem sélectionné depuis la liste ouverte en popup
    let dataItemSelected = currentDataItem(gridNameSelection);

    // Récupérer le DataSelectionMember depuis la liste ouverte en popup
    let dataSelectionMember = eval("dataItemSelected." + MvvmListSelector.Bindings.DataSelectionMember);
    // Si aucune sélection ne rien faire
    if (dataSelectionMember == null)
        return;
    let dataSelectionText = "";
    if (MvvmListSelector.ShowSelectionText) {
        // Récupérer le DataSelectionText
        dataSelectionText = dataItemSelected.get(MvvmListSelector.Bindings.DataSelectionText);
        MvvmListSelector.viewModel.set(MvvmListSelector.Bindings.DataText, dataSelectionText);
    }

    MvvmListSelector.viewModel.set(MvvmListSelector.Bindings.DataMember, dataSelectionMember);

    // Traitement supplémentaire de binding et de mise à jour d'affichage 
    MvvmDataItem_AfterSelection(MvvmListSelector.viewModel, dataItemSelected,
        MvvmListSelector.ListMode);

    // Fermer la popup
    $("div#selector-content").data("kendoWindow").close();

    // Recycler l'objet
    MvvmListSelector = null;
}


function MvvmDataItem_AfterSelection(dataItemSource, dataItemSelected, serviceName) {
    switch (serviceName) {
        case "MvvmSelector_Contractant":
            //AFA 23/10/2017 
            //il faut s'assurer tout d'abord que 
            //dataItemSource a une methode tiersPayeurChanged
            if (typeof dataItemSource.tiersPayeurChanged == 'function') {
                dataItemSource.tiersPayeurChanged(dataItemSelected);
            }
            if (typeof dataItemSource.getAuxiliareAfterSelection == 'function') {
                dataItemSource.getAuxiliareAfterSelection(dataItemSelected);
            }
            break;
        case "MvvmSelector_ListComptage":
            dataItemSource.compteChanged(dataItemSelected);
            break;
        case "MvvmSelector_ListEcheanceFactureeRemuneration":
        case "MvvmSelector_ListEcheanceFactureeCommission":
            if (typeof dataItemSource.factureChangedAfterSelection == 'function') {
                dataItemSource.factureChangedAfterSelection(dataItemSelected);
            }
            break;
        case "MvvmSelector_AyDroitEditionRelevDesOperCmptCour":
            if (typeof dataItemSource.getAuxiliareAfterSelection == 'function') {
                dataItemSource.getAuxiliareAfterSelection(dataItemSelected);
            }
            if (typeof dataItemSource.afterSelectAyantDroitFromRevenuPercus == 'function') {
                dataItemSource.afterSelectAyantDroitFromRevenuPercus(dataItemSelected);
            }
            break;
        case "MvvmSelector_Talent":
            if (typeof dataItemSource.getAuxiliareAfterSelection == 'function') {
                dataItemSource.getAuxiliareAfterSelection(dataItemSelected);
            }
            if (typeof dataItemSource.afterSelectTalentFromRevenuPercus == 'function') {
                dataItemSource.afterSelectTalentFromRevenuPercus(dataItemSelected);
            }
            break;
        case "MvvmSelector_EcheanceFactureesParAffaire":
        case "MvvmSelector_EcheanceFactureesParTalent":
        case "MvvmSelector_EcheanceFactureesParContractant":
            if (typeof dataItemSource.factureChangedAfterSelection == 'function') {
                dataItemSource.factureChangedAfterSelection(dataItemSelected);
            }
            break;
        case "MvvmSelector_Affaire":
            if (typeof dataItemSource.doAfterSelectionAffaire == 'function') {
                dataItemSource.doAfterSelectionAffaire(dataItemSelected);
            }
            break;
            //MCA : en vb : executer typeDocChanged que en cas de change du cbo

        case "MvvmSelector_AyDroitEcheance":
            // SST : 03/04/2018
            // Si on change l'ayant droit on doit 
            // "réveiller le calcul du tva talent par type rému
            if (typeof dataItemSource.getTypeRemunerationInfo == 'function') {
                dataItemSource.getTypeRemunerationInfo();
            }
            break;
        case "MvvmSelector_ListContratPourArchive":
            //if (typeof dataItemSource.typeDocChanged == 'function') {
            //    dataItemSource.typeDocChanged(dataItemSelected);
            //}

            if (typeof dataItemSource.afterSelectContratPourArchive == 'function') {
                dataItemSource.afterSelectContratPourArchive(dataItemSelected);
            }
            break;
        case "MvvmSelector_ListMandatsPourUnTalent":
            if (typeof dataItemSource.afterSelectMandatAClasser == 'function') {
                dataItemSource.afterSelectMandatAClasser(dataItemSelected);
            }
            break;
        case "MvvmSelector_MvtFondCHA":
        case "MvvmSelector_MvtFondCHV":
            if (typeof dataItemSource.inclureMvtf == 'function') {
                dataItemSource.inclureMvtf(dataItemSelected);
            }
            if (typeof dataItemSource.fillMvtODAData == 'function') {
                dataItemSource.fillMvtODAData(dataItemSelected);
            }
            break;

    }
}

// Toutes les grid ouverte depuis un bouton "..." MvvmListSelector
// Version Picker pour les popup MVVM
// Utilisent toutes la même fonction param du read Ajax 
// Kendo Grid à savoir JsMvvmListRead_Selector (Ceci est défini dans C#
// Ngdm.App.Core\Navigation\NavigationContext.cs -- propriété JsParamsFunction
// La config de l'objet MvvmListSelector a été construite en amont 
// dans l'évènement MvvmListSelector_Picker d'ouverture de le popup  (ce même fichier mvvmListSelector.js)
function JsMvvmListRead_Selector() {
    let param = {};
    let popupListModeRead = "";
    switch (MvvmListSelector.ListMode) {
        case "MvvmSelector_Talent":
            param = JsParam_ListRead_MvvmSelector_Talent();
            break;
        case "MvvmSelector_Oeuvre":
            param = JsParam_ListRead_MvvmSelector_Oeuvre();
            break;
        case "MvvmSelector_Contractant":
            param = JsParam_ListRead_MvvmSelector_Contractant();
            break;
        case "MvvmSelector_Affaire":
            param = JsParamsListRead_MvvmSelector_Affaire();
            break;
        case "MvvmSelector_AyDroitEcheance":
            param = JsParamsListRead_MvvmSelector_AyDroitEcheance();
            break;
        case "MvvmSelector_AyDroitFacture":
            param = JsParamsListRead_MvvmSelector_AyDroitFacture();
            break;
        case "MvvmSelector_AyDroitEditionRelevDesOperCmptCour":
            param = JsParamsListRead_MvvmSelector_AyDroitEditionRelevDesOperCmptCour();
            break;
        case "MvvmSelector_ListCompteurClause":
            param = JsParam_ListRead_MvvmSelector_ListCompteurClause();
            break;
        case "MvvmSelector_ListComptage":
            param = JsParamListRead_MvvmSelector_ListComptage();
            break;
        case "MvvmSelector_MvtFondCHA":
            param = JsParamListRead_MvvmSelector_MvtFondCHA();
            break;
        case "MvvmSelector_MvtFondCHV":
            param = JsParamListRead_MvvmSelector_MvtFondCHV();
            break;
        case "MvvmSelector_ListEcheanceFactureeCommission":
            param = JsParamListRead_MvvmSelector_ListEcheanceFactureeCommission();
            break;
        case "MvvmSelector_ListEcheanceFactureeRemuneration":
            param = JsParamListRead_MvvmSelector_ListEcheanceFactureeRemuneration();
            break;
        case "MvvmSelector_EcheanceFactureesParAffaire":
            param = JsParamListRead_MvvmSelector_EcheanceFactureesParAffaire();
            break;
        case "MvvmSelector_EcheanceFactureesParTalent":
            param = JsParamListRead_MvvmSelector_EcheanceFactureesParTalent();
            break;
        case "MvvmSelector_EcheanceFactureesParContractant":
            param = JsParamListRead_MvvmSelector_EcheanceFactureesParContractant();
            break;

        case "MvvmSelector_ListContratPourArchive":
            param = JsParamListRead_MvvmSelector_ListContratPourArchive();
            break;
        case "MvvmSelector_ListMandatsPourUnTalent":
            param = JsParamListRead_MvvmSelector_ListMandatsPourUnTalent();
            break;

    }
    return param;
}

function fn_criterefiltre_oeuvre_mvvmselector_oeuvre_onchanged(e) {
    RefreshGrid("GridOeuvre");
}
function btn_oeuvremvvmselector_oeuvre_oksearch_onclick(e) {
    RefreshGrid("GridOeuvre");
}
function fn_critereselection_contractant_mvvmselector_contractant_onchanged(e) {
    RefreshGrid("GridContractant");
}
function JsParam_ListRead_MvvmSelector_Talent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Talent\Controllers\TalentController.cs
    // public ActionResult Talent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let filter = $("#CritereFiltre_Talent_MvvmSelector_Talent").data("kendoDropDownList").dataItem().Value;
    let selection = $("#CritereSelection_Talent_MvvmSelector_Talent").data("kendoDropDownList").dataItem().Value;
    let jqueryItemCode = $("#CritereItemCode_Talent_MvvmSelector_Talent").data("kendoDropDownList");
    let itemCode = (!jqueryItemCode) ? null : jqueryItemCode.dataItem().Value;

    let critereItem = {
        ListMode: "ListTalent",
        CritereFiltre: filter,
        CritereSelection: selection,
        CritereItemCode: itemCode
    }

    let param = {
        critere: critereItem
    }
    return param;
}
function JsParam_ListRead_MvvmSelector_Contractant() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Contractant\Controllers\ContractantController.cs
    // public ActionResult Contractant_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListContractant",
        CritereFiltre: $("#CritereSelection_Contractant_MvvmSelector_Contractant").data("kendoDropDownList").dataItem().Value
    }
    let param = {
        critere: critereItem
    }
    return param;
}
/**** 01/08/2017  ******/
function JsParam_ListRead_MvvmSelector_ListCompteurClause() {
    let critereItem = {
        ListMode: "MvvmSelector_ListCompteurClause",
        CritereItemId: viewModelClause.AFFA_ID,
        CritereType: viewModelClause.TYCT_CODE,
        CritereSousType: viewModelClause.STCO_CODE
    }

    let param = {
        critere: critereItem
    }
    return param;
}

function JsParam_ListRead_MvvmSelector_Oeuvre() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Oeuvre\Controllers\OeuvreController.cs
    // public ActionResult Oeuvre_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListOeuvre",
        CritereFiltre: $("#CritereFiltre_Oeuvre_MvvmSelector_Oeuvre").data("kendoDropDownList").dataItem().Value,
        CritereDateStart: $("#CritereDateStart_Oeuvre_MvvmSelector_Oeuvre").data("kendoDatePicker").value(),
        CritereDateEnd: $("#CritereDateEnd_Oeuvre_MvvmSelector_Oeuvre").data("kendoDatePicker").value()
    }

    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamsListRead_MvvmSelector_Affaire() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Affaire\Controllers\AffaireController.cs
    // public ActionResult Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    //MCA : 13/11/2017 => ajouter le prefixe "_MvvmSelector_Affaire"
    // si non il retourne toujours null
    let critereFiltre = (!$("#CritereFiltre_Affaire_MvvmSelector_Affaire").data("kendoDropDownList")) ? null : $("#CritereFiltre_Affaire_MvvmSelector_Affaire").data("kendoDropDownList").value();
    let critereDateStart = (!$("#CritereDateStart_Affaire_MvvmSelector_Affaire").data("kendoDatePicker")) ? null : $("#CritereDateStart_Affaire_MvvmSelector_Affaire").data("kendoDatePicker").value();
    let critereDateEnd = (!$("#CritereDateEnd_Affaire_MvvmSelector_Affaire").data("kendoDatePicker")) ? null : $("#CritereDateEnd_Affaire_MvvmSelector_Affaire").data("kendoDatePicker").value();
    let critereItem = {
        ListMode: "MvvmSelector_Affaire",
        CritereFiltre: critereFiltre,
        CritereDateStart: critereDateStart,
        CritereDateEnd: critereDateEnd
    }

    if (getKendoGrid("GridGDATalent") != null) {
        critereItem.CritereItemId = currentDataField("GridGDATalent", "TALE_ID");
    }
    else if (bindingReportViewModelObject
        && typeof(bindingReportViewModelObject.getReportConfig) != "undefined"
        && bindingReportViewModelObject.getReportConfig().reportName == "RecapitulationRevenu") {
        critereItem.CritereItemId = bindingReportViewModelObject.TALE_ID;
    }

    let param = {
        critere: critereItem
    }
    return param;
}

function JsParamsListRead_MvvmSelector_AyDroitEcheance() {
    let param = {
        idTalent: viewModelEcheance.TALE_ID
    }
    return param;
}
function JsParamsListRead_MvvmSelector_AyDroitFacture() {
    let param = {
        idTalent: viewModelFactureTalent.TALE_ID
    }
    return param;
}

function JsParamsListRead_MvvmSelector_AyDroitEditionRelevDesOperCmptCour() {
    let param = {
    }
    return param;
}
function JsParamListRead_MvvmSelector_ListComptage() {
    let critereItem =
    {
        CritereItemId: viewModelDecompte.CPTR_ID
    }
    let param =
    {
        critere: critereItem
    }
    return param;
}
function JsParamListRead_MvvmSelector_MvtFondCHA() {
    let critereItem = {
        ListMode: "MvvmSelector_MvtFondCHA",
        CritereType: "CHA",
       CritereFiltre: viewModelContextSearch.MvvmSelector_MvtFondCHA.CritereFiltre,
     
    }
    if (currentDataItem("GridRemiseDeCheques") != null) {
        critereItem.CritereSelection = " AND ( Mvt_fond.MVTF_ETAT_CPTA like 'N' ) AND  ( Mvt_fond.MVTF_NUME_BORD IS NULL ) "
                                     + "AND  ( Mvt_fond.MVTF_NATU = 'N' ) AND ( Mvt_fond.TYMO_CODE = 'CHA' ) AND  "
                                     + kendo.format(" (Mvt_fond.COUT_GENE = '{0}' ) AND  ", currentDataItem("GridRemiseDeCheques").BORD_BANQ)
                                     //+ kendo.format(" (Mvt_fond.MVTF_PLAC_BANQ = '{0}' ) AND  ", currentDataItem("GridRemiseDeCheques").BORD_PLAC)
                                     + "( Mvt_fond.MVTF_REMI_CHQ = 'N' )  "
    }

    //viewModelContextSearch.MvvmSelector_MvtFondCHA.set('CritereFiltre', viewModelContextSearch.ListModeMvtFond.CritereFiltre)
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamListRead_MvvmSelector_MvtFondCHV() {
    let critereItem = {
        ListMode: "MvvmSelector_MvtFondCHV",
        CritereType: "CHV",
        CritereFiltre: "Standard"
    }
    if (viewModelRemiseDeCheques) {
        critereItem.CritereSelection = " AND ( Mvt_fond.MVTF_ETAT_CPTA like 'N' ) AND  ( Mvt_fond.MVTF_NUME_BORD IS NULL ) "
                                     + "AND  ( Mvt_fond.MVTF_NATU = 'N' ) AND ( Mvt_fond.TYMO_CODE = 'CHV' ) AND  "
                                     + kendo.format(" (Mvt_fond.COUT_GENE = '{0}' ) AND  ", viewModelRemiseDeCheques.BORD_BANQ)
                                     //MCA : 02/04/2018 :ticket 306 
                                  // + kendo.format(" (Mvt_fond.MVTF_PLAC_BANQ = '{0}' ) AND  ", viewModelRemiseDeCheques.BORD_PLAC)
                                     + "( Mvt_fond.MVTF_REMI_CHQ = 'N' )  "
    }

    /*"comptabilise=N;bordereau=Null;
              & ";nature=" & STI_NATURE_ENC & ";type=" & cboTypeMvtFond.BoundText _
            
        & ";compte=" & strCompte & ";
        place=" & strPlace & ";
   nonremettable=" & STI_NON
    */
    //viewModelContextSearch.MvvmSelector_MvtFondCHA.set('CritereFiltre', viewModelContextSearch.ListModeMvtFond.CritereFiltre)
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamListRead_MvvmSelector_ListEcheanceFactureeRemuneration() {
    let critereItem = {
        ListMode: "MvvmSelector_ListEcheanceFactureeRemuneration",
        CritereSelection: "Rémunération",
        CritereFacturation: "Facture",
    }
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamListRead_MvvmSelector_ListEcheanceFactureeCommission() {
    let critereItem = {
        ListMode: "MvvmSelector_ListEcheanceFactureeCommission",
        CritereSelection: "Commission",
        CritereFacturation: "Facture",
    }
    let param = {
        critere: critereItem
    }
    return param;
}


function Base_EcheanceFacturees() {
    let critereItem = {
        CritereFacturation: "Facture"
    }
    switch (viewModelAffectationMultiple.ENCA_TYPE) {
        case "TAL":
            critereItem.CritereSelection = "Rémunération";
            break;
        case "COM":
            critereItem.CritereSelection = "Commission";
            break;
    }
    //let param = {
    //    critere: critereItem
    //}
    return critereItem;
}

function JsParamListRead_MvvmSelector_EcheanceFactureesParAffaire() {
    let critereItem = Base_EcheanceFacturees();
    critereItem.ListMode = "MvvmSelector_EcheanceFactureesParAffaire";
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamListRead_MvvmSelector_EcheanceFactureesParTalent() {
    let critereItem = Base_EcheanceFacturees();
    critereItem.ListMode = "MvvmSelector_EcheanceFactureesParTalent";
    return critereItem;
}
function JsParamListRead_MvvmSelector_EcheanceFactureesParContractant() {
    let critereItem = Base_EcheanceFacturees();
    critereItem.ListMode = "MvvmSelector_EcheanceFactureesParContractant";
    return critereItem;
}

function JsParamListRead_MvvmSelector_ListContratPourArchive() {

    let critereItem = {
        ListMode: "MvvmSelector_ListContratPourArchive",
        CritereItemId: viewModelDossierArchive.DOSS_AFFA_ID
    }
    var listTypeDoc = " (contrat.COTY_CODE<>'RES' "
    var items = $("#GridDocumentArchive").data("kendoGrid").dataSource.data()

    items.forEach(function (item) {
        listTypeDoc += " AND contrat.COTY_CODE<> '" + item.COTY_CODE + "'";
    });
    listTypeDoc += " )"
    critereItem.CritereFiltre = listTypeDoc;
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamListRead_MvvmSelector_ListMandatsPourUnTalent() {

    let critereItem = {
        ListMode: "MvvmSelector_ListMandatsPourUnTalent",
        CritereItemId: viewModelDocumentArchiveMandat.TALE_ID,
        CritereFiltre: "(MAND_ARCH <> 'O' OR MAND_ARCH IS NULL) AND TYMA_CODE IN ('NOR','SOC','SCN','AAV','ATS','SIG')"
    }
    let param = {
        critere: critereItem
    }
    return param;
}