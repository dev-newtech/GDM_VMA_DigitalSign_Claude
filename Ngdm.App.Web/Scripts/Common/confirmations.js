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
    let controles = options.controles || [];
    let bloquants = $.grep(controles, function (c) { return c.Niveau == "bloquant"; }).length;
    let alertes = $.grep(controles, function (c) { return c.Niveau == "alerte"; }).length;
    if (controles.length > 0) {
        html += fnConfirmHtmlControles(controles, bloquants, alertes);
    }
    if (bloquants > 0) {
        html += "<div class=\"gdm-confirm-consequence gdm-confirm-bloque\">Édition impossible tant que les points en rouge ne sont pas corrigés.</div></div>";
        showDialogOk(html);
        return;
    }
    html += "<div class=\"gdm-confirm-consequence\">" + fnConfirmEncode(options.consequence || "Cette action est définitive.") + "</div>";
    html += "<div class=\"gdm-confirm-question\">" + (alertes > 0 ? "Continuer malgré les points signalés ?" : "Voulez-vous continuer ?") + "</div></div>";
    showDialogYesNo(html, function (reponse) {
        if (reponse === true && typeof callback === "function") {
            callback();
        }
    });
}

//------------------------------------- Contrôles avant facturation ------------------------------------------

function fnConfirmHtmlControles(controles, bloquants, alertes) {
    let titre = bloquants + alertes == 0 ? "Vérifications avant édition : tout est en ordre"
        : "Vérifications avant édition : " + (bloquants + alertes) + " point" + (bloquants + alertes > 1 ? "s" : "") + " à vérifier";
    let html = "<div class=\"gdm-controles\"><div class=\"gdm-controles-titre\">" + fnConfirmEncode(titre) + "</div><ul>";
    $.each(controles, function (i, c) {
        let icone = c.Niveau == "bloquant" ? "fa-times-circle" : c.Niveau == "alerte" ? "fa-exclamation-triangle" : "fa-check-circle";
        html += "<li class=\"gdm-controle-" + fnConfirmEncode(c.Niveau) + "\"><i class=\"fa " + icone + "\"></i> " + fnConfirmEncode(c.Libelle);
        if (c.Detail) {
            html += "<div class=\"gdm-controle-detail\">" + fnConfirmEncode(c.Detail);
            if (c.LienType && c.LienId) {
                html += " <a href=\"#\" class=\"gdm-controle-lien\" data-type=\"" + fnConfirmEncode(c.LienType) + "\" data-id=\"" + fnConfirmEncode(c.LienId) + "\">"
                    + fnConfirmEncode(c.LienLibelle || "Corriger") + "</a>";
            }
            html += "</div>";
        }
        html += "</li>";
    });
    return html + "</ul></div>";
}

// Lit les contrôles d'une facture puis appelle suite(controles) ; en cas d'échec, suite([]) (jamais bloquant)
function fnControlesFacture(url, idFacture, suite) {
    if (typeof url === "undefined" || !url || idFacture == null) {
        suite([]);
        return;
    }
    $.ajax({
        url: url,
        type: "GET",
        cache: false,
        global: false,
        data: { id: idFacture },
        success: function (reponse) {
            suite(reponse && reponse.success && reponse.data && reponse.data.Controles ? reponse.data.Controles : []);
        },
        error: function () {
            suite([]);
        }
    });
}

$(function () {
    // Lien « Ouvrir la fiche… » : ferme la boîte et les fenêtres, puis ouvre la fiche à corriger
    $(document).on("click", ".gdm-controle-lien", function (e) {
        e.preventDefault();
        let type = $(this).attr("data-type");
        let id = $(this).attr("data-id");
        let dialogue = $("div#divDialog").data("kendoDialog");
        if (dialogue) {
            dialogue.close();
        }
        if (typeof fnArianeRevenir === "function") {
            fnArianeRevenir(0);
        }
        setTimeout(function () {
            if (typeof fnRechercheGlobaleOuvrirElement === "function") {
                fnRechercheGlobaleOuvrirElement({ Type: type, Id: id, Ouvrable: true });
            }
        }, 500);
    });
});
