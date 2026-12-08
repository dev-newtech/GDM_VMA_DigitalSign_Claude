
function OnContentBeforeCall(xhr, containerId) {
    // Il faut recycler le AfterMvcAjaxLoad Actuel
    if (typeof (AfterMvcAjaxLoad) != "undefined") {
        AfterMvcAjaxLoad = null;
    }

    $(".bs .bs-navbar-default .bs-navbar-nav > li > a").removeClass("gdmMenuActif");
    $(".bs .bs-navbar-default .bs-navbar-nav > li > a:focus").addClass("gdmMenuActif");

    var container = $("#" + containerId);

    if (container == null)
        return false;

    $("#" + containerId).html("")
    $("#" + containerId).hide();
    ShowSpinner();

    $("#navbar").collapse('hide');

    return true;
}

function OnContentSuccess(data, xhr, status, containerId, initTabs) {

    //alert("OnContentSuccess");
    //console.log(data);
    //console.log(xhr);
    //console.log(status);
    console.log("OnContentSuccess containerId", containerId);
    //console.log(initTabs);

    if (initTabs && !!$.prototype.tabs) {
        $("#tabs").tabs({
            cache: false,
            selected: 0,
            activate: function (event, ui) { loadDataTab(event, ui); },
        });
    }
    var btnSidebarCollapse = $("#sidebar-collapse");
    if (containerId == "content-inner" && $("#sidebar").length == 1) {
        // Le bouton SideBar collapse ne doit être visible que dans les écrans qui ont un sideBar 
        if (btnSidebarCollapse.length == 1 && btnSidebarCollapse.hasClass("invisible")) {
            // On affiche le sidebar collapse
            $("#sidebar-collapse").removeClass("invisible")
            // Init SideBar and global Fonctions
            App.init(); //Initialise plugins and elements
        } else {
            // Only Init SideBar
            App.initSideBar();
        }
        // Gérer appel affichage nouvelle area dans un nouvel onglet
        // Exemple : Gérer les compteurs de l'oeuvre dans la area compteur (nouvel onglet)
        navigationContext.HandleOpenArea();

    } else if (containerId == "divMainContent" && $("#sidebar").length == 1) {
        // on cache toutes les div tabjequeryui
        $(".tab-content").hide();

    }
    // Ceci est unisuement pour les appels AJAX se faisant avec les liens href générés via System.Web.Mvc.Ajax.AjaxExtensions.ActionLink
    // Ces appels sont impléméntés dans Navigation.NeoSubMenuActionLink et Navigation.NeoMenuActionLink
    // Exemple : Les sous menu de Config. imprimé, AutrePres/DemandeAnalyse, AutrePres/ResultatAnalyse, AutrePres/Kyne, AutrePres/Vaccination, ....
    if (typeof (AfterMvcAjaxLoad) != "undefined" && AfterMvcAjaxLoad != null) {
        AfterMvcAjaxLoad();
    }
    HideSpinner();
    $("#" + containerId).show();

    // Set Tooltip On Ellepsis to show the rest of text
    fnSetTooltipOnEllepsis()

}

//Gestion de la redirection vers la page Login sans avoir  les menus du haut
// lors des appels Ajax avec perte de connexion (tiket forms)

function OnContentFail(xhr, status, error) {
    console.log("xhr", xhr)
    console.log("status", status)
    console.log("error", error)
    HideSpinner();

    AjaxError(xhr, status, error);
}

function loadDataTab(event, ui) {
    var tab = $(ui.newTab.context).attr("href").replace("#", "");
    let area = $(ui.newTab.context).parent().parent().attr("area");

    if (!area) {
        alert("no area specified");
    }

    $("li.has-sub").removeClass("open") // Enlever la surbrillance sur les menu hors tabjequeryui 

    eval("DisplayData_"+ area + "(tab);");
}
function selectTab(idxTab) {
    $("#tabs").tabs({ active: idxTab });
}


function getCurentTabDiv() {
    // Récupérer l'index du tab actif
    let tabSelectedIndex = $("#tabs").tabs("option", "active")
    // Récupérer son div content correspondant
    return $("#tabs div.ui-tabs-panel").eq(tabSelectedIndex)
}

// JQUERY UI Tab controls Code ENDs