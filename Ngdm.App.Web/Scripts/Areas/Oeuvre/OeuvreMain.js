function GetCurrentOeuvre() {
    return { idOeuvre: currentDataField("GridOeuvre", "OEUV_ID") }
}

function DisplayData_Oeuvre(zone) {

    if (zone == "TabOeuvreListe") {
        navigationContext.fnSetTabContentGridTitle(zone, "GridOeuvre");
        return;  // Ne pas recharger la liste
    }

    let idOeuvre = currentDataField("GridOeuvre", "OEUV_ID");
    if (idOeuvre == null)
        return;

    // La div liste est toujours le premier enfant exemple TabOeuvreListe > oeuvreList
    let targetDivListSelector = "div#" + zone + " > div:eq(0)";
    // La div details est toujours le deuxième enfant exemple TabOeuvreListe > oeuvreDetails
    let targetDivDetailSelector = "div#" + zone + " > div:eq(1)";
    // Si pas de div liste imbriquée, le rendu sera directement  dans la zone
    if ($(targetDivListSelector).length == 0)
        targetDivListSelector = "div#" + zone;


    let serviceName = zone.replace("Tab", "");
    let targetDiv = $("div#" + zone);
    let urlList = eval("url" + serviceName);

    console.log("zone", zone);
    console.log("urlList", urlList);
    ShowSpinner();
    $.get(
    url = urlList,
    data = { idOeuvre: idOeuvre },
    success = function (data) {
        HideSpinner();
        $("#affaireMgList, #affairePrcList").html(""); // SST le 14/06/17 sin  on ctrl kendo en double
        $(targetDivListSelector).html(data);
    });
}


function fnVisualiserOeuvre(e) {
    let idOeuvre = currentDataField("GridOeuvre", "OEUV_ID");
    if (idOeuvre == null)
        return;
    FnEdit_Oeuvre(idOeuvre)
}
function fnModifierOeuvre(e) {
    let idOeuvre = currentDataField("GridOeuvre", "OEUV_ID");
    if (idOeuvre == null || idOeuvre == 0)
        return;
    FnEdit_Oeuvre(idOeuvre)
}

function fnAjouterOeuvre(e) {
    // Si on n'a pas sélectioné une catégorie, d'oeuvre, on ne peut pas continuer
    let catOeuvreCombo = $("#CritereFiltre_Oeuvre_ListOeuvre").data("kendoDropDownList");
    let categorieOeuvre = catOeuvreCombo.dataItem().Value;
    if (!categorieOeuvre) {
        // Popup message
        showDialogOk("Sélectionner une catégorie d'oeuvre", mustSelectCategorieCallback);
        return;
    }
    CreateOeuvre(categorieOeuvre); //Oeuvre id=0 => ajout
}

function mustSelectCategorieCallback() {
    let catOeuvreCombo = $("#CritereFiltre_Oeuvre_ListOeuvre").data("kendoDropDownList");
    // Auto-déployer la combobox
    catOeuvreCombo.open()
}


function CreateOeuvre(categorieOuvre) {
    var data = { categorie: categorieOuvre };
    ShowSpinner();
    $.ajax({
        url: urlOeuvreCreate,
        data: data,
        success: function (response) {
            //tabLoaded = [1, 0, 0, 0, 0];
            $("div#oeuvreDetails").html(response)
            // Cacher la zone liste
            $("div#oeuvreList").hide();
            // Binding MVVM
            //correction bug reccette 
            //lorsqu'on rentre une oeuvre 
            //Long métrage a partir de la gdm web  
            //elle se presente dans la vb comme une 
            //oeuvre de type adami
            viewModelContext.bindViewModel_Oeuvre(oeuvreRawDataItem);
            viewModelOeuvre.set("OEUV_ADAP", " ");
            viewModelOeuvre.set("OEUV_REAL", " ");
            viewModelOeuvre.set("OEUV_AUTE", " ");
            // Montrer la zone Détails
            $("div#oeuvreDetails").show();
            HideSpinner();

        }
    });
}

function FnEdit_Oeuvre(idOeuvre) {
    var data = { id: idOeuvre };
    ShowSpinner();
    $.ajax({
        url: urlOeuvreDetail,
        data: data,
        success: function (response) {
            //tabLoaded = [1, 0, 0, 0, 0];
            $("div#oeuvreDetails").html(response)
            // Cacher la zone liste
            $("div#oeuvreList").hide();
            // Binding MVVM
            viewModelContext.bindViewModel_Oeuvre(oeuvreRawDataItem);
            // Montrer la zone Détails
            $("div#oeuvreDetails").show();
            HideSpinner();

        }
    });
}

function fnBeforeSaveOeuvreData() {
    if (viewModelOeuvre.checkOeuvreDoublon() == true) {
        showDialogYesNo("Des doublons ont été trouvés, voulez-vous les visualiser ?", fnconfirmOeuvreDoublon_CallBack);
    } else {
        SaveOeuvreData();
    }
}

function fnconfirmOeuvreDoublon_CallBack(response) {
    if (response == false) {
        showDialogYesNo("Souhaitez-vous valider cette oeuvre ?", fnconfirmSaveOeuvreDoublon_CallBack);
    } else {
        let dataBindings = { DataMember: "OEUV_DOUB_ID", DataText: "OEUV_DOUB_TITR", DataSelectionMember: "OEUV_ID", DataSelectionText: "OEUV_TITR" };
        ListDataItem_Picker("Selector_ListOeuvreDoublons", 'Doublons Oeuvres', '1150px', '600px', false, false, dataBindings, true);
    }
}
function fnconfirmSaveOeuvreDoublon_CallBack(response) {
    if (response == true) {
        SaveOeuvreData();
    } else
        return;
}
function fnFermerDoublonsOeuvre() {
    $("div#selector-content").data("kendoWindow").close();
    showDialogYesNo("Souhaitez-vous valider cette oeuvre ?", fnconfirmSaveOeuvreDoublon_CallBack);
}

function fnVisualiserDoublonsOeuvre() {
    let idOeuvre = currentDataField("GridOeuvre", "OEUV_ID");
    if (idOeuvre == null || idOeuvre == 0)
        return;
    PreviewItemUtils.fnPreviewItemDetails("Oeuvre", idOeuvre, 2);
}
function SaveOeuvreData() {
    viewModelOeuvre.save();
}

function fnSupprimerDefinitifOeuvre() {
    let item = currentDataItem("GridOeuvre");
    if (item == null)
        return;
    let actionDroit = $(event.target).attr("btn-action-droit");
    if (hasDroit(parseInt(actionDroit)) == false) {
        generateWithModal("Vous n'avez pas le droit d'effectuer cette action.", "error");
        return;
    }
    let definitif = "oui";
    showDialogYesNo("Etes vous sûr de vouloir supprimer définitivement cette oeuvre ?", fnSupprimerOeuvre_CallBack, definitif);
}

function fnSupprimerOeuvre() {
    let item = currentDataItem("GridOeuvre");
    if (item == null)
        return;
    let actionDroit = $(event.target).attr("btn-action-droit");
    if (hasDroit(parseInt(actionDroit)) == false) {
        generateWithModal("Vous n'avez pas le droit d'effectuer cette action.", "error");
        return;
    }
    let definitif = "non";
    showDialogYesNo("Etes vous sûr de vouloir supprimer cette oeuvre ?", fnSupprimerOeuvre_CallBack, definitif);
}

function fnSupprimerOeuvre_CallBack(response, definitif) {
    if (response == false) {
        return;
    }
    let item = currentDataItem("GridOeuvre");
    item = cloneObject(item)
    item = toJsonDates(item);
    ShowSpinner();
    $.post({
        url: urlOeuvreBeforeDelete,
        data: item,
        success: function (rules) {
            HideSpinner();
            if (rules && rules.length > 0) {
                // S'il y a certaines règles de validation de suppression, 
                // il faut les faire accepter toutes par l'utilisateur
                // avant de procéder à la supression
                let rulesSummary = "";
                rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                //rulesSummary += "Etes vous sûr de vouloir supprimer cette oeuvre ?";
                //showDialogOkCancel(rulesSummary, DeleteOeuvre);
                showDialogOk(rulesSummary);
            } else {
                // Si aucune règle de validation de suppression n'a été renvoyée
                // Appeler le traitement d'écriture dans la base de données
                DeleteOeuvre(definitif);
            }
        }
    });

}
function DeleteOeuvre(suppDefintif) {
    let item = currentDataItem("GridOeuvre");
    item = cloneObject(item)
    item = toJsonDates(item);
    let suppPhysiq = suppDefintif == "oui" ? true : false;
    ShowSpinner();
    $.post({
        url: urlOeuvreDelete,
        data: { item: item, suppressionPhysique: suppPhysiq },
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log(response.message)
                generateWithModal("Erreur lors de la suppression de  l'oeuvre !", "error");
            } else {
                DataDeleted();
                // Rafraîchir la liste
                GridResetFilter("GridOeuvre");
                RefreshGrid("GridOeuvre");
            }
        }
    });
}

//function DeleteDefOeuvre() {
//    let item = currentDataItem("GridOeuvre");
//    item = cloneObject(item)
//    item = toJsonDates(item);
//    ShowSpinner()
//    $.post({
//        url: urlOeuvreDeleteDefinitif,
//        data: item,
//        success: function (response) {
//            HideSpinner();
//            if (response.success == false) {
//                displaySaveErrors(response.errors);
//            } else {
//                DataDeleted();
//                // Rafraîchir la liste
//                RefreshGrid("GridOeuvre");
//            }
//        }
//    });
//}

function fn_tydf_code_oeuvrearchive_onchanged(elm) {

}

/*####################  Historique PRODUCTEUR #####################################*/

function btn_oeuvreoeuvhistprod_modifiercontractant_onclick(e) {
    // on accepte de modifier le contractant de l'oeuvre si elle n'est utilisée dans aucune affaire sinon elle doit être mutée
    if (viewModelOeuvre.hasSaisieContractant() == false) {
        showDialogOk(kendo.format("Aucun {0} n'a été saisi.", viewModelOeuvre.LabelProducteurNouveau.toLowerCase()));
    } else {
        if (viewModelOeuvre.IsOeuvreDansAffaire) {
            showDialogOk(kendo.format("Cette oeuvre est utilisée dans une ou plusieurs affaires.\nSon {0} ne peut pas être modifié.", viewModelOeuvre.LabelProducteur.toLowerCase()));
        } else {
            showDialogYesNo("Etes-vous sûr de vouloir modifier le producteur de cette oeuvre ?", fn_ModifProducteur_CallBack)
        }
    }
}
function fn_ModifProducteur_CallBack() {
    // Dans ce cas, on a accepté la modif
    // on met à jour le producteur courant
    viewModelOeuvre.setContCourFromContNew();
}

function btn_oeuvreoeuvhistprod_mutercontractant_onclick(e) {

    if (viewModelOeuvre.hasSaisieContractant() == false) {
        showDialogOk(kendo.format("Aucun {0} n'a été saisi.", viewModelOeuvre.LabelProducteurNouveau.toLowerCase()));
    } else {
        if (viewModelOeuvre.UserHasDroitMuter) {
            showDialogYesNo(kendo.format("Voulez-vous garder l'ancien {0} dans l'historique ?", viewModelOeuvre.LabelProducteur.toLowerCase()), fn_MuterProducteur_CallBack_UpdateHisto);
            // Si on a le droit muter, indépendemment de l'écriture dans historique ou pas
            // on met à jour le producteur courant
            viewModelOeuvre.setContCourFromContNew();
        } else {
            showDialogYesNo(kendo.format("{0} : Etes-vous sûr de vouloir muter le contractant de cette oeuvre ?", viewModelOeuvre.LabelProducteur.toLowerCase()), fn_MuterProducteur_CallBack_Update)
        }
    }
}


function fn_MuterProducteur_CallBack_UpdateHisto() {
    // on arrive ici , si on a répondu "Ou" à la question  
    //"Voulez-vous garder l'ancien {0} dans l'historique ?"
    viewModelOeuvre.set("InsertHistoProducteur", true);
}

function fn_MuterProducteur_CallBack_Update() {
    // on arrive ici , si on n'a pas le droit Muter et si on a répondu "Oui"  à la question
    //"Etes-vous sûr de vouloir muter le contractant de cette oeuvre ?"
    viewModelOeuvre.set("InsertHistoProducteur", true);
    // on met à jour le producteur courant
    viewModelOeuvre.setContCourFromContNew();
}


/*####################  Historique TITRE #####################################*/

function btn_oeuvreoeuvhistprod_modifiertitre_onclick(e) {
    // on accepte de modifier le titre de l'oeuvre si elle n'est utilisée dans aucune affaire sinon elle doit être mutée
    if (viewModelOeuvre.hasSaisieTitre() == false) {
        showDialogOk("Aucun nouveau titre n'a été saisi.");
    } else {
        if (viewModelOeuvre.IsOeuvreDansAffaire) {
            showDialogOk("Cette oeuvre est utilisée dans une ou plusieurs affaires.\nSon titre ne peut pas être modifié.");
        } else {
            showDialogYesNo("Etes-vous sûr de vouloir modifier le titre  de cette oeuvre ?", fn_ModifOeuvreTitre_CallBack)
        }
    }
}

function fn_ModifOeuvreTitre_CallBack() {
    // Dans ce cas, on a accepté la modif
    // on met à jour le titre de l'oeuvre
    viewModelOeuvre.setTitreFromTitreNew();
}


function btn_oeuvreoeuvhistprod_mutertitre_onclick(e) {

    if (viewModelOeuvre.hasSaisieTitre() == false) {
        showDialogOk("Aucun nouveau titre n'a été saisi.");
    } else {
        if (viewModelOeuvre.UserHasDroitMuter) {
            showDialogYesNo("Voulez-vous garder l'ancien titre dans l'historique ?", fn_MuterOeuvreTitre_CallBack_UpdateHisto);
            // Si on a le droit muter, indépendemment de l'écriture dans historique ou pas
            // on met à jour le titre
            viewModelOeuvre.setTitreFromTitreNew();
        } else {
            showDialogYesNo("Etes-vous sûr de vouloir muter le titre de cette oeuvre ?", fn_MuterOeuvreTitre_CallBack_Update)
        }
    }
}

function btn_oeuvre_supprimerhistotitre_onclick(e) {
    // passer le 2ème arg. silment à true, pour mettre un message "sur mesure"
    // au lieu du message par défaut "Veuillez sélectionner un enregistrement !"
    let histTitreItem = currentDataItem("SubGridOeuvreHistorique_Titre", true);
    if (histTitreItem == null) {
        showDialogOk("Aucune historique de titre de l'oeuvre n'a été sélectionnée");
        return;
    }
    showDialogYesNo(kendo.format("Voulez-vous supprimer l'ancien titre de cette oeuvre :\n \"{0}\" ? ", histTitreItem.HIST_TITR_LIBE), OeuvreHistoTitre_Delete_CallBack, histTitreItem)
}

function OeuvreHistoTitre_Delete_CallBack(userResponse, histItem) {
    if (userResponse == false) // L'utilisateur a répondu par "Non"
        return;

    ShowSpinner()
    $.post({
        url: urlOeuvreHistoTitreDelete,
        data: { histItemId: histItem.HIST_TITR_ID },
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("SubGridOeuvreHistorique_Titre");
            }
        }
    });
}


function fn_MuterOeuvreTitre_CallBack_UpdateHisto() {
    // on arrive ici , si on a répondu "Ou" à la question  
    //"Voulez-vous garder l'ancien {0} dans l'historique ?"
    viewModelOeuvre.set("InsertHistoTitre", true);
}

function fn_MuterOeuvreTitre_CallBack_Update() {
    // on arrive ici , si on n'a pas le droit Muter et si on a répondu "Oui"  à la question
    //"Etes-vous sûr de vouloir muter le titre de cette oeuvre ?"
    viewModelOeuvre.set("InsertHistoTitre", true);
    // on met à jour le titre de l'oeuvre
    viewModelOeuvre.setTitreFromTitreNew();
}


function OnCustomEditPopupGridItem_ArchiveFinancement(dataItem) {
    viewModelContext.bindViewModel_OeuvreArchive(dataItem);
}
function fnGererLesCompteursCompteurOeuvre() {

    if (!viewModelContextSearch.ListCompteurOeuvre.CritereType) {
        generateWithModal("Sélectionner le type de compteur", "error");
        return;
    }

    let itemOeuvre = currentDataItem("GridOeuvre");
    let oeuvID = itemOeuvre.OEUV_ID;
    let titreOeuv = itemOeuvre.OEUV_TITR;
    let sousType = viewModelContextSearch.ListCompteurOeuvre.CritereSousType;
    if (viewModelContextSearch.ListCompteurOeuvre.CritereType == 'PAS')
        sousType = (sousType == null) ? 'PAS' : sousType;
    navigationContext.showAreaOpenWindow('compteur', oeuvID + "$"
        + viewModelContextSearch.ListCompteurOeuvre.CritereType + "$"
        + itemOeuvre.CATE_OEUV_CODE + "$" + sousType + "$"
        + titreOeuv + "$");
}