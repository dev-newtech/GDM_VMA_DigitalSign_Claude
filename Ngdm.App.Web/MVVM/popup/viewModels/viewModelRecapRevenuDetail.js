var viewModelRecapRevenuDetail = {};
var viewModelRecapRevenuDetailClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    }
    , databind() {
        $("#GridRecapRevenuDetail").kendoGrid({
            dataSource: new kendo.data.DataSource({
                transport: {
                    read: {
                        //url: urlModeleRecapRevenuList,
                        url: urlWebApiRecapRevenuBaseUrl + "Detail/ModeleRecapRevenuDetail_Read",
                        type: "GET",
                        data: JsParamsListRead_ModeleRecapRevenuDetail,
                        dataType: "json"
                    }
                },
                schema: {
                    model: {
                        id: "DEMO_ID",
                        fields: {
                            Classe: { type: "string" },
                        }
                    }
                },
            }),
            scrollable: true,
            selectable: true,
            pageable: false,
            height: 180,
            columns: [
                {
                    field: "DEMO_ID", template: "<span class='pull-right label label-primary' id='item_#:DEMO_ID#'>#:DEMO_ID#</span>",
                    width: 40,
                    title: 'Id',
                    hidden: false
                },
               { field: "Col_Classe", title: "Classe", width: 200 },
               { field: "Col_Rubrique", title: "Rubrique", width: 400 },
               { field: "DEMO_SENS", title: "Sens du cumul", width: 100 }
            ],
            dataBound: function (e) {
                FnKendoGridDataBound(e);
            },
            change: function (e) {
                //let selectedItem = currentDataItem("GridModelRecapRevenu");
                var model = this.dataItem(this.select());
                let viewModel = cloneObject(model);
                viewModelContext.bindViewModel_ModeleRecapRevenuRubrique(viewModel);
                $("div#RecapModeleRevenuRubrique").fadeIn();
                viewModelRecapRevenuRubrique.set("isEditable", false);
                setGridRecapRevenuDetailToolbar("READ");

            }
        });
    },


})