// Visite guidée : bulles pas à pas qui présentent le bandeau puis l'écran en cours.
// Proposée une fois par écran (petite invitation en bas à droite), relançable depuis « Aide > Visite guidée ».
// Ce qui a été vu est gardé dans le navigateur (localStorage), par utilisateur.

const VISITE_INTERVALLE_DETECTION_MS = 1500;

function fnVisiteCleStockage() {
    let login = (window.currentUserProfile && currentUserProfile.UserLogin) || "anonyme";
    return "GDM.Visites." + login;
}

function fnVisiteLire() {
    try {
        let v = JSON.parse(window.localStorage.getItem(fnVisiteCleStockage()) || "null");
        return v && typeof v === "object" ? $.extend({ ecrans: {} }, v) : { ecrans: {} };
    } catch (e) {
        return { ecrans: {} };
    }
}

function fnVisiteEcrire(v) {
    try {
        window.localStorage.setItem(fnVisiteCleStockage(), JSON.stringify(v));
    } catch (e) {
        // stockage indisponible : la visite sera reproposée
    }
}

function fnVisiteMarquerVue(code) {
    let v = fnVisiteLire();
    if (code) v.ecrans[code] = Date.now(); else v.bandeau = Date.now();
    fnVisiteEcrire(v);
}

//------------------------------------------- Étapes -------------------------------------------------------

function fnVisiteEtapesBandeau() {
    return [
        { titre: "Bienvenue dans la GDM", texte: "Cette visite de 1 minute vous montre où trouver l'essentiel. Utilisez les flèches du clavier ou les boutons pour avancer. Échap pour quitter." },
        { cible: "#navbar", titre: "Les modules", texte: "Le menu du haut ouvre les modules : Talents, Affaires, Œuvres, Contractants, Échéances, Clauses, Compteurs…" },
        { cible: "#rgBouton", titre: "Recherche", texte: "Retrouvez un talent, une affaire, une œuvre ou une facture en tapant quelques lettres. Raccourci : Ctrl+K. Le champ vide affiche vos derniers ouverts." },
        { cible: "#alerteBonusCloche", titre: "Alertes", texte: "La cloche signale les bonus entrés et les échéances à facturer en retard ou proches. Un clic sur une alerte ouvre la fiche." },
        { cible: "#divWelcome", titre: "Votre société de connexion", texte: "Les listes affichent les données de cette société. La recherche peut chercher dans toutes vos sociétés." },
        { cible: "#aideBouton", titre: "Aide", texte: "Le centre d'aide (F1) explique l'écran en cours et les tâches courantes : facturer une échéance, créer un avoir… Vous pouvez relancer cette visite à tout moment ici." }
    ];
}

function fnVisiteEtapesEcran(ecran) {
    let contenu = "#content-inner ";
    let etapes = [
        { titre: "L'écran " + ecran.libelle, texte: (AIDE_ECRANS[ecran.code] || {}).resume || "" },
        { cible: contenu + "#sidebar", titre: "Les onglets", texte: "L'onglet « Liste » sert à chercher et sélectionner une fiche. Les autres onglets affichent ce qui est rattaché à la ligne sélectionnée : sélectionnez d'abord une ligne." },
        { cible: contenu + "[id^='divSearchCritere']", titre: "Les critères", texte: "Renseignez un ou plusieurs critères pour réduire la liste, puis lancez la recherche." },
        { cible: contenu + ".k-grid-toolbar", titre: "Les actions", texte: "Les boutons agissent sur la ligne sélectionnée : visualiser, modifier, ajouter… Un bouton grisé n'est pas disponible pour cette ligne ou pour vos droits." },
        { cible: contenu + ".gdm-filtres-bouton", titre: "Mes filtres", texte: "Enregistrez vos critères, filtres et tri sous un nom (par exemple « Mes affaires en cours ») pour les retrouver en un clic." },
        { cible: contenu + ".k-grid-header", titre: "Trier et filtrer", texte: "Cliquez sur un titre de colonne pour trier, sur l'entonnoir pour filtrer." },
        { cible: contenu + ".k-pager-wrap", titre: "Pages", texte: "Le nombre de lignes et les pages de la liste. Si la liste est vide, un message rappelle les filtres actifs." },
        { cible: "#aideBouton", titre: "Besoin d'aide ?", texte: "F1 ouvre la fiche d'aide de cet écran. Les tâches courantes y sont expliquées pas à pas." }
    ];
    return etapes;
}

//------------------------------------------- Moteur -------------------------------------------------------

var visiteEtat = null;

function fnVisiteActive() {
    return visiteEtat != null;
}

function fnVisiteCible(selecteur) {
    if (!selecteur) return null;
    let trouve = null;
    $(selecteur).each(function () {
        let r = this.getBoundingClientRect();
        if (trouve == null && $(this).is(":visible") && r.width > 0 && r.height > 0) {
            trouve = $(this);
        }
    });
    return trouve;
}

function fnVisiteDemarrerEtapes(etapes, code) {
    fnVisiteArreter(false);
    $(".visite-invitation").remove();
    // Seulement les étapes dont l'élément est affiché
    let retenues = $.grep(etapes, function (e) { return !e.cible || fnVisiteCible(e.cible) != null; });
    if (retenues.length == 0) return;
    let fond = $("<div class=\"visite-fond gdm-surcouche-aide\"></div>");
    let trou = $("<div class=\"visite-trou\"></div>");
    let bulle = $("<div class=\"visite-bulle\" role=\"dialog\" aria-modal=\"true\" aria-live=\"polite\" tabindex=\"-1\">"
        + "<div class=\"visite-titre\"></div><div class=\"visite-texte\"></div>"
        + "<div class=\"visite-pied\"><span class=\"visite-compteur\"></span>"
        + "<button type=\"button\" class=\"k-button visite-quitter\">Quitter</button>"
        + "<button type=\"button\" class=\"k-button visite-prec\">Précédent</button>"
        + "<button type=\"button\" class=\"k-button k-primary visite-suiv\">Suivant</button></div></div>");
    $(document.body).append(fond, trou, bulle);
    visiteEtat = { etapes: retenues, index: 0, code: code, fond: fond, trou: trou, bulle: bulle };
    bulle.on("click", ".visite-quitter", function () { fnVisiteArreter(true); });
    bulle.on("click", ".visite-prec", function () { fnVisiteAller(visiteEtat.index - 1); });
    bulle.on("click", ".visite-suiv", function () {
        if (visiteEtat.index >= visiteEtat.etapes.length - 1) fnVisiteArreter(true);
        else fnVisiteAller(visiteEtat.index + 1);
    });
    fond.on("click", function () { bulle.trigger("focus"); });
    document.addEventListener("keydown", fnVisiteClavier, true);
    $(window).on("resize.visite scroll.visite", function () { fnVisitePlacer(); });
    fnVisiteAller(0);
}

function fnVisiteClavier(e) {
    if (!visiteEtat) return;
    let gere = true;
    if (e.key === "Escape") fnVisiteArreter(true);
    else if (e.key === "ArrowRight" || e.key === "Enter") visiteEtat.bulle.find(".visite-suiv").trigger("click");
    else if (e.key === "ArrowLeft") fnVisiteAller(visiteEtat.index - 1);
    else if (e.key === "Tab") { /* reste dans la bulle */ gere = !$(e.target).closest(".visite-bulle").length; if (gere) visiteEtat.bulle.find(".visite-suiv").trigger("focus"); }
    else gere = false;
    if (gere) {
        e.preventDefault();
        e.stopPropagation();
    }
}

function fnVisiteAller(index) {
    if (!visiteEtat || index < 0 || index >= visiteEtat.etapes.length) return;
    visiteEtat.index = index;
    let etape = visiteEtat.etapes[index];
    let bulle = visiteEtat.bulle;
    bulle.find(".visite-titre").text(etape.titre);
    bulle.find(".visite-texte").text(etape.texte);
    bulle.find(".visite-compteur").text((index + 1) + " / " + visiteEtat.etapes.length);
    bulle.find(".visite-prec").prop("disabled", index == 0);
    bulle.find(".visite-suiv").text(index == visiteEtat.etapes.length - 1 ? "Terminer" : "Suivant");
    let cible = fnVisiteCible(etape.cible);
    if (cible && cible.get(0).scrollIntoView) {
        let r = cible.get(0).getBoundingClientRect();
        if (r.top < 0 || r.bottom > window.innerHeight) cible.get(0).scrollIntoView({ block: "center" });
    }
    fnVisitePlacer();
    bulle.find(".visite-suiv").trigger("focus");
}

function fnVisitePlacer() {
    if (!visiteEtat) return;
    let etape = visiteEtat.etapes[visiteEtat.index];
    let cible = fnVisiteCible(etape.cible);
    let bulle = visiteEtat.bulle;
    let marge = 6;
    let lb = bulle.outerWidth(), hb = bulle.outerHeight();
    let vw = window.innerWidth, vh = window.innerHeight;
    if (!cible) {
        visiteEtat.trou.hide();
        visiteEtat.fond.addClass("visite-fond-sombre");
        bulle.removeClass("visite-haut visite-bas").css({ left: Math.max(8, (vw - lb) / 2), top: Math.max(8, (vh - hb) / 3) });
        return;
    }
    visiteEtat.fond.removeClass("visite-fond-sombre");
    let r = cible.get(0).getBoundingClientRect();
    let haut = Math.max(r.top - marge, 0), gauche = Math.max(r.left - marge, 0);
    let largeur = Math.min(r.width + 2 * marge, vw - gauche), hauteur = Math.min(r.height + 2 * marge, vh - haut);
    visiteEtat.trou.show().css({ top: haut, left: gauche, width: largeur, height: hauteur });
    // Sous la cible si la place le permet, sinon au-dessus, sinon par-dessus en bas de l'écran
    let top;
    bulle.removeClass("visite-haut visite-bas");
    if (haut + hauteur + 12 + hb <= vh) {
        top = haut + hauteur + 12;
        bulle.addClass("visite-bas");
    } else if (haut - 12 - hb >= 0) {
        top = haut - 12 - hb;
        bulle.addClass("visite-haut");
    } else {
        top = vh - hb - 12;
    }
    let left = Math.min(Math.max(8, r.left + r.width / 2 - lb / 2), vw - lb - 8);
    bulle.css({ left: left, top: top });
    bulle.css("--visite-fleche", Math.min(Math.max(16, r.left + r.width / 2 - left), lb - 16) + "px");
}

function fnVisiteArreter(terminee) {
    if (!visiteEtat) return;
    if (terminee) fnVisiteMarquerVue(visiteEtat.code);
    visiteEtat.fond.remove();
    visiteEtat.trou.remove();
    visiteEtat.bulle.remove();
    visiteEtat = null;
    document.removeEventListener("keydown", fnVisiteClavier, true);
    $(window).off(".visite");
}

// Visite de l'écran en cours (ou du bandeau sur l'accueil)
function fnVisiteGuideeDemarrer() {
    let ecran = window.fnAideEcranCourant ? fnAideEcranCourant() : { code: null };
    if (ecran.code && window.AIDE_ECRANS && AIDE_ECRANS[ecran.code]) {
        fnVisiteDemarrerEtapes(fnVisiteEtapesEcran(ecran), ecran.code);
    } else {
        fnVisiteDemarrerEtapes(fnVisiteEtapesBandeau(), null);
    }
}

function fnVisiteGuideeBandeau() {
    fnVisiteDemarrerEtapes(fnVisiteEtapesBandeau(), null);
}

//------------------------------------------- Invitation ---------------------------------------------------

function fnVisiteOccupe() {
    return fnVisiteActive() || $(".visite-invitation").length > 0
        || $(".gdm-surcouche-aide:visible").length > 0 || $(".k-window:visible").length > 0
        || ($("#rgFenetre").length > 0 && !$("#rgFenetre").hasClass("hidden"));
}

function fnVisiteInviter(code) {
    let ecran = code && window.AIDE_ECRANS ? AIDE_ECRANS[code] : null;
    let texte = ecran
        ? "Première visite de l'écran <b>" + kendo.htmlEncode(ecran.libelle) + "</b> ? Une visite guidée de 30 secondes vous le présente."
        : "<b>Bienvenue !</b> Une visite guidée de 1 minute vous montre l'essentiel de la GDM.";
    let carte = $("<div class=\"visite-invitation\" role=\"status\"><i class=\"fa fa-map-signs\" aria-hidden=\"true\"></i><div>"
        + "<div class=\"visite-invitation-texte\">" + texte + "</div><div class=\"visite-invitation-boutons\">"
        + "<button type=\"button\" class=\"k-button k-primary visite-commencer\">Commencer</button>"
        + "<button type=\"button\" class=\"k-button visite-non\">Non merci</button>"
        + "<button type=\"button\" class=\"visite-jamais\">Ne plus proposer</button></div></div></div>");
    carte.on("click", ".visite-commencer", function () {
        carte.remove();
        if (code) fnVisiteGuideeDemarrer(); else fnVisiteGuideeBandeau();
    });
    carte.on("click", ".visite-non", function () {
        carte.remove();
        fnVisiteMarquerVue(code);
    });
    carte.on("click", ".visite-jamais", function () {
        carte.remove();
        let v = fnVisiteLire();
        v.off = true;
        fnVisiteEcrire(v);
    });
    $(document.body).append(carte);
}

// Propose la visite du bandeau à la première connexion, puis celle de chaque écran à sa première ouverture
function fnVisiteDetecter() {
    let v = fnVisiteLire();
    if (v.off || fnVisiteOccupe()) return;
    if (window.fnQuoiDeNeufAAfficher && fnQuoiDeNeufAAfficher()) return;
    if (!v.bandeau) {
        fnVisiteInviter(null);
        return;
    }
    let ecran = window.fnAideEcranCourant ? fnAideEcranCourant() : null;
    if (ecran && ecran.code && !v.ecrans[ecran.code] && fnVisiteCible("#content-inner .k-grid")) {
        fnVisiteInviter(ecran.code);
    }
}

$(function () {
    if ($("#aideZone").length == 0) {
        return;
    }
    if (window.fnAideMenuAjouter) {
        fnAideMenuAjouter({ id: "visite", ordre: 20, icone: "fa-map-signs", libelle: "Visite guidée de cet écran", action: fnVisiteGuideeDemarrer });
        fnAideMenuAjouter({ id: "visiteBandeau", ordre: 30, icone: "fa-compass", libelle: "Visite de découverte de la GDM", action: fnVisiteGuideeBandeau });
    }
    setInterval(fnVisiteDetecter, VISITE_INTERVALLE_DETECTION_MS);
});
