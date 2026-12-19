// Bulles d'aide métier : une icône « ? » à côté des libellés techniques et une info-bulle
// sur les boutons de facturation. Textes validés par VMA ; pour en ajouter, compléter les
// deux dictionnaires ci-dessous (clé = libellé sans accent, en minuscules, sans « : »).

var AIDE_METIER_LIBELLES = {
    "date d'exigibilite": "Date à partir de laquelle la somme est due et peut être facturée.",
    "date d'exigibilie": "Date à partir de laquelle la somme est due et peut être facturée.",
    "facture/appel d'echeance": "Facture : le talent facture lui-même. Appel d'échéance (AE) : on appelle la somme auprès du payeur pour le compte du talent.",
    "mode de commissionnement": "Comment la commission de l'agence est calculée : pourcentage du montant ou montant fixe.",
    "tiers payeur": "Organisme qui paie à la place du client (ex. SACD). La facture lui est adressée.",
    "contractant tiers payeur sacd (generation automatique des echeances)": "Si coché, les échéances sont générées automatiquement à partir des relevés SACD.",
    "nombre de rappel": "Nombre de relances déjà envoyées pour cette facture, et date de la dernière.",
    "date de rappel": "Nombre de relances déjà envoyées pour cette facture, et date de la dernière.",
    "type terminaison": "Une affaire terminée n'accepte plus de nouvelle échéance. Le type indique comment elle s'est terminée.",
    "cause terminaison": "Une affaire terminée n'accepte plus de nouvelle échéance. Le type indique comment elle s'est terminée.",
    "date terminaison": "Une affaire terminée n'accepte plus de nouvelle échéance. Le type indique comment elle s'est terminée.",
    "modele de mandat": "Modèle de contrat utilisé pour générer le mandat du talent."
};

// Boutons de barre d'outils (attribut btn-action-id)
var AIDE_METIER_BOUTONS = {
    FactDemandeFacturation: "Crée la demande de facture (ou d'avoir) pour l'échéance sélectionnée.",
    FactImpression: "1re impression : attribue le numéro définitif de la facture. Ensuite : réimpression.",
    FactDuplicata: "Réimprime une facture déjà numérotée avec la mention « Duplicata ».",
    FactRevision: "Modifie une facture déjà émise en passant par un avoir.",
    FactReprise: "Reprend une facture existante (saisie manuelle ou ancienne facture) dans GDM.",
    FactNDA: "Édite la note de droits d'auteur du talent pour cette facture."
};

function fnAideMetierCle(texte) {
    let t = (texte || "").toLowerCase().replace(/\s+/g, " ").trim().replace(/[\s:*]+$/, "");
    if (t.normalize) {
        t = t.normalize("NFD").replace(/[\u0300-\u036f]/g, "");
    }
    return t.replace(/[’`]/g, "'");
}

function fnAideMetierAppliquer(racine) {
    let zone = $(racine || document);
    zone.find("label").not("[data-aide-metier]").each(function () {
        let label = $(this);
        label.attr("data-aide-metier", "1");
        let texte = AIDE_METIER_LIBELLES[fnAideMetierCle(label.text())];
        if (!texte) {
            return;
        }
        $("<i class=\"fa fa-question-circle gdm-aide\" tabindex=\"0\" role=\"img\"></i>")
            .attr("aria-label", texte)
            .attr("data-aide", texte)
            .appendTo(label);
    });
    $.each(AIDE_METIER_BOUTONS, function (action, texte) {
        zone.find("button[btn-action-id='" + action + "']").each(function () {
            let bouton = $(this);
            if (!bouton.attr("title")) {
                bouton.attr("title", texte);
            }
        });
    });
}

var aideMetierMinuteur = null;
function fnAideMetierPlanifier() {
    if (aideMetierMinuteur) {
        clearTimeout(aideMetierMinuteur);
    }
    aideMetierMinuteur = setTimeout(function () {
        aideMetierMinuteur = null;
        try {
            fnAideMetierAppliquer(document);
        } catch (ex) {
            // l'aide ne doit jamais gêner l'écran
        }
    }, 150);
}

$(function () {
    fnAideMetierPlanifier();
    // Les écrans sont chargés en Ajax : on repasse après chaque chargement
    $(document).ajaxComplete(fnAideMetierPlanifier);
    if (window.kendo && $.fn.kendoTooltip) {
        $(document.body).kendoTooltip({
            filter: ".gdm-aide",
            position: "top",
            width: 280,
            content: function (e) {
                return $("<div>").text($(e.target).attr("data-aide")).html();
            }
        });
    }
});
