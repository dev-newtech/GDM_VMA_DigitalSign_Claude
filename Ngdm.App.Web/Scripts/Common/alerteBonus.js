//**********************************************************************************************************
// ************************            Cloche d'alertes du bandeau GDM             **************************
//**********************************************************************************************************
// Deux onglets, selon les droits de l'utilisateur (attributs data-bonus / data-echeance de #alerteBonusZone) :
//  « Bonus entrées » (ServiceAlerteBonus), à partir des clauses % Entrées en cours :
//   PAL : palier franchi, un montant reste à appeler (décompte / échéance à faire)
//   PRO : le prochain palier à montant fixe est bientôt atteint
//   CPT : clause sans compteur rattaché
//  « Échéances » (ServiceAlerteEcheance) : échéances certaines non facturées
//   RET : en retard ; AUJ : aujourd'hui ; SEM : dans les 7 jours ; BIE : plus tard (jusqu'au délai choisi)
// Le badge compte les alertes à traiter (PAL + CPT + échéances dans le délai) ; il passe au rouge
// s'il y a des échéances en retard. Rafraîchissement toutes les 10 minutes.
// Réglages (types affichés, délai, notifications) et alertes masquées : localStorage, propres au poste.

var alerteBonusClauseCible = null;   // clause à afficher dans l'écran Clauses après un clic sur une alerte
var alerteBonusDernierResultat = null;
var alerteEcheanceDernierResultat = null;
var alerteBonusFiltre = "ALL";
var alerteEcheanceFiltre = "ALL";
var alerteClocheOnglet = "BON";
var alerteClocheDroits = { bonus: false, echeance: false };
var alerteClocheReglages = null;
var ALERTE_BONUS_INTERVALLE_MS = 10 * 60 * 1000;
var ALERTE_CLOCHE_CLE_REGLAGES = "GDM.Cloche.Reglages";
var ALERTE_CLOCHE_CLE_MASQUEES = "GDM.Cloche.Masquees";
var ALERTE_CLOCHE_CLE_TOAST_JOUR = "GDM.Cloche.ToastEcheancesJour";

$(function () {
    // La cloche n'est rendue par le serveur que pour les utilisateurs autorisés
    if ($("#alerteBonusCloche").length == 0)
        return;
    // Pas de cloche dans les fenêtres GDM ouvertes en popup (?targetArea=...)
    if (window.location.href.indexOf("targetArea=") >= 0) {
        $("#alerteBonusZone").remove();
        return;
    }
    let zone = $("#alerteBonusZone");
    alerteClocheDroits.bonus = zone.attr("data-bonus") == "1";
    alerteClocheDroits.echeance = zone.attr("data-echeance") == "1";
    alerteClocheReglages = fnAlerteClocheLireReglages();
    alerteClocheOnglet = alerteClocheReglages.onglet;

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

//------------------------------------------- Réglages ----------------------------------------------------

function fnAlerteClocheLireJson(cle) {
    try {
        let valeur = window.localStorage.getItem(cle);
        return valeur ? JSON.parse(valeur) : null;
    } catch (e) {
        return null;
    }
}

function fnAlerteClocheEcrireJson(cle, valeur) {
    try {
        window.localStorage.setItem(cle, JSON.stringify(valeur));
    } catch (e) {
        // stockage indisponible (navigation privée...) : les réglages restent pour la session de la page
    }
}

function fnAlerteClocheLireReglages() {
    let lus = fnAlerteClocheLireJson(ALERTE_CLOCHE_CLE_REGLAGES) || {};
    let reglages = {
        bonus: lus.bonus !== false,
        echeance: lus.echeance !== false,
        delai: [7, 15, 30].indexOf(lus.delai) >= 0 ? lus.delai : 15,
        toast: lus.toast !== false,
        onglet: lus.onglet == "ECH" ? "ECH" : "BON"
    };
    return reglages;
}

function fnAlerteClocheEnregistrerReglages() {
    fnAlerteClocheEcrireJson(ALERTE_CLOCHE_CLE_REGLAGES, alerteClocheReglages);
}

function fnAlerteClocheBonusActif() {
    return alerteClocheDroits.bonus && alerteClocheReglages.bonus;
}

function fnAlerteClocheEcheanceActif() {
    return alerteClocheDroits.echeance && alerteClocheReglages.echeance;
}

function fnAlerteClocheBasculerReglages() {
    let bloc = $("#alerteClocheReglages");
    if (bloc.hasClass("hidden")) {
        $("#alerteReglageBonus").prop("checked", alerteClocheReglages.bonus);
        $("#alerteReglageEcheance").prop("checked", alerteClocheReglages.echeance);
        $("input[name='alerteReglageDelai'][value='" + alerteClocheReglages.delai + "']").prop("checked", true);
        $("#alerteReglageToast").prop("checked", alerteClocheReglages.toast);
        bloc.removeClass("hidden");
        $("#alerteClocheBoutonReglages").attr("aria-expanded", "true");
    } else {
        bloc.addClass("hidden");
        $("#alerteClocheBoutonReglages").attr("aria-expanded", "false");
    }
}

function fnAlerteClocheReglageModifie() {
    if ($("#alerteReglageBonus").length)
        alerteClocheReglages.bonus = $("#alerteReglageBonus").is(":checked");
    if ($("#alerteReglageEcheance").length)
        alerteClocheReglages.echeance = $("#alerteReglageEcheance").is(":checked");
    let delai = parseInt($("input[name='alerteReglageDelai']:checked").val(), 10);
    if ([7, 15, 30].indexOf(delai) >= 0)
        alerteClocheReglages.delai = delai;
    alerteClocheReglages.toast = $("#alerteReglageToast").is(":checked");
    fnAlerteClocheEnregistrerReglages();
    fnAlerteBonusCharger();
    fnAlerteBonusAfficherBadge();
    fnAlerteBonusAfficherListe();
}

//------------------------------------------- Alertes masquées ---------------------------------------------
// Une alerte masquée l'est jusqu'au lendemain (clé -> date AAAA-MM-JJ jusqu'à laquelle elle est masquée)

function fnAlerteClocheAujourdhui() {
    return kendo.toString(new Date(), "yyyy-MM-dd");
}

function fnAlerteClocheLireMasquees() {
    let masquees = fnAlerteClocheLireJson(ALERTE_CLOCHE_CLE_MASQUEES) || {};
    let aujourdhui = fnAlerteClocheAujourdhui();
    let valides = {};
    Object.keys(masquees).forEach(function (cle) {
        if (masquees[cle] >= aujourdhui)
            valides[cle] = masquees[cle];
    });
    return valides;
}

function fnAlerteClocheEstMasquee(cle) {
    return fnAlerteClocheLireMasquees().hasOwnProperty(cle);
}

function fnAlerteClocheMasquer(cle) {
    let masquees = fnAlerteClocheLireMasquees();
    masquees[cle] = fnAlerteClocheAujourdhui();
    fnAlerteClocheEcrireJson(ALERTE_CLOCHE_CLE_MASQUEES, masquees);
    fnAlerteBonusAfficherBadge();
    fnAlerteBonusAfficherListe();
}

function fnAlerteClocheReafficherMasquees() {
    fnAlerteClocheEcrireJson(ALERTE_CLOCHE_CLE_MASQUEES, {});
    fnAlerteBonusAfficherBadge();
    fnAlerteBonusAfficherListe();
}

function fnAlerteBonusCle(a) {
    return "B:" + a.CLAU_ID + ":" + a.TypeAlerte + ":" + (a.Palier || 0);
}

function fnAlerteEcheanceCle(a) {
    return "E:" + a.ECHE_ID;
}

//------------------------------------------- Chargement --------------------------------------------------

function fnAlerteBonusCharger() {
    if (fnAlerteClocheBonusActif()) {
        fnAlerteClocheAppel(urlAlerteBonusListe, "Alertes Bonus entrées", function (data) {
            let precedent = alerteBonusDernierResultat;
            alerteBonusDernierResultat = data;
            fnAlerteBonusAfficherBadge();
            fnAlerteBonusAfficherListe();
            if (precedent != null && data.NbPaliersFranchis > precedent.NbPaliersFranchis) {
                let nb = data.NbPaliersFranchis - precedent.NbPaliersFranchis;
                fnAlerteBonusToast('<b>Nouveau palier franchi</b><br>' + nb + ' nouvelle(s) alerte(s) Bonus entrées.');
            }
        });
    }
    if (fnAlerteClocheEcheanceActif() && typeof urlAlerteEcheanceListe !== "undefined") {
        fnAlerteClocheAppel(urlAlerteEcheanceListe, "Alertes échéances", function (data) {
            alerteEcheanceDernierResultat = data;
            fnAlerteBonusAfficherBadge();
            fnAlerteBonusAfficherListe();
            fnAlerteEcheanceToastDuJour();
        });
    }
    fnAlerteBonusAfficherBadge();
    fnAlerteBonusAfficherListe();
}

function fnAlerteClocheAppel(url, libelle, traiter) {
    $.ajax({
        url: url,
        type: "GET",
        cache: false,
        global: false, // pas de spinner / pas d'erreur bloquante pour un rafraîchissement de fond
        error: function (xhr) {
            console.warn(libelle + " : erreur " + xhr.status + " sur " + url);
        },
        success: function (response) {
            if (response == null || response.success != true || response.data == null) {
                console.warn(libelle + " : réponse inattendue", response);
                return;
            }
            traiter(response.data);
        }
    });
}

//------------------------------------------- Badge et panneau --------------------------------------------

function fnAlerteBonusVisibles() {
    let res = alerteBonusDernierResultat;
    if (!fnAlerteClocheBonusActif() || res == null)
        return [];
    let masquees = fnAlerteClocheLireMasquees();
    return (res.Alertes || []).filter(function (a) {
        return !masquees.hasOwnProperty(fnAlerteBonusCle(a));
    });
}

function fnAlerteEcheanceVisibles() {
    let res = alerteEcheanceDernierResultat;
    if (!fnAlerteClocheEcheanceActif() || res == null)
        return [];
    let masquees = fnAlerteClocheLireMasquees();
    let delai = alerteClocheReglages.delai;
    return (res.Alertes || []).filter(function (a) {
        return a.JoursRestants <= delai && !masquees.hasOwnProperty(fnAlerteEcheanceCle(a));
    });
}

function fnAlerteBonusAfficherBadge() {
    let nbBonus = fnAlerteBonusVisibles().filter(function (a) { return a.TypeAlerte != "PRO"; }).length;
    let echeances = fnAlerteEcheanceVisibles();
    let nbRetard = echeances.filter(function (a) { return a.Groupe == "RET"; }).length;
    let nb = nbBonus + echeances.length;
    let badge = $("#alerteBonusBadge");
    let cloche = $("#alerteBonusCloche");
    badge.toggleClass("ab-badge-retard", nbRetard > 0);
    if (nb > 0) {
        let details = [];
        if (nbBonus > 0)
            details.push(nbBonus + " Bonus entrées");
        if (echeances.length > 0)
            details.push(echeances.length + " échéance(s)" + (nbRetard > 0 ? " dont " + nbRetard + " en retard" : ""));
        badge.text(nb > 99 ? "99+" : nb).removeClass("hidden");
        cloche.attr("aria-label", "Alertes : " + nb + " à traiter").attr("title", "Alertes à traiter : " + details.join(", "));
    } else {
        badge.addClass("hidden");
        cloche.attr("aria-label", "Alertes : aucune").attr("title", "Aucune alerte");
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
    $("#alerteClocheReglages").addClass("hidden");
    $("#alerteClocheBoutonReglages").attr("aria-expanded", "false");
}

function fnAlerteClocheChoisirOnglet(onglet) {
    alerteClocheOnglet = onglet;
    alerteClocheReglages.onglet = onglet;
    fnAlerteClocheEnregistrerReglages();
    fnAlerteBonusAfficherListe();
}

function fnAlerteBonusFiltrer(filtre) {
    alerteBonusFiltre = filtre;
    fnAlerteBonusAfficherListe();
}

function fnAlerteEcheanceFiltrer(filtre) {
    alerteEcheanceFiltre = filtre;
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

function fnAlerteClocheHtmlChips(filtres, actif, fonction) {
    let html = "";
    filtres.forEach(function (f) {
        if (f.masquerSiVide && f.nb == 0)
            return;
        let classeActif = actif == f.code ? " ab-chip-actif" : "";
        html += '<button type="button" class="ab-chip ' + f.css + classeActif + '" aria-pressed="' + (actif == f.code) + '" onclick="' + fonction + '(\'' + f.code + '\')">'
            + f.libelle + ' (' + f.nb + ')</button>';
    });
    return html;
}

// Affiche l'onglet courant (onglets visibles seulement si les deux types d'alertes sont actifs)
function fnAlerteBonusAfficherListe() {
    if (alerteClocheReglages == null)
        return;
    let bonusActif = fnAlerteClocheBonusActif();
    let echeanceActif = fnAlerteClocheEcheanceActif();
    if (!bonusActif && echeanceActif)
        alerteClocheOnglet = "ECH";
    else if (bonusActif && !echeanceActif)
        alerteClocheOnglet = "BON";

    let onglets = $("#alerteClocheOnglets");
    if (bonusActif && echeanceActif) {
        let nbBonus = fnAlerteBonusVisibles().filter(function (a) { return a.TypeAlerte != "PRO"; }).length;
        let echeances = fnAlerteEcheanceVisibles();
        let retard = echeances.some(function (a) { return a.Groupe == "RET"; });
        let html = fnAlerteClocheHtmlOnglet("BON", "fa-line-chart", "Bonus entrées", nbBonus, false)
            + fnAlerteClocheHtmlOnglet("ECH", "fa-calendar", "Échéances", echeances.length, retard);
        onglets.html(html).removeClass("hidden");
    } else {
        onglets.addClass("hidden").empty();
    }

    if (!bonusActif && !echeanceActif) {
        $("#alerteBonusFiltres").empty();
        $("#alerteBonusListe").html('<div class="ab-vide">Toutes les alertes sont désactivées.<br>'
            + 'Réactivez-les avec le bouton <i class="fa fa-cog" aria-hidden="true"></i> Réglages.</div>');
        $("#alerteBonusDateCalcul").text("");
        return;
    }

    if (alerteClocheOnglet == "ECH")
        fnAlerteEcheanceAfficherListe();
    else
        fnAlerteBonusAfficherListeBonus();
}

function fnAlerteClocheHtmlOnglet(code, icone, libelle, nb, retard) {
    let actif = alerteClocheOnglet == code;
    return '<button type="button" role="tab" aria-selected="' + actif + '" class="ab-onglet' + (actif ? ' ab-onglet-actif' : '') + '"'
        + ' onclick="fnAlerteClocheChoisirOnglet(\'' + code + '\')">'
        + '<i class="fa ' + icone + '" aria-hidden="true"></i> ' + libelle
        + ' <span class="ab-onglet-nb' + (retard ? ' ab-onglet-nb-retard' : '') + '">' + nb + '</span></button>';
}

function fnAlerteClocheAfficherDate(res) {
    let dateCalcul = res && res.DateCalcul ? kendo.parseDate(res.DateCalcul) : null;
    $("#alerteBonusDateCalcul").text(dateCalcul ? "Mis à jour à " + kendo.toString(dateCalcul, "HH:mm") : "");
}

//------------------------------------------- Onglet Bonus entrées ----------------------------------------

function fnAlerteBonusAfficherListeBonus() {
    let res = alerteBonusDernierResultat;
    fnAlerteClocheAfficherDate(res);
    if (res == null) {
        $("#alerteBonusFiltres").empty();
        $("#alerteBonusListe").html('<div class="ab-vide">Chargement…</div>');
        return;
    }

    let alertes = fnAlerteBonusVisibles();
    let compter = function (type) { return alertes.filter(function (a) { return a.TypeAlerte == type; }).length; };

    // Filtres rapides
    $("#alerteBonusFiltres").html(fnAlerteClocheHtmlChips([
        { code: "ALL", libelle: "Toutes", nb: alertes.length, css: "ab-chip-all" },
        { code: "PAL", libelle: "Palier franchi", nb: compter("PAL"), css: "ab-chip-pal" },
        { code: "PRO", libelle: "Bientôt atteint", nb: compter("PRO"), css: "ab-chip-pro" },
        { code: "CPT", libelle: "Compteur manquant", nb: compter("CPT"), css: "ab-chip-cpt" }
    ], alerteBonusFiltre, "fnAlerteBonusFiltrer"));

    let visibles = alertes.filter(function (a) {
        return alerteBonusFiltre == "ALL" || a.TypeAlerte == alerteBonusFiltre;
    });

    if (visibles.length == 0) {
        $("#alerteBonusListe").html('<div class="ab-vide">Aucune alerte Bonus entrées.</div>');
    } else {
        let html = "";
        visibles.forEach(function (a) {
            html += fnAlerteBonusHtmlAlerte(a);
        });
        $("#alerteBonusListe").html(html);
    }
}

function fnAlerteBonusHtmlAlerte(a) {
    let typeCss, typeLibelle, icone, detail, montant = "", action;
    let compteur = a.CPTR_ID ? ' (compteur ' + fnAlerteBonusEncode(a.CPTR_ID) + ')' : '';

    switch (a.TypeAlerte) {
        case "PAL":
            typeCss = "ab-pal";
            typeLibelle = "Palier franchi";
            icone = "fa-line-chart";
            detail = 'Palier ' + a.Palier + (a.Seuil > 0 ? ' : seuil de <b>' + fnAlerteBonusNombre(a.Seuil) + '</b> entrées' : '')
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
        + '<div class="ab-actions"><button type="button" class="k-button ab-bouton" onclick="fnAlerteBonusOuvrirClause(' + a.CLAU_ID + ')">' + action + '</button>'
        + '<button type="button" class="ab-lien-sombre" onclick="fnAlerteClocheMasquer(\'' + fnAlerteBonusCle(a) + '\')">Masquer jusqu\'à demain</button></div>'
        + '</div></div>';
}

// Ouvre l'écran Clauses filtré sur la clause de l'alerte, puis son détail (compteur, décomptes).
function fnAlerteBonusOuvrirClause(idClause) {
    fnAlerteBonusFermerPanneau();
    let lienClauses = fnAlerteClocheLienMenu("Clauses");
    if (lienClauses.length == 0)
        return;
    // Le clic remet alerteBonusClauseCible à null (handler #navbar a) : on le positionne après
    lienClauses.trigger("click");
    alerteBonusClauseCible = { CLAU_ID: idClause };
}

function fnAlerteClocheLienMenu(libelle) {
    return $("#navbar a").filter(function () {
        return $(this).text().trim() == libelle;
    }).first();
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

//------------------------------------------- Onglet Échéances --------------------------------------------

var ALERTE_ECHEANCE_GROUPES = [
    { code: "RET", libelle: "En retard", css: "ab-chip-ret" },
    { code: "AUJ", libelle: "Aujourd'hui", css: "ab-chip-auj" },
    { code: "SEM", libelle: "7 prochains jours", css: "ab-chip-sem" },
    { code: "BIE", libelle: "Bientôt", css: "ab-chip-bie" }
];

function fnAlerteEcheanceAfficherListe() {
    let res = alerteEcheanceDernierResultat;
    fnAlerteClocheAfficherDate(res);
    if (res == null) {
        $("#alerteBonusFiltres").empty();
        $("#alerteBonusListe").html('<div class="ab-vide">Chargement…</div>');
        return;
    }

    let alertes = fnAlerteEcheanceVisibles();
    let chips = [{ code: "ALL", libelle: "Toutes", nb: alertes.length, css: "ab-chip-all" }];
    ALERTE_ECHEANCE_GROUPES.forEach(function (g) {
        chips.push({
            code: g.code, libelle: g.libelle, css: g.css, masquerSiVide: g.code == "BIE" && alerteClocheReglages.delai <= 7,
            nb: alertes.filter(function (a) { return a.Groupe == g.code; }).length
        });
    });
    $("#alerteBonusFiltres").html(fnAlerteClocheHtmlChips(chips, alerteEcheanceFiltre, "fnAlerteEcheanceFiltrer")
        + '<span class="ab-filtres-info">À facturer, échéance à ' + alerteClocheReglages.delai + ' jours maximum</span>');

    let html = "";
    ALERTE_ECHEANCE_GROUPES.forEach(function (g) {
        if (alerteEcheanceFiltre != "ALL" && alerteEcheanceFiltre != g.code)
            return;
        let groupe = alertes.filter(function (a) { return a.Groupe == g.code; });
        if (groupe.length == 0)
            return;
        html += '<div class="ab-groupe ab-groupe-' + g.code.toLowerCase() + '">' + g.libelle + ' (' + groupe.length + ')</div>';
        groupe.forEach(function (a) {
            html += fnAlerteEcheanceHtmlAlerte(a);
        });
    });
    $("#alerteBonusListe").html(html || '<div class="ab-vide">Aucune échéance à facturer dans les ' + alerteClocheReglages.delai + ' prochains jours.</div>');
}

function fnAlerteEcheanceHtmlAlerte(a) {
    let quand;
    if (a.JoursRestants < 0)
        quand = "En retard de " + (-a.JoursRestants) + " jour" + (a.JoursRestants < -1 ? "s" : "");
    else if (a.JoursRestants == 0)
        quand = "Aujourd'hui";
    else if (a.JoursRestants == 1)
        quand = "Demain";
    else
        quand = "Dans " + a.JoursRestants + " jours";

    let date = a.ECHE_DATE ? kendo.toString(kendo.parseDate(a.ECHE_DATE), "dd/MM/yyyy") : "";
    let aFacturer = [];
    if (a.CommissionAFacturer)
        aFacturer.push('<span class="ab-etiquette">Commission</span>');
    if (a.RemunerationAFacturer)
        aFacturer.push('<span class="ab-etiquette">Rémunération</span>');
    let rang = a.ECHE_RANG != null ? ' · Échéance n° ' + fnAlerteBonusEncode(a.ECHE_RANG) : '';

    return '<div class="ab-alerte ab-ech-' + a.Groupe.toLowerCase() + '">'
        + '<div class="ab-icone"><i class="fa ' + (a.Groupe == "RET" ? "fa-exclamation" : "fa-calendar") + '" aria-hidden="true"></i></div>'
        + '<div class="ab-corps">'
        + '<div class="ab-entete"><span>' + quand + '</span><span class="ab-affaire">Affaire ' + fnAlerteBonusEncode(a.AFFA_ID) + rang + '</span></div>'
        + '<div class="ab-titre">' + fnAlerteBonusEncode(a.TalentNom) + ' – ' + fnAlerteBonusEncode(a.OeuvreTitre) + '</div>'
        + '<div class="ab-detail">' + date + (a.ECHE_LIBE ? ' · ' + fnAlerteBonusEncode(a.ECHE_LIBE) : '') + '</div>'
        + '<div class="ab-montant">Montant : <b>' + fnAlerteBonusMontant(a.ECHE_MONT) + '</b>'
        + (aFacturer.length ? ' · à facturer : ' + aFacturer.join(' ') : '') + '</div>'
        + '<div class="ab-actions"><button type="button" class="k-button ab-bouton" onclick="fnAlerteEcheanceOuvrirAffaire(\'' + fnAlerteBonusEncode(a.AFFA_ID) + '\')">Voir l\'affaire</button>'
        + '<button type="button" class="ab-lien-sombre" onclick="fnAlerteClocheMasquer(\'' + fnAlerteEcheanceCle(a) + '\')">Masquer jusqu\'à demain</button></div>'
        + '</div></div>';
}

// Ouvre l'écran Affaires filtré sur l'affaire de l'échéance et la sélectionne (onglet Échéances de l'affaire)
function fnAlerteEcheanceOuvrirAffaire(idAffaire) {
    fnAlerteBonusFermerPanneau();
    let lienAffaires = fnAlerteClocheLienMenu("Affaires");
    if (lienAffaires.length == 0)
        return;
    let ancienneGrille = $("#affaireList .k-grid").get(0);
    lienAffaires.trigger("click");

    // L'écran est chargé en Ajax : attendre la nouvelle grille (10 s maximum)
    let essais = 0;
    let attente = setInterval(function () {
        essais++;
        let element = $("#affaireList .k-grid").get(0);
        let grille = element && element !== ancienneGrille ? $(element).data("kendoGrid") : null;
        if (grille == null) {
            if (essais >= 50)
                clearInterval(attente);
            return;
        }
        clearInterval(attente);
        // Le premier chargement de l'écran peut arriver après : ne sélectionner que la ligne de l'affaire
        let selectionner = function () {
            let ligne = grille.tbody.find("tr[data-uid]").filter(function () {
                let item = grille.dataItem(this);
                return item != null && String(item.AFFA_ID) == String(idAffaire);
            }).first();
            if (ligne.length == 0)
                return;
            grille.unbind("dataBound", selectionner);
            grille.select(ligne);
        };
        grille.bind("dataBound", selectionner);
        setTimeout(function () { grille.unbind("dataBound", selectionner); }, 30000);
        grille.dataSource.filter({ logic: "and", filters: [{ field: "AFFA_ID", operator: "eq", value: String(idAffaire) }] });
    }, 200);
}

//------------------------------------------- Notifications -----------------------------------------------

// Une notification par jour au plus, à la première lecture, s'il y a des échéances en retard ou du jour
function fnAlerteEcheanceToastDuJour() {
    let aujourdhui = fnAlerteClocheAujourdhui();
    let dejaAffiche = false;
    try {
        dejaAffiche = window.localStorage.getItem(ALERTE_CLOCHE_CLE_TOAST_JOUR) == aujourdhui;
    } catch (e) {
        dejaAffiche = alerteEcheanceToastAffiche;
    }
    if (dejaAffiche)
        return;
    let alertes = fnAlerteEcheanceVisibles();
    let nbRetard = alertes.filter(function (a) { return a.Groupe == "RET"; }).length;
    let nbJour = alertes.filter(function (a) { return a.Groupe == "AUJ"; }).length;
    if (nbRetard + nbJour == 0)
        return;
    let lignes = [];
    if (nbJour > 0)
        lignes.push(nbJour + " échéance(s) à facturer aujourd'hui");
    if (nbRetard > 0)
        lignes.push(nbRetard + " échéance(s) en retard");
    fnAlerteBonusToast('<b>Échéances à facturer</b><br>' + lignes.join('<br>'));
    alerteEcheanceToastAffiche = true;
    try {
        window.localStorage.setItem(ALERTE_CLOCHE_CLE_TOAST_JOUR, aujourdhui);
    } catch (e) {
        // stockage indisponible : alerteEcheanceToastAffiche évite de répéter dans la page
    }
}
var alerteEcheanceToastAffiche = false;

function fnAlerteBonusToast(html) {
    if (alerteClocheReglages != null && !alerteClocheReglages.toast)
        return;
    let toast = $("#alerteBonusToast");
    toast.find(".ab-toast-texte").html(html);
    toast.removeClass("hidden");
    setTimeout(function () { toast.addClass("hidden"); }, 8000);
}
