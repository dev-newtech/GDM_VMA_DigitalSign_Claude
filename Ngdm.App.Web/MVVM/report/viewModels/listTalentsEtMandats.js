bindReportListTalentsEtMandatsViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramLangue", stiParam: "Langue", paramValue: this.paramLangue },
                { paramName: "paramSport", stiParam: "Sport", paramValue: this.paramSport },
                { paramName: "paramMetier", stiParam: "Metier", paramValue: this.paramMetier },
                { paramName: "paramSexe", stiParam: "Sexe", paramValue: this.paramSexe },
                { paramName: "paramAnneeNaissance", stiParam: "AnneeNaissance", paramValue: this.paramAnneeNaissance },
                { paramName: "paramTailleMin", stiParam: "TailleMin", paramValue: this.paramTailleMin },
                { paramName: "paramTailleMax", stiParam: "TailleMax", paramValue: this.paramTailleMax },
                { paramName: "paramTri", stiParam: "Tri", paramValue: this.paramTri },
                { paramName: "paramSensTri", stiParam: "SensTri", paramValue: this.paramSensTri },
                { paramName: "paramCommentaireTalent", stiParam: "CommentaireTalent", paramValue: this.paramCommentaireTalent },
                { paramName: "paramCommentaireMandat", stiParam: "CommentaireMandat", paramValue: this.paramCommentaireMandat },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'EditTalent',
                reportKendoTitle: "Liste des Talents et Mandats",
                reportFolder: "ReportGeneral",
                reportAppCode: "EDIT_TALEN",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramLangue: null,
        paramSport: null,
        paramMetier: null,
        paramSexe: null,
        paramAnneeNaissance: null,
        paramTailleMin: null,
        paramTailleMax: null,
        paramTri: '0',
        paramSensTri: '0',
        paramCommentaireTalent: false,
        paramCommentaireMandat: false,

        categorieOeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCategorieOeuvre",
                    dataType: "json"
                }
            }
        }),
        langueDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListLangue",
                    dataType: "json"
                }
            }
        }),
        sportDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSport",
                    dataType: "json"
                }
            }
        }),
        metierDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListMetier",
                    dataType: "json"
                }
            }
        }),
        sexeDataSource: [
        { ItemCode: 'F', ItemLabel: 'Femme' },
        { ItemCode: 'H', ItemLabel: 'Homme' },
        ],
        isMaxValueEnabled() {
            return this.get('paramTailleMin');
        },
        tailleMinChanged() {
            if (!this.paramTailleMin) {
                this.set('paramTailleMax', null);
            }
        },
        isInputValid() {
            if (this.paramTailleMin > this.paramTailleMax) {
                this.validationMessage = "La taille minimum doit être inférieure à la taille maximun";
                return false;
            }
            return true;
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListTalentsEtMandats");
}