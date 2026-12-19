// Aide intégrée : bouton « Aide » du bandeau (menu) et centre d'aide (fiches pratiques).
// F1 ou « Aide > Centre d'aide » ouvre directement la fiche de l'écran ou de la fenêtre en cours.
// Les autres scripts ajoutent leurs entrées au menu avec fnAideMenuAjouter (visite guidée, quoi de neuf…).

//------------------------------------------- Menu « Aide » ------------------------------------------------

var AIDE_MENU = [];

function fnAideMenuAjouter(entree) {
    AIDE_MENU = $.grep(AIDE_MENU, function (e) { return e.id != entree.id; });
    AIDE_MENU.push(entree);
    AIDE_MENU.sort(function (a, b) { return (a.ordre || 0) - (b.ordre || 0); });
}

function fnAideMenuOuvert() {
    return $("#aideMenu").length > 0 && !$("#aideMenu").hasClass("hidden");
}

function fnAideMenuFermer() {
    $("#aideMenu").addClass("hidden");
    $("#aideBouton").attr("aria-expanded", "false");
}

function fnAideMenuBasculer() {
    if (fnAideMenuOuvert()) {
        fnAideMenuFermer();
        return;
    }
    let menu = $("#aideMenu").empty();
    $.each(AIDE_MENU, function (i, entree) {
        let li = $("<li role=\"menuitem\" tabindex=\"-1\"></li>")
            .append($("<i class=\"fa\" aria-hidden=\"true\"></i>").addClass(entree.icone || "fa-circle-o"))
            .append($("<span></span>").text(entree.libelle));
        if (entree.raccourci) {
            li.append($("<kbd></kbd>").text(entree.raccourci));
        }
        li.on("click", function () {
            fnAideMenuFermer();
            entree.action();
        });
        menu.append(li);
    });
    menu.removeClass("hidden");
    $("#aideBouton").attr("aria-expanded", "true");
    menu.children("li").first().trigger("focus");
}

function fnAideMenuClavier(e) {
    let items = $("#aideMenu > li");
    let index = items.index(document.activeElement);
    if (e.key === "ArrowDown" || e.key === "ArrowUp") {
        e.preventDefault();
        index = e.key === "ArrowDown" ? Math.min(index + 1, items.length - 1) : Math.max(index - 1, 0);
        items.eq(index).trigger("focus");
    } else if (e.key === "Enter" || e.key === " ") {
        e.preventDefault();
        $(document.activeElement).trigger("click");
    } else if (e.key === "Escape" || e.key === "Tab") {
        e.stopPropagation();
        fnAideMenuFermer();
        if (e.key === "Escape") {
            $("#aideBouton").trigger("focus");
        }
    }
}

//------------------------------------------- Écran en cours ----------------------------------------------

// Écrans du menu principal : libellé, description et fiches liées
var AIDE_ECRANS = {
    Talent: { libelle: "Talents", conteneur: "#talentList", resume: "Les talents représentés : identité, mandats, affaires, œuvres, échéances et encaissements de chaque talent.", fiches: ["rechercher", "filtres"] },
    Mandat: { libelle: "Mandats", conteneur: "#mandatList", resume: "Les mandats des talents.", fiches: ["filtres"] },
    Oeuvre: { libelle: "Œuvres", conteneur: "#oeuvreList", resume: "Les œuvres et tout ce qui s'y rattache : talents, affaires, échéances, compteurs, encaissements.", fiches: ["compteur-clause", "filtres"] },
    Affaire: { libelle: "Affaires", conteneur: "#affaireList", resume: "Les affaires d'un talent : contractants, agents, échéances à facturer, contrats, clauses et encaissements.", fiches: ["facturer", "avoir", "compteur-clause"] },
    Contractant: { libelle: "Contractants", conteneur: "#contractantList", resume: "Les contractants avec qui les affaires sont conclues. Ils sont aussi les payeurs des factures.", fiches: ["facturer", "filtres"] },
    Agent: { libelle: "Agents", conteneur: "#agentList", resume: "Les agents et les talents ou affaires qu'ils suivent.", fiches: ["filtres"] },
    Echeance: { libelle: "Échéances", conteneur: "#echeanceList", resume: "Le suivi des échéances : production d'une période et échéances en retard.", fiches: ["facturer", "avoir"] },
    Clause: { libelle: "Clauses", conteneur: "#clauseList", resume: "Les clauses des affaires.", fiches: ["compteur-clause"] },
    Compteur: { libelle: "Compteurs", conteneur: "#compteurList", resume: "Les compteurs, les clauses % qui s'y rattachent et les diffusions TV.", fiches: ["compteur-clause"] }
};

// { code, libelle, onglet, onglets[], fenetre } de l'écran affiché (code null sur l'accueil)
function fnAideEcranCourant() {
    let contenu = $("#content-inner");
    let code = contenu.find("#sidebar ul[area]").first().attr("area") || null;
    if (!code || !AIDE_ECRANS[code]) {
        code = null;
        $.each(AIDE_ECRANS, function (cle, ecran) {
            if (code == null && contenu.find(ecran.conteneur).length) {
                code = cle;
            }
        });
    }
    let onglets = [];
    contenu.find("#sidebar li a .menu-text").each(function () {
        let texte = $.trim($(this).text());
        if (texte && $.inArray(texte, onglets) < 0) onglets.push(texte);
    });
    let fenetre = null;
    let zMax = -1;
    $(".k-window:visible").each(function () {
        let w = $(this);
        if (w.hasClass("k-dialog") || w.find(".k-dialog-buttongroup").length) return;
        let z = parseInt(w.css("z-index"), 10) || 0;
        if (z > zMax) {
            zMax = z;
            fenetre = $.trim(w.find(".k-window-title").first().text());
        }
    });
    return {
        code: code,
        libelle: code ? AIDE_ECRANS[code].libelle : null,
        onglet: $.trim(contenu.find("#tabs li.ui-tabs-active .menu-text").first().text()) || null,
        onglets: onglets,
        fenetre: fenetre
    };
}

// Fiche la plus utile pour ce que l'utilisateur a sous les yeux
function fnAideFicheContextuelle(ecran) {
    let f = (ecran.fenetre || "").toLowerCase();
    if (/avoir|annul/.test(f)) return "avoir";
    if (/factur|échéance|echeance/.test(f)) return "facturer";
    if (/clause|compteur/.test(f)) return "compteur-clause";
    if (ecran.code) return "ecran";
    return "decouvrir";
}

//------------------------------------------- Fiches pratiques ---------------------------------------------

function fnAideBouton(texte) {
    return "<b class=\"aide-btn\">" + texte + "</b>";
}

var AIDE_FICHES = [
    {
        id: "decouvrir", groupe: "Premiers pas", titre: "Se repérer dans la GDM",
        html: function () {
            return "<p>L'écran est organisé en trois zones :</p><ol>"
                + "<li><b>Le menu du haut</b> ouvre les modules : Talents, Mandats, Œuvres, Affaires, Contractants, Agents, Échéances, Clauses, Compteurs.</li>"
                + "<li><b>Le menu de gauche</b> affiche les onglets du module. L'onglet " + fnAideBouton("Liste") + " permet de chercher et de sélectionner une fiche ; "
                + "les autres onglets montrent ce qui est rattaché à la fiche sélectionnée.</li>"
                + "<li><b>Le bandeau</b> donne accès à la recherche (" + fnAideBouton("Rechercher") + ", <kbd>Ctrl</kbd>+<kbd>K</kbd>), aux alertes (cloche) et à cette aide.</li></ol>"
                + "<div class=\"aide-astuce\">Sélectionnez toujours une ligne dans la liste avant de changer d'onglet : les onglets affichent les informations de la ligne sélectionnée.</div>"
                + "<p>Les fiches s'ouvrent dans des fenêtres. Le chemin affiché dans leur titre (fil d'Ariane) permet de revenir à une fenêtre précédente.</p>"
                + "<p data-aide-si=\"fnVisiteGuideeDemarrer\"><a data-aide-action=\"visite\">Lancer la visite guidée de cet écran</a></p>";
        }
    },
    {
        id: "rechercher", groupe: "Premiers pas", titre: "Retrouver une fiche rapidement", mots: "recherche ctrl k introuvable société derniers ouverts",
        html: function () {
            return "<ol><li>Cliquez sur " + fnAideBouton("Rechercher") + " dans le bandeau ou appuyez sur <kbd>Ctrl</kbd>+<kbd>K</kbd>.</li>"
                + "<li>Tapez un nom de talent, un n° d'affaire, un titre d'œuvre ou un n° de facture (au moins 2 caractères).</li>"
                + "<li>Choisissez un résultat avec la souris ou les flèches puis <kbd>Entrée</kbd> : l'écran s'ouvre sur la fiche.</li></ol>"
                + "<p>La recherche trouve aussi les fiches terminées ou archivées. Cochez <b>Chercher dans toutes mes sociétés</b> pour élargir à vos autres sociétés.</p>"
                + "<div class=\"aide-astuce\">Le champ vide affiche vos <b>derniers ouverts</b> : les 10 dernières fiches consultées.</div>"
                + "<div class=\"aide-note\">Une fiche d'une autre société est signalée par un badge : pour l'ouvrir, connectez-vous sur cette société.</div>"
                + "<p><a data-aide-action=\"recherche\">Ouvrir la recherche</a></p>";
        }
    },
    {
        id: "filtres", groupe: "Premiers pas", titre: "Filtrer une liste et garder ses filtres", mots: "critères mes filtres favoris liste vide tri",
        html: function () {
            return "<h4>Filtrer</h4><ul>"
                + "<li>Renseignez les critères au-dessus de la liste puis lancez la recherche.</li>"
                + "<li>Dans la liste, cliquez sur un titre de colonne pour trier, ou sur son entonnoir pour filtrer.</li></ul>"
                + "<p>Si la liste est vide, un message rappelle les filtres actifs et propose de les effacer.</p>"
                + "<h4>Enregistrer ses filtres</h4><ol>"
                + "<li>Réglez critères, filtres et tri.</li>"
                + "<li>Cliquez sur " + fnAideBouton("Mes filtres") + " dans la barre de la liste, puis sur <b>Enregistrer le filtre actuel</b>, et donnez-lui un nom (par exemple « Mes affaires en cours »).</li>"
                + "<li>Plus tard, " + fnAideBouton("Mes filtres") + " puis le nom du filtre le réapplique.</li></ol>"
                + "<div class=\"aide-note\">Les filtres sont enregistrés dans ce navigateur : ils ne vous suivent pas sur un autre poste.</div>";
        }
    },
    {
        id: "facturer", groupe: "Facturation", titre: "Facturer une échéance", mots: "facture talent commission impression numéro demande facturation appel",
        html: function () {
            return "<ol>"
                + "<li>Menu " + fnAideBouton("Affaires") + " : sélectionnez l'affaire dans la liste.</li>"
                + "<li>Onglet " + fnAideBouton("Echéances") + " à gauche : sélectionnez l'échéance, puis cliquez sur " + fnAideBouton("Modifier et facturer") + ".</li>"
                + "<li>Dans la fenêtre de l'échéance, cliquez sur " + fnAideBouton("Fact. Talent") + " ou " + fnAideBouton("Fact. Commission") + ".</li>"
                + "<li>Cliquez sur " + fnAideBouton("Demande facturation") + " (le libellé peut être « Demande de facture ») : une facture en préparation est créée. "
                + "Complétez-la si besoin puis " + fnAideBouton("Enregistrer") + ".</li>"
                + "<li>Cliquez sur " + fnAideBouton("Impression") + " : la GDM vérifie la facture (montant, payeur et son adresse, RIB et TVA du talent) puis demande confirmation. "
                + "À l'impression, la facture reçoit son <b>numéro définitif</b> et ne peut plus être modifiée.</li></ol>"
                + "<div class=\"aide-note\">Si un point est signalé avant l'impression, le lien à côté du point ouvre la fiche à corriger (talent ou contractant). "
                + "Un montant à 0 ou l'absence de payeur bloquent l'impression.</div>"
                + "<p>Pour réimprimer une facture déjà numérotée, utilisez " + fnAideBouton("Duplicata") + ".</p>"
                + "<div class=\"aide-astuce\">La cloche du bandeau signale les échéances à facturer en retard ou proches.</div>";
        }
    },
    {
        id: "avoir", groupe: "Facturation", titre: "Créer un avoir ou annuler un appel d'échéance", mots: "avoir annulation annuler appel échéance règlement",
        html: function () {
            return "<ol>"
                + "<li>Ouvrez la fenêtre de facturation de l'échéance (voir <a data-aide-fiche=\"facturer\">Facturer une échéance</a>, étapes 1 à 3).</li>"
                + "<li>Selon la dernière facture, le bouton s'appelle " + fnAideBouton("Demande d'avoir") + " ou " + fnAideBouton("Dem. d'annul. d'AE") + " (appel d'échéance). Cliquez dessus.</li>"
                + "<li>Vérifiez le récapitulatif et confirmez : la demande est <b>enregistrée tout de suite</b>.</li>"
                + "<li>Cliquez sur " + fnAideBouton("Impression") + " pour éditer l'avoir ou l'annulation.</li></ol>"
                + "<div class=\"aide-note\">Impossible si des règlements ont déjà été effectués sur l'échéance : il faut d'abord annuler ces règlements.</div>";
        }
    },
    {
        id: "compteur-clause", groupe: "Clauses et compteurs", titre: "Rattacher un compteur à une clause %", mots: "compteur clause pourcentage rattacher",
        html: function () {
            return "<ol>"
                + "<li>Menu " + fnAideBouton("Affaires") + " : sélectionnez l'affaire.</li>"
                + "<li>Onglet " + fnAideBouton("Clauses %") + " à gauche : ouvrez la clause concernée (ou créez-la).</li>"
                + "<li>Dans la fiche de la clause, à côté du champ <b>Compteur N°</b>, cliquez sur " + fnAideBouton("…") + ".</li>"
                + "<li>Choisissez le compteur dans la liste puis " + fnAideBouton("Enregistrer") + ".</li></ol>"
                + "<p>Pour voir les clauses déjà rattachées à un compteur : menu " + fnAideBouton("Compteurs") + ", sélectionnez le compteur, onglet " + fnAideBouton("Clauses %") + ".</p>"
                + "<div class=\"aide-note\">Si le bouton " + fnAideBouton("…") + " est grisé, vérifiez le type de la clause : il ne permet pas de choisir un compteur.</div>";
        }
    },
    {
        id: "fenetres", groupe: "Astuces", titre: "Fenêtres, fil d'Ariane et brouillons", mots: "fenêtre cascade retour brouillon restaurer perdu saisie",
        html: function () {
            return "<h4>Fil d'Ariane</h4>"
                + "<p>Quand plusieurs fenêtres sont ouvertes les unes sur les autres, leur titre affiche le chemin (par exemple « Affaires › Échéance › Facture talent »). "
                + "Cliquez sur un élément du chemin pour revenir à cette fenêtre, ou sur " + fnAideBouton("‹") + " pour revenir d'un niveau.</p>"
                + "<h4>Brouillon automatique</h4>"
                + "<p>Si vous fermez une fenêtre de saisie sans enregistrer, la GDM garde un brouillon pendant 7 jours. "
                + "À la prochaine ouverture de la même fiche, une barre jaune propose " + fnAideBouton("Restaurer") + " ou " + fnAideBouton("Ignorer") + ".</p>"
                + "<div class=\"aide-note\">Le brouillon est gardé dans ce navigateur seulement. Il n'est jamais enregistré en base tant que vous ne cliquez pas sur Enregistrer.</div>";
        }
    },
    {
        id: "erreurs", groupe: "Astuces", titre: "Quand un message d'erreur s'affiche", mots: "erreur incident support bug problème",
        html: function () {
            return "<p>Le message explique ce qui s'est passé et ce que vous pouvez faire (réessayer, vérifier un champ…).</p>"
                + "<p>S'il affiche un <b>n° d'incident</b>, notez-le : il permet au support de retrouver le détail technique. "
                + "Le lien <b>Envoyer le détail au support</b> prépare un e-mail avec ce numéro.</p>";
        }
    },
    {
        id: "raccourcis", groupe: "Astuces", titre: "Raccourcis clavier", mots: "clavier touches f1 ctrl",
        html: function () {
            return "<table class=\"table table-condensed\">"
                + "<tr><td><kbd>Ctrl</kbd> + <kbd>K</kbd></td><td>Rechercher un talent, une affaire, une œuvre, une facture</td></tr>"
                + "<tr><td><kbd>Ctrl</kbd> + <kbd>S</kbd></td><td>Enregistrer la fiche ou la fenêtre ouverte</td></tr>"
                + "<tr><td><kbd>Échap</kbd></td><td>Fermer la fenêtre au premier plan</td></tr>"
                + "<tr><td><kbd>F1</kbd></td><td>Ouvrir l'aide de l'écran en cours</td></tr>"
                + "<tr><td><kbd>?</kbd></td><td>Afficher la liste des raccourcis</td></tr></table>";
        }
    }
];

// Fiche « L'écran … » construite à partir du menu de gauche réellement affiché
function fnAideFicheEcran(ecran) {
    let def = AIDE_ECRANS[ecran.code];
    let html = "<p>" + kendo.htmlEncode(def.resume) + "</p>";
    if (ecran.onglets.length) {
        html += "<h4>Onglets de cet écran</h4><p>" + $.map(ecran.onglets, function (o) { return fnAideBouton(kendo.htmlEncode(o)); }).join(" ") + "</p>"
            + "<div class=\"aide-astuce\">Sélectionnez d'abord une ligne dans " + fnAideBouton("Liste") + " : les autres onglets affichent ce qui est rattaché à cette ligne.</div>";
    }
    html += "<p data-aide-si=\"fnVisiteGuideeDemarrer\"><a data-aide-action=\"visite\">Lancer la visite guidée de cet écran</a></p>";
    let liees = $.grep($.map(def.fiches || [], fnAideFiche), function (f) { return f != null; });
    if (liees.length) {
        html += "<div class=\"aide-voir\">Voir aussi : " + $.map(liees, function (f) {
            return "<a data-aide-fiche=\"" + f.id + "\">" + kendo.htmlEncode(f.titre) + "</a>";
        }).join(" · ") + "</div>";
    }
    return { id: "ecran", titre: "L'écran " + def.libelle, html: function () { return html; } };
}

function fnAideFiche(id) {
    let trouve = $.grep(AIDE_FICHES, function (f) { return f.id == id; });
    return trouve.length ? trouve[0] : null;
}

function fnAideNormaliser(texte) {
    return (texte || "").toString().toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "");
}

//------------------------------------------- Centre d'aide ------------------------------------------------

var aideCentreEcran = null;

function fnCentreAideOuvert() {
    return $("#aideCentre").length > 0 && !$("#aideCentre").hasClass("hidden");
}

function fnCentreAideConstruire() {
    if ($("#aideCentre").length) {
        return;
    }
    let html = "<div id=\"aideCentre\" class=\"aide-fond gdm-surcouche-aide hidden\" role=\"dialog\" aria-modal=\"true\" aria-labelledby=\"aideCentreTitre\">"
        + "<div class=\"aide-fenetre\"><div class=\"aide-entete\"><i class=\"fa fa-life-ring\" aria-hidden=\"true\"></i>"
        + "<h2 id=\"aideCentreTitre\">Centre d'aide</h2><button type=\"button\" class=\"aide-fermer\" aria-label=\"Fermer l'aide\">Échap</button></div>"
        + "<div class=\"aide-corps\"><nav class=\"aide-liste\"><input type=\"search\" id=\"aideRecherche\" placeholder=\"Chercher dans l'aide…\" aria-label=\"Chercher dans l'aide\" autocomplete=\"off\" />"
        + "<ul id=\"aideListeFiches\"></ul></nav><article id=\"aideFiche\" class=\"aide-fiche\" tabindex=\"-1\"></article></div></div></div>";
    let centre = $(html);
    $(document.body).append(centre);
    centre.on("click", function (e) {
        if (e.target === this) fnCentreAideFermer();
    });
    centre.on("click", ".aide-fermer", fnCentreAideFermer);
    centre.on("keydown", function (e) {
        if (e.key === "Escape") {
            e.stopPropagation();
            e.preventDefault();
            fnCentreAideFermer();
        }
    });
    centre.on("input", "#aideRecherche", function () { fnCentreAideListe($(this).val()); });
    centre.on("click", "#aideListeFiches li[data-id]", function () { fnCentreAideAfficher($(this).attr("data-id")); });
    centre.on("click", "a[data-aide-fiche]", function (e) {
        e.preventDefault();
        fnCentreAideAfficher($(this).attr("data-aide-fiche"));
    });
    centre.on("click", "a[data-aide-action]", function (e) {
        e.preventDefault();
        let action = $(this).attr("data-aide-action");
        fnCentreAideFermer();
        if (action == "visite" && window.fnVisiteGuideeDemarrer) {
            fnVisiteGuideeDemarrer();
        } else if (action == "recherche" && window.fnRechercheGlobaleOuvrirFenetre) {
            fnRechercheGlobaleOuvrirFenetre();
        }
    });
}

function fnCentreAideFiches() {
    let fiches = AIDE_FICHES.slice();
    if (aideCentreEcran && aideCentreEcran.code) {
        fiches.unshift($.extend(fnAideFicheEcran(aideCentreEcran), { groupe: "Écran en cours" }));
    }
    return fiches;
}

function fnCentreAideListe(filtre) {
    let terme = fnAideNormaliser($.trim(filtre || ""));
    let liste = $("#aideListeFiches").empty();
    let groupe = null;
    let nb = 0;
    $.each(fnCentreAideFiches(), function (i, f) {
        if (terme) {
            let texte = fnAideNormaliser(f.titre + " " + (f.mots || "") + " " + $("<div>").html(f.html()).text());
            if (texte.indexOf(terme) < 0) return;
        }
        if (f.groupe != groupe) {
            groupe = f.groupe;
            liste.append($("<li class=\"aide-groupe\"></li>").text(groupe));
        }
        liste.append($("<li tabindex=\"0\"></li>").attr("data-id", f.id).text(f.titre));
        nb++;
    });
    if (nb == 0) {
        liste.append("<li class=\"aide-aucune\">Aucune fiche ne correspond.</li>");
    }
    liste.children("li[data-id='" + $("#aideFiche").attr("data-id") + "']").addClass("actif");
}

function fnCentreAideAfficher(id) {
    let fiche = $.grep(fnCentreAideFiches(), function (f) { return f.id == id; })[0] || fnAideFiche("decouvrir");
    let article = $("#aideFiche").attr("data-id", fiche.id).empty();
    if (aideCentreEcran && (aideCentreEcran.libelle || aideCentreEcran.fenetre)) {
        let ou = [aideCentreEcran.libelle, aideCentreEcran.onglet, aideCentreEcran.fenetre];
        article.append($("<p class=\"aide-ecran-contexte\"></p>").text("Vous êtes sur : " + $.grep(ou, function (x) { return !!x; }).join(" › ")));
    }
    article.append($("<h3></h3>").text(fiche.titre)).append(fiche.html());
    article.find("[data-aide-si]").each(function () {
        if (typeof window[$(this).attr("data-aide-si")] !== "function") $(this).remove();
    });
    $("#aideListeFiches li").removeClass("actif").filter("[data-id='" + fiche.id + "']").addClass("actif");
    article.scrollTop(0);
}

// Ouvre le centre d'aide sur une fiche, ou sur la fiche de l'écran en cours
function fnCentreAideOuvrir(idFiche) {
    fnAideMenuFermer();
    fnCentreAideConstruire();
    aideCentreEcran = fnAideEcranCourant();
    $("#aideRecherche").val("");
    fnCentreAideListe("");
    fnCentreAideAfficher(idFiche || fnAideFicheContextuelle(aideCentreEcran));
    $("#aideCentre").removeClass("hidden");
    $("#aideRecherche").trigger("focus");
}

function fnCentreAideFermer() {
    $("#aideCentre").addClass("hidden");
}

$(function () {
    if ($("#aideZone").length == 0) {
        return;
    }
    fnAideMenuAjouter({ id: "centre", ordre: 10, icone: "fa-life-ring", libelle: "Centre d'aide de cet écran", raccourci: "F1", action: function () { fnCentreAideOuvrir(); } });
    fnAideMenuAjouter({ id: "raccourcis", ordre: 90, icone: "fa-keyboard-o", libelle: "Raccourcis clavier", raccourci: "?", action: function () { fnCentreAideOuvrir("raccourcis"); } });

    $("#aideBouton").on("click", function (e) {
        e.stopPropagation();
        fnAideMenuBasculer();
    });
    $("#aideMenu").on("keydown", fnAideMenuClavier);
    $(document).on("click", function (e) {
        if (fnAideMenuOuvert() && !$(e.target).closest("#aideZone").length) fnAideMenuFermer();
    });
    $(document).on("keydown", function (e) {
        if (e.key === "F1" && !e.ctrlKey && !e.altKey && !e.metaKey) {
            e.preventDefault();
            if (fnCentreAideOuvert()) {
                fnCentreAideFermer();
            } else {
                fnCentreAideOuvrir();
            }
        }
    });
});
