navigationContext = {
    /// <reference path="navigation.js" />
    // SST 21/04/2017 : Pour le moment, les paramètres gridName et readUrl ne sont 
    // pas utilisés mais pourront servir
    fnSetTabContentGridTitle(tabContent, gridName, readUrl) {
        let contentTitle = "";
        let dataItem = {};
        let itemName = "";
        let itemNameAuxiliaire = "";
        let contentSubTitle = "";
        let gridContext = tabContent + "|" + gridName;

        if (tabContent.indexOf("TabTalent") == 0) {
            itemName = currentDataField("GridTalent", "TalentFullName", true);
        }
        else if (tabContent.indexOf("TabOeuvre") == 0) {
            itemName = currentDataField("GridOeuvre", "OEUV_TITR", true);
            dataItem = currentDataItem("GridOeuvre", true);
            if (dataItem) {
                contentSubTitle = kendo.format("Oeuvre : {0}, Categ : {1} {2} {3}, Producteur : {4}"
                    , dataItem.OEUV_ID
                    , dataItem.CATE_OEUV_CODE
                    , dataItem.OEUV_DATE_SORT ? "Date de sortie :" : ""
                    , kendo.format("{0:dd/MM/yyyy}", dataItem.OEUV_DATE_SORT)
                    , dataItem.OEUV_PROD_DROI_NOM
                );
                contentSubTitle = kendo.format("<h6>{0}</h6>", contentSubTitle);
            } else {
                contentSubTitle = "";
            }
        } else if (tabContent.indexOf("TabAffaireClausesMat") == 0 || (tabContent.indexOf("TabAffaireContrats") == 0)) {
            if (gridContext == "TabAffaireContrats|GridChampFusion")
                return;
            itemName = currentDataField("GridAffaire", "AFFA_LIBE", true);
            itemNameAuxiliaire = currentDataField("GridAffaire", "AFFA_ID", true);
            itemName = itemName + " (" + itemNameAuxiliaire + ")";

            dataItem = currentDataItem("GridAffaire", true);
            if (dataItem) {
                contentSubTitle = kendo.format("<div class=\"col-md-12\"><div class=\"col-md-6\"><div class=\"form-group\">{0} ({1})</div> <div class=\"form-group\">Catégorie d'oeuvre: {2}</div><div class=\"form-group\">Rôle tenu :{3}</div></div><div class=\"col-md-6\"><div class=\"form-group\">{4} ( {5} ) </div><div class=\"form-group\">Activité: {6}</div></div></div>  "
                    , dataItem.AFFA_TALE_NOM
                    , dataItem.TALE_ID
                    , dataItem.CATE_OEUV_CODE
                    , dataItem.AFFA_ROLE_TENU
                    , dataItem.AFFA_CONT_NOM
                    , dataItem.AFFA_CONT_COUR_ID
                    , dataItem.ACTI_CODE

                );

            } else {
                contentSubTitle = "";
            }
        } else if (tabContent.indexOf("TabAffaireClauses") == 0) {

            itemName = currentDataField("GridAffaire", "AFFA_LIBE", true);
            itemNameAuxiliaire = currentDataField("GridAffaire", "AFFA_ID", true);
            itemName = itemName + " (" + itemNameAuxiliaire + ")";
            dataItem = currentDataItem("GridAffaire", true);
            if (dataItem) {
                contentSubTitle = kendo.format("<div class=\"col-md-12\"><div class=\"col-md-3\"><div class=\"form-group\">{0} ({1})</div><div class=\"form-group\">Catégorie d'oeuvre: {2}</div></div><div class=\"col-md-3\"><div class=\"form-group\">Date de sortie :{3}</div><div class=\"form-group\">{4} ( {5})</div></div><div class=\"col-md-3\"><div class=\"form-group\">Activité: {6}</div><div class=\"form-group\">Date de fin de droit: {7}</div></div></div>  "
                    , dataItem.AFFA_TALE_NOM
                    , dataItem.TALE_ID
                    , dataItem.CATE_OEUV_CODE
                    , kendo.format("{0:dd/MM/yyyy}", dataItem.OEUV_DATE_SORT)
                    , dataItem.AFFA_CONT_NOM
                    , dataItem.AFFA_CONT_COUR_ID
                    , dataItem.ACTI_CODE
                    , kendo.format("{0:dd/MM/yyyy}", dataItem.AFFA_DATE_FIN_DROI)

                );

            } else {
                contentSubTitle = "";
            }
        }
        else if (tabContent.indexOf("TabAffaireAgents") == 0) {

            itemName = currentDataField("GridAffaire", "AFFA_LIBE", true);
            contentSubTitle = "";

        }
        else if (tabContent.indexOf("TabCompteur") == 0) {

            itemName = currentDataField("GridCompteur", "OEUV_TITR", true);

            contentSubTitle = "";

        }
        else if (tabContent.indexOf("TabContractant") == 0) {

            itemName = currentDataField("GridContractant", "CONT_NOM", true);

            contentSubTitle = "";

        }
        else if (tabContent.indexOf("TabContractantEcheances") == 0) {
            itemName = currentDataField("GridEcheance", "CONT_NOM", true);
            contentSubTitle = "";
        }
        else if (tabContent.indexOf("TabGDATalentAffaire") == 0) {
            dataItem = currentDataItem("GridGDATalent", true);
            let strAux;
            if (dataItem.TALE_ARCH_AUTO == "O")
                strAux = "Gestion auto. des index";
            else
                strAux = "Gestion manuel des index";
            if (dataItem) {
                contentSubTitle = kendo.format("{0} {1} {2}"
                    , dataItem.TALE_ARCH_PREN
                    , dataItem.TALE_ARCH_NOM
                    , strAux
                );
                contentSubTitle = kendo.format("<h6>{0}</h6>", contentSubTitle);
            } else {
                contentSubTitle = "";
            }

        };

        switch (gridContext) {
            case "TabTalentListe|GridTalent":
                contentTitle = "TALENTS : Liste";
                break;
            case "TabTalentMandats|GridMandat":
                contentTitle = "Mandats de : {0}";
                break;
            case "TabMandatListe|GridMandat":
                contentTitle = "MANDATS : Liste";
                break;
            case "TabTalentSpecialites|GridTalentSpecialites":
                contentTitle = "Spécialités de : {0}";
                break;
            case "TabTalentAffaires|GridAffaire":
                contentTitle = "Affaire : Liste ({0})";
                break;

            case "TabTalentPlanning|GridPlanning":
                contentTitle = "Planning Talent ({0})";
                break;
            case "TabTalentPlanning|SubGridEngagementDetail_Planning":
                contentTitle = "Engagements";
                break;

            case "TabTalentPlanning|GridAffaire":
                contentTitle = "Affaire : Liste ({0})"
                break;

            case "TabTalentDistinctions|GridDistinction":
                contentTitle = "Distinctions par talent : {0}";
                break;
            case "TabTalentDistinctions|GridOeuvre":
                contentTitle = "Oeuvre : Liste";
                break;

            case "TabTalentAyDroit|GridTalentAyDroit":
                contentTitle = "Ayant-Droits : Liste ({0})";
                break;
            case "TabTalentAyDroit|GridAyantDroit":
                contentTitle = "Liste des ayant-Droits";
                break;
            //case "TabTalentCV|GridTalentCV":
            //    contentTitle = "CV : Liste des références de {0}";
            //    break;
            case "TabTalentCV|GridTalentCVParametrage_chapitre":
                contentTitle = "CV : Liste des chapitres de {0}";
                break;
            case "TabTalentCV|GridAffaire":
                contentTitle = "Affaire : Liste ({0})"
                break;
            case "TabTalentCV|GridOeuvre":
                contentTitle = "Oeuvre : Liste";
                break;

            case "TabTalentOeuvres|GridOeuvre":
                contentTitle = "Oeuvre : Liste ({0})";
                break;

            case "TabTalentEcheances|GridEcheance":
                contentTitle = "Echéances du talent ({0})";
                break;

            case "TabTalentEncaComm|GridEncaComm":
                contentTitle = "Encaissements commissions affectés au talent {0}";
                break;

            case "TabTalentEncaTalent|GridEncaTalent":
                contentTitle = "Encaissements Talent affectés au talent {0}";
                break;

            case "TabTalentResumes":
                break;
            case "TabTalentClauses|GridClause":
                contentTitle = "Clauses pourcentage : Liste ({0})";
                break;

            //Contractant*******************************************
            case "TabContractantListe|GridContractant":
                contentTitle = "CONTRACTANTS : Liste";
                break;
            case "TabContractantEcheances|GridEcheance":
                contentTitle = "Echéances du contractant : {0}";
                break;

            //Agent*******************************************
            case "TabAgentListe|GridAgent":
                contentTitle = "AGENTS : Liste";
                break;
            case "TabContractantClauses|GridClause":
                contentTitle = "Clauses Pourcentage : Liste ({0})";
                break;
            //Affaire *******************************************
            case "TabAffaireListe|GridAffaire":
                contentTitle = "Affaires : Liste";
                break;
            case "TabAffaireEcheances|GridEcheance":
                contentTitle = "Echéances de l'affaire";
                break;
            case "TabAffaireEncaComm|GridEncaComm":
                contentTitle = "Encaissements commissions affectés à l'affaire";
                break;
            case "TabAffaireEncaTalent|GridEncaTalent":
                contentTitle = "Encaissements Talent affectés à l'affaire";
                break;
            case "TabAffaireClauses|GridClauseAffaire":
                contentTitle = " Clauses Pourcentage: Liste - {0} ";
                break;
            case "TabAffaireAgents|GridAgent":
                contentTitle = " Agents: Liste ( {0} )";
                break;
            case "TabAffaireContrats|GridAffaireContrats":
                contentTitle = " Contrat: Liste ( {0} )";
                break;

            //ClauseMat*********************
            case "TabAffaireClausesMat|GridAffaireClausesMAT":
                contentTitle = " Clauses matériel: Liste - {0} ";
                break;
            // Oeuvre *****************************************************

            case "TabOeuvreListe|GridOeuvre":
                contentTitle = "Oeuvres : Liste";
                break;
            case "TabOeuvreTalents|GridTalent":
                contentTitle = "Talent : Liste ({0})";
                break;
            case "TabOeuvreAffairesMg|GridAffaire":
                contentTitle = "Affaires MG : Liste ({0})";
                break;
            case "TabOeuvreAffairesPrc|GridAffaire":
                contentTitle = "Affaires % : Liste ({0})";
                break;
            case "TabOeuvreEcheances|GridEcheance":
                contentTitle = "Echéances de l'oeuvre : {0}";
                break;
            case "TabOeuvrePlanning|GridPlanning":
                contentTitle = "Engagement des talents dans \"{0}\"";
                break;
            case "TabOeuvrePlanning|SubGridEngagementDetail_Planning":
                contentTitle = "Engagements";
                break;
            case "TabOeuvreDistinctions|GridDistinction":
                contentTitle = "Distintions par oeuvre : \"{0}\"";
                break;
            case "TabOeuvreCompteurs|GridCompteurOeuvre":
                contentTitle = "Compteurs : Liste : \"{0}\"";
                break;

            case "TabOeuvreCompteurs|GridCompteurOeuvre":
                contentTitle = "Compteurs : Liste : \"{0}\"";
                break;

            case "TabOeuvreEncaComm|GridEncaComm":
                contentTitle = "Encaissements commissions relatifs à une oeuvre<br>Oeuvre : \"{0}\"";
                break;

            case "TabOeuvreEncaTalent|GridEncaTalent":
                contentTitle = "Encaissements Talent relatifs à une oeuvre<br>Oeuvre : \"{0}\"";
                break;




            // Compteur *******************************************
            case "TabCompteurListe|GridCompteur":
                contentTitle = "Compteurs : Liste";
                break;

            case "TabCompteurListe|GridCompteurDetail":
                contentTitle = "Détail des compteurs : Liste";
                break;


            case "TabCompteurClauses|GridClause":
                contentTitle = "Clauses pourcentage : Liste ({0})";
                break;

            case "TabCompteurListe|GridComptage":
                contentTitle = "Liste des comptages";
                break;

            //  Echeance *************************************
            case "TabEcheanceProduction|GridEcheance":
                contentTitle = "Echeances (Production période)";
                break;
            case "TabEcheanceRetard|GridEcheance":
                contentTitle = "Echeance (Retards)";
                break;

            //Clause ******************
            case "TabClauseListe|GridClause":
                contentTitle = "Clauses Pourcentage : Liste";
                break;
            case "TabGDATalentList|GridGDATalent":
                contentTitle = "Talents - Archive : Liste";
                break;
            case "TabGDATalentAffaire|GridDossierArchive":
                contentTitle = "Dossiers - Archive : Liste";
                break;
        }
        contentTitle = kendo.format(contentTitle, itemName);

        // Supprimer le titre s'il existe
        let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
        let titleDiv = $(elemTitleSelector);
        titleDiv.remove();

        // Insérer le titre
        elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
        let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
        $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);

    }
    , fnSetSimpleContentGridTitle(gridName, readUrl) {
    }
    , fnSetContentSubGridTitle(subGridName) {
        let contentTitle = "";
        let itemName = "";

        switch (subGridName) {
            case "SubGridDetail_Planning":
                let itemName = currentDataField("GridTalent", "TALE_PSEU_PREN", true) + " " + currentDataField("GridTalent", "TALE_PSEU_NOM", true);
                contentTitle = "Engagements de : {0}";
                break;
        }
        contentTitle = contentTitle.replace("{0}", itemName);

        let titleDiv = $("div.k-widget.k-grid#" + subGridName + " > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle");
        titleDiv.remove();
        $("<div class='pull-left' id='GridTitle'><h6>" + contentTitle + "</h6></div>").insertBefore("div.k-widget.k-grid#" + subGridName + " > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right");

    }
    /// Load Url Popup Dv Cachée (comme parcours professionnel talent)
    , loadPopupDiv(idDivContent, popupTitle, width, height) {
        console.log("idDivContent, popupTitle, width, height :", idDivContent, popupTitle, width, height);
        if (!idDivContent) {
            console.log("loadPopupDiv error : missing idDivContent");
            return;
        }
        if (!popupTitle) {
            popupTitle = "GDM Web";
        }
        if (!width) {
            width = 500;
        }
        if (!height) {
            height = 280;
        }
        let divDialogSelector = kendo.format("div#{0}", idDivContent);
        let KendoWindowPopup = $(divDialogSelector).kendoWindow({
            draggable: true,
            modal: true,
            resizable: false,
            visible: false /*don't show it yet*/
        });
        $(divDialogSelector).data("kendoWindow").title(popupTitle)

            .setOptions({
                width: width,
                height: height
            });
        console.log("divDialogSelector", $(divDialogSelector));
        // Montrer la zone pour sélectionner
        // N'oubliez pas dans la vue de mettre collapse dans le css de idDivContent
        $(divDialogSelector).show();
        // Ouvrir la fenêtre
        KendoWindowPopup.data("kendoWindow").center().open();
    }
    /// Load popup (sans binding mvvm )
    , loadUrlPopup(urlPopup, urlData, popupTitle, width, height, level) {
        // appel synchrone pas besoin d'attendre car redirection si pas loggué 
        checkIsUserConnected();

        if (!urlPopup) {
            console.log("loadUrlPopup error : missing urlPopup");
            return;
        }
        if (!urlData) {
            console.log("loadUrlPopup error : missing urlData");
            return;
        }
        if (!popupTitle) {
            popupTitle = "GDM Web";
        }
        if (!width) {
            width = 1200;
        }
        if (!height) {
            height = 700;
        }
        if (!level) {
            level = 1;
        }
        let divDialogSelector = kendo.format("div#divKendoWindow[popupLevel='{0}']", level);
        let KendoWindowPopup = $(divDialogSelector).kendoWindow({
            content: {
                url: urlPopup,
                type: "GET",
                data: urlData,
                error: function (xhr, status, error) {
                    AjaxError(xhr, status, error);
                    KendoWindowPopup.data("kendoWindow").center().close();
                },
            },
            draggable: true,
            modal: true,
            resizable: false,
            close: function () { onCloseUrlPopup(urlData) },
            visible: false /*don't show it yet*/
        });
        $(divDialogSelector).data("kendoWindow").title(popupTitle)
            .setOptions({
                width: width,
                height: height
            });


        // Montrer la zone pour sélectionner
        $(divDialogSelector).removeClass("hidden");

        // Ouvrir la fenêtre
        KendoWindowPopup.data("kendoWindow").center().open();


    }

    /// Load popup et ^binding mvvm à l'ouverture de la kendoWindow
    , loadUrlPopupMvvm(urlPopup, popupName, popupArgs, popupTitle, width, height, level) {
        // appel synchrone pas besoin d'attendre car redirection si pas loggué 
        checkIsUserConnected();

        if (!urlPopup) {
            console.log("loadUrlPopup error : missing urlPopup");
            return;
        }
        if (!popupName) {
            console.log("loadUrlPopup error : missing popupName");
            return;
        }
        if (!popupTitle) {
            popupTitle = "GDM Web";
        }
        if (!width) {
            width = 1200;
        }
        if (!height) {
            height = 700;
        }
        if (!level) {
            level = 1;
        }
        let divDialogSelector = kendo.format("div#divKendoWindow[popupLevel='{0}']", level);
        let KendoWindowPopup = $(divDialogSelector).kendoWindow({
            content: {
                url: urlPopup,
                type: "GET",
                // SST : 20/08/2017
                /*
                    le popupArg n'est pas destiné à être posté mais à binder une fois la popup 
                    chargée, en lus çà n'a pas de sens de poster quoi que ce soit vers 
                    du html statique (.htm)
                */
                //data:popupArgs,
                error: function (xhr, status, error) {
                    AjaxError(xhr, status, error);
                    KendoWindowPopup.data("kendoWindow").center().close();
                }
            },
            draggable: true,
            modal: true,
            resizable: false,
            visible: false /*don't show it yet*/
        });
        $(divDialogSelector).data("kendoWindow").title(popupTitle)
            .setOptions({
                width: width,
                height: height
            });

        // Au chargement de la popup --> Binding MVVM
        $(divDialogSelector).data("kendoWindow").bind("refresh", function (e) {
            navigationContext.fnBindPopup(popupName, popupArgs);
        });

        // Montrer la zone pour sélectionner
        $(divDialogSelector).removeClass("hidden");

        // Ouvrir la fenêtre
        KendoWindowPopup.data("kendoWindow").center().open();


    }
    , fnBindPopup(popupName, popupArgs) {
        switch (popupName) {
            case "CreateIdAffaire":
                viewModelPopupContext.bindViewModel_PopupAffaireId();
                viewModelAffaireId.affaire = popupArgs;
                break;

            case "PopupCopyEcheance":
                viewModelPopupContext.bindViewModel_PopupCopyEcheance();
                viewModelCopyEcheance.echeance = popupArgs;
                break;

            case "PopupCumuls":
                viewModelPopupContext.bindViewModel_PopupClauseCumul(popupArgs);
                break;
            case "PopupCalculRemuTalent":
                viewModelPopupContext.bindViewModel_PopupCalculRemuTalent(popupArgs);
                break;
            case "PopupAgentClefStat":
                viewModelPopupContext.bindViewModel_PopupAgentClefStat(popupArgs);
                break;
            case "PopupCalculEntree":
                viewModelPopupContext.bindViewModel_PopupCalculEntree(popupArgs);
                break;
            //case "PopupAgentStatistique":
            //    viewModelPopupContext.bindViewModel_PopupAgentStatistique(popupArgs);
            //    break;
            case "PopupRechercheMvtFond":
                viewModelPopupContext.bindViewModel_PopupRechercheMvtFond(popupArgs);
                break;

            case "PopupAffectationTalent":
                viewModelPopupContext.bindViewModel_PopupAffectationTalent(popupArgs);
                viewModelAffectationTalent.databind();
                break;
            case "PopupCumulAffectationTalent":
                viewModelPopupContext.bindViewModel_PopupCumulAffectationTalent(popupArgs);
                break;
            case "PopupAffectationCommission":
                viewModelPopupContext.bindViewModel_PopupAffectationCommission(popupArgs);
                viewModelAffectationCommission.databind();
                break;
            case "PopupAffectationOD":
                viewModelPopupContext.bindViewModel_PopupviewModelAffectationOD(popupArgs);
                viewModelAffectationOD.databind();
                break;
            case "PopupAffectationOD_REV":
                viewModelPopupContext.bindViewModel_PopupviewModelAffectationOD_REV(popupArgs);
                viewModelAffectationOD_REV.databind();
                break;
            case "PreviewAyantDroit":
                console.log("ayantDroitRawDataItem", ayantDroitRawDataItem)
                viewModelPopupContext.bindViewModel_PopupPreviewAyantDroit(ayantDroitRawDataItem);
                break;
            case "PopupRechercheAffaire":
                viewModelPopupContext.bindViewModel_PopupRechercheAffaire(popupArgs);
                break;
            case "PopupRecapDetailModele":
                viewModelPopupContext.bindViewModel_PopupModeleRecapRevenuDetail();
                break;
            case "PopupPurgePlaning":
                viewModelPopupContext.bindViewModel_PopupPurgePlanning();
                break;
            case "PopupPlafondTVA":
                viewModelPopupContext.bindViewModel_PopupPlafondTVA(popupArgs);
                break;
            case "PopupMiseAjourPlurimedia":
                viewModelPopupContext.bindViewModel_PopupUpdateIdPlurimedia();
                break;
            case "PopupGroupeMailing":
                viewModelPopupContext.bindViewModel_PopupGroupeMailing();
                break;
            case "PopupMAJIDPlurimedia":
                viewModelPopupContext.bindViewModel_PopupMAJIDPlurimedia(popupArgs);
                break;
            case "FACOComment":
                viewModelPopupContext.bindViewModel_PopupFACOComment();
                break;
            case "FAREComment":
                viewModelPopupContext.bindViewModel_PopupFAREComment();
                break;
            case "PopupResultatCine":
                viewModelPopupContext.bindViewModel_PopupRechecheResultatSortiCineDiffTV();
                viewModelResultatSortiCineDiffTV.databind();
                break;

        }
    }
    , closeKendoWindow(popupLevel) {
        if (!popupLevel) {
            popupLevel = 1;
        }
        let divDialog = kendo.format("divKendoWindow[popupLevel='{0}']", popupLevel);
        // Fermer la boîte de dialogue
        $("div#" + divDialog).data("kendoWindow").close();
    }


    , OnContentMvvmBeforeCall(xhr, containerId) {
        var container = $("#" + containerId);
        if (container == null)
            return false;
        $("#" + containerId).html("")
        $("#" + containerId).hide();
        ShowSpinner();
        return true;
    }

    , OnContentMvvmSuccess(data, xhr, status, containerId, mvvmBindService) {
        switch (mvvmBindService) {
            case "BatchCompta":
                viewModelContext.bindViewModel_BatchCompta(erituresComptablesRawDataItem);
                break;
            case "ModeleRecapRevenu":
                viewModelContext.bindViewModel_ModeleRecapRevenu();
                break;
        }

        HideSpinner();
        $("#" + containerId).show();
    }

    , OnContentMvvmFail(xhr, status, error) {
        console.log("xhr", xhr)
        console.log("status", status)
        console.log("error", error)
        HideSpinner();
        AjaxError(xhr, status, error);
    }

    , downloadFile(url) {
        // appel synchrone pas besoin d'attendre car redirection si pas loggué 
        checkIsUserConnected();

        $('#fraDownload').attr('src', url);
    },

    // ################################# GED External ######################################################
    // SST & YTR : Persister cette variable en global scope dans l'aplication appelante
    // Important : En dehors de la fgrame cad en dehors de ce fichier external.js
    gedAppContext: null,
    loadGedUrlPopup(urlPopup, dataToPost, popupTitle, width, height, level) {
        // appel synchrone pas besoin d'attendre car redirection si pas loggué 
        checkIsUserConnected();

        if (!urlPopup) {
            console.log("loadUrlPopup error : missing urlPopup");
            return;
        }
        if (!dataToPost) {
            console.log("loadUrlPopup error : missing dataToPost");
            return;
        }
        if (!popupTitle) {
            popupTitle = "GDM Web";
        }
        if (!width) {
            width = 1200;
        }
        if (!height) {
            height = 700;
        }
        if (!level) {
            level = 1;
        }
        let divDialogSelector = "div#fraGDAContainer";
        let KendoWindowPopup = $(divDialogSelector).kendoWindow({
            draggable: true,
            modal: true,
            iframe: true,
            resizable: false,
            close: function () { onCloseGEDPopup(dataToPost) },
            open: function () { onOpenGEDPopup(urlPopup, width, height, dataToPost, divDialogSelector) },
            visible: false /*don't show it yet*/
        });
        $(divDialogSelector).data("kendoWindow").title(popupTitle)
            .setOptions({
                width: width,
                height: height
            });


        // Ouvrir la fenêtre
        KendoWindowPopup.data("kendoWindow").center().open();

    }
    , showAreaOpenWindow(service, filter) {
        switch (service) {
            case "oeuvre":
                //MCA : en mode ajout il faut selectionner la cétg d'abord.
                if (filter == null) {
                    generateWithModal("Veuillez séléctionner une catégorie d'oeuvre d'abord ", "error");
                    return;
                }
                break;
        }
        let popupUrl = kendo.format("{0}?targetArea={1}&filter={2}", "/", service, filter)
        // encode url : en cas ou on a des caractéres spécieaux
        let url = encodeURI(popupUrl);
        //this.loadNewEntity = true;
        //let myWinNewEntity = window.open(popupUrl, "myWinNewEntity");
        this.loadAreaPopup(url, "GDM Web")
    }
    , HandleOpenArea() {
        console.log("HandleOpenArea")
        //let url = decodeURI(window.location.href);
        //MCA : 14/02/2018 : on n'a pas besoin de decoder URI 
        let url = window.location.href;
        if (url.indexOf("?targetArea=") >= 0) {
            // cacher le header et le sidebar au debut du chargement du popup
            $("#header-inner").hide()
            $("#main-content").removeClass("margin-left-tabs-when-sidebar-collapsed")
            $("#main-content").css("margin-left", "0px");
            $("#content").css("margin-top", "0");
            $("#sidebar").hide();

            let service = getParameterByName("targetArea", url);
            let filter = getParameterByName("filter", url);
            switch (service) {
                case "oeuvre":
                    //MCA : 14/02/2018 : Marker qu'on vient depuis l'area 
                    //Affaire en ouvrant l'area oeuvre
                    viewModelContextSearch.ListOeuvre.set("NavigationIsNewTabFromAffaire", true);
                    // MCA  / SST 06/02/2018  : positionner la combo categorie  oeuvre
                    viewModelContextSearch.ListOeuvre.set("CritereFiltre", filter);
                    // Rafraichir la liste
                    viewModelContextSearch.ListOeuvre.refreshData();
                    // Simuler le click sur btn Ajouter
                    $("button[btn-action-id='Ajouter']").trigger("click");
                    break;

                case "compteur":
                    filter = filter.replace('null', '');
                    let args = filter.split("$");
                    viewModelContextSearch.ListCompteur.set("NavigationIsNewTab", true); // OeuvreId
                    viewModelContextSearch.ListCompteur.set("CritereItemCode", args[0]); // OeuvreId
                    //viewModelContextSearch.ListCompteur.set("CritereItemId", args[1]); // CompteurId
                    viewModelContextSearch.ListCompteur.set("CritereType", args[1]); // Type (exemple : passage)
                    viewModelContextSearch.ListCompteur.set("CritereFiltre", args[2]); // Ctégorie (exemple : passage)
                    viewModelContextSearch.ListCompteur.set("CritereSousType", args[3]); // Type (exemple : passage)
                    viewModelContextSearch.ListCompteur.set("CritereSelection", args[4])// titre de l'eouvre
                    viewModelContextSearch.ListCompteur.refreshData();
                    break;
                case "contractant":
                    $("button[btn-action-id='Ajouter']").trigger("click");
                    break;
            }
        }
    },
    // ################################# GED External ######################################################
    // SST  : load area into new window avec IFRAME
    loadAreaPopup(url, popupTitle) {
        // appel synchrone pas besoin d'attendre car redirection si pas loggué 
        checkIsUserConnected();

        let width = 1200;
        let height = 740;
        let divDialogSelector = "div#fraAreaPopupContainer";
        let service = getParameterByName("targetArea", url);
        let filter = getParameterByName("filter", url);
        let KendoWindowPopup = $(divDialogSelector).kendoWindow({
            content: url,
            draggable: false,
            modal: true,
            iframe: true,
            resizable: false,
            close: function () { onCloseAreaPopup(service, filter) },
            visible: false /*don't show it yet*/
        });
        $(divDialogSelector).data("kendoWindow").title(popupTitle)
            .setOptions({
                width: width,
                height: height
            });


        // Ouvrir la fenêtre
        KendoWindowPopup.data("kendoWindow").center().open();

        // dimensionne la frame comme la fenêtre
        $("div#fraAreaPopupContainer iframe").width(width);
        $("div#fraAreaPopupContainer iframe").height(height);

        // Montrer la zone pour sélectionner
        $(divDialogSelector).removeClass("hidden");
    },

    closeAreaPopup() {
        let divDialog = "fraAreaPopupContainer";
        // Fermer la boîte de dialogue
        $("div#" + divDialog).data("kendoWindow").close();
    }
}
// Popup de scan de la GED : vrai quand la page de scan (MScan.js) a signalé un upload réussi (message SCAN_UPLOADED).
// Fermer la popup sans avoir scanné ne doit pas passer le document à « Numérisé = O ».
var gedScanUploade = false;

function onCloseGEDPopup(urlData) {
    $("div#divKendoWindow").fadeIn();
    switch (urlData.UseCase) {
        case "SCAN_DOCUMENT":
            if (gedScanUploade) {
                GetNBCGedResult(urlData);
            }
            gedScanUploade = false;
            break;
        case "UPLOAD_DOCUMENT":
            GetNBCGedResult(urlData)
            break;
    }


}

// Fermeture automatique de la fenêtre « Gestion des Archives » après un scan uploadé :
// la page de scan de la GED (MScan.js, autre site) envoie un message ; sa fermeture déclenche
// onCloseGEDPopup -> GetNBCGedResult, qui met à jour « Numérisé ».
function estMessageDeLaGed(origin) {
    try {
        return typeof urlGedPrefix === "string" && urlGedPrefix.length > 0 &&
            new URL(urlGedPrefix, window.location.href).origin === origin;
    } catch (e) {
        return false;
    }
}

window.addEventListener("message", function (event) {
    let data = event.data;
    if (!data || data.source !== "NBC_GED" || data.type !== "SCAN_UPLOADED") return;
    if (!estMessageDeLaGed(event.origin)) return;
    gedScanUploade = true;
    let gedPopup = $("div#fraGDAContainer").data("kendoWindow");
    if (gedPopup) {
        gedPopup.close();
    }
});

function onOpenGEDPopup(urlPopup,  width, height, dataToPost, divDialogSelector) {
    gedScanUploade = false;

    // dimensionne la frame comme la fenêtre
    $("iframe#fraGDA").width(width);
    $("iframe#fraGDA").height(height);
    // Récupérer les params du viewModel
    //Alleéger le viewmodel à envoyer au serveur (exemple delete dataItem.sourceDocument)
    let ctx = cloneObject(dataToPost);
    delete ctx.sourceDocument;
    delete ctx.sourceDossier;
    let gdaParams = JSON.stringify(ctx)

    // Alimenter la zone cachée
    $("input#dataGDA").val(gdaParams);


    $("form#frmGDAPost")[0].target = "fraGDA";
    $("form#frmGDAPost")[0].method = "POST";
    $("form#frmGDAPost")[0].action = urlPopup;
    $("form#frmGDAPost")[0].submit();

    // Montrer la zone pour sélectionner
    $(divDialogSelector).removeClass("hidden");
}


function onCloseAreaPopup(service, filter) {
    switch (service) {
        case "compteur":
            // Refresh des compteurs de l'oeuvre
            RefreshGrid("GridCompteurOeuvre");
            break;
    }


}
function loadMvvmModule(viewName) {
    $.get({
        url: urlMvvmViewsAreaBaseUrl + "/" + viewName + ".html",
        success(data) {
            $("#content-inner").html(data);
            switch (viewName) {
                case "viewModelRecapRevenuList":
                    viewModelContext.bindViewModel_ModeleRecapRevenuList();
                    break;
                case "viewModelCFCriteria":
                    viewModelContext.bindViewModel_CFCriteria();
                    break;
                case "viewModelCompteUtilisable":
                    viewModelContext.bindViewModel_CompteUtilisable();
                    break;
                case "MAJIDPlurimedia":
                    viewModelContext.bindViewModel_CompteUtilisable();
                    break;
            }
        }
    });
}

function fnLoadMvvmScafold(title, model) {
    $.get({
        url: urlMvvmViewsAreaBaseUrl + "/itemList.html",
        success(data) {
            $("#content-inner").html(data);
            //Get json config 
            $.getJSON(urlMvvmScafoldConfig, function (data) {
                let dataItemConfig = data.entities.find(x => x.entityName == model);
                if (dataItemConfig == null)
                    return;
                //console.log(dataItemConfig);               
                viewModelContext.bindViewModel_MvvmScafold();
                BuildViewMvvM(dataItemConfig);
                viewModelMvvmScafold.set("dataConfig", dataItemConfig);
                viewModelMvvmScafold.dataBind();
            });
        }
    });

}
function onCloseUrlPopup(urlData) {
    switch (urlData.listMode) {
        case "ListFactureTalentEcheance":
            fnFermerFactureTalent(urlData.listMode);
            break;
        case "ListFactureCommissionEcheance":
            fnFermerFactureCommission(urlData.listMode);
            break;
        case "ListModeAffectationMultiple":
            fnFermerAffectation(urlData.listMode);
            break;
    }
}
