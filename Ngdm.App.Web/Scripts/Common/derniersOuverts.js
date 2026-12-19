// Derniers ouverts : les 10 dernières fiches consultées (talents, affaires, œuvres), par utilisateur,
// mémorisées dans le navigateur. Affichées dans la fenêtre de recherche (Ctrl+K) quand le champ est vide.
// Enregistrement : sélection d'une ligne dans les listes principales (appel depuis FnKendoGridDataBound).

var DERNIERS_OUVERTS_MAX = 10;
var DERNIERS_OUVERTS_GRILLES = {
    GridTalent: {
        type: "TAL", champ: "TALE_ID",
        titre: function (d) { return $.trim((d.TALE_PSEU_PREN || d.TALE_PREN || "") + " " + (d.TALE_PSEU_NOM || d.TALE_NOM || "")); }
    },
    GridAffaire: {
        type: "AFF", champ: "AFFA_ID",
        titre: function (d) { return d.AFFA_LIBE || ""; }
    },
    GridOeuvre: {
        type: "OEU", champ: "OEUV_ID",
        titre: function (d) { return d.OEUV_TITR || ""; }
    }
};
var DERNIERS_OUVERTS_LIBELLES = { TAL: "Talent", AFF: "Affaire", OEU: "Œuvre" };

function fnDerniersOuvertsCle() {
    let login = (typeof currentUserProfile !== "undefined" && currentUserProfile && currentUserProfile.UserLogin) || "?";
    return "GDM.DerniersOuverts." + login;
}

function fnDerniersOuvertsLire() {
    try {
        let liste = JSON.parse(window.localStorage.getItem(fnDerniersOuvertsCle()) || "[]");
        return $.isArray(liste) ? liste : [];
    } catch (e) {
        return [];
    }
}

function fnDerniersOuvertsEcrire(liste) {
    try {
        window.localStorage.setItem(fnDerniersOuvertsCle(), JSON.stringify(liste));
    } catch (e) {
        // stockage indisponible (navigation privée…) : pas d'historique
    }
}

function fnDerniersOuvertsVider() {
    fnDerniersOuvertsEcrire([]);
}

function fnDerniersOuvertsAjouter(element) {
    if (!element || !element.Id) {
        return;
    }
    let liste = $.grep(fnDerniersOuvertsLire(), function (e) {
        return !(e.Type == element.Type && String(e.Id) == String(element.Id));
    });
    liste.unshift(element);
    fnDerniersOuvertsEcrire(liste.slice(0, DERNIERS_OUVERTS_MAX));
}

// Branche le suivi de la sélection sur les listes principales (une seule fois par grille)
function fnDerniersOuvertsSuivre(grille, gridName) {
    let config = DERNIERS_OUVERTS_GRILLES[gridName];
    if (!config || !grille || grille._derniersOuvertsSuivi) {
        return;
    }
    grille._derniersOuvertsSuivi = true;
    let minuterie = null;
    grille.bind("change", function () {
        // Petit délai : défiler au clavier dans la liste n'enregistre que la ligne où l'on s'arrête
        clearTimeout(minuterie);
        minuterie = setTimeout(function () {
            let ligne = grille.select();
            let donnees = ligne && ligne.length ? grille.dataItem(ligne.first()) : null;
            if (!donnees || donnees[config.champ] == null) {
                return;
            }
            let societe = donnees.SOCI_CODE
                || (typeof currentUserProfile !== "undefined" && currentUserProfile ? currentUserProfile.UserSocieteLoginCode : null);
            fnDerniersOuvertsAjouter({
                Type: config.type,
                Id: String(donnees[config.champ]),
                Titre: config.titre(donnees) || (DERNIERS_OUVERTS_LIBELLES[config.type] + " " + donnees[config.champ]),
                Detail: DERNIERS_OUVERTS_LIBELLES[config.type] + " n° " + donnees[config.champ],
                SocieteCode: config.type == "OEU" ? null : societe,
                SocieteLibelle: config.type == "OEU" ? null
                    : (societe && typeof currentUserProfile !== "undefined" && currentUserProfile && societe == currentUserProfile.UserSocieteLoginCode
                        ? currentUserProfile.UserSocieteLoginLibelle : societe),
                Date: Date.now()
            });
        }, 1200);
    });
}

// Éléments prêts pour la fenêtre de recherche (même forme que les résultats du serveur)
function fnDerniersOuvertsPourRecherche() {
    let societeCourante = typeof currentUserProfile !== "undefined" && currentUserProfile ? currentUserProfile.UserSocieteLoginCode : null;
    return $.map(fnDerniersOuvertsLire(), function (e) {
        return $.extend({}, e, {
            Ouvrable: e.Type == "OEU" || !e.SocieteCode || !societeCourante || e.SocieteCode == societeCourante,
            Statut: fnDerniersOuvertsQuand(e.Date)
        });
    });
}

function fnDerniersOuvertsQuand(date) {
    if (!date) {
        return null;
    }
    let minutes = Math.round((Date.now() - date) / 60000);
    if (minutes < 1) return "à l'instant";
    if (minutes < 60) return "il y a " + minutes + " min";
    let heures = Math.round(minutes / 60);
    if (heures < 24) return "il y a " + heures + " h";
    let jours = Math.round(heures / 24);
    return jours == 1 ? "hier" : "il y a " + jours + " j";
}
