// SST : NEOCONCEPT 01/04/2017
// C'est un objet qui contien pour chaque grid popup editée
// le item en cours d'édition 
// le nom de la propriété est IDGrid 
// la valeur est le data item en cours d'édition
// Cet objet a un scope App entière
DataGridPopupEditingItems = {};



// SST : NEOCONCEPT 25/02/2017
//*********** BINDING BAS NIVEAU EVENT EDIT DE TOUTES LES GRID POPUP SUR  OnKendoGridPopupEdit ******************
//***********  ON INTEGRE SYSTEMATIQUEMENT ICI  showPopupValidationErrors                      ******************
function OnKendoGridPopupEdit(e) {
    let gridName = e.sender.element.attr('id');

    // SST 26/04/2018
    // selection automatique de la ligne à editer
    let idField = getGridModelId(gridName);
    if (idField && e.model.uid) {
        e.sender.dataSource.selectionContext =
            {
                selectionOnlyCurrentPage: true,
                gridName: gridName,
                uid: e.model.uid,
                idFieldName: idField,
                idItem: e.model[idField]
            };
        selectDataRowByUid(gridName, e.model.uid);
    }

    // Mémoriser le DataItemSelector_GridPopup_DataItemSource
    // pour qu'on garde un popinteur toujours vers le dernier dataItem
    // en cours d'édition dans toutes les grid Popup de l'application
    DataGridPopupEditingItems[gridName] = e.model;

    // Dans tout le projet, sur toutes les création de nouveau
    // items sur les grid Popup, isEditable ne prend pas en javascript 
    // la valeur par défaut du C# 6 définie dans le ViewModelBase
    // public bool isEditable { get; set; } =  true;
    // donc affecter la valeur ici
    if (e.model.isNew() == true)
        e.model.set("isEditable", true);
    // Appel de fonction spécifique au moment de l'édition
    OnCustomEditPopupGridItem(e);


    // SST  / YTR 16/04/18
    // Cacher le bouton update & renommer Annuler en Fermer
    if (e.model.isEditable == false) {
        e.container.find("a.k-grid-update").hide();
        e.container.find("a.k-grid-cancel").text("Fermer");
    }
    e.sender.editable.validatable.bind("validate", function (e) {
        // Rest des bordure rouge sur les champs invalides
        neoResetValidationField();
        //console.log("this._errors", this._errors)
        // Afficher la popup des erreurs de validation
        let validationResult = showPopupValidationErrors(this._errors);
        // Appel de fonction spécifique de validation
        if (typeof (CustomValidationFn) != "undefined") {
            validationBasicError = validationBasicError && CustomValidationFn();
        }
        //console.log("validationResult", validationResult);
        return validationResult;
    });
}



// SST : NEOCONCEPT 25/02/2017
//*********** BINDING BAS NIVEAU EVENT EDIT DE TOUTES LES GRID SUBGRID  (InCell ou InLine)  SUR  OnKendoSubGridEdit ******************
//***********  ON INTEGRE SYSTEMATIQUEMENT ICI  showPopupValidationErrors     ******************
function OnKendoSubGridEdit(e) {
    let gridName = e.sender.element.attr('id');

    // Dans tout le projet, sur toutes les création de nouveau
    // items sur les grid Popup, isEditable ne prend pas en javascript 
    // la valeur par défaut du C# 6 définie dans le ViewModelBase
    // public bool isEditable { get; set; } =  true;
    // donc affecter la valeur ici
    if (e.model.isNew() == true)
        e.model.set("isEditable", true);

    // Appel de fonction spécifique au moment de l'édition
    OnCustomEditSubGridItem(gridName, e.model);

    e.sender.editable.validatable.bind("validate", function (e) {
        // Rest des bordure rouge sur les champs invalides
        neoResetValidationField();
        //console.log("this._errors", this._errors)
        // Afficher la popup des erreurs de validation
        let validationResult = showPopupValidationErrors(this._errors);
        // Appel de fonction spécifique de validation
        if (typeof (CustomValidationFn) != "undefined") {
            validationBasicError = validationBasicError && CustomValidationFn();
        }
        //console.log("validationResult", validationResult);
        return validationResult;
    });
}

function OnKendoGridAddItem(idGrid) {
    var grid = $("#" + idGrid).data("kendoGrid");
    if (grid == null) {
        return;
    }
    let idField = getGridModelId(idGrid);
    if (idField == null) {
        let message = "There is no DataSource Model Id property specified for Kendo Grid \"" + idGrid + "\". ";
        generateWithModal(message, 'error');
        return false;
    }

    let newItem = {};
    newItem[idField] = 0;
    // Insérer un nouveau dataItem
    grid.dataSource.insert(0, newItem);
    // Sélectionner la première ligne
    selectGridFirstRowAndHide(idGrid);
}


//***********  Une fois la grille a été bindée sur les données ******************
function OnKendoGridDataBound(e) {
    // Définir le texte titre de la liste
    FnKendoGridDataBound(e);
}

//***********  Une fois la grille popup a été bindée sur les données ******************
function OnKendoGridPopupDataBound(e) {
    // Définir le texte titre de la liste
    FnKendoGridDataBound(e);
}

//***********  Une fois la sub grid (InCell ou InLine) a été bindée sur les données ******************
function OnKendoSubGridDataBound(e) {
    // Définir le texte titre de la liste
    FnKendoGridDataBound(e);
}

function OnKendoGridSorting(arg) {
    OnKendoGridDataSourceReadAction("GridSorting", arg);
}
function OnKendoGridFiltering(arg) {
    OnKendoGridDataSourceReadAction("GridFiltering", arg);
}
function OnKendoGridGrouping(arg) {
    OnKendoGridDataSourceReadAction("GridGrouping", arg);
}
function OnKendoGridPaging(arg) {
    OnKendoGridDataSourceReadAction("GridPaging", arg);
}

function OnKendoGridDataSourceReadAction(dataSourceReadAction, arg) {
    let gridName = arg.sender.element.attr('id');
    // Traitement spécifique pour certaines grilles
    // Laisser ces commentaires, ils peuvent aider à savoir 
    // les détails des évènements
    // console.log("Sorting on field: " + arg.sort.field + ", direction:" + (arg.sort.dir || "none"));
    // console.log("Filter on " + kendo.stringify(arg.filter));
    // console.log("Group on " + kendo.stringify(arg.groups));
    // console.log("Paging to page index:" + arg.page);
    switch (dataSourceReadAction) {
        case "GridGrouping":
            break;

        case "GridFiltering":
        case "GridSorting":
        case "GridPaging":
            // Traitement spécifique pour certaines grilles
            switch (gridName) {
                case "GridCompteurDetail":
                    // si on pagine la grille o doit faire le reset des boutons
                    // Affichage initial des boutons toolbar de la grid compteurDetails
                    setGridCompteurDetailToolbar("READ")
                    // Gestion des critères de recherche de la GridCompteurDetail
                    setGridCompteurDetailSearchCriteres("READ");
                    // Cacher le formulaire détail
                    $("div#compteurDetail").fadeOut();
                    break;
            }
            break;
    }
}




function FnKendoGridDataBound(e) {
    let gridName = e.sender.element.attr('id');
    let idField = getGridModelId(gridName);
    if (idField == null) {
        let message = "There is no DataSource Model Id property specified for Kendo Grid \"" + gridName + "\". ";
        generateWithModal(message, 'error');
        return false;
    }

    let readUrl = e.sender.dataSource.transport.options.read.url;
    let tabContent = getCurentTabDiv();
    // Si on est dans un ecran tab-ui (sideBar à gauche +  div #main-content à droite)
    // Exemple : Talent, Oeuvre, Affaire ....
    if (tabContent.length == 1) {
        navigationContext.fnSetTabContentGridTitle(tabContent.attr("id"), gridName, readUrl);

    } else if (gridName.indexOf("SubGrid") == 0) {
        // grid dans une popup de popup grid (comme les engagement du planning talent)
        navigationContext.fnSetContentSubGridTitle(gridName);
    } else {
        // Si on est dans un ecran non tab-ui (sideBar à gauche +  div #main-content à droite)
        // Exemple : Opérateur, Société, Activités, ...
        navigationContext.fnSetSimpleContentGridTitle(gridName, readUrl);
    }
    console.log("gridName", gridName);
    // Traitement spécifique pour certaines grilles
    switch (gridName) {
        case "GridAffaire":
            // MCA & SST : 25/01/2018
            // ligne de code  nécessaire pour bien afficher les boutons action sous forme de menu déroulant
            // voirpopup liste des décomptes ou liste des faires
            GridToolbarBtnMenu("GridAffaire", "OutilAffaire_Menu");

            fnSetAffaireGrid(e); // codée dans \Scripts\Areas\Affaire\AffaireMain.js
            break;

        case "GridAgent":
            fnSetAgentGrid(e); // codée dans \Scripts\Areas\Agent\AgentMain.js
            break;
        case "GridContractant":
        case "GridContractantPopup":
            // Si œuvre PILOTE, la ligne est en rouge dans la liste
            // Voir fonction VB6 ColorieFlex dans frmOeuvre
            addRowCssForDataProperty(e, "CONT_SUPP", "neoGridRowBlue");
            break;
        case "GridMandat":
            fnSetMandatGrid(e); // codée dans \Scripts\Areas\Mandat\Mandat.js
            break;
        case "GridTalentMandats":
            fnSetMandatTalent(e); // codée dans \Scripts\Areas\Talent\TalentMandat.js
            break;

        case "GridOeuvre":
        case "GridOeuvrePopup":
            // Si œuvre PILOTE, la ligne est en rouge dans la liste
            // Voir fonction VB6 ColorieFlex dans frmOeuvre
            addRowCssForDataProperty(e, "OEUV_PILO", "neoGridRowRed");
            break;
        case "GridCompteur":
            // Gestion dynamique de visibilité de certaines colonnes de la grille
            // en fonction du type de compteur 
            fnSetCompteurGrid(e); // codée dans \Scripts\Areas\Compteur\Compteur.js
            break;
        case "GridCompteurDetail":
            fnSetCompteurGridDetail(e); // codée dans \Scripts\Areas\Compteur\Compteur.js
            break;
        case "GridComptage":
            fnSetComptageGrid(e); // codée dans \Scripts\Areas\Compteur\Comptage.js
            break;
        case "GridClause":
            fnSetClauseGrid(e); // codée dans \Scripts\Areas\Clause\Clause.js
            break;
        case "GridOeuvreArchive":
            fnSetOeuvreArchiveGrid(e); // codée dan \Scripts\Areas\Oeuvre\OeuvreArchiveFinancement.js
            break;
        case "GridDecompte":
            fnSetDecompteGrid(e); // codée dans \Scripts\Areas\Clause\Decompte.js
            break;
        case "GridClauseAffaire":
            fnSetClauseAffaireGrid(e); // codée dans \Scripts\Areas\Clause\ClauseAffaire.js
            break;
        case "GridFactureTalent":
            fnSetFactureTalentGrid(e); // codée dans \Scripts\Areas\Compta\FactureTalent.js
            break;
        case "GridAgentResumes":
            fnSetAgentResumesGrid(e);
            break;
        case "GridMvtFond":
            fnSetMvtFondGrid(e);
            break;
        case "GridAffectation":
            fnSetAffectationGrid(e);
            break;
        case "GridFactureCommission":
            fnSetFactureCommissionGrid(e); // codée dans \Scripts\Areas\Compta\FactureTalent.js
            break;
        case "GridGDABoite":
            fnSetGDABoiteGrid(e);
            break;
        case "GridGDATalent":
            fnSetGDATalentGrid(e);
            break;
        case "GridDossierArchive":
            fnSetDossierArchiveGrid(e);
            break;
        case "GridDocumentArchive":
            fnSetDocumentArchiveGrid(e);
            break;
        case "GridDocumentArchiveMandat":
            fnSetDocumentArchiveMandatMandatGrid(e);
            break;
        case "GridDocumentArchiveDec":
            fnSetDocumentArchiveDecGrid(e);
            break;
        case "GridRemiseDeCheques":
            fnSetRemiseDeChequesGrid(e);
            break;
        case "GridBordereauDetail":
            fnSetBordereauDetailGrid(e);
            break;
        case "GridAffaireContrats":
            fnSetAffaireContratsGrid(e);
            break;
        case "GridModeleContrat":
            fnSetModeleContratGrid(e);
            break;
        case "GridTalentCV":
            GridToolbarBtnMenu("GridTalentCV", "InfoTalent_Menu");
            fnSetTalentCVGrid(e);
            break;
        case "GridTalentCVParametrage_SecteurActiv":
            fnSetCVSecteurActivGrid(e);
            break;
        case "GridTalentCVParametrage_chapitre":
            fnSetCVChapitreGrid(e);
            break;
        case "GridTalentCVParametrage_Avance":
            fnSetCVParametrage_AvanceGrid(e);
            break;
        case "GridTalentDocuments":
            fnSetTalentDocument(e); // codée dans \Scripts\Areas\Talent\TalentMandat.js
            break;
    }

    // Traitement des actions si elles existent dans l'objet d'échange
    // du dataSource de la Grid (actionOnDatabindArgs)
    // ICI (c'est à dire dans le dataBind) il faut effectuer 
    // une action juste aprés que le grid s'est bien affichée et bindée ses donnée
    let actionOnDatabindArgs = e.sender.dataSource.actionOnDatabindArgs;
    if (actionOnDatabindArgs && actionOnDatabindArgs.action && actionOnDatabindArgs.paramName) {
        // Extraire les ino du dataItem à sélectionner
        let paramName = actionOnDatabindArgs.paramName;
        let paramValue = actionOnDatabindArgs.paramValue;
        // reset de l'objet d'échange entre grid source et grid destination
        e.sender.dataSource.actionOnDatabindArgs = null;
        // Quelle action il faut faire aprés le dataBound ? (réponse dan sle switch)
        switch (actionOnDatabindArgs.action) {
            case "SelectDataRowOnLoad":
                // On comprend que le caler a demandé de sélectionenr
                // un enregistrement particulier (basé sur l'identifiant fonctionnel)
                // juste aoprés l'affichage et le dinding de la grid
                // On apelle dans ce cas SelectGridDataItemById
                SelectGridDataItemById(e.sender.element.attr('id'), paramName, paramValue);
                break;
        }
    } else { //Sinon, par défaut, sélectionner la première ligne 
        // si la dataSource de la grile contient des dataItems
        if (e.sender.dataSource.total() > 0) {
            switch (gridName) {
                case "GridOeuvre":
                case "GridTalent":
                case "GridAffaire":
                case "GridContractant":
                case "GridAgent":
                case "GridAgentPopup":
                case "GridComptage":
                case "GridComptagePopup":
                case "GridEcheance":
                case "GridClauseAffaire":
                case "GridClause":
                case "GridDecompte":
                case "GridCompteur":
                    //case "GridMvtFond":
                case "GridMvtFondPopup":
                    //MCA enlever ce cas : car en cas de visulaiseation 
                    //l'appel de selectGridFirstRow va nous perdre le mode visulaisation 
                    //case "GridAffectation":
                case "GridDossierArchive":
                case "GridOeuvreArchive":
                case "GridGDATalent":
                case "GridDocumentArchive":
                case "GridDocumentArchiveDec":
                case "GridBordereauDetail":
                    //MCA : 14/02/2018 :analyse pkoi compteur detail, on n'a plus la ligne sélectionée
                case "GridCompteurDetail":
                case "GridAffaireContrats":
                case "GridDocumentArchiveMandat":
                case "GridTalentMandats":
                case "GridModeleContrat":
                case "GridModelRecapRevenu":
                case "GridRecapRevenuDetail":
                case "GridCompteUtilisable":
                case "GridTalentCVParametrage_chapitre":
                case "GridTalentDocuments":
                // Listes des mandats et des ayants droit : 1re ligne sélectionnée comme les autres listes
                // (la fenêtre de sélection d'un ayant droit, GridAyantDroitPopup, n'est pas concernée)
                case "GridMandat":
                case "GridAyantDroit":
                    //case "GridFactureTalent":  // Ne pas sélecdtionner la première ligne car on doit dans ce cas sélectionner la derbnière facture
                    //case "GridFactureCommission": // Ne pas sélectionenr la première ligne car dans ce cas on doit sélectionner la dernière facture
                    selectGridFirstRow(gridName);
                    break;
            }
            $("#txtNoData").css("display", "none");
        }
        else {
            $("#txtNoData").css("display", "block");
            $("#txtNoData").delay(2000)
                .queue(function (next) {
                  $(this).css('display', 'none');
                  next();
              });
        }
    }
    if (isKendoGridPopup(gridName)) // si c'est une grid popup
    {
        $("#" + gridName).on("dblclick", "tr.k-state-selected", function (elem) {
            FnGridPopupPreviewItem(gridName, event)
        });

    } else {    //Bind de l'event on Double Click, si on a le bouton "Visualiser"
        let btnVisualiser = $("#" + gridName + " .k-header.k-grid-toolbar button[btn-action-id='Visualiser']");
        if (btnVisualiser.length == 1) {
            $("#" + gridName).on("dblclick", "tr.k-state-selected", function () {
                $("button[btn-action-id='Visualiser']").trigger("click");
            });
        }
    }
}

function FnGridPopupPreviewItem(idGrid, e) {
    let grid = getKendoGrid(idGrid);
    let dataItemToEdit = null;
    // Si on passe l'évent c'est qu'on vient du dblClick
    // Si on ne passe pas l'évent c'est qu'on vient du btnVisualiser
    if (e) {
        let trToEdit = currentDataRowClicked(e, idGrid);
        dataItemToEdit = grid.dataItem(trToEdit);
    } else {
        dataItemToEdit = currentDataItem(idGrid);
    }
    dataItemToEdit.isEditable = false

    grid.editRow(dataItemToEdit);
}

function addRowCssForDataProperty(e, propertyName, cssColorClass) {
    var rows = e.sender.tbody.children();
    for (var j = 0; j < rows.length; j++) {
        var row = $(rows[j]);
        var dataItem = e.sender.dataItem(row);
        if (dataItem.get(propertyName) == 'O') {
            row.addClass(cssColorClass);
        }
    }

}

// Appel de fonction spécifique au moment de l'édition (GridPopup)
function OnCustomEditPopupGridItem(e) {
    let gridName = e.sender.element.attr('id');
    let dataItem = e.model;

    //var editWindow = $(e.container).data("kendoWindow");
    // sst 17/06/2017
    // çà peut servir pour faire des choses supplémentaires 
    // par exemple lors de la fermeture de la popup
    // http://www.telerik.com/forums/grid-popup-edit-with-cutom-template-close-event
    // e.container.data().kendoWindow.bind("deactivate", function () { console.log(1); });

    switch (gridName) {
        case "GridPlanning":
            OnCustomEditPopupGridItem_Planning(dataItem, e); // implémentée dans planning.js
            break;
        case "GridTableItemListTableItem":
            OnCustomEditPopupGridItem_TableItemList(dataItem); // implémentée dans refdata.js
            break;
        case "GridOperateur":
            OnCustomEditPopupGridItem_Operateur(dataItem); // implémentée dans operateur.js
            break;
        case "GridAyantDroit":
            OnCustomEditPopupGridItem_AyantDroit(dataItem); // implémentée dans AyantDroit.js
            break;
        case "GridOeuvreArchive":
            OnCustomEditPopupGridItem_ArchiveFinancement(dataItem); // implémentée dans oeuvre.js
            break;
        case "GridTalentHistorique_Transfere":
            OnCustomEditPopupGridItem_Historique_Transfere(dataItem); // implémentée dans oeuvre.js
            break;
        case "GridTalentCV":
            OnCustomEditPopupGridItem_TalentCV(dataItem);
            break;
    }

}


// Appel de fonction spécifique au moment de l'édition (GridPopup)
function OnCustomEditSubGridItem(gridName, dataItem) {
    console.log("OnCustomEditSubGridItem", gridName)

    switch (gridName) {
        case "SubGridEngagementDetail_Planning":
            OnCustomEditSubGridEngagementDetail_Planning(dataItem); // implémentée dans planning.js
            break;

    }

}

//APPEL de cette fontion au moment du sauvegarde du popup(GridPopup)
//function OnKendoGridPopupSave(gridName) {
//    return function (e) {
//        OnCallKendoGridPopupSave(e, gridName);
//    }
//}

//function OnCallKendoGridPopupSave(e, gridName) {
//    switch (gridName) {
//        case "GridTalentCV":
//            fnBeforeSaveTalentCV(e);
//            break;
//    }
//}

function OnKendoGridSaveEnd(gridName) {
    return function (e) {
        OnCallKendoGridSaveEnd(e, gridName);
    }
}

function OnCallKendoGridSaveEnd(e, gridName) {
    console.log("OnKendoGridSaveEnd - gridName = ", gridName)
    if (arguments != null && arguments.length > 0 && arguments[0].response != null && arguments[0].response.Errors == null) {
        if (e.type == "update" || e.type == "create") {
            DataSaved();
            //MCA : 30/04/218
            // ajout de test en cas de creation
            //selectionner la ligne ajoutée
            if (e.type == "update" || e.type == "create") {
                // SST 26/04/2018
                // selection automatique de la ligne after save
                SetPopupGridSelection(e);
            }
            // YTR / SST : 20/08/2018
            // Aprés le save CV actions spécifiques
            //let gridName = e.sender.element.attr('id');
            switch (gridName) {
                case "GridTalentCV":
                    RefreshGrid("GridTalentCVParametrage_chapitre");
                    //RefreshGrid("GridTalentCVParametrage_SecteurActiv");
                    break;
            }
        }
        if (e.type == "destroy") {
            DataDeleted();
        }
    }

}
// SST : 28/04/2018
// Comme RefreshGridWithArgs mais sans le RefreshGrid
// car les grid kendo popup aprés le update lancent 
// toute seule un refresh
function SetPopupGridSelection(e) {
    if (!e.sender.selectionContext) {
        return;
    }
    // SST 26/04/2018
    // selection automatique de la ligne after save
    e.sender.actionOnDatabindArgs = {
        action: "SelectDataRowOnLoad",
        paramName: e.sender.selectionContext.idFieldName,
        paramValue: e.sender.selectionContext.idItem
    };
}

function OnKendoGridErrorHandler(e) {
    //console.log("OnKendoGridErrorHandler", e)
    // Erreur de perte de connexion
    if (e.status == "error" && e.errorThrown == "Forbidden") {
        // Renvoie vers la page Login
        window.location.href = urlLogin;
    }
        // Erreur 401 Unhautorized, ....)
    else if (e.status == "error" && e.xhr && e.xhr.status == 401) {
        let message = "<strong>Accès refusé.\nVeuillez contacter l'administrateur.</strong>";
        if (e.xhr.responseText) {
            message += e.xhr.responseText;
        }
        generateWithModal(message, 'error');
    }
        // Erreur 500 ....)
    else if (e.status == "error" && e.xhr && e.xhr.status == 500) {
        let message = "";
        if (e.xhr.responseJSON && e.xhr.responseJSON.error) {
            message += e.xhr.responseJSON.error;
        }
        else if (e.xhr.statusText) {
            message += e.xhr.statusText;
        }
        generateWithModal(message, 'error');
    }
        // Erreur d'enregistrement (Erreur de base de données sur les opérations write de gridPopup)
    else if (e.status == "error" && e.xhr && e.xhr.responseJSON) {
        e.preventDefault();
        let message = "<strong><u>Erreur d'application : <br /></u></strong>";
        if (e.xhr.responseJSON.error) {
            message += e.xhr.responseJSON.error;
        }
        generateWithModal(message, 'error');
    }
        // Autres erreurs
    else if (e.status == "error" && e.xhr) {
        e.preventDefault();
        let message = "";
        if (e.xhr.responseText) {
            message += e.xhr.responseText;
        }
        // Si on a un xml http response text, l'afficher dans la div de contenu principale
        // car la tooltip ets trops petite pour l'afficher
        generateWithModal(message, 'error');
    }
    else if (e.status == "customerror" && e.errors) {
        // Erreur de validation serveur  sur les opérations write de gridPopup
        // c'est à dire quand ModelState.IsValid = false dans le Controller via une règle serveur
        // ou bien côté controlleur également, volontairment on a fait par exempe ModelState.AddModelError("field", ex)
        $(".k-grid").each(function () {
            var grid = $(this).data("kendoGrid");
            if (grid !== null && grid.dataSource == e.sender) {

                grid.one("dataBinding", function (ev) {
                    ev.preventDefault();
                    let message = "<strong><u>Erreur lors de l'enregistrement des données : <br /></u></strong>";
                    displaySaveErrors(e.errors);
                });
            }
        });
    }
}
//MCA : 11/04/2018
// ticket 333
function SelectNextRow(gridName) {
    let grid = getKendoGrid(gridName);
    grid.select(grid.select().next("tr"));
}
function SelectPreviousRow(gridName) {
    let grid = getKendoGrid(gridName);
    grid.select(grid.select().prev("tr"))
}