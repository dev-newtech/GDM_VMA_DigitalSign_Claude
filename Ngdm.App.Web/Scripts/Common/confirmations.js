// Confirmations avant les actions irréversibles (numérotation de facture, facturation globale,
// demande d'avoir / d'annulation, suppressions). Le bouton par défaut reste « Non ».

function fnConfirmEncode(valeur) {
    return $("<div>").text(valeur == null ? "" : String(valeur)).html();
}

function fnConfirmMontant(valeur) {
    if (valeur === null || valeur === undefined || valeur === "" || isNaN(Number(valeur))) {
        return null;
    }
    return kendo.toString(Number(valeur), "n2") + " €";
}

function fnConfirmDate(valeur) {
    if (!valeur) {
        return null;
    }
    let date = valeur instanceof Date ? valeur : kendo.parseDate(valeur);
    if (!date && typeof valeur === "string" && valeur.indexOf("/Date(") == 0) {
        date = new Date(parseInt(valeur.substr(6), 10));
    }
    return date ? kendo.toString(date, "dd/MM/yyyy") : null;
}

// options : { titre, lignes: [[libellé, valeur], ...], consequence }
// callback() n'est appelé que si l'utilisateur répond « Oui ».
function fnConfirmerIrreversible(options, callback) {
    options = options || {};
    let html = "<div class=\"gdm-confirm\">";
    html += "<div class=\"gdm-confirm-titre\"><i class=\"fa fa-exclamation-triangle\"></i> " + fnConfirmEncode(options.titre || "Confirmation") + "</div>";
    let lignes = $.grep(options.lignes || [], function (l) {
        return l && l[1] !== null && l[1] !== undefined && l[1] !== "";
    });
    if (lignes.length > 0) {
        html += "<table class=\"gdm-confirm-details\">";
        $.each(lignes, function (i, l) {
            html += "<tr><td>" + fnConfirmEncode(l[0]) + "</td><td><b>" + fnConfirmEncode(l[1]) + "</b></td></tr>";
        });
        html += "</table>";
    }
    html += "<div class=\"gdm-confirm-consequence\">" + fnConfirmEncode(options.consequence || "Cette action est définitive.") + "</div>";
    html += "<div class=\"gdm-confirm-question\">Voulez-vous continuer ?</div></div>";
    showDialogYesNo(html, function (reponse) {
        if (reponse === true && typeof callback === "function") {
            callback();
        }
    });
}
