function BuildViewMvvM(data) {
    //console.log(data);
    //console.log(JSON.stringify(data.gridDataColumns));

    let gridName = data.entityName;
    let gridColumns = JSON.stringify(data.gridDataColumns);
    $("#GridMvvmItemList").kendoGrid({
        columns: data.gridDataColumns,
        dataSource: viewModelMvvmScafold.ListMvvmItemsDatasource_Kendo(),
        autoBind: false,
        scrollable: true,
        sortable: true,
        reorderable: true,
        resizable: true,
        height: 250,
        change: viewModelMvvmScafold.onSelectMvvmItem,
        selectable: "row",
        pageable: {
            refresh: true,
            pageSizes: true,
            buttonCount: 5
        },
    });
    buildMvvmDetailView(data);
}
function buildMvvmDetailView(data) {
    let arrayProps = data.props;
    console.log(arrayProps);
    console.log(arrayProps.length);
    let nbrColonne = 0;
    let htmlInput = "";
    for (var i = 0; i < arrayProps.length; i++) {
        console.log(arrayProps[i].name);

        //Creation de l'html du prop
        if (nbrColonne == 0 || ((arrayProps[i].name).indexOf('OPER_CODE') != -1)) {
            //Creation d'une nouvelle ligne 
            htmlInput += '<div class=\"form-horizontal\"><div class=\"col-md-12\">';
            //Si la proprieté contien OPER_CODE remettre le compteur à 0 pour inserer les 2 Prop qui suivent(DATE_CREA et DATE_MODI) sur la derniere ligne
            if ((arrayProps[i].name).indexOf('OPER_CODE') != -1) {
                nbrColonne = 0;
            }
        }
        htmlInput += '<div class="form-group col-md-4">';
        switch (arrayProps[i].uiType) {
            case "dropdownlist":
                htmlInput += fnCreateDropDownList(arrayProps[i]);
                break;
            default:
                htmlInput += fnCreateInput(arrayProps[i]);
                break;
        }
        htmlInput += '</div>';

        nbrColonne++;
        if (nbrColonne == 3) {
            htmlInput += '</div></div>';
            nbrColonne = 0;
        }

    }
    $("#ModelDetails").append(htmlInput);
}

function fnCreateInput(data) {
    let label = "";
    let input = "";
    let formGroup = "";
    let cssClass = "";
    let classColMdInput = "col-md-7";
    let value = data.name;
    let inputType;
    let bindPropValue = "value";
    let enabled = "";
    let required = (data.required != undefined) ? data.required : false;
    if (data.editable == true)
        enabled = ",enabled:isEditable ";


    switch (data.uiType) {
        case "textBox":
            inputType = "type=\"text\"";
            cssClass = "k-textbox";
            break;
        case "Decimal":
            inputType = "data-role=\"numerictextbox\"";
            break;
        case "checkBox":
            inputType = ' type=\"checkbox\"';
            bindPropValue = "checked";
            cssClass = "k-checkbox";
            classColMdInput = "col-md-2";
            break;
        case "datePicker":
            inputType = 'data-role=\"datepicker\" ';
            break;

    }

    label = kendo.format('<label class=\"text-right col-md-5 \">{0}</label>', data.title);
    input = kendo.format('<div class={3}><input {0} id ={1} name={1} class= \"{2}\" ', inputType, value, cssClass, classColMdInput);
    //Check required fileds
    if (required == true) {
        input += kendo.format('required data-required-msg=\"{0}\" ', data.RequiredMessage);
    }
    input += kendo.format('data-bind=\"{0}:selectedMvvmItem.{1} {2} \" ', bindPropValue, value, enabled);
    input += kendo.format('style=\"width:{0}\"', data.width);

    if (data.editable == false) {
        input += ' disabled=true ';
    } else
        input += ' disabled=false ';
    input += '/>';
    if (data.uiType == "checkBox") {
        input += kendo.format('<label class=\"k-checkbox-label\" for=\"{0}\"></label>', value);
        input += kendo.format('<input name="{0}" type=\"hidden\">', value);
    }
    input += '</div>';
    formGroup = kendo.format("{0}{1}", label, input);
    return formGroup;
}


function fnCreateDropDownList(data) {
    let required = (data.required != undefined) ? data.required : false;
    let value = data.name;
    label = kendo.format('<label class=\"text-right col-md-5 \">{0}</label>', data.title);
    input = kendo.format('<div class=\"col-md-7\">');
    input += kendo.format('<select name={0} id={1} data-role=\"dropdownlist\" ', value, value+"Select");
    input += kendo.format('data-value-primitive=\"true\" ');
    //Check required fileds
    if (required == true) {
        input += kendo.format('required data-required-msg=\"{0}\" ', data.RequiredMessage);
    }
    input += kendo.format(' data-value-field=\"{0}" data-text-field=\"{1}\" data-parameter=\"{2}\"', data.dataValueField, data.dataTextField, data.dataTable);
    input += kendo.format('data-bind=\"source:MvvmDropDownDataSource,value:selectedMvvmItem.{0} ,events : { change : onChangeMvvmDropDown},enabled:isEditable" ', value);
    input += kendo.format('style=\"width:100%\" ');
    if (data.editable == false) {
        input += ' disabled=true ';
    } else
        input += ' disabled=false ';
    input += '/>';
    input += '</div>';
    formGroup = kendo.format("{0}{1}", label, input);
    return formGroup;
}