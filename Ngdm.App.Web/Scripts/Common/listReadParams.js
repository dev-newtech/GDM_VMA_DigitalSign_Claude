// Toutes les grid ouverte depuis un bouton "..." dataItemSelector
// Utilisent toutes la même fonction param du read Ajax 
// Kendo Grid à savoir JsParamsListRead_Selector (Ceci est défini dans C#
// Ngdm.App.Core\Navigation\NavigationContext.cs -- propriété JsParamsFunction
// La config de l'objet DataItemCurrentSelector a été construite en amont 
// dans l'évènement ListDataItem_Picker d'ouverture de le popup (navigation.js)

function JsParamsListRead_Selector() {

    let critereItem = {
        ListMode: DataItemCurrentSelector.ServiceName
    };
    let mvvmSearchPopup = viewModelContextSearch[DataItemCurrentSelector.ServiceName];
    // Certaines popup de sélection reprennent des critères de filtre de l'écran en dessous (écran appelant)
    // Commencer donc par appeler cette fonction
    if (mvvmSearchPopup) {
        SetPopupCritereFiltre(mvvmSearchPopup);
        // Certaines popup de sélection filtrent par ItemID, exemple selector des affaires sur 
        // un planning talent, on doit afficher que les affaires du talent en cous
        SetPopupItemId(mvvmSearchPopup);
        // Si la liste popup à ouvrir possède un bandeau de recherche

        critereItem.CritereFiltre = mvvmSearchPopup.CritereFiltre;
        critereItem.CritereSelection = mvvmSearchPopup.CritereSelection;
        critereItem.CritereDateStart = mvvmSearchPopup.CritereDateStart;
        critereItem.CritereDateEnd = mvvmSearchPopup.CritereDateEnd;
        critereItem.CritereItemId = mvvmSearchPopup.CritereItemId;
        critereItem.CritereType = mvvmSearchPopup.CritereType;
        critereItem.CritereSousType = mvvmSearchPopup.CritereSousType;
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// *****************    Positionne le critere filtre de la popup selector ouverte ***************
//***********************************************************************************************
function SetPopupCritereFiltre(mvvmSearchPopup) {
    // Traitement à faire uniquement si le critère filtre de la popup est vide
    if (mvvmSearchPopup.CritereFiltre) {
        return;
    }
    switch (DataItemCurrentSelector.ServiceName) {
        case "Selector_OeuvreTalentDistinction":
            mvvmSearchPopup.set("CritereFiltre", DataGridPopupEditingItems.GridDistinction.CategorieOeuvre);
            break;
        case "Selector_OeuvreAffaire":
            mvvmSearchPopup.set("CritereFiltre", viewModelAffaire.CATE_OEUV_CODE);
            break;
        case "Selector_OeuvreRegroupement":
            mvvmSearchPopup.set("CritereFiltre", viewModelContextSearch.ListOeuvre.CritereFiltre);
            break;
            //MCA 26/04/2018
            // ajouter le filtre de categori d oeuvre
            // dans le cas du talent -> cv -> selector oeuvre
        case "Selector_OeuvreTalentCV":
            mvvmSearchPopup.set("CritereFiltre", DataGridPopupEditingItems.GridTalentCV.CATE_OEUV_CODE);
            break;
        case "Selector_ListContractantDoublons":
            mvvmSearchPopup.set("CritereItemId", viewModelContractant.CONT_ID);
            mvvmSearchPopup.set("CritereFiltre", viewModelContractant.CONT_NOM);
            mvvmSearchPopup.set("CritereEtat", viewModelContractant.CONT_SIRE);
            break;
        case "Selector_ListOeuvreDoublons":
            mvvmSearchPopup.set("CritereSousType", viewModelOeuvre.OEUV_TITR);
            //mvvmSearchPopup.set("CritereFiltre", viewModelOeuvre.CATE_OEUV_CODE);
            mvvmSearchPopup.set("CritereFacturation", viewModelOeuvre.OEUV_AUTE);
            mvvmSearchPopup.set("CritereEtat", viewModelOeuvre.OEUV_REAL);
            mvvmSearchPopup.set("CritereType", viewModelOeuvre.OEUV_TYPE);
            mvvmSearchPopup.set("CritereSelection", viewModelOeuvre.OEUV_PROD_INIT);
            mvvmSearchPopup.set("CritereItemId", viewModelOeuvre.OEUV_ID);
            break;
    }
}
//***********************************************************************************************
// *****************    Positionne le ItemId de la popup selector ouverte ***********************
//***********************************************************************************************
function SetPopupItemId(mvvmSearchPopup) {
    switch (DataItemCurrentSelector.ServiceName) {
        case "Selector_AffairePlanning":
        case "Selector_AffaireTalentCV":
            mvvmSearchPopup.set("CritereItemId", currentDataField("GridTalent", "TALE_ID"));
            break;
    }
}


//***********************************************************************************************
// ************************    Liste des distinctions d'un talent  ******************************
//***********************************************************************************************
function JsParamsListRead_Distinction_ListDistinctionTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Distinction\Controllers\DistinctionController.cs
    // public ActionResult Distinction_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListDistinctionTalent",
        // SST 10/08/2017 Attention : La ligne de code en bas est CORRECTE
        // c'est normal de na pas avoir utilisé viewModelTalent.TALE_ID
        // car le vm est fabriqué uniquement à l'ouverture du détail
        CritereItemId: currentDataField("GridTalent", "TALE_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des distinctions d'une oeuvre  ******************************
//***********************************************************************************************
function JsParamsListRead_Distinction_ListDistinctionOeuvre() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Distinction\Controllers\DistinctionController.cs
    // public ActionResult Distinction_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListDistinctionOeuvre",
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des oeuvres  ***********************************************
//***********************************************************************************************
function JsParamsListRead_Oeuvre_ListOeuvre() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Oeuvre\Controllers\OeuvreController.cs
    // public ActionResult Oeuvre_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListOeuvre",
        CritereFiltre: viewModelContextSearch.ListOeuvre.CritereFiltre,
        CritereDateStart: getJsonDate(viewModelContextSearch.ListOeuvre.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListOeuvre.CritereDateEnd)
    }
    // Ouverture depuis la recherche globale du bandeau : critères de l'écran ignorés (catégorie, dates)
    if (typeof fnRechercheGlobaleCritere === "function") {
        critereItem = fnRechercheGlobaleCritere("ListOeuvre", critereItem);
    }

    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ************************    Liste des oeuvres Archive Financement  ***************************
//***********************************************************************************************

function JsParamsListRead_Oeuvre_ListOeuvreDocArchiveFinancement() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Oeuvre\Controllers\OeuvreArchiveController.cs
    // public ActionResult OeuvreArchive_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idOeuvre)
    let param = { critere: { CritereItemId: currentDataField("GridOeuvre", "OEUV_ID") } };
    return param;
}

//***********************************************************************************************
// ************************    Liste des oeuvres d'un talent  ***********************************
//***********************************************************************************************
function JsParamsListRead_Oeuvre_ListOeuvreTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Oeuvre\Controllers\OeuvreController.cs
    // public ActionResult Oeuvre_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListOeuvreTalent",
        CritereFiltre: viewModelContextSearch.ListOeuvreTalent.CritereFiltre,
        CritereDateStart: getJsonDate(viewModelContextSearch.ListOeuvreTalent.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListOeuvreTalent.CritereDateEnd),
        CritereItemId: currentDataField("GridTalent", "TALE_ID")
    }

    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des oeuvres d'un contractant  ******************************
//***********************************************************************************************
function JsParamsListRead_Oeuvre_ListOeuvreContractant() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Oeuvre\Controllers\OeuvreController.cs
    // public ActionResult Oeuvre_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListOeuvreContractant",
        CritereFiltre: viewModelContextSearch.ListOeuvreContractant.CritereFiltre,
        CritereDateStart: getJsonDate(viewModelContextSearch.ListOeuvreContractant.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListOeuvreContractant.CritereDateEnd),
        CritereItemId: currentDataField("GridContractant", "CONT_ID")
    }

    let param = {
        critere: critereItem
    }
    return param;

}
//***********************************************************************************************
// ************************    Liste des talents  ***********************************************
//***********************************************************************************************
function JsParamsListRead_Talent_ListTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Talent\Controllers\TalentController.cs
    // public ActionResult Talent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListTalent",
        CritereFiltre: viewModelContextSearch.ListTalent.CritereFiltre,
        CritereSelection: viewModelContextSearch.ListTalent.CritereSelection,
        CritereItemCode: viewModelContextSearch.ListTalent.CritereItemCode
    }
    // Ouverture depuis la recherche globale du bandeau : critères de l'écran ignorés (tous statuts)
    if (typeof fnRechercheGlobaleCritere === "function") {
        critereItem = fnRechercheGlobaleCritere("ListTalent", critereItem);
    }

    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des talents d'une oeuvre  **********************************
//***********************************************************************************************
function JsParamsListRead_Talent_ListTalentOeuvre() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Talent\Controllers\TalentController.cs
    // public ActionResult Talent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    //   let param = JsParamsListRead_Talent_ListTalent();
    let critereItem = {
        ListMode: "ListTalentOeuvre",
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID")
    }

    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des affaires  **********************************************
//***********************************************************************************************
function JsParamsListRead_Affaire_ListAffaire() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Affaire\Controllers\AffaireController.cs
    // public ActionResult Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListAffaire",
        CritereFiltre: viewModelContextSearch.ListAffaire.CritereFiltre,
        CritereDateStart: getJsonDate(viewModelContextSearch.ListAffaire.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListAffaire.CritereDateEnd),
    }
    if (viewModelRechercheAffaire) {
        //num fact commission
        critereItem.CritereFacturation = viewModelRechercheAffaire.numeroFactureComm;
        //num fact remunération
        critereItem.CritereSelection = viewModelRechercheAffaire.numeroFactureTalent;
    }
    // Ouverture depuis la recherche globale du bandeau : critères de l'écran ignorés (état, dates, n° de facture)
    if (typeof fnRechercheGlobaleCritere === "function") {
        critereItem = fnRechercheGlobaleCritere("ListAffaire", critereItem);
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ************************    Liste des talents d'une affaire **********************************************
//***********************************************************************************************
function JsParamsListRead_Talent_ListTalentAffaire() {
    let critereItem = {
        ListMode: "ListTalentAffaire",
        CritereItemId: currentDataField("GridAffaire", "TALE_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}


//***********************************************************************************************
// ************************    Liste des affaires d'un talent  **********************************
//***********************************************************************************************
function JsParamsListRead_Affaire_ListAffaireTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Affaire\Controllers\AffaireController.cs
    // public ActionResult Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListAffaireTalent",
        CritereItemId: currentDataField("GridTalent", "TALE_ID"),
        CritereFiltre: viewModelContextSearch.ListAffaireTalent.CritereFiltre,
        CritereDateStart: getJsonDate(viewModelContextSearch.ListAffaireTalent.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListAffaireTalent.CritereDateEnd),
    }
    let param = {
        critere: critereItem
    }
    return param;

}
//***********************************************************************************************
// ************************    Liste des affaires Mg d'une oeuvre  ******************************
//***********************************************************************************************
function JsParamsListRead_Affaire_ListAffaireMgOeuvre() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Affaire\Controllers\AffaireController.cs
    // public ActionResult Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListAffaireMgOeuvre",
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID"),
        CritereFiltre: viewModelContextSearch.ListAffaireMgOeuvre.CritereFiltre,
        CritereDateStart: getJsonDate(viewModelContextSearch.ListAffaireMgOeuvre.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListAffaireMgOeuvre.CritereDateEnd),
    }
    let param = {
        critere: critereItem
    }
    return param;

}
//***********************************************************************************************
// ************************    Liste des affaires % d'une oeuvre  *******************************
//***********************************************************************************************
function JsParamsListRead_Affaire_ListAffairePrcOeuvre() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Affaire\Controllers\AffaireController.cs
    // public ActionResult Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListAffairePrcOeuvre",
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID"),
        CritereFiltre: viewModelContextSearch.ListAffairePrcOeuvre.CritereFiltre,
        CritereDateStart: getJsonDate(viewModelContextSearch.ListAffairePrcOeuvre.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListAffairePrcOeuvre.CritereDateEnd),
    }
    let param = {
        critere: critereItem
    }
    return param;

}
//***********************************************************************************************
// ************************    Liste des affaires d'un contractant  *****************************
//***********************************************************************************************
function JsParamsListRead_Affaire_ListAffaireContractant() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Affaire\Controllers\AffaireController.cs
    // public ActionResult Affaire_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListAffaireContractant",
        CritereItemId: currentDataField("GridContractant", "CONT_ID"),
        CritereFiltre: viewModelContextSearch.ListAffaireContractant.CritereFiltre,
        CritereDateStart: getJsonDate(viewModelContextSearch.ListAffaireContractant.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListAffaireContractant.CritereDateEnd),
    }
    let param = {
        critere: critereItem
    }
    return param;



}
//***********************************************************************************************
//************************   Autres Objets - Liste des ayant droit  *****************************
//***********************************************************************************************
function JsParamsListRead_AutresObjets_ListAyantDroit() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\AutresObjets\Controllers\AyantDroitController.cs
    // public ActionResult AyantDroit_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let critereItem = {
        ListMode: "ListAyantDroit"
    }; // on ne passe rien de particulier dans ce mode (ListAyantDroit)
    let param = {
        critere: critereItem
    };
    return param;
}


//***********************************************************************************************
// ************************    Liste des plannings relatifs à un talent  ************************
//***********************************************************************************************
function JsParamsListRead_Planning_ListPlanningTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Planning\Controllers\PlanningController.cs
    // public ActionResult Planning_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListPlanningTalent",
        CritereDateStart: getJsonDate(viewModelContextSearch.ListPlanningTalent.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListPlanningTalent.CritereDateEnd),
        CritereItemId: currentDataField("GridTalent", "TALE_ID")
    };
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des plannings relatifs à une oeuvre  ***********************
//***********************************************************************************************
function JsParamsListRead_Planning_ListPlanningOeuvre() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Planning\Controllers\PlanningController.cs
    // public ActionResult Planning_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListPlanningOeuvre",
        CritereDateStart: getJsonDate(viewModelContextSearch.ListPlanningOeuvre.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListPlanningOeuvre.CritereDateEnd),
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID"),
    };
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des détails planning (cad engagements)   *******************
// ************************    d'un planning (talent, Oeuvre ou agent)        *******************
//***********************************************************************************************
function JsParamsListRead_Planning_ListEngagementPlanning() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Planning\Controllers\EngagementController.cs
    // public ActionResult EngagementDetail_Planning_Read([DataSourceRequest] DataSourceRequest request, decimal? idPlanning)

    let id = currentDataField("GridPlanning", "PLAN_ID");
    if (id == null)
        id = 0;
    return { idPlanning: id }
}
//***********************************************************************************************
// ************************    Liste des détails planning d'une affaire
//***********************************************************************************************
function JsParamsListRead_Planning_ListEngagementAffaire() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Planning\Controllers\EngagementController.cs
    // public ActionResult EngagementDetail_Planning_Read([DataSourceRequest] DataSourceRequest request, decimal? idPlanning)

    let id = $("#AFFA_PLAN_ID").val();
    // Ce champ extend a été préparé au niveau de la propriété Extend AFFA_PLAN_ID dans 
    // et alimenté dans "public VMAffaire GetAffaire(decimal id)" de ServiceAffaire.cs
    if (id == null)
        id = 0;
    return { idPlanning: id }
}
//***********************************************************************************************
// ************************    Liste des réfénernces CV du talent  ******************************
//***********************************************************************************************
function JsParamsListRead_Talent_ListReferenceCV() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Talent\Controllers\TalentCVController.cs
    // public ActionResult TalentCV_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idTalent)

    let critereItem = {
        ListMode: "ListReferenceCV",
        CritereItemId: currentDataField("GridTalent", "TALE_ID")
    };
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ************************    Liste des échéances encaissées   *********************************
//***********************************************************************************************
function JsParamsListRead_Echeance_ListEcheanceEncaisses() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Echeance\Controllers\EcheanceController.cs
    // public ActionResult Echeance_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEcheanceEncaisses",
        CritereTrimestre: viewModelContextSearch.ListEcheanceEncaisses.CritereTrimestre,
        CritereMois: viewModelContextSearch.ListEcheanceEncaisses.CritereMois,
        CritereSelection: viewModelContextSearch.ListEcheanceEncaisses.CritereSelection,
        CritereAnnee: viewModelContextSearch.ListEcheanceEncaisses.CritereAnnee,
        CritereFacturation: viewModelContextSearch.ListEcheanceEncaisses.CritereFacturation
    }

    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des échéances relatives à un contractant  ******************
//***********************************************************************************************
function JsParamsListRead_Echeance_ListEcheanceContractant() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Echeance\Controllers\EcheanceController.cs
    // public ActionResult Echeance_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEcheanceContractant",
        CritereItemId: currentDataField("GridContractant", "CONT_ID"),
        CritereAnnee: viewModelContextSearch.ListEcheanceContractant.CritereAnnee
    };
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des échéances nons soldées  ********************************
//***********************************************************************************************
function JsParamsListRead_Echeance_ListEcheanceNonSoldees() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Echeance\Controllers\EcheanceController.cs
    // public ActionResult Echeance_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEcheanceNonSoldees",
        CritereFiltre: viewModelContextSearch.ListEcheanceNonSoldees.CritereFiltre,
        CritereSelection: viewModelContextSearch.ListEcheanceNonSoldees.CritereSelection
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des échéances relatives à un talent  ***********************
//***********************************************************************************************
function JsParamsListRead_Echeance_ListEcheanceTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Echeance\Controllers\EcheanceController.cs
    // public ActionResult Echeance_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEcheanceTalent",
        CritereItemId: currentDataField("GridTalent", "TALE_ID"),
        CritereEtat: viewModelContextSearch.ListEcheanceTalent.CritereEtat,
        CritereSelection: viewModelContextSearch.ListEcheanceTalent.CritereSelection,
        CritereAnnee: viewModelContextSearch.ListEcheanceTalent.CritereAnnee
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des échéances relatives à une afaire  **********************
//***********************************************************************************************
function JsParamsListRead_Echeance_ListEcheanceAffaire() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Echeance\Controllers\EcheanceController.cs
    // public ActionResult Echeance_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEcheanceAffaire",
        CritereItemId: currentDataField("GridAffaire", "AFFA_ID"),
        CritereEtat: viewModelContextSearch.ListEcheanceAffaire.CritereEtat,
        CritereSelection: viewModelContextSearch.ListEcheanceAffaire.CritereSelection,
    }

    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des échéances relatives à une oeuvre  **********************
//***********************************************************************************************
function JsParamsListRead_Echeance_ListEcheanceOeuvre() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Echeance\Controllers\EcheanceController.cs
    // public ActionResult Echeance_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEcheanceOeuvre",
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID"),
        CritereEtat: viewModelContextSearch.ListEcheanceOeuvre.CritereEtat,
        CritereSelection: viewModelContextSearch.ListEcheanceOeuvre.CritereSelection,
        CritereAnnee: viewModelContextSearch.ListEcheanceOeuvre.CritereAnnee
    }

    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ************************    Liste des encaissements commission d'un talent  ******************
//***********************************************************************************************
function JsParamsListRead_Encaissement_ListEncaCommTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Encaissement\Controllers\EncaCommController.cs
    // public ActionResult EncaComm_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEncaCommTalent",
        CritereItemId: currentDataField("GridTalent", "TALE_ID"),
        CritereMoisDebut: viewModelContextSearch.ListEncaCommTalent.CritereMoisDebut,
        CritereMoisFin: viewModelContextSearch.ListEncaCommTalent.CritereMoisFin,
        CritereAnnee: viewModelContextSearch.ListEncaCommTalent.CritereAnnee
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des encaissements talent d'un talent  **********************
//***********************************************************************************************
function JsParamsListRead_Encaissement_ListEncaTalTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Encaissement\Controllers\EncaTalentController.cs
    // public ActionResult EncaTalent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEncaTalTalent",
        CritereItemId: currentDataField("GridTalent", "TALE_ID"),
        CritereMoisDebut: viewModelContextSearch.ListEncaTalTalent.CritereMoisDebut,
        CritereMoisFin: viewModelContextSearch.ListEncaTalTalent.CritereMoisFin,
        CritereAnnee: viewModelContextSearch.ListEncaTalTalent.CritereAnnee
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des contractants   *****************************************
//***********************************************************************************************
function JsParamsListRead_Contractant_ListContractant() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Contractant\Controllers\ContractantController.cs
    // public ActionResult Contractant_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListContractant",
        CritereSelection: viewModelContextSearch.ListContractant.CritereSelection
    }
    // Ouverture depuis un lien « Corriger » (contrôles avant facturation) : critère de l'écran ignoré
    if (typeof fnRechercheGlobaleCritere === "function") {
        critereItem = fnRechercheGlobaleCritere("ListContractant", critereItem);
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ************************    Liste des contractants d'une affaire  ***************************
//***********************************************************************************************
function JsParamsListRead_Contractant_ListContractantAffaire() {
    let critereItem = {
        ListMode: "ListContractantAffaire",
        CritereSelection: viewModelContextSearch.ListContractantAffaire.CritereSelection,
        CritereItemId: currentDataField("GridAffaire", "AFFA_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ************************    Liste des encaissements commission relatives à un contractant ****
//***********************************************************************************************
function JsParamsListRead_Encaissement_ListEncaCommContractant() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Encaissement\Controllers\EncaCommController.cs
    // public ActionResult EncaComm_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEncaCommContractant",
        CritereItemId: currentDataField("GridContractant", "CONT_ID"),
        CritereMoisDebut: viewModelContextSearch.ListEncaCommContractant.CritereMoisDebut,
        CritereMoisFin: viewModelContextSearch.ListEncaCommContractant.CritereMoisFin,
        CritereAnnee: viewModelContextSearch.ListEncaCommContractant.CritereAnnee
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// **************   Liste des encaissements talent relatives à un contractant *******************
//***********************************************************************************************
function JsParamsListRead_Encaissement_ListEncaTalContractant() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Encaissement\Controllers\EncaTalentController.cs
    // public ActionResult EncaTalent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEncaTalContractant",
        CritereItemId: currentDataField("GridContractant", "CONT_ID"),
        CritereMoisDebut: viewModelContextSearch.ListEncaTalContractant.CritereMoisDebut,
        CritereMoisFin: viewModelContextSearch.ListEncaTalContractant.CritereMoisFin,
        CritereAnnee: viewModelContextSearch.ListEncaTalContractant.CritereAnnee
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// *****************    Liste des encaissements commission relatives à une affaire **************
//***********************************************************************************************
function JsParamsListRead_Encaissement_ListEncaCommAffaire() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Encaissement\Controllers\EncaCommController.cs
    // public ActionResult EncaComm_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEncaCommAffaire",
        CritereItemId: currentDataField("GridAffaire", "AFFA_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ************************    Liste des encaissements commission relatives à une oeuvre ****
//***********************************************************************************************
function JsParamsListRead_Encaissement_ListEncaCommOeuvre() {
    let critereItem = {
        ListMode: "ListEncaCommOeuvre",
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID"),
        CritereMoisDebut: viewModelContextSearch.ListEncaCommOeuvre.CritereMoisDebut,
        CritereMoisFin: viewModelContextSearch.ListEncaCommOeuvre.CritereMoisFin,
        CritereAnnee: viewModelContextSearch.ListEncaCommOeuvre.CritereAnnee
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// **************   Liste des encaissements talent relatives à une oeuvre *******************
//***********************************************************************************************
function JsParamsListRead_Encaissement_ListEncaTalOeuvre() {
    let critereItem = {
        ListMode: "ListEncaTalOeuvre",
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID"),
        CritereMoisDebut: viewModelContextSearch.ListEncaTalOeuvre.CritereMoisDebut,
        CritereMoisFin: viewModelContextSearch.ListEncaTalOeuvre.CritereMoisFin,
        CritereAnnee: viewModelContextSearch.ListEncaTalOeuvre.CritereAnnee
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// *****************  Liste des encaissements talent relatives à une échéance  *******************
//***********************************************************************************************

function JsParamsListRead_Encaissement_ListEncaTalEcheance() {
    let param = {
        ListMode: "ListEncaTalEcheance",
        CritereItemId: viewModelEcheance.ECHE_ID
    }
    return param;
}

//***********************************************************************************************
// *****************  Liste des encaissements commission relatives à une échéance  *******************
//***********************************************************************************************

function JsParamsListRead_Encaissement_ListEncaCommEcheance() {
    let param = {
        ListMode: "ListEncaCommEcheance",
        CritereItemId: viewModelEcheance.ECHE_ID
    }
    return param;
}


//***********************************************************************************************
// *****************  Liste des encaissements talent relatives à une affaire  *******************
//***********************************************************************************************
function JsParamsListRead_Encaissement_ListEncaTalAffaire() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Encaissement\Controllers\EncaTalentController.cs
    // public ActionResult EncaTalent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListEncaTalAffaire",
        CritereItemId: currentDataField("GridAffaire", "AFFA_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ***********************************  Liste des agents  ***************************************
//***********************************************************************************************
function JsParamsListRead_Agent_ListAgent() {
    let critereItem = {
        ListMode: "ListAgent"
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ***********************************  Liste des résumés d'un agent  ***************************************
//
function JsParamsListRead_Agent_ListAgentResume() {
    let critereItem = {
        ListMode: "ListAgentResume",
        CritereItemCode: viewModelAgent.AGEN_CODE
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ***********************************  Liste des agents d'un contractant  **********************
//***********************************************************************************************
function JsParamsListRead_Agent_ListAgentContractant() {
    let critereItem = {
        ListMode: "ListAgentContractant",
        CritereItemId: currentDataField("GridContractant", "CONT_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ***********************************  Liste des agents d'une affaire  *************************
//***********************************************************************************************
function JsParamsListRead_Agent_ListAgentAffaire() {
    let critereItem = {
        ListMode: "ListAgentAffaire",
        CritereItemId: currentDataField("GridAffaire", "AFFA_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// *****************  Liste des compteurs relatives à une oeuvre *******************
//***********************************************************************************************
//  $"JsParamsListRead_{_mvcArea}_{_listMode.ToString()}";
function JsParamsListRead_Compteur_ListCompteurOeuvre() {

    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Compteur\Controllers\CompteurOeuvreController.cs
    // public ActionResult CompteurOeuvre_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListCompteurOeuvre",
        CritereItemId: currentDataField("GridOeuvre", "OEUV_ID"),
        CritereEtat: "",
        CritereFiltre: "",
        CritereType: viewModelContextSearch.ListCompteurOeuvre.CritereType,
        CritereSousType: viewModelContextSearch.ListCompteurOeuvre.CritereSousType
    }
    let param = {
        critere: critereItem
    }
    return param;
}


//***********************************************************************************************
// *****************  Liste des compteurs *******************
//***********************************************************************************************
//  $"JsParamsListRead_{_mvcArea}_{_listMode.ToString()}";
function JsParamsListRead_Compteur_ListCompteur() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Compteur\Controllers\CompteurController.cs
    // public ActionResult Compteur_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListCompteur",
        CritereItemId: (viewModelContextSearch.ListCompteur.CritereItemId == null) ? "" : viewModelContextSearch.ListCompteur.CritereItemId,//"",
        CritereEtat: viewModelContextSearch.ListCompteur.CritereEtat,
        CritereFiltre: viewModelContextSearch.ListCompteur.CritereFiltre,
        CritereType: viewModelContextSearch.ListCompteur.CritereType,
        CritereSousType: viewModelContextSearch.ListCompteur.CritereSousType
    }

    if (viewModelContextSearch.ListCompteur.NavigationIsNewTab) {
        critereItem.CritereItemCode = viewModelContextSearch.ListCompteur.CritereItemCode;
    }

    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamsListRead_Compteur_ListClauseCompteurWithSelection() {
    let critereItem = {
        ListMode: "ListClauseCompteurWithSelection",
        CritereItemId: viewModelClause.OEUV_ID,
        CritereFiltre: viewModelClause.CATE_OEUV_CODE,
        CritereType: viewModelClause.TYCT_CODE,
        CritereSousType: viewModelClause.STCO_CODE
    }
    let param = {
        critere: critereItem
    }
    return param;
}


//function JsParamsListRead_Compteur_ListComptageWithSelection() {
//    let critereItem = {
//        ListMode: "ListComptageWithSelection",
//        CritereItemId: viewModelDecompte.CPTR_ID,
//    }
//    let param = {
//        critere: critereItem
//    }
//    return param;
//}
//***********************************************************************************************
// *****************  Liste des compteurs détails *******************
//***********************************************************************************************
//  $"JsParamsListRead_{_mvcArea}_{_listMode.ToString()}";
function JsParamsListRead_Compteur_ListCompteurDetail() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Compteur\Controllers\CompteurDetailController.cs
    // public ActionResult CompteurDetail_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

    let critereItem = {
        ListMode: "ListCompteurDetail",
        CritereItemId: "",
        CritereEtat: viewModelContextSearch.ListCompteurDetail.CritereEtat,
        CritereFiltre: viewModelContextSearch.ListCompteurDetail.CritereFiltre,
        CritereType: viewModelContextSearch.ListCompteurDetail.CritereType,
        CritereSousType: viewModelContextSearch.ListCompteurDetail.CritereSousType
    }
    if (viewModelContextSearch.ListCompteur.NavigationIsNewTab) {
        critereItem.CritereItemId = viewModelContextSearch.ListCompteur.CritereItemId;
        critereItem.CritereItemCode = viewModelContextSearch.ListCompteur.CritereItemCode;
    }

    let param = {
        critere: critereItem
    }
    return param;
}



//***********************************************************************************************
// *****************  Liste des comptages d'un compteur  *******************
//***********************************************************************************************
//  $"JsParamsListRead_{_mvcArea}_{_listMode.ToString()}";
function JsParamsListRead_Compteur_ListComptage() {
    let critereItem = { ListMode: "ListComptage" };
    let currentCompteur = GetCurrentCompteur(); // Codée dans Compteur.js
    if (currentCompteur != null) {
        critereItem.CritereItemId = currentCompteur.CPTR_ID;
        critereItem.CritereType = currentCompteur.TYCT_CODE;
        critereItem.CritereSousType = currentCompteur.STCO_CODE;
    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// *****************  Liste des Mouvement de fond   *******************
//***********************************************************************************************
//  $"JsParamsListRead_{_mvcArea}_{_listMode.ToString()}";
function JsParamsListRead_Compta_ListModeMvtFond() {
    let critereItem =
    {
        ListMode: "ListModeMvtFond",
        CritereType: viewModelContextSearch.ListModeMvtFond.CritereType,
        CritereFiltre: viewModelContextSearch.ListModeMvtFond.CritereFiltre
    }
    //e.dataItem.ItemCode
    //if (viewModelContextSearch.ListModeMvtFond.CritereFiltre != 'Période') {

    //    critereItem.CritereFiltre = viewModelContextSearch.ListModeMvtFond.CritereFiltre
    //}

    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des talents d'un Agent  *****************************
//***********************************************************************************************
function JsParamsListRead_Talent_ListAgentTalent() {
    // Il faut retourner ici un objet Json aquivalent exactement 
    // aux paramètres de l'action Read Kendo AJAX côté controleur MVC
    // \Areas\Agent\Controllers\AgentController.cs
    // public ActionResult Agent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
    let param = JsParamsListRead_Talent_ListTalentAgent();
    param.critere.ListMode = "ListTalentAgent";
    param.critere.CritereItemId = currentDataField("GridAgent", "AGEN_CODE");
    return param;
}
//*********MCA 14/09/2017 ***** list des talent d'un agent ***********/
function JsParamsListRead_Talent_ListTalentAgent() {
    let critereItem = {
        ListMode: "ListTalentAgent",
        CritereItemCode: viewModelAgent.AGEN_CODE
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//*********MCA 14/09/2017 ***** list des affaire d'un agent ***********/
function JsParamsListRead_Affaire_ListAffaireAgent() {
    let critereItem = {
        ListMode: "ListAffaireAgent",
        CritereFiltre: viewModelContextSearch.ListAffaireAgent.CritereFiltre,
        CritereItemCode: viewModelAgent.AGEN_CODE,
        CritereItemId: viewModelAgent.AGEN_ID
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//*********MCA 14/09/2017 ***** list des oeuvres d'un agent ***********/
function JsParamsListRead_Oeuvre_ListOeuvreAgent() {
    let critereItem = {
        ListMode: "ListOeuvreAgent",
        CritereFiltre: viewModelContextSearch.ListOeuvreAgent.CritereFiltre,
        CritereItemCode: viewModelAgent.AGEN_CODE,
        CritereItemId: viewModelAgent.AGEN_ID
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//*********MCA 14/09/2017 ***** list des planing d'un agent ***********/
//function JsParamsListRead_Planning_ListPlanningAgent() {
//    let critereItem = {
//        ListMode: "ListPlanningAgent",
//        //CritereFiltre: viewModelContextSearch.ListOeuvreAgent.CritereFiltre,
//        CritereDateStart: getJsonDate(viewModelContextSearch.ListPlanningAgent.CritereDateStart),
//        CritereDateEnd: getJsonDate(viewModelContextSearch.ListPlanningAgent.CritereDateStart),
//        CritereItemCode: viewModelAgent.AGEN_CODE,
//        CritereItemId: viewModelAgent.AGEN_ID
//    }
//    let param = {
//        critere: critereItem
//    }
//    return param;
//}
//***********************************************************************************************
// ************************    Liste Ay-Droit d'un talente  ***************************************
//***********************************************************************************************
function JsParamsListRead_Talent_ListTalentAyDroit() {
    let param = {
        idTalent: currentDataField("GridTalent", "TALE_ID")
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des factures talent d'une échéance *****************************
//***********************************************************************************************
function JsParamsListRead_Compta_ListFactureTalentEcheance() {
    let param = {
        critere: {
            ListMode: "ListFactureTalentEcheance",
            CritereItemId: viewModelEcheance.ECHE_ID
        }
    };
    return param;
}


//***********************************************************************************************
// ************************    Liste des factures commission d'une échéance *****************************
//***********************************************************************************************
function JsParamsListRead_Compta_ListFactureCommissionEcheance() {
    let param = {
        critere: {
            ListMode: "ListFactureCommissionEcheance",
            CritereItemId: viewModelEcheance.ECHE_ID
        }
    };
    return param;
}
//***********************************************************************************************
// ************************    Liste des clauses d'un talent  *****************************
//***********************************************************************************************
function JsParamsListRead_Clause_ListClauseTalent() {
    let critereItem = {
        ListMode: "ListClauseTalent",
        CritereItemId: currentDataField("GridTalent", "TALE_ID"),
        CritereEtat: viewModelContextSearch.ListClauseTalent.CritereEtat,
        CritereType: viewModelContextSearch.ListClauseTalent.CritereType,
        CritereSousType: viewModelContextSearch.ListClauseTalent.CritereSousType,
        SocieteCode: viewModelContextSearch.ListClauseTalent.SocieteCode
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des clauses de l'affaire  ******************************
//***********************************************************************************************

function JsParamsListRead_Clause_ListClauseAffaire() {
    let critereItem = {
        ListMode: "ListClauseAffaire",
        CritereItemId: currentDataField("GridAffaire", "AFFA_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}

function JsParamsListRead_Clause_ListClauseAffaireNav() {
    let tabContent = getCurentTabDiv();
    // Si on est dans un ecran tab-ui (sideBar à gauche +  div #main-content à droite)
    // Exemple : Talent, Oeuvre, Affaire ....
    let ecranAppelant = tabContent.attr("id");
    let listMode = "";
    let itemId = 0;
    switch (ecranAppelant) {
        case "TabAffaireClauses":
            listMode = "ListClauseAffaire";
            itemId = currentDataField("GridAffaire", "AFFA_ID");
            break;
        case "TabTalentClauses":
            listMode = "ListClauseTalent";
            itemId = currentDataField("GridTalent", "TALE_ID");
            break;
        case "TabContractantClauses":
            listMode = "ListClauseContractant";
            itemId = currentDataField("GridContractant", "CONT_ID");
            break;
        case "TabClauseListe":
            listMode = "ListClause";
            itemId = currentDataField("GridClause", "CLAU_ID");
            break;
        case "TabCompteurClauses":
            listMode = "ListClauseCompteur";
            itemId = currentDataField("GridCompteur", "CPTR_ID");
            break;
    };
    let critereItem = {
        ListMode: listMode,
        CritereItemId: itemId
    }
    let param = {
        critere: critereItem
    }
    return param;
}


//***********************************************************************************************
// ************************    Liste des clauses d'un Compteur  *****************************
//***********************************************************************************************
function JsParamsListRead_Clause_ListClauseCompteur() {
    let critereItem = {
        ListMode: "ListClauseCompteur",
        CritereItemId: currentDataField("GridCompteur", "CPTR_ID"),
        CritereEtat: viewModelContextSearch.ListClauseCompteur.CritereEtat,
        CritereType: viewModelContextSearch.ListClauseCompteur.CritereType,
        CritereSousType: viewModelContextSearch.ListClauseCompteur.CritereSousType,
        SocieteCode: viewModelContextSearch.ListClauseCompteur.SocieteCode,

    }
    let param = {
        critere: critereItem
    }
    return param;
}

//***********************************************************************************************
// ************************    Liste des clauses d'un contractant  *****************************
//***********************************************************************************************
function JsParamsListRead_Clause_ListClauseContractant() {
    let critereItem = {
        ListMode: "ListClauseContractant",

        CritereItemId: currentDataField("GridContractant", "CONT_ID"),
        CritereEtat: viewModelContextSearch.ListClauseContractant.CritereEtat,
        CritereType: viewModelContextSearch.ListClauseContractant.CritereType,
        CritereSousType: viewModelContextSearch.ListClauseContractant.CritereSousType,
        SocieteCode: viewModelContextSearch.ListClauseContractant.SocieteCode,
    }
    let param = {
        critere: critereItem
    }
    return param;
}
//***********************************************************************************************
// ************************    Liste des clauses  *****************************
//***********************************************************************************************
function JsParamsListRead_Clause_ListClause() {
    let critereItem = {
        ListMode: "ListClause",
        CritereItemId: null,
        CritereEtat: viewModelContextSearch.ListClause.CritereEtat,
        CritereType: viewModelContextSearch.ListClause.CritereType,
        CritereSousType: viewModelContextSearch.ListClause.CritereSousType,
        SocieteCode: viewModelContextSearch.ListClause.SocieteCode,
    }
    // Ouverture depuis la cloche « Alertes Bonus entrées » : liste filtrée sur la clause de l'alerte
    if (typeof fnAlerteBonusCritereListeClause === "function") {
        critereItem = fnAlerteBonusCritereListeClause(critereItem);
    }
    let param = {
        critere: critereItem
    }
    return param;
}


//***********************************************************************************************
// ************************    Liste des décomptes d'une clause  *****************************
//***********************************************************************************************
function JsParamsListRead_Clause_ListDecompteClause() {

    let tabContent = getCurentTabDiv();
    // Si on est dans un ecran tab-ui (sideBar à gauche +  div #main-content à droite)
    // Exemple : Talent, Oeuvre, Affaire ....
    let ecranAppelant = tabContent.attr("id");
    let itemId = 0;
    switch (ecranAppelant) {
        case "TabAffaireClauses":
            itemId = currentDataField("GridClauseAffaire", "CLAU_ID");
            break;
        case "TabTalentClauses":
        case "TabContractantClauses":
        case "TabClauseListe":
        case "TabCompteurClauses":
            itemId = currentDataField("GridClause", "CLAU_ID");
            break;
    };
    let critereItem = {
        ListMode: "ListDecompteClause",
        CritereItemId: itemId
    }
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamsListRead_Compta_ListModeAffectationMultiple() {
    // 11/05/2018
    // 2.	Nouveau CHV après avoir fait visualiser 
    // sur un CHV existant, on affiche les affectations 
    // du MvtFond existant et pas une liste vide à saisir
    let itemId = 0;
    if (viewModelMvtFond.MVTF_NUME_OPER == 0) {
        itemId = 0;
    }
    else {
        itemId = viewModelMvtFond.MVTF_NUME_OPER;
    }
    let critereItem = {
        ListMode: "ListModeAffectationMultiple",
        CritereItemId: itemId, //(viewModelMvtFond.MVTF_NUME_OPER == 0) ? ((!viewModelAffectationMultiple) ? null : viewModelAffectationMultiple.MVTF_NUME_OPER) : viewModelMvtFond.MVTF_NUME_OPER,
        CritereItemCode: viewModelMvtFond.TYMO_CODE,
        CritereEtat: viewModelMvtFond.MVTF_NATU,
    }
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamsListRead_Mandat_ListMandat() {
    let critereItem = {
        ListMode: "ListMandat"
    }
    let param = {
        critere: critereItem
    }
    return param;
}

function JsParamsListRead_Talent_ListMandatsPourUnTalent() {
    let critereItem = {
        ListMode: "ListMandatsPourUnTalent",
        CritereItemId: currentDataField("GridTalent", "TALE_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamsListRead_GestionArchives_ListGDABoite() {
    let critereItem = {
        ListMode: "ListGDABoite",
    }
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamsListRead_GestionArchives_ListGDABoiteMandat() {
    let critereItem = {
        ListMode: "ListGDABoiteMandat",
        callingPage: viewModelContext.ecranAppelant()
    }

    let param = {
        critere: critereItem
    }
    return param;
}

function JsParamsListRead_GestionArchives_ListGDATalent() {
    let critereItem = {
        ListMode: "ListGDATalent"
    }
    let param = {
        critere: critereItem
    }
    return param;
}

function JsParamsListRead_GestionArchives_ListDossierAffaire() {
    let critereItem = {
        ListMode: "ListDossierAffaire",
        CritereItemId: currentDataField("GridGDATalent", "TALE_ARCH_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamsListRead_GestionArchives_ListDocumentMandat() {
    let critereItem = {
        ListMode: "ListDocumentMandat",
        CritereItemId: viewModelTalentArchive.TALE_ARCH_ID
    }
    let param = {
        critere: critereItem
    }
    return param;
}

function JsParamsListRead_GestionArchives_ListDocumentAffaire() {
    let critereItem = {
        ListMode: "ListDocumentAffaire",
    }
    if (viewModelDossierArchive != null) {
        critereItem.CritereItemId = viewModelDossierArchive.TALE_ARCH_ID;
        critereItem.CritereSelection = viewModelDossierArchive.DOSS_RANG;
        critereItem.SortField = 2
    }
    let param = {
        critere: critereItem
    }
    return param;
}
function JsParamsListRead_GestionArchives_ListContratPourArchive() {
    let critereItem = {
        ListMode: "ListContratPourArchive",
        CritereItemId: viewModelDossierArchive.DOSS_AFFA_ID
    }
    var listTypeDoc = " (contrat.COTY_CODE<>'RES' "
    var items = $("#GridDocumentArchive").data("kendoGrid").dataSource.data()

    items.forEach(function (item) {
        listTypeDoc += " AND contrat.COTY_CODE<>" + item.COTY_CODE;
    });
    listTypeDoc += " )"
    critereItem.CritereFiltre = listTypeDoc;
    let param = {
        critere: critereItem
    }
    return param;
}
//function JsParamsListRead_GestionArchives_ListMandatsPourUnTalent() {

//    let critereItem = {
//        ListMode: "MvvmSelector_ListMandatsPourUnTalent",
//        CritereItemId: viewModelDossierArchiveMandat.TALE_ID,
//        CritereFiltre: "(MAND_ARCH <> 'O' OR MAND_ARCH IS NULL) AND TYMA_CODE IN ('NOR','SOC','SCN','AAV','ATS','SIG')"
//    }
//    let param = {
//        critere: critereItem
//    }
//    return param;
//}


function JsParamsListRead_GestionArchives_ListDocumentDecompte() {
    let critereItem = {
        ListMode: "ListDocumentDecompte",
    }
    critereItem.CritereItemId = viewModelDecompte.TALE_ARCH_ID;
    critereItem.CritereFiltre = viewModelDecompte.CLAU_ID;
    critereItem.CritereSelection = viewModelDecompte.DECO_RANG;
    if (viewModelDocumentArchiveDecompte) {
        critereItem.CritereType = viewModelDocumentArchiveDecompte.get("OptTypeDoc");
    }
    let param = {
        critere: critereItem
    }
    return param;

}

function JsParamsListRead_Compta_ListModeRemiseDeCheques() {
    let critereItem = {
        ListMode: "ListModeRemiseDeCheques",
        CritereMois: viewModelContextSearch.ListModeRemiseDeCheques.CritereMois,
        CritereAnnee: viewModelContextSearch.ListModeRemiseDeCheques.CritereAnnee
    }

    let param = {
        critere: critereItem
    }
    return param;

}
function JsParamsListRead_Compta_ListBordereauDetail() {
    let critereItem = {
        ListMode: "ListBordereauDetail"
    }
    if (viewModelRemiseDeCheques) {
        critereItem.CritereItemId = viewModelRemiseDeCheques.BORD_ID;
    }
    let param = {
        critere: critereItem
    }
    return param;

}
function JsParamsListRead_Affaire_ListContratAffaire() {
    let critereItem = {
        ListMode: "ListContratAffaire",
        CritereItemId: currentDataField("GridAffaire", "AFFA_ID")
    }
    let param = {
        critere: critereItem
    }
    return param;

}
function JsParamsListRead_Contrat_ListModeleContrat() {
    let critereItem = {
        ListMode: "ListModeleContrat",
        CritereFiltre: viewModelContextSearch.ListModeleContrat.CritereFiltre
    }
    let param = {
        critere: critereItem
    }
    return param;

}

function JsParamsListRead_Contrat_ListModeleContratAffaire() {
    let critereItem = {
        ListMode: "ListModeleContratAffaire",
        CritereFiltre: "Contrat"
    }
    let param = {
        critere: critereItem
    }
    return param;

}
function JsParamsListRead_Contrat_ListModeleContratMandat() {
    let critereItem = {
        ListMode: "ListModeleContratMandat",
        CritereFiltre: "Mandat"
    }
    let param = {
        critere: critereItem
    }
    return param;

}

function JsParamsListRead_Contrat_ListChampFusionMandat() {
    let critereItem = {
        CritereFiltre: "Mandat",
        CritereItemId: viewModelMandat.TALE_ID,  // szIdTalent
        CritereItemCode: viewModelMandat.MAND_ID, // idMandat
        SocieteCode: viewModelMandat.SOCIETE_CODE, // szIdSociete
        //CritereDateStart: viewModelMandat.MAND_DATE_DEBU  //DateDebutMandatOrigine
        CritereType: viewModelMandat.TYMA_CODE//CStr(mshfMandats.TextMatrix(1, 5) correspond au TYMA_CODE
    }
    let param = {
        critere: critereItem
    }
    return param;

}
function JsParamsListRead_Contrat_ListChampFusionContrat() {
    let critereItem = {
        CritereFiltre: "Contrat",
        CritereItemId: viewModelAffaireContrats.AFFA_ID,
    }
    let param = {
        critere: critereItem
    }
    return param;

}

function JsParamsListRead_ModeleRecapRevenu() {
    return { typeRemuCode: viewModelRecapRevenuList.TYPE_REMU_CODE }
}

function JsParamsListRead_ModeleRecapRevenuDetail() {
    return {
        moreId: viewModelRecapRevenu.MORE_ID,
        demoRang: viewModelRecapRevenu.DEMO_RANG
    }
}

function JsParamsListRead_Planning_ListPlanningAgent() {
    let critereItem = {
        ListMode: "ListPlanningAgent",
        CritereDateStart: getJsonDate(viewModelContextSearch.ListPlanningAgent.CritereDateStart),
        CritereDateEnd: getJsonDate(viewModelContextSearch.ListPlanningAgent.CritereDateEnd)
    }
    let tabContent = getCurentTabDiv();
    // Si on est dans un ecran tab-ui (sideBar à gauche +  div #main-content à droite)
    // Exemple : Talent, Oeuvre, Affaire ....
    let ecranAppelant = tabContent.attr("id");
    if (ecranAppelant == null) {
        //On vient de menu Autre Objet/Planning
        critereItem.CritereItemCode = $("#CritereItemCode_PlannigAgent").data("kendoDropDownList").value();
    } else {
        //On vient de l'area Agent
        critereItem.CritereItemCode = viewModelAgent.AGEN_CODE;
        //critereItem.CritereItemId = viewModelAgent.AGEN_ID;
    }
    let param = {
        critere: critereItem
    }
    return param;
}

function JsParamsListRead_ListChronoFact_Data() {
    let critereItem = {
        Type_Facture_Data: viewModelCFCriteria.CFData.Type_Facture_Data,
        Annee_Data: (viewModelCFCriteria.CFData.Annee_Data != "Choisissez année") ? viewModelCFCriteria.CFData.Annee_Data : null,
        Mois_Data: viewModelCFCriteria.CFData.Mois_Data,
        Categorie_Data: viewModelCFCriteria.CFData.Categorie_Data,
        ItemFilter_Data: viewModelCFCriteria.paramItemFilter(),
        Affa_Id_Data: viewModelCFCriteria.paramAff_Id_Data(),
        TypeEch_Data: (viewModelCFCriteria.CFData.TypeEch_Data != "Tous") ? viewModelCFCriteria.CFData.TypeEch_Data : null,
        Prologation_Data: viewModelCFCriteria.CFData.Prologation_Data,
        Date_Debut_Data: viewModelCFCriteria.CFData.Date_Debut_Data,
        Date_Fin_Data: viewModelCFCriteria.CFData.Date_Fin_Data,
        Reglee: viewModelCFCriteria.CFData.Reglee
    };
    return critereItem;
}
function JsParamsListRead_ListChronoFact_Stat() {
    let critereItem = {
        Type_Facture_Stat: viewModelCFCriteria.CFStat.Type_Facture_Stat,
        Annee_Deb_Stat: (viewModelCFCriteria.CFStat.Annee_Deb_Stat != "Année") ? viewModelCFCriteria.CFStat.Annee_Deb_Stat : null,
        Annee_Fin_Stat: (viewModelCFCriteria.CFStat.Annee_Fin_Stat != "Année") ? viewModelCFCriteria.CFStat.Annee_Fin_Stat : null,
        Agent_Stat: viewModelCFCriteria.paramAgent_Stat()
    };
    return critereItem;
}

function JsParamsListRead_ListMvvmItems() {
    return { entitieName: viewModelMvvmScafold.dataConfig ? viewModelMvvmScafold.dataConfig.entityName : null }
}
function JsParamsListRead_Talent_ListTalentDocument() {
    let critereItem = {
        ListMode: "ListTalentDocument",
        CritereItemId: currentDataField("GridTalent", "TALE_ID"),
    }
    return critereItem;
}