function fnSetTalentCVGrid(e) {
    let gridName = "GridTalentCV";
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let talent = currentDataItem("GridTalent");
    let talentName = talent.TalentFullName;
    //let talentCVSupp = talent.CV_SUPP;
    let talentCVSupp = fnGetTalentCVSupp(talent.TALE_ID);
    // Get Talent to set Param Adv
    let talentCVParamAdv = fnGetTalentCVParamAdv(talent.TALE_ID);
    let majWeb = fnTalentCvDoitEtreMisAjourSurLeWeb(talent.TALE_ID);
    
    let contentTitle = kendo.format("CV : Liste des références de {0} ", talentName);
    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-4' id='GridTitle'><h5>{0}</h5>", contentTitle);
    let checkBoxSupp = kendo.format(" <div class='col-md-3'><label class='control-label' for='suppCV' {2}> Supprimer </label> <input type = 'checkbox' class='k-checkbox' name='suppCV' id='suppCV' value='{0}' {1} onchange='fnSuppTalenCV(this)'>", talentCVSupp, (talentCVSupp == "True") ? 'checked' : '', (talentCVSupp == "True") ? "style = 'color:red'" : '');
    checkBoxSupp += kendo.format(" <label class='k-checkbox-label' for='suppCV'></label><input name='suppCV' type='hidden' value='false'></div>");
    let checkBoxPramAdv = kendo.format(" <div class='col-md-5'><label class='control-label' for='PramAdv' {2}> Paramétrage avancé </label> <input type = 'checkbox' class='k-checkbox' name='PramAdv' id='PramAdv' value='{0}' {1} onchange='fnParamAdvTalenCV(this)'>", talentCVParamAdv, (talentCVParamAdv == "True") ? 'checked' : '', (talentCVParamAdv == "True") ? "style = 'color:blue'" : '');
    checkBoxPramAdv += kendo.format(" <label class='k-checkbox-label' for='PramAdv'></label><input name='PramAdv' type='hidden' value='false'></div>");
    if (majWeb.DoitEtreMisAjourSurLeWeb) {
        checkBoxPramAdv += kendo.format("<img id='AlerteCv' src='Images/alertecv.png' title='{0} : Veuillez synchroniser les référénces CV'></img>", talentName);
        //$("button.k-button.k-button-icontext[btn-action-id='SynchroniserCVWeb']").prop('disabled', false);
        $("button.k-button.k-button-icontext[btn-action-id='SynchroniserCVWeb']").prop('title', majWeb.Message);
    } else {
        //$("button.k-button.k-button-icontext[btn-action-id='SynchroniserCVWeb']").prop('disabled', true);
        $("button.k-button.k-button-icontext[btn-action-id='SynchroniserCVWeb']").prop('title', majWeb.Message);
    }
    checkBoxPramAdv += kendo.format("</div>");
    let inserteElement = kendo.format(elemTitleSelector + checkBoxSupp + checkBoxPramAdv);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(inserteElement).insertBefore(elemTitleBeforeSelector);
}
function fnTalentCvDoitEtreMisAjourSurLeWeb(idTalent) {
    let result = {};
    $.get({
        url: urlGetCVIsSynchronised,
        data: { talentID: idTalent },
        async: false,
        success: function (response) {
            result = response;
            console.log("response fnTalentCvDoitEtreMisAjourSurLeWeb", response);
           
        }
    });
    return result;
}
function fnGetTalentCVSupp(idTalent) {
    let result = false;
    $.get({
        url: urlGetTalentCVSupp,
        data: { talentID: idTalent },
        async: false,
        success: function (response) {
            result = response;
        }
    });
    return result;
}
function fnGetTalentCVParamAdv(idTalent) {
    let result = false;
    $.get({
        url: urlGetTalentCVParamAdv,
        data: { talentID: idTalent },
        async: false,
        success: function (response) {
            result = response;
        }
    });
    return result;
}
function fnSuppTalenCV(e) {
    let supprimer = e.checked;
    let talentID = currentDataField("GridTalent", "TALE_ID");
    if (talentID == null) {
        return;
    }
    ShowSpinner();
    $.post({
        url: urlTalentCvSupprimer,
        data: { idTalent: talentID, supp: supprimer },
        success: function (response) {
            HideSpinner();
            if (response.success) {
                if (supprimer == false) {
                    generateWithModal("Il est désormais possible d'exporter les références CV sur le WEB", "success");
                } else {
                    generateWithModal("Désormais les références CV ne sont pas visibles sur le WEB", "success");

                }
            } else {
                generateWithModal(response.error, "error");
            }
            RefreshGrid("GridTalentCV");
        }
    });
}
function fnParamAdvTalenCV(e) {
    let paramadv = e.checked;
    let talentID = currentDataField("GridTalent", "TALE_ID");
    if (talentID == null) {
        return;
    }
    ShowSpinner();
    $.post({
        url: urlTalentCvModifierParametrageAvance,
        data: { idTalent: talentID, pradv: paramadv },
        success: function (response) {
            HideSpinner();
            if (response.success) {
                if (paramadv == false) {
                    generateWithModal("Les références CV du talent seront désormais triées par tri standard.", "success");
                } else {
                    generateWithModal("Les références CV du talent seront désormais triées par tri avancé.", "success");

                }
            } else {
                generateWithModal(response.error, "error");
            }
            RefreshGrid("GridTalentCV");
        }
    });
}
function fnAjouterTalentCV(e) {
    // $('#windowShowReferenceCV').data("kendoWindow").center().open();
}
function fnVisualiserTalentCV(e) {
    FnGridPopupPreviewItem('GridTalentCV');
}
function OnCustomEditPopupGridItem_TalentCV(dataItem) {
    console.log("dataItem", dataItem);
    if (dataItem.RECV_ORIG)
        DataGridPopupEditingItems.GridTalentCV.set("RECV_ORIG", dataItem.RECV_ORIG.trim());
    // SST : 03/05/2020
    // Autoriser uniquement à STI (Moi et NBA) à changer les catég oeuvre, activité 
    // des Référence CV aprés leur création
    // pour répondre à la demande par mail au mail de Isabelle Nanty et MAMIE POULE RACONTE 
    // mail "TR: Demande de rajout de catégorie dans la GDM" du 29/04/2020 de NBA
    //if (currentUserProfile.OperateurType != "HPR") {
    //    changeReCVOrigine(dataItem.RECV_ORIG);
    //}
    if (dataItem.RECV_ID != 0) {
        $("#RECV_ORIG").data("kendoDropDownList").enable(false);
        $("button#btnSelect_Selector_AffaireTalentCV").disable(true);
        $("button#btnSelect_Selector_OeuvreTalentCV").disable(true);
        //if (currentUserProfile.OperateurType != "HPR") {
        //    $("#CATE_OEUV_CODE").data("kendoDropDownList").enable(false);
        //    $("#ACTI_CODE").data("kendoDropDownList").enable(false);
        //}
    }
}
function fn_cate_oeuv_code_talentcv_onchanged(e) {
    let categorieOeuvre = $("#CATE_OEUV_CODE").data("kendoDropDownList").value();

    $.get(
        url = urlTalentCvChapitreMetier,
        data = { codeActivite: "", categorieOeuvre: categorieOeuvre },
        success = function (data) {
            DataGridPopupEditingItems.GridTalentCV.set("SEAC_CODE", data.secteur);
        });
}

//YTR : en cas de validation des champs avant la sauvegarde
//function fnBeforeSaveTalentCV(e) {
//    let valide = true;
//    if ($("#RECV_ORIG").data("kendoDropDownList").value() == "") {
//        showValidationError("le champs Origine est obligatoire!");
//        e.preventDefault();
//    }
//    if ($("#RECV_ANNE").val() == "") {
//        showValidationError("le champs Année est obligatoire!");
//        e.preventDefault();
//    }
//    if ($("#RECV_TITR").val() == "") {
//        showValidationError("le champs Titre est obligatoire!");
//        e.preventDefault();
//    }
//    if ($("#CATE_OEUV_CODE").data("kendoDropDownList").value() == "") {
//        showValidationError("le champs Cat. d'oeuvre est obligatoire!");
//        e.preventDefault();
//    }
//    //if (valide == false) {
//    //    e.preventDefault();
//    //}
//}

function fn_acti_code_talentcv_onchanged(e) {
    let codeActivite = this.value();
    let categorieOeuvre = $("#CATE_OEUV_CODE").data("kendoDropDownList").value();
    SetChapitreAndSecteurActivi(codeActivite, categorieOeuvre);

}
function SetChapitreAndSecteurActivi(codeActivite, categorieOeuvre) {
    DataGridPopupEditingItems.GridTalentCV.set("ACTI_CODE", codeActivite.trim());
    DataGridPopupEditingItems.GridTalentCV.set("CATE_OEUV_CODE", categorieOeuvre.trim());
    $.get(
        url = urlTalentCvChapitreMetier,
        data = { codeActivite: codeActivite, categorieOeuvre: categorieOeuvre },
        success = function (data) {
            //MCA : 26/04/2018 
            // les valeur de secteur d'activite et chapitre rempli cote jquery 
            // reste statique 

            DataGridPopupEditingItems.GridTalentCV.set("SEAC_CODE", data.secteur);
            if (codeActivite == "REA") { //STI_CHAP_REALISATEUR
                DataGridPopupEditingItems.GridTalentCV.set("CHAP_CODE", "REA");
                return;
            }
            DataGridPopupEditingItems.GridTalentCV.set("CHAP_CODE", data.chapitre);

        });
}
function fn_recv_orig_talentcv_onchanged(e) {
    let enterType = this.value();
    changeReCVOrigine(enterType);
}
function changeReCVOrigine(enterType) {
    switch (enterType) {
        case "A":  // STI_RECV_AFFAIRE_CODE
            // Etat du sélecteur de l'affaire
            $("button#btnSelect_Selector_AffaireTalentCV").disable(false);
            $("button#btnSelect_Selector_OeuvreTalentCV").disable(true);
            // Etat des champs Input
            setTalentCVInputState(true);
            break;

        case "O":  // STI_RECV_OEUVRE_CODE
            // Etat du sélecteur de l'oeuvre
            $("button#btnSelect_Selector_AffaireTalentCV").disable(true);
            $("button#btnSelect_Selector_OeuvreTalentCV").disable(false);
            // Etat des champs Input
            setTalentCVInputState(true);
            $("#CATE_OEUV_CODE").data("kendoDropDownList").enable(true);
            $("#ACTI_CODE").data("kendoDropDownList").enable(true);
            break;

        case "S": //STI_RECV_SAISIE_CODE
            // Etat du sélecteur
            $("button#btnSelect_Selector_AffaireTalentCV").disable(true);
            $("button#btnSelect_Selector_OeuvreTalentCV").disable(true);
            // Etat des champs Input
            setTalentCVInputState(false);
            if (DataGridPopupEditingItems.GridTalentCV.RECV_ID != 0) {
                setInputDisabled("input#RECV_AUTE", true);
                setInputDisabled("input#RECV_EDIT", true);
                setInputDisabled("input#RECV_LIEU", true);
                setInputDisabled("input#RECV_METT", true);
            }
            if (DataGridPopupEditingItems.GridTalentCV.RECV_ID == 0)
                resetTalentCVInputs();
            break;
    }
}


function setTalentCVInputState(disabled) {
    // Etat des champs Input
    setInputDisabled("input#RECV_TITR", disabled);
    $("#ACTI_CODE").data("kendoDropDownList").enable(!disabled);
    setInputDisabled("input#RECV_ANNE", disabled);
    setInputDisabled("input#RECV_REAL", disabled);
    $("#CHAI_CODE").data("kendoDropDownList").enable(!disabled);
    setInputDisabled("input#RECV_SCEN", disabled);
    setInputDisabled("input#RECV_EDIT", disabled);
    setInputDisabled("input#RECV_ADAP", disabled);
    setInputDisabled("input#RECV_DIAL", disabled);
    setInputDisabled("input#RECV_LIEU", disabled);
    setInputDisabled("input#RECV_METT", disabled);
    setInputDisabled("input#RECV_OEUV_REGR_TITR", disabled);
    setInputDisabled("input#RECV_AUTE", disabled);
    $("#CATE_OEUV_CODE").data("kendoDropDownList").enable(!disabled);
}

function resetTalentCVInputs() {
    $("#RECV_TITR").val("");
    $("#ACTI_CODE").data("kendoDropDownList").value(null);
    $("#CATE_OEUV_CODE").data("kendoDropDownList").value(null);
    $("#ACTI_CODE").data('kendoDropDownList').trigger("change");
    $("#RECV_ANNE").val("");
    $("#RECV_REAL").val("");
    $("#CHAI_CODE").data("kendoDropDownList").value(null);
    $("#RECV_SCEN").val("");
    $("#RECV_EDIT").val("");
    $("#RECV_ADAP").val("");
    $("#RECV_DIAL").val("");
    $("#RECV_LIEU").val("");
    $("#RECV_METT").val("");
    $("#RECV_OEUV_REGR_TITR").val("");
    $("#RECV_AUTE").val("");
    $("#OEUV_ID").val("");
    $("#AFFA_ID").val("");
}

function fnSelectNextTalentCV() {
    SelectNextRow("GridTalentCV");
}
function fnSelectPreviousTalentCV() {
    SelectPreviousRow("GridTalentCV");
}
function fnInfoTalent_MenuTalentCV(actionName) {
    var data = { id: currentDataField("GridTalent", "TALE_ID") };
    ShowSpinner();
    $.ajax({
        url: urlTalentData,
        data: data,
        success: function (talentRawDataItem) {
            HideSpinner();
            // Binding MVVM
            viewModelContext.bindViewModel_Talent(talentRawDataItem);
            // Autres intialisation des données aprés le bind
            viewModelTalent.dataBind();
            switch (actionName) {
                case 'ParcoursProfessionnel':
                    //talentRawDataItem.isParcoursPro = true;

                    viewModelTalent.openParcoursPro();
                    break;
                case 'RenseignementComplementaire':
                    //talentRawDataItem.isRenseingementComplementaire = true;
                    //talentRawDataItem.isParcoursPro = false;

                    viewModelTalent.openParcoursPro("divRenseignementComplementaire");
                    break;
            }


        }
    })
}

function fnVisualiserPdfTalentCV() {
    let idTalent = currentDataField("GridTalent", "TALE_ID");
    if (idTalent == null || idTalent == 0) {
        return;
    }
    let grid = getKendoGrid("GridTalentCV");
    if (grid == null) {
        return;
    }
    // si la dataSource de la grile contioent des dataItems
    if (grid.dataSource.total() == 0) {
        generateWithModal("Pas de CV à visualiser pour ce talent!", "warning");
        return;
    }
    //Recuperer le fichier pdf du serveur
    window.open(kendo.format("{0}?idTalent={1}", urlVisualiserCvTalentPdf, idTalent), '_blank');
    //let url = kendo.format("{0}?idTalent={1}", urlVisualiserCvTalentPdf, idTalent);
    //ShowSpinner();
    //kendo.saveAs({
    //    dataURI: url,
    //    proxyTarget: "_blank"
    //});
}


function fnSynchroniserCVWebTalentCV() {
    let idTalent = currentDataField("GridTalent", "TALE_ID");
    if (idTalent == null || idTalent == 0) {
        generateWithModal("Veuillez sélectionner un enregistrement !", "error");
        return;
    }
    let grid = getKendoGrid("GridTalentCV");
    if (grid == null) {
        return;
    }
    // si la dataSource de la grile contioent des dataItems
    if (grid.dataSource.total() == 0) {
        generateWithModal("Pas de CV à synchroniser pour ce talent!", "warning");
        return;
    }
    ShowSpinner();
    $.post({
        url: urlSynchroniserCVTalent,
        data: { idTalent: idTalent },
        success: function (response) {
            HideSpinner();
            if (response.success) {
                $("#AlerteCv").hide();
                console.log("done");
                generateWithModal(response.message, "success");
            } else {
                generateWithModal(response.message, "error");
            }
        }
    });
}

function onSelectTabReferevenceCV(e) {
    let tabStripSelected = $(e.item).children(".k-link").text();
    if (tabStripSelected == "Liste") {
        RefreshGrid("GridTalentCV");
    }
}

//Bouton Montre Grid ReferenceCV
function fnMonterTalentCV() {
    console.log("fnMonterTalentCV ")


    let dataItem = currentDataItem("GridTalentCV");
    if (dataItem == null)
        return;

    let dataItemPrev = getGridDataItemPrevious("GridTalentCV");
    // Si dataItemPrev == null, on ne peut pas monter plus haut
    if (dataItemPrev == null) {
        generateWithModal("Impossible de monter cette Référence.", 'warning');
        return;
    }

    // Si pas le meme chapitre,meme secteur d'activite, meme categorie d'oeuvre et la même année
    //avec le dataItem au dessus, on ne peut pas monter plus haut
    if (dataItemPrev.CHAP_CODE != dataItem.CHAP_CODE || dataItemPrev.SEAC_CODE != dataItem.SEAC_CODE
        || dataItemPrev.CATE_OEUV_CODE != dataItem.CATE_OEUV_CODE || dataItemPrev.RECV_ANNE != dataItem.RECV_ANNE) {
        generateWithModal("Impossible de monter cette Référence.", 'warning');
        return;
    }
    //console.log(dataItem);
    setItemRangReference(dataItem.RECV_ID, dataItemPrev.RECV_ID, "UP");
}

//Bouton Descendre Grid ReferenceCV
function fnDescendreTalentCV() {
    console.log("fnDescendreTalentCV ")
    let dataItem = currentDataItem("GridTalentCV");
    if (dataItem == null)
        return;

    let dataItemNext = getGridDataItemNext("GridTalentCV");
    // Si dataItemPrev == null, on ne peut pas monter plus haut
    if (!dataItemNext) {
        generateWithModal("Impossible de descendre cette Référence.", 'warning');
        return;
    }

    // Si pas le meme chapitre,meme secteur d'activite, meme categorie d'oeuvre et la même année
    //avec le dataItem au dessous, on ne peut pas descendre
    if (dataItemNext.CHAP_CODE != dataItem.CHAP_CODE || dataItemNext.SEAC_CODE != dataItem.SEAC_CODE
        || dataItemNext.CATE_OEUV_CODE != dataItem.CATE_OEUV_CODE || dataItemNext.RECV_ANNE != dataItem.RECV_ANNE) {
        generateWithModal("Impossible de descendre cette Référence.", 'warning');
        return;
    }
    setItemRangReference(dataItem.RECV_ID, dataItemNext.RECV_ID, "DOWN");
}

function setItemRangReference(selectedItemId, previousItemId, direction) {
    ShowSpinner();
    $.post(
        url = urlReferenceCVSetRang,
        data = { itemToMoveId: selectedItemId, itemToReplaceId: previousItemId, operation: direction },
        success = function (data) {
            HideSpinner();
            if (!data.success) {
                generateWithModal(data.error, 'error');
            } else {
                // refreshGrid
                //RefreshGrid("GridTalentCV");
                RefreshGridWithArgs("GridTalentCV", "SelectDataRowOnLoad", "RECV_ID", selectedItemId);

            }
        });

}



//***************************************************************************
// ************************   Grid Chapitre  ********************************
// **************************************************************************

function fnSetCVChapitreGrid() {
    let gridName = "GridTalentCVParametrage_chapitre"
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let contentTitle = "Chapitre : Liste ";
    let contentSubTitle = "";
    let talent = currentDataItem("GridTalent");
    if (talent != null) {
        contentSubTitle += kendo.format("<b>Talent :</b> {0}", talent.TalentFullName);
    }

    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);
}
function fnGetTalentCVID() {
    let idCurrentTalent = currentDataField("GridTalent", "TALE_ID");
    if (idCurrentTalent == null || idCurrentTalent == 0) {
        return;
    }
    return { idTalent: idCurrentTalent };
}

function fnSelectChapitreCV() {
    let item = currentDataItem("GridTalentCVParametrage_chapitre");
    if (item) {
        RefreshGrid("GridTalentCVParametrage_SecteurActiv");
    }
    else {
        return;
    }
}

//Bouton Monter de la grid GridTalentCVParametrage_chapitre
function fnMonterTalentCVParametrage_chapitre() {
    console.log("fnMonterTalentCVParametrage_chapitre ")
    let dataItem = currentDataItem("GridTalentCVParametrage_chapitre");
    if (dataItem == null)
        return;
    setItemRangChapitre(dataItem.id, "UP");
}
//Bouton Descendre de la grid GridTalentCVParametrage_chapitre
function fnDescendreTalentCVParametrage_chapitre() {
    console.log("fnDescendreTalentCVParametrage_chapitre ")
    let dataItem = currentDataItem("GridTalentCVParametrage_chapitre");
    if (dataItem == null)
        return;
    setItemRangChapitre(dataItem.id, "DOWN");
}

function fnMoveTopTalentCVParametrage_chapitre() {
    console.log("fnMoveTopTalentCVParametrage_chapitre ")
    let dataItem = currentDataItem("GridTalentCVParametrage_chapitre");
    if (dataItem == null)
        return;
    setItemRangChapitre(dataItem.id, "TOP");
}

function fnMoveBottomTalentCVParametrage_chapitre() {
    console.log("fnMoveBottomTalentCVParametrage_chapitre ")
    let dataItem = currentDataItem("GridTalentCVParametrage_chapitre");
    if (dataItem == null)
        return;
    setItemRangChapitre(dataItem.id, "BOTTOM");
}

function setItemRangChapitre(idrefchap, direction) {
    ShowSpinner();
    $.post(
        url = urlTalentCVChapitreSetRang,
        data = { idChap: idrefchap, operation: direction },
        success = function (data) {
            HideSpinner();
            if (!data.success) {
                generateWithModal(data.error, 'error');
            } else {
                // refreshGrid
                //RefreshGrid("GridTalentCVParametrage_chapitre");
                RefreshGridWithArgs("GridTalentCVParametrage_chapitre", "SelectDataRowOnLoad", "Id", idrefchap);
            }
        });
}


//**********************************************************************************
// ************************   Grid Secteur activite ********************************
//**********************************************************************************

// ************************    Evènement DataBind de la grid  GridTalentCVParametrage_SecteurActiv  ********************************
function fnSetCVSecteurActivGrid(e) {
    let gridName = "GridTalentCVParametrage_SecteurActiv"
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let contentTitle = "Secteur Activite : Liste ";
    let contentSubTitle = "";
    let chapLibelle = currentDataField("GridTalentCVParametrage_chapitre", "CHAP_LIBE");
    let talent = currentDataItem("GridTalent");

    if (chapLibelle != null) {
        contentSubTitle += kendo.format("<b>Chapitre :</b> {0} ", chapLibelle);
    }
    if (talent != null) {
        contentSubTitle += kendo.format(" &nbsp&nbsp<b>Talent :</b> {0}", talent.TalentFullName);
    }

    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);
}

function JsParamsListRead_TalentCV_SecteurActiv() {
    let critereItem = {
        CritereItemId: currentDataField("GridTalent", "TALE_ID"),
        CritereSelection: currentDataField("GridTalentCVParametrage_chapitre", "CHAP_CODE")
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//Bouton grid Secteur activité Monter
function fnMonterTalentCVParametrage_SecteurActiv() {
    console.log("fnMonterTalentCVParametrage_SecteurActiv ")
    let dataItem = currentDataItem("GridTalentCVParametrage_SecteurActiv");
    if (dataItem == null)
        return;
    setItemRangSecteurActivite(dataItem.id, "UP");
}

//Bouton Descendre grid Secteur activité
function fnDescendreTalentCVParametrage_SecteurActiv() {
    console.log("fnDescendreTalentCVParametrage_SecteurActiv ")
    let dataItem = currentDataItem("GridTalentCVParametrage_SecteurActiv");
    if (dataItem == null)
        return;
    setItemRangSecteurActivite(dataItem.id, "DOWN");
}

//Bouton en haut grid Secteur activité
function fnMoveTopTalentCVParametrage_SecteurActiv() {
    console.log("fnMoveTopTalentCVParametrage_SecteurActiv ")
    let dataItem = currentDataItem("GridTalentCVParametrage_SecteurActiv");
    if (dataItem == null)
        return;
    setItemRangSecteurActivite(dataItem.id, "TOP");
}

//Bouton en bas grid Secteur activité
function fnMoveBottomTalentCVParametrage_SecteurActiv() {
    console.log("fnMoveBottomTalentCVParametrage_SecteurActiv ");
    let dataItem = currentDataItem("GridTalentCVParametrage_SecteurActiv");
    if (dataItem == null)
        return;
    setItemRangSecteurActivite(dataItem.id, "BOTTOM");
}

function setItemRangSecteurActivite(idrefSec, direction) {
    ShowSpinner();
    $.post(
        url = urlTalentCVSecteurSetRang,
        data = { idRefSec: idrefSec, operation: direction },
        success = function (data) {
            HideSpinner();
            if (!data.success) {
                generateWithModal(data.error, 'error');
            } else {
                // refreshGrid
                // RefreshGrid("GridTalentCVParametrage_SecteurActiv");
                RefreshGridWithArgs("GridTalentCVParametrage_SecteurActiv", "SelectDataRowOnLoad", "Id", idrefSec);
            }

        });
}

    //***************************************************************************
    //*************************Grid Chapitre_SecteurActivite*********************
    //***************************************************************************
function JsParamsListRead_TalentCV_Parametrage_Avance() {
        let critereItem = {
            CritereItemId: currentDataField("GridTalent", "TALE_ID")           
        }
        let param = {
            critere: critereItem
        }
        return param;
    }
    function fnSetCVParametrage_AvanceGrid(e) {
        let gridName = "GridTalentCVParametrage_Avance"
        // Supprimer le titre s'il existe
        let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
        let titleDiv = $(elemTitleSelector);
        titleDiv.remove();
        let contentTitle = "Liste ";
        let contentSubTitle = "";
        let talent = currentDataItem("GridTalent");        
        if (talent != null) {
            contentSubTitle += kendo.format("<b>Talent :</b> {0}",talent.TalentFullName);
        }
        // Insérer le titre
        elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
        let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
        $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);
    }
    //Bouton Monter grid Chapitre_Secteur activité 
    function fnMonterTalentCVParametrage_Avance() {
        console.log("fnMonterTalentCVParametrageAvancés_ChapitreSecteurActiv ")
        let dataItem = currentDataItem("GridTalentCVParametrage_Avance");
        if (dataItem == null)
            return;
        setItemRangParametrage_Avance(dataItem.id, "UP");
    }

    //Bouton Descendre grid Chapitre_Secteuractivité
    function fnDescendreTalentCVParametrage_Avance() {
        console.log("fnDescendreTalentCVParametrageAvancés_ChapitreSecteurActiv ")
        let dataItem = currentDataItem("GridTalentCVParametrage_Avance");
        if (dataItem == null)
            return;
        setItemRangParametrage_Avance(dataItem.id, "DOWN");
    }

    //Bouton en haut grid Chapitre_Secteuractivité
    function fnMoveTopTalentCVParametrage_Avance() {
        console.log("fnMoveTopTalentCVParametrageAvancés_ChapitreSecteurActiv")
        let dataItem = currentDataItem("GridTalentCVParametrage_Avance");
        if (dataItem == null)
            return;
        setItemRangParametrage_Avance(dataItem.id, "TOP");
    }

    //Bouton en bas grid Chapitre_Secteuractivité
    function fnMoveBottomTalentCVParametrage_Avance() {
        console.log("fnMoveBottomTalentCVParametrageAvancés_ChapitreSecteurActiv");
        let dataItem = currentDataItem("GridTalentCVParametrage_Avance");
        if (dataItem == null)
            return;
        setItemRangParametrage_Avance(dataItem.id, "BOTTOM");
    }
    function setItemRangParametrage_Avance(idparams, direction) {
        ShowSpinner();
        $.post(
            url = urlTalentCVParametrage_AvanceSetRang,
            data = { idParams: idparams, operation: direction },
            success = function (data) {
                HideSpinner();
                if (!data.success) {
                    generateWithModal(data.error, 'error');
                } else {
                    // refreshGrid
                    //RefreshGrid("GridTalentCVParametrage_Avance");
                    RefreshGridWithArgs("GridTalentCVParametrage_Avance", "SelectDataRowOnLoad", "Id", idparams);
                }
            });
    }

