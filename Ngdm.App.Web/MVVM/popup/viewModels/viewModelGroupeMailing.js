var viewModelGroupeMailing = {};
var viewModelGroupeMailingClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    selectedGroupe: null,
    selectedOperateur: null,
    selectedGroupeOperateur: null,
    ajoutNewGroup: false,
    isSaveVisible: false,
    close() {
        navigationContext.closeKendoWindow();
    },

    OperateurDatasource: new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: urlWebApiWebApiGroupeMailingBaseUrl + "/ListOperateur",
            }
        },
    })
    ,
    AddGroup() {
        this.set("ajoutNewGroup", true);
        $("#zoneNomGroupe").show();
    },
    isSaveVisible() {
        return this.get("ajoutNewGroup");
    },
    ListGroupeMailDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: urlWebApiWebApiGroupeMailingBaseUrl + "/ListGroupMail",
            }
        }
    }),

    ListOperateurGroupDatasource() {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiWebApiGroupeMailingBaseUrl + "/ListOperateurParGroupe",
                    dataType: "json",
                    data: { idGroupe: this.get("selectedGroupe.GROUP_ID") }
                },
                create: {
                    url: urlWebApiWebApiGroupeMailingBaseUrl + "/OperateurGroupMail_Save",
                    dataType: "json"
                },
            },
            batch: true,

        });
    },
    OnSelectGroupe() {
        $("#zoneNomGroupe").hide();
        this.set("ajoutNewGroup", false);
    },
    OnSelectOperateur() {
        this.set("selectedOperateur", currentListViewDataItem("listViewOperateur"));
    },
    OnSelectGroupeOperateur() {
        this.set("selectedGroupeOperateur", currentListViewDataItem("listViewGroupeOperateur"));
    },
    //Transférer un operateur de listViewOperateur à une groupe mailing (listViewGroupeOperateur)
    TransferToGroup: function () {
        $("#zoneNomGroupe").hide();
        if (this.selectedOperateur == null) {
            generateWithModal("Veuillez choisir un operateur", "warning");
            return;
        }
        if (this.selectedGroupe == null) {
            generateWithModal("Veuillez choisir un groupe mailing", "warning");
            return;
        }
        let listViewOp = getKendoListView("listViewOperateur");
        let listViewGroupOpMail = getKendoListView("listViewGroupeOperateur");
        let groupData = listViewGroupOpMail.dataSource.data();
        let self = this;
        for (var i = 0; i < groupData.length; i++) {
            let groupOperaCode = groupData[i].OPER_CODE.trim();
            let groupOperaid = groupData[i].GROUP_ID;
            let opCode = self.selectedOperateur.OPER_CODE.trim();
            let groupId = self.selectedGroupe.GROUP_ID;
            if ((groupOperaCode == opCode) && (groupOperaid == groupId)) {
                //e.preventDefault();
                generateWithModal("Cet opérateur existe dejà dans le groupe", "error");
                return;
            }
        }
        //listViewOp.remove(listViewOp.select());
        //listViewGroupOpMail.dataSource.add({ GROUP_ID: this.selectedGroupe.GROUP_ID, OPER_CODE: this.selectedOperateur.OPER_CODE, OPER_NOM: this.selectedOperateur.OPER_NOM, OPER_PREN: this.selectedOperateur.OPER_PREN });
        let newOperateurGroupMail = { GROUP_ID: this.selectedGroupe.GROUP_ID, OPER_CODE: this.selectedOperateur.OPER_CODE };

        setElemProgress("panelGroupeMailing", true);
        $.post({
            url: urlWebApiWebApiGroupeMailingBaseUrl + "/OperateurGroupMail_Save",
            data: newOperateurGroupMail,
            success: function (response) {
                setElemProgress("panelGroupeMailing", false);
                if (response) {
                    generateWithModal(kendo.format("l'opérateur {0} {1} a été ajouté dans le groupe {2}", self.selectedOperateur.OPER_NOM, self.selectedOperateur.OPER_PREN, self.selectedGroupe.GROUP_NOM), "success");
                    listViewGroupOpMail.dataSource.read()
                }
                else
                    generateWithModal("Probléme lors de l'ajout du l'operateur", "error");
            }
        });

        return true;
    },
    //Supprimer un operateur du groupe mailing (listViewGroupeOperateur)
    DeleteFromGroup: function () {
        $("#zoneNomGroupe").hide();
        if (this.selectedGroupeOperateur == null) {
            generateWithModal("Veuillez choisir un operateur du groupe", "warning");
            return;
        }
        let listViewOp = getKendoListView("listViewOperateur");
        let listViewGroupOpMail = getKendoListView("listViewGroupeOperateur");
        //listViewGroupOpMail.remove(listViewGroupOpMail.select());
        //listViewOp.dataSource.add({ OPER_CODE: this.selectedGroupeOperateur.OPER_CODE, OPER_NOM: this.selectedGroupeOperateur.OPER_NOM, OPER_PREN: this.selectedGroupeOperateur.OPER_PREN });
        let self = this;
        setElemProgress("panelGroupeMailing", true);
        $.post({
            url: urlWebApiWebApiGroupeMailingBaseUrl + "/OperateurGroupMail_Delete",
            data: { GROUP_ID: self.selectedGroupeOperateur.GROUP_ID, OPER_CODE: self.selectedGroupeOperateur.OPER_CODE },
            success: function (response) {
                setElemProgress("panelGroupeMailing", false);
                if (response) {
                    generateWithModal(kendo.format("l'opérateur {0} {1} a été supprimé du groupe {2}", self.selectedGroupeOperateur.OPER_NOM, self.selectedGroupeOperateur.OPER_PREN, self.selectedGroupe.GROUP_NOM), "success");
                    listViewGroupOpMail.dataSource.read();
                    self.set("selectedGroupeOperateur", null);
                }
                else
                    generateWithModal("Probléme lors de suppression du l'operateur du groupe", "error");
            }
        });

        return true;
    },


    save() {
        let self = this;
        if (this.ajoutNewGroup == true) {
            if (this.New_Group_Name != null) {
                //Ajout d'un nouveau groupe mailing
                let nouveauNom = this.get("New_Group_Name");
                setElemProgress("panelGroupeMailing", true);
                $.post({
                    url: urlWebApiWebApiGroupeMailingBaseUrl + "/AjoutGroupMailing",
                    data: "=" + nouveauNom,
                    success: function (response) {
                        setElemProgress("panelGroupeMailing", false);
                        if (response) {
                            generateWithModal(kendo.format("Le groupe {0} a été crée", nouveauNom), "success");
                            self.set("ajoutNewGroup", false);
                            self.set("New_Group_Name", null);
                            $("#zoneNomGroupe").hide();
                            $("#ListGroupeMail").data("kendoDropDownList").dataSource.read()
                        }
                        else
                            generateWithModal("Probléme lors de la creation du nouveau groupe", "error");
                    }
                });
            }
            else {
                generateWithModal("Veuillez rentrer un Nom de groupe", "warning");
            }
        }
        let listViewGroupOpMail = getKendoListView("listViewGroupeOperateur");
        listViewGroupOpMail.dataSource.sync();
    }
});