// L'instance d'objet sur laquelle sont bindées les popup de paramétrage d'édition
var popupLettreCompteurViewModel = {};

bindPopupLettreCompteurViewModel = function (popupArgs) {

    console.log("bindPopupLettreCompteurViewModel receiving popupArgs ...", popupArgs)

    popupLettreCompteurViewModel = kendo.observable({
        useSelection: false, // Si oui, bouton "Sélectionner" Actif
        select() {

            bindingReportViewModelObject.set('paramNumTexte', this.get("selected.TELE_ID"))

            this.close();


        },
        close() {
            // Fermer la boîte de dialogue
            navigationContext.closeKendoWindow(this.get("useSelection") ? 2 : 1); // Implémentée dans common.js
        },
        dataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiCompteurBaseUrl + "/LettreCompteur_Read",
                    type: "GET",
                    //data : { nom  : 'DADI'  },
                    dataType: "json"
                },
                //update: {
                //    url: urlWebApiCompteurBaseUrl + "/LettreCompteur_Save",
                //    type: "POST",
                //    dataType: "json",
                //    complete: function (response, textStatus) {
                //        if (textStatus == 'success') {
                //            console.log("urlWebApiCompteurBaseUrl response", response)
                //            // en cas de création responseresponseJSON
                //            popupLettreCompteurViewModel.set("selected", response.responseJSON)
                //            DataSaved()
                //        }
                //    }
                //},
                //destroy: {
                //    url: urlWebApiCompteurBaseUrl + "/LettreCompteur_Destroy",
                //    type: "POST",
                //    dataType: "json",
                //    complete: function (response, textStatus) {
                //        if (textStatus == 'success') {
                //            DataDeleted()
                //        }
                //    }
                //},
                //create: { // ne sert à rien dans le cas batch = false
                //    url: urlWebApiCompteurBaseUrl + "/LettreCompteur_Save",
                //    type: "POST",
                //    dataType: "json",
                //    complete: function (response, textStatus) {
                //        if (textStatus == 'success') {
                //            DataSaved();
                //        }
                //    }
                //},
                parameterMap: function (data, operation) {
                    if (operation !== "read" && data) {

                        console.log("parameterMap - Analyse data ", data)

                        return data;
                    }
                },


                /* En mode BATCH (update en masse) mettre ce bloc */
                /*
                batch: true,
                parameterMap: function (options, operation) {
                    if (operation !== "read" && options.models) {
                        return { items: kendo.stringify(options.models) };
                        // data.models Array
                        // All changed data items. Available if there are any data item changes and the batch
                        // option is set to true.
                    }
                }
                */
            },
            batch: false,
            //pageSize: 4,
            schema: {
                model: {
                    id: "TELE_ID",
                    fields: {
                        TELE_ID: { editable: false, nullable: true },
                        TELE_INTI: { validation: { required: true } },

                    }
                }
            },
            change: function () {
                popupLettreCompteurViewModel.set("hasChanges", this.hasChanges());
            }
        }),

        itemId: 0,
        isNew: false,
        isGridBtnEnabled: true,
        selected: { isEditable: false },
        hasChanges: false,
        beforeSave: function () {
            // Get the validator instance
            let kendoValidator = $("#editForm").getKendoValidator();
            if (kendoValidator.validate()) {
                //this.dataSource.sync();
                this.save();
                popupLettreCompteurViewModel.set("isNew", false);
            } else {
                showPopupValidationErrors(kendoValidator._errors);
            }
        },
        save() {
            let item = this.selected;
            setElemProgress("panelPopupLettreCompteur", true);
            $.post({
                url: urlWebApiCompteurBaseUrl + "/LettreCompteur_Save",
                data: item.toJSON(),
                success: function (response) {
                    setElemProgress("panelPopupLettreCompteur", false);
                    DataSaved();
                    RefreshGrid("LettreCompteurGrid");
                    let row = grid.tbody.find("label#item_" + response.TELE_ID).parent("td").parent("tr");
                    if (row) {
                        grid.select(row);
                    }
                    //selectDataRowByItemId("LettreCompteurGrid", response.TELE_ID)
                }
            });
            this.set("isGridBtnEnabled", true);
        },
        cancel: function (e) {

            // Uniquement en cas de création, l'annulation
            // nous renvoie vers la 1ere page
            if (this.get("isNew")) {
                // remettre à false le mode création
                this.set("isNew", false);
                // Aller à la 1ere page
                this.dataSource.page(1);
                //this.content.scrollTop(grid.tbody.height())
            }

            // Annuler les modifications locales dans la grille
            grid.dataSource.cancelChanges();

            //YTR
            this.set("isGridBtnEnabled", true);
        },
        update: function () {
            this.set("isGridBtnEnabled", false);
            //YTR
            let model = currentDataItem("LettreCompteurGrid");
            if (model == null)
                return;
            let viewModel = cloneObject(model);
            popupLettreCompteurViewModel.set("selected", viewModel);
            kendo.bind($("#Texte_Lettre_Details"), this);
            this.selected.set("isEditable", true);
        },
        add: function () {
            //this.set("isNew", true);
            this.set("isGridBtnEnabled", false);
            let newItem = {
                TELE_ID: 0,
                TELE_INTI: "",
                TELE_TEXT: "",
                TELE_OPER_CODE: currentUserProfile.UserLogin,
                TELE_DATE_CREA: new Date(),
                TELE_DATE_MODI: new Date()
            };

            popupLettreCompteurViewModel.set("selected", newItem);
            this.selected.set("isEditable", true);

            //let newItemIndex = grid.dataSource.total();
            //// 1. Insérer un nouveau dataItem à la fin
            //grid.dataSource.insert(newItemIndex, newItem);

            //// 2. Aller à la dernière page
            //let lastPageIndex = grid.dataSource.totalPages();
            //grid.dataSource.page(lastPageIndex)


            //// 3. Sélectionner la ligne insérée
            //let trNew = grid.tbody.find("label#item_0").parent("td").parent("tr");
            //grid.select(trNew);

            // cacher cette ligne
            //trNew.hide();

        },
        remove: function (e) {
            showDialogYesNo("Voulez-vous supprimer le texte sélectionné ?", this.SupprimerLettreCompteur_CallBack);
        },
        SupprimerLettreCompteur_CallBack: function (UserResponse) {
            if (UserResponse == false)
                return;
            let item = currentDataItem("LettreCompteurGrid");
            if (item == null)
                return;
            setElemProgress("panelPopupLettreCompteur", true);
            $.post({
                url: urlWebApiCompteurBaseUrl + "/LettreCompteur_Destroy",
                data: item.toJSON(),
                success: function (response) {
                    setElemProgress("panelPopupLettreCompteur", false);
                    DataDeleted();
                    RefreshGrid("LettreCompteurGrid");
                }
            });
        },


    });

    // set popupArgs properties
    if (popupArgs) {
        popupLettreCompteurViewModel.set("useSelection", popupArgs.useSelection);
    }

    // Bind to html content
    kendo.bind($("#editForm"), popupLettreCompteurViewModel);
    validator = $("#editForm").kendoValidator().data("kendoValidator");

    var grid = $("#LettreCompteurGrid").kendoGrid({
        dataSource: popupLettreCompteurViewModel.dataSource,
        sortable: {
            mode: "single",
            allowUnsort: false
        },
        //pageable: true,
        height: 180,
        columns: [
            {
                field: "TELE_ID", title: "N°", width: 50,
                //template: "<span class='pull-right label label-primary' id='item_#:TELE_ID#'>#:TELE_ID#</span>",
                template: '<label id="item_#:TELE_ID#">#:TELE_ID#</label>',
                sortable: {
                    initialDirection: "asc"
                },
            },
            { field: "TELE_INTI", title: "Intitulé" },
        ],
        selectable: true,
        dataBound: function (e) {
            if (popupLettreCompteurViewModel.get("isNew") == true) {
                //e.preventDefault();
                this.content.scrollTop(this.tbody.height())
                return; // car c'est géré dans le bouton Add
            }

            // récupérer la ligne sélectionnée de la grille
            var row = this.tbody.find("label#item_" + popupLettreCompteurViewModel.selected.TELE_ID).parent("td").parent("tr");
            if (row && row.length == 1) {
                this.select(row);
            } else {

                // Si pas trouvé, on sélectionne la 1ere ligne
                this.select(this.tbody.find(">tr:first"));
            }

        },
        change: function (e) {
            var model = this.dataItem(this.select());
            validator.hideMessages();
            popupLettreCompteurViewModel.set("selected", model);
            popupLettreCompteurViewModel.selected.set("isEditable", false);
            popupLettreCompteurViewModel.set("isGridBtnEnabled", true);
            kendo.bind($("#Texte_Lettre_Details"), popupLettreCompteurViewModel);
        }
    }).data("kendoGrid");

    $("#editForm").kendoValidator({
        validateOnBlur: false // Disable the default validation on blur
    });

    $("#LettreCompteurGrid").data("kendoGrid").one("dataBound", function (e) {
        this.select(this.tbody.find(">tr:first"));
    });


}