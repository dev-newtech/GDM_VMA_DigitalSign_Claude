
function GetCurrentAffaire() {
    return { idAffaire: currentDataField("GridAffaire", "AFFA_ID") }
}

function fnSetAffaireGrid(e) {
    // mettre du code juste si nécessaire juste aprés le dataBound
    $("button.k-button.k-button-icontext[btn-action-id='Valider']").hide()
    $("button.k-button.k-button-icontext[btn-action-id='Invalider']").hide()
}


function SelectAffaire(e) {
    let gridName = e.sender.element.attr('id');
    let grid = $("#" + gridName).data("kendoGrid");
    var model = grid.dataItem(grid.select());
    let menu = $(".btn-menu-container ul[btn-action-id='OutilAffaire_Menu']").data("kendoMenu");
    //if (model.CATE_OEUV_CODE != "LM") {
    //    menu.enable("li:eq(5)", false);
    //} else {
    //    menu.enable("li:eq(5)", true);
    //}
    // a chaque select il faut cacher les deux boutons et le faire
    //  apparaitre selon le AFFA_VALI 
    $("button.k-button.k-button-icontext[btn-action-id='Valider']").hide()
    $("button.k-button.k-button-icontext[btn-action-id='Invalider']").hide()

    if (model.AFFA_VALI == 'N') {
        $("button.k-button.k-button-icontext[btn-action-id='Valider']").show()
    } else {
        $("button.k-button.k-button-icontext[btn-action-id='Invalider']").show()
    }

}
function fnInvaliderAffaire() {
    validate();
}
function fnValiderAffaire() {
    validate();
}
function validate() {
    let idAffaire = GetCurrentAffaire().idAffaire;
    if (idAffaire == null)
        return;
    var data = { id: idAffaire };
    ShowSpinner()
    $.ajax({
        url: urlAffaireData,
        data: data,
        success: function (affaireRawDataItem) {
            // Binding MVVM
            viewModelContext.bindViewModel_Affaire(affaireRawDataItem);
            // Autres intialisation des juste données aprés le bind
            viewModelAffaire.dataBind();
            $.post({
                url: urlAffaire_Valider,
                data: viewModelAffaire.getJSON(), //easy way to get a clean copy
                success: function (data) {
                    HideSpinner()
                    if (data.dataRule.IsValid == false) {
                        generateWithModal(data.dataRule.Message, "error");
                        return false;
                    } else {
                        viewModelAffaire.set("AFFA_VALI_BOOL", data.viewModel.AFFA_VALI_BOOL);
                        viewModelAffaire.set("AFFA_OPER_VALI", data.viewModel.AFFA_OPER_VALI);
                        viewModelAffaire.set("AFFA_DATE_VALI", data.viewModel.AFFA_DATE_VALI);
                        viewModelAffaire.saveAffaireValidation();
                    }
                }
            });
        }
    });
}
function DisplayData_Affaire(zone) {

    if (zone == "TabAffaireListe") {
        navigationContext.fnSetTabContentGridTitle(zone, "GridAffaire");
        return;  // Ne pas recharger la liste
    }

    let idAffaire = GetCurrentAffaire().idAffaire;
    if (idAffaire == null)
        return;

    // La div liste est toujours le premier enfant exemple TabOeuvreListe > oeuvreList
    let targetDivListSelector = "div#" + zone + " > div:eq(0)";
    // La div details est toujours le deuxième enfant exemple TabOeuvreListe > oeuvreDetails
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
    data = { idAffaire: idAffaire },
    success = function (data) {
        HideSpinner();
        $(targetDivListSelector).html(data);
    });
}


function fnAjouterAffaire(e) {
    FnEdit_Affaire(0);
}
function fnVisualiserAffaire(e) {
    let idAffaire = currentDataField("GridAffaire", "AFFA_ID");
    if (idAffaire == null)
        return;
    FnEdit_Affaire(idAffaire)
}

function fnModifierAffaire(e) {
    let idAffaire = currentDataField("GridAffaire", "AFFA_ID");
    if (idAffaire == null)
        return;
    FnEdit_Affaire(idAffaire)
}

//function fnSupprimerAffaire(e) {

//    let idAffaire = currentDataField("GridAffaire", "AFFA_ID");
//    if (idAffaire == null)
//        return;
//    var data = { idAffaire: idAffaire };
//    $.ajax({
//        url: urlAffaireDelete,
//        data: data,
//        success: function (response) {

//        }
//    });

//}
function fnSupprimerAffaire() {
    let actionDroit = $(event.target).attr("btn-action-droit");
    if (hasDroit(parseInt(actionDroit)) == false) {
        generateWithModal("Vous n'avez pas le droit d'effectuer cette action.", "error");
        return;
    }

    //underConstruction();
    showDialogYesNo("Voulez-vous supprimer l'affaire sélectionnée ?", fnSupprimerAffaireCheckRules_CallBack);
}
function fnSupprimerAffaireCheckRules_CallBack(userResponse) {
    if (userResponse == false)
        return;
    let idAffaire = currentDataField("GridAffaire", "AFFA_ID");
    if (idAffaire == null)
        return;
    ShowSpinner();
    $.post({
        url: urlAffaireBeforeDestroy,
        data: { idAffaire: idAffaire },
        success: function (rules) {
            HideSpinner();
            if (rules && rules.length > 0) {
                // S'il y a certaines règles de validation de suppression, 
                // il faut les faire accepter toutes par l'utilisateur
                // avant de procéder à la supression
                let rulesSummary = "";
                rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                showDialogOk(rulesSummary);
                return;
            } else {
                fnSupprimerAffaire_CallBack(idAffaire);
            }
        }
    });
}

function fnSupprimerAffaire_CallBack(affaireID) {
    ShowSpinner();
    $.post({
        url: urlAffaireDestroy,
        data: { idAffaire: affaireID },
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log(response.message)
                generateWithModal("Erreur lors de la suppression de l'affaire !", "error");
            } else {
                DataDeleted();
                //Effacer le filtre avant de refraîchir
                GridResetFilter("GridAffaire");
                // Rafraîchir la liste
                RefreshGrid("GridAffaire");
            }
        }
    });
}

function FnEdit_Affaire(idaffaire) {

    var data = { id: idaffaire };
    ShowSpinner();
    $.ajax({
        url: urlAffaireData,
        data: data,
        success: function (affaireRawDataItem) {
            // Cacher la zone liste
            $("div#affaireList").slideUp();
            // Binding MVVM
            viewModelContext.bindViewModel_Affaire(affaireRawDataItem);
            // Autres intialisation des juste données aprés le bind
            viewModelAffaire.dataBind();
            // Montrer la zone Détails
            $("div#affaireDetails").slideDown();
            HideSpinner();
        }
    });
}

function onSelectAffaireTabStrip(e) {
    viewModelAffaire.selectTab(e);
}
//function EtatAffaireData() {
//    viewModelAffaire.etatAffaireData();
//}


function SaveAffaireData() {
    viewModelAffaire.save();

}

function fn_Affaire_ModifContractant_CallBack(rep) {
    viewModelAffaire.modifContractant(rep);
}

function fn_Affaire_MuterContractant_CallBack(rep) {
    viewModelAffaire.muterContractant(rep);
}

function AffaireTransfertWeb(rep) {
    viewModelAffaire.transfertWeb(rep);
}

/*************************  Fonction JS Ecran Detail *****************************************    */


function fnAjouterAffaireDetail_Planning(e) {
    console.log("fnAjouterAffaireDetail_Planning  e ");
}

function fnAnnulerAffaireDetail_Planning(e) {
    console.log("fnAnnulerAffaireDetail_Planning  e ");
}

function JsParamsListRead_SubGridAffaireAffaire(e) {

}


function fnCopierAffaireClausesMAT(e) {
    // Instance de la grid
    let grid = $("#GridAffaireClausesMAT").data("kendoGrid");

    // 1. Récupérer le item sélectionné
    let itemToCopy = currentDataItem("GridAffaireClausesMAT");
    if (!itemToCopy) {
        return;
    }

    // 2. Dupliquer le item sélectionné
    let itemDuplicatat = cloneObject(itemToCopy);
    itemDuplicatat.CLMA_ID = 0; // Pour indiquer par
    itemDuplicatat.dirty = true;
    // la suite que çà sera une opération d'ajout

    // 3. Ajout du duplicat à la grille
    grid.dataSource.insert(0, itemDuplicatat);

    // 4. Sélectionner la dataRow duplicat
    selectGridFirstRow("GridAffaireClausesMAT");

    //5. Edit de cette dataRow : Ouvrir la ligne sélectionnée    url: urlWebApiAffaireBaseUrl
    let trFirst = $("#GridAffaireClausesMAT tbody").find("tr:first");
    grid.editRow(trFirst);
}
function fnAjouterAffaireClausesMAT(e) {
    console.log("fnAjouterAffaireClausesMAT");
}

function fnImprimerAffaireClausesMAT(e) {
    // 1. Récupérer le item sélectionné
    let itemImprim = currentDataItem("GridAffaireClausesMAT");
    let toDay = new Date();
    itemImprim.CLMA_DATE_EDIT = toDay;
    // Instance de la grid
    let grid = $("#GridAffaireClausesMAT").data("kendoGrid");

    if (!itemImprim) {
        return;
    }
    window.open("about:blank", "editionWindow");
    //let toDay = new Date();
    //currentDataItem("GridAffaireClausesMAT").CLMA_DATE_EDIT = toDay;
    //// Post fixer ReportGeneral
    let idClause = itemImprim.CLMA_ID;
    let reportConfig = [{ paramName: "idClause", paramValue: idClause }]


    let objReportConfig = {
        // Définition des membres de base
        reportName: 'ClauseMateriel',
        reportKendoTitle: "Clause Matériel - Lettre",
        reportParams: reportConfig
    };

    // Récupérer les params du viewModel
    let reportConfigItem = JSON.stringify(objReportConfig)

    //Alimenter le chamsp hidden
    $("#frmPostReportParam  input#reportParam").val(reportConfigItem);

    $("#frmPostReportParam")[0].target = "editionWindow";
    $("#frmPostReportParam")[0].method = "POST";
    $("#frmPostReportParam")[0].action = urlReportBaseViewGeneral; //urlReportAffaireClauseMat;
    $("#frmPostReportParam")[0].submit();

}
function fnOutilAffaire_MenuAffaire(actionName) {
    // MCA SST 25/01/2018 c code est nécessaire
    // sinon mmeme si le li a le style "grisé", le click se produit quand même
    if ($(event.target).parent().hasClass("k-state-disabled")) {
        return;
    }

    switch (actionName) {
        case "FicheComptable":
            fnEditionFicheComptable();
            break;
        case "FicheAffaire":
            fnEditionFicheAffaire();
            break;
        case "EditionGlobaleEch":
            fnEditionGlobaleEch();
            break;
        case "FicheAffaireTalentSociete":
            fnEditionFicheAffaireTalentSociete();
            break;
    }
}
function fnEditionFicheAffaire() {
    let curretIem = currentDataItem("GridAffaire");
    if (curretIem == null)
        return;
    EditionFicheAffaire(curretIem.AFFA_ID)
}
function fnEditionFicheAffaireTalentSociete() {
    let curretIem = currentDataItem("GridAffaire");
    if (curretIem == null)
        return;
    lstAffaireM = GetLstAffairePhysicOrMoral(curretIem.METI_CODE, curretIem.TALE_ID, curretIem.OEUV_ID)
    if (lstAffaireM != null) {
        lstAffaireM.forEach(function (item) {
            EditionFicheAffaire(item.AFFA_ID)
        });
    }
}
function EditionFicheAffaire(idAffaire) {
    let windowName = kendo.format("FicheAffaireResume{0}", idAffaire);
    let paramArray = [{ paramName: "paramIdAffaire", stiParam: "paramIdAffaire", paramValue: idAffaire }];
    fnGetCrystalReport('ReportGeneral', 'FicheAffaireResume', 'ED_FIC_AFF', 'Fiche Affaire', paramArray, null, windowName)

}
function GetLstAffairePhysicOrMoral(metier, idTalent, idOeuvre) {
    let result = null;
    ShowSpinner();
    $.post({
        url: urlGetLstAffairePhysicOrMoral,
        data: { metier: metier, idTalent: idTalent, idOeuvre: idOeuvre },
        async: false,
        success: function (data) {
            HideSpinner();
            result = data.result;
        }
    })
    return result;
}
function fnEditionGlobaleEch(confirme) {

    let curretIem = currentDataItem("GridAffaire");
    if (curretIem == null)
        return;
    if (confirme !== true) {
        fnConfirmerIrreversible({
            titre: "Facturer toute l'affaire",
            lignes: [
                ["Affaire", curretIem.AFFA_ID + (curretIem.AFFA_LIBE ? " – " + curretIem.AFFA_LIBE : "")],
                ["Échéances jusqu'au", kendo.toString(getDateLastDayForNextMonths(0), "dd/MM/yyyy")]
            ],
            consequence: "Les demandes de facture, les factures de commission, les factures talent et les appels "
                + "d'échéance vont être créés et numérotés. Les numéros attribués sont définitifs : "
                + "une erreur ne pourra être corrigée que par avoir."
        }, function () { fnEditionGlobaleEch(true); });
        return;
    }
    ShowSpinner();
    $.post({
        url: urlCreationDesDemandesFact,
        data: {
            AFFA_LIBE: curretIem.AFFA_ID,
            debutDate: getJsonDate(new Date()),
            finDate: getJsonDate(getDateLastDayForNextMonths(0)),
            Comptable: curretIem.COMP_CODE,
            AFFA_SACD: false,
        },
        success: function (data) {
            HideSpinner();
            if (data.success == true) {
                fnFacturationCommission();
            }
            else {
                generateWithModal("Facturation Incomplète...", "error");
            }
        }
    })
}
function fnFacturationCommission() {
    let curretIem = currentDataItem("GridAffaire");
    if (curretIem == null)
        return;
    //(string AFFA_LIBE, string debutDate,
    //string finDate, string Comptable, bool AFFA_SACD)
    ShowSpinner();
    $.post({
        url: urlFacturationCommission,
        data: {
            AFFA_LIBE: curretIem.AFFA_ID,
            debutDate: getJsonDate(new Date()),
            finDate: getJsonDate(getDateLastDayForNextMonths(0)),
            Comptable: curretIem.COMP_CODE,
            AFFA_SACD: false,
        },
        success: function (data) {
            HideSpinner();
            if (data.success == true) {
                fnFacturationFactTalent();
            }
            else {
                generateWithModal("Facturation Incomplète...", "error");
            }
        }
    })
}
function fnFacturationFactTalent() {
    let curretIem = currentDataItem("GridAffaire");
    if (curretIem == null)
        return;
    //(string AFFA_LIBE, string debutDate,
    //string finDate, string Comptable, bool AFFA_SACD)
    ShowSpinner();
    $.post({
        url: urlFacturationFactTalent,
        data: {
            AFFA_LIBE: curretIem.AFFA_ID,
            debutDate: getJsonDate(new Date()),
            finDate: getJsonDate(getDateLastDayForNextMonths(0)),
            Comptable: curretIem.COMP_CODE,
            AFFA_SACD: false,
        },
        success: function (data) {
            HideSpinner();
            if (data.success == true) {
                fnFacturationAETalent();
            }
            else {
                generateWithModal("Facturation Incomplète...", "error");
            }
        }
    })
}
function fnFacturationAETalent() {
    let curretIem = currentDataItem("GridAffaire");
    if (curretIem == null)
        return;
    //(string AFFA_LIBE, string debutDate,
    //string finDate, string Comptable, bool AFFA_SACD)
    ShowSpinner();
    $.post({
        url: urlFacturationAETalent,
        data: {
            AFFA_LIBE: curretIem.AFFA_ID,
            debutDate: getJsonDate(new Date()),
            finDate: getJsonDate(getDateLastDayForNextMonths(0)),
            Comptable: curretIem.COMP_CODE,
            AFFA_SACD: false,
        },
        success: function (data) {
            HideSpinner();
            if (data.success == true) {
                generateWithModal("Facturation terminée...", "success");
            }
            else {
                generateWithModal("Facturation Incomplète...", "error");
            }
        }
    })
}
function fnEditionFicheComptable() {
    fnShowDialogReport('listFicheComptableAffaire', 1, null, 520, 360, "OutilAffaire");
}