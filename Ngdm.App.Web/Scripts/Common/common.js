jQuery.fn.extend({
    disable: function (state) {
        return this.each(function () {
            this.disabled = state;
        });
    }
});

$(document).ready(function () {

    NeoBeforePageLoad();
    if (typeof (NeoPageLoad) != "undefined") {
        NeoPageLoad();
    }
});

function NeoBeforePageLoad() {
    let url = window.location.href;
    if (url.indexOf("?addEntity=") >= 0) {
        let service = getParameterByName("addEntity", url);
        switch (service) {
            case "oeuvre":
                // MCA  / SST 06/02/2018  : ouverture area oeuvre
                $('#navbar li:nth-child(3) a').click();
                break;
        }
    }
    if (url.indexOf("?targetArea=") >= 0) {
        let service = getParameterByName("targetArea", url);
        switch (service) {
            case "oeuvre":
                // MCA  / SST 06/02/2018  : ouverture area oeuvre
                $('#navbar li:nth-child(3) a').click();
                break;

            case "compteur":
                // MCA  / SST 06/02/2018  : ouverture area compteur
                $('#navbar li:nth-child(9) a').click();
                break;
            case "contractant":
                // MCA  / SST 06/02/2018  : ouverture area compteur
                $('#navbar li:nth-child(5) a').click();
                break;
        }
    }
}


function setInputDisabled(selector, disabled) {
    if (disabled) {
        $(selector).attr('readonly', true);
        $(selector).addClass('input-disabled');
    } else {
        $(selector).attr('readonly', false);
        $(selector).removeClass('input-disabled');
    }
}
function setButtonDisabled(selector, disabled) {
    if (disabled) {
        $(selector).attr('disabled', disabled);
        $(selector).addClass('input-disabled');
    } else {
        $(selector).removeAttr('disabled');
        $(selector).removeClass('input-disabled');
    }
}
function setCheckboxDisabled(selector, disabled) {
    $(selector).attr('disabled', disabled);
}
function setTextAreaDisabled(selector, disabled) {
    if (disabled) {
        $(selector).attr('readonly', 'readonly');
        $(selector).addClass('input-disabled');
    } else {
        $(selector).attr('readonly', false);
        $(selector).removeClass('input-disabled');
    }
}

function ShowSpinner() {
    $("#content").addClass("loading");
}
function HideSpinner() {
    $("#content").removeClass("loading");
}

$.ajaxSetup({
    cache: false, // IMPORTANT POUR LES SAVE KENDO SUR IE
    error: function (xhr, status, error) {
        AjaxError(xhr, status, error);
    }
    , complete: function (xhr, stat) {
        // InitItemPicker est défini dans dataItemPicker.js, qui n'est pas chargé sur toutes les pages
        // (ex. page de connexion, layout _Public) : on ne l'appelle que s'il existe.
        if (typeof InitItemPicker === "function") {
            InitItemPicker();
        }
    }

});


function setGlobalAjaxDataParams(readOnlyAccess) {
    $.ajaxSetup({
        data: {
            readOnlyAccess: readOnlyAccess
        }
    });
}

function GetGridReadUrl(gridName) {
    //$("#GridCompteur").data("kendoGrid").dataSource.transport.options.read.url
    return $("#" + gridName).data("kendoGrid").dataSource.options.transport.read.url;
}

function GetMvcAreaGrid(gridName) {
    let urlRead = GetGridReadUrl(gridName);
    return GetMvcAreaFromUrl(urlRead);
}
function GetMvcCtrlGrid(gridName) {
    let urlRead = GetGridReadUrl(gridName);
    return GetMvcCtrlFromUrl(urlRead);

}
function GetMvcAreaFromUrl(url) {
    return url.split("/")[1]
}
function GetMvcCtrlFromUrl(url) {
    return url.split("/")[2]
}
function GetMvcActionFromUrl(url) {
    return url.split("/")[3]
}



function AjaxError(response, status, error) {

    //console.log("AjaxErrorresponse ", response)
    //console.log("AjaxError response TEXT", response.statusText)
    //console.log("AjaxError status", status)
    //console.log("AjaxError error", error)
    HideSpinner();
    if (status == "error" && error == "Forbidden") {
        // Renvoie vers la page Login
        switch (currentUserProfile.CurrentApplication) {
            case 0: // GMD WEB
                top.location.href = urlLogin;
                break;
            case 1: // GDA WEB
                top.location.href = urlLoginGDA;
                break;
        }
    }
    else {
        let message = MessageErreurAjax(response, status, error);
        if (message !== null) {
            showErrorMainContent(message);
        }
    }
}

// Traduit une erreur Ajax en message compréhensible (HTML).
// Renvoie null quand il n'y a rien à afficher (requête annulée volontairement).
function MessageErreurAjax(xhr, status, error) {
    xhr = xhr || {};
    let json = xhr.responseJSON;
    if (!json && xhr.responseText && /^\s*\{/.test(xhr.responseText)) {
        try { json = JSON.parse(xhr.responseText); } catch (ex) { json = null; }
    }
    // Erreur déjà traduite par le serveur (message clair + n° d'incident)
    if (json && json.error) {
        return json.error;
    }
    if (status === "abort") {
        return null;
    }
    if (status === "timeout") {
        return "Le serveur a mis trop de temps à répondre. Réessayez dans quelques instants ; "
            + "pour une recherche ou une édition, réduisez la période ou ajoutez des critères.";
    }
    if (status === "parsererror") {
        return "La réponse du serveur est illisible. Rechargez la page (F5) ; votre session a peut-être expiré.";
    }
    switch (xhr.status) {
        case 0:
            return "La connexion avec le serveur a été perdue. Vérifiez votre réseau (Wi-Fi, VPN) puis réessayez.";
        case 401: {
            let detail = (xhr.responseText && xhr.responseText.length < 300 && xhr.responseText.indexOf("<") < 0)
                ? "<br><small>" + $("<div>").text(xhr.responseText).html() + "</small>" : "";
            return "<strong>Vous n'avez pas les droits nécessaires pour cette action.</strong><br>"
                + "Demandez à votre administrateur de vous les accorder." + detail;
        }
        case 404:
            return "L'élément ou la page demandé est introuvable : il a peut-être été supprimé ou déplacé. Rechargez l'écran.";
        case 413:
            return "Le fichier envoyé est trop volumineux.";
        case 502:
        case 503:
        case 504:
            return "Le serveur est momentanément indisponible (redémarrage ou maintenance). Réessayez dans quelques minutes.";
    }
    if (xhr.status >= 500 || /<html/i.test(xhr.responseText || "")) {
        return "Une erreur inattendue s'est produite sur le serveur : l'opération n'a pas pu aboutir. "
            + "Réessayez ; si le problème persiste, prévenez le support en précisant l'heure et l'écran.";
    }
    if (xhr.responseText) {
        return xhr.responseText;
    }
    return error || "Une erreur inattendue s'est produite.";
}

function showErrorMainContent(message) {
    let htmlError = "<div class=\"row\">";
    htmlError += "  <div class=\"alert alert-danger\">";
    htmlError += "     <strong>Un problème est survenu : <br></strong>";
    htmlError += "     <span>" + message + "</span>";
    htmlError += "  </div>";
    htmlError += "</div>";

    if ($("#tabs").length == 0) {
        // Si on est dans une Area sans Sidebar et JQuery Tab (Exemple  : Operateur, Societe, RefData, ..)
        // alors on afficahe le détail de l'erreur dans la div content principale
        if ($("div#content-inner").is(":visible") == false) {
            $("div#content-inner").show();
        }
        $("div#content-inner").html(htmlError);
    } else {
        // Si on est dans une Area avec Sidebar et JQuery Tab (Exemple  : Talent, Affaire, Oeuvre, ...)
        // alors on affiche le détail de l'erreur dans l'onglet JQueryTab actif
        getCurentTabDiv().html(htmlError);
    }
}

function DataCreated(gridName, newItemId) {
    // Si on est dans un ecran métier unquement
    let message = "";
    switch (gridName) {
        case "GridTalent":
            message = "Le talent \"{0}\" a été correctement créé."
            break;
        case "GridAffaire":
            message = "L'affaire \"{0}\" a été correctement créée."
            break;
        case "GridOeuvre":
            message = "L'oeuvre \"{0}\" a été correctement créée."
            break;
        case "GridContractant":
            message = "Le contractant \"{0}\" a été correctement créé."
            break;
        case "GridAgent":
            message = "L'agent \"{0}\" a été correctement créé."
            break;
    }
    showDialogOk(kendo.format(message, newItemId));
}

function DataSaved(msg, noScroll) {
    if (!msg) {
        msg = "Les données ont été correctement enregistrées !";
    }
    generateWithModal(msg, 'success');
    //YTR:22/06/2018
    //Ticket 525
    //si noScroll est definie ou noScroll==true ne pas scroller la page vers le haut apres l'enregistrement 
    //Sinon Scroller
    if (!noScroll || noScroll === undefined || noScroll === false) {
        scrollUp();
    }
}
function DataDeleted() {
    generateWithModal('Les données ont été correctement supprimées !', 'warning');
}

function confirmDelete() {
    HideSpinner();
    return window.confirm("Confirmer la suppression ?");
}


//MMA 08/03/2017 : pour valider le transfert du talent
function generateWithModalWithTwoButton(text, type, onBtnClick, dataAction) {
    var n = noty({
        text: text,
        type: type,
        dismissQueue: true,
        closeWith: ['click', 'backdrop'],
        modal: true,
        layout: 'center',
        theme: 'defaultTheme',
        maxVisible: 10,
        buttons: [
            {
                addClass: 'btn btn-primary', text: 'Ok', onClick: function ($noty) {
                    $noty.close();
                    if (dataAction != null) {
                        onBtnClick('Ok', dataAction);
                    } else {
                        onBtnClick('Ok');
                    }
                }
            },
            {
                addClass: 'btn btn-danger', text: 'Annuler', onClick: function ($noty) {
                    $noty.close();
                    if (dataAction != null) {
                        onBtnClick('Annuler', dataAction);
                    } else {
                        onBtnClick('Annuler');
                    }
                }
            }
        ]
    });
    //console.log('html: ' + n.options.id);
}

function generateWithModal(text, type) {
    let displayTime = 3000;
    switch (type) {
        case "error":
            displayTime = 8000;
            break;
        case "warning":
            displayTime = 5000;
            break;
        case "success":
            displayTime = 3000;
            break;
    }

    var n = noty({
        text: text,
        type: type,
        dismissQueue: true,
        closeWith: ['click', 'backdrop'],
        modal: true,
        layout: 'bottom',
        theme: 'defaultTheme',
        maxVisible: 1,
        // Erreur avec n° d'incident : on la laisse affichée pour permettre de noter le numéro
        // ou de cliquer sur « Envoyer le détail au support »
        timeout: (type === "error" && typeof text === "string" && text.indexOf("gdm-erreur") >= 0) ? false : displayTime,
    });
    //console.log('html: ' + n.options.id);
}


function displaySaveErrors(errors) {
    let message = "";
    $.each(errors, function (key, value) {
        if ('errors' in value) {
            $.each(value.errors, function () {
                message += kendo.format("{0} : {1}<br>", key, this);
            });
        }
    });
    generateWithModal(message, 'error');
}


function displayFieldError(key, value) {
    let message = kendo.format("{0} : {1}", key, value);
    generateWithModal(message, 'error');
}


function SerializeSubGrid(data) {
    for (var property in data) {
        if ($.isArray(data[property])) {
            serializeArray(property, data[property], data);
        }
    }
}

function serializeArray(prefix, array, result) {
    for (var i = 0; i < array.length; i++) {
        if ($.isPlainObject(array[i])) {
            for (var property in array[i]) {
                result[prefix + "[" + i + "]." + property] = array[i][property];
            }
        }
        else {
            result[prefix + "[" + i + "]"] = array[i];
        }
    }
}

$.date = function (dateObject) {
    var d = new Date(dateObject);
    var day = d.getDate();
    var month = d.getMonth() + 1;
    var year = d.getFullYear();
    if (day < 10) {
        day = "0" + day;
    }
    if (month < 10) {
        month = "0" + month;
    }
    var date = day + "/" + month + "/" + year;

    return date;
};

$(function () {
    var createAllErrors = function () {
        var form = $(this);
        var errorList = $('ul.errorMessages', form);

        var showAllErrorMessages = function () {

            errorList.empty();

            //Find all invalid fields within the form.
            form.find(':invalid').each(function (index, node) {

                //Find the field's corresponding label
                var label = $(node).prev("label");
                if (label.length == 0) {
                    label = $(node).parent().prev("label");  // for kendo combo
                }

                //Opera incorrectly does not fill the validationMessage property.
                var message = node.validationMessage || 'Invalid value.';
                errorList
                    .show()
                    .append('<li><span>' + label.html() + '</span> ' + message + '</li>');
            });
        };

        $('span[title=submit]', form).on('click', showAllErrorMessages);
        $('input[type=submit]', form).on('click', showAllErrorMessages);
        $('input[type=text]', form).on('keypress', function (event) {
            //keyCode 13 is Enter
            if (event.keyCode == 13) {
                showAllErrorMessages();
            }
        });

    };

    $('form').each(createAllErrors);

});


function getJsonDate(date) {
    // si la valeur ne peut pas être parsée on renvoit null
    let dateValue = kendo.parseDate(date);
    if (dateValue == null)
        return null;
    // sinon, on convertit en format Date fr-FR
    return kendo.format("{0:dd/MM/yyyy}", dateValue)
}

//AFA 25/10/2017
//complete le texte "text" par le caractere "caractere"
// de la cote "cotee" 
//j'usqu'a ce que la longuer du texte soit egale a "length"
function completeSaisie(text, length, cotee, caractere) {
    //text==null --> text=""
    if (!text) {
        text = "";
    }
    let i = text.length;
    switch (cotee.toUpperCase()) {
        case "LEFT":
            while (i < length) {
                text = caractere + text;
                i++;
            }
            break;
        case "RIGHT":
            while (i < length) {
                text = text + caractere;
                i++;
            }
            break;
    }
    return text;
}
//AFA 25/10/2017
function boolToIntValue(boolValue) {
    switch (boolValue) {
        case "true":
            return 1;
        case "false":
            return 1;
        default:
            return 0;
    }
}
function toJsonDecimal(value, nbDecimal) {
    if (null == value || "undefined" == typeof value) return null;
    let valueParsed = kendo.parseFloat(value)
    if (valueParsed == 0) {
        return 0;
    }
    else if (valueParsed) {
        return formatDecimal(valueParsed, nbDecimal);
    } else {
        return null;
    }
}

//AFA 30/08/2017
//Renvoie 0 si le paramettre est null , sinon elle renvoie sa valeur
function toDecimalValue(value, nbDecimal) {
    let vDecimalFormatted = formatDecimal(value, nbDecimal);
    let valueParsed = kendo.parseFloat(vDecimalFormatted);
    if (valueParsed == null)
        valueParsed = 0;
    return valueParsed;
}

function toJsonInteger(value) {
    if (null == value || "undefined" == typeof value) return null;
    let valueParsed = kendo.parseInt(value)
    if (valueParsed) {
        return valueParsed;
    } else {
        return null;
    }
}

function formatDecimal(value, nbDecimal) {
    if (null == value || "undefined" == typeof value) return null;
    if (!nbDecimal)
        nbDecimal = 2;
    //MCA :21/02/2018  : http://nbconseil-helpdesk.com/cockpit/tickets/edit/182
    return kendo.format("{0:n" + nbDecimal + "}", value).replace(/\s/g, "");
}

//function toJsonDecimalWithComma(value) {
//    if (null == value || "undefined" == typeof value) return "";
//    let valueParsed = value.toString().replace('.',',')
//    if (valueParsed) {
//        return valueParsed;
//    } else {
//        return null;
//    }
//}


function escapeHtmlTag(input) {
    if (input == null) {
        return "";
    }
    if (input == "") {
        return "";
    }
    let regExpHtmlTag = new RegExp(/<(\s*[^<]*)>/);
    return input.replace(regExpHtmlTag, "$1");
}


function toJsonDates(obj) {
    if (null == obj || "object" != typeof obj) return obj;
    for (var attr in obj) {
        // Si le nom du champs ne comporte pas _DATE, on continue
        if (attr.indexOf("_DATE") == -1 && attr.indexOf("DATE_") == -1)
            continue;

        // AFA / SST 03/08/2017
        // Le champs echeance certaine ECHE_DATE_STAT (I / C) comme il contient le token
        // DATE_ a été flingué par cette méthode et renvoie null à tort.
        if (attr == "ECHE_DATE_STAT" || attr == "ECHE_DATE_STAT_CERT")
            continue;

        // On extrait la valeur brute du champs
        let date = obj[attr];
        if (date == null)
            continue;
        try {
            // On essaye de convertir en un vrai objet Date
            let dateValue = null;
            //http://nbconseil-helpdesk.com/cockpit/tickets/edit/344
            let regExp = /^\/Date\((-?)(\d+)(?:-(\d+))?\)\/$/

            if (date.length > 10 && regExp.test(date)) {
                if (moment(date).isValid()) { // json date exemple "/Date(529110000000)/"
                    obj[attr] = moment(date).format("DD/MM/YYYY");
                }
            }
            else if (moment(date, "DDMMYYYY").isValid()) {
                obj[attr] = moment(date, "DDMMYYYY").format("DD/MM/YYYY");
            }
            else if (moment(date, "DD/MM/YYYY").isValid()) {
                obj[attr] = moment(date, "DD/MM/YYYY").format("DD/MM/YYYY");
            }
            else {
                continue;
            }
        }
        catch (e) {
            // Si ce n'est pas une date valide, on continue
            continue;
        }
    }
    return obj;
}

// MCA  : 09/07/2018
// https://stackoverflow.com/questions/36701369/why-is-my-date-value-parsed-incorrectly-in-web-api-function
function toJsonApiDates(obj) {
    if (null == obj || "object" != typeof obj) return obj;
    for (var attr in obj) {
        // Si le nom du champs ne comporte pas _DATE, on continue
        if (attr.indexOf("_DATE") == -1 && attr.indexOf("DATE_") == -1) {

            if (attr.indexOf("SocieteExercieCourant") == -1)
                continue;
        }
            

        // AFA / SST 03/08/2017
        // Le champs echeance certaine ECHE_DATE_STAT (I / C) comme il contient le token
        // DATE_ a été flingué par cette méthode et renvoie null à tort.
        if (attr == "ECHE_DATE_STAT" || attr == "ECHE_DATE_STAT_CERT")
            continue;

        // On extrait la valeur brute du champs
        let date = obj[attr];
        if (date == null)
            continue;
        try {
            // On essaye de convertir en un vrai objet Date
            let dateValue = null;
            //http://nbconseil-helpdesk.com/cockpit/tickets/edit/344
            let regExp = /^\/Date\((-?)(\d+)(?:-(\d+))?\)\/$/

            if (date.length > 10 && regExp.test(date)) {
                if (moment(date).isValid()) { // json date exemple "/Date(529110000000)/"
                    obj[attr] = moment(date).add('minutes', moment().utcOffset()).toISOString();

                }
            }
            else if (moment(date, "DDMMYYYY").isValid()) {
                obj[attr] = moment(date, "DDMMYYYY").add('minutes', moment().utcOffset()).toISOString();
            }
            else if (moment(date, "DD/MM/YYYY").isValid()) {
                obj[attr] = moment(date, "DD/MM/YYYY").add('minutes', moment().utcOffset()).toISOString();
            }
            else {
                continue;
            }
        }
        catch (e) {
            // Si ce n'est pas une date valide, on continue
            continue;
        }
    }
    return obj;
}


function FormatBytes(bytes, decimals) {
    if (bytes == 0) return '0 Byte';
    var k = 1000;
    var dm = decimals + 1 || 3;
    var sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB', 'PB', 'EB', 'ZB', 'YB'];
    var i = Math.floor(Math.log(bytes) / Math.log(k));
    return (bytes / Math.pow(k, i)).toPrecision(dm) + ' ' + sizes[i];
}

// ################# COLLABO

//MMA 21/02/2017:
Date.prototype.toNormalString = function () {
    var mm = this.getMonth() + 1; // getMonth() is zero-based
    var dd = this.getDate();

    return [(dd > 9 ? '' : '0') + dd, (mm > 9 ? '' : '0') + mm, this.getFullYear()].join('/');
};

// Permet de remplir par copie les valeurs des éléments ayants comme attr 'copyFrom'.
function fillDivElemnts(parentId) {
    $(parentId + " input[copyfrom]").each(function () {
        if ($(this).attr("readonly") != "readonly") {
            var copyfrom = $(this).attr("copyfrom");
            var elm = $(copyfrom);
            if (elm.attr("data-role") == 'dropdownlist') {
                $(this).data("kendoDropDownList").value(elm.val());
            } else if (elm.attr("data-role") == 'combobox') {
                $(this).data("kendoComboBox").value(elm.val());
            }
            else {
                $(this).val(elm.val());
            }
            $(this).attr("copyfrom", copyfrom);
        }
    });
}

// Permet de remplir par copie les valeurs des éléments ayants comme attr 'copyFrom'.
// MCA et SST le 01/06/2017
// MCA et SST le 01/06/2017 : VALABLE POUR viewMODEL sélectionné 
// dans la grile comme Aya,t droit
// NON VALABLE POUR Contrac. et Agent

function copyMvvmPropGridItem(parentId, viewModel) {
    $(parentId + " input[copyfrom]").each(function () {
        let propertySource = $(this).attr("copyfrom");
        let propertyDestination = getValueBindingProp($(this));
        //console.log(kendo.format("{0} : {1} - {2}  : {3}"
        //    , propertySource
        //    , viewModel.get(propertySource)
        //    , propertyDestination
        //    ,viewModel.get(propertyDestination)));
        let subProps = propertyDestination.split(".");
        if (subProps.length > 1) { // cad objet imbriqué
            let subPropName = subProps[0];
            let subPropValue = subProps[1];
            viewModel[subPropName].set(subPropValue, viewModel.get(propertySource));
        } else {
            viewModel.set(propertyDestination, viewModel.get(propertySource));
        }

    });
}


function getValueBindingProp(elem) {
    return $(elem).attr("data-bind").split("value:")[1].split(",")[0].trim();
}

// Permet de remplir par copie les valeurs des éléments ayants comme attr 'copyFrom'.
// MCA et SST le 01/06/2017 : VALABLE POUR viewMODEL MVVM 
// comme Contrac. et Agent -> Non valable poiur les vieModel obtenu avec sélection de ligne 
// dans la grid comme AyantDroit
// A termes il faut que tous les appels à fillDivElemnts 
// soint remplacées par copyMvvmProp
function copyMvvmProp(parentId, viewModel) {
    $(parentId + " input[copyfrom]").each(function (index, item) {
        let propertySource = $(item).attr("copyfrom");
        let propertyDestination = $(item).attr("data-bind").split("value:")[1].split(",")[0].trim();
        console.log(kendo.format("{0} : {1} - {2}  : {3}"
            , propertySource
            , viewModel.get(propertySource)
            , propertyDestination
            , viewModel.get(propertyDestination)));
        viewModel.set(propertyDestination, viewModel.get(propertySource));
    });
}


//permet de copier le contenu d'un textbox dans un <a href/>

function fnCopyUrlFromTextBoxToLink(textBoxId, linkId) {
    var val = $(textBoxId).val();
    if (val == "") {
        $(linkId).attr('href', '#');
    } else {
        var prefix = 'http://';
        if (val.substr(0, prefix.length) !== prefix) {
            val = prefix + val;
            $(textBoxId).val(val);
        }
        $(linkId).attr('href', val);
    }
}

//http://docs.telerik.com/kendo-ui/controls/layout/tooltip/how-to/show-on-ellipsis 
function fnSetTooltipOnEllepsis() {
    $("div#main-content").kendoTooltip({
        filter: "td",
        width: "320px",
        show: function (e) {
            if (this.content.text() != "") {
                $('[role="tooltip"]').css("visibility", "visible");
            }
        },
        hide: function () {
            $('[role="tooltip"]').css("visibility", "hidden");
        },
        content: function (e) {
            var element = e.target[0];
            // MCA --> 05/09/2018
            // vu avec sst 
            // if (element.childNodes.length > 0) {
            //    return element.childNodes[0].nodeValue;
            //}
            //else
            if (element.offsetWidth < element.scrollWidth) {
                return e.target.text();
            }

            //    else {
            //    return "";
            //}
        }
    })
}

function cloneObject(obj) {
    if (null == obj || "object" != typeof obj) return obj;
    var copy = {};
    for (var attr in obj) {
        switch (attr) { // les propriétés à ne pas cloner
            case "uid":
            case "_handlers":
            case "_events":
                break;
            default:
                // SST et MCA 20/11/17 : Ne pas cloner les fonctions
                if (obj.hasOwnProperty(attr) && typeof obj[attr] != 'function') copy[attr] = obj[attr];
                break;
        }
    }
    return copy;
}

// Dessine deux flèches tournante dans un éléments HTML
// est utilisé en général quand on est en train d'attendre une 
// requête ajax pour remplir l'élément
// exemple : code métier (SEAC_CODE_CATE_OEUV_CODE) de l'affaire
function setElemProgress(elemId, visible) {
    let element = $("#" + elemId);
    if (element.length == 0)
        return;
    if (element.is("div")) {
        kendo.ui.progress(element, visible); // visible : true/false
    } else {
        kendo.ui.progress(element.parent(), visible); // visible : true/false
    }
}

function DropDownSetFilter(fieldName, fieldValue) {
    $("#" + fieldName).data("kendoDropDownList").dataSource.filter({
        field: 'Value',
        operator: 'eq',
        value: fieldValue
    });
}

function DropDownSetFilters(fieldName, fieldValueArray) {
    // On commence par désactiver tous les filtres
    DropDownResetFilter(fieldName)
    var filters = [];
    for (idxFilter = 0; idxFilter < fieldValueArray.length; idxFilter++) {
        let filter = {
            field: 'Value',
            operator: 'eq',
            value: fieldValueArray[idxFilter]
        };
        filters.push(filter);
    }
    $("#" + fieldName).data("kendoDropDownList").dataSource.filter({
        logic: "or",
        filters: filters
    });
}
function GridSetFilters(fieldName, fieldArray, fieldValueArray, fieldoperation) {
    // On commence par désactiver tous les filtres
    //for (idxFilter = 0; idxFilter < fieldValueArray.length; idxFilter++) {
    //    viewModelContextSearch.ListModeMvtFond.set(fieldArray[idxFilter], fieldValueArray[idxFilter])
    //}
    GridResetFilter(fieldName)
    var filters = [];
    for (idxFilter = 0; idxFilter < fieldValueArray.length; idxFilter++) {
        let filter = {
            field: fieldArray[idxFilter],
            operator: fieldoperation[idxFilter],
            value: fieldValueArray[idxFilter]
        };
        filters.push(filter);
    }
    $("#" + fieldName).data("kendoGrid").dataSource.filter({
        logic: "and",
        filters: filters
    });
}
function DropDownResetFilter(fieldName) {
    $("#" + fieldName).data("kendoDropDownList").dataSource.filter({});
}
function GridResetFilter(fieldName) {
    //$("#" + fieldName).data("kendoGrid").dataSource.filter({});
    // YTR : 08/08/2018: Supprimer le filtre sans refraichir la grid.
    // https://stackoverflow.com/questions/23266973/kendo-grid-clearing-filter-without-calling-server-side-read-of-data
    $("#" + fieldName).data("kendoGrid").dataSource._filter = null;
}

function unescapeHtml(safe) {
    return safe.replace(/&amp;/g, '&')
        .replace(/&lt;/g, '<')
        .replace(/&gt;/g, '>')
        .replace(/&quot;/g, '"')
        .replace(/&#039;/g, "'");
}

//AFA 07/12/2017
//Renvoi le dernier jour du apres nbMois mois
function getDateLastDayForNextMonths(nbMois) {
    if (typeof (nbMois) === "undefined") {
        nbMois = 1;
    }
    let dateFin = new Date();
    //ajout de deux mois et on retranche un jour 
    //on aura le dernier jour du mois suivant
    dateFin.setMonth(dateFin.getMonth() + nbMois + 1);
    dateFin = new Date(dateFin.getFullYear(), dateFin.getMonth(), 1);
    dateFin.setDate(dateFin.getDate() - 1);
    return dateFin;
}
//https://stackoverflow.com/questions/901115/how-can-i-get-query-string-values-in-javascript
function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

function bindOpenDt(e) {
    let datepicker = $(e.sender)[0];
    if ($(e.sender)[0].value() == null) {
        datepicker.value(kendo.toString(kendo.parseDate(new Date()), 'dd/MM/yyyy'))
        datepicker.value(null);
    }
}


// kendo upload event
function getKendoUploadFileInfo(e) {
    return $.map(e.files, function (file) {
        var info = ""
        // File size is not available in all browsers
        if (file.size > 0) {
            info += " (" + Math.ceil(file.size / 1024) + " KB)";
        }
        return info;
    }).join(", ");
}
function getKendoUploadFileName(e) {
    return $.map(e.files, function (file) {
        var info = file.name;
        return info;
    }).join(", ");
}


function underConstruction() {
    generateWithModal("En cours de développement ...", "warning");
}

function scrollToDiv(idDivTarget) {
    $('html, body').animate({
        scrollTop: $("#" + idDivTarget).offset().top - 100
    }, 1000);
}

function scrollUp() {
    $('html, body').animate({ scrollTop: '0px' }, 300);
}