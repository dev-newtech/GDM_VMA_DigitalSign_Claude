var viewModelRecapRevenuList = {};
var viewModelRecapRevenuListClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    typeRemunListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeRemuneration",
                dataType: "json"
            }
        }
    }),

    onChangeTymeRemu() {
        RefreshGrid("GridModelRecapRevenu");
        $("div#ModeleRecapRevenuDetail").fadeOut();
        setGridModelRecapRevenuToolbar("READ");

    },


    isBtnGridToolbarEnabled() {
        return (this.get("TYPE_REMU_CODE") != null)
    },
    dataBind() {
        $("#GridModelRecapRevenu").kendoGrid({
            dataSource: new kendo.data.DataSource({
                transport: {
                    read: {
                        //url: urlModeleRecapRevenuList,
                        url: urlWebApiRecapRevenuBaseUrl + "/ModeleRecapRevenu_Read",
                        type: "GET",
                        data: JsParamsListRead_ModeleRecapRevenu,
                        dataType: "json"
                    }
                },

                schema: {
                    model: {
                        id: "MORE_ID",
                        fields: {
                            MORE_NOM_MODE: { type: "string" }
                        }
                    }
                },
                //pageSize: 5,
            }),
            sortable: true,
            scrollable: true,
            selectable: true,
            pageable: false,
            height: 200,
            columns: [
                {
                    field: "MORE_ID",
                    template: "<span class='pull-right label label-primary' id='item_#:MORE_ID#'>#:MORE_ID#</span>",
                    width: 40,
                    title : 'Id',
                    hidden : false
                }
                ,{
                    field: "MORE_NOM_MODE",
                    title: "Designation",
                    width: 460
                }
            ],
            dataBound: function (e) {
                FnKendoGridDataBound(e);
            },
            change: function (e) {
                //let selectedItem = currentDataItem("GridModelRecapRevenu");
                let model = this.dataItem(this.select());
                let viewModel = cloneObject(model);
                viewModelContext.bindViewModel_ModeleRecapRevenu(viewModel);
                $("div#ModeleRecapRevenuDetail").fadeIn();
                viewModelRecapRevenu.set("isEditable", false);
                setGridModelRecapRevenuToolbar("READ");
            }
        });
    },
})