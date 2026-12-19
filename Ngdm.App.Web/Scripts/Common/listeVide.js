// Liste vide expliquée : quand une grille ne renvoie aucune ligne, on affiche pourquoi
// (filtres de colonnes, critère de la liste, période, société de connexion) et comment élargir.
// Appelée depuis FnKendoGridDataBound (gridEvents.js) pour toutes les grilles.

// Grilles principales : un message est affiché même sans filtre actif
var LISTE_VIDE_GRILLES_PRINCIPALES = {
    GridTalent: { libelle: "talent", societe: true },
    GridAffaire: { libelle: "affaire", societe: true },
    GridOeuvre: { libelle: "œuvre", societe: false },
    GridContractant: { libelle: "contractant", societe: false },
    GridMandat: { libelle: "mandat", societe: false },
    GridAgent: { libelle: "agent", societe: false }
};

var LISTE_VIDE_OPERATEURS = {
    eq: "égal à", neq: "différent de", lt: "inférieur à", lte: "inférieur ou égal à",
    gt: "supérieur à", gte: "supérieur ou égal à", startswith: "commence par", endswith: "se termine par",
    contains: "contient", doesnotcontain: "ne contient pas", isnull: "est vide", isnotnull: "n'est pas vide",
    isempty: "est vide", isnotempty: "n'est pas vide"
};

function fnListeVideTexte(html) {
    return $("<div>").html(html || "").text().trim();
}

function fnListeVideEncode(valeur) {
    return $("<div>").text(valeur == null ? "" : String(valeur)).html();
}

function fnListeVideValeur(valeur) {
    if (valeur instanceof Date) {
        return kendo.toString(valeur, "dd/MM/yyyy");
    }
    if (typeof valeur === "boolean") {
        return valeur ? "oui" : "non";
    }
    return valeur;
}

// Filtres de colonnes Kendo actifs, sous forme lisible
function fnListeVideFiltresColonnes(grille) {
    let resultat = [];
    let racine = grille.dataSource.filter();
    if (!racine) {
        return resultat;
    }
    let titres = {};
    $.each(grille.columns || [], function (i, col) {
        if (col.field) {
            titres[col.field] = fnListeVideTexte(col.title) || col.field;
        }
    });
    (function parcourir(f) {
        if (!f) return;
        if (f.filters) {
            $.each(f.filters, function (i, sous) { parcourir(sous); });
            return;
        }
        if (!f.field) return;
        let texte = "<b>" + fnListeVideEncode(titres[f.field] || f.field) + "</b> "
            + fnListeVideEncode(LISTE_VIDE_OPERATEURS[f.operator] || f.operator);
        if (f.value !== undefined && f.value !== null && f.value !== "") {
            texte += " « " + fnListeVideEncode(fnListeVideValeur(f.value)) + " »";
        }
        resultat.push(texte);
    })(racine);
    return resultat;
}

// Critères de l'écran (bandeau de recherche) envoyés au serveur avec la lecture de la grille
function fnListeVideCriteres(grille) {
    let resultat = [];
    try {
        let lecture = grille.dataSource.transport && grille.dataSource.transport.options
            && grille.dataSource.transport.options.read;
        if (!lecture || typeof lecture.data !== "function") {
            return resultat;
        }
        let params = lecture.data();
        let critere = params && params.critere;
        if (!critere) {
            return resultat;
        }
        if (critere.CritereFiltre) {
            resultat.push("Critère de la liste : <b>« " + fnListeVideEncode(critere.CritereFiltre) + " »</b>");
        }
        if (critere.CritereSelection) {
            resultat.push("Sélection : <b>« " + fnListeVideEncode(critere.CritereSelection) + " »</b>");
        }
        let debut = critere.CritereDateStart ? kendo.parseDate(critere.CritereDateStart) : null;
        let fin = critere.CritereDateEnd ? kendo.parseDate(critere.CritereDateEnd) : null;
        if (debut && fin) {
            resultat.push("Période : du <b>" + kendo.toString(debut, "dd/MM/yyyy") + "</b> au <b>" + kendo.toString(fin, "dd/MM/yyyy") + "</b>");
        } else if (debut) {
            resultat.push("Période : à partir du <b>" + kendo.toString(debut, "dd/MM/yyyy") + "</b>");
        } else if (fin) {
            resultat.push("Période : jusqu'au <b>" + kendo.toString(fin, "dd/MM/yyyy") + "</b>");
        }
    } catch (ex) {
        // les fonctions de paramètres dépendent de l'écran : on n'explique pas plutôt que de bloquer
    }
    return resultat;
}

function fnListeVideExpliquer(grille, gridName) {
    if (!grille || !grille.dataSource || !grille.content) {
        return;
    }
    let contenu = grille.content;
    contenu.children(".gdm-liste-vide").remove();
    if (grille.dataSource.total() > 0 || grille.dataSource.view().length > 0) {
        return;
    }

    let principale = LISTE_VIDE_GRILLES_PRINCIPALES[gridName];
    let filtres = fnListeVideFiltresColonnes(grille);
    let criteres = fnListeVideCriteres(grille);
    if (!principale && filtres.length == 0) {
        // Sous-listes sans filtre de colonne : rien d'anormal à expliquer
        return;
    }

    let raisons = [];
    $.each(filtres, function (i, f) { raisons.push("Filtre de colonne : " + f); });
    $.each(criteres, function (i, c) { raisons.push(c); });
    if (principale && principale.societe && typeof currentUserProfile !== "undefined" && currentUserProfile
        && currentUserProfile.UserSocieteLoginLibelle) {
        raisons.push("Seuls les éléments de la société <b>" + fnListeVideEncode(currentUserProfile.UserSocieteLoginLibelle) + "</b> sont affichés");
    }

    let html = "<div class=\"gdm-liste-vide\" role=\"status\">";
    html += "<div class=\"gdm-liste-vide-titre\"><i class=\"fa fa-info-circle\"></i> Aucun"
        + (principale ? (principale.libelle == "affaire" || principale.libelle == "œuvre" ? "e " : " ") + principale.libelle : " élément")
        + " ne correspond.</div>";
    if (raisons.length > 0) {
        html += "<div class=\"gdm-liste-vide-sous-titre\">La liste est limitée par :</div><ul>";
        $.each(raisons, function (i, r) { html += "<li>" + r + "</li>"; });
        html += "</ul>";
    }
    html += "<div class=\"gdm-liste-vide-actions\">";
    if (filtres.length > 0) {
        html += "<button type=\"button\" class=\"btn btn-default btn-xs gdm-liste-vide-effacer\"><i class=\"fa fa-eraser\"></i> Effacer les filtres de colonnes</button> ";
    }
    if ($("#rgFenetre").length > 0 && typeof fnRechercheGlobaleOuvrirFenetre === "function") {
        html += "<button type=\"button\" class=\"btn btn-default btn-xs gdm-liste-vide-chercher\"><i class=\"fa fa-search\"></i> Chercher partout (Ctrl+K)</button>";
    }
    if (criteres.length > 0) {
        html += "<div class=\"gdm-liste-vide-astuce\">Astuce : modifiez le critère ou la période dans le bandeau de recherche au-dessus de la liste.</div>";
    }
    html += "</div></div>";

    let bloc = $(html);
    bloc.find(".gdm-liste-vide-effacer").on("click", function () {
        grille.dataSource.filter([]);
    });
    bloc.find(".gdm-liste-vide-chercher").on("click", function () {
        fnRechercheGlobaleOuvrirFenetre();
    });
    contenu.append(bloc);
}
