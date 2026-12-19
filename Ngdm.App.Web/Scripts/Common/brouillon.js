// Brouillon automatique des fenêtres de saisie : si une fenêtre est fermée sans enregistrer,
// les champs modifiés sont gardés (navigateur, par utilisateur, 7 jours). À la réouverture de la
// même fenêtre (même titre, mêmes champs), un bandeau propose de les restaurer.

var BROUILLON_DUREE_MS = 7 * 24 * 3600 * 1000;
var BROUILLON_MAX = 20;

function fnBrouillonCleStockage() {
    let login = (typeof currentUserProfile !== "undefined" && currentUserProfile && currentUserProfile.UserLogin) || "?";
    return "GDM.Brouillons." + login;
}

function fnBrouillonLireTous() {
    try {
        let tous = JSON.parse(window.localStorage.getItem(fnBrouillonCleStockage()) || "{}");
        return tous && typeof tous === "object" ? tous : {};
    } catch (e) {
        return {};
    }
}

function fnBrouillonEcrireTous(tous) {
    // Purge : brouillons expirés, puis les plus anciens au-delà du maximum
    let maintenant = Date.now();
    let cles = Object.keys(tous).filter(function (k) { return tous[k] && maintenant - tous[k].date < BROUILLON_DUREE_MS; });
    cles.sort(function (a, b) { return tous[b].date - tous[a].date; });
    let garde = {};
    cles.slice(0, BROUILLON_MAX).forEach(function (k) { garde[k] = tous[k]; });
    try {
        window.localStorage.setItem(fnBrouillonCleStockage(), JSON.stringify(garde));
    } catch (e) {
        // stockage indisponible : pas de brouillon
    }
}

function fnBrouillonChamps(fenetre) {
    return fenetre.find("input, select, textarea").filter(function () {
        let el = $(this);
        let type = (el.attr("type") || "").toLowerCase();
        if ($.inArray(type, ["hidden", "password", "file", "button", "submit", "reset", "image"]) >= 0) return false;
        if (el.closest(".gdm-brouillon, .k-grid-content, .k-grid-header, .k-pager-wrap, .k-filter-menu").length) return false;
        return !!(el.attr("name") || el.attr("id"));
    });
}

function fnBrouillonIdentifiant(el) {
    return el.attr("name") ? "n:" + el.attr("name") : "i:" + el.attr("id");
}

function fnBrouillonWidget(el) {
    try {
        if (kendo.widgetInstance) {
            let w = kendo.widgetInstance(el);
            if (w) return w;
        }
    } catch (e) { /* pas de widget */ }
    let donnees = el.data() || {};
    for (let k in donnees) {
        if (k.indexOf("kendo") === 0 && donnees[k] && typeof donnees[k].value === "function") return donnees[k];
    }
    return null;
}

function fnBrouillonLireValeur(el) {
    let widget = fnBrouillonWidget(el);
    let valeur;
    if (widget) {
        valeur = widget.value();
    } else if (el.is(":checkbox, :radio")) {
        valeur = el.prop("checked");
    } else {
        valeur = el.val();
    }
    if (valeur instanceof Date) {
        return { d: valeur.getTime() };
    }
    return valeur === undefined ? null : valeur;
}

function fnBrouillonInstantane(fenetre) {
    let valeurs = {};
    fnBrouillonChamps(fenetre).each(function () {
        let el = $(this);
        let id = fnBrouillonIdentifiant(el);
        if (el.is(":radio")) {
            id += "=" + el.val();
        }
        valeurs[id] = fnBrouillonLireValeur(el);
    });
    return valeurs;
}

function fnBrouillonCle(fenetre) {
    let titre = $.trim(fenetre.find(".k-window-titlebar .k-window-title").first().text());
    let noms = Object.keys(fnBrouillonInstantane(fenetre)).sort().join("|");
    let texte = titre + "#" + noms;
    let h = 0;
    for (let i = 0; i < texte.length; i++) {
        h = ((h << 5) - h + texte.charCodeAt(i)) | 0;
    }
    return titre.substr(0, 60) + "#" + (h >>> 0).toString(36);
}

function fnBrouillonEgal(a, b) {
    return JSON.stringify(a) === JSON.stringify(b);
}

// Appelé quand la fenêtre se ferme
function fnBrouillonFermeture(fenetre) {
    let etat = fenetre.data("gdmBrouillon");
    fenetre.removeData("gdmBrouillon");
    fenetre.find(".gdm-brouillon").remove();
    if (!etat || !etat.base || etat.enregistre) {
        return;
    }
    let actuel = fnBrouillonInstantane(fenetre);
    let modifs = {};
    let nb = 0;
    for (let k in actuel) {
        if (!fnBrouillonEgal(actuel[k], etat.base[k])) {
            modifs[k] = actuel[k];
            nb++;
        }
    }
    if (nb == 0) {
        return;
    }
    let tous = fnBrouillonLireTous();
    tous[etat.cle] = { date: Date.now(), titre: etat.titre, valeurs: modifs };
    fnBrouillonEcrireTous(tous);
}

function fnBrouillonRestaurer(fenetre, brouillon) {
    let champs = fnBrouillonChamps(fenetre);
    $.each(brouillon.valeurs, function (id, valeur) {
        let radio = null;
        let cle = id;
        let pos = id.indexOf("=");
        if (id.indexOf("n:") === 0 && pos > 0) {
            radio = id.substr(pos + 1);
            cle = id.substr(0, pos);
        }
        let el = champs.filter(function () { return fnBrouillonIdentifiant($(this)) == cle && (radio === null || $(this).val() == radio); }).first();
        if (el.length == 0) {
            return;
        }
        if (valeur && typeof valeur === "object" && valeur.d) {
            valeur = new Date(valeur.d);
        }
        let widget = fnBrouillonWidget(el);
        if (widget) {
            widget.value(valeur);
            widget.trigger("change");
        } else if (el.is(":checkbox, :radio")) {
            el.prop("checked", !!valeur).trigger("change");
        } else {
            el.val(valeur).trigger("change");
        }
    });
}

function fnBrouillonProposer(fenetre, cle, brouillon) {
    let contenu = fenetre.children(".k-window-content").first();
    let quand = kendo.toString(new Date(brouillon.date), "dd/MM/yyyy à HH:mm");
    let nb = Object.keys(brouillon.valeurs).length;
    let bandeau = $("<div class=\"gdm-brouillon\" role=\"status\"><i class=\"fa fa-floppy-o\"></i> "
        + "Une saisie non enregistrée du " + quand + " (" + nb + " champ" + (nb > 1 ? "s" : "") + ") a été gardée. "
        + "<button type=\"button\" class=\"k-button k-primary gdm-brouillon-restaurer\">Restaurer</button> "
        + "<button type=\"button\" class=\"k-button gdm-brouillon-ignorer\">Ignorer</button></div>");
    let oublier = function () {
        let tous = fnBrouillonLireTous();
        delete tous[cle];
        fnBrouillonEcrireTous(tous);
        bandeau.remove();
    };
    bandeau.on("click", ".gdm-brouillon-restaurer", function () {
        let etat = fenetre.data("gdmBrouillon");
        if (etat && !etat.base) {
            etat.base = fnBrouillonInstantane(fenetre);
        }
        fnBrouillonRestaurer(fenetre, brouillon);
        oublier();
        generateWithModal("Brouillon restauré : vérifiez puis enregistrez.", "success");
    });
    bandeau.on("click", ".gdm-brouillon-ignorer", oublier);
    contenu.prepend(bandeau);
}

// Appelé à l'ouverture : attend le chargement du contenu (Ajax) puis cherche un brouillon
function fnBrouillonOuverture(fenetre) {
    if (fenetre.hasClass("k-dialog") || fenetre.find("iframe").length) {
        return;
    }
    let etat = { base: null, enregistre: false, cle: null, titre: null };
    fenetre.data("gdmBrouillon", etat);
    let essais = 0;
    let attente = setInterval(function () {
        essais++;
        if (fenetre.data("gdmBrouillon") !== etat || !fenetre.is(":visible")) {
            clearInterval(attente);
            return;
        }
        if (fnBrouillonChamps(fenetre).length == 0) {
            if (essais > 25) clearInterval(attente);
            return;
        }
        clearInterval(attente);
        // Laisser le temps au binding MVVM de remplir les champs
        setTimeout(function () {
            if (fenetre.data("gdmBrouillon") !== etat) return;
            etat.cle = fnBrouillonCle(fenetre);
            etat.titre = $.trim(fenetre.find(".k-window-title").first().text());
            let brouillon = fnBrouillonLireTous()[etat.cle];
            if (brouillon && Date.now() - brouillon.date < BROUILLON_DUREE_MS) {
                fnBrouillonProposer(fenetre, etat.cle, brouillon);
            }
        }, 400);
    }, 200);
}

$(function () {
    if (!window.kendo || !kendo.ui || !kendo.ui.Window) {
        return;
    }
    let proto = kendo.ui.Window.fn;
    let ouvrir = proto.open;
    proto.open = function () {
        let fenetre = this;
        // L'événement « close » couvre toutes les fermetures (bouton X, Échap, appel à close())
        if (!fenetre._gdmBrouillonBranche) {
            fenetre._gdmBrouillonBranche = true;
            fenetre.bind("close", function () {
                try { fnBrouillonFermeture(fenetre.wrapper); } catch (e) { /* jamais bloquant */ }
            });
        }
        let r = ouvrir.apply(this, arguments);
        try { fnBrouillonOuverture(this.wrapper); } catch (e) { /* jamais bloquant */ }
        return r;
    };
    // État de référence pris au premier focus de l'utilisateur (avant toute modification)
    $(document).on("focusin mousedown", ".k-window", function () {
        let etat = $(this).data("gdmBrouillon");
        if (etat && !etat.base && etat.cle) {
            etat.base = fnBrouillonInstantane($(this));
        }
    });
    // Enregistrement demandé, ou annulation volontaire : pas de brouillon à la fermeture
    $(document).on("click", ".k-window .k-grid-update, .k-window .k-grid-cancel, .k-window button[btn-action-id='Enregistrer'], .k-window button[btn-action-id='Annuler'], .k-window .k-button.k-primary, .k-window .btn-primary", function () {
        if ($(this).closest(".gdm-brouillon").length) return;
        let etat = $(this).closest(".k-window").data("gdmBrouillon");
        if (etat) etat.enregistre = true;
    });
});
