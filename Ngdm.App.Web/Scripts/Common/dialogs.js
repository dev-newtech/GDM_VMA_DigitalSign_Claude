//******************************************************************************************
// Auteur SST : NB Conseil
// Date : 15/05/2017
// Objectif : Ouvrir une popup qui affiche une information simple avec un seul bouton "OK"
// Exemple : 
// showDialogOk("Supression impossible ! ", onDialogOkCallack);
// ou
// showDialogOk("Supression impossible ! ", onDialogOkCallack, affaireId);
// callbackOk : pointeur sur fonction qui a optionnellement des paramètres
// Dans cet exemple de callbackOk : 
// function onDialogOkCallack(){ .....)
// ou
// function onDialogOkCallack(params){ .....)
// params est une variable qui entre et qui sort (elle ne subit aucun traitement)
//******************************************************************************************
function showDialogOk(contentHtml, callbackOk, callBackOkParams) {
    let dialogActions = [
                {
                    text: 'Ok',
                    action: function (e) {
                        if (callbackOk && callBackOkParams)
                            callbackOk(callBackOkParams);
                        else if (callbackOk)
                            callbackOk();
                        //Returning false will prevent the closing of the dialog
                        //So return true
                        return true;
                    },
                    primary: true // Le bouton est celui sélectionné par défaut (primary bleu)
                }
    ];
    _showDialog(contentHtml, dialogActions);
}
//******************************************************************************************
// Auteur SST : NB Conseil
// Date : 15/05/2017
// Objectif : Ouvrir une popup qui affiche une demande de confirmation simple 
// avec un bouton "OK" et un bouton "Annuler"
// Exemple : 
// showDialogOkCancel("Ceci va réinitialiser les champs. Continuer ?", onDialogOkCallack);
// ou
// showDialogOkCancel("Ceci va réinitialiser les champs. Continuer ?", onDialogOkCallack, affaireId);
// callBackOkParams : pointeur sur fonction qui a optionnellement des paramètres
// Dans cet exemple de callbackOk : 
// function onDialogOkCallack(){ .....)
// ou
// function onDialogOkCallack(params){ .....)
// params est une variable qui entre et qui sort (elle ne subit aucun traitement)
//******************************************************************************************
function showDialogOkCancel(contentHtml, callbackOk, callBackOkParams) {
    let dialogActions = [
                {
                    text: 'Ok',
                    action: function (e) {
                        if (callbackOk && callBackOkParams)
                            callbackOk(callBackOkParams);
                        else if (callbackOk)
                            callbackOk();
                        //Returning false will prevent the closing of the dialog
                        //So return true
                        return true;
                    },
                },
                {
                    primary: true, // Le bouton est celui sélectionné par défaut (primary bleu)
                    text: 'Annuler'
                },
    ];
    _showDialog(contentHtml, dialogActions);
}

//******************************************************************************************
// Auteur SST : NB Conseil
// Date : 15/05/2017
// Objectif : Ouvrir une popup qui attend une réposne de confirmation
// de la part de l'utilisateur avec un bouton "Oui et un bouton "Non"
// Exemple : 
// showDialogYesNo("Vous accepter les conditions de ventes  ?", onDialogYesNoCallack);
// ou
// showDialogYesNo("Vous accepter les conditions de ventes  ?", onDialogYesNoCallack, affaireId);
// callbackParams : pointeur sur fonction qui a optionnellement des paramètres
// Dans cet exemple de callbackOk : 
// function onDialogYesNoCallack(userResponse){ .....)
// ou
// function onDialogYesNoCallack(userResponse, params){ .....)
// Dans le corps de la fonction, on retrouve true/false dans la variable 
// userResponse selon que l'utilisateur a cliqué sur le bouton "Oui" ou le bouton "Non"
// params est une variable qui entre et qui sort (elle ne subit aucun traitement)
//******************************************************************************************
function showDialogYesNo(contentHtml, callback, callbackParams) {
    let dialogActions = [
                {
                    text: 'Oui',
                    action: function (e) {
                        if (callback && callbackParams)
                            callback(true, callbackParams);
                        else if (callback)
                            callback(true);
                        //Returning false will prevent the closing of the dialog
                        //So return true
                        return true;
                    },
                },
                {
                    primary: true, // Le bouton est celui sélectionné par défaut (primary bleu)
                    text: 'Non',
                    action: function (e) {
                        if (callback && callbackParams)
                            callback(false, callbackParams);
                        else if (callback)
                            callback(false);
                        //Returning false will prevent the closing of the dialog
                        //So return true
                        return true;
                    },
                }
    ];
    _showDialog(contentHtml, dialogActions);
}


//******************************************************************************************
// Auteur SST : NB Conseil
// Date : 15/05/2017
// Objectif : Ouvrir une popup qui attend une saisie d'un texte court
// de la part de l'utilisateur avec un bouton "Ok et un bouton "Annuler"
// Exemple : 
// showDialogInputTextBox("Saisie le code talent : ", getSaisieIdTalent);
// ou
// showDialogInputTextBox("Saisie le code talent : ", getSaisieIdTalent, params);
// le texte résultat passe en retour dans le 1er paramètre obligatoire
// de la fonction de callBack (par exemple resultText)
// function getSaisieIdTalent(resultText){ .....)
// ou
// function getSaisieIdTalent(resultText, params){ .....)
// La fonction a optionnellement d'autres paramètres
//******************************************************************************************
function showDialogInputTextBox(message, callbackOk, callBackOkParams) {
    let contentHtml = "";
    contentHtml += " <form>";
    contentHtml += "   <div class=\"row\">";
    contentHtml += "        <div class=\"col-md-10\">";
    contentHtml += "            <label>" + message + "<\label>";
    contentHtml += "        </div>";
    contentHtml += "   </div>";
    contentHtml += "   <div class=\"row\">";
    contentHtml += "        <div class=\"col-md-10\">";
    contentHtml += "            <input style=\"width:250px;\" id=\"showDialogInputResult\" type=\"text\" class=\"k-textbox\">";
    contentHtml += "        </div>";
    contentHtml += "   </div>";
    contentHtml += " </form>";

    let dialogActions = [
                {
                    text: 'Ok',
                    action: function (e) {
                        let resultText = $("div#divDialog input#showDialogInputResult").val();
                        if (callbackOk && callBackOkParams)
                            callbackOk(resultText, callBackOkParams);
                        else if (callbackOk)
                            callbackOk(resultText);
                        //Returning false will prevent the closing of the dialog
                        //So return true
                        return true;
                    }
                },
                {
                    primary: true, // Le bouton est celui sélectionné par défaut (primary bleu)
                    text: 'Annuler'
                }
    ];
    _showDialog(contentHtml, dialogActions);
}


//******************************************************************************************
// Auteur SST : NB Conseil
// Date : 15/05/2017
// Objectif : Ouvrir une popup qui attend une saisie d'un texte long
// de la part de l'utilisateur avec un bouton "Ok et un bouton "Annuler"
// Exemple : 
// showDialogInputTextArea("Saisie votre commentaire : ", getSaisieTextComment);
// ou
// showDialogInputTextArea("Saisie votre commentaire : ", getSaisieTextComment, params);
// le texte résultat passe en retour dans le 1er paramètre obligatoire
// de la fonction de callBack (par exemple resultText)
// function getSaisieTextComment(resultText){ .....)
// ou
// function getSaisieTextComment(resultText, params){ .....)
// La fonction a optionnellement d'autres paramètres
//******************************************************************************************

function showDialogInputTextArea(message, callbackOk, callBackOkParams) {
    let contentHtml = "";
    contentHtml += " <form>";
    contentHtml += "   <div class=\"row\">";
    contentHtml += "        <div class=\"col-md-10\">";
    contentHtml += "            <label>" + message + "<\label>";
    contentHtml += "        </div>";
    contentHtml += "   </div>";
    contentHtml += "   <div class=\"row\">";
    contentHtml += "        <div class=\"col-md-10\">";
    contentHtml += "            <textarea rows=\"5\" cols=\"20\" style=\"width:250px;\" id=\"showDialogInputResult\" />";
    contentHtml += "        </div>";
    contentHtml += "   </div>";
    contentHtml += " </form>";

    let dialogActions = [
                {
                    text: 'Ok',
                    action: function (e) {
                        let resultText = $("div#divDialog textarea#showDialogInputResult").val();
                        if (callbackOk && callBackOkParams)
                            callbackOk(resultText, callBackOkParams);
                        else if (callbackOk)
                            callbackOk(resultText);
                        //Returning false will prevent the closing of the dialog
                        //So return true
                        return true;
                    }
                },
                {
                    primary: true,// Le bouton est celui sélectionné par défaut (primary bleu)
                    text: 'Annuler'
                }
    ];
    _showDialog(contentHtml, dialogActions);
}

//******************************************************************************************
// Auteur SST : NB Conseil
// Date : 08/06/2017
// Objectif : Ouvrir une popup qui affiche deux ations possibles
// Exemple : 
// showDialog2Action("Choisir l'édition ! ", onDialog2ActionCallack);
// ou
// showDialog2Action("Choisir l'édition !", onDialog2ActionCallack, affaireId);
// onDialog2ActionCallack : pointeur sur fonction qui a un argument index et optionnellement d'autres paramètres
// index = 1 on sait que l'utilisateur a cliqué sur le premier bouton
// index = 2 on sait que l'utilisateur a cliqué sur le deuxième bouton
// Dans cet exemple de callbackOk : 
// function onDialog2ActionCallack(index){ .....)
// ou
// function onDialog2ActionCallack(index, params){ .....)
// params est une variable qui entre et qui sort (elle ne subit aucun traitement)
//******************************************************************************************
function showDialog2Action(contentHtml, action1Title, action2Title, dialog2ActionCallack, callBackParams) {
    let dialogActions = [
                {
                    text: action1Title,
                    action: function (e) {
                        if (dialog2ActionCallack && callBackParams)
                            dialog2ActionCallack(1, callBackParams);
                        else if (dialog2ActionCallack)
                            dialog2ActionCallack(1);
                        //Returning false will prevent the closing of the dialog
                        //So return true
                        return true;
                    },
                    primary: true // Le bouton est celui sélectionné par défaut (primary bleu)
                },
                {
                    text: action2Title,
                    action: function (e) {
                        if (dialog2ActionCallack && callBackParams)
                            dialog2ActionCallack(2, callBackParams);
                        else if (dialog2ActionCallack)
                            dialog2ActionCallack(2);
                        //Returning false will prevent the closing of the dialog
                        //So return true
                        return true;
                    },
                    primary: false // Le bouton est celui sélectionné par défaut (primary bleu)
                }
    ];
    _showDialog(contentHtml, dialogActions);
}

//******************************************************************************************
// Auteur SST : NB Conseil
// Date : 15/05/2017
// Cette fonction est privée, ne pas l'appeler depuis l'extérieur
//******************************************************************************************
function _showDialog(contentHtml, dialogActions) {
    $("div#divDialog").kendoDialog({
        title: "GDM Web",
        closable: false,
        modal: true,
        content: contentHtml,
        actions: dialogActions
    });
    var dialog = $("div#divDialog").data("kendoDialog");
    dialog.content(contentHtml);
    $('div#divDialog').data("kendoDialog").open();
}


function showOkMessage(contentHtml, title, width) {
    let dialogActions = [
                {
                    text: 'Ok',
                    action: function (e) {
                        return true;
                    },
                    primary: true // Le bouton est celui sélectionné par défaut (primary bleu)
                }
    ];
    $("div#divDialog").kendoDialog({
        title: title,
        width : width,
        closable: false,
        modal: true,
        content: contentHtml,
        actions: dialogActions
    });
    var dialog = $("div#divDialog").data("kendoDialog");
    dialog.content(contentHtml);
    $('div#divDialog').data("kendoDialog").open();
}

//******************************************************************************************
// Ensemble de callBackl à ne pas utiliser
// Ils servent juste aux tests out-of-thebox de ce package
//******************************************************************************************

function dialogWizard() {
    showDialogOk("Vous entrer dans le processus de création d'une affaire."
        , Step_01_global_test_showDialogOkCallback);
}
function Step_01_global_test_showDialogOkCallback(params) {
    showDialogOkCancel("Ceci va créer tout le contexte relatif à l'affaire. Continuer ?"
   , Step_02_global_test_showDialogOkCancelCallbak1);
}
function Step_02_global_test_showDialogOkCancelCallbak1(params) {
    showDialogYesNo("Vous accepter les conditions d'utilisation de  GDM Web  ?",
        Step_03_global_test_showDialogYesNoCallbak);
}
function Step_03_global_test_showDialogYesNoCallbak(userResponse, params) {
    showDialogInputTextBox("Merci de saisir le code de l'affaire :",
        Step_04_global_test_showDialogInputTextBoxCallbak);
}
function Step_04_global_test_showDialogInputTextBoxCallbak(resultText, params) {
    let affaireId = resultText;
    showDialogOkCancel(kendo.format("La création de l'affaire \"{0}\" a réussi.\nVous voulez archiver une première version ?", affaireId)
   , Step_05_global_test_showDialogOkCancelCallbak2, affaireId);
}
function Step_05_global_test_showDialogOkCancelCallbak2(affaireId) {
    showDialogInputTextArea("Saisir le commentaire pour l'archivage : ",
            Step_06_global_test_showDialogInputTextAreaCallbak, affaireId);
}
function Step_06_global_test_showDialogInputTextAreaCallbak(resultText, affaireId) {
    let affaireComment = resultText;

    let contentHtml = "";
    contentHtml += " <form>";
    contentHtml += "   <div class=\"row\">";
    contentHtml += "        <div class=\"col-md-10\">";
    contentHtml += "            <label>Félicitations! L'affaire a été correctement archivée.<\label>";
    contentHtml += "        </div>";
    contentHtml += "   </div>";
    contentHtml += "   <div class=\"row\">";
    contentHtml += "        <div class=\"col-md-10\">";
    contentHtml += "            <label><b>Identifiant : </b>" + affaireId + "<\label>";
    contentHtml += "        </div>";
    contentHtml += "   </div>";

    contentHtml += "   <div class=\"row\">";
    contentHtml += "        <div class=\"col-md-10\">";
    contentHtml += "            <label class=\"col-md-5\"><b>Commentaire : </b>" + affaireComment + "<\label>";
    contentHtml += "        </div>";
    contentHtml += "   </div>";
    contentHtml += " </form>";

    showDialogOk(contentHtml);
}
