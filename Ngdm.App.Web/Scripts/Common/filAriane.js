// Fil d'Ariane des fenêtres en cascade (Talent > Affaire > Clause > Compteur…) :
// dans la barre de titre de chaque fenêtre Kendo ouverte, le chemin depuis l'écran principal.
// Un clic sur un élément du chemin ferme les fenêtres au-dessus ; « ‹ » revient d'un niveau.

function fnArianeFenetresOuvertes() {
    let fenetres = [];
    $(".k-window:visible").each(function () {
        let w = $(this);
        if (w.hasClass("k-dialog") || w.find(".k-dialog-buttongroup").length) {
            return;
        }
        fenetres.push({ wrapper: w, z: parseInt(w.css("z-index"), 10) || 0 });
    });
    fenetres.sort(function (a, b) { return a.z - b.z; });
    return $.map(fenetres, function (f) { return f.wrapper; });
}

function fnArianeTitre(wrapper) {
    let titre = $.trim(wrapper.find(".k-window-titlebar .k-window-title").first().text());
    return titre || "Fenêtre";
}

function fnArianeEcranPrincipal() {
    let onglet = $.trim($("#tabs > ul li.ui-tabs-active a, #tabs > ul li.ui-state-active a").first().text());
    return onglet || "Écran principal";
}

// Ferme les fenêtres au-dessus du niveau demandé (0 = toutes), de la plus haute à la plus basse
function fnArianeRevenir(niveau) {
    let fenetres = fnArianeFenetresOuvertes();
    let aFermer = fenetres.slice(niveau).reverse();
    let i = 0;
    let suivante = function () {
        if (i >= aFermer.length) {
            return;
        }
        let w = aFermer[i++];
        let fermer = w.find(".k-window-titlebar .k-i-close, .k-window-titlebar .k-i-x").first().closest("a, span.k-window-action, button");
        if (fermer.length) {
            fermer.trigger("click");
        } else {
            let contenu = w.children(".k-window-content").data("kendoWindow");
            if (contenu) contenu.close();
        }
        setTimeout(suivante, 60);
    };
    suivante();
}

function fnArianeRafraichir() {
    $(".gdm-ariane").remove();
    let fenetres = fnArianeFenetresOuvertes();
    if (fenetres.length == 0) {
        return;
    }
    let chemin = [fnArianeEcranPrincipal()].concat($.map(fenetres, fnArianeTitre));
    $.each(fenetres, function (index, w) {
        // Fenêtre de niveau index+1 : chemin[0..index] cliquables, puis son propre titre (déjà affiché)
        let html = "<span class=\"gdm-ariane\">"
            + "<button type=\"button\" class=\"gdm-ariane-retour\" title=\"Revenir à : " + kendo.htmlEncode(chemin[index]) + " (Échap)\" data-niveau=\"" + index + "\">&lsaquo;</button>";
        for (let n = 0; n <= index; n++) {
            html += "<a href=\"#\" class=\"gdm-ariane-lien\" data-niveau=\"" + n + "\" title=\"Revenir à : " + kendo.htmlEncode(chemin[n]) + "\">"
                + kendo.htmlEncode(chemin[n]) + "</a><span class=\"gdm-ariane-sep\">&rsaquo;</span>";
        }
        html += "</span>";
        let titre = w.find(".k-window-titlebar .k-window-title").first();
        if (titre.length) {
            titre.before(html);
            // Style posé ici aussi : ne dépend pas d'une ancienne version de Site.css restée en cache
            titre.css({ position: "static", display: "inline", whiteSpace: "nowrap", overflow: "hidden", textOverflow: "ellipsis" });
        }
    });
}

var arianeMinuteur = null;
function fnArianePlanifier(delai) {
    clearTimeout(arianeMinuteur);
    arianeMinuteur = setTimeout(fnArianeRafraichir, delai || 50);
}

$(function () {
    if (!window.kendo || !kendo.ui || !kendo.ui.Window) {
        return;
    }
    // Suivre l'ouverture / la fermeture de toutes les fenêtres Kendo
    let proto = kendo.ui.Window.fn;
    let ouvrir = proto.open, fermer = proto.close, titre = proto.title;
    proto.open = function () {
        let fenetre = this;
        // « close » est déclenché pour toutes les fermetures (bouton X compris)
        if (!fenetre._gdmArianeBranche) {
            fenetre._gdmArianeBranche = true;
            fenetre.bind("close", function () { fnArianePlanifier(400); });
        }
        let r = ouvrir.apply(this, arguments);
        fnArianePlanifier(50);
        return r;
    };
    proto.close = function () {
        let r = fermer.apply(this, arguments);
        fnArianePlanifier(400); // après l'animation de fermeture
        return r;
    };
    proto.title = function (valeur) {
        let r = titre.apply(this, arguments);
        if (valeur !== undefined) {
            fnArianePlanifier(50);
        }
        return r;
    };
    $(document).on("mousedown click", ".gdm-ariane a, .gdm-ariane button", function (e) {
        // Ne pas déclencher le déplacement de la fenêtre
        e.stopPropagation();
        if (e.type === "click") {
            e.preventDefault();
            fnArianeRevenir(parseInt($(this).attr("data-niveau"), 10));
        }
    });
});
