//**********************************************************************************************************
// ************************        Recherche globale du bandeau (Ctrl+K)           **************************
//**********************************************************************************************************
// Cherche talents, affaires, œuvres et factures (RechercheGlobaleController / ServiceRechercheGlobale)
// dans toutes les sociétés autorisées, quel que soit le statut. Un clic ouvre l'écran correspondant
// filtré sur l'élément : les critères de l'écran (état, statut, dates) sont ignorés pour ce chargement
// (fnRechercheGlobaleCritere, appelée par listReadParams.js), puis la ligne est sélectionnée.
// Les éléments d'une autre société que celle de connexion sont affichés mais ne peuvent pas être ouverts.

var rechercheGlobaleCible = null;      // écran à ouvrir : { listMode, champ, id, expire }
var rechercheGlobaleResultat = null;
var rechercheGlobaleItems = [];        // éléments affichés, dans l'ordre (navigation au clavier)
var rechercheGlobaleIndex = -1;
var rechercheGlobaleMinuterie = null;
var rechercheGlobaleNumeroAppel = 0;
var RECHERCHE_GLOBALE_CLE_SOCIETES = "GDM.RechercheGlobale.ToutesSocietes";
var RECHERCHE_GLOBALE_DELAI_MS = 300;

// Écran ouvert pour chaque type de résultat (une facture ouvre son affaire)
var RECHERCHE_GLOBALE_ECRANS = {
    TAL: { menu: "Talents", conteneur: "#talentList", listMode: "ListTalent", champ: "TALE_ID", operateur: "startswith", libelle: "Talents" },
    AFF: { menu: "Affaires", conteneur: "#affaireList", listMode: "ListAffaire", champ: "AFFA_ID", operateur: "startswith", libelle: "Affaires" },
    OEU: { menu: "Oeuvres", conteneur: "#oeuvreList", listMode: "ListOeuvre", champ: "OEUV_ID", operateur: "startswith", libelle: "Œuvres" },
    FAC: { menu: "Affaires", conteneur: "#affaireList", listMode: "ListAffaire", champ: "AFFA_ID", operateur: "startswith", libelle: "Affaires" },
    // Utilisé par les liens « Corriger » des contrôles avant facturation (confirmations.js)
    CON: { menu: "Contractants", conteneur: "#contractantList", listMode: "ListContractant", champ: "CONT_ID", operateur: "startswith", libelle: "Contractants" }
};

var RECHERCHE_GLOBALE_GROUPES = [
    { cle: "Talents", type: "TAL", libelle: "Talents", icone: "fa-id-card" },
    { cle: "Affaires", type: "AFF", libelle: "Affaires", icone: "fa-window-restore" },
    { cle: "Oeuvres", type: "OEU", libelle: "Œuvres", icone: "fa-film" },
    { cle: "Factures", type: "FAC", libelle: "Factures", icone: "fa-file-text-o" }
];

$(function () {
    if ($("#rgBouton").length == 0)
        return;
    // Pas de recherche dans les fenêtres GDM ouvertes en popup (?targetArea=...)
    if (window.location.href.indexOf("targetArea=") >= 0) {
        $("#rgZone").remove();
        return;
    }
    $("#rgFenetre").appendTo("body");
    $("#rgToutesSocietes").prop("checked", fnRechercheGlobaleLireToutesSocietes());

    $("#rgBouton").on("click", function (e) {
        e.preventDefault();
        fnRechercheGlobaleOuvrirFenetre();
    });
    $("#rgFenetre").on("mousedown", function (e) {
        // Clic sur le fond grisé : fermer
        if (e.target === this)
            fnRechercheGlobaleFermer();
    });
    $("#rgTexte").on("input", function () {
        clearTimeout(rechercheGlobaleMinuterie);
        rechercheGlobaleMinuterie = setTimeout(fnRechercheGlobaleChercher, RECHERCHE_GLOBALE_DELAI_MS);
    });
    $("#rgTexte").on("keydown", fnRechercheGlobaleClavier);
    $("#rgToutesSocietes").on("change", function () {
        try {
            window.localStorage.setItem(RECHERCHE_GLOBALE_CLE_SOCIETES, this.checked ? "1" : "0");
        } catch (e) {
            // stockage indisponible : le choix reste valable jusqu'au rechargement de la page
        }
        fnRechercheGlobaleChercher();
        $("#rgTexte").trigger("focus");
    });
    $("#rgResultats").on("click", ".rg-item", function () {
        fnRechercheGlobaleOuvrirItem(parseInt($(this).attr("data-index"), 10));
    });
    $("#rgResultats").on("mousemove", ".rg-item", function () {
        fnRechercheGlobaleSelectionner(parseInt($(this).attr("data-index"), 10), false);
    });

    // Ctrl+K (ou Cmd+K) ouvre la recherche depuis n'importe quel écran
    $(document).on("keydown", function (e) {
        if ((e.ctrlKey || e.metaKey) && !e.altKey && !e.shiftKey && (e.key === "k" || e.key === "K")) {
            e.preventDefault();
            fnRechercheGlobaleOuvrirFenetre();
        }
    });
    // Un clic de l'utilisateur sur le menu principal annule l'ouverture en attente
    $(document).on("click", "#navbar a", function () {
        rechercheGlobaleCible = null;
    });
});

function fnRechercheGlobaleLireToutesSocietes() {
    try {
        return window.localStorage.getItem(RECHERCHE_GLOBALE_CLE_SOCIETES) !== "0";
    } catch (e) {
        return true;
    }
}

function fnRechercheGlobaleOuvrirFenetre() {
    let fenetre = $("#rgFenetre");
    if (fenetre.length == 0)
        return;
    fenetre.removeClass("hidden");
    $("#rgTexte").trigger("focus").trigger("select");
    if (rechercheGlobaleResultat == null)
        fnRechercheGlobaleAfficher();
}

function fnRechercheGlobaleFermer() {
    $("#rgFenetre").addClass("hidden");
}

//------------------------------------------- Appel serveur -----------------------------------------------

function fnRechercheGlobaleChercher() {
    let terme = $.trim($("#rgTexte").val());
    let numero = ++rechercheGlobaleNumeroAppel;
    if (terme.length < 2) {
        rechercheGlobaleResultat = null;
        $("#rgChargement").addClass("hidden");
        fnRechercheGlobaleAfficher();
        return;
    }
    $("#rgChargement").removeClass("hidden");
    $.ajax({
        url: urlRechercheGlobale,
        type: "GET",
        cache: false,
        global: false, // pas de spinner plein écran ni d'erreur bloquante pendant la frappe
        data: { terme: terme, toutesSocietes: $("#rgToutesSocietes").is(":checked") },
        error: function (xhr) {
            if (numero != rechercheGlobaleNumeroAppel)
                return;
            $("#rgChargement").addClass("hidden");
            rechercheGlobaleItems = [];
            $("#rgResultats").html('<div class="rg-vide rg-erreur">La recherche n\'a pas abouti (erreur ' + xhr.status + '). Réessayez dans un instant.</div>');
        },
        success: function (response) {
            // Une réponse plus ancienne que la dernière frappe est ignorée
            if (numero != rechercheGlobaleNumeroAppel)
                return;
            $("#rgChargement").addClass("hidden");
            if (response == null || response.success != true || response.data == null) {
                $("#rgResultats").html('<div class="rg-vide rg-erreur">Réponse inattendue du serveur.</div>');
                return;
            }
            rechercheGlobaleResultat = response.data;
            fnRechercheGlobaleAfficher();
        }
    });
}

//------------------------------------------- Affichage ---------------------------------------------------

function fnRechercheGlobaleEncode(valeur) {
    if (valeur == null)
        return "";
    return kendo.htmlEncode(String(valeur));
}

// Met en évidence les mots cherchés (sans tenir compte des accents ni de la casse)
function fnRechercheGlobaleSurligner(texte, terme) {
    let brut = texte == null ? "" : String(texte);
    let mots = $.trim(terme || "").split(/\s+/).filter(function (m) { return m.length > 0; });
    if (mots.length == 0)
        return fnRechercheGlobaleEncode(brut);
    let normal = fnRechercheGlobaleSansAccent(brut);
    let marques = new Array(brut.length).fill(false);
    mots.forEach(function (mot) {
        let cherche = fnRechercheGlobaleSansAccent(mot);
        let position = normal.indexOf(cherche);
        while (cherche.length > 0 && position >= 0) {
            for (let i = position; i < position + cherche.length && i < marques.length; i++)
                marques[i] = true;
            position = normal.indexOf(cherche, position + cherche.length);
        }
    });
    let html = "", ouvert = false;
    for (let i = 0; i < brut.length; i++) {
        if (marques[i] && !ouvert) { html += "<mark>"; ouvert = true; }
        if (!marques[i] && ouvert) { html += "</mark>"; ouvert = false; }
        html += fnRechercheGlobaleEncode(brut.charAt(i));
    }
    return html + (ouvert ? "</mark>" : "");
}

// Minuscules sans accents, en gardant la longueur du texte (pour surligner aux bonnes positions)
function fnRechercheGlobaleSansAccent(texte) {
    let resultat = "";
    let minuscule = String(texte).toLowerCase();
    for (let i = 0; i < minuscule.length; i++) {
        let c = minuscule.charAt(i);
        let sans = c.normalize ? c.normalize("NFD").replace(/[\u0300-\u036f]/g, "") : c;
        resultat += sans.length == 1 ? sans : c;
    }
    return resultat;
}

function fnRechercheGlobaleAfficher() {
    let res = rechercheGlobaleResultat;
    let terme = $.trim($("#rgTexte").val());
    rechercheGlobaleItems = [];
    rechercheGlobaleIndex = -1;

    if (res == null) {
        let aide = '<div class="rg-vide">Tapez au moins 2 caractères : nom ou prénom d\'un talent, '
            + 'n° ou désignation d\'affaire, titre d\'œuvre, n° de facture.</div>';
        // Champ vide : derniers éléments consultés (derniersOuverts.js)
        let recents = terme.length == 0 && typeof fnDerniersOuvertsPourRecherche === "function" ? fnDerniersOuvertsPourRecherche() : [];
        if (recents.length == 0) {
            $("#rgResultats").html(aide);
            return;
        }
        let societe = typeof currentUserProfile !== "undefined" && currentUserProfile ? currentUserProfile.UserSocieteLoginCode : null;
        let htmlRecents = '<div class="rg-groupe" role="presentation"><i class="fa fa-history" aria-hidden="true"></i> Derniers ouverts'
            + ' <button type="button" class="rg-lien rg-effacer-historique" onclick="event.stopPropagation(); fnDerniersOuvertsVider(); fnRechercheGlobaleAfficher(); $(\'#rgTexte\').trigger(\'focus\');">effacer</button></div>';
        recents.forEach(function (item) {
            let index = rechercheGlobaleItems.length;
            rechercheGlobaleItems.push(item);
            let groupe = RECHERCHE_GLOBALE_GROUPES.filter(function (g) { return g.type == item.Type; })[0] || RECHERCHE_GLOBALE_GROUPES[0];
            htmlRecents += fnRechercheGlobaleHtmlItem(item, index, groupe, "", societe);
        });
        $("#rgResultats").html(htmlRecents + aide);
        let premierRecent = rechercheGlobaleItems.findIndex(function (i) { return i.Ouvrable; });
        if (premierRecent >= 0)
            fnRechercheGlobaleSelectionner(premierRecent, false);
        return;
    }

    let html = "";
    RECHERCHE_GLOBALE_GROUPES.forEach(function (groupe) {
        let liste = res[groupe.cle] || [];
        if (liste.length == 0)
            return;
        html += '<div class="rg-groupe" role="presentation"><i class="fa ' + groupe.icone + '" aria-hidden="true"></i> '
            + groupe.libelle + ' <span class="rg-groupe-nb">' + liste.length + (liste.length >= 8 ? '+' : '') + '</span></div>';
        liste.forEach(function (item) {
            let index = rechercheGlobaleItems.length;
            rechercheGlobaleItems.push(item);
            html += fnRechercheGlobaleHtmlItem(item, index, groupe, terme, res.SocieteCourante);
        });
    });

    if (rechercheGlobaleItems.length == 0) {
        let conseil = $("#rgToutesSocietes").is(":checked") ? ""
            : '<br><button type="button" class="rg-lien" onclick="$(\'#rgToutesSocietes\').prop(\'checked\', true).trigger(\'change\')">Chercher dans toutes mes sociétés</button>';
        html = '<div class="rg-vide">Aucun résultat pour « ' + fnRechercheGlobaleEncode(terme) + ' ».' + conseil + '</div>';
    } else if (!res.FacturesAutorisees && /\d/.test(terme)) {
        html += '<div class="rg-note">Les factures ne sont cherchées qu\'avec le droit de consultation comptable.</div>';
    }
    $("#rgResultats").html(html);
    // Premier élément ouvrable présélectionné : Entrée l'ouvre directement
    let premier = rechercheGlobaleItems.findIndex(function (i) { return i.Ouvrable; });
    if (premier >= 0)
        fnRechercheGlobaleSelectionner(premier, false);
}

function fnRechercheGlobaleHtmlItem(item, index, groupe, terme, societeCourante) {
    let badges = "";
    if (item.Statut)
        badges += '<span class="rg-badge' + (item.StatutInactif ? ' rg-badge-inactif' : '') + '">' + fnRechercheGlobaleEncode(item.Statut) + '</span>';
    let autreSociete = item.SocieteCode && item.SocieteCode != societeCourante;
    if (autreSociete)
        badges += '<span class="rg-badge rg-badge-societe" title="Société ' + fnRechercheGlobaleEncode(item.SocieteCode) + '">'
            + fnRechercheGlobaleEncode(item.SocieteLibelle || item.SocieteCode) + '</span>';

    let note = "";
    if (!item.Ouvrable) {
        note = autreSociete
            ? '<div class="rg-item-note"><i class="fa fa-info-circle" aria-hidden="true"></i> Dans une autre société : '
              + '<button type="button" class="rg-lien" onclick="event.stopPropagation(); fnRechercheGlobaleChangerSociete()">changer de société</button> pour l\'ouvrir.</div>'
            : '<div class="rg-item-note"><i class="fa fa-info-circle" aria-hidden="true"></i> Facture sans affaire rattachée.</div>';
    }

    return '<div class="rg-item' + (item.Ouvrable ? '' : ' rg-item-ferme') + '" role="option" id="rgItem' + index + '" data-index="' + index + '" aria-selected="false"'
        + (item.Ouvrable ? '' : ' aria-disabled="true"') + '>'
        + '<i class="fa ' + groupe.icone + ' rg-item-icone" aria-hidden="true"></i>'
        + '<div class="rg-item-corps">'
        + '<div class="rg-item-titre">' + fnRechercheGlobaleSurligner(item.Titre, terme) + badges + '</div>'
        + '<div class="rg-item-detail">' + fnRechercheGlobaleSurligner(item.Detail, terme) + '</div>'
        + note
        + '</div>'
        + (item.Ouvrable ? '<span class="rg-item-action">Ouvrir <i class="fa fa-level-down fa-rotate-90" aria-hidden="true"></i></span>' : '')
        + '</div>';
}

function fnRechercheGlobaleSelectionner(index, defiler) {
    if (index < 0 || index >= rechercheGlobaleItems.length)
        return;
    rechercheGlobaleIndex = index;
    $("#rgResultats .rg-item").removeClass("rg-item-actif").attr("aria-selected", "false");
    let ligne = $("#rgItem" + index).addClass("rg-item-actif").attr("aria-selected", "true");
    $("#rgTexte").attr("aria-activedescendant", "rgItem" + index);
    if (defiler && ligne.length)
        ligne.get(0).scrollIntoView({ block: "nearest" });
}

function fnRechercheGlobaleClavier(e) {
    let nb = rechercheGlobaleItems.length;
    switch (e.key) {
        case "ArrowDown":
            e.preventDefault();
            if (nb > 0)
                fnRechercheGlobaleSelectionner((rechercheGlobaleIndex + 1) % nb, true);
            break;
        case "ArrowUp":
            e.preventDefault();
            if (nb > 0)
                fnRechercheGlobaleSelectionner((rechercheGlobaleIndex - 1 + nb) % nb, true);
            break;
        case "Enter":
            e.preventDefault();
            // Entrée juste après la frappe : lancer la recherche sans attendre le délai
            if (rechercheGlobaleMinuterie && $.trim($("#rgTexte").val()) != (rechercheGlobaleResultat ? rechercheGlobaleResultat.Terme : "")) {
                clearTimeout(rechercheGlobaleMinuterie);
                fnRechercheGlobaleChercher();
                return;
            }
            fnRechercheGlobaleOuvrirItem(rechercheGlobaleIndex);
            break;
        case "Escape":
            e.preventDefault();
            fnRechercheGlobaleFermer();
            break;
    }
}

function fnRechercheGlobaleChangerSociete() {
    let formulaire = document.getElementById("LogOutForm");
    if (formulaire && window.confirm("Pour ouvrir cet élément, il faut vous reconnecter sur sa société.\nVous allez être déconnecté(e). Continuer ?"))
        formulaire.submit();
}

//------------------------------------------- Ouverture de l'écran -----------------------------------------

function fnRechercheGlobaleNormaliser(texte) {
    return fnRechercheGlobaleSansAccent($.trim(texte || "")).replace(/œ/g, "oe");
}

function fnRechercheGlobaleLienMenu(libelle) {
    let cherche = fnRechercheGlobaleNormaliser(libelle);
    return $("#navbar a").filter(function () {
        return fnRechercheGlobaleNormaliser($(this).text()) == cherche;
    }).first();
}

function fnRechercheGlobaleOuvrirItem(index) {
    fnRechercheGlobaleOuvrirElement(rechercheGlobaleItems[index]);
}

// item : { Type: TAL|AFF|OEU|FAC|CON, Id, AFFA_ID (factures), Ouvrable }
function fnRechercheGlobaleOuvrirElement(item) {
    if (item == null || !item.Ouvrable)
        return;
    let ecran = RECHERCHE_GLOBALE_ECRANS[item.Type];
    let id = item.Type == "FAC" ? item.AFFA_ID : item.Id;
    if (ecran == null || !id)
        return;

    let lien = fnRechercheGlobaleLienMenu(ecran.menu);
    if (lien.length == 0) {
        if ($("#rgFenetre").hasClass("hidden"))
            generateWithModal("Vous n'avez pas accès à l'écran " + ecran.libelle + ".", "warning");
        else
            $("#rgResultats").prepend('<div class="rg-vide rg-erreur">Vous n\'avez pas accès à l\'écran ' + ecran.libelle + '.</div>');
        return;
    }
    fnRechercheGlobaleFermer();

    let ancienneGrille = $(ecran.conteneur + " .k-grid").get(0);
    // Le clic remet rechercheGlobaleCible à null (handler #navbar a) : on la positionne après
    lien.trigger("click");
    let cible = { listMode: ecran.listMode, champ: ecran.champ, id: String(id), expire: Date.now() + 30000 };
    rechercheGlobaleCible = cible;

    // L'écran est chargé en Ajax : attendre la nouvelle grille (15 s maximum)
    let essais = 0;
    let attente = setInterval(function () {
        essais++;
        if (rechercheGlobaleCible !== cible) {
            clearInterval(attente);
            return;
        }
        let element = $(ecran.conteneur + " .k-grid").get(0);
        let grille = element && element !== ancienneGrille ? $(element).data("kendoGrid") : null;
        if (grille == null) {
            if (essais >= 75) {
                clearInterval(attente);
                rechercheGlobaleCible = null;
            }
            return;
        }
        clearInterval(attente);
        fnRechercheGlobaleFiltrerGrille(grille, ecran, cible);
    }, 200);
}

function fnRechercheGlobaleFiltrerGrille(grille, ecran, cible) {
    // Sélectionne la ligne de l'élément dès qu'elle apparaît, puis rend aux critères de l'écran leur effet
    let selectionner = function () {
        let ligne = grille.tbody.find("tr[data-uid]").filter(function () {
            let item = grille.dataItem(this);
            return item != null && String(item[ecran.champ]) == cible.id;
        }).first();
        if (ligne.length == 0)
            return;
        grille.unbind("dataBound", selectionner);
        if (rechercheGlobaleCible === cible)
            rechercheGlobaleCible = null;
        grille.select(ligne);
        ligne.get(0).scrollIntoView({ block: "nearest" });
    };
    grille.bind("dataBound", selectionner);
    setTimeout(function () {
        grille.unbind("dataBound", selectionner);
        if (rechercheGlobaleCible === cible)
            rechercheGlobaleCible = null;
    }, 30000);

    // Filtre posé après le premier chargement de l'écran (ou au bout de 2,5 s s'il n'arrive pas),
    // pour que la réponse du chargement initial ne remplace pas la liste filtrée
    let filtreApplique = false;
    let appliquer = function () {
        if (filtreApplique || rechercheGlobaleCible !== cible)
            return;
        filtreApplique = true;
        grille.dataSource.filter({ logic: "and", filters: [{ field: ecran.champ, operator: ecran.operateur, value: cible.id }] });
    };
    grille.one("dataBound", function () { setTimeout(appliquer, 0); });
    setTimeout(appliquer, 2500);
}

// Appelée par listReadParams.js (listes Talents, Œuvres, Affaires) : pendant l'ouverture depuis la recherche,
// les critères de l'écran sont ignorés pour que l'élément soit trouvé quel que soit son statut
function fnRechercheGlobaleCritere(listMode, critereItem) {
    let cible = rechercheGlobaleCible;
    if (cible == null || cible.listMode != listMode)
        return critereItem;
    if (Date.now() > cible.expire) {
        rechercheGlobaleCible = null;
        return critereItem;
    }
    critereItem.CritereFiltre = null;
    critereItem.CritereSelection = null;
    critereItem.CritereFacturation = null;
    critereItem.CritereItemCode = null;
    return critereItem;
}
