// SST : NEOCONCEPT 25/02/2017
//************************************ PROGRAMATIC VALIDATION **************************************************
//*********** IL FAUT FAIRE APPEL A LA FONCTION NeoValidate AVANT CHAQUE APPEL AJAX POST SAVE ******************
function NeoValidate(selectorContainer) {

    let validatorOptions = {
        validateOnBlur: false,
        rules: {
            dateValidation: function (e) {
                //Get the DatePicker instance
                if (typeof(e.data("kendoDatePicker")) == "undefined")
                    return true;
                var dp = e.data("kendoDatePicker");
                //Get the DatePicker value (the input parsed by the widget)
                var dpValue = dp.value();
                //Get the DatePicker input as is - no parsing whatsoever
                var dpUserInput = dp.element.val();
                if (!dpValue && dpUserInput) {
                    //uncomment to clear the invalid input
                    //dp.element.val(""); 
                    return false;
                }
                return true;
            }
        },
        messages: {
            required: function(input) {
                return getRequiredMessage(input);
            },
            dateValidation: "Format de date invalide. Attendu :  JJMMAAAA ou JJ/MM/AAAA"
        }
   }


    if ($(selectorContainer).length == 0) {
        return false;
    }

    var validator = $(selectorContainer).kendoValidator(validatorOptions).data("kendoValidator");
    if (validator.validate()) {
        return true
    }
    else {
        let errors = validator.errors();
        showValidationErrors(errors);
        return false;
    }
}

// SST : NEOCONCEPT 23/07/2017
//*********** AFFICHAGE UNE ERREUR VALIDATION DES FORMULAIRES STANDARD SOUS FORME DE TOOLTIP EN BAS DE L'ECRAN ******************
function showValidationError(error) {
    generateWithModal(error, 'warning');
}

function getRequiredMessage(input) {
    let msg = input.attr("data-msg-required")
    if (!msg && input.attr("name") != "" && input.attr("name") != null) {
        msg = kendo.format("{0} : saisie obligatoire", input.attr("name"))
    }
    return msg;
}

// SST : NEOCONCEPT 26/02/2017
//*********** AFFICHAGE DES ERREURS DE VALIDATION DES FORMULAIRES STANDARD SOUS FORME DE TOOLTIP EN BAS DE L'ECRAN ******************
function showValidationErrors(errors) {
    var strErrors = "";
    $(errors).each(function () {
        var errMessage = this;
        if (errors.indexOf(errMessage) == -1) {
            strErrors += "<li>" + errMessage + "</li>";
        }
    });
    generateWithModal("<B>Vérifier les données saisies :</B><UL>" + strErrors + "</UL>", 'warning');
}

// SST : NEOCONCEPT 25/02/2017
//*********** AFFICHAGE DES ERREURS DE VALIDATION CLIENT (Pas serveur, celle côté serveur c'est OnKendoGridErrorHandler) DES FORMULAIRES GRID POPUP SOUS FORME DE TOOLTIP EN BAS DE L'ECRAN ******************
function showPopupValidationErrors(errorContext) {
    //console.log("showPopupValidationErrors")
    //console.log("errorContext", errorContext)
    var strErrors = "";
    $(errorContext).each(function () {
        var errorEntry = this;
        for (prop in errorEntry) {
            // Bordure rouge sur le champs en question
            $("#" + prop).addClass("neoValidationFieldRed");
            // Extraire le message d'erreur
            strErrors += "<li>" + errorEntry[prop] + "</li>";
        }
    });
    //console.log("strErrors", strErrors)
    if (strErrors != "") {
        generateWithModal("<B>Vérifier les données saisies :</B><UL>" + strErrors + "</UL>", 'warning');
        return false;
    } else {
        return true;
    }


}
// SST : NEOCONCEPT 25/02/2017
//*********** ENLEVER LA BORDURE ROUGE SUR TOUS LES CHAMPS ********************
function neoResetValidationField() {
    $(".neoValidationFieldRed").removeClass("neoValidationFieldRed");
}



