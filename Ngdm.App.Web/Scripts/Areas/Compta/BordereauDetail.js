//**********************************************************************************************************
// ************************    Evènement DataBind de la grid  ********************************
// ************************    se déclenche au chargement
//**********************************************************************************************************
function fnSetBordereauDetailGrid(e) {
    let gridName = "GridBordereauDetail"
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let numBord = 0;
    if (viewModelRemiseDeCheques)
        numBord = viewModelRemiseDeCheques.BORD_ID;
    let montant = 0;
    let nbCheq = 0;
    nbCheq = $("#GridBordereauDetail").data("kendoGrid").dataSource.total();
    let items = $("#GridBordereauDetail").data("kendoGrid").dataSource.data();
    if (nbCheq > 0)
        items.forEach(function (item) {
            montant += item.MVTF_MONT;
        });
    
    let contentTitle = kendo.format("Detail du bordereau n° {0}", numBord);
    let contentSubTitle = "";
    if (viewModelRemiseDeCheques) {
        contentSubTitle = kendo.format("<div class=\"col-md-12\"><div class=\"col-md-4\"><div class=\"form-group\">{0} </div><div class=\"form-group\">nb Chèques:   {1}</div></div><div class=\"col-md-4\"><div class=\"form-group\"> Date de selection : {2}</div><div class=\"form-group\"> Montant  :{3}</div></div></div>  "
                           , viewModelRemiseDeCheques.COUT_LIBE,
                             toDecimalValue(nbCheq),
                            kendo.format("{0:dd/MM/yyyy}", viewModelRemiseDeCheques.BORD_DATE),
                             toDecimalValue(montant)
                );
    }
    elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);

    setGridBordereauDetailToolbar("READ")
}

// Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
function setGridBordereauDetailToolbar(mode) {

    let btnInclureTous = GridToolbarBtnAction("GridBordereauDetail", "InclureTous");
    let btnInclureCHA = GridToolbarBtnAction("GridBordereauDetail", "InclureCHA");
    let btnInclureCHV = GridToolbarBtnAction("GridBordereauDetail", "InclureCHV");
    let btnExclure = GridToolbarBtnAction("GridBordereauDetail", "Exclure");
    let btnFermer = GridToolbarBtnAction("GridBordereauDetail", "Fermer");
    switch (mode) {
        case "READ":
            if (viewModelRemiseDeCheques) {
                if (viewModelRemiseDeCheques.isCallFromVisualiser == true) {
                    btnInclureTous.enable(false);
                    btnInclureCHA.enable(false);
                    btnInclureCHV.enable(false);
                    btnExclure.enable(false);
                    return;
                }
            }
            btnInclureTous.enable(true);
            btnInclureCHA.enable(true);
            btnInclureCHV.enable(true);
            btnExclure.enable(true); 
            break;
        case "ADD":
        case "UPDATE":
            btnInclureTous.enable(false);
            btnInclureCHA.enable(false);
            btnInclureCHV.enable(false);
            btnExclure.enable(false);
            break;

    }

}
function SelectBordereauDetail(e) {
    let grid = $("#GridBordereauDetail").data("kendoGrid");
    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_BordereauDetail(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelBordereauDetail.set("isEditable", false);
    // Gestion des boutons Toobar 
    setGridBordereauDetailToolbar("READ");
    // Rendre visible la zone détails
    $("div#BordereauDetailListView").fadeIn();

}
function fnFermerBordereauDetail() {
    if (viewModelRemiseDeCheques.isCallFromVisualiser == true)
        viewModelRemiseDeCheques.set("isCallFromVisualiser", false);
    $("div#BorderauDetailList").slideUp();
    //$("div#BordereauDetailView").fadeOut();
    $("div#BordereauDetailListView").fadeOut();
    $("div#BordereauList").slideDown();
    $("div#BorderauDetail").slideDown();
    RefreshGrid("GridRemiseDeCheques");
}
function fnExclureBordereauDetail() {
    let currentId = currentDataField("GridBordereauDetail", "MVTF_NUME_OPER")
    if (currentId == null) {
        let msgError = "Vous n'avez pas sélectionné de chèque à supprimer.";
        showDialogOk(msgError);
        return;
    } else {
        exclureMvtFond(viewModelBordereauDetail);
        /*
        Call Feuille.cBordereau.excluremvtf(NumBordereau, txtIDmvtf.Text, txtType.Text)
        Call ChargeListe
        */
    }

}
function exclureMvtFond(dataItem) {
    ShowSpinner();
    $.post({
        url: urlExclureMvtf,
        data: dataItem.getJSON(),
        success: function (response) {
            HideSpinner()
            //  if (response.data > 0) {
            MAJbordereau(viewModelRemiseDeCheques.BORD_ID);
            // }
            //else {
            //    generateWithModal("Exception lors de la  mise à jour de MvtFond", "error")
            //}
        }
    });
}
function MAJbordereau(NumeroBordereau) {

    /*
       Montant = CalculTotalRemise
    NbChq = recDetailBordereau.RecordCount
    //*/
    //let montant = 0;
    //let nbCheq = 0;
    //MCA : 06/02/2018 => deplacé coté serveur
    //nbCheq = $("#GridBordereauDetail").data("kendoGrid").dataSource.total()
    //let items = $("#GridBordereauDetail").data("kendoGrid").dataSource.data();
    //if (nbCheq > 0)
    //    items.forEach(function (item) {
    //        montant += item.MVTF_MONT;
    //    });
    //end
    ShowSpinner();
    $.post({
        url: urlMAJbordereau,
        data: { numeroBordereau: NumeroBordereau },
        success: function (response) {
            HideSpinner()
            // if (response.data > 0) {
            //todo refrech grid with args 
            RefreshGrid("GridBordereauDetail")
            //}
            //else {
            //    generateWithModal("Exception lors de la  mise à jour du Bordereau", "error")
            //}
        }
    });

}
function newBordereauDetail(typeMvtFond) {
    let item = {
        SOCI_CODE: currentUserProfile.SOCI_CODE,
        TYMO_CODE: typeMvtFond,//,
        MVTF_OPER_CODE: currentUserProfile.UserLogin,
        MVTF_DATE_CREA: new Date()
    }
    return item;
}
//MCA 02/02/2018 : voir avec sst 
function fnInclureCHABordereauDetail() {
    if (viewModelBordereauDetail == null) {
        //inilialiser le VM pour qu'on puisse appeler le selector
        var model = newBordereauDetail("CHA");
        viewModelContext.bindViewModel_BordereauDetail(model);
    }
    MvvmListSelector_Picker(
            viewModelBordereauDetail
          , urlMvtFondList
          , "MvvmSelector_MvtFondCHA"
          , "Mouvement de fond CHA  : Séléction",
          "1150px",
          "820px",
          false,
          false,
          {
              DataMember: "MVTF_NUME_OPER",
              DataText: "MVTF_NUME_OPER",
              DataSelectionMember: "MVTF_NUME_OPER",
              DataSelectionText: "MVTF_NUME_OPER"
          });
}
//MCA 02/02/2018 : voir avec sst
function fnInclureCHVBordereauDetail() {
    if (viewModelBordereauDetail == null) {
        //inilialiser le VM pour qu'on puisse appeler le selector
        var model = newBordereauDetail("CHV");
        viewModelContext.bindViewModel_BordereauDetail(model);
    }
    MvvmListSelector_Picker(
            viewModelBordereauDetail
          , urlMvtFondList
          , "MvvmSelector_MvtFondCHV"
          , "Mouvement de fond CHV  : Séléction",
          "1150px",
          "820px",
          false,
          false,
          {
              DataMember: "MVTF_NUME_OPER",
              DataText: "MVTF_NUME_OPER",
              DataSelectionMember: "MVTF_NUME_OPER",
              DataSelectionText: "MVTF_NUME_OPER"
          });
}
function fnInclureTousBordereauDetail() {
    ShowSpinner();
    $.post({
        url: urlInclureTousMVTF,
        data: viewModelRemiseDeCheques.getJSON(),
        success: function (response) {
            HideSpinner()
            MAJbordereau(viewModelRemiseDeCheques.BORD_ID);
        }
    });
}