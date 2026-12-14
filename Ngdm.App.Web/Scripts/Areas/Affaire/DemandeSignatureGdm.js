// ***********************************************************************************************
// Fenêtre « Nouvelle demande de signature » d'un contrat d'affaire.
//
// 1. Le bandeau de la GED (iframe NbcGed) envoie un postMessage « artged:nouvelle-demande-signature »
//    avec l'id du document et le code de l'affaire.
// 2. La GDM lit les signataires préremplis (talent ou ayants droit si décédé, contractant courant,
//    agent(s) courant(s)) via AffaireSignatureController, qui relaie vers DigitalSign.
// 3. Onglet « Signataires » : l'utilisateur valide, réordonne, complète les e-mails manquants (Suivant).
// 4. Onglet « Page à signer » : aperçu du document et choix de la page (dernière par défaut), puis Envoyer.
//    La demande est créée dans DigitalSign, qui envoie le lien au premier signataire.
// ***********************************************************************************************

var demandeSignatureGdm = (function () {

    const TYPE_LABELS = {
        "talent": "Talent",
        "contractant": "Contractant",
        "agent": "Agent",
        "ayant-droit": "Ayant droit"
    };
    // Types qu'on peut remplacer par un autre via la liste déroulante
    const CHANGEABLE = ["contractant", "agent"];
    const EMAIL_RE = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    const MSG_OPEN = "artged:nouvelle-demande-signature";
    const MSG_CREATED = "artged:demande-signature-creee";
    // Bouton « Envoyer » désactivé : passer à true pour réactiver l'envoi de la demande
    const ENVOI_ACTIF = false;

    const CSS = [
        "#divDemandeSignatureGdm .dsg{font-size:13px;display:flex;flex-direction:column;gap:10px;}",
        "#divDemandeSignatureGdm .dsg-muted{color:#6b7785;font-weight:normal;}",
        "#divDemandeSignatureGdm .dsg-doc{font-size:14px;}",
        "#divDemandeSignatureGdm .dsg-info{background:#fff6e0;border:1px solid #f0d48a;border-radius:4px;padding:6px 10px;}",
        "#divDemandeSignatureGdm .dsg-title{font-weight:bold;margin-top:4px;}",
        "#divDemandeSignatureGdm .dsg-empty{color:#6b7785;font-style:italic;}",
        "#divDemandeSignatureGdm .dsg-list{list-style:none;margin:0;padding:0;border:1px solid #dde4ec;border-radius:6px;}",
        "#divDemandeSignatureGdm .dsg-row{display:flex;align-items:center;gap:10px;padding:8px 10px;border-bottom:1px solid #dde4ec;}",
        "#divDemandeSignatureGdm .dsg-row:last-child{border-bottom:0;}",
        "#divDemandeSignatureGdm .dsg-num{width:24px;height:24px;border-radius:50%;background:#1a5d96;color:#fff;display:flex;align-items:center;justify-content:center;font-weight:bold;flex-shrink:0;}",
        "#divDemandeSignatureGdm .dsg-type{width:80px;flex-shrink:0;color:#4f5d6b;}",
        "#divDemandeSignatureGdm .dsg-who{width:220px;flex-shrink:0;display:flex;align-items:center;gap:4px;min-width:0;}",
        "#divDemandeSignatureGdm .dsg-who .k-combobox{flex:1;min-width:0;}",
        "#divDemandeSignatureGdm .dsg-name{font-weight:bold;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}",
        "#divDemandeSignatureGdm .dsg-mail{flex:1;display:flex;align-items:center;gap:6px;min-width:0;}",
        "#divDemandeSignatureGdm .dsg-mail-text{white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}",
        "#divDemandeSignatureGdm .dsg-missing{color:#c0392b;font-style:italic;}",
        "#divDemandeSignatureGdm .dsg-email{flex:1;min-width:0;}",
        "#divDemandeSignatureGdm .dsg-icon{border:0;background:none;color:#1a5d96;cursor:pointer;padding:2px 5px;border-radius:3px;}",
        "#divDemandeSignatureGdm .dsg-icon:hover{background:#e6eef6;}",
        "#divDemandeSignatureGdm .dsg-ok{color:#1e7d32;}",
        "#divDemandeSignatureGdm .dsg-ko{color:#c0392b;}",
        "#divDemandeSignatureGdm .dsg-modified{font-size:11px;color:#b26a00;white-space:nowrap;}",
        "#divDemandeSignatureGdm .dsg-invalid{border-color:#c0392b !important;background:#fdecea !important;}",
        "#divDemandeSignatureGdm .dsg-actions{display:flex;gap:4px;flex-shrink:0;}",
        "#divDemandeSignatureGdm .dsg-form{display:flex;flex-direction:column;gap:4px;}",
        "#divDemandeSignatureGdm .dsg-form select{width:160px;}",
        "#divDemandeSignatureGdm .dsg-form textarea{width:100%;}",
        "#divDemandeSignatureGdm .dsg-footer{display:flex;justify-content:space-between;border-top:1px solid #dde4ec;padding-top:10px;}",
        "#divDemandeSignatureGdm .dsg-tabs{display:flex;border-bottom:2px solid #dde4ec;}",
        "#divDemandeSignatureGdm .dsg-tab{border:0;background:none;padding:6px 14px;margin-bottom:-2px;border-bottom:2px solid transparent;color:#6b7785;cursor:pointer;font-weight:bold;}",
        "#divDemandeSignatureGdm .dsg-tab.dsg-active{color:#1a5d96;border-bottom-color:#1a5d96;}",
        "#divDemandeSignatureGdm .dsg-tab .dsg-step{display:inline-block;width:20px;height:20px;line-height:20px;border-radius:50%;background:#c5d0db;color:#fff;text-align:center;margin-right:6px;font-size:11px;}",
        "#divDemandeSignatureGdm .dsg-tab.dsg-active .dsg-step{background:#1a5d96;}",
        "#divDemandeSignatureGdm .dsg-pagebar{display:flex;align-items:center;gap:8px;flex-wrap:wrap;}",
        "#divDemandeSignatureGdm .dsg-pagebar .k-dropdown{width:200px;}",
        "#divDemandeSignatureGdm .dsg-hint{font-size:12px;}",
        "#divDemandeSignatureGdm .dsg-preview{position:relative;background:#eef2f6;border:1px solid #dde4ec;border-radius:6px;height:60vh;overflow:auto;text-align:center;padding:10px;}",
        "#divDemandeSignatureGdm .dsg-preview img{max-width:100%;max-height:100%;box-shadow:0 1px 4px rgba(0,0,0,.25);background:#fff;}",
        "#divDemandeSignatureGdm .dsg-preview-msg{position:absolute;top:45%;left:0;right:0;color:#6b7785;}"
    ].join("\n");

    let state = null;          // { idDocument, documentName, totalPages, codeAffaire, page, message, step, rows: [] }
    let $win = null;           // conteneur de la fenêtre Kendo
    let sourceWindow = null;   // fenêtre (iframe GED) à prévenir après création

    function urlBase() {
        return typeof urlAffaireSignature !== "undefined" ? urlAffaireSignature : "/Affaire/AffaireSignature/";
    }

    function esc(value) {
        return $("<div>").text(value == null ? "" : String(value)).html();
    }

    function gedOrigin() {
        try {
            return new URL(urlGedPrefix, window.location.href).origin;
        } catch (e) {
            return null;
        }
    }

    // ------------------------------------------------------------------ Ouverture
    function open(idDocument, codeAffaire, fromWindow) {
        idDocument = parseInt(idDocument, 10);
        if (!idDocument) {
            generateWithModal("Document inconnu : impossible de créer la demande.", "error");
            return;
        }
        sourceWindow = fromWindow || null;
        ShowSpinner();
        $.get({
            url: urlBase() + "Prefill",
            data: { idDocument: idDocument, codeAffaire: codeAffaire || null },
            cache: false,
            success: function (response) {
                HideSpinner();
                if (!response || !response.success) {
                    generateWithModal((response && response.message) || "Erreur DigitalSign.", "error");
                    return;
                }
                let data = response.data || {};
                if (data.demandeEnCoursId) {
                    generateWithModal("Une demande de signature est déjà en cours pour ce document (n° "
                        + data.demandeEnCoursId + ").", "warning");
                    return;
                }
                state = {
                    idDocument: idDocument,
                    documentName: data.documentName || "",
                    totalPages: data.totalPages || 0,
                    codeAffaire: data.codeAffaire,
                    talentDecede: !!data.talentDecede,
                    page: data.totalPages || 0, // dernière page par défaut
                    message: "",
                    step: 1,
                    rows: (data.signataires || []).map(function (s) {
                        return {
                            type: s.type,
                            gdmId: s.gdmId,
                            fullName: s.fullName,
                            email: s.email || "",
                            emailFromGdm: !!s.emailFromGdm,
                            gdmEmail: s.email || "",
                            editEmail: !EMAIL_RE.test(s.email || ""),
                            emailDraft: s.email || ""
                        };
                    })
                };
                showWindow();
            },
            error: function () {
                HideSpinner();
                generateWithModal("Impossible de joindre le serveur GDM.", "error");
            }
        });
    }

    function showWindow() {
        if ($win == null) {
            $("<style id='styleDemandeSignatureGdm'></style>").text(CSS).appendTo("head");
            $win = $("<div id='divDemandeSignatureGdm'></div>").appendTo("body");
            $win.kendoWindow({
                title: "Nouvelle demande de signature",
                modal: true,
                draggable: true,
                resizable: false,
                width: 860,
                maxHeight: "90vh",
                visible: false,
                close: function () { kendo.destroy($win.children()); }
            });
        }
        render();
        $win.data("kendoWindow").center().open();
    }

    function close() {
        if ($win) $win.data("kendoWindow").close();
    }

    // ------------------------------------------------------------------ Affichage
    function render() {
        kendo.destroy($win.children()); // listes déroulantes, pas la fenêtre
        let html = [];
        html.push("<div class='dsg'>");
        html.push("<div class='dsg-doc'><i class='fa fa-file-pdf-o'></i> <b>" + esc(state.documentName) + "</b>"
            + (state.codeAffaire ? " <span class='dsg-muted'>· Affaire " + esc(state.codeAffaire) + "</span>" : "")
            + "</div>");
        html.push("<div class='dsg-tabs'>"
            + "<button type='button' class='dsg-tab" + (state.step === 1 ? " dsg-active" : "") + "' data-step='1'><span class='dsg-step'>1</span>Signataires</button>"
            + "<button type='button' class='dsg-tab" + (state.step === 2 ? " dsg-active" : "") + "' data-step='2'><span class='dsg-step'>2</span>Page à signer</button>"
            + "</div>");
        if (state.step === 2) {
            renderPage(html);
        } else {
            renderSignataires(html);
        }
        html.push("</div>");
        $win.html(html.join(""));

        if (state.step === 2) {
            initPage();
        } else {
            $win.find(".dsg-combo").each(function () { initCombo($(this)); });
            bindEvents();
        }
        $win.find(".dsg-tab").on("click", function () { goTo(parseInt($(this).attr("data-step"), 10)); });
        $win.find(".dsg-cancel").on("click", close);
        if (state.focus != null) {
            $win.find(".dsg-row[data-index='" + state.focus + "'] .dsg-email").focus();
            state.focus = null;
        }
    }

    // Onglet 1 : signataires et message
    function renderSignataires(html) {
        if (state.talentDecede) {
            html.push("<div class='dsg-info'>Le talent est décédé : ses ayants droit signent à sa place.</div>");
        }
        html.push("<div class='dsg-title'>Signataires <span class='dsg-muted'>(dans l'ordre de signature)</span></div>");
        if (state.rows.length === 0) {
            html.push("<div class='dsg-empty'>Aucun signataire trouvé dans l'affaire. Ajoutez-en un ci-dessous.</div>");
        }
        html.push("<ol class='dsg-list'>");
        state.rows.forEach(function (row, i) {
            html.push("<li class='dsg-row' data-index='" + i + "'>");
            html.push("<span class='dsg-num'>" + (i + 1) + "</span>");
            // Une ligne : type · prénom nom · ✉ e-mail · ✎ · ↑ ↓ 🗑
            html.push("<span class='dsg-type'>" + esc(TYPE_LABELS[row.type] || row.type) + "</span>");
            html.push("<span class='dsg-who'>");
            if (row.isNew || row.editName) {
                html.push("<input class='dsg-combo' data-index='" + i + "' />");
                if (!row.isNew)
                    html.push("<button type='button' class='dsg-icon dsg-ko dsg-name-cancel' title='Annuler'><i class='fa fa-times'></i></button>");
            } else {
                html.push("<span class='dsg-name' title='" + esc(row.fullName) + "'>" + esc(row.fullName) + "</span>");
                if (CHANGEABLE.indexOf(row.type) >= 0)
                    html.push("<button type='button' class='dsg-icon dsg-name-edit' title='Changer de "
                        + esc((TYPE_LABELS[row.type] || "").toLowerCase()) + "'><i class='fa fa-caret-down'></i></button>");
            }
            html.push("</span>");
            html.push("<span class='dsg-mail'><i class='fa fa-envelope-o dsg-muted'></i>");
            if (row.editEmail) {
                // Saisie : validée par ✓ / Entrée, annulée par ✕ / Échap (s'il y avait une adresse avant)
                html.push("<input type='email' class='k-textbox dsg-email" + (EMAIL_RE.test(row.emailDraft) ? "" : " dsg-invalid")
                    + "' placeholder='" + (row.email ? "" : "E-mail manquant : à saisir")
                    + "' value='" + esc(row.emailDraft) + "' />");
                html.push("<button type='button' class='dsg-icon dsg-ok dsg-email-ok' title='Valider'><i class='fa fa-check'></i></button>");
                if (EMAIL_RE.test(row.email))
                    html.push("<button type='button' class='dsg-icon dsg-ko dsg-email-cancel' title='Annuler'><i class='fa fa-times'></i></button>");
            } else {
                // L'e-mail s'affiche en texte ; le stylo permet de le modifier (la GDM est mise à jour à l'envoi)
                html.push("<span class='dsg-mail-text' title='" + esc(row.email) + "'>" + esc(row.email) + "</span>");
                html.push("<button type='button' class='dsg-icon dsg-email-edit' title=\"Modifier l'e-mail\"><i class='fa fa-pencil'></i></button>");
                html.push(modifiedLabel(row));
            }
            html.push("</span>");
            html.push("<div class='dsg-actions'>");
            html.push("<button type='button' class='k-button dsg-up' title='Monter' " + (i === 0 ? "disabled" : "") + "><i class='fa fa-arrow-up'></i></button>");
            html.push("<button type='button' class='k-button dsg-down' title='Descendre' " + (i === state.rows.length - 1 ? "disabled" : "") + "><i class='fa fa-arrow-down'></i></button>");
            html.push("<button type='button' class='k-button dsg-remove' title='Retirer'><i class='fa fa-trash'></i></button>");
            html.push("</div></li>");
        });
        html.push("</ol>");

        html.push("<div class='dsg-add'><select class='dsg-add-type'>");
        addableTypes().forEach(function (t) {
            html.push("<option value='" + t + "'>" + TYPE_LABELS[t] + "</option>");
        });
        html.push("</select> <button type='button' class='k-button dsg-add-btn'><i class='fa fa-plus'></i> Ajouter un signataire</button></div>");

        html.push("<div class='dsg-form'><label>Message aux signataires (facultatif)</label>"
            + "<textarea class='k-textbox dsg-message' rows='2' maxlength='2000'>" + esc(state.message) + "</textarea></div>");

        html.push("<div class='dsg-footer'><button type='button' class='k-button dsg-cancel'>Annuler</button>"
            + "<button type='button' class='k-button k-primary dsg-next'>Suivant <i class='fa fa-arrow-right'></i></button></div>");
    }

    // Onglet 2 : aperçu du document et choix de la page à signer
    function renderPage(html) {
        if (!state.totalPages) {
            html.push("<div class='dsg-info'>Le fichier PDF du document est introuvable : impossible de choisir la page.</div>");
        } else {
            html.push("<div class='dsg-pagebar'><label>Page à signer</label>"
                + "<button type='button' class='k-button dsg-prev-page' title='Page précédente'><i class='fa fa-chevron-left'></i></button>"
                + "<select class='dsg-page'>");
            for (let p = 1; p <= state.totalPages; p++) {
                html.push("<option value='" + p + "'" + (p === state.page ? " selected" : "") + ">Page " + p + " / " + state.totalPages
                    + (p === state.totalPages ? " (dernière)" : "") + "</option>");
            }
            html.push("</select>"
                + "<button type='button' class='k-button dsg-next-page' title='Page suivante'><i class='fa fa-chevron-right'></i></button>"
                + "<span class='dsg-muted dsg-hint'>Les signatures sont placées 1 cm sous la dernière ligne de cette page ; une page est ajoutée après elle si elle est pleine.</span>"
                + "</div>");
            html.push("<div class='dsg-preview'><span class='dsg-preview-msg'>Chargement de l'aperçu…</span><img alt='' /></div>");
        }
        html.push("<div class='dsg-footer'><button type='button' class='k-button dsg-back'><i class='fa fa-arrow-left'></i> Précédent</button>"
            + "<span><button type='button' class='k-button dsg-cancel'>Annuler</button> "
            + "<button type='button' class='k-button k-primary dsg-send" + (ENVOI_ACTIF ? "" : " k-state-disabled") + "'"
            + (ENVOI_ACTIF ? "" : " disabled title='Envoi désactivé'") + ">Envoyer <i class='fa fa-paper-plane'></i></button></span></div>");
    }

    function initPage() {
        $win.find(".dsg-back").on("click", function () { goTo(1); });
        if (ENVOI_ACTIF) $win.find(".dsg-send").on("click", send);
        if (!state.totalPages) return;
        let list = $win.find(".dsg-page").kendoDropDownList({
            change: function () { showPage(parseInt(this.value(), 10)); }
        }).data("kendoDropDownList");
        $win.find(".dsg-prev-page").on("click", function () { showPage(state.page - 1); list.value(state.page); });
        $win.find(".dsg-next-page").on("click", function () { showPage(state.page + 1); list.value(state.page); });
        $win.find(".dsg-preview img").on("load", function () {
            $win.find(".dsg-preview-msg").hide();
            $(this).show();
        }).on("error", function () {
            $(this).hide();
            $win.find(".dsg-preview-msg").text("Aperçu indisponible pour cette page.").show();
        });
        showPage(state.page);
    }

    // Change la page choisie et son aperçu, sans redessiner la fenêtre
    function showPage(page) {
        page = Math.max(1, Math.min(state.totalPages, page || state.totalPages));
        state.page = page;
        $win.find(".dsg-prev-page").prop("disabled", page <= 1);
        $win.find(".dsg-next-page").prop("disabled", page >= state.totalPages);
        let $img = $win.find(".dsg-preview img").hide();
        $win.find(".dsg-preview-msg").text("Chargement de l'aperçu…").show();
        $win.find(".dsg-preview").scrollTop(0);
        $img.attr("src", urlBase() + "Apercu?idDocument=" + encodeURIComponent(state.idDocument) + "&page=" + page);
    }

    // Passage d'un onglet à l'autre : l'onglet 2 demande des signataires complets
    function goTo(step) {
        if (step === state.step) return;
        if (step === 2) {
            let error = validateSignataires();
            if (error) {
                generateWithModal(error, "error");
                return;
            }
        }
        state.step = step;
        render();
        $win.data("kendoWindow").center();
    }

    function toItem(s) {
        return { key: s.type + ":" + s.gdmId, fullName: s.fullName, email: s.email || "", gdmId: s.gdmId, type: s.type, emailFromGdm: !!s.emailFromGdm };
    }

    function initCombo($input) {
        let index = parseInt($input.attr("data-index"), 10);
        let row = state.rows[index];
        let current = row.gdmId ? [{ key: row.type + ":" + row.gdmId, fullName: row.fullName, email: row.email, gdmId: row.gdmId, type: row.type }] : [];
        let loaded = false;
        let combo = $input.kendoComboBox({
            dataTextField: "fullName",
            dataValueField: "key",
            filter: "contains",
            minLength: 1,
            autoBind: false,
            height: 260,
            placeholder: row.type === "ayant-droit"
                ? "Choisir un ayant droit du talent…"
                : "Choisir ou rechercher un " + (TYPE_LABELS[row.type] || "").toLowerCase() + "…",
            noDataTemplate: row.type === "ayant-droit" ? "Aucun ayant droit pour ce talent." : "Aucun résultat.",
            template: "<div>#: fullName #</div><div class='dsg-muted' style='font-size:11px'>#: email || 'sans e-mail' #</div>",
            dataSource: {
                serverFiltering: true,
                transport: {
                    read: function (options) {
                        // Sans texte saisi : la liste de l'entité (ayants droit : ceux du talent de l'affaire)
                        let filter = options.data && options.data.filter && options.data.filter.filters
                            && options.data.filter.filters[0];
                        let term = filter ? filter.value : "";
                        $.get({
                            url: urlBase() + "Search",
                            data: { type: row.type, term: term, codeAffaire: state.codeAffaire },
                            cache: false,
                            success: function (response) {
                                let list = ((response && response.success && response.data) || []).map(toItem);
                                // Garder la personne actuelle dans la liste pour ne pas perdre la sélection
                                if (!term && current.length && !list.some(function (x) { return x.key === current[0].key; }))
                                    list.unshift(current[0]);
                                options.success(list);
                            },
                            error: function () { options.success(current); }
                        });
                    }
                }
            },
            open: function () {
                // Ligne nouvelle : Kendo charge la liste tout seul ; sinon la personne actuelle
                // est déjà dans la liste et il faut demander le reste explicitement
                if (!loaded && current.length) {
                    loaded = true;
                    let self = this;
                    this.dataSource.read().then(function () {
                        if (current.length) self.value(current[0].key);
                    });
                }
            },
            change: function () {
                let item = this.dataItem();
                if (!item) {
                    this.value(row.gdmId ? row.type + ":" + row.gdmId : "");
                    return;
                }
                row.gdmId = item.gdmId;
                row.fullName = item.fullName;
                row.email = item.email || "";
                row.emailFromGdm = !!item.email;
                row.gdmEmail = item.email || "";
                row.emailDraft = row.email;
                row.editEmail = !EMAIL_RE.test(row.email);
                row.isNew = false;
                row.editName = false;
                render();
            }
        }).data("kendoComboBox");
        if (current.length) {
            combo.dataSource.data(current);
            combo.value(current[0].key);
        }
        // Liste ouverte d'office quand on vient d'ajouter la ligne ou de cliquer sur ▾
        if (row.openList) {
            row.openList = false;
            setTimeout(function () { combo.open(); }, 0);
        }
    }

    function bindEvents() {
        $win.find(".dsg-up").on("click", function () { move(rowIndex(this), -1); });
        $win.find(".dsg-down").on("click", function () { move(rowIndex(this), 1); });
        $win.find(".dsg-remove").on("click", function () {
            state.rows.splice(rowIndex(this), 1);
            render();
        });
        $win.find(".dsg-name-edit").on("click", function () {
            state.rows[rowIndex(this)].editName = true;
            state.rows[rowIndex(this)].openList = true;
            render();
        });
        $win.find(".dsg-name-cancel").on("click", function () {
            state.rows[rowIndex(this)].editName = false;
            render();
        });
        $win.find(".dsg-email-edit").on("click", function () {
            let i = rowIndex(this);
            state.rows[i].editEmail = true;
            state.rows[i].emailDraft = state.rows[i].email;
            state.focus = i;
            render();
        });
        $win.find(".dsg-email").on("input", function () {
            let row = state.rows[rowIndex(this)];
            row.emailDraft = $(this).val().trim();
            $(this).toggleClass("dsg-invalid", !EMAIL_RE.test(row.emailDraft));
        }).on("keydown", function (e) {
            if (e.key === "Enter") { e.preventDefault(); commitEmail(rowIndex(this)); }
            else if (e.key === "Escape") { e.preventDefault(); e.stopPropagation(); cancelEmail(rowIndex(this)); }
        });
        $win.find(".dsg-email-ok").on("click", function () { commitEmail(rowIndex(this)); });
        $win.find(".dsg-email-cancel").on("click", function () { cancelEmail(rowIndex(this)); });
        $win.find(".dsg-add-btn").on("click", function () {
            let type = $win.find(".dsg-add-type").val();
            // Les agents restent en dernier : un nouveau signataire non-agent s'insère avant eux
            let row = { type: type, gdmId: 0, fullName: "", email: "", emailFromGdm: false, gdmEmail: "", isNew: true, editEmail: true, emailDraft: "", openList: true };
            let firstAgent = state.rows.findIndex(function (r) { return r.type === "agent"; });
            if (type !== "agent" && firstAgent >= 0) state.rows.splice(firstAgent, 0, row);
            else state.rows.push(row);
            render();
        });
        $win.find(".dsg-message").on("input", function () { state.message = $(this).val(); });
        $win.find(".dsg-next").on("click", function () { goTo(2); });
    }

    function commitEmail(i) {
        let row = state.rows[i];
        if (!EMAIL_RE.test(row.emailDraft || "")) {
            $win.find(".dsg-row[data-index='" + i + "'] .dsg-email").addClass("dsg-invalid").focus();
            return;
        }
        row.email = row.emailDraft;
        row.editEmail = false;
        render();
    }

    function cancelEmail(i) {
        let row = state.rows[i];
        if (!EMAIL_RE.test(row.email)) return; // rien à quoi revenir : la saisie reste ouverte
        row.emailDraft = row.email;
        row.editEmail = false;
        render();
    }

    // Petit rappel quand l'e-mail diffère de celui de la GDM
    function modifiedLabel(row) {
        if (!row.gdmEmail || row.email === row.gdmEmail) return "";
        return "<span class='dsg-modified' title='Ancien e-mail GDM, remplacé à l’envoi : " + esc(row.gdmEmail) + "'>modifié</span>";
    }

    // Talent vivant : on peut ajouter un talent, pas d'ayant droit ; talent décédé : l'inverse
    function addableTypes() {
        return state.talentDecede
            ? ["contractant", "agent", "ayant-droit"]
            : ["talent", "contractant", "agent"];
    }

    function rowIndex(button) {
        return parseInt($(button).closest(".dsg-row").attr("data-index"), 10);
    }

    function move(i, delta) {
        let j = i + delta;
        if (j < 0 || j >= state.rows.length) return;
        let tmp = state.rows[i];
        state.rows[i] = state.rows[j];
        state.rows[j] = tmp;
        render();
    }

    // ------------------------------------------------------------------ Envoi
    function validateSignataires() {
        if (state.rows.length === 0) return "Ajoutez au moins un signataire.";
        let seen = {};
        for (let i = 0; i < state.rows.length; i++) {
            let r = state.rows[i];
            let label = "Signataire " + (i + 1) + " (" + (TYPE_LABELS[r.type] || r.type) + ")";
            if (!r.gdmId) return label + " : choisissez une personne dans la liste.";
            if (r.editEmail) {
                // Saisie en cours non validée par ✓ : on la prend si elle est correcte
                if (!EMAIL_RE.test(r.emailDraft || "")) return label + " : e-mail manquant ou invalide.";
                r.email = r.emailDraft;
            }
            if (!EMAIL_RE.test(r.email || "")) return label + " : e-mail manquant ou invalide.";
            let key = r.type + ":" + r.gdmId;
            if (seen[key]) return r.fullName + " apparaît deux fois.";
            seen[key] = true;
        }
        return null;
    }

    function validate() {
        let error = validateSignataires();
        if (error) {
            if (state.step !== 1) { state.step = 1; render(); }
            return error;
        }
        if (!state.page) return "Le fichier PDF du document est introuvable.";
        return null;
    }

    function send() {
        if (!ENVOI_ACTIF) return;
        let error = validate();
        if (error) {
            generateWithModal(error, "error");
            return;
        }
        let demande = {
            IdDocument: state.idDocument,
            PageNumber: state.page,
            Message: state.message,
            Signataires: state.rows.map(function (r) {
                // E-mail affiché dans la fenêtre (celui de la GDM, ou corrigé / saisi par l'opérateur)
                // SaveEmail : e-mail saisi ou modifié, il sera enregistré dans la GDM
                return { Type: r.type, GdmId: r.gdmId, Email: r.email, SaveEmail: (r.email || "").toLowerCase() !== (r.gdmEmail || "").toLowerCase() };
            })
        };
        let $send = $win.find(".dsg-send").prop("disabled", true);
        ShowSpinner();
        $.post({
            url: urlBase() + "Envoyer",
            data: { demandeJson: JSON.stringify(demande) },
            success: function (response) {
                HideSpinner();
                $send.prop("disabled", false);
                if (!response || !response.success) {
                    generateWithModal((response && response.message) || "Erreur DigitalSign.", "error");
                    return;
                }
                let first = state.rows[0];
                close();
                if (response.data && response.data.mailSent === false) {
                    generateWithModal("Demande créée, mais l'e-mail n'a pas pu être envoyé à " + esc(first.fullName)
                        + ". Relancez-le depuis DigitalSign." + gdmMailsMessage(response), "warning");
                } else {
                    generateWithModal("Demande de signature envoyée. " + esc(first.fullName) + " a reçu le lien pour signer."
                        + gdmMailsMessage(response), "success");
                }
                notifyGed();
            },
            error: function () {
                HideSpinner();
                $send.prop("disabled", false);
                generateWithModal("Impossible de joindre le serveur GDM.", "error");
            }
        });
    }

    // E-mails ajoutés (ou non) dans la GDM pour les personnes qui n'en avaient pas
    function gdmMailsMessage(response) {
        let text = "";
        if (response.emailsEnregistres && response.emailsEnregistres.length)
            text += "<br>E-mail enregistré dans la GDM : " + esc(response.emailsEnregistres.join(", ")) + ".";
        if (response.emailsNonEnregistres && response.emailsNonEnregistres.length)
            text += "<br>Non enregistré dans la GDM : " + esc(response.emailsNonEnregistres.join(", ")) + ".";
        return text;
    }

    // Prévenir la GED pour que le bandeau affiche « Voir la demande »
    function notifyGed() {
        let origin = gedOrigin();
        if (sourceWindow && origin) {
            try {
                sourceWindow.postMessage({ type: MSG_CREATED, idDocument: state.idDocument }, origin);
            } catch (e) { /* fenêtre GED fermée */ }
        }
    }

    // ------------------------------------------------------------------ Message venant de la GED
    window.addEventListener("message", function (event) {
        let data = event.data;
        if (!data || data.type !== MSG_OPEN) return;
        // N'accepter que la GED configurée (UrlGed)
        if (event.origin !== gedOrigin()) return;
        open(data.idDocument, data.codeAffaire, event.source);
    });

    return { open: open };
})();
