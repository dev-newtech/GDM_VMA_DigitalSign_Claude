var viewModelCFCriteria = null;
var viewModelCFCriteriaClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    CFData: null,
    CFStat: null,
    TypeFactureListDataSource: ["Commission", "Talent"],

    AnneeListDataSource: function () {
        let anneeCourant = moment().year();
        let result = [];
        for (var i = anneeCourant; i >= 2001; i--) {
            // add to array:
            var annesuivante = i+1;
            result.push(i.toString() + " - " + annesuivante.toString());
        }
        return result;
    },
    //MoisListDataSource: ["Janvier", "Février", "Mars", "Avril", "Mai", "Juin", "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre"],
    MoisListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListMois",
                dataType: "json"
            }
        }
    }),
    CategorieListDataSource: function () {
        let categorie = ["Par Talent", "Par Contractant", "Par Agent", "Par Comptable"];
        return categorie;
    },
    RegleeListDataSource: function () {
        let list = [
            { value: "", libelle: "Toutes" },
            { value: "oui", libelle: "Réglées" },
            { value: "non", libelle: "Non réglées" }
            ];
        return list;
    },
    isCboAnneeEditable() { return this.get("CFData.Type_Facture_Data") != null },
    isCboMoisEditable() { return (this.get("CFData.Annee_Data") != null && this.get("CFData.Annee_Data") != "Choisissez année") },

    dataBind() {

        $("#CFTabStrip").kendoTabStrip({
            animation: { open: { effects: "fadeIn" } },
            dataTextField: "Name",
            dataContentUrlField: "ContentUrl",
            dataSource: [{
                Name: "Données",
                ContentUrl: urlMvvmViewsAreaBaseUrl + "/CFCriteriaData.html"
            },
            {
                Name: "Statistiques",
                ContentUrl: urlMvvmViewsAreaBaseUrl + "/CFCriteriaStatistique.html"
            }],
            //select: function (e) {
            //    viewModelCFCriteria.onSelectTabstripCF(e);
            //},
            dataBound: function (e) {
                e.sender.select(0);
            },
            contentLoad: function (e) {
                viewModelCFCriteria.onContentLoadTabstripCF(e);
            },
        }).data("kendoTabStrip");


    },

    onContentLoadTabstripCF(e) {
        let text = $(e.item).children(".k-link").text();
        switch (text) {
            case "Données":
                this.set('CFData', { Type_Facture_Data: "Commission", Reglee : "" });
                kendo.bind($("#divCFCriteriaData"), this);
                break;
            case "Statistiques":
                this.set('CFStat', { Type_Facture_Stat: "Commission", Reglee: "" });
                kendo.bind($("#divCFCriteriaStat"), this);
                break;
        }
    },
    onExcelExportCF: function (e) {

        //Verifier s'il y'a de données dans la grid avant l'export excel 
        if ($("#gridCFCritere").data("kendoGrid").dataSource.data().length == 0) {
            generateWithModal("Pas de données à exporter!", "warning");
            e.preventdefault();
            return;
        }
        //generer le nom du document excel à exporter
        e.workbook.fileName = kendo.format("ListFactures_{0}", currentUserProfile.UserLogin);
        let sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.name = "Liste Factures";

        //Creation de la chaine à mettre dans l'entete du document selon les filtres
        let titreTextHeader = "";
        let filtreTextHeader = "";
        let rowsHeight = 30;
        filtreTextHeader += kendo.format("Société:  {0} ", currentUserProfile.UserSocieteLibelle);

        if (this.CFData.Date_Debut_Data != null && this.CFData.Date_Fin_Data != null) {
            filtreTextHeader += kendo.format("\r Factures entre : {0} et {1} ", moment(this.CFData.Date_Debut_Data).format("DD/MM/YYYY"), moment(this.CFData.Date_Fin_Data).format("DD/MM/YYYY"));
            rowsHeight = 40;
        } else {
            if (this.CFData.Date_Debut_Data != null) {
                filtreTextHeader += kendo.format("\r Factures du : {0} ", moment(this.CFData.Date_Debut_Data).format("DD/MM/YYYY"));
                rowsHeight = 40;
            } else {
                if (this.CFData.Annee_Data != null) {
                    filtreTextHeader += kendo.format(" \r Année: {0} ", this.CFData.Annee_Data);
                    if (this.CFData.Mois_Data != null) {
                        filtreTextHeader += kendo.format("  Mois: {0}  ", this.CFData.Mois_Data);
                    }
                    rowsHeight = 40;
                }
            }
        }
        if (this.CFData.TypeEch_Data != null) {
            filtreTextHeader += kendo.format("\r Type echéance: {0} ", this.CFData.TypeEch_Data);
            if (this.CFData.Prologation_Data == true) {
                filtreTextHeader += " Avec prolongation";
            }
            rowsHeight = 60;
        } else {
            if (this.CFData.Prologation_Data == true) {
                filtreTextHeader += "\r Avec prolongation";
                rowsHeight = 70;
            }
        };

        if (this.CFData.Categorie_Data != null && this.CFData.ItemFilter_Data != null) {
            titreTextHeader = kendo.format("{0}: {1} \r", this.CFData.Categorie_Data, this.CFData.ItemFilter_Data.ItemLabel);
        }
        if (this.CFData.Affa_Id_Data != null) {
            titreTextHeader += kendo.format("Affaire: {0}", this.CFData.Affa_Id_Data.ItemLabel);
        }
        // TO DO YTR 
        //If cboListeAffaires.Text <> "" And cboListeAffaires.Text <> "Choisissez une Affaire" Then
        //If sCategorie <> "" Then sCategorie = sCategorie & "\"
        //sCategorie = sCategorie & " Affaire: " & cboListeAffaires.Text
        //heightRow = 30
        //End If
        //Creation du Header du document excel
        sheet.rows.unshift(
            {
                cells: [
                    {
                        value: titreTextHeader,
                        fontSize: 15,
                        colSpan: 6,
                        color: "#FF0000",
                    }, {
                        value: filtreTextHeader,
                        fontSize: 16,
                        colSpan: 4,
                        textAlign: "left",
                        color: "#008000",
                    }
                ],
                height: rowsHeight
            });
        //Modifier les coulours des cellules du footer
        let rows = sheet.rows;
        for (let rowIndex = 2; rowIndex < rows.length; rowIndex++) {
            let row = rows[rowIndex];
            if (row.type == "group-footer" || row.type == "footer") {
                for (let ci = 0; ci < row.cells.length; ci++) {
                    let cell = row.cells[ci];
                    if (cell.value) {
                        cell.hAlign = "right";
                        cell.color = "#0000FF";
                    }
                }
            }
            else {
                //Pour les 3 colonnes Montant HT , TVA,Montant TTC
                for (let ci = 7; ci <= 9; ci++) {
                    let cell = row.cells[ci];
                    if (cell.value && (cell.value < 0)) {
                        cell.color = "#FF0000";
                    }
                }
            }
        }

    },
    onChangeTypeFacture() {
        this.set("CFData.ItemFilter_Data", null);
        this.set("CFData.Affa_Id_Data", null);
        this.set("CFData.Date_Debut_Data", null);
        this.set("CFData.Date_Fin_Data", null);
        this.refreshGridCF();
    },
    fnCFDataInitDate() {
        this.set("CFData.Date_Debut_Data", null);
        this.set("CFData.Date_Fin_Data", null);
        this.refreshGridCF();
    },
    refreshGridCF() {
        
        let gridCF = getKendoGrid("gridCFCritere");
        // SST : 12/06/2020
        // Suite changement de filtre, toujours se mettre en 1ère page 
        gridCF.dataSource._page = 1;
        RefreshGrid("gridCFCritere");
        // SST : 12/06/2020
       // Commenter ce code, il cause un 2ème appel de l'endPoint C#
        //  gridCF.dataSource.page(1); rappelle l'url Read côté server
        //if (gridCF.dataSource.totalPages() > 0)
          //  gridCF.dataSource.page(1);
    },
    isLogoDataEnabled() {
        return (this.get("CFData.Type_Facture_Data") == "Commission")
    },
    onChangeCF_Categorie() {
        this.set("CFData.ItemFilter_Data", null);
        this.set("CFData.Affa_Id_Data", null);
        this.refreshGridCF();
        // RefreshGrid("gridCFCritere");
    },
    OnChangeListFilterData() {
        this.set("CFData.Affa_Id_Data", null);
        this.refreshGridCF();
        //RefreshGrid("gridCFCritere");
    },
    ListChronoFact_Datasource_Data: new kendo.data.DataSource({
        type: "webapi",
        schema: {
            data: "Data",
            total: "Total",
            errors: "Errors",
            model: {
                fields: {
                    NUM_FACTURE: { type: "string" },
                    DATE_EDITION: {
                        type: "date",
                        parse: function (value) {
                            return kendo.parseDate(value, "yyyy-MM-ddTHH:mm:ss");
                        }
                    },
                    DATE_ECHEANCE: {
                        type: "date",
                        parse: function (value) {
                            return kendo.parseDate(value, "yyyy-MM-ddTHH:mm:ss");
                        }
                    }
                }
            }
        },
        aggregate: [{ field: 'MONTANT_HT', aggregate: "sum" },
        { field: 'TVA', aggregate: "sum" },
        { field: 'MONTANT_TTC', aggregate: "sum" }],
        transport: {
            read: {
                url: urlWebApiChronoFactBaseUrl + "/ChronoFactData",
                //type: "GET",
                data: JsParamsListRead_ListChronoFact_Data,
            },
        },
        batch: true,
        pageSize: 12,
        serverPaging: true,
        serverSorting: true,
        serverFiltering: true,
        serverAggregates: true,
    })
        ,
    isListFiltreEnabled() {
        return (this.get("CFData.Categorie_Data") != null && this.get("CFData.Categorie_Data") != "Tous");
    },
    ListFiltreDataSource() {
        let typeCategorie = this.get("CFData.Categorie_Data");
        let urlFiltre = null;
        if (typeCategorie != null) {
            switch (typeCategorie) {
                case "Par Talent":
                    urlFiltre = urlWebApiTalentBaseUrl + "/ListTalent";
                    break;
                case "Par Contractant":
                    urlFiltre = urlWebApiContractantBaseUrl + "/ListContractant";
                    break;
                case "Par Agent":
                    urlFiltre = urlWebApiRefDataBaseUrl + "/ListAgent";
                    break;
                case "Par Comptable":
                    urlFiltre = urlWebApiChronoFactBaseUrl + "/ListComptable";
                    break;
            }
        }
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlFiltre,
                    dataType: "json"
                }
            }
        })


    }
            ,
    isListAffaireEnabled: true,

    ListAffaireDataSource() {
        let agent = null;
        let talent = null;
        let contractant = null;
        let comptable = null;
        let typeCategorie = this.get("CFData.Categorie_Data");
        if (typeCategorie != null) {
            switch (typeCategorie) {
                case "Par Talent":
                    talent = this.paramItemFilter();
                    break;
                case "Par Contractant":
                    contractant = this.paramItemFilter();
                    break;
                case "Par Agent":
                    agent = this.paramItemFilter();
                    break;
                case "Par Comptable":
                    comptable = this.paramItemFilter();
                    break;
            }
        }
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiChronoFactBaseUrl + "/ListAffaireByTalentAgentContrCompta",
                    data: {
                        idAgent: agent,
                        idContractant: contractant,
                        idTalent: talent,
                        idComptable: comptable
                    },
                    dataType: "json"
                }
            }
        })

    },
    typeEcheanceDataSource: ["MG", "%"],

    paramItemFilter: function () {
        if (this.get("CFData.ItemFilter_Data")) {
            return this.get("CFData.ItemFilter_Data").ItemCode;
        } else {
            return null;
        }
    },
    paramAff_Id_Data: function () {
        if (this.get("CFData.Affa_Id_Data")) {
            return this.get("CFData.Affa_Id_Data").ItemCode;
        } else {
            return "0";
        }
    },
    ///CFStat
    isCFStatChartVisible: false,
    OnchangeTypeFactStat() {
        this.set("CFStat.Annee_Deb_Stat", null);
        this.set("CFStat.Annee_Fin_Stat", null);
        this.set("CFStat.Agent_Stat", null);
        this.RefreshChartStat();
    },
    onChangeAnneFinStat(e) {
        // Ancienne valeur
        let AnneFinOldValue = this.CFStat.Annee_Fin_Stat;
        // Nouvelle valeur
        let AnneFinNewValue = e.data.CFStat.Annee_Fin_Stat;
        if (this.get("CFStat.Annee_Deb_Stat") == null || this.get("CFStat.Annee_Deb_Stat") == "Année" || AnneFinNewValue < this.get("CFStat.Annee_Deb_Stat")) {
            generateWithModal("Veuillez Choisir l'année de debut.", "warning");
            e.preventDefault();
        } else
            this.RefreshChartStat();
    },
    RefreshChartStat() {
        this.set("isCFStatChartVisible", true);
        let CFchart = $("#CFStatChart").data("kendoChart");
        CFchart.options.title.text = this.titleChartStatCF();
        CFchart.dataSource.read();
    },
    ListAgentDataSource() {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgent",
                    dataType: "json"
                }
            }
        })
    },
    AnneeFinStatListDataSource: function () {
        let anneeCourant = moment().year();
        let anneeDebu = (this.get("CFStat.Annee_Deb_Stat") != null) ? this.get("CFStat.Annee_Deb_Stat") : 2001;
        let result = [];
        for (var i = anneeCourant; i > anneeDebu; i--) {
            // add to array:
            result.push(i);
        }
        return result;
    },
    CFCritereStatDatasource() {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiChronoFactBaseUrl + "/ChronoFactStat",
                    type: "POST",
                    data: JsParamsListRead_ListChronoFact_Stat,
                    dataType: "json",
                }
                , sort: {
                    field: "X",
                    dir: "asc"
                }
            },
            requestEnd: function (e) {
                if (e.response.length == 0) {
                    generateWithModal("Aucune facture trouvée", "warning");
                }
            }
        })
    },
    paramAgent_Stat: function () {
        if (this.get("CFStat.Agent_Stat")) {
            return this.get("CFStat.Agent_Stat").ItemCode;
        } else {
            return null;
        }
    },
    titleChartStatCF() {
        let typeFactureStat = this.get("CFStat.Type_Facture_Stat");
        if (this.get("CFStat.Annee_Deb_Stat") != null && this.get("CFStat.Annee_Deb_Stat") != "Année") {
            if (this.get("CFStat.Annee_Fin_Stat") == null || this.get("CFStat.Annee_Fin_Stat") == "Année") {
                return kendo.format("Statistiques factures {0} de la société {1} pour l'année {2} ", typeFactureStat, currentUserProfile.UserSocieteLibelle, this.get("CFStat.Annee_Deb_Stat"));
            }
            else {
                return kendo.format("Statistiques factures {0} de la société {1} les années {2} - {3} ", typeFactureStat, currentUserProfile.UserSocieteLibelle, this.get("CFStat.Annee_Deb_Stat"), this.get("CFStat.Annee_Fin_Stat"));
            }
        }
    },
    //MCA
    fnImprimerChronoFacture() {
        // MCA 03/07/2018 --> attente de validation de l'utilisation 
        // du check box toutes.

        //if (this.CFData.Toutes_Data)
        //    // showDialogOk("en cours de développement")
        //    this.imprimerAllFacture(false);
        //else
        this.imprimerFacture(false);
    },
    imprimerFacture(bMailing) {

        let typeFacture = (this.CFData.Type_Facture_Data == "Commission") ? "COM" : "TAL";
        let item = currentDataItem("gridCFCritere");
        if (!item)
            return;
        numeroFacture = currentDataField("gridCFCritere", "NUM_FACTURE");

        let self = this;
        $.post({
            url: urlUneFactureParNumeFact,
            data: { numeroFacture: numeroFacture, typeFacture: typeFacture },
            success: function (response) {
                if (response.IdFACTURE == null) {
                    showDialogOk("Numéro de facture inconnu !");
                    return;
                }
                self.set("duplicata", false);
                self.set("AvecMailing", bMailing);
                self.set("IdFACTURE", response.IdFACTURE);
                let reportDefintion = self.getReportConfig();
                fnGetCrystalReport(reportDefintion.reportFolder, reportDefintion.reportName, reportDefintion.reportAppCode, reportDefintion.reportKendoTitle, reportDefintion.reportParams, null, reportDefintion.reportName)
            }
        })
    },
    // MCA 03/07/2018 
    // si on besoin de imprimerAllFacture
    // on aura besoin de décommenter ce code 
    //imprimerFacture(bMailing, index, numeroFacture) {

    //    let typeFacture = (this.CFData.Type_Facture_Data == "Commission") ? "COM" : "TAL";
    //    if (!numeroFacture) {
    //        let item = currentDataItem("gridCFCritere");
    //        if (!item)
    //            return;
    //        numeroFacture = currentDataField("gridCFCritere", "NUM_FACTURE");
    //    }
    //    let self = this;
    //    $.post({
    //        url: urlUneFactureParNumeFact,
    //        data: { numeroFacture: numeroFacture, typeFacture: typeFacture },
    //        asyn:false,
    //        success: function (response) {
    //            if (response.IdFACTURE == null) {
    //                showDialogOk("Numéro de facture inconnu !");
    //                return;
    //            }
    //            self.set("duplicata", false);
    //            self.set("IdFACTURE", response.IdFACTURE);
    //            let reportDefintion = self.getReportConfig(self);
    //            fnGetCrystalReport(reportDefintion.reportFolder, reportDefintion.reportName, reportDefintion.reportAppCode, reportDefintion.reportKendoTitle, reportDefintion.reportParams, null, reportDefintion.reportName + index)
    //        }
    //    })
    //},
    fnMailChronoFacture() {
        this.imprimerFacture(true);
    },
    getReportAppCode(item) {
        if (!item)
            item = currentDataItem("gridCFCritere");
        switch (this.CFData.Type_Facture_Data) {
            case 'Talent':
                return 'EDIT_FACTA';
            case 'Commission':
                if (this.CFData.FA_STAT == 'FAC') {
                    if (item.LOCA_FISC_CODE == 'FRA' || item.LOCA_FISC_CODE == 'FR') {
                        return 'FCOMM_FRA';
                    }
                    else {
                        return 'FCOMM_ETR';
                    }
                }
                else {
                    if (item.LOCA_FISC_CODE == 'FRA' || item.LOCA_FISC_CODE == 'FR') {
                        return 'ACOMM_FRA';
                    }
                    else {
                        return 'ACOMM_ETR';
                    }
                }
        }
    },
    getReportName(item) {
        if (!item)
            item = currentDataItem("gridCFCritere");
        switch (this.CFData.Type_Facture_Data) {
            case 'Talent':
                return "FactureTalent";
            case 'Commission':
                if (this.CFData.Logo_Data) {
                    //NBA: le 27/06/2019 fiche 789
                    return kendo.format("Facture{0}", currentUserProfile.UserSocieteLoginCode);
                    //return kendo.format("Facture{0}", currentUserProfile.UserSocieteCode);
                }
                else {
                    return "Facture";
                }
        }
    },
    //imprimerAllFacture(bMailing) {
    //    let items = $("#gridCFCritere").data("kendoGrid").dataSource.data();
    //    let i = 0;
    //    let self = this;
    //    items.forEach(function (value, index) {
    //          self.imprimerFacture(false, index, value.NUM_FACTURE);
    //        //  i++;
    //    });
    //},
    duplicata: false,
    getReportConfig() {
        let typeFacture = (this.CFData.Type_Facture_Data == "Commission") ? "COM" : "TAL";
        let item = currentDataItem("gridCFCritere");
        let paramArray = [
            { paramName: "Duplicata", stiParam: "Duplicata", paramValue: this.duplicata },
            { paramName: "IdFACTURE", stiParam: "IdFACTURE", paramValue: this.IdFACTURE },
            { paramName: "paramtypeFacture", stiParam: "TypeFacture", paramValue: typeFacture },
            { paramName: "paramNumFacture", stiParam: "NumeFact", paramValue: item.NUM_FACTURE },
            { paramName: "StatutFacture", stiParam: "StatutFacture", paramValue: item.FA_STAT },
            { paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: this.AvecMailing }
        ];
        let objReportConfig = {
            // Définition des membres de base
            reportFolder: "ReportCompta",
            reportAppCode: this.getReportAppCode(item),
            reportName: this.getReportName(item),
            reportKendoTitle: "Edition facture",
            reportParams: paramArray
        };
        return objReportConfig;
    }
});
