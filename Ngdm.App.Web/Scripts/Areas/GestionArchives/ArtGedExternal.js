var previewFile = true;
function ViewGedAction(appContext) {
    let urlArtGed = kendo.format("{0}ViewGedAction", urlGedPrefix);
    //Alleéger le viewmodel à envoyer au serveur (exemple delete dataItem.sourceDocument)
    //let ctx = cloneObject(appContext);
    //delete ctx.sourceDocument;
    //delete ctx.sourceDossier;
    //urlArtGed += "?" + $.param(ctx);
    let width = 1000;
    let height = 700;
    switch (appContext.UseCase) {
        case "UPLOAD_DOCUMENT":
            width = 1100;
            height = 300;
            break;
        case "SCAN_DOCUMENT":
            width = 580;
            height = 595;
            break;
        case "PREVIEW_FILE":
            width = 1250;
            height = "100%";
            break;
        case "PREVIEW_DOCUMENT":
            //Si la variable previewFile est true c'est à dire toujours afficher le document pdf en plein popup sans details
            //alors changer le nom d'use case à PREVIEW_FILE
            if (previewFile == true)
                appContext.UseCase = "PREVIEW_FILE";
            break;
    }
    navigationContext.loadGedUrlPopup(urlArtGed, appContext, "Gestion des Archives", width, height);
}



function CallGedAction(appContext) {
    let urlArtGed = kendo.format("{0}CallGedAction", urlGedPrefix);
    let ctx = cloneObject(appContext);
    delete ctx.sourceDocument;
    delete ctx.sourceDossier;
    let result = false;
    ShowSpinner();
    $.post({
        url: urlArtGed,
        data: ctx,
        async: false,
        //crossDomain: true,
        success: function (data) {
            HideSpinner();
            console.log("response from NbcGed : data", data)
            if (data.success) {
                let docItem = data.dataItem;
                console.log("dataItem", docItem);
                ////besoin de call back 
                //switch (ctx.UseCase) {
                //    case "UPDATE_DOCUMENT":
                //        viewModelDocumentArchive.save();
                //        break;
                //    case "UPDATE_FOLDER":
                //        RefreshGrid("GridDossierArchive")
                //        DataSaved();
                //        break;
                //}
                result = true;
            } else {
                console.log("erreur", data.message);
                generateWithModal(data.message, 'error');
                result = false
            }
        }
    })
    return result;
}

function ToGedAppContextDossierArchive(useCase, vmDoss) {

    let vmAppContext = {
        UseKendoWindow: false,
        ClientApp: 'GDM',
        OPER_CODE_GDM: currentUserProfile.UserLogin,
        OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
        TenantID: currentUserProfile.UserSocieteLoginId,
        UseCase: useCase,
        EmailSource: currentUserProfile.UserEmail
    };
    vmAppContext.dNomTal = vmDoss.TALE_ARCH_NOM;
    vmAppContext.dPrenTal = vmDoss.TALE_ARCH_PREN;
    //Proprieté De Cindoc
    vmAppContext.dIdTal = vmDoss.TALE_ARCH_ID;
    vmAppContext.dRang = vmDoss.DOSS_RANG;
    vmAppContext.dType = vmDoss.DOSS_TYPE;// --> AFF, MAN, .... 
    vmAppContext.dRange = vmDoss.DOSS_RANG_STAT;
    vmAppContext.dDatRan = vmDoss.DOSS_RANG_DATE;
    vmAppContext.dArmo = vmDoss.DOSS_RANG_ARMO;
    vmAppContext.dDesRang = vmDoss.DOSS_RANG_MOUV;
    vmAppContext.dArch = vmDoss.DOSS_ARCH_STAT;
    vmAppContext.dBoite = vmDoss.BOIT_CODE;
    vmAppContext.dDatArch = vmDoss.DOSS_ARCH_DATE;
    vmAppContext.dDesArch = vmDoss.DOSS_ARCH_MOUV
    vmAppContext.dGDM = vmDoss.DOSS_AFFA_GDM;
    vmAppContext.dCodeAff = vmDoss.DOSS_AFFA_ID;
    vmAppContext.dNomCont = vmDoss.DOSS_CONT_LIBE;
    vmAppContext.dIdCont = vmDoss.DOSS_CONT_ID;
    vmAppContext.dTitOeuv = vmDoss.DOSS_TITR_OEUV;
    vmAppContext.dIdOeuv = vmDoss.DOSS_OEUV_ID;
    vmAppContext.dCateOeu = vmDoss.CATE_OEUV_CODE;
    vmAppContext.dActi = vmDoss.ACTI_CODE;
    vmAppContext.dPour = vmDoss.DOSS_POUR;

    return vmAppContext
}


//Pour les  documents Archives Affaires
function ToGedAppContext(useCase, vmDossier, vmDocument) {
    let vmDoss = cloneObject(vmDossier);
    let vmDoc = cloneObject(vmDocument);

    vmDoss = toJsonDates(vmDoss);
    vmDoc = toJsonDates(vmDoc);
    let vmAppContext = ToGedAppContextDossierArchive(useCase, vmDoss)
    //dOCUEMENT 
    if (vmDoc != null) {
        if (vmDoc.DOAR_ID != 0)
            vmAppContext.aIDDoc = vmDoc.DOAR_ID;
        vmAppContext.aDatClas = vmDoc.DOAR_DATE_CLASS
        vmAppContext.aScanne = vmDoc.DOAR_NUME_STAT
        vmAppContext.aDatScan = vmDoc.DOAR_DATE_NUME
        vmAppContext.aDatDoc = vmDoc.DOAR_DATE_DOCU
        //Pour les docs Acte notorité recupere la valeur du champs TYDA_CODE sinon COTY_CODE
        if (vmDoss.DOSS_TYPE == "ACN") {
            vmAppContext.aType = vmDoc.TYDA_CODE
        } else {
            vmAppContext.aType = vmDoc.COTY_CODE //--> TypeDoc  CTR, LET, ....
        }
        vmAppContext.aDesc = vmDoc.DOAR_COMM
        vmAppContext.aTitre = vmDoc.DOAR_DESC
        // car on peut pas modifier le coty_code : PK
        // vmAppContext.ancienTypeDocument = vmDoc.AncienTypeDocument
    }
    // SST & YTR  : persists source objects
    vmAppContext.sourceDossier = vmDoss;
    vmAppContext.sourceDocument = vmDoc;
    return vmAppContext;
}

//Pour les  documents Archives mandat
function ToGedAppContextDocumentMandat(useCase, vmDossier, vmDocument) {
    let vmDoss = cloneObject(vmDossier);
    let vmDoc = cloneObject(vmDocument);

    vmDoss = toJsonDates(vmDoss);
    vmDoc = toJsonDates(vmDoc);

    let vmAppContext = ToGedAppContextDossierArchive(useCase, vmDoss)
    //dOCUEMENT 
    if (vmDoc != null) {
        if (vmDoc.DOAR_ID != 0)
            vmAppContext.aIDDoc = vmDoc.DOAR_ID;
        vmAppContext.aDatClas = vmDoc.DOAA_DATE_CLASS
        vmAppContext.aScanne = vmDoc.DOAA_NUME_STAT
        vmAppContext.aDatScan = vmDoc.DOAA_DATE_NUME
        vmAppContext.aDatDoc = vmDoc.DOAA_DATE_DOCU
        vmAppContext.aType = vmDoc.TYDM_CODE //--> TypeDoc  CTR, LET, ....
        vmAppContext.aDesc = vmDoc.DOAA_COMM
        vmAppContext.aTitre = vmDoc.DOAA_DESC
        vmAppContext.aIDDoc = vmDoc.DOAR_ID;
        //vmAppContext.dTitOeuv = vmDoc.METI_CODE
    }
    return vmAppContext;
}

//Pour les  documents Archives Decomptes
function ToGedAppContextDocumentDecompte(useCase, vmDossier, vmDocument) {
    let vmDoss = cloneObject(vmDossier);
    let vmDoc = cloneObject(vmDocument);

    vmDoss = toJsonDates(vmDoss);
    vmDoc = toJsonDates(vmDoc);

    ////YTR:Seulement dans les uses cases qui passent par viewGedAction
    ////on doit serialiser les date sous format (MM/dd/yyyy)
    ////car la culture du format date du deserializer coté serveur est US
    //switch (useCase) {
    //    case "PREVIEW_DOCUMENT":
    //    case "PREVIEW_FOLDER":
    //    case "SCAN_DOCUMENT":
    //    case "UPLOAD_DOCUMENT":
    //        vmDoss = toJsonGedDates(vmDoss);
    //        vmDoc = toJsonGedDates(vmDoc);
    //        break;
    //}

    let vmAppContext = ToGedAppContextDossierArchive(useCase, vmDoss);
    vmAppContext.dGDM = "O";
    //DOCUEMENT 
    if (vmDoc != null) {
        vmAppContext.aDatClas = vmDoc.DOAA_DATE_CLASS;
        vmAppContext.aScanne = vmDoc.DOAA_NUME_STAT;
        vmAppContext.aDatScan = vmDoc.DOAA_DATE_NUME;
        vmAppContext.aDatDoc = vmDoc.DOAA_DATE_DOCU;
        vmAppContext.aType = vmDoc.TYDD_CODE;//--> TypeDoc  DEC, AUT, ....
        vmAppContext.aDesc = vmDoc.DOAA_COMM;
        vmAppContext.aTitre = vmDoc.DOAA_DESC;
        vmAppContext.aIDDoc = vmDoc.DOAR_ID;
    }
    return vmAppContext;
}

//Pour les  documents Archives Financement (Oeuvre)
function ToGedAppContextDocumentFinance(useCase, vmDossier, vmDocument) {
    let vmDoss = cloneObject(vmDossier);
    let vmDoc = cloneObject(vmDocument);

    vmDoss = toJsonDates(vmDoss);
    vmDoc = toJsonDates(vmDoc);

    ////YTR:Seulement dans les uses cases qui passent par viewGedAction
    ////on doit serialiser les date sous format (MM/dd/yyyy)
    ////car la culture du format date du deserializer coté serveur est US
    //switch (useCase) {
    //    case "PREVIEW_DOCUMENT":
    //    case "PREVIEW_FOLDER":
    //    case "SCAN_DOCUMENT":
    //    case "UPLOAD_DOCUMENT":
    //        vmDoss = toJsonGedDates(vmDoss);
    //        vmDoc = toJsonGedDates(vmDoc);
    //        break;
    //}

    let vmAppContext = ToGedAppContextDossierArchive(useCase, vmDoss);
    vmAppContext.dGDM = "O";
    vmAppContext.dIdOeuv = vmDoc.OEUV_ID;
    //DOCUEMENT 
    if (vmDoc != null) {
        vmAppContext.aIDDoc = vmDoc.DOAR_ID;
        vmAppContext.aDatClas = vmDoc.DOAR_DATE_CLASS;
        vmAppContext.aScanne = vmDoc.DOAR_NUME_STAT;
        vmAppContext.aDatScan = vmDoc.DOAR_DATE_NUME;
        vmAppContext.aDatDoc = vmDoc.DOAR_DATE_DOCU;
        vmAppContext.aType = vmDoc.TYDF_CODE;//--> TypeDocFIN   AUT, ....
        vmAppContext.aTitre = vmDoc.DOAR_DESC;
        vmAppContext.aDesc = vmDoc.DOAR_COMM;

    }
    return vmAppContext;
}
function GetNBCGedResult(appContext) {
    switch (viewModelContext.ecranAppelant()) {
        case "TabGDATalentAffaire":
        case "TabGDATalentMandat":
        case "TabTalentListe":
        case "TabClauseListe":
        case "TabAffaireClauses":
        case "TabOeuvreListe":
        case "TabTalentOeuvres":
            appContext.UseCase = "GET_DOCUMENT"
            break;
    }

    let urlArtGed = kendo.format("{0}CallGedAction", urlGedPrefix);
    let ctx = cloneObject(appContext);
    delete ctx.sourceDocument;
    delete ctx.sourceDossier;
    ShowSpinner();
    $.post({
        url: urlArtGed,
        data: ctx,
        async: false,
        success: function (data) {
            HideSpinner();
            console.log("response from NbcGed : data", data)
            if (data.success) {
                console.log("data success = ", data.success);
                switch (viewModelContext.ecranAppelant()) {
                    case "TabGDATalentAffaire":
                        UpdateDocumentArchiveScanned_CallBack();
                        break;
                    case "TabGDATalentMandat":
                        UpdateDocumentMandatScanned_CallBack();
                        break;
                    case "TabTalentListe":
                        UpdateDocumentActeNotoriteScanned_CallBack(appContext.sourceDocument);
                        break;
                    case "TabClauseListe":
                    case "TabAffaireClauses":
                        if (appContext.aScanne == "E")
                            UpdateDocumentDecompteUploaded_CallBack();
                        else
                            UpdateDocumentDecompteScanned_CallBack();
                        break;
                    case "TabOeuvreListe":
                    case "TabTalentOeuvres":
                        if (appContext.aScanne == "E")
                            UpdateDocumentFinanceUploaded_CallBack();
                        else
                            UpdateDocumentFinanceScanned_CallBack();
                        //UpdateDocumentFinanceScanned_CallBack();
                        break;
                }

            } else {
                console.log("erreur", data.message);
                generateWithModal("Echec" + data.message, 'error');

            }
        }
    })
}


function toJsonGedDates(obj) {
    if (null == obj || "object" != typeof obj) return obj;
    for (var attr in obj) {
        // Si le nom du champs ne comporte pas _DATE, on continue
        if (attr.indexOf("_DATE") == -1 && attr.indexOf("DATE_") == -1)
            continue;

        // On extrait la valeur brute du champs
        let date = obj[attr];
        if (date == null)
            continue;
        try {
            // On essaye de convertir en un vrai objet Date
            let dateValue = kendo.parseDate(date);
            if (dateValue == null)
                continue;
            // SST 26/05/2017
            // On sérialize la chaîne en date fr pour que çà rentre dans le ViewModel C# 
            // Lors de l'action Save
            // (Pour résoudre l'issue des dates avec toJSON sur lequel les équipes kendo n'ont toujours pas de réponse) 
            obj[attr] = kendo.format("{0:MM/dd/yyyy}", dateValue);
        }
        catch (e) {
            // Si ce n'est pas une date valide, on continue
            continue;
        }
    }
    return obj;
}