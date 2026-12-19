// Filtres enregistrés (favoris) sur les listes principales : bouton « Mes filtres » dans la barre
// d'outils de la grille. Un filtre mémorise les critères du bandeau de recherche, les filtres de
// colonnes et le tri. Stockage : navigateur, par utilisateur et par liste.

var FILTRES_ENREGISTRES_GRILLES = ["GridTalent", "GridAffaire", "GridOeuvre", "GridContractant", "GridMandat", "GridAgent", "GridEcheance"];
var FILTRES_ENREGISTRES_CRITERES = ["CritereFiltre", "CritereSelection", "CritereFacturation", "CritereDateStart", "CritereDateEnd",
    "CritereType", "CritereSousType", "CritereEtat"];

function fnFiltresCle(gridName) {
    let login = (typeof currentUserProfile !== "undefined" && currentUserProfile && currentUserProfile.UserLogin) || "?";
    return "GDM.FiltresEnregistres." + login + "." + gridName;
}

function fnFiltresLire(gridName) {
    try {
        let liste = JSON.parse(window.localStorage.getItem(fnFiltresCle(gridName)) || "[]");
        return $.isArray(liste) ? liste : [];
    } catch (e) {
        return [];
    }
}

function fnFiltresEcrire(gridName, liste) {
    try {
        window.localStorage.setItem(fnFiltresCle(gridName), JSON.stringify(liste));
        return true;
    } catch (e) {
        generateWithModal("Impossible d'enregistrer le filtre : le stockage du navigateur est indisponible.", "warning");
        return false;
    }
}

function fnFiltresCriteresEcran(gridName) {
    let vm = typeof getGridSearchViewModel === "function" ? getGridSearchViewModel(gridName) : null;
    let criteres = {};
    if (!vm) {
        return criteres;
    }
    $.each(FILTRES_ENREGISTRES_CRITERES, function (i, cle) {
        let valeur = vm.get ? vm.get(cle) : vm[cle];
        if (valeur !== undefined && valeur !== null && valeur !== "") {
            criteres[cle] = valeur instanceof Date ? { date: valeur.getTime() } : valeur;
        }
    });
    return criteres;
}

function fnFiltresEnregistrer(gridName) {
    let grille = $("#" + gridName).data("kendoGrid");
    if (!grille) {
        return;
    }
    let nom = window.prompt("Nom du filtre (ex. « Mes affaires en cours ») :", "");
    if (nom === null) {
        return;
    }
    nom = $.trim(nom);
    if (nom === "") {
        generateWithModal("Donnez un nom au filtre.", "warning");
        return;
    }
    let ds = grille.dataSource;
    let filtre = {
        nom: nom.substr(0, 60),
        criteres: fnFiltresCriteresEcran(gridName),
        filtre: ds.filter() || null,
        tri: ds.sort() || [],
        societe: typeof currentUserProfile !== "undefined" && currentUserProfile ? currentUserProfile.UserSocieteLoginCode : null,
        societeLibelle: typeof currentUserProfile !== "undefined" && currentUserProfile ? currentUserProfile.UserSocieteLoginLibelle : null
    };
    let liste = $.grep(fnFiltresLire(gridName), function (f) { return f.nom.toLowerCase() != filtre.nom.toLowerCase(); });
    liste.push(filtre);
    liste.sort(function (a, b) { return a.nom.localeCompare(b.nom, "fr"); });
    if (fnFiltresEcrire(gridName, liste.slice(0, 30))) {
        generateWithModal("Filtre « " + kendo.htmlEncode(filtre.nom) + " » enregistré.", "success");
    }
}

function fnFiltresDateRelue(valeur) {
    if (valeur && typeof valeur === "object" && valeur.date) {
        return new Date(valeur.date);
    }
    return valeur;
}

function fnFiltresAppliquer(gridName, index) {
    let filtre = fnFiltresLire(gridName)[index];
    let grille = $("#" + gridName).data("kendoGrid");
    if (!filtre || !grille) {
        return;
    }
    let vm = typeof getGridSearchViewModel === "function" ? getGridSearchViewModel(gridName) : null;
    if (vm && vm.set) {
        // Critères du bandeau : ceux du filtre, les autres sont vidés
        $.each(FILTRES_ENREGISTRES_CRITERES, function (i, cle) {
            if (vm.get(cle) === undefined) {
                return;
            }
            let valeur = filtre.criteres && filtre.criteres.hasOwnProperty(cle) ? fnFiltresDateRelue(filtre.criteres[cle]) : null;
            vm.set(cle, valeur);
        });
    }
    let ds = grille.dataSource;
    ds.query({
        filter: filtre.filtre || [],
        sort: filtre.tri || [],
        page: 1,
        pageSize: ds.pageSize()
    });
    let societe = typeof currentUserProfile !== "undefined" && currentUserProfile ? currentUserProfile.UserSocieteLoginCode : null;
    if (filtre.societe && societe && filtre.societe != societe) {
        generateWithModal("Ce filtre a été enregistré sur la société « " + kendo.htmlEncode(filtre.societeLibelle || filtre.societe)
            + " » : la liste affiche la société de connexion actuelle.", "warning");
    }
}

function fnFiltresSupprimer(gridName, index) {
    let liste = fnFiltresLire(gridName);
    let filtre = liste[index];
    if (!filtre || !window.confirm("Supprimer le filtre « " + filtre.nom + " » ?")) {
        return;
    }
    liste.splice(index, 1);
    fnFiltresEcrire(gridName, liste);
}

function fnFiltresMenu(gridName, bouton) {
    $(".gdm-filtres-menu").remove();
    let liste = fnFiltresLire(gridName);
    let html = "<div class=\"gdm-filtres-menu\" role=\"menu\">";
    if (liste.length == 0) {
        html += "<div class=\"gdm-filtres-vide\">Aucun filtre enregistré pour cette liste.</div>";
    }
    $.each(liste, function (i, f) {
        html += "<div class=\"gdm-filtres-item\" role=\"menuitem\" tabindex=\"0\" data-index=\"" + i + "\">"
            + "<i class=\"fa fa-star\"></i> " + kendo.htmlEncode(f.nom)
            + "<button type=\"button\" class=\"gdm-filtres-suppr\" title=\"Supprimer ce filtre\" data-index=\"" + i + "\">&times;</button></div>";
    });
    html += "<div class=\"gdm-filtres-sep\"></div>"
        + "<div class=\"gdm-filtres-item gdm-filtres-ajout\" role=\"menuitem\" tabindex=\"0\"><i class=\"fa fa-plus\"></i> Enregistrer le filtre actuel…</div>"
        + "</div>";
    let menu = $(html);
    let pos = bouton.offset();
    menu.css({ top: pos.top + bouton.outerHeight() + 2, left: Math.max(4, pos.left + bouton.outerWidth() - 260) });
    menu.on("click keydown", ".gdm-filtres-item", function (e) {
        if (e.type === "keydown" && e.key !== "Enter") {
            return;
        }
        if ($(e.target).hasClass("gdm-filtres-suppr")) {
            return;
        }
        menu.remove();
        if ($(this).hasClass("gdm-filtres-ajout")) {
            fnFiltresEnregistrer(gridName);
        } else {
            fnFiltresAppliquer(gridName, parseInt($(this).attr("data-index"), 10));
        }
    });
    menu.on("click", ".gdm-filtres-suppr", function (e) {
        e.stopPropagation();
        menu.remove();
        fnFiltresSupprimer(gridName, parseInt($(this).attr("data-index"), 10));
    });
    $(document.body).append(menu);
    menu.find(".gdm-filtres-item").first().trigger("focus");
}

// Ajoute le bouton « Mes filtres » dans la barre d'outils (appel depuis FnKendoGridDataBound)
function fnFiltresEnregistresInstaller(grille, gridName) {
    if ($.inArray(gridName, FILTRES_ENREGISTRES_GRILLES) < 0 || !grille || !grille.wrapper) {
        return;
    }
    let barre = grille.wrapper.children(".k-grid-toolbar").first();
    if (barre.length == 0 || barre.find(".gdm-filtres-bouton").length) {
        return;
    }
    let bouton = $("<button type=\"button\" class=\"k-button gdm-filtres-bouton\" title=\"Filtres enregistrés de cette liste\">"
        + "<i class=\"fa fa-star-o\"></i> Mes filtres <i class=\"fa fa-caret-down\"></i></button>");
    bouton.on("click", function (e) {
        e.preventDefault();
        e.stopPropagation();
        if ($(".gdm-filtres-menu").length) {
            $(".gdm-filtres-menu").remove();
            return;
        }
        fnFiltresMenu(gridName, bouton);
    });
    let droite = barre.children(".pull-right").first();
    if (droite.length) {
        droite.prepend(bouton);
    } else {
        barre.append(bouton);
    }
}

$(function () {
    $(document).on("mousedown", function (e) {
        if (!$(e.target).closest(".gdm-filtres-menu, .gdm-filtres-bouton").length) {
            $(".gdm-filtres-menu").remove();
        }
    });
    $(document).on("keydown", function (e) {
        if (e.key === "Escape") {
            $(".gdm-filtres-menu").remove();
        }
    });
});
