let gridFactureCommissionCtx = null;
let gridFactureCommissionName = "GridFactureCommission";

function showListFactureCommissionEcheance(vmEcheance) {
    if (!vmEcheance) {
        generateWithModal("Aucune échéance sélectionnée.", 'error');
        return;
    }
    if (vmEcheance.IsNewEcheance) {
        generateWithModal("L'échéance est en création.", 'error');
        return;
    }
    let popupTitle = kendo.format("Facture et Avoir de l'échéance N° {0} de l'affaire N° {1}"
    , vmEcheance.ECHE_RANG
    , vmEcheance.AFFA_ID);
    navigationContext.loadUrlPopup(urlFactureCommissionList, { listMode: "ListFactureCommissionEcheance" }, popupTitle, 1200, 800);
}

//**********************************************************************************************************
// ************************    Donne l'ID de la dernière facture *******************************************
//**********************************************************************************************************
function GetLastFactureCommissionId() {
    let grid = $("#GridFactureCommission").data("kendoGrid");
    // Dernier ID de facture (c'est à dire la dernière facture créée).
    let maxiID = 0;
    // Est ce qu'on a déjà des factures pour cette échéance ?
    if (grid.dataSource.total() > 0) {
        // Récupérer l'identifiant correspondant à la dernière facture crée sur cette échéance
        maxiID = grid.dataSource.aggregates().FACO_ID.max;
    }
    return maxiID;
}


//**********************************************************************************************************
// ************************    Evènement DataBind de la grid gridFactureCommission ********************************
// ************************    se déclenche au 1er chargement
//**********************************************************************************************************
function fnSetFactureCommissionGrid(e) {
    // Dernier ID de facture (c'est à dire la dernière facture créée).
    let maxiID = GetLastFactureCommissionId();
    // Le rang de cette dernière facture
    let maxiRang = 0;
    // Le staut de cette dernière facture
    let dernStatutFact = "";
    // Est ce qu'on a déjà des factures pour cette échéance ?
    if (maxiID > 0) {
        // Récupérer le dataItem correspondant à la dernière facture
        let lastFactureItem = getGridDataItemById(gridFactureCommissionName, maxiID);
        if (lastFactureItem) {
            maxiRang = lastFactureItem.FACO_RANG;
            dernStatutFact = lastFactureItem.FACO_STAT;

        }
    }

    // Fabriquer le contexte de la grille
    gridFactureCommissionCtx = initFactureCommissionContext(dernStatutFact, maxiID, maxiRang, viewModelEcheance.getJSON());

    if (maxiID > 0) {
        // Sélectionner toujours la dernière facture dés le chargement de la liste
        selectDataRowByItemId(gridFactureCommissionName, maxiID);
        // On scrolle en bas de liste
        GridShowBottom(gridFactureCommissionName);
    } else {
        // sinon (dans ce cas, la grille est vide)
        // juste set des boutons action
        gridFactureCommissionCtx.setContextActions();
    }
}

function initFactureCommissionContext(dernStatutFact, maxiID, maxiRang, echeanceDataItem) {
    let toolbarBtns = {
        btnFactDemandeFacturation: GridToolbarBtnAction(gridFactureCommissionName, "FactDemandeFacturation"),
        btnFactReprise: GridToolbarBtnAction(gridFactureCommissionName, "FactReprise"),
        btnFactImpression: GridToolbarBtnAction(gridFactureCommissionName, "FactImpression"),
        btnFactDuplicata: GridToolbarBtnAction(gridFactureCommissionName, "FactDuplicata"),
        btnFactRevision: GridToolbarBtnAction(gridFactureCommissionName, "FactRevision"),
        btnModifier: GridToolbarBtnAction(gridFactureCommissionName, "Modifier"),
        btnSupprimer: GridToolbarBtnAction(gridFactureCommissionName, "Supprimer"),
        ElemFactDemandeFacturation: $("button[btn-action-id='FactDemandeFacturation']"),
        btnFermer: GridToolbarBtnAction(gridFactureCommissionName, "Fermer"),
    };
    let ctx = {
        maxiID: maxiID,
        maxiRang: maxiRang,
        dernStatutFact: dernStatutFact,
        bFactureRevision: (viewModelFactureCommission == null) ? false : viewModelFactureCommission.bFactureRevision,
        toolbar: toolbarBtns,
        grid() {
            return $("#GridFactureCommission").data("kendoGrid");
        },
        totalFactures() {
            let nbRows = this.grid().dataSource.total();
            return nbRows;
        },
        echeanceItem: cloneObject(echeanceDataItem),
        // id courant de la facture sélectionnée
        currentFactureId() {
            let dataItem = currentDataItem(gridFactureCommissionName, true);
            if (dataItem) {
                return dataItem.FACO_ID;
            } else {
                return 0;
            }
        },
        isLastFactureSelected() {
            return this.currentFactureId() == this.maxiID;
        },
        // Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
        setContextActions() {

            // Si on n'est pas sur la dernière facture, rien n'est possible
            if (this.isLastFactureSelected() == false) {
                this.disableAllActions();
                this.toolbar.btnFactDuplicata.enable(true);
                return;
            }
            this.toolbar.btnFermer.enable(true);
            switch (this.dernStatutFact) {
                case "DFA":
                    // To do
                    this.toolbar.btnFactDemandeFacturation.enable(false);
                    this.toolbar.btnFactImpression.enable(true);
                    this.toolbar.btnFactDuplicata.enable(false);
                    this.toolbar.btnFactRevision.enable(false);
                    this.toolbar.btnModifier.enable(true);
                    this.toolbar.btnSupprimer.enable(true);
                    this.toolbar.btnFactReprise.enable(false);
                    // cmdTiersPayeur.Enabled = True
                    break;
                case "FAC":
                case "AVO":
                    this.toolbar.btnFactDemandeFacturation.enable(true);
                    if (this.dernStatutFact == "FAC") {
                        this.toolbar.ElemFactDemandeFacturation.text("Demande d'avoir");
                    } else {
                        this.toolbar.ElemFactDemandeFacturation.text("Demande de facture");
                    }
                    this.toolbar.btnFactImpression.enable(this.bFactureRevision);
                    this.toolbar.btnFactDuplicata.enable(true);
                    this.toolbar.btnFactRevision.enable(true);
                    this.toolbar.btnModifier.enable(false);
                    this.toolbar.btnSupprimer.enable(false);
                    this.toolbar.btnFactReprise.enable(false);
                    //txtTiersPayeur.Enabled = False
                    break;
                case "DAV":
                    // To do
                    this.toolbar.btnFactDemandeFacturation.enable(false);
                    this.toolbar.btnFactImpression.enable(true);
                    this.toolbar.btnFactDuplicata.enable(false);
                    this.toolbar.btnFactRevision.enable(false);
                    this.toolbar.btnModifier.enable(false);
                    this.toolbar.btnSupprimer.enable(true);
                    this.toolbar.btnFactReprise.enable(false);
                    // txtTiersPayeur.Enabled = False
                    break;
                case "":
                default:
                    this.toolbar.btnFactDemandeFacturation.enable(true);
                    this.toolbar.ElemFactDemandeFacturation.text("Demande de facture");
                    this.toolbar.btnFactImpression.enable(false);
                    this.toolbar.btnFactDuplicata.enable(false);
                    this.toolbar.btnFactRevision.enable(false);
                    this.toolbar.btnModifier.enable(false);
                    this.toolbar.btnSupprimer.enable(false);
                    this.toolbar.btnFactReprise.enable(true);
                    //txtTiersPayeur.Enabled = True
                    break;
            }
        },
        disableAllActions() {
            this.toolbar.btnFactDemandeFacturation.enable(false);
            this.toolbar.btnFactImpression.enable(false);
            this.toolbar.btnFactDuplicata.enable(false);
            this.toolbar.btnFactRevision.enable(false);
            this.toolbar.btnModifier.enable(false);
            this.toolbar.btnSupprimer.enable(false);
            this.toolbar.btnFactReprise.enable(false);
        },

    };
    return ctx;
}

function SelectFactureCommission(e) {
    let grid;
    if (e) {
        grid = e.sender;
    }
    else { grid = getKendoGrid("GridFactureCommission"); }

    var model = gridFactureCommissionCtx.grid().dataItem(grid.select());
    // Actions possible uniquement sur la dernière facture
    // Dernier ID de facture (c'est à dire la dernière facture créée).
    /*
                    If mshfFacture.TextMatrix(mshfFacture.RowSel, 0) <> MaxiID Then
                    cmdFactAvoir.Enabled = False
                    cmdModifier.Enabled = False
                    cmdSupprimer.Enabled = False
                    cmdRevision.Enabled = False
                    cmdDuplicata.Enabled = False 'True ATTENTION le passage à true, peut engendrer des bugs bien vicieux PAD le 10/02/2011
                    cmdPremImpression.Enabled = False
                    NDA.Enabled = False
                Else
                    Call GereBouton
                End If
            End If
        End If
    */
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_FactureCommission(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelFactureCommission.set("isEditable", false);
    //Appeler la gestion de l'écran
    viewModelFactureCommission.paramEcran();
    // Gestion des boutons Toobar de la Grid
    gridFactureCommissionCtx.setContextActions();
    // Rendre visible la zone détails
    $("div#factureCommissionDetail").fadeIn();
}

function fnModifierFactureCommission() {
    // Sélection obligatoire d'une ligne
    let idFactureCommission = gridFactureCommissionCtx.currentFactureId();
    if (idFactureCommission == null)
        return;
    //// Le viewModel devient éditable
    viewModelFactureCommission.set("isEditable", true);

    viewModelFactureCommission.set("FactureAction", "ModificationDemandeFactComm");

    //// Désactiver les boutons Toobar de la Grid
    gridFactureCommissionCtx.disableAllActions();
    ////Appeler la gestion de l'écran
    //viewModelFactureCommission.paramEcran();
    //// Rendre visible la zone détails
    $("div#factureCommissionDetail").fadeIn();
}

function fnFactDemandeFacturationFactureCommission(confirme) {
    // Demande d'avoir : enregistrée immédiatement côté serveur
    let libelleDemande = gridFactureCommissionCtx && gridFactureCommissionCtx.toolbar && gridFactureCommissionCtx.toolbar.ElemFactDemandeFacturation
        ? $.trim(gridFactureCommissionCtx.toolbar.ElemFactDemandeFacturation.text()) : "";
    if (confirme !== true && /avoir/i.test(libelleDemande)) {
        // Même règle que le serveur (ControleCreate_FactureCommission) : inutile de demander confirmation si la demande sera refusée
        let cumulEncaisse = gridFactureCommissionCtx.echeanceItem ? parseFloat(gridFactureCommissionCtx.echeanceItem.ECHE_COMM_CUMU) : 0;
        if (cumulEncaisse && !isNaN(cumulEncaisse)) {
            showDialogOk("<div class=\"gdm-confirm\"><div class=\"gdm-confirm-titre\"><i class=\"fa fa-ban\"></i> Avoir impossible</div>"
                + "<div>Des règlements ont déjà été effectués sur la commission de cette échéance (" + kendo.htmlEncode(fnConfirmMontant(cumulEncaisse)) + ").</div>"
                + "<div class=\"gdm-confirm-consequence\">Il faut d&#39;abord annuler ces règlements.</div></div>");
            return;
        }
        fnConfirmerIrreversible({
            titre: "Créer une demande d'avoir",
            lignes: [
                ["Échéance", gridFactureCommissionCtx.echeanceItem ? gridFactureCommissionCtx.echeanceItem.ECHE_ID : null],
                ["Facture concernée", viewModelFactureCommission ? viewModelFactureCommission.FACO_NUME : null],
                ["Montant TTC", viewModelFactureCommission ? fnConfirmMontant(viewModelFactureCommission.FACO_MONT_TTC) : null]
            ],
            consequence: "La demande d'avoir est enregistrée tout de suite et annulera la facture une fois imprimée."
        }, function () { fnFactDemandeFacturationFactureCommission(true); });
        return;
    }
    //MCA http://nbconseil-helpdesk.com/cockpit/tickets/edit/358
    //let nbRows = $("#GridFactureCommission").data("kendoGrid").dataSource.total();
    //let item;
    //if (nbRows == 0) {
    //    idEcheance = gridFactureCommissionCtx.echeanceItem.ECHE_ID;
    //    item=viewModelFactureCommission = { ECHE_ID: idEcheance };
    //}
    //else {
    //    item = viewModelFactureCommission.getJSON();
    //}
    setElemProgress("factureCommissionList", true)
    $.post({
        url: urlFactureCommissionCreate,
        data: { item: gridFactureCommissionCtx.echeanceItem },
        success: function (response) {
            setElemProgress("factureCommissionList", false)
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                setElemProgress("factureCommissionList", false)
                let dataItem = response.factureItem;

                switch (dataItem.FactureActionTitle) {
                    case "CreationDemandeFactComm":
                        viewModelContext.bindViewModel_FactureCommission(dataItem);
                        //viewModelFactureCommission.databind();
                        // Désactiver les boutons Toobar de la Grid
                        gridFactureCommissionCtx.disableAllActions();
                        //Appeler la gestion de l'écran
                        viewModelFactureCommission.paramEcran();
                        //MCA 06/06/2018
                        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/480
                        viewModelFactureCommission.set("ADRE_FISC", false);
                        $("div#factureCommissionDetail").fadeIn()
                        break;

                    case "CreationDemandeAvoirComm":
                        //DataSaved("Demande d'avoir effectuée.");
                        showDialogOk("Un avoir a été saisi.");
                        RefreshGrid("GridFactureCommission");
                        break;
                }
            }
        }
    });
}


function fnFactRepriseFactureCommission() {
    setElemProgress("factureCommissionList", true)
    $.post({
        url: urlFactureCommissionReprise,
        data: { idEcheance: viewModelEcheance.ECHE_ID },
        success: function (response) {
            setElemProgress("factureCommissionList", false)
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                let dataItem = response.factureItem;
                viewModelContext.bindViewModel_FactureCommission(dataItem);
                //viewModelFactureCommission.set("isEditable", true);
                // Désactiver les boutons Toobar de la Grid
                $("div#factureCommissionDetail").fadeIn();

                gridFactureCommissionCtx.disableAllActions();
                //viewModelFactureCommission.paramEcran();
                viewModelFactureCommission.set("isExigiEnabled", false)
                viewModelFactureCommission.set("isNumeroFACOEnabled", true)
                viewModelFactureCommission.set("isDateFactEnabled", true)
                viewModelFactureCommission.set("isComboTvaEnabled", true)
                viewModelFactureCommission.set("isSelectTiersPayeurEnabled", true)
            }
        }
    });
}

function fnFactImpressionFactureCommission(confirme) {
    let idFactCOMM = currentDataField("GridFactureCommission", "FACO_ID");
    if (idFactCOMM == null)
        return;
    // Première impression = attribution définitive du numéro de facture : confirmation
    if (confirme !== true && viewModelFactureCommission && !viewModelFactureCommission.FACO_NUME) {
        // Vérifications (montant, adresse du payeur, TVA) affichées dans la confirmation
        fnControlesFacture(typeof urlFactureCommissionControles !== "undefined" ? urlFactureCommissionControles : null,
            idFactCOMM, function (controles) {
            fnConfirmerIrreversible({
                controles: controles,
                titre: "Imprimer et numéroter la facture de commission",
                lignes: [
                    ["Échéance", gridFactureCommissionCtx && gridFactureCommissionCtx.echeanceItem ? gridFactureCommissionCtx.echeanceItem.ECHE_ID : null],
                    ["Montant TTC", fnConfirmMontant(viewModelFactureCommission.FACO_MONT_TTC)]
                ],
                consequence: "Un numéro de facture définitif va être attribué. Il ne pourra plus être modifié ni supprimé : "
                    + "seule une demande d'avoir permettra ensuite de l'annuler."
            }, function () { fnFactImpressionFactureCommission(true); });
        });
        return;
    }
    setElemProgress("factureCommissionList", true)
    $.post({
        url: urlFactureCommissionPreImpremer,
        data: viewModelFactureCommission.getJSON(),
        success: function (response) {
            setElemProgress("factureCommissionList", false)
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                viewModelFactureCommission.set('FACO_NUME', response.data.FACO_NUME);
                viewModelFactureCommission.set('FACO_STAT', response.data.FACO_STAT);
                viewModelFactureCommission.set('FACO_NOMB_RAPP', response.data.FACO_NOMB_RAPP);
                viewModelFactureCommission.set('FactureAction', response.data.FactureAction);
                viewModelFactureCommission.set('FACO_DATE_EDIT', response.data.FACO_DATE_EDIT);
                // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                // faire une sélection de dataRow une fois la grille chargée
                RefreshGridWithArgs("GridFactureCommission  ", "SelectDataRowOnLoad", "FACO_ID", idFactCOMM);
                DataSaved("La facture commission a été correctement imprimée. Chargement en cours de l'édition ...");
                viewModelFactureCommission.impressionFactureCommission();
            }
        }
    });
}

function fnFactDuplicataFactureCommission() {
    let idFactCOMM = currentDataField("GridFactureCommission", "FACO_ID");
    if (idFactCOMM == null)
        return;
    viewModelFactureCommission.duplicataFactureCommission();
}
function fnFactRevisionFactureCommission() {
    let idFactCOMM = currentDataField("GridFactureCommission", "FACO_ID");
    if (idFactCOMM == null)
        return;

    if (viewModelFactureCommission.FACO_COMP_BOOL == false) {
        viewModelFactureCommission.set("FactureAction", "RevisionFactAvoirComm");
        viewModelFactureCommission.set("isEditable", true);
        gridFactureCommissionCtx.disableAllActions();
        viewModelFactureCommission.set("isSelectTiersPayeurEnabled", false);
        viewModelFactureCommission.set("isComboTvaEnabled", false);
        viewModelFactureCommission.set('isExigiEnabled', false);
        viewModelFactureCommission.set('bFactureRevision', true);

    }
    else { generateWithModal("Impossible de réviser une facture comptabilisée.", "error"); }

}

function fnSupprimerFactureCommission() {
    let idFactCOMM = currentDataField("GridFactureCommission", "FACO_ID");
    if (idFactCOMM == null)
        return;

    setElemProgress("factureCommissionList", true)
    $.post({
        url: urlFactureCommissionBeforeDelete,
        data: viewModelFactureCommission.getJSON(),
        success: function (rules) {
            setElemProgress("factureCommissionList", false)
            if (rules && rules.length > 0) {
                generateWithModal(rules, "error");
            }
            else {
                fnConfirmerIrreversible({
                    titre: "Supprimer la facture de commission",
                    lignes: [
                        ["N° de facture", viewModelFactureCommission.FACO_NUME || "(non numérotée)"],
                        ["Montant TTC", fnConfirmMontant(viewModelFactureCommission.FACO_MONT_TTC)]
                    ],
                    consequence: "La facture sera supprimée définitivement."
                }, function () { fnSupprimerFactureCommission_CallBack(true); });
            }
        }
    });
}
function fnSupprimerFactureCommission_CallBack(reponse) {
    if (reponse == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    setElemProgress("factureCommissionList", true)
    $.post({
        url: urlFactureCommissionDelete,
        data: viewModelFactureCommission.getJSON(),
        success: function (response) {
            setElemProgress("factureCommissionList", false)
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("GridFactureCommission");

            }
        }
    });
}
function fnFermerFactureCommission(listMode) {
    if (viewModelFactureCommission) {
        // SST / MCA 01/06/2018
        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/464
        viewModelEcheance.set("ECHE_FACO_NUME", viewModelFactureCommission.FACO_NUME);
        viewModelEcheance.set('isMontantHtEnabled', viewModelEcheance.isEcheanceCommissionNONFacturee());
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/468
        viewModelEcheance.set("ECHE_FACO_STAT", viewModelFactureCommission.FACO_STAT);
    }
    if (!listMode)
        navigationContext.closeKendoWindow();
}

function saveFactureCommissionData(rules) {
    viewModelFactureCommission.save(rules);

    //viewModelFactureCommission.bFactureRevision = (viewModelFactureCommission.bFactureRevision == false);
    viewModelFactureCommission.set("isTvaEditable", false);
}


function editFactureCommission(resultText) {
    if (resultText == "gdm2018") {
        viewModelFactureCommission.set("isTvaEditable", true);
        viewModelFactureCommission.set("isEditable", true);
        viewModelFactureCommission.set("FactureAction", "CorrectionEcheance");
    } else {
        showOkMessage("invalid password!");
    }
}