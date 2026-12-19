// « Quoi de neuf » : à la première connexion après une mise à jour, un encart présente les nouveautés.
// Pour une nouvelle version : changer QUOI_DE_NEUF_VERSION et la liste QUOI_DE_NEUF_NOUVEAUTES.
// Ce qui a été vu est gardé dans le navigateur (localStorage), par utilisateur ; relançable depuis le menu Aide.

const QUOI_DE_NEUF_VERSION = "2026-12";
const QUOI_DE_NEUF_TITRE = "Nouveautés de décembre 2026";

// fiche : identifiant d'une fiche du centre d'aide (lien « En savoir plus »)
var QUOI_DE_NEUF_NOUVEAUTES = [
    { icone: "fa-search", titre: "Recherche globale (Ctrl+K)", texte: "Retrouvez un talent, une affaire, une œuvre ou une facture depuis le bandeau, même terminée ou sur une autre de vos sociétés. Le champ vide affiche vos derniers ouverts.", fiche: "rechercher" },
    { icone: "fa-bell", titre: "Alertes", texte: "La cloche du bandeau signale les bonus entrés et les échéances à facturer en retard ou proches." },
    { icone: "fa-check-square-o", titre: "Contrôles avant facturation", texte: "Avant d'imprimer une facture, la GDM vérifie le montant, le payeur et son adresse, le RIB et la TVA du talent, avec un lien pour corriger chaque point.", fiche: "facturer" },
    { icone: "fa-star-o", titre: "Mes filtres", texte: "Enregistrez vos critères de recherche sous un nom sur les listes principales et réappliquez-les en un clic.", fiche: "filtres" },
    { icone: "fa-window-restore", titre: "Fil d'Ariane et brouillons", texte: "Le titre des fenêtres montre le chemin parcouru pour revenir en arrière, et une saisie fermée sans enregistrer peut être restaurée.", fiche: "fenetres" },
    { icone: "fa-keyboard-o", titre: "Raccourcis clavier", texte: "Ctrl+S enregistre, Échap ferme la fenêtre, F1 ouvre l'aide de l'écran en cours.", fiche: "raccourcis" },
    { icone: "fa-exclamation-circle", titre: "Messages d'erreur plus clairs", texte: "Les erreurs expliquent ce qui se passe et donnent un n° d'incident à transmettre au support.", fiche: "erreurs" },
    // QUOI_DE_NEUF_SCAN_DEBUT
    { icone: "fa-print", titre: "Scan des documents avec NAPS2", texte: "Les documents de la GED se numérisent désormais avec NAPS2." },
    // QUOI_DE_NEUF_SCAN_FIN
    { icone: "fa-life-ring", titre: "Aide intégrée", texte: "Le bouton Aide du bandeau ouvre les fiches pratiques de l'écran en cours (F1) et des visites guidées." }
];

function fnQuoiDeNeufCleStockage() {
    let login = (window.currentUserProfile && currentUserProfile.UserLogin) || "anonyme";
    return "GDM.QuoiDeNeuf." + login;
}

// Vrai tant que l'utilisateur n'a pas vu les nouveautés de cette version
function fnQuoiDeNeufAAfficher() {
    try {
        return window.localStorage.getItem(fnQuoiDeNeufCleStockage()) !== QUOI_DE_NEUF_VERSION;
    } catch (e) {
        return false; // stockage indisponible : ne pas afficher l'encart à chaque page
    }
}

function fnQuoiDeNeufMarquerVu() {
    try {
        window.localStorage.setItem(fnQuoiDeNeufCleStockage(), QUOI_DE_NEUF_VERSION);
    } catch (e) {
        // stockage indisponible
    }
    // L'encart propose déjà la visite guidée : ne pas enchaîner sur l'invitation de la visite de découverte
    if (window.fnVisiteMarquerVue) fnVisiteMarquerVue(null);
}

function fnQuoiDeNeufFermer() {
    $("#quoiDeNeuf").remove();
    fnQuoiDeNeufMarquerVu();
}

function fnQuoiDeNeufAfficher() {
    $("#quoiDeNeuf").remove();
    let liste = $("<ul class=\"qdn-liste\"></ul>");
    $.each(QUOI_DE_NEUF_NOUVEAUTES, function (i, n) {
        let li = $("<li></li>")
            .append($("<i class=\"fa\" aria-hidden=\"true\"></i>").addClass(n.icone))
            .append($("<div></div>").append($("<b></b>").text(n.titre)).append($("<span></span>").text(" " + n.texte)));
        if (n.fiche && window.fnCentreAideOuvrir) {
            li.children("div").append(" ").append($("<a href=\"#\" class=\"qdn-plus\">En savoir plus</a>").attr("data-fiche", n.fiche));
        }
        liste.append(li);
    });
    let fond = $("<div id=\"quoiDeNeuf\" class=\"aide-fond gdm-surcouche-aide\" role=\"dialog\" aria-modal=\"true\" aria-labelledby=\"qdnTitre\">"
        + "<div class=\"qdn-fenetre\"><div class=\"qdn-entete\"><i class=\"fa fa-gift\" aria-hidden=\"true\"></i>"
        + "<div><h2 id=\"qdnTitre\">Quoi de neuf dans la GDM ?</h2><div class=\"qdn-version\"></div></div></div>"
        + "<div class=\"qdn-corps\"></div><div class=\"qdn-pied\"></div></div></div>");
    fond.find(".qdn-version").text(QUOI_DE_NEUF_TITRE);
    fond.find(".qdn-corps").append(liste);
    let pied = fond.find(".qdn-pied");
    if (window.fnVisiteGuideeBandeau) {
        pied.append($("<button type=\"button\" class=\"k-button qdn-visite\"><i class=\"fa fa-map-signs\"></i> Faire la visite guidée</button>"));
    }
    pied.append($("<button type=\"button\" class=\"k-button k-primary qdn-ok\">J'ai compris</button>"));
    fond.on("click", ".qdn-ok", fnQuoiDeNeufFermer);
    fond.on("click", ".qdn-visite", function () {
        fnQuoiDeNeufFermer();
        fnVisiteGuideeBandeau();
    });
    fond.on("click", ".qdn-plus", function (e) {
        e.preventDefault();
        let fiche = $(this).attr("data-fiche");
        fnQuoiDeNeufFermer();
        fnCentreAideOuvrir(fiche);
    });
    fond.on("click", function (e) {
        if (e.target === this) fnQuoiDeNeufFermer();
    });
    fond.on("keydown", function (e) {
        if (e.key === "Escape") {
            e.preventDefault();
            e.stopPropagation();
            fnQuoiDeNeufFermer();
        }
    });
    $(document.body).append(fond);
    fond.find(".qdn-ok").trigger("focus");
}

$(function () {
    if ($("#aideZone").length == 0) {
        return;
    }
    if (window.fnAideMenuAjouter) {
        fnAideMenuAjouter({ id: "quoiDeNeuf", ordre: 40, icone: "fa-gift", libelle: "Quoi de neuf ?", action: fnQuoiDeNeufAfficher });
    }
    // Après le chargement de la page, si rien d'autre n'est ouvert
    let essais = 0;
    let attente = setInterval(function () {
        essais++;
        if (!fnQuoiDeNeufAAfficher() || essais > 20) {
            clearInterval(attente);
            return;
        }
        let occupe = $(".gdm-surcouche-aide:visible").length > 0 || $(".k-window:visible").length > 0
            || ($("#rgFenetre").length > 0 && !$("#rgFenetre").hasClass("hidden"));
        if (!occupe) {
            clearInterval(attente);
            fnQuoiDeNeufAfficher();
        }
    }, 1000);
});
