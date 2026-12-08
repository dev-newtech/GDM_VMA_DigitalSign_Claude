//**********************************************************************************************************
// ************************    Evènement DataBind de la grid  ********************************
// ************************    se déclenche au chargement
//**********************************************************************************************************
function fnSetAffectationGrid(e) {
    let gridName = "GridAffectation"
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let contentTitle = "Affectations multiples : Listes ";
    let popupTitle = kendo.format("<div class=\"col-md-12\"><div class=\"col-md-6\"><div class=\"form-group\">MVT N° {0}</div> <div class=\"form-group\">Type :{1}</div><div class=\"form-group\"> Libellé :{2} {3}</div></div><div class=\"col-md-6\"><div class=\"form-group\">Date: {4} </div><div class=\"form-group\">Sens : {5}</div><div class=\"form-group\">Montant : {6}</div><div class=\"form-group\">Solde : {7}</div></div></div>"
                , viewModelMvtFond.MVTF_NUME_OPER
                , viewModelMvtFond.TYMO_CODE
                , viewModelMvtFond.MVTF_LIBE_OPE1
                , viewModelMvtFond.MVTF_LIBE_OPE2
                , kendo.format("{0:dd/MM/yyyy}", viewModelMvtFond.MVTF_DATE_OPER)
                , viewModelMvtFond.MVTF_SENS_fn()
                , formatDecimal(viewModelMvtFond.MVTF_MONT, 2)
                , formatDecimal(viewModelMvtFond.MVTF_SOLD, 2)
                );
    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitleAffectationMultiple'><h4>{0}</h4>{1}</div>", contentTitle, popupTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    // SST : 28/11/2018
    // Supprimer le titre existant s'il existe 
    // sinon aprés le delete --> data_read -->
    // il sera en double
    $("#GridTitleAffectationMultiple").remove();
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);

    // Affichage initial des boutons toolbar de la grid 
    if (!viewModelMvtFond.VisualiserCall || viewModelMvtFond.VisualiserCall == false)
        setGridAffectationToolbar("READ")
    else
        setGridAffectationToolbar("PREVIEW")

}

// Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
function setGridAffectationToolbar(mode) {

    let btnAjouter = GridToolbarBtnAction("GridAffectation", "Ajouter");
    let btnSupprimer = GridToolbarBtnAction("GridAffectation", "Supprimer");
    let btnModifier = GridToolbarBtnAction("GridAffectation", "Modifier");
    let btnVisualiser = GridToolbarBtnAction("GridAffectation", "Visualiser");
    let btnFermer = GridToolbarBtnAction("GridAffectation", "Fermer");

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if ($("#GridAffectation").data("kendoGrid").dataSource.total() == 0) {
                btnAjouter.enable(true);
                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnVisualiser.enable(true);
            }
            else {
                if (btnAjouter)
                    btnAjouter.enable(true);
                btnSupprimer.enable(true);
                btnModifier.enable(true);
                btnVisualiser.enable(true);
            } break;

        case "ADD":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnVisualiser.enable(false);
            break;
        case "UPDATE":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnVisualiser.enable(false);
            break;
        case "PREVIEW":
            btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnVisualiser.enable(true);
            break;
    }
}
function SelectAffectationMultiple(e) {
    if ($("#GridAffectationPopup").data("kendoGrid")) {
        return;
    }
    else {
        let grid = $("#GridAffectation").data("kendoGrid");
        var model = grid.dataItem(grid.select());
        let viewModel = cloneObject(model);
        /* SST 29/11/2018 */
        // Si le montant du MvtFond a changé il faut mettre à jour 
        // MVTF_MONT et MVTF_SOLD du item Affetcation car dans le C#
        // dans public VMAffectation MAJAffectationForDelete(EFDbContext _context, VMAffectation itemAffecta)
        // on doit utiliser les nouveaux montant / solde modifié par l'utilisateur et non pas 
        // encore été enregistrés en base
        /* BEGIN Modif */
        viewModel.MVTF_MONT = formatDecimal(viewModelMvtFond.MVTF_MONT, 2);
        viewModel.MVTF_SOLD = formatDecimal(viewModelMvtFond.MVTF_SOLD, 2);

        /* END Modif */
        viewModelContext.bindViewModel_AffectationMultiple(viewModel);
        // Le viewModel initialement n'est pas éditable
        viewModelAffectationMultiple.set("isEditable", false);
        // Gestion des boutons Toobar 
        if (!viewModelMvtFond.VisualiserCall || viewModelMvtFond.VisualiserCall == false)
            setGridAffectationToolbar("READ")
        else
            setGridAffectationToolbar("PREVIEW")
        // Rendre visible la zone détails
        $("div#AffectationMultipleDetail").fadeIn();
    }

}

function fnAjouterAffectation() {
    setElemProgress("affectationMultipleList", true);
    $.post({
        url: urlGetAffectationFromMvtFond,
        data: viewModelMvtFond.getJSON(),
        success: function (itemAffecta) {
            setElemProgress("affectationMultipleList", false);
            //MCA 23/03/2018
            //http://nbconseil-helpdesk.com/cockpit/tickets/edit/270
            let typeMvtFond = viewModelMvtFond.TYMO_CODE;
            if (typeMvtFond == "VIR" || typeMvtFond == "CHV")
                itemAffecta.ENCA_TYPE = 'COM';
            else
                itemAffecta.ENCA_TYPE = 'TAL';
            // Binding MVVM
            viewModelContext.bindViewModel_AffectationMultiple(itemAffecta);
            // Le viewModel devient éditable
            viewModelAffectationMultiple.set("isEditable", true);
            // Gestion des boutons Toobar de la GridCompteurDetail
            setGridAffectationToolbar("ADD");
            // Rendre visible la zone détails
            $("div#AffectationMultipleDetail").fadeIn();
            // scroller au début de la liste
            let grid = $("#GridAffectation").data("kendoGrid");
            grid.content.scrollTop(grid.tbody.height());
        }
    });

}
function fnModifierAffectation() {
    let idAffecta = currentDataField("GridAffectation", "ENCA_ID");
    if (idAffecta == null)
        return;
    // Le viewModel devient éditable
    //viewModelAffectationMultiple.set("isEditable", true);

    // Rendre visible la zone détails
    $("div#AffectationMultipleDetail").fadeIn();
    /*
    fnChangeRubCode(e)
    */
    if (viewModelAffectationMultiple.ENCA_TYPE != 'OD') {
        setElemProgress("AffectationMultipleDetail", true);
        $.post({
            url: urlRechercheInfoFacture,
            data: { numFact: viewModelAffectationMultiple.FACT_NUME, typeAffectationMono: viewModelAffectationMultiple.ENCA_TYPE },
            success: function (response) {
                setElemProgress("AffectationMultipleDetail", false);
                if (response.dataRule.Message) {
                    generateWithModal(response.dataRule.Message, "error");
                    return
                }
                else
                    openPopupAffectationType();
            }
        });
    } else {
        openPopupAffectationType();
    }

}
function openPopupAffectationType() {
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridAffectationToolbar("UPDATE");
    setElemProgress("AffectationMultipleDetail", true);
    $.post({
        url: urlGetAffectationFromAffectationMultiple,
        data: { item: viewModelAffectationMultiple.getJSON() },
        success: function (itemAffecta) {
            setElemProgress("AffectationMultipleDetail", false);
            itemAffecta.level = 2;
            //http://nbconseil-helpdesk.com/cockpit/tickets/edit/638
            if (viewModelMvtFond.MVTF_SOLD != 0) {
                itemAffecta.MVTF_MONT = viewModelMvtFond.MVTF_MONT;
                itemAffecta.MVTF_SOLD = viewModelMvtFond.MVTF_SOLD;
            }
            let urlPopup;
            switch (viewModelAffectationMultiple.ENCA_TYPE) {
                case 'TAL':
                    itemAffecta.levelPopupCumul = 3;
                    urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationTalent.html";
                    navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationTalent', itemAffecta, 'AffectationTalent', 1150, 900, 2);

                    break;
                case 'COM':
                    urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationCommission.html";
                    navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationCommission', itemAffecta, 'AffectationCommission', 1150, 640, 2);

                    break;
                case 'OD':
                    urlPopup = urlMvvmViewsPopupBaseUrl + "/AffectationOD.html";
                    navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupAffectationOD', itemAffecta, 'AffectationOD', 800, 300, 2);

                    break
            }
        }
    });
}
function fnSupprimerAffectation() {
    let idAffecta = currentDataField("GridAffectation", "ENCA_ID");
    if (idAffecta == null)
        return;
    //voir avec sst => passage du sens du mvtFond en mode statique
    let sensMvtFond = viewModelMvtFond.MVTF_SENS_fn();
    viewModelAffectationMultiple.set("MVTF_SENS", sensMvtFond)
    setElemProgress("affectationMultipleList", true);
    $.post({
        url: urlDestroyAffectation,
        data: { item: viewModelAffectationMultiple.getJSON() },
        success: function (response) {
            setElemProgress("affectationMultipleList", false);
            if (response.success == false) {
                displaySaveErrors(response.errors);
                showDialogOk("Le solde de l'échéance ne peut être supérieur au montant de départ")
            } else {
                //response.result
                viewModelMvtFond.set('MVTF_SOLD', response.result.MVTF_SOLD);
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("GridAffectation");
                $('#AffectationMultipleDetail').hide();
            }
        }
    });

}
function fnVisualiserAffectation(e) {
    // Sélection obligatoire d'une ligne
    let currentItem = currentDataItem("GridAffectation");
    if (currentItem == null)
        return;
    $.post({
        url: urlGetAffectationFromAffectationMultiple,
        data: { item: viewModelAffectationMultiple.getJSON() },
        success: function (itemAffecta) {
            switch (currentItem.ENCA_TYPE) {
                case "TAL":
                    viewModelAffectationMultiple.visualiserAffectationTalent(itemAffecta);
                    break;
                case "COM":
                    viewModelAffectationMultiple.visualiserAffectationCommission(itemAffecta);
                    break;
                case "OD":
                    viewModelAffectationMultiple.visualiserAffectationOD(itemAffecta);
                    break;
            }
        }
    })
}
function fnFermerAffectation(listMode) {
    if (viewModelMvtFond.VisualiserCall) {
        if (!listMode) {
            navigationContext.closeKendoWindow();
        }
        //MCA 13/09/2018
        // cmettre VisualiserCall = false aprés le close
        // car l'action close est appelé el double 
        // donc dans le 2éme appel va affecter  VisualiserCall à false 
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/288
        viewModelMvtFond.set("VisualiserCall", false)
        return;
    }
    //|| ($("#GridAffectation").data("kendoGrid").dataSource.total() == 0
    if (viewModelMvtFond.MVTF_SOLD == 0) {
        if (!listMode)
            navigationContext.closeKendoWindow();
        //MCA : 08/02/2018 : appel du visualiser depuis Remise de chèques
        if (currentDataItem("GridRemiseDeCheques") != null) {
            return;
        }
        //MCA : en cas de visualiser pas besoin du save .
        if (!viewModelMvtFond.VisualiserCall || viewModelMvtFond.VisualiserCall == false) {
            viewModelMvtFond.save();
        }
    }
    else {
        let msg = "Vous devez solder le mouvement de fond  avant de quitter les affectations."
        showDialogOk(msg, fnConfirmerAnnulaltion_CallBack)
    }
    viewModelMvtFond.set("VisualiserCall", false)

}
function fnConfirmerAnnulaltion_CallBack() {

    let msg = "Si vous confirmez cette annulation toutes les créations/modifications/suppressions sur les affectations et le mouvement de fond seront perdues. Confirmez vous l'annulation ?  Confirmation d'annulation";
    showDialogYesNo(msg, fnAnnulaltion_CallBack)
}
function fnAnnulaltion_CallBack(reponse) {
    if (reponse == false) {
        return;
    }
    setElemProgress("affectationMultipleList", true);
    $.post({
        url: urlAnnulerAffectationAndMVt,
        data: { item: viewModelMvtFond.getJSON() },
        success: function (response) {
            setElemProgress("affectationMultipleList", false);
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                navigationContext.closeKendoWindow();
                RefreshGrid("GridMvtFond");
                $("div#MvtFondView").fadeOut();
            }

        }
    });

    //Call cAffectation.AnnulationTrans
}