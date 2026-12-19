// Raccourcis clavier globaux :
//   Ctrl+S  : enregistrer la fiche ou la fenêtre au premier plan (bouton « Enregistrer » / « Mettre à jour »)
//   Échap   : fermer la fenêtre au premier plan
//   ?       : afficher la liste des raccourcis
// (Ctrl+K, la recherche globale, est géré dans rechercheGlobale.js)

function fnRaccourciVisible(el) {
    let $el = $(el);
    return $el.is(":visible") && !$el.is(":disabled") && !$el.hasClass("k-state-disabled")
        && $el.closest(".hidden, [disabled]").length == 0;
}

// Fenêtre Kendo au premier plan (hors boîtes de dialogue Oui/Non), ou null
function fnRaccourciFenetreDessus() {
    let meilleure = null;
    let zMax = -1;
    $(".k-window:visible").each(function () {
        let w = $(this);
        if (w.find(".k-dialog-buttongroup").length > 0 || w.hasClass("k-dialog")) {
            return;
        }
        let z = parseInt(w.css("z-index"), 10) || 0;
        if (z >= zMax) {
            zMax = z;
            meilleure = w;
        }
    });
    return meilleure;
}

function fnRaccourciDialogueOuvert() {
    return $(".k-dialog:visible").length > 0
        || ($("#rgFenetre").length > 0 && !$("#rgFenetre").hasClass("hidden"))
        || ($("#alerteBonusPanneau").length > 0 && !$("#alerteBonusPanneau").hasClass("hidden"))
        || $("#raccourcisAide:visible").length > 0
        || $(".gdm-surcouche-aide:visible").length > 0;
}

function fnRaccourciBoutonEnregistrer(zone) {
    let candidats = zone.find(".k-edit-form-container .k-grid-update, .k-grid-update")
        .add(zone.find("button[btn-action-id='Enregistrer']"));
    if (zone.hasClass("k-window")) {
        // Dans une fenêtre de saisie, « Valider » / « Enregistrer » en bouton principal = enregistrer
        candidats = candidats.add(zone.find(".k-button.k-primary, .btn-primary").filter(function () {
            return /^(valider|enregistrer)$/i.test($.trim($(this).text()));
        }));
    }
    let bouton = null;
    candidats.each(function () {
        if (bouton == null && fnRaccourciVisible(this)) {
            bouton = $(this);
        }
    });
    return bouton;
}

function fnRaccourciEnregistrer() {
    let fenetre = fnRaccourciFenetreDessus();
    let zone = fenetre ? fenetre : $(document.body);
    let bouton = fnRaccourciBoutonEnregistrer(zone);
    if (!bouton) {
        generateWithModal("Rien à enregistrer sur cet écran (aucun bouton « Enregistrer » actif).", "warning");
        return;
    }
    // Valider la saisie en cours (les liaisons MVVM se mettent à jour sur « change »)
    let actif = document.activeElement;
    if (actif && actif !== document.body && $(actif).is("input, textarea, select")) {
        $(actif).trigger("change");
        actif.blur();
    }
    setTimeout(function () { bouton.trigger("click"); }, 0);
}

function fnRaccourciFermer() {
    let fenetre = fnRaccourciFenetreDessus();
    if (!fenetre) {
        return false;
    }
    let boutonFermer = fenetre.find(".k-window-titlebar .k-i-close, .k-window-titlebar .k-i-x").first().closest("a, button, span.k-window-action");
    if (boutonFermer.length > 0) {
        boutonFermer.trigger("click");
        return true;
    }
    // Fenêtre d'édition de grille sans bouton de fermeture : « Annuler »
    let annuler = fenetre.find(".k-grid-cancel").filter(function () { return fnRaccourciVisible(this); }).first();
    if (annuler.length > 0) {
        annuler.trigger("click");
        return true;
    }
    return false;
}

function fnRaccourciAfficherAide() {
    let aide = $("#raccourcisAide");
    if (aide.length == 0) {
        aide = $("<div id=\"raccourcisAide\" class=\"raccourcis-aide\" role=\"dialog\" aria-label=\"Raccourcis clavier\">"
            + "<div class=\"raccourcis-boite\"><div class=\"raccourcis-titre\"><i class=\"fa fa-keyboard-o\"></i> Raccourcis clavier</div>"
            + "<table>"
            + "<tr><td><kbd>Ctrl</kbd> + <kbd>K</kbd></td><td>Rechercher un talent, une affaire, une œuvre, une facture</td></tr>"
            + "<tr><td><kbd>Ctrl</kbd> + <kbd>S</kbd></td><td>Enregistrer la fiche ou la fenêtre ouverte</td></tr>"
            + "<tr><td><kbd>Échap</kbd></td><td>Fermer la fenêtre au premier plan</td></tr>"
            + "<tr><td><kbd>F1</kbd></td><td>Ouvrir l&#39;aide de l&#39;écran en cours</td></tr>"
            + "<tr><td><kbd>?</kbd></td><td>Afficher cette aide</td></tr>"
            + "</table><div class=\"raccourcis-pied\">Appuyez sur Échap ou cliquez pour fermer.</div></div></div>");
        aide.on("click", function () { aide.hide(); });
        $(document.body).append(aide);
    }
    aide.show();
}

function fnRaccourciDansSaisie(cible) {
    return $(cible).is("input, textarea, select, [contenteditable=true]");
}

$(function () {
    $(document).on("keydown", function (e) {
        // Ctrl+S / Cmd+S
        if ((e.ctrlKey || e.metaKey) && !e.altKey && !e.shiftKey && (e.key === "s" || e.key === "S")) {
            e.preventDefault(); // pas de « Enregistrer la page » du navigateur
            if (!$(".k-dialog:visible").length) {
                fnRaccourciEnregistrer();
            }
            return;
        }
        if (e.key === "Escape") {
            if ($("#raccourcisAide:visible").length) {
                $("#raccourcisAide").hide();
                return;
            }
            // Liste déroulante ouverte, dialogue Oui/Non, recherche ou cloche : ils gèrent Échap eux-mêmes
            if (fnRaccourciDialogueOuvert() || $(".k-animation-container:visible .k-list-container, .k-animation-container:visible .k-calendar-container").length) {
                return;
            }
            // Focus dans une fenêtre Kendo : Kendo la ferme déjà lui-même
            if ($(e.target).closest(".k-window").length) {
                return;
            }
            if (fnRaccourciFermer()) {
                e.preventDefault();
            }
            return;
        }
        if (e.key === "?" && !e.ctrlKey && !e.metaKey && !e.altKey && !fnRaccourciDansSaisie(e.target)) {
            e.preventDefault();
            fnRaccourciAfficherAide();
        }
    });
});
