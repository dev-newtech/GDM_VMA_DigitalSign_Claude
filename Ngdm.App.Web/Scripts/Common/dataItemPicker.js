var DataItemCurrentSelector = {};

// Initialise les valeur IS et Text de l'item Picker
function InitItemPicker() {
    // Positionner les valeurs des dataMember  / dataText
    $("input[neo-role='itemPickerInput']").each(function (index, item) {
        let elem = $(item);
        InitItemPickerField(elem)
    });
}

function InitItemPickerField(itemPickerInput) {
    let dataSourceFieldName = itemPickerInput.attr("id");
    let gridSource = GetGridSource(itemPickerInput.attr("pickerServiceName"));
    let sourceDataItem = GetCurrentSourceEditingItem(gridSource);
    if (sourceDataItem) {
        let dataSourceFieldValue = sourceDataItem[dataSourceFieldName];
        // Mettre à jour le contenu de la text box
        itemPickerInput.val(dataSourceFieldValue);
    }
}

// Retourne selon le service en cours la grile source
function GetGridSource(serviceName) {
    let gridName = "";
    switch (serviceName) {
        case "Selector_OeuvreTalentDistinction":
            gridName = "GridDistinction";
            break;
        case "Selector_OeuvreAffaire":
            gridName = "GridAffaire";
            break;
        case "Selector_AyantDroitTalent":
            gridName = "GridTalentAyDroit";
            break;
        case "Selector_AffairePlanning":
            gridName = "GridPlanning";
            break;
        case "Selector_AffaireTalentCV":
            gridName = "GridTalentCV";
            break;
        case "Selector_OeuvreTalentCV":
            gridName = "GridTalentCV";
            break;
        case "Selector_ContractantRegroupement":
            gridName = "GridContractant";
            break;
        case "Selector_ContractantTransfert":
            gridName = "GridContractant";
            break;
        case "Selector_ContractantSACDAffaire":
        case "Selector_AffaireOrigAffaire":
        case "Selector_ContractantCourantNewAffaire":
        case "Selector_ContractantSubAffaire":
        case "Selector_ContractantCourantAffaire":
            gridName = "GridAffaire";
            break;
        case "Selector_TalentAffaire":
            gridName = "GridAffaire";
            break;

        case "Selector_OeuvreRegroupement":
        case "Selector_ContractantInitialOeuvre":
        case "Selector_ContractantCourantOeuvre":
        case "Selector_ListOeuvreDoublons":
            gridName = "GridOeuvre";
            break;
        case "Selector_AyanDroiMvtFond":
        case "Selector_ContractantMvtFond":
        case "Selector_TaleMvtFond":
            gridName = "GridMvtFond";
            break;
        case "Selector_ListContractantDoublons":
            gridName = "GridContractant";
            break;

    }
    return gridName;
}

function GetGridItemFieldId(serviceName) {
    let idField = "";
    switch (serviceName) {
        case "Selector_OeuvreTalentDistinction":
            idField = "TALE_ID";
            break;
        case "Selector_OeuvreAffaire":
            idField = "AFFA_ID";
            break;
        case "Selector_AyantDroitTalent":
            idField = "HERI_ID";
            break;
        case "Selector_AffairePlanning":
            idField = "TALE_ID";
            break;
        case "Selector_AffaireTalentCV":
            idField = "TALE_ID";
            break;
        case "Selector_OeuvreTalentCV":
            idField = "TALE_ID";
            break;
        case "Selector_ContractantRegroupement":
            idField = "CONT_ID";
            break;
        case "Selector_ContractantTransfert":
            idField = "CONT_ID";
            break;
        case "Selector_ContractantSACDAffaire":
        case "Selector_AffaireOrigAffaire":
        case "Selector_ContractantCourantNewAffaire":
        case "Selector_ContractantSubAffaire":
        case "Selector_ContractantCourantAffaire":
            idField = "AFFA_ID";
            break;
        case "Selector_TalentAffaire":
            idField = "AFFA_ID";
            break;

        case "Selector_OeuvreRegroupement":
        case "Selector_ContractantInitialOeuvre":
        case "Selector_ContractantCourantOeuvre":
            idField = "OEUV_ID";
            break;
        case "Selector_AyanDroiMvtFond":
            idField = "AYAN_ID";
            break;
        case "Selector_ContractantMvtFond":
        case "Selector_ListContractantDoublons":
            idField = "CONT_ID";
            break;
        case "Selector_ListOeuvreDoublons":
            idField = "OEUV_ID";
            break;
        case "Selector_TaleMvtFond":
            idField = "Tale_ID";
            break;
    }
    return idField;
}

// Retourne l'item source en cours d'édition
function GetCurrentSourceEditingItem(gridSource) {
    // Si la source est une gid flat (exemple : Affaire, ...)
    if (typeof (DataGridPopupEditingItems[gridSource]) == "undefined") {
        // Si le module ASP.NET MVC (comme talent, oeuvre, affaire ..)
        // est compatible MVVM, on utilise le viewModel
        switch (gridSource) {
            case "GridTalent":
                return viewModelTalent;
            case "GridOeuvre":
                return viewModelOeuvre;
            case "GridAffaire":
                return viewModelAffaire;
            case "GridMvtFond":
                return viewModelMvtFond;
            default:
                // Pour les grid flat, pas de currentSource
                return currentDataItem(gridSource, true);
        }
    } else { // Si la source est une gid popup (exemple : TalentDistinctions, ...)
        return DataGridPopupEditingItems[gridSource]
    }
}

// Extrait l'url en popup Mode de l'action liste cible
function GetUrlList(serviceName) {
    let urlListSelection = "";
    switch (serviceName) {
        case "Selector_AyantDroitTalent":
            urlListSelection = urlAyDroitListe;
            break;

        case "Selector_AffaireOrigAffaire":
        case "Selector_AffairePlanning":
        case "Selector_AffaireTalentCV":
            urlListSelection = urlAffaireList;
            break;

        case "Selector_ContractantRegroupement":
        case "Selector_ContractantTransfert":
        case "Selector_ContractantSACDAffaire":
        case "Selector_ContractantCourantNewAffaire":
        case "Selector_ContractantSubAffaire":
        case "Selector_ContractantCourantAffaire":
        case "Selector_ContractantInitialOeuvre":
        case "Selector_ContractantCourantOeuvre":
        case "Selector_ListContractantDoublons":
            urlListSelection = urlContractantListe;
            break;

        case "Selector_TalentAffaire":
            urlListSelection = urlTalentListe;
            break;

        case "Selector_OeuvreTalentDistinction":
        case "Selector_OeuvreAffaire":
        case "Selector_OeuvreTalentCV":
        case "Selector_OeuvreTalentCV":
        case "Selector_OeuvreRegroupement":
        case "Selector_ListOeuvreDoublons":
            urlListSelection = urlOeuvreListe;
            break;
        case "Selector_AyanDroiMvtFond":
            urlListSelection = urlAyDroitListe;
            break;

        case "Selector_ContractantMvtFond":
            urlListSelection = urlContractantListe;
            break;
        case "Selector_TaleMvtFond":
            urlListSelection = urlTalentListe;
            break;
    }
    // Extraire l'url en mode popup
    urlListSelection = urlListSelection.replace(/(^\/(.*)\/)List\/$/, "$1ListPopup");
    return urlListSelection;
}

// Prérequis avant l'ouverture de la popup de selector
function beforePickerOpen() {
    let sourceCritere = "";
    switch (DataItemCurrentSelector.ServiceName) {
        case "Selector_OeuvreTalentDistinction":
            if (!DataGridPopupEditingItems.GridDistinction.CategorieOeuvre) {
                generateWithModal("Vous devez choisir une catégorie d'oeuvre !", 'error');
                return false;
            }
            break;
        case "Selector_OeuvreAffaire":
            if (!viewModelAffaire.CATE_OEUV_CODE) {
                generateWithModal("Vous devez choisir une catégorie d'oeuvre !", 'error');
                return false;
            }
            break;
        case "Selector_AffairePlanning":
            if (!DataGridPopupEditingItems.GridPlanning.TYPL_CODE) {
                generateWithModal("Vous devez choisir un type !", 'error');
                return false;
            }
            break;
        case "Selector_AffaireTalentCV":
        case "Selector_OeuvreTalentCV":
            if (!DataGridPopupEditingItems.GridTalentCV.RECV_ORIG) {
                generateWithModal("Vous devez choisir l'origine de référence !", 'error');
                return false;
            }
            break;
    }
    return true;
}

function ListDataItem_Picker(serviceName, popupTitle, popupWidth, popupHeight, selectionDisabled,
    showSelectionText, dataItemSelector_Bindings, isJsonFormat) {
    if (selectionDisabled) {
        generateWithModal('Selection Access Denied', 'error');
        return;
    }
    DataItemCurrentSelector = {};
    // Mettre en global scope le current selecor Bindings
    DataItemCurrentSelector.Bindings = isJsonFormat ? dataItemSelector_Bindings : JSON.parse(dataItemSelector_Bindings);
    DataItemCurrentSelector.ServiceName = serviceName;
    DataItemCurrentSelector.GridSource = GetGridSource(DataItemCurrentSelector.ServiceName);
    let dataItemSource = GetCurrentSourceEditingItem(DataItemCurrentSelector.GridSource);
    if (dataItemSource) {
        DataItemCurrentSelector.ItemId = dataItemSource[GetGridItemFieldId(DataItemCurrentSelector.ServiceName)];
    } else {
        DataItemCurrentSelector.ItemId = "";
    }

    DataItemCurrentSelector.ShowSelectionText = showSelectionText;

    if (beforePickerOpen() == false) {
        return;
    }

    let ajaxParam = {
        listMode: DataItemCurrentSelector.ServiceName // C'est la la valeur véhiculée depuis Ngdm.App.Enums\Core\EnumListMode.cs
    }
    // Ceci est l'url de la liste
    // Lors read Ajax Kendo le data sera ultérieurement récupéré dans 
    // listReadParams.js -> JsParamsListRead_Selector
    // fonction commune à toutes les listes ouvertes en dataItem Picker de l'application
    let urlList = GetUrlList(DataItemCurrentSelector.ServiceName);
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
            //console.log("windowSelection.close", console.log($("div#selector-content").length))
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

function ListDataItem_OnSelected(gridNameSelection) {
    // Transférer la demande vers le MvvmListSelector
    // MvvmListSelector_OnSelected est codée dans \Scripts\Common\mvvmListSelector.js
    if (MvvmListSelector) {
        MvvmListSelector_OnSelected(gridNameSelection);
        return;
    }

    // Récupérer le DataItem sélectionné depuis la liste ouverte en popup
    let dataItemSelected = currentDataItem(gridNameSelection);
    let dataSelectionMember;
    // Récupérer le DataSelectionMember depuis la liste ouverte en popup
    // Mca 11/12/2017
    // vue le retour Recette du bug 
    // Entrées / Télévision : A l’étape compteur n° quand on bascule sur l’écran suivant il n’y a pas le bouton 
    // Ajouter / Valider pour pouvoir créer le compteur et le sélectionner.
    // Solution : Selector particulié depuis le detail Clause ( N°Compteur )
    // vue que c'est un écran métier donc les paramétres DataItemCurrentSelector
    // ne sont pas ready 
    // c'est pourquoi on a besoin du ce test 
    if (DataItemCurrentSelector.Bindings)
        dataSelectionMember = dataItemSelected[DataItemCurrentSelector.Bindings.DataSelectionMember];
    else {
        switch (gridNameSelection) {
            case "GridCompteurDetail":
                dataSelectionMember = dataItemSelected["CPTR_ID"];
                break;
            case "GridComptage":
                dataSelectionMember = dataItemSelected["CMPT_RANG"];
                break;
        }
    }
    // Si aucune sélection ne rien faire
    if (dataSelectionMember == null)
        return;
    let dataSelectionText = "";
    if (DataItemCurrentSelector.ShowSelectionText) {
        // Récupérer le DataSelectionText
        dataSelectionText = dataItemSelected[DataItemCurrentSelector.Bindings.DataSelectionText];
    }

    // Récupérer l'item source en cours d'édition : Nécessaire si l'écran source
    // qui contient le picker item est grid popup (comme talentDistinction, ..).
    let dataItemSource = GetCurrentSourceEditingItem(DataItemCurrentSelector.GridSource);
    if (dataItemSource) { // On sait ici que la source qui contien le picker item provient d'une grid popup

        // TEST Compatibilite MVVM du module, l'edit Popup est nativement compatible MVVM aussi 
        if (kendo.data.ObservableObject.prototype.isPrototypeOf(dataItemSource)) {
            dataItemSource.set(DataItemCurrentSelector.Bindings.DataMember, dataSelectionMember);
            if (DataItemCurrentSelector.ShowSelectionText) {
                dataItemSource.set(DataItemCurrentSelector.Bindings.DataText, dataSelectionText);
            }
        }

        // SST : 10/08/2017
        // Il reste dans tout le projet que Contractant et agent à intégrer dans MVVM
        // Une fois c'est fait, ce code JQuery ne sert plus à rien
        if (DataItemCurrentSelector.GridSource == "GridContractant"
        || DataItemCurrentSelector.GridSource == "GridAgent") {
            // Mettre à jour le contenu des deux inputs via jquery
            $("div#SelectorContainerId input#" + DataItemCurrentSelector.Bindings.DataMember).val(dataSelectionMember);
            if (DataItemCurrentSelector.ShowSelectionText) {
                $("div#SelectorContainerText input#" + DataItemCurrentSelector.Bindings.DataText).val(dataSelectionText);
            }
        }
    }

    // Traitement supplémentaire de binding et de mise à jour d'affichage 
    ListDataItem_AfterSelection(dataItemSource, dataItemSelected, DataItemCurrentSelector.ServiceName, gridNameSelection);
    // Mca 11/12/2017
    // vue le retour Recette du bug 
    // Entrées / Télévision : A l’étape compteur n° quand on bascule sur l’écran suivant il n’y a pas le bouton 
    // Ajouter / Valider pour pouvoir créer le compteur et le sélectionner.
    // Solution : Selector particulié depuis le detail Clause ( N°Compteur )
    // vue que c'est un écran métier donc les paramétres DataItemCurrentSelector
    // ne sont pas ready 
    // c'est pourquoi on a besoin du ce test 
    // Fermer la popup
    if ($("div#selector-content").data("kendoWindow")) {
        $("div#selector-content").data("kendoWindow").close();
    } else {
        switch (gridNameSelection) {
            case "GridCompteurDetail":
                navigationContext.closeKendoWindow()
                break;
            case "GridComptage":
                navigationContext.closeKendoWindow(2)
                break;
        }

    }

}

// Traitement supplémentaire de binding et de mise à jour d'affichage 
// On reçoit en entrée 
// 1. Le nom du service
// 2. Le dataItem en cours
// 3. Le dataItem selectionné
function ListDataItem_AfterSelection(dataItemSource, dataItemSelected, serviceName, gridNameSelection) {
    switch (DataItemCurrentSelector.ServiceName) {
        case "Selector_OeuvreTalentDistinction":
            // Aucun autre traitement de binding / affichage supplémentaire n'est nécessaire
            break;
        case "Selector_OeuvreAffaire":
            break;
            // Juste au moment de fermeture de popup d'affectation de talent à une affaire 
        case "Selector_TalentAffaire":
            dataItemSource.setTalent(dataItemSelected); // codé dans viewModelAffaire.js
            break;

        case "Selector_AyantDroitTalent":
            if (dataItemSource) {
                // Renseigner la civilité
                dataItemSource["Ayant_droit.CIVI_CODE"] = dataItemSelected["CIVI_CODE"];
                $("#Ayant_droit_CIVI_CODE").val(dataItemSelected["CIVI_CODE"]);
                // Renseigner le nom
                dataItemSource["Ayant_droit.AYAN_NOM"] = dataItemSelected["AYAN_NOM"];
                // Renseigner le prénom
                dataItemSource["Ayant_droit.AYAN_PREN"] = dataItemSelected["AYAN_PREN"];
            }
            $("#Ayant_droit_AYAN_NOM").val(dataItemSelected["AYAN_NOM"]);
            $("#Ayant_droit_AYAN_PREN").val(dataItemSelected["AYAN_PREN"]);

            break;
        case "Selector_AffairePlanning":
            if (dataItemSource) {
                // Titre du planning
                dataItemSource["PLAN_TITR"] = dataItemSelected["AFFA_LIBE"];
                // Catégorie d'oeuvre
                dataItemSource["CATE_OEUV_CODE"] = dataItemSelected["CATE_OEUV_CODE"];
                // Producteur
                dataItemSource["PLAN_PROD"] = dataItemSelected["AFFA_CONT_NOM"];
                //Réalisateur
                dataItemSource["PLAN_REAL"] = dataItemSelected["OEUV_REAL"];
                //Activité
                dataItemSource["ACTI_CODE"] = dataItemSelected["ACTI_CODE"];
                //Auteur
                dataItemSource["PLAN_AUTE"] = dataItemSelected["OEUV_AUTE"];
                //Cahine TV
                dataItemSource["CHAI_CODE"] = dataItemSelected["CHAI_CODE"];
                //Date sortie
                dataItemSource["PLAN_DATE_SORT"] = kendo.parseDate(dataItemSelected["OEUV_DATE_SORT"]);

            }
            //--------------------------------------------
            $("#PLAN_TITR").val(dataItemSelected["AFFA_LIBE"]);
            $("#CATE_OEUV_CODE").data("kendoDropDownList").value(dataItemSelected["CATE_OEUV_CODE"]);
            $("#PLAN_PROD").val(dataItemSelected["AFFA_CONT_NOM"]);
            $("#PLAN_REAL").val(dataItemSelected["OEUV_REAL"]);
            $("#ACTI_CODE").data("kendoDropDownList").value(dataItemSelected["ACTI_CODE"]);
            $("#PLAN_AUTE").val(dataItemSelected["OEUV_AUTE"]);
            $("#CHAI_CODE").data("kendoDropDownList").value(dataItemSelected["CHAI_CODE"]);
            $("#PLAN_DATE_SORT").data("kendoDatePicker").value(dataItemSelected["OEUV_DATE_SORT"]);

            break;
        case "Selector_AffaireTalentCV":
            if (dataItemSource) {
                dataItemSource["CATE_OEUV_CODE"] = dataItemSelected["CATE_OEUV_CODE"];
                dataItemSource["RECV_TITR"] = dataItemSelected["AFFA_LIBE"];
                dataItemSource["ACTI_CODE"] = dataItemSelected["ACTI_CODE"];
                dataItemSource["RECV_ANNE"] = dataItemSelected["OEUV_ANNE"];
                dataItemSource["RECV_COMM"] = dataItemSelected["OEUV_TEXT_LIBR"];
                dataItemSource["RECV_OEUV_REGR_TITR"] = dataItemSelected["OEUV_REGR"];
                dataItemSource["OEUV_ID"] = dataItemSelected["OEUV_ID"];
            }

            setOeuvreTalentCvInputsData(dataItemSource, dataItemSelected, dataItemSelected["CATE_OEUV_TYPE"]);

            $("#CATE_OEUV_CODE").data("kendoDropDownList").value(dataItemSelected["CATE_OEUV_CODE"]);
            $("#RECV_TITR").val(dataItemSelected["AFFA_LIBE"]);
            $("#ACTI_CODE").data("kendoDropDownList").value(dataItemSelected["ACTI_CODE"]);
            $("#RECV_ANNE").data("kendoNumericTextBox").value(dataItemSelected["OEUV_ANNE"]);
            $("#RECV_COMM").val(dataItemSelected["OEUV_TEXT_LIBR"]);
            $("#RECV_OEUV_REGR_TITR").val(dataItemSelected["OEUV_REGR"]);
            $("#OEUV_ID").val(dataItemSelected["OEUV_ID"]);
            $("#ACTI_CODE").data('kendoDropDownList').trigger("change");
            SetChapitreAndSecteurActivi(dataItemSelected["ACTI_CODE"], dataItemSelected["CATE_OEUV_CODE"]);

            break;
        case "Selector_OeuvreTalentCV":
            if (dataItemSource) {
                dataItemSource["CATE_OEUV_CODE"] = dataItemSelected["CATE_OEUV_CODE"];
                dataItemSource["RECV_TITR"] = dataItemSelected["OEUV_TITR"];
                dataItemSource["ACTI_CODE"] = dataItemSelected["ACTI_CODE"];
                dataItemSource["RECV_ANNE"] = dataItemSelected["OEUV_ANNE"];
                dataItemSource["RECV_COMM"] = dataItemSelected["OEUV_TEXT_LIBR"];
                dataItemSource["RECV_OEUV_REGR_TITR"] = dataItemSelected["OEUV_REGR"];
            }

            setOeuvreTalentCvInputsData(dataItemSource, dataItemSelected, dataItemSelected["OEUV_TYPE"])

            $("#CATE_OEUV_CODE").data("kendoDropDownList").value(dataItemSelected["CATE_OEUV_CODE"]);
            $("#RECV_TITR").val(dataItemSelected["OEUV_TITR"]);
            $("#ACTI_CODE").data("kendoDropDownList").value(dataItemSelected["ACTI_CODE"]);
            $("#RECV_ANNE").data("kendoNumericTextBox").value(dataItemSelected["OEUV_ANNE"]);
            $("#RECV_COMM").val(dataItemSelected["OEUV_TEXT_LIBR"]);
            $("#RECV_OEUV_REGR_TITR").val(dataItemSelected["OEUV_REGR"]);
            $("#ACTI_CODE").data('kendoDropDownList').trigger("change");
            break;

        case "Selector_ContractantCourantOeuvre":
            //  Oeuvre est un module qui implémente également le MVVM
            // On doit "réveiller le viewmodel" comme OEUV_PROD_DROI_NEW et OEUV_PROD_DROI_NEW_NOM
            // ne sont pas mis à jour via une action humaine mais via le picker
            // et pour que hasSaisieContractant puisse renviyer le résultat à jour
            viewModelOeuvre.set("OEUV_PROD_DROI_NEW", dataItemSelected["CONT_ID"]);
            viewModelOeuvre.set("OEUV_PROD_DROI_NEW_NOM", dataItemSelected["CONT_NOM"]);
            break;
            // SST : 29/03/2018
            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/299
            // Quand je crée une nouvelle oeuvre, la case contractant 
            // courant ne se remplit 
            // pas automatiquement comme dans l'ancienne GDM
        case "Selector_ContractantInitialOeuvre":
            if (viewModelOeuvre.IsNewOeuvre) {
                viewModelOeuvre.set("OEUV_PROD_DROI", dataItemSelected["CONT_ID"]);
                viewModelOeuvre.set("OEUV_PROD_DROI_NOM", dataItemSelected["CONT_NOM"]);
            }
            break;

        case "Selector_AyanDroiMvtFond":
        case "Selector_ContractantMvtFond":
        case "Selector_TaleMvtFond":

            break;

    }
    // Notifier Kendo que le item a changé
    if (dataItemSource) {
        dataItemSource.dirty = true;
    }
    else {
        // Mca 11/12/2017
        // vue le retour Recette du bug 
        // Entrées / Télévision : A l’étape compteur n° quand on bascule sur l’écran suivant il n’y a pas le bouton 
        // Ajouter / Valider pour pouvoir créer le compteur et le sélectionner.
        // Solution : Selector particulié depuis le detail Clause ( N°Compteur )
        // vue que c'est un écran métier donc les paramétres DataItemCurrentSelector
        // ne sont pas ready 
        // c'est pourquoi on a besoin du ce test 
        if (viewModelContext.ecranAppelant() == "TabClauseListe" || viewModelContext.ecranAppelant() == "TabAffaireClauses") {
            switch (gridNameSelection) {
                case "GridCompteurDetail":
                    viewModelClause.set("CPTR_ID", dataItemSelected["id"]);
                    break;
                case "GridComptage":
                    viewModelDecompte.set("CMPT_RANG", dataItemSelected["id"]);
                    viewModelDecompte.compteChanged(dataItemSelected)
                    break;
            }
        }
    }
}


function setOeuvreTalentCvInputsData(dataItemSource, dataItemSelected, typeOeuvre) {
    // MMA : Si une valeur est mis à "" donc c'est disabled, sauf ce qui est commenté avec // enable
    switch (typeOeuvre) {
        case "FICIN":
            //item
            dataItemSource["RECV_REAL"] = dataItemSelected["OEUV_REAL"];
            dataItemSource["RECV_SCEN"] = dataItemSelected["OEUV_AUTE"];
            dataItemSource["RECV_DIAL"] = dataItemSelected["OEUV_COAU"];
            dataItemSource["RECV_ADAP"] = dataItemSelected["OEUV_ADAP"];
            dataItemSource["RECV_LIEU"] = "";
            dataItemSource["RECV_METT"] = "";
            dataItemSource["RECV_AUTE"] = "";
            dataItemSource["RECV_EDIT"] = "";
            dataItemSource["CHAI_CODE"] = "";
            $("#CATE_OEUV_CODE").data("kendoDropDownList").enable(false);
            break;
            //boxes
        case "FITV":
            dataItemSource["RECV_REAL"] = dataItemSelected["OEUV_REAL"];
            dataItemSource["RECV_SCEN"] = dataItemSelected["OEUV_AUTE"];
            dataItemSource["RECV_DIAL"] = dataItemSelected["OEUV_COAU"];
            dataItemSource["RECV_ADAP"] = dataItemSelected["OEUV_ADAP"];
            dataItemSource["RECV_LIEU"] = "";
            dataItemSource["RECV_METT"] = "";
            dataItemSource["RECV_AUTE"] = "";
            dataItemSource["RECV_EDIT"] = "";
            dataItemSource["CHAI_CODE"] = "";
            break;
        case "LIVRE":
            dataItemSource["RECV_REAL"] = "";
            dataItemSource["RECV_SCEN"] = "";
            dataItemSource["RECV_DIAL"] = "";
            dataItemSource["RECV_ADAP"] = "";
            dataItemSource["RECV_LIEU"] = "";
            dataItemSource["RECV_METT"] = "";
            dataItemSource["RECV_AUTE"] = dataItemSelected["OEUV_AUTE"];
            dataItemSource["RECV_EDIT"] = dataItemSelected["OEUV_EDIT"];
            dataItemSource["CHAI_CODE"] = "";
            break;
        case "THEA":
            dataItemSource["RECV_REAL"] = "";
            dataItemSource["RECV_SCEN"] = "";
            dataItemSource["RECV_DIAL"] = "";
            dataItemSource["RECV_ADAP"] = dataItemSelected["OEUV_ADAP"];
            dataItemSource["RECV_LIEU"] = "";
            dataItemSource["RECV_METT"] = dataItemSelected["OEUV_REAL"];
            dataItemSource["RECV_AUTE"] = dataItemSelected["OEUV_AUTE"];
            dataItemSource["RECV_EDIT"] = "";
            dataItemSource["CHAI_CODE"] = "";
            break;
        case "DIV":
            dataItemSource["RECV_REAL"] = "";
            dataItemSource["RECV_SCEN"] = "";
            dataItemSource["RECV_DIAL"] = "";
            dataItemSource["RECV_ADAP"] = "";
            dataItemSource["RECV_LIEU"] = "";
            dataItemSource["RECV_METT"] = "";
            dataItemSource["RECV_AUTE"] = "";
            dataItemSource["RECV_EDIT"] = "";
            dataItemSource["CHAI_CODE"] = "";
            break;
    }
    //remplir les champs
    $("#RECV_REAL").val(dataItemSource["RECV_REAL"]);
    $("#RECV_SCEN").val(dataItemSource["RECV_SCEN"]);
    $("#RECV_DIAL").val(dataItemSource["RECV_DIAL"]);
    $("#RECV_ADAP").val(dataItemSource["RECV_ADAP"]);
    $("#RECV_LIEU").val(dataItemSource["RECV_LIEU"]);
    $("#RECV_METT").val(dataItemSource["RECV_METT"]);
    $("#RECV_AUTE").val(dataItemSource["RECV_AUTE"]);
    $("#RECV_EDIT").val(dataItemSource["RECV_EDIT"]);
    $("#CHAI_CODE").data("kendoDropDownList").value(dataItemSource["CHAI_CODE"]);
}
