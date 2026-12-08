
//***********************************************************************************************
// ************************    Crée une nouvelle instance  ******************************
//***********************************************************************************************

// Crée une nouvelle instance de la clause
function newMvtFond(typeMvt) {

    let item = {
        /*   Soci_Code = tMvtf.societe
       JNAL_CODE = TesterChaineVide(tMvtf.Journal)
       TYMO_CODE = TesterChaineVide(tMvtf.TypeMvtf)
       COUT_GENE = TesterChaineVide(tMvtf.CompteUtil)
       COMP_CODE = TesterChaineVide(tMvtf.Comptable)
       MVTF_NATU = tMvtf.Nature
       MVTF_ETAT_CPTA = Null
       MVTF_ETAT_CPTA_DATE = Null
       MVTF_REMI_CHQ = TesterNull(tMvtf.ChqARemettre, STI_NON)
       MVTF_ETAT_REMI = Null
       MVTF_ETAT_REMI_DATE = Null
       MVTF_ETAT_REVE = Null
       MVTF_ETAT_REVE_DATE = Null
       MVTF_DATE_OPER = tMvtf.DateOperation
       MVTF_LIBE_OPE1 = tMvtf.LibelleOperation1
       MVTF_LIBE_OPE2 = tMvtf.LibelleOperation2
       MVTF_MONT = tMvtf.Montant
       mvtf_sens = tMvtf.Sens
       MVTF_CHA = tMvtf.MvtCHA
       MVTF_AUXI = tMvtf.Auxiliaire
       MVTF_NUME_PIEC = tMvtf.NumeroPiece
       MVTF_COMP_BANQ = tMvtf.Compte
       MVTF_NOM_BANQ = tMvtf.NomBanque
       MVTF_VILL_BANQ = tMvtf.VilleBanque
       MVTF_PLAC_BANQ = tMvtf.Place
       MVTF_REFE_TIRE = tMvtf.ReferenceTire
       MVTF_NUME_CHQ = tMvtf.NumeroCheque
       MVTF_DATE_CHQ = tMvtf.DateCheque
       MVTF_SOLD = tMvtf.Solde
       MVTF_REV_SENS = tMvtf.SensREV
       MVTF_REV_COUT_GENE = tMvtf.CompteREV
       MVTF_REV_AUXI = tMvtf.AuxiliaireREV
       MVTF_REV_COMM = tMvtf.CommentaireREV
       MVTF_REV_MODE_REGL = tMvtf.ModeREV
       MVTF_REV_NUME_CHQ = tMvtf.NumChqREV
       MVTF_REV_NOM_BANQ = tMvtf.NomBanqueRev
       MVTF_REV_RIB = tMvtf.RibREV
       
       MVTF_REV_IBAN = tMvtf.Iban
       NBA Le 16/09/2015 Fiche 1879 ajour du champ BIC
       MVTF_REV_BIC = tMvtf.Bic
       
       MVTF_REV_VIRT = tMvtf.VirtEtranger
       MVTF_REV_SIG1 = tMvtf.Signataire1REV
       MVTF_REV_SIG2 = tMvtf.Signataire2REV
        If TesterChaineVide(tMvtf.DateValeur, "") <> "" Then
            !MVTF_REV_DATE_VALE = STIFormatDate(tMvtf.DateValeur)
        Else
            !MVTF_REV_DATE_VALE = Null
        End If
        MVTF_REMI_CHQ = TesterNull(tMvtf.ChqARemettre, STI_OUI)


        */
        MVTF_NUME_OPER: 0,
        COUT_GENE: "",
        MVTF_AUXI: "",
        MVTF_REV_IBAN: "",
        MVTF_REV_BIC: "",
        MVTF_REMI_CHQ: "O",
        MVTF_ETAT_CPTA: "N",
        MVTF_ETAT_REMI: "N",
        MVTF_ETAT_REVE: "N",
        MVTF_ETAT_IMPR: "N",
        SOCI_CODE: currentUserProfile.SOCI_CODE,
        TYMO_CODE: typeMvt,//,
        MVTF_NATU: 'N',
        MVTF_PLAC_BANQ: 'S',
        MVTF_COMP_REV: "",
        MVTF_OPER_CODE: currentUserProfile.UserLogin,
        MVTF_DATE_CREA: new Date(),
        IsNewMvtFond: true,
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/294
        AVECLOGO: true
    }
    return item;
}

//**********************************************************************************************************
// ************************    Evènement DataBind de la grid  ********************************
// ************************    se déclenche au chargement
//**********************************************************************************************************
function fnSetMvtFondGrid(e) {
    let gridName = "GridMvtFond"
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let contentTitle = "Mouvements de fonds : Liste ";
    let contentSubTitle = "";
    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-4' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);

    setGridMvtFondToolbar("READ")
}

// Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
function setGridMvtFondToolbar(mode) {

    let btnAjouter = GridToolbarBtnAction("GridMvtFond", "Ajouter");
    let btnSupprimer = GridToolbarBtnAction("GridMvtFond", "Supprimer");
    let btnModifier = GridToolbarBtnAction("GridMvtFond", "Modifier");
    let btnImprimer = GridToolbarBtnAction("GridMvtFond", "Imprimer");
    let btnMail = GridToolbarBtnAction("GridMvtFond", "Mail");
    let btnContrepasser = GridToolbarBtnAction("GridMvtFond", "Contrepasser");
    let btnVisualiser = GridToolbarBtnAction("GridMvtFond", "Visualiser");
    let btnFermer = GridToolbarBtnAction("GridMvtFond", "Fermer");
    let typeMvtFond = viewModelContextSearch.ListModeMvtFond.get('CritereType');
    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if (btnAjouter)
                btnAjouter.enable(true);
            if ($("#GridMvtFond").data("kendoGrid").dataSource.total() == 0) {

                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnImprimer.enable(false);
                btnMail.enable(false);
                btnContrepasser.enable(false);
                btnVisualiser.enable(false);
            }
            else {
                btnSupprimer.enable(true);
                btnModifier.enable(true);
                btnImprimer.enable(true);
                btnMail.enable(true);
                btnContrepasser.enable(true);
                btnVisualiser.enable(true);
            }
            break;
        case "ADD":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnImprimer.enable(false);
            btnMail.enable(false);
            btnContrepasser.enable(false);
            btnVisualiser.enable(false);
            break;
        case "UPDATE":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnImprimer.enable(false);
            btnMail.enable(false);
            btnContrepasser.enable(false);
            btnVisualiser.enable(false);
            break;
    }
    switch (typeMvtFond) {
        case "CHA":
        case "ODA":
            btnImprimer.enable(false);
            btnMail.enable(false);
            btnContrepasser.enable(false);
            break;
        case "CHV":
        case "ODD":
        case "VIR":
            btnImprimer.enable(false);
            btnMail.enable(false);
            //btnContrepasser.enable(true);
            break;
        case "VIR":
            //btnImprimer.enable(true);
            btnMail.enable(false);
            // btnContrepasser.enable(true);
            break;
    }

}
function SelectMvtFond(e) {
    /*
       MCA : - trés importantt ne pas se baser sur le nom de la kendo
       GRID en dur mais celui véhiculé par l'eventArg car tantôt 
       on a "GridMvtFond" tantôt "GridMvtFondPopup"
   */
    let gridName = "";
    if (e != null) {
        gridName = e.sender.element.attr('id');
    } else {
        gridName = "GridMvtFond";
    }
    //MCA 21/05/2018
    // ne pas binder le deatil en cas de popup :
    // exemple : mvtfond Oda --> selector CHA 
    if (gridName == "GridMvtFond") {
        let grid = $("#" + gridName).data("kendoGrid");
        //let grid = $("#GridMvtFond").data("kendoGrid");
        var model = grid.dataItem(grid.select());
        let viewModel = cloneObject(model);
        viewModelContext.bindViewModel_MvtFond(viewModel);
        viewModelMvtFond.databind();
        // Le viewModel initialement n'est pas éditable
        viewModelMvtFond.set("isEditable", false);
        viewModelMvtFond.set("ancienMontant", viewModelMvtFond.MVTF_MONT)
        // Gestion des boutons Toobar 
        if (gridName == "GridMvtFond") {
            setGridMvtFondToolbar("READ");
            // Rendre visible la zone détails
            $("div#MvtFondDetail").fadeIn();
        }
    }
}

function fnVisualiserMvtFond(e) {
    // Sélection obligatoire d'une ligne
    let idMvtFond = currentDataField("GridMvtFond", "MVTF_NUME_OPER");
    if (idMvtFond == null) {
        let itemPopup = getKendoGrid("GridMvtFondPopup");
        if (itemPopup == null)
            return;
    }


    //rappler le vm qu'il vient du bouton visualiser
    viewModelMvtFond.set("VisualiserCall", true)
    viewModelMvtFond.visualiserAffectation();
}

function fnModifierMvtFond() {
    // Sélection obligatoire d'une ligne
    let idMvtFond = currentDataField("GridMvtFond", "MVTF_NUME_OPER");
    if (idMvtFond == null)
        return;

    let typeMvtFond = viewModelContextSearch.ListModeMvtFond.get('CritereType');
    let msgIsRemettab;

    if (viewModelMvtFond.get('MVTF_NUME_BORD') != null) {
        let msgError = "Ce mouvement de fonds n'est pas modifiable car il est inclus dans la remise de chèque N°" + viewModelMvtFond.MVTF_NUME_BORD
        showDialogOk(msgError)
    }
    else if (typeMvtFond == "CHA" && viewModelMvtFond.MVTF_ODA != null) {
        if (viewModelMvtFond.MVTF_ETAT_REMI_BOOL == true) {
            msgIsRemettab = "Voulez-vous le rendre remettable ?"
        }
        else {
            msgIsRemettab = "Voulez-vous le rendre non remettable ?"

        }
        showDialogYesNo("Le mouvement de fond est déjà lettré ! " + msgIsRemettab, ModifRemettableCHA_CallBack);
    }
    else {
        ModifierWhenPrendVerrou();
    }
}
function ModifRemettableCHA_CallBack(response) {
    if (response == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    /*
    Public Function ModifRemettableCHA(NumCHA As Double, szRemettable As Variant)

On Error GoTo Gestion_Err

    Dim szSQL As String

    If szRemettable = STI_OUI Then
        szRemettable = STI_NON
    Else
        szRemettable = STI_OUI
    End If
    
    szSQL = ""
    szSQL = "UPDATE MVT_FOND SET MVTF_REMI_CHQ='" & szRemettable & "' WHERE MVTF_NUME_OPER=" & NumCHA

    cnService.Execute szSQL
    */
    etatRemi = viewModelMvtFond.MVTF_REMI_CHQ_BOOL;
    numCha = viewModelMvtFond.MVTF_NUME_OPER;

    $.post({
        url: urlUpdateCHARemi,
        data: { etatRemi: etatRemi, numCha: numCha },
        success: function (response) { }
    });

}
function ModifierWhenPrendVerrou() {
    //NBA Fiche 755 modification des  VDC et CNE  même s'ils sont  bien comptabilisé
    if (viewModelMvtFond.get('MVTF_ETAT_CPTA') == 'O' && viewModelMvtFond.get('TYMO_CODE') != 'VDC' && viewModelMvtFond.get('TYMO_CODE') != 'CNE') {
        let msgError = "Ce mouvement ne peut pas être modifié car il a été comptabilisé !"
        showDialogOk(msgError)
        //LibereLeVerrou()
    }
    else {
        // Sélection obligatoire d'une ligne
        let idMvtFond = currentDataField("GridMvtFond", "MVTF_NUME_OPER");
        if (idMvtFond == null)
            return;
        // Le viewModel devient éditable
        viewModelMvtFond.set("isEditable", true);
        viewModelMvtFond.set("ismodeActionCreation", false);
        // Gestion des boutons Toobar
        setGridMvtFondToolbar("UPDATE");
        // Rendre visible la zone détails
        $("div#MvtFondView").fadeIn();
        scrollToDiv("MvtFondView");
        viewModelMvtFond.parametrageTypeMvtf();
        //}
    }

}
//function LibereLeVerrou() {
//    $.post({
//        url: urlSetBatchMutexStatus,
//        data: { batch: 'Mutex_Ecriture', isRunning: false },
//        success: function (response) { }
//    });
//}
function fnFermerMvtFond() {

    // Cacher le formulaire détail
    $("div#MvtFondView").fadeOut();
    // Cacher la liste synthèse des compteurs
    $("div#MvtFondList").fadeOut();
}
function fnAjouterMvtFond() {
    AjouterWhenPrendVerrou();
    //$.post({
    //    url: urlGetBatchMutexStatus,
    //    data: { batch: 'Mutex_Ecriture', isRunning: false },
    //    success: function (response) {
    //        if (response.result == true) {
    //            AjouterWhenPrendVerrou();
    //        }
    //        else {
    //            let msgError = "Impossible d'ajouter un mouvement de fonds car le batch des écritures ou des factures est en cours d'exécution.";
    //            showDialogOk(msgError)
    //        }
    //    }
    //});
}
function AjouterWhenPrendVerrou() {

    // Créer une nouvelle instance
    var model = newMvtFond(viewModelContextSearch.ListModeMvtFond.get('CritereType'));

    // Binding MVVM
    viewModelContext.bindViewModel_MvtFond(model);
    viewModelMvtFond.databind();
    // Le viewModel devient éditable
    viewModelMvtFond.set("isEditable", true);
    viewModelMvtFond.set("ismodeActionCreation", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridMvtFondToolbar("ADD");
    // Gestion des critères de recherche de la GridCompteurDetail
    //setGridCompteurDetailSearchCriteres("ADD");
    // Rendre visible la zone détails
    $("div#MvtFondView").fadeIn();
    // scroller au début de la liste
    let grid = $("#GridMvtFond").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());
    //implémenté dans viewmodelMvtFond.js
    viewModelMvtFond.parametrageTypeMvtf();
    scrollToDiv("MvtFondView");
}
function fnContrepasserMvtFond() {
    let typeMvtFond = viewModelContextSearch.ListModeMvtFond.get('CritereType');
    let strmsg = kendo.format("Confirmez vous la contrepassation du mouvement de fond {0} N° {1} ?", typeMvtFond, viewModelMvtFond.get('MVTF_NUME_OPER'))
    showDialogYesNo(strmsg, CreerMvtFondAffectation_CallBack);

    //ShowSpinner()
    //$.post({
    //    url: urlGetBatchMutexStatus,
    //    data: { batch: 'Mutex_Ecriture' },
    //    success: function (response) {
    //        HideSpinner()
    //        if (response.result == true) {
    //            let strmsg = kendo.format("Confirmez vous la contrepassation du mouvement de fond {0} N° {1} ?", typeMvtFond, viewModelMvtFond.get('MVTF_NUME_OPER'))
    //            showDialogYesNo(strmsg, CreerMvtFondAffectation_CallBack);
    //            /*Call cMvtf.ActiveLaConnectionMvtFond
    //                    Call cAffectation.LanceTransaction(cMvtf, IdMvtf, TypeMvtFond)
    //                    Call LibereLeVerrou
    //                    Call RechercheMvtf(NumMvtf)
    //                    Call AfficheSelection
    //            */
    //        }
    //        else {
    //            let msgError = "Impossible de contrepasser un mouvement de fonds car le batch des écritures ou des factures est en cours d'exécution";
    //            showDialogOk(msgError)
    //        }
    //    }
    //});
}
function CreerMvtFondAffectation_CallBack(response) {
    if (response == false) {
        return;
    }
    ShowSpinner()
    $.post({
        url: urlMVTFondContrepasser,
        data: { item: viewModelMvtFond.getJSON() },
        success: function (response) {
            HideSpinner();
            RefreshGrid("GridMvtFond");
            DataSaved();
        }
    });
}
function fnSupprimerMvtFond() {
    let idMvtFond = currentDataField("GridMvtFond", "MVTF_NUME_OPER");
    if (idMvtFond == null)
        return;
    let typeMvtFond = viewModelContextSearch.ListModeMvtFond.get('CritereType');

    let strmsg = "Confirmez-vous la suppression du mouvement de fonds sélectionné ainsi que ses affectations ?";
    showDialogYesNo(strmsg, BeforeDestroy_CallBack);


    //ShowSpinner();
    //$.post({
    //    url: urlGetBatchMutexStatus,
    //    data: { batch: 'Mutex_Ecriture' },
    //    success: function (response) {
    //        HideSpinner()
    //        if (response.result == true) {
    //            let strmsg = "Confirmez-vous la suppression du mouvement de fonds sélectionné ainsi que ses affectations ?";
    //            showDialogYesNo(strmsg, BeforeDestroy_CallBack);
    //            LibereLeVerrou()
    //        }
    //        else {
    //            let msgError = "Impossible de supprimer un mouvement de fonds car le batch des écritures ou des factures est en cours d'exécution.";
    //            showDialogOk(msgError)
    //        }
    //    }
    //});

}
function BeforeDestroy_CallBack(response) {
    if (response == false) {
        return;
    }
    ShowSpinner();
    $.post({
        url: urlMvtFondBeforeDelete,
        data: viewModelMvtFond.getJSON(),
        success: function (rules) {
            HideSpinner();
            if (rules && rules.length > 0) {
                // S'il y a certaines règles de validation de suppression, 
                // il faut les faire accepter toutes par l'utilisateur
                // avant de procéder à la supression
                let rulesSummary = "";
                rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                //rulesSummary += "Etes vous sûr de vouloir supprimer cette oeuvre ?";
                showDialogOk(rulesSummary);
            } else {
                // Si aucune règle de validation de suppression n'a été renvoyée
                // Appeler le traitement d'écriture dans la base de données
                DeleteMvtFond();
            }
        }
    });
}
function DeleteMvtFond() {
    ShowSpinner()
    $.post({
        url: urlMvtFondDelete,
        data: viewModelMvtFond.getJSON(),
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                // Rafraîchir la liste
                RefreshGrid("GridMvtFond");
                DataDeleted();
            }
        }
    });
}
function fnImprimerMvtFond() {
    if (currentDataItem("GridMvtFond") == null)
        return;

    let typeMvtFond = viewModelContextSearch.ListModeMvtFond.get('CritereType');
    let mvtNumOper = viewModelMvtFond.get('MVTF_NUME_OPER');
    let avecLogo = viewModelMvtFond.get('AVECLOGO');
    let sociCode = viewModelMvtFond.get('SOCI_CODE');

    switch (typeMvtFond) {
        case "CNE":
            let reportName;
            let reportParams = [
            { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: viewModelMvtFond.MVTF_NUME_OPER },
            { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: true },
            { paramName: "AVECLOGO", stiParam: "AVECLOGO", paramValue: viewModelMvtFond.AVECLOGO },
            { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: false },
            { paramName: "AvecChequeDirectBanque", stiParam: "AvecChequeDirectBanque", paramValue: false }, ]
            if (avecLogo == true) {
                reportName = kendo.format("AvisEnvoiCNE{0}", sociCode);
            }
            else { reportName = "AvisEnvoiCNE"; }

            fnGetCrystalReport('ReportCompta', reportName, 'ED_AET_CNE', null, reportParams, null, "windowED_AET_CNE")
            //Elle se lance qu'en cas d'erreur de l'edition precedente
            //Result = .PrintReport --> PrintReport renvoie 0 si pas d'erreure
            //dans l'edition, sinon elle renvoie le code d'erreur
            //fnGetCrystalReport('ReportCompta', "BordereauRemiseChequeCompteTalent", 'ED_BE_CNE', null, reportParams, null, "windowED_BE_CNE")
            break;
        case "REV":
            let reportNameREV = "AvisEnvoiREV";
            let reportParamsREV = [
                { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: viewModelMvtFond.MVTF_NUME_OPER },
                { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: true }, ]
            fnGetCrystalReport('ReportCompta', reportNameREV, 'ED_AE_REV', null, reportParamsREV)
            break;
        case "VDC":
            let reportNameVDC;
            let reportParamsVDC = [
                   { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: viewModelMvtFond.MVTF_NUME_OPER },
                   { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: true },
                   { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: false },
                   { paramName: "AVECLOGO", stiParam: "AVECLOGO", paramValue: viewModelMvtFond.AVECLOGO }, ]
            if (avecLogo == true) {
                reportNameVDC = kendo.format("AvisEnvoiVDC{0}", sociCode);
            }
            else { reportNameVDC = "AvisEnvoiVDC"; }

            fnGetCrystalReport('ReportCompta', reportNameVDC, 'ED_AET_VDC', null, reportParamsVDC)
            break;
        case "EDT":
            let reportNameEDT;
            let reportParamsEDT = [
                   { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: viewModelMvtFond.MVTF_NUME_OPER },
                   { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: true },
                   { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: false },
                   { paramName: "AVECLOGO", stiParam: "AVECLOGO", paramValue: viewModelMvtFond.AVECLOGO }, ]
            if (avecLogo == true) {
                reportNameEDT = kendo.format("AvisEnvoiEDT{0}", sociCode);
            }
            else { reportNameEDT = "AvisEnvoiEDT"; }

            fnGetCrystalReport('ReportCompta', reportNameEDT, 'ED_AET_EDT', null, reportParamsEDT)

            break;
    }
}

function fnMailMvtFond() {
    if (currentDataItem("GridMvtFond") == null)
        return;

    let typeMvtFond = viewModelContextSearch.ListModeMvtFond.get('CritereType');
    let mvtNumOper = viewModelMvtFond.get('MVTF_NUME_OPER');
    let avecLogo = viewModelMvtFond.get('AVECLOGO');
    let sociCode = viewModelMvtFond.get('SOCI_CODE');

    switch (typeMvtFond) {
        case "CNE":
            let reportName;
            let reportParams = [
            { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: viewModelMvtFond.MVTF_NUME_OPER },
            { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: true },
            { paramName: "AVECLOGO", stiParam: "AVECLOGO", paramValue: viewModelMvtFond.AVECLOGO },
            { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: true },
            { paramName: "AvecChequeDirectBanque", stiParam: "AvecChequeDirectBanque", paramValue: false }, ]
            if (avecLogo == true) {
                reportName = kendo.format("AvisEnvoiCNE{0}", sociCode);
            }
            else { reportName = "AvisEnvoiCNE"; }

            fnGetCrystalReport('ReportCompta', reportName, 'ED_AET_CNE', null, reportParams)
            break;
        case "VDC":
            let reportNameVDC;
            let reportParamsVDC = [
                   { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: viewModelMvtFond.MVTF_NUME_OPER },
                   { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: true },
                   { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: true },
                   { paramName: "AVECLOGO", stiParam: "AVECLOGO", paramValue: viewModelMvtFond.AVECLOGO }, ]
            if (avecLogo == true) {
                reportNameVDC = kendo.format("AvisEnvoiVDC{0}", sociCode);
            }
            else { reportNameVDC = "AvisEnvoiVDC"; }

            fnGetCrystalReport('ReportCompta', reportNameVDC, 'ED_AET_VDC', null, reportParamsVDC)
            break;
        case "EDT":
            let reportNameEDT;
            let reportParamsEDT = [
                   { paramName: "MVTF_NUME_OPER", stiParam: "MVTF_NUME_OPER", paramValue: viewModelMvtFond.MVTF_NUME_OPER },
                   { paramName: "AvecManuel", stiParam: "AvecManuel", paramValue: true },
                   { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: true },
                   { paramName: "AVECLOGO", stiParam: "AVECLOGO", paramValue: viewModelMvtFond.AVECLOGO }, ]
            if (avecLogo == true) {
                reportNameEDT = kendo.format("AvisEnvoiEDT{0}", sociCode);
            }
            else { reportNameEDT = "AvisEnvoiEDT"; }

            fnGetCrystalReport('ReportCompta', reportNameEDT, 'ED_AET_EDT', null, reportParamsEDT)

            break;
    }
}
function fnSelectNextMVTFond() {
    SelectNextRow("GridMvtFond");
}
function fnSelectPrecedMVTFond() {
    SelectPreviousRow("GridMvtFond");
}