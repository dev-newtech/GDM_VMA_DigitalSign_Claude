menuCtxComptabilite = {
    fnMajTvaTalentAyDroit: function () {
        // TO DO YTR 17/04/2018
        ShowSpinner();
        $.post({
            url: urlTalentMajTva,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    generateWithModal("Probléme lors de la mise à jour des Dates TVA Talent et Ayant droit", "error");
                }
                else {
                    generateWithModal("Les Dates TVA Talent et Ayant droit ont été modifiés", "success");
                }
            }
        });
    }
}

menuCtxParametrage = {
    fnPurgePlanning: function () {
        // TO DO YTR 18/04/2018
        let urlPurgePlanning = urlMvvmViewsPopupBaseUrl + "/PurgePlanning.html";
        navigationContext.loadUrlPopupMvvm(urlPurgePlanning, "PopupPurgePlaning", null,
            "Purge des plannings", 550, 250);
    },

    fnPlafondTVA: function () {
        let urlPlafondTVA = urlMvvmViewsPopupBaseUrl + "/PlafondTVA.html";
        let urlPlafond = urlWebApiServiceBaseUrl + "/GetPlafondTVA";
        ShowSpinner();
        $.get({
            url: urlPlafond,
            success: function (response) {
                HideSpinner();
                navigationContext.loadUrlPopupMvvm(urlPlafondTVA, "PopupPlafondTVA", response,
                    "Saisie Plafond TVA", 450, 200);
            }
        });
    },

    fnMiseaJourIdPlurimedia: function () {
        let urlUpdatePlurimedia = urlMvvmViewsPopupBaseUrl + "/MiseAjourIdPlurimedia.html";
        navigationContext.loadUrlPopupMvvm(urlUpdatePlurimedia, "PopupMiseAjourPlurimedia", null,
            "Mise à jour id plurimédia", 500, 300);
    },
    fnGroupeMailing: function () {
        let urlGroupeMailing = urlMvvmViewsPopupBaseUrl + "/GroupeMailing.html";
        navigationContext.loadUrlPopupMvvm(urlGroupeMailing, "PopupGroupeMailing", null,
            "Groupe mailing", 800, 520);
    }
}