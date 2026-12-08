var viewModelMvvmScafold = {};
var viewModelMvvmScafoldClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    dataConfig: null,
    isBtnGridMvvmItemEnabled: true,
    selectedMvvmItem: null,
    dataBind() {
        this.set("isEditable", false);
        if (this.dataConfig != null)
            $('#GridMvvmItemList').data('kendoGrid').dataSource.read();
    },
    onSelectMvvmItem() {
        let selectedItem = currentDataItem("GridMvvmItemList");
        if (selectedItem == null)
            return;
        let model = cloneObject(selectedItem);

        //buildMvvmDetailView(viewModelMvvmScafold.dataConfig);
        viewModelMvvmScafold.set("selectedMvvmItem", model);
        kendo.bind("#ModelDetails", viewModelMvvmScafold.selectedMvvmItem);
        viewModelMvvmScafold.set("isEditable", false);
        viewModelMvvmScafold.set("isBtnGridMvvmItemEnabled", true);

    },
    //ListMvvmItemsDatasource: function () {
    //    return new kendo.data.DataSource({
    //        type: "webapi",
    //        schema: {
    //            data: "Data",
    //            total: "Total",
    //        },
    //        transport: {
    //            read: {
    //                url: urlWebApiMvvmScaffoldBaseUrl + "/MvvmItems_Read",
    //                data: JsParamsListRead_ListMvvmItems,
    //                type: "GET",
    //                dataType: "json"
    //            }
    //        },
    //        pageSize: 10,
    //        serverPaging: true,
    //        serverSorting: true,
    //        serverFiltering: true,
    //    })
    //},
    //DataSource de la grid
    ListMvvmItemsDatasource_Kendo: function () {
        return new kendo.data.DataSource({
            type: "webapi",
            schema: {
                data: "Data",
                total: "Total",
            },
            transport: {
                read: {
                    url: urlWebApiMvvmScaffoldBaseUrl + "/MvvmItems_ListReadKendo",
                    data: JsParamsListRead_ListMvvmItems,
                    type: "GET",
                    dataType: "json"
                }
            },
            pageSize: 10,
            serverPaging: true,
            serverSorting: true,
            serverFiltering: true,
        })
    },

    //DataSource des dropdownList
    MvvmDropDownDataSource() {
        let dataTable = $(this).attr('data-parameter');
        //let dataTable = e.sender.element.attr("data-parameter");
        return new kendo.data.DataSource({
            type: "webapi",
            transport: {
                read: {
                    url: urlWebApiMvvmScaffoldBaseUrl + "/MvvmItem_DropDown_Read",
                    data: { tableName: "Metier" },
                    type: "GET",
                    dataType: "json"
                }
            }
        })
    },

    onChangeMvvmDropDown(e) { },
    //Creation d'un nouveau objet à partir du config dans MvvmScaffoldConfig.json
    CreateNewItem() {
        let item = {};
        let props = this.dataConfig.props;
        for (var i = 0; i < props.length; i++) {
            switch (props[i].dataType) {
                case "string":
                    item[props[i].name] = "";
                    break;
                case "bool":
                    item[props[i].name] = false;
                    break;
                default:
                    item[props[i].name] = null;
            }
            if ((props[i].name).indexOf('OPER_CODE') != -1) {
                item[props[i].name] = currentUserProfile.UserLogin;
            }
            if ((props[i].name).indexOf('DATE_CREA') != -1) {
                item[props[i].name] = new Date();
            }
            if ((props[i].name).indexOf('DATE_MODI') != -1) {
                item[props[i].name] = new Date();
            }
        }
        console.log(item);
        return item;
    },
    AddMvvmItem() {
        this.set("isEditable", true);
        let newItem = this.CreateNewItem();
        this.set("selectedMvvmItem", newItem);
        kendo.bind("#ModelDetails", this.selectedMvvmItem);
        $("#MvvmScafoldDetail").show();
        this.set("isBtnGridMvvmItemEnabled", false);
    },
    UpdateMvvmItem() {
        let selectedItem = currentDataItem("GridMvvmItemList");
        if (selectedItem == null) {
            return;
        }
        viewModelMvvmScafold.set("isEditable", true);
        this.set("isBtnGridMvvmItemEnabled", false);
        $("#MvvmScafoldDetail").show();
    },
    confirmDeleteMvvmItem() {
        let selectedItem = currentDataItem("GridMvvmItemList");
        if (selectedItem == null)
            return;
        let entityName = this.dataConfig.entityName;
        showDialogYesNo("Voulez-vous supprimer le/la " + entityName + " sélectionné ?", this.DeleteCallBack);
    },
    DeleteCallBack: function (userResponse) {
        alert(userResponse);
    },
    cancel() {
        $("#MvvmScafoldDetail").hide();
        this.set("isBtnGridMvvmItemEnabled", true);
    },
    beforeSave() {
        if (NeoValidate("div#MvvmScafoldDetail") == false) {
            return false;
        }
        this.save();
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let currentModel = toJsonDates(this.selectedMvvmItem.toJSON());
        let entityName = this.dataConfig.entityName;
        let idFieldName = this.dataConfig.idField;
        let idFieldValue = this.get("selectedMvvmItem." + idFieldName);
        let item = { viewModel: currentModel, entityName: entityName, idField: idFieldName, idValue: idFieldValue };
        let urlSave = urlWebApiMvvmScaffoldBaseUrl + "/MvvmItems_Save";
        $.post({
            url: urlSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    displaySaveErrors(response.errorMessage);
                } else {
                    console.log('response', response)
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    //if (currentSelectionId == 0) {
                    let currentSelectionId = response.item[idFieldName];
                    //}
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    //RefreshGridWithArgs("GridMvvmItemList", "SelectDataRowOnLoad",idFieldName, currentSelectionId);
                    RefreshGrid("GridMvvmItemList");
                    DataSaved();
                }
            }
        });
    },
    getJSON: function () {

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        return item; //return the copy to be serialized
    }

})