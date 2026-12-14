// Bouton "copier" affiché à droite dans les champs de saisie d'une zone.
// Usage : ajouterBoutonsCopier("#maZone", ["ID_CHAMP_A_EXCLURE"]);
// - Champs texte, zones de texte et numériques : icône copier à droite
//   (à gauche des flèches pour les numériques).
// - Listes déroulantes, dates, cases à cocher et champs exclus : pas d'icône.
// - L'icône n'apparaît qu'au survol du champ (ou quand il a le focus).
// - Peut être rappelée sans risque : un champ déjà équipé est ignoré.

var COPIER_ICONE = '<svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="9" y="9" width="12" height="12" rx="2"></rect><path d="M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1"></path></svg>';
var COPIER_ICONE_OK = '<svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M4 12l5 5L20 6"></path></svg>';

function ajouterBoutonsCopier(zone, exclusions) {
    let $zone = $(zone);
    if ($zone.length === 0) {
        return;
    }
    exclusions = exclusions || [];
    injecterStyleCopier();

    $zone.find("input, textarea").each(function () {
        let champ = $(this);
        let type = (this.type || "").toLowerCase();
        let role = (champ.attr("data-role") || "").toLowerCase();

        if (exclusions.indexOf(this.id) >= 0 || exclusions.indexOf(this.name) >= 0) {
            return;
        }
        if (["hidden", "checkbox", "radio", "button", "submit", "password", "file"].indexOf(type) >= 0) {
            return;
        }
        // Listes déroulantes : pas de copie
        if (champ.closest(".k-dropdown, .k-combobox, .k-multiselect, .k-autocomplete").length > 0) {
            return;
        }
        // Dates : pas de copie
        if (role === "datepicker" || role === "datetimepicker" || role === "timepicker" || champ.closest(".k-datepicker, .k-datetimepicker, .k-timepicker").length > 0) {
            return;
        }

        let conteneur = null;
        let lireValeur = null;

        if (role === "numerictextbox") {
            conteneur = champ.closest(".k-numeric-wrap");
            // Valeur telle qu'affichée (ex : "10,00")
            lireValeur = function () {
                let affiche = conteneur.find("input.k-formatted-value");
                return affiche.length > 0 ? affiche.val() : champ.val();
            };
        } else if (role !== "" || champ.hasClass("k-formatted-value") || this.style.display === "none") {
            // Autre widget Kendo, ou partie interne d'un widget déjà traité
            return;
        } else {
            // Champ texte simple : on l'entoure d'une zone positionnée
            if (champ.parent().hasClass("copier-zone")) {
                return;
            }
            let largeur = this.style.width || "100%";
            champ.wrap('<span class="copier-zone"></span>');
            conteneur = champ.parent();
            conteneur.css("width", largeur);
            champ.css("width", "100%");
            champ.addClass("copier-champ");
            if (this.tagName === "TEXTAREA") {
                conteneur.addClass("copier-zone-texte");
            }
            lireValeur = function () { return champ.val(); };
        }

        if (conteneur === null || conteneur.length === 0 || conteneur.children(".btn-copier").length > 0) {
            return;
        }

        // Pour les numériques, l'icône se place à gauche des flèches Kendo
        // (larges de 1.9em) : la largeur est gérée en CSS
        if (role !== "") {
            conteneur.addClass("copier-widget");
        }

        let bouton = $('<button type="button" class="btn-copier" tabindex="-1" title="Copier" aria-label="Copier"></button>');
        bouton.html(COPIER_ICONE);
        bouton.on("mousedown", function (e) { e.preventDefault(); });
        bouton.on("click", function (e) {
            e.preventDefault();
            e.stopPropagation();
            copierTexte(lireValeur() || "");
            bouton.addClass("copie-ok").html(COPIER_ICONE_OK);
            setTimeout(function () {
                bouton.removeClass("copie-ok").html(COPIER_ICONE);
            }, 1000);
        });
        conteneur.append(bouton);
    });
}

// Copie dans le presse-papier. Le site est en http (pas de contexte sécurisé),
// d'où la méthode via une zone de texte temporaire quand l'API moderne n'est pas disponible.
function copierTexte(texte) {
    if (navigator.clipboard && window.isSecureContext) {
        navigator.clipboard.writeText(texte).catch(function () { copierTexteAncien(texte); });
        return;
    }
    copierTexteAncien(texte);
}

function copierTexteAncien(texte) {
    let zone = document.createElement("textarea");
    zone.value = texte;
    zone.setAttribute("readonly", "");
    zone.style.position = "fixed";
    zone.style.top = "-1000px";
    zone.style.opacity = "0";
    document.body.appendChild(zone);
    zone.select();
    try {
        document.execCommand("copy");
    } catch (e) {
        console.log("Copie impossible", e);
    }
    document.body.removeChild(zone);
}

function injecterStyleCopier() {
    if (document.getElementById("style-copier-champ")) {
        return;
    }
    let css =
        ".copier-zone{position:relative;display:inline-block;vertical-align:top;max-width:100%}" +
        ".copier-zone > .copier-champ{padding-right:30px !important;box-sizing:border-box}" +
        ".copier-widget.k-numeric-wrap{position:relative;padding-right:calc(1.9em + 28px) !important}" +
        ".btn-copier{position:absolute;right:3px;top:50%;margin-top:-12px;width:24px;height:24px;padding:0;border:0;border-radius:3px;" +
        "background:transparent;color:#555;display:flex;align-items:center;justify-content:center;cursor:pointer;z-index:2;line-height:1;font-size:inherit}" +
        ".copier-widget > .btn-copier{right:calc(1.9em + 2px)}" +
        ".copier-zone-texte > .btn-copier{top:3px;margin-top:0}" +
        ".btn-copier:hover{background:#e3edf8;color:#2a63a8}" +
        ".btn-copier.copie-ok{color:#2e7d32}" +
        // Icône visible seulement au survol du champ (ou quand le champ a le focus)
        ".copier-zone > .btn-copier,.copier-widget > .btn-copier{opacity:0;visibility:hidden;transition:opacity .15s}" +
        ".copier-zone:hover > .btn-copier,.copier-widget:hover > .btn-copier," +
        ".copier-zone:focus-within > .btn-copier,.copier-widget:focus-within > .btn-copier," +
        ".btn-copier.copie-ok{opacity:1;visibility:visible}";
    let style = document.createElement("style");
    style.id = "style-copier-champ";
    style.appendChild(document.createTextNode(css));
    document.head.appendChild(style);
}
