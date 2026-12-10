//**********************************************************************************************************
// ************************    Cloche « Alertes Bonus entrées » du bandeau GDM     **************************
//**********************************************************************************************************
// Les alertes sont calculées côté serveur (ServiceAlerteBonus) à partir des clauses % Entrées en cours :
//   PAL : palier franchi, un montant reste à appeler (décompte / échéance à faire)
//   PRO : le prochain palier à montant fixe est bientôt atteint
//   CPT : clause sans compteur rattaché
// Le badge compte les alertes à traiter (PAL + CPT). Il est rafraîchi toutes les 10 minutes.

var alerteBonusClauseCible = null;   // clause à afficher dans l'écran Clauses après un clic sur une alerte
var alerteBonusDernierResultat = null;
var alerteBonusFiltre = "ALL";
var ALERTE_BONUS_INTERVALLE_MS = 10 * 60 * 1000;

$(function () {
    // La cloche n'est rendue par le serveur que pour les utilisateurs autorisés (droit 9 ou hyperviseur)
    if ($("#alerteBonusCloche").length == 0)
        return;
    // Pas de cloche dans les fenêtres GDM ouvertes en popup (?targetArea=...)
    if (window.location.href.indexOf("targetArea=") >= 0) {
        $("#alerteBonusZone").remove();
        return;
    }
    // Le panneau et le toast sont rattachés au body pour passer au-dessus du contenu (z-index du bandeau)
    $("#alerteBonusPanneau").appendTo("body");
    $("#alerteBonusToast").appendTo("body");

    $("#alerteBonusCloche").on("click", function (e) {
        e.preventDefault();
        e.stopPropagation();
        fnAlerteBonusBasculerPanneau();
    });
    $("#alerteBonusPanneau").on("click", function (e) {
        e.stopPropagation();
    });
    $(document).on("click", function () {
        fnAlerteBonusFermerPanneau();
    });
    $(document).on("keydown", function (e) {
        if (e.key === "Escape")
            fnAlerteBonusFermerPanneau();
    });
    // Un clic de l'utilisateur sur le menu principal annule le filtre posé par une alerte
    $(document).on("click", "#navbar a", function () {
        alerteBonusClauseCible = null;
    });

    fnAlerteBonusCharger();
    setInterval(fnAlerteBonusCharger, ALERTE_BONUS_INTERVALLE_MS);
});

function fnAlerteBonusCharger() {
    $.ajax({
        url: urlAlerteBonusListe,
        type: "GET",
        cache: false,
        global: false, // pas de spinner / pas d'erreur bloquante pour un rafraîchissement de fond
        error: function (xhr) {
            console.warn("Alertes Bonus entrées : erreur " + xhr.status + " sur " + urlAlerteBonusListe);
        },
        success: function (response) {
            if (response == null || response.success != true || response.data == null) {
                console.warn("Alertes Bonus entrées : réponse inattendue", response);
                return;
            }
            let precedent = alerteBonusDernierResultat;
            alerteBonusDernierResultat = response.data;
            fnAlerteBonusAfficherBadge();
            fnAlerteBonusAfficherListe();
            if (precedent != null && response.data.NbPaliersFranchis > precedent.NbPaliersFranchis) {
                fnAlerteBonusToast(response.data.NbPaliersFranchis - precedent.NbPaliersFranchis);
            }
        }
    });
}

function fnAlerteBonusAfficherBadge() {
    let res = alerteBonusDernierResultat;
    let badge = $("#alerteBonusBadge");
    let nb = res ? res.NbATraiter : 0;
    if (nb > 0) {
        badge.text(nb > 99 ? "99+" : nb).removeClass("hidden");
        $("#alerteBonusCloche").attr("aria-label", "Alertes Bonus entrées : " + nb + " à traiter")
            .attr("title", nb + " alerte(s) Bonus entrées à traiter");
    } else {
        badge.addClass("hidden");
        $("#alerteBonusCloche").attr("aria-label", "Alertes Bonus entrées : aucune")
            .attr("title", "Aucune alerte Bonus entrées");
    }
}

function fnAlerteBonusBasculerPanneau() {
    let panneau = $("#alerteBonusPanneau");
    if (panneau.hasClass("hidden")) {
        // Positionner le panneau sous la cloche, aligné à droite sur elle
        let cloche = document.getElementById("alerteBonusCloche").getBoundingClientRect();
        let droite = Math.max(12, window.innerWidth - cloche.right - 8);
        panneau.css({ top: (cloche.bottom + 6) + "px", right: droite + "px" });
        panneau.removeClass("hidden");
        $("#alerteBonusCloche").attr("aria-expanded", "true");
        fnAlerteBonusCharger();
    } else {
        fnAlerteBonusFermerPanneau();
    }
}

function fnAlerteBonusFermerPanneau() {
    $("#alerteBonusPanneau").addClass("hidden");
    $("#alerteBonusCloche").attr("aria-expanded", "false");
}

function fnAlerteBonusFiltrer(filtre) {
    alerteBonusFiltre = filtre;
    fnAlerteBonusAfficherListe();
}

function fnAlerteBonusEncode(valeur) {
    if (valeur == null)
        return "";
    return kendo.htmlEncode(String(valeur));
}

function fnAlerteBonusNombre(valeur) {
    if (valeur == null)
        return "";
    return kendo.toString(valeur, "n0");
}

function fnAlerteBonusMontant(valeur) {
    if (valeur == null)
        return "";
    return kendo.toString(valeur, "n2") + " €";
}

function fnAlerteBonusAfficherListe() {
    let res = alerteBonusDernierResultat;
    if (res == null)
        return;

    let alertes = res.Alertes || [];
    let nbTotal = alertes.length;

    // Filtres rapides
    let filtres = [
        { code: "ALL", libelle: "Toutes", nb: nbTotal, css: "ab-chip-all" },
        { code: "PAL", libelle: "Palier franchi", nb: res.NbPaliersFranchis, css: "ab-chip-pal" },
        { code: "PRO", libelle: "Bientôt atteint", nb: res.NbBientotAtteints, css: "ab-chip-pro" },
        { code: "CPT", libelle: "Compteur manquant", nb: res.NbCompteursManquants, css: "ab-chip-cpt" }
    ];
    let htmlFiltres = "";
    filtres.forEach(function (f) {
        let actif = alerteBonusFiltre == f.code ? " ab-chip-actif" : "";
        htmlFiltres += '<button type="button" class="ab-chip ' + f.css + actif + '" onclick="fnAlerteBonusFiltrer(\'' + f.code + '\')">'
            + f.libelle + ' (' + f.nb + ')</button>';
    });
    $("#alerteBonusFiltres").html(htmlFiltres);

    let visibles = alertes.filter(function (a) {
        return alerteBonusFiltre == "ALL" || a.TypeAlerte == alerteBonusFiltre;
    });

    if (visibles.length == 0) {
        $("#alerteBonusListe").html('<div class="ab-vide">Aucune alerte.</div>');
    } else {
        let html = "";
        visibles.forEach(function (a) {
            html += fnAlerteBonusHtmlAlerte(a);
        });
        $("#alerteBonusListe").html(html);
    }

    let dateCalcul = res.DateCalcul ? kendo.parseDate(res.DateCalcul) : null;
    $("#alerteBonusDateCalcul").text(dateCalcul ? "Mis à jour à " + kendo.toString(dateCalcul, "HH:mm") : "");
}

function fnAlerteBonusHtmlAlerte(a) {
    let typeCss, typeLibelle, icone, detail, montant = "", action;
    let compteur = a.CPTR_ID ? ' (compteur ' + fnAlerteBonusEncode(a.CPTR_ID) + ')' : '';

    switch (a.TypeAlerte) {
        case "PAL":
            typeCss = "ab-pal";
            typeLibelle = "Palier franchi";
            icone = "fa-line-chart";
            detail = 'Palier ' + a.Palier + (a.Seuil > 0 ? ' : au-delà de <b>' + fnAlerteBonusNombre(a.Seuil) + '</b> entrées' : '')
                + ' · cumul <b>' + fnAlerteBonusNombre(a.CumulEntrees) + '</b>' + compteur;
            montant = '<div class="ab-montant">Reste à appeler : <b>' + fnAlerteBonusMontant(a.Montant) + '</b></div>';
            action = "Voir la clause";
            break;
        case "PRO":
            typeCss = "ab-pro";
            typeLibelle = "Bientôt atteint";
            icone = "fa-clock-o";
            detail = fnAlerteBonusNombre(a.CumulEntrees) + ' / ' + fnAlerteBonusNombre(a.Seuil) + ' entrées (' + a.Pourcentage + ' %)' + compteur;
            montant = '<div class="ab-montant">Bonus du palier ' + a.Palier + ' : <b>' + fnAlerteBonusMontant(a.Montant) + '</b></div>'
                + '<div class="ab-progression"><div style="width:' + Math.min(100, a.Pourcentage) + '%"></div></div>';
            action = "Voir la clause";
            break;
        default:
            typeCss = "ab-cpt";
            typeLibelle = "Compteur manquant";
            icone = "fa-exclamation-triangle";
            detail = 'Clause « ' + fnAlerteBonusEncode(a.CLAU_DESI || "Bonus entrées") + ' » sans compteur rattaché : le bonus ne peut pas être calculé.';
            action = "Ouvrir la clause";
            break;
    }

    return '<div class="ab-alerte ' + typeCss + '">'
        + '<div class="ab-icone"><i class="fa ' + icone + '" aria-hidden="true"></i></div>'
        + '<div class="ab-corps">'
        + '<div class="ab-entete"><span>' + typeLibelle + '</span><span class="ab-affaire">Affaire ' + fnAlerteBonusEncode(a.AFFA_ID) + ' · Clause ' + fnAlerteBonusEncode(a.CLAU_ID) + '</span></div>'
        + '<div class="ab-titre">' + fnAlerteBonusEncode(a.TalentNom) + ' – ' + fnAlerteBonusEncode(a.OeuvreTitre) + '</div>'
        + '<div class="ab-detail">' + detail + '</div>'
        + montant
        + '<div class="ab-actions"><button type="button" class="k-button ab-bouton" onclick="fnAlerteBonusOuvrirClause(' + a.CLAU_ID + ')">' + action + '</button></div>'
        + '</div></div>';
}

// Ouvre l'écran Clauses filtré sur la clause de l'alerte, puis son détail (compteur, décomptes).
function fnAlerteBonusOuvrirClause(idClause) {
    fnAlerteBonusFermerPanneau();
    let lienClauses = $("#navbar a").filter(function () {
        return $(this).text().trim() == "Clauses";
    }).first();
    if (lienClauses.length == 0)
        return;
    // Le clic remet alerteBonusClauseCible à null (handler #navbar a) : on le positionne après
    lienClauses.trigger("click");
    alerteBonusClauseCible = { CLAU_ID: idClause };
}

// Appelé par JsParamsListRead_Clause_ListClause : critères de la liste principale des clauses
function fnAlerteBonusCritereListeClause(critereItem) {
    if (alerteBonusClauseCible == null)
        return critereItem;
    critereItem.CritereItemId = alerteBonusClauseCible.CLAU_ID;
    critereItem.CritereEtat = null;
    critereItem.CritereType = null;
    critereItem.CritereSousType = null;
    return critereItem;
}

// Appelé par fnSetClauseGrid (dataBound de GridClause) : sélectionne la clause et ouvre son détail
function fnAlerteBonusApresChargementClauses(grid) {
    if (alerteBonusClauseCible == null || grid == null)
        return;
    // Le filtre ne sert qu'à ce chargement : les recherches suivantes redeviennent normales
    alerteBonusClauseCible = null;
    let ligne = grid.tbody.find("tr:first");
    if (ligne.length == 0)
        return;
    grid.select(ligne);
    setTimeout(function () {
        if (typeof fnDetailDeLaClauseClause === "function")
            fnDetailDeLaClauseClause();
    }, 0);
}

function fnAlerteBonusToast(nb) {
    let toast = $("#alerteBonusToast");
    toast.find(".ab-toast-texte").html('<b>Nouveau palier franchi</b><br>' + nb + ' nouvelle(s) alerte(s) Bonus entrées.');
    toast.removeClass("hidden");
    setTimeout(function () { toast.addClass("hidden"); }, 8000);
}
