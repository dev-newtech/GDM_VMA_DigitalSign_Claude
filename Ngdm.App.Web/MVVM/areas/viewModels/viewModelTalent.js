var viewModelTalent = {};
// cet objet sert à garder les anviennes prop values de l'objet avant
// le bindong et avant la saisie utilisateur
// peut aider bcp si on veut annuler une valeur
// ou la comparer par rapport à l'ancienne valeur
var talentRawDataItem = {};
var viewModelTalentClass = kendo.data.ObservableObject.extend({

    init: function (rawDataItem) {
        // Initialisation de l'affichage des onglets Adresses
        this.initAdresseSettings(rawDataItem);
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    kendoWindowParcoursPro: null,
    isModifCompta() {
        return PeutModifierCompta().modifCompta;
    },
    isModifComptaCV() {
        return PeutModifierCompta().modifComptaCV;
    }
    , isChampsComptaEnabled() {
        if (this.isModifCompta())
            return false;
        else
            return this.isEditable; // car c'est des champs
    },
    taleHistTvaListDataSource() {
        return this.TALE_HIST_LIST;
    },
    acceptFraisAbatt() {
        if (this.TALE_FRAIS_REEL_ACCE_BOOL) {
            this.set("TALE_FRAIS_REEL_REFU_BOOL", false);
        }
    },
    refuseFraisAbatt() {
        if (this.TALE_FRAIS_REEL_REFU_BOOL) {
            this.set("TALE_FRAIS_REEL_ACCE_BOOL", false);
        }
    }
    , dataBind() {
        //$("#photoTalent").attr("src", (this.TALE_PHOTO_PATH != null) ? this.TALE_PHOTO_PATH : "~/TalentPhotos/IMG_default.jpg");
        //Initialiser le kendo upload pour ajouter la photo du talent
        viewModelTalent.set("TALE_PHOTO_PATH", this.TALE_PHOTO_PATH + "?ts=" + new Date().getTime());
        kendo.ui.Upload.fn._supportsDrop = function () { return false; }
        $("#photoTalentUpload").kendoUpload({
            localization: { select: "..." },
            async: {
                saveUrl: urlUploadPhotoTalent,
                autoUpload: true
            },
            showFileList: false,
            multiple: false,
            upload: onUploadPhotoTalent,
            select: onSelectPhotoTalent,
            success: onPhotoTalentUploadSuccess,
            enabled: (this.get('isEditable') && (this.IsNewTalent == false)),
            // remove: onRemoveLocalFich,
        });

        let tabStrip = $("#talentTabStrip").data("kendoTabStrip");
        if (this.isModifCompta()) {
            for (var i = 0; i < 5; i++) {
                let tab = tabStrip.tabGroup.children("li").eq(i);
                tabStrip.enable(tab, false);
                if (i == 2) {
                    tabStrip.select(tab);
                    tabStrip.enable(tab, true);
                }
            }
        } else if (this.isModifComptaCV()) {
            for (var i = 0; i < 5; i++) {
                let tab = tabStrip.tabGroup.children("li").eq(i);
                tabStrip.enable(tab, false);
                if (i == 1) {
                    tabStrip.select(tab);
                    tabStrip.enable(tab, true);
                }
            }
        } else {
            // on sélectionne par défaut le 1er onglet
            let firstTab = tabStrip.tabGroup.children("li").eq(0);
            tabStrip.select(firstTab);
        }
        if (currentUserProfile.UserGroup == "A") {
            let tab = tabStrip.tabGroup.children("li").eq(2);
            tabStrip.enable(tab, true);
        }
        this.setOngletAdrFisc();
        if (this.TALE_BANC_RIB != null && this.TALE_BANC_RIB.trim() != "") {
            let rib = this.TALE_BANC_RIB.split(' ');
            this.set("BANQUE", rib[0]);
            this.set("GUICHET", rib[1]);
            this.set("COMPTE", rib[2]);
            this.set("CLE", rib[3]);

        }
        this.NRCSChanged();
    }
    , setOngletAdrFisc() {
        // cacher l'adresse fiscale si elle est identique à l'adresse de correspondance
        let tabStripCtrl = $("#talentTabStrip").data("kendoTabStrip");
        let adrFiscTab = $(tabStripCtrl.items()[4]);
        if (this.TALE_ADR_CORR_FISC_IDENTIQUE) {
            adrFiscTab.hide();
        } else {
            adrFiscTab.show();
        }
    }
    , copyAdrCorrToFisc() {
        // SST  : 11/04/20018
        // http://nbconseil-helpdesk.com/webroot/uploads/1_1523350508.png
        this.set("TALE_ADRE_FISC.ADRE_ADR1", this.TALE_ADRE_CORR.ADRE_ADR1)
        this.set("TALE_ADRE_FISC.ADRE_CP", this.TALE_ADRE_CORR.ADRE_CP)
        this.set("TALE_ADRE_FISC.ADRE_VILL", this.TALE_ADRE_CORR.ADRE_VILL)
        this.set("TALE_ADRE_FISC.PAYS_CODE", this.TALE_ADRE_CORR.PAYS_CODE)
    }
    , selectTab(e) {
        let text = $(e.item).children(".k-link").text();
        let libelleSaveNew = "{0} : Vous devez d'abord enregistrer le nouveau talent";
        // Au click sur l'onglet Etat on déclenche la fonction etat
        switch (text) {
            case "Transfert":
                if (this.IsNewTalent) {
                    generateWithModal(kendo.format(libelleSaveNew, text), "error");
                    e.preventDefault();
                } else {
                    RefreshGrid("GridTalentHistorique_Transfere");
                }
                break;
            case "Archive Mandat":
                if (this.IsNewTalent) {
                    generateWithModal(kendo.format(libelleSaveNew, text), "error");
                    e.preventDefault();
                }
                break;
        }
    }
    , openParcoursPro: function (divItem) {
        let profTitle;
        if (divItem != "divRenseignementComplementaire") {
            divItem = "divParcoursPro";
            profTitle = kendo.format("Parcours professionnel de {0}", this.TalentFullName);
            $('#InputTalParcProf').val(this.TALE_PARC_PROF);
        } else
            profTitle = kendo.format("Renseignements complémentaires du CV de  {0}", this.TalentFullName);
        viewModelTalent.set("isEditable", true)
        navigationContext.loadPopupDiv(divItem, profTitle);
    }
    , saveInfoTalent() {
        console.log("this.TALE_PARC_PROF", this.TALE_ID)
        console.log("viewModelTalent.TALE_PARC_PROF", viewModelTalent.TALE_ID)
        console.log("this.TALE_PARC_PROF", this.TALE_PARC_PROF)
        console.log("viewModelTalent.TALE_PARC_PROF", viewModelTalent.TALE_PARC_PROF)
        ShowSpinner()
        let self = this;
        $.post({
            url: urlSaveInfoTalent,
            data: {
                idTalent: viewModelTalent.TALE_ID,
                ParcoursPro: this.TALE_PARC_PROF,
                RenseingementComplementaire: this.TALE_SIGN_LIBR
            },
            success: function (response) {
                DataSaved();
                HideSpinner();
                if (response) {
                    viewModelTalent.TALE_PARC_PROF = self.TALE_PARC_PROF;
                    viewModelTalent.TALE_SIGN_LIBR = self.TALE_SIGN_LIBR;
                }
                self.closeInfoSupplementaire();
                self.closeParcoursPro();                
            },
            error: function (err) {
                HideSpinner();
                console.log("erreur : ", err)                
                self.closeParcoursPro();                
            }
        })

    },
    cancelRenseignementComplementaire() {
        this.set("TALE_SIGN_LIBR", talentRawDataItem.TALE_SIGN_LIBR);
        $("div#divRenseignementComplementaire").data("kendoWindow").close();
    }
    , initAdresseSettings: function (rawDataItem) {
        let taleAdresseCORR_FISC_IDENTIQUE = "";
        //if (rawDataItem.IsNewTalent == false) { // Modification d'un talent existant
        // On compare les adresses
        //taleAdresseCORR_FISC_IDENTIQUE = JSON.stringify(rawDataItem.TALE_ADRE_CORR) == JSON.stringify(rawDataItem.TALE_ADRE_FISC);
        taleAdresseCORR_FISC_IDENTIQUE = rawDataItem.TALE_ADRE_CORR.ADRE_ADR1 == rawDataItem.TALE_ADRE_FISC.ADRE_ADR1;
        //} else {

        //}
        rawDataItem.TALE_ADR_CORR_FISC_IDENTIQUE = taleAdresseCORR_FISC_IDENTIQUE;
    },
    ecranDetailTitle: function () {
        let title = "";
        if (this.IsNewTalent) {
            title = "Ajout d'un talent"
        } else {
            title = kendo.format("Modification de {0}", this.get("TalentFullName"));
        }
        return title;
    },
    close() {
        // Montrer la liste
        $("div#talentList").slideDown();
        // Cacher la zone Détails
        $("div#talentDetails").slideUp();
    }
    , beforeSave() {
        if (this.TALE_ADR_CORR_FISC_IDENTIQUE) {
            this.copyAdrCorrToFisc()
        }

        if (NeoValidate("#talentDetailView") == false) {
            return;
        }
        let data = { nomTalent: this.TALE_PSEU_NOM, prenomTalent: this.TALE_PSEU_PREN, codeSte: this.SOCI_CODE };
        ShowSpinner();
        $.ajax({
            url: urlTalentExisteDansSte,
            data: data,
            success: function (resultat) {
                HideSpinner();
                console.log("(resultat.existantId", resultat)
                if (resultat.existantId != 0) {
                    let message = kendo.format("Il existe un talent dénommé {0} dans d'autre société. Voulez-vous mettre à jour ses adresses de correspondance et fiscale?", data.nomTalent + " " + data.prenomTalent);
                    showDialogYesNo(message, SaveTalentWithOtherSoc, resultat.existantId);
                } else {
                    SaveTalent();
                }
            }
        });

    }
, genereMotCle() {
    if (!this.CIVI_CODE) {
        HideSpinner();
        generateWithModal('La civilité est obligatoire pour la création du mot-clé', 'error');
        return;
    }
    let self = this;
    setElemProgress("TALE_CODE", true);
    $.ajax({
        url: urlTalentCreerMotCle,
        data: { nom: this.TALE_PSEU_NOM, pren: this.TALE_PSEU_PREN, sexe: this.TALE_SEXE },
        success: function (resultat) {
            setElemProgress("TALE_CODE", false);
            HideSpinner();
            if (!resultat.motValide) {
                generateWithModal(resultat.erreur, 'error');
            } else {
                self.set("TALE_CODE", resultat.motCle);
            }
        }
    });
}
 , partageParActivite() {
     if (this.TALE_FLAG_PART_BOOL && this.STAT_TALE_CODE != "EFF") {
         generateWithModal("Impossible de demander le partage pour un talent avec le statut '" + $("#STAT_TALE_CODE").data("kendoDropDownList").text() + "'.", 'error');
         this.set("TALE_FLAG_PART_BOOL", false);
     }
 }
  , save(existantId) {
      ShowSpinner()
      let self = this;
      $.post({
          url: urlTalentSave,
          data: this.getJSON(),
          success: function (response) {
              HideSpinner();
              if (response.success == false) {
                  console.log("displaySaveErrors", response.errors);
                  displaySaveErrors(response.errors);
              } else {
                  // En mode création
                  if (self.IsNewTalent) {
                      // Message success création de donnée
                      DataCreated("GridTalent", response.itemId)
                      // Rafraîchir et en même temps filtrer l'enregistrement qu'on vient de créér
                      filterGridByItemId("GridTalent", response.itemId)
                  } else { // En mode modification
                      DataSaved();
                      // Rafraîchir et en même temps filtrer l'enregistrement qu'on vient de mettre à jour
                      //filterGridByItemId("GridTalent", response.itemId)
                      RefreshGridWithArgs("GridTalent", "SelectDataRowOnLoad", "TALE_ID", response.itemId);
                  }
                  if (existantId) {
                      self.CopieTalentAdresses(self.TALE_ID, existantId);
                  }

                  // Fermer l'écran
                  self.close();
              }
          }
      });
  }
    , CopieTalentAdresses(idFrom, idTo) {
        $.post({
            url: urlTalentCopieAdresse,
            data: { idFrom: idFrom, idTo: idTo },
            success: function (response) {
                if (response.etat == "success") {
                    generateWithModal("Adresses talent dans l'autre société sont mises à jour!", "success");
                } else {
                    generateWithModal("Problème de mise à jour des adresses dans l'autre société!", "error");
                }
            }
        });
    }
    , closeParcoursPro: function (win) {
        $("div#divParcoursPro").data("kendoWindow").close()
    },
    closeInfoSupplementaire: function (win) {
        $("div#divRenseignementComplementaire").data("kendoWindow").close()
    },
    cancelParcoursPro: function () {
        this.set("TALE_PARC_PROF", talentRawDataItem.TALE_PARC_PROF);
        this.closeParcoursPro();
    },
    getJSON: function () {
        let item = this.toJSON();
        //MCA 11/07/2018
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/564
        item.TALE_ADRE_CORR = toJsonDates(item.TALE_ADRE_CORR);
        item.TALE_ADRE_FISC = toJsonDates(item.TALE_ADRE_FISC);
        //easy way to get a clean copy
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        delete item.TALE_HIST_LIST; //remove an extra property - çà peut être utilise pour alléger le post
        delete item.TALE_ARCH_MAND;
        delete item.TALE_ADRE_CORR.ADRE_CREA;
        delete item.TALE_ADRE_FISC.ADRE_CREA;
        delete item.TALE_ADRE_CORR.ADRE_MODI;
        delete item.TALE_ADRE_FISC.ADRE_MODI;
        delete item.DOSS_ACT_NOT;
        delete item.DOSS_ARCHIVE;


        // Enlever les info inutiles des sous-objets Sports
        item.TALE_SPOR.forEach(function (vmSport, index) {
            delete vmSport.SPOR_DATE_CREA;
            delete vmSport.SPOR_DATE_MODI;
        });

        // Enlever les info inutiles des sous-objets Langues
        item.TALE_LANG.forEach(function (vmLangue, index) {
            delete vmLangue.LANG_DATE_CREA;
            delete vmLangue.LANG_DATE_MODI;
        });

        // SST & NBA 07/07/2017
        // Cauchemar javascript decimal values lots du post ajax
        // sont à null côté Controller
        item.TALE_COMP_TVA_N = toJsonDecimal(item.TALE_COMP_TVA_N);
        item.TALE_COMP_TVA_M = toJsonDecimal(item.TALE_COMP_TVA_M);
        // Si Adr identique fusion CORR -> FISC
        if (item.TALE_ADR_CORR_FISC_IDENTIQUE) {
            item.TALE_ADRE_FISC = cloneObject(item.TALE_ADRE_CORR);
        }
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
    ,

    isArchiveActNotaEnabled() {
        return this.get('isEditable') && (!this.IsNewTalent) && (this.get('STAT_TALE_CODE') == "DCD" || this.get('STAT_TALE_CODE') == "DCG") && (!this.get('hasDocumentActNotorite'));
    },
    acteIsExiste() {
        return this.get('isEditable') && (!this.IsNewTalent) && (this.get('STAT_TALE_CODE') == "DCD" || this.get('STAT_TALE_CODE') == "DCG") && this.get('hasDocumentActNotorite');
    },

    isBtnArchiveEnabled() {
        return (!this.DOSS_ARCHIVE.IsNewDoss_Archive);
        return (!this.DOSS_ARCHIVE.IsNewDoss_Archive);
    },

    archiverAcnClick() {
        $.post({
            url: urlTalentGetDocActNotorite,
            data: { idTalent: this.TALE_ID },
            success: function (response) {
                if (response.success) {
                    fnNumeriserDocumentActNotorite(response.dossierItem, response.docItem);
                }
            }
        });

    },
    NRCSChanged() {
        NumSSChange(this);
    },

    //Onglet Archive Mandat
    isCommentsVisible: true,
    //boutton Archive Mandat pour afficher la liste des document du dossier 
    previewArchiveFolder: function () {
        let appContext = {
            UseKendoWindow: false,
            ClientApp: 'GDM',
            OPER_CODE_GDM: currentUserProfile.UserLogin,
            OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
            TenantID: currentUserProfile.UserSocieteLoginId,
            UseCase: "PREVIEW_FOLDER",
            dIdTal: this.DOSS_ARCHIVE.TALE_ARCH_ID,
            dType: this.DOSS_ARCHIVE.DOSS_TYPE,
            dRang: this.DOSS_ARCHIVE.DOSS_RANG,
            dNomTal: this.TALE_NOM,
            dPrenTal: this.TALE_PREN,
            dTitOeuv: this.DOSS_ARCHIVE.DOSS_TITR_OEUV
        };
        ViewGedAction(appContext);
    },
    previewArchiveBtnTitre() {
        return "  Archive Mandat";
    },
    onClickImageTalent() {
        if (this.isEditable) {
            $("#photoTalentUpload").click();
        }
    },
    onChangeIban(){
        document.getElementById('TALE_BANC_IBAN').addEventListener('input', function (e) {
            e.target.value = e.target.value.replace(/[^\da-zA-Z]/g, '').replace(/(.{4})/g, '$1 ').toUpperCase().trim();
        });
    }

});
