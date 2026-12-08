var vmSamplePopGet = null;
function bindSamplePopGetViewModel() {
    vmSamplePopGet = kendo.observable({
        Ids: ["A", "B", "C"],
        prenom: "Abdessamii",
        firstName: "John",
        lastName: "Doe",
        currentDev: "MCA",
        listDev: ["MCA", "SDA", "AFA", "SST"],
        fullNameTracked: function () {
            return this.get("firstName") + " " + this.get("lastName");
        },
        fullNameNonTracked: function () {
            return this.firstName + " " + this.lastName;
        },
        changePrenom() {
            alert("changePrenom " + this.prenom);
        }, changePrenomDisabled() {
            alert("changePrenomDisabled " + this.prenom);
        },
        changeDev() {
            alert("changeDev " + this.currentDev);
        }
    });

    kendo.bind($("#panelSamplePropGet"), vmSamplePopGet);
}

function bindSampleWidgetViewModel() {
    let viewModel = kendo.observable({
        autoCompleteValue: null,
        getColors: function () {
            return [
            { name: "Red", value: "#f00" },
            { name: "Green", value: "#0f0" },
            { name: "Blue", value: "#00f" }
            ];
        },
        colors: [
            { name: "Red", value: "#f00" },
            { name: "Green", value: "#0f0" },
            { name: "Blue", value: "#00f" }
        ],
        displayAutoCompleteValue: function () {
            var autoCompleteValue = this.get("autoCompleteValue");
            return kendo.stringify(autoCompleteValue);
        },
        comboBoxValue: null,
        displayComboBoxValue: function () {
            var comboBoxValue = this.get("comboBoxValue");
            return kendo.stringify(comboBoxValue);
        },
        dropDownListValue: null,
        displayDropDownListValue: function () {
            var dropDownListValue = this.get("dropDownListValue");
            return kendo.stringify(dropDownListValue);
        },
        numericTextBoxValue: 10,
        displayNumericTextBoxValue: function () {
            var numericTextBoxValue = this.get("numericTextBoxValue");

            return kendo.toString(numericTextBoxValue, "c");
        },
        datePickerValue: new Date(),
        displayDatePickerValue: function () {
            var datePickerValue = this.get("datePickerValue");
            return kendo.toString(datePickerValue, "yyyy-MM-dd");
        },
        timePickerValue: new Date(),
        displayTimePickerValue: function () {
            var timePickerValue = this.get("timePickerValue");

            return kendo.toString(timePickerValue, "hh:mm:ss");
        },
        multiSelectValue: [],
        displayMultiSelectValue: function () {
            var multiSelectValue = this.get("multiSelectValue");
            return kendo.stringify(multiSelectValue);
        },
        gridSource: [
            { Name: "Chai", Price: 18.00, UnitsInStock: 39 },
            { Name: "Chang", Price: 19.00, UnitsInStock: 17 },
            { Name: "Mishi Kobe Niku", Price: 97.00, UnitsInStock: 29 }
        ],
        displayGridSource: function () {
            return kendo.stringify(this.get("gridSource"));
        },
        treeviewSource: kendo.observableHierarchy([
            {
                text: "Andrew", expanded: true, items: [
                  { text: "Nancy" },
                  { text: "Steve" }
                ]
            }
        ]),
        displayTreeviewSource: function () {
            return kendo.stringify(this.get("treeviewSource").toJSON());
        }
    });

    viewModel.autoCompleteValue = viewModel.colors[1];
    viewModel.dropDownListValue = viewModel.colors[0];
    viewModel.comboBoxValue = viewModel.colors[0];

    kendo.bind($("#panelSampleWidget"), viewModel);
}


function bindSampleListViewViewModel() {
    let viewModel = kendo.observable({
        selectedItem: null,
        listItem: new kendo.data.DataSource({

            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/SampleListViewItems",
                    dataType: "json"
                }
            }

        })
        ,
        setItem(e) {
            console.log(e)
            let dataItem = e.model;
            alert(dataItem["idDocument"]);
            //alert(e.dataItem["idDocument"]);

        }
    });

    kendo.bind($("#panelSampleListView"), viewModel);
}