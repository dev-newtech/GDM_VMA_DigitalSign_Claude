using Kendo.Mvc.UI;
using Kendo.Mvc.UI.Fluent;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions.Utils;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;


namespace Ngdm.App.Extensions
{
    public partial class NeoComponents<TModel>
    {


        /// <summary>
        /// SST : 14/08/2017
        /// Passage obligatoire par ce membre lors de la fabriquation du nom de la grid finale 
        /// car on risque d'avoir deux grid kando de même nom
        /// Exemple : 
        ///   - affetctaion de contractant sur un contractant
        ///   - affetctaion de oeuvre de regroupement sur une oeuvre
        /// </summary>
        private string GetGridName(string gridName, EnumListMode listMode = EnumListMode.ListNone)
        {
            if (listMode.ToString().StartsWith("Selector_"))
                return $"{gridName}Popup";
            else if (listMode.ToString().StartsWith("MvvmSelector_"))
                return $"{gridName}Popup";
            else
                return gridName;
        }


        /// <summary>
        ///  Creates a new <see cref="NeoGrid{TModel}"/> bound to the specified data item type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sortWith"></param>
        /// <param name="gridHeight"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public GridBuilder<T> NeoGrid<T, TProp>(Expression<Func<T, TProp>> sortWith = null, IEnumerable<T> dataSource = null,
            string subView = null, int gridHeight = CST_Kendo.NEO_DefaultGridHeight, int pageSize = CST_Kendo.NEO_DefaultGridPageSize,
            string readDataJsFunction = "", string idName = "", bool gridSortable = false,
            bool gridPageable = true, bool gridFiltrable = false, bool serverOperations = CST_Kendo.NEO_DefaultGridServerOperation
            , EnumListMode listMode = EnumListMode.ListNone, bool resizable = true, params NeoButtonActions[] actions
            ) where T : class
        {
            GridBuilder<T> grid = dataSource == null ? Grid<T>() : Grid<T>(dataSource);

            if (string.IsNullOrEmpty(subView))
            {
                if (dataSource != null)
                {
                    subView = typeof(T).Name.Replace("VM", "");
                }
            }

            if (string.IsNullOrEmpty(_controllerName))
                return grid;

            // Extraire idFieldName clé de l'objet
            //NBA : idName est le nom de la clé primaire si la clé primaire est bien differente de id et ne se termine pas par id
            string idFieldName = string.Empty;
            if (string.IsNullOrEmpty(idName))
            {
                idFieldName = MemberExtensions.GetViewModelKeyProperty<T>();
            }
            else
            {
                idFieldName = idName;
            }
            string showTitle = string.IsNullOrEmpty(subView) ? _controllerName : subView.Replace("_", " ");
            string actionRead = $"{_controllerName}{subView}_Read";

            //**************
            string gridName = $"Grid{_controllerName}{subView}";
            // set popup fragment
            gridName = GetGridName(gridName, listMode);
            grid.Name(gridName);
            //************

            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();


            // Si le nbr de rows demandé est inférieur à NEO_DefaultGridSmallPageSize, ajuster la hauteur
            if (pageSize <= CST_Kendo.NEO_DefaultGridSmallPageSize && actionRead.Contains("Popup_"))
            {
                gridHeight = CST_Kendo.NEO_DefaultGridSelectorHeight;
            }
            if (gridHeight != CST_Kendo.NEO_DefaultGridHeight)
            {
                htmlAtts.Add("height", $"{gridHeight}px;");
            }

            // Passer le listMode
            htmlAtts.Add("listMode", listMode);

            grid.HtmlAttributes(htmlAtts);
            //*****************
            grid.DataSource(data =>
            {
                if (string.IsNullOrEmpty(readDataJsFunction))
                {
                    data.Ajax().Read(read => read.Action(actionRead, _controllerName, new { Area = _areaName }))
                    .ServerOperation(serverOperations);
                }
                else
                {
                    data.Ajax().Read(read => read.Action(actionRead, _controllerName, new { Area = _areaName }).Data(readDataJsFunction))
                    .ServerOperation(serverOperations);
                }
                if (!string.IsNullOrEmpty(idFieldName))
                {
                    data.Ajax().Model(model => model.Id(idFieldName));
                }
                // SST & NBA 05/07/2017 Le tri devient optionnel car sinon écrase le tri effectué 
                // dans la couche métier (exemple  : Echeances)
                if (sortWith != null)
                {
                    data.Ajax().Sort(sort =>
                    {
                        sort.Add(sortWith).Ascending();
                    });
                }     //**************
                if (gridPageable)
                {
                    data.Ajax().PageSize(pageSize);
                }
                data.Ajax().Events(events => events.Error("OnKendoGridErrorHandler").RequestEnd($"OnKendoGridSaveEnd('{gridName}')"));
            });
            //**************
            if (gridPageable)
            {
                grid.Pageable(pager => pager
                   .Refresh(true)
                   .Messages(NeoGridUtils.SetPagingMessages(showTitle)));
            }
            //*************
            grid.Scrollable(s => s.Enabled(true).Height(gridHeight - CST_Kendo.NEO_DefaultGridOffsetScroll));
            //MCA :22/02/2018 : http://nbconseil-helpdesk.com/cockpit/tickets/edit/191
            grid.Resizable(resize => resize.Columns(resizable));
            grid.Selectable(selectable => selectable.Mode(GridSelectionMode.Single).Type(GridSelectionType.Row));
            //******************
            grid.Sortable(s => s.Enabled(gridSortable));
            if (gridFiltrable)
            {
                grid.Filterable(filter => filter.Mode(GridFilterMode.Menu).Extra(false));
            }
            //**********************
            string toolBarTemplate = "<div class='pull-right'>";
            foreach (NeoButtonActions action in actions)
            {
                toolBarTemplate += NeoButtonUtils.GetHtmlToolBarButton(action, _controllerName, subView, onKendoGridAddItem: true);
            }
            toolBarTemplate += "</div>";
            grid.ToolBar(toolBar => toolBar.Template(toolBarTemplate));

            grid.Events(events => events.DataBound("OnKendoGridDataBound").Sort("OnKendoGridSorting").Filter("OnKendoGridFiltering").Group("OnKendoGridGrouping").Page("OnKendoGridPaging"));

            return grid;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataSource"></param>
        /// <param name="gridItemIndex">Important car on va dessoner autant de subGrid que de item de la grid popup parent
        /// exemple : planning -> détails planning</param>
        /// <param name="gridHeight"></param>
        /// <param name="pageSize"></param>
        /// <param name="idFieldName"></param>
        /// <param name="gridSortable"></param>
        /// <param name="gridFiltrable"></param>
        /// <param name="inCellEditingMode"></param>
        /// <param name="actions"></param>
        /// <returns></returns>
        public GridBuilder<T> NeoSubGridEditable<T>(int gridHeight = CST_Kendo.NEO_DefaultSubGridHeight,
        int pageSize = CST_Kendo.NEO_DefaultSubGridPageSize, string idFieldName = "",
        bool gridSortable = false, bool gridFiltrable = false, bool inCellEditingMode = false
        , string readDataJsFunction = "", bool gridAutoBind = false) where T : class
        {
            GridBuilder<T> grid = Grid<T>();

            string subView = typeof(T).Name.Replace("VM", "");

            if (string.IsNullOrEmpty(_controllerName))
                return grid;

            if (string.IsNullOrEmpty(idFieldName))
                idFieldName = MemberExtensions.GetViewModelKeyProperty<T>();

            string showTitle = string.IsNullOrEmpty(subView) ? _controllerName : subView.Replace("_", " ");

            //**************
            string gridName = $"SubGrid{_controllerName}{subView}";
            grid.Name(gridName);

            //************
            if (gridHeight != CST_Kendo.NEO_DefaultGridHeight)
            {
                grid.HtmlAttributes(new { style = $"height:{gridHeight}px;" });
            }
            //*****************

            string actionRead = $"{_controllerName}{subView}_Read";
            string actionDestroy = $"{_controllerName}{subView}_Destroy";
            string actionCreate = $"{_controllerName}{subView}_Save";
            string actionUpdate = $"{_controllerName}{subView}_Save";

            grid.DataSource(data =>
            {
                if (!string.IsNullOrEmpty(idFieldName))
                {
                    data.Ajax().Model(model => model.Id(idFieldName));
                }
                if (string.IsNullOrEmpty(readDataJsFunction))
                {
                    data.Ajax().Read(read => read.Action(actionRead, _controllerName, new { Area = _areaName }))
                    .ServerOperation(CST_Kendo.NEO_DefaultGridPopupServerOperation);
                }
                else
                {
                    data.Ajax().Read(read => read.Action(actionRead, _controllerName, new { Area = _areaName }).Data(readDataJsFunction))
                    .ServerOperation(CST_Kendo.NEO_DefaultGridPopupServerOperation);
                }
                data.Ajax().Destroy(destroy => destroy.Action(actionDestroy, _controllerName, new { Area = _areaName }));
                data.Ajax().Create(actionCreate, _controllerName, new { Area = _areaName });
                data.Ajax().Update(actionUpdate, _controllerName, new { Area = _areaName });

                data.Ajax().PageSize(pageSize);
                data.Ajax().Destroy(destroy => destroy.Action(actionDestroy, _controllerName, new { Area = _areaName }));
                data.Ajax().Events(events => events.Error("OnKendoGridErrorHandler").RequestEnd($"OnKendoGridSaveEnd('{gridName}')"));
            });
            //**************

            grid.Pageable(pager => pager
               .Refresh(true)
               .Messages(NeoGridUtils.SetPagingMessages(showTitle)));
            //*************
            grid.Scrollable(s => s.Enabled(true).Height(gridHeight - CST_Kendo.NEO_DefaultGridOffsetScroll));

            grid.Selectable(selectable => selectable.Mode(GridSelectionMode.Single).Type(GridSelectionType.Row));
            //******************
            grid.Sortable(s => s.Enabled(gridSortable));
            if (gridFiltrable)
            {
                grid.Filterable(filter => filter.Mode(GridFilterMode.Menu).Extra(false));
            }
            //**********************
            if (inCellEditingMode)
                grid.Editable(editable => editable.Mode(GridEditMode.InCell));
            else
                grid.Editable(editable => editable.Mode(GridEditMode.InLine));

            /// Dans certaines situations, on peut ne pas vouloir
            /// que la subgrid une fois affichée récupère directement les données 
            /// en AJAX Kendo Read. Exemple sur la subGrid d'un planning
            /// qui doit se remplir uniquement si on a cliqué sur un master
            /// (planning de la liste de dessus). Dans ce cas, en JavaScript on invoque   
            /// RefreshGrid("SubGridEngagementDetail_Planning") pour remplir à la demande 
            /// la liste détails. 
            /// Par contre la liste des engagement d'une oeuvre ou talent ou agent doit
            /// se remplir automatiquement dés qu'elle s'affiche
            grid.AutoBind(gridAutoBind);

            //**********************
            // Toolbar Actions
            string toolBarTemplate = "<div class='pull-right'>";
            toolBarTemplate += NeoButtonUtils.GetHtmlToolBarButton(NeoButtonActions.Ajouter, _controllerName, subView);
            //toolBarTemplate += NeoButtonUtils.GetHtmlToolBarButton(NeoButtonActions.Enregistrer, _controllerName, subView);
            //toolBarTemplate += NeoButtonUtils.GetHtmlToolBarButton(NeoButtonActions.Annuler, _controllerName, subView);
            toolBarTemplate += "</div>";
            grid.ToolBar(toolBar => toolBar.Template(toolBarTemplate));


            grid.Events(events => events.DataBound("OnKendoSubGridDataBound").Edit("OnKendoSubGridEdit")
            .Sort("OnKendoGridSorting").Filter("OnKendoGridFiltering").Group("OnKendoGridGrouping").Page("OnKendoGridPaging"));


            return grid;
        }

        public GridBuilder<T> NeoSubGridReadOnly<T>(int gridHeight = CST_Kendo.NEO_DefaultSubGridHeight,
    int pageSize = CST_Kendo.NEO_DefaultSubGridPageSize, string idFieldName = "", bool gridPageable = false,
    bool gridSortable = false, string readDataJsFunction = "", bool gridAutoBind = false) where T : class
        {
            GridBuilder<T> grid = Grid<T>();

            string subView = typeof(T).Name.Replace("VM", "");

            if (string.IsNullOrEmpty(_controllerName))
                return grid;

            if (string.IsNullOrEmpty(idFieldName))
                idFieldName = MemberExtensions.GetViewModelKeyProperty<T>();

            string showTitle = string.IsNullOrEmpty(subView) ? _controllerName : subView.Replace("_", " ");

            //************** 
            string gridName = $"SubGrid{_controllerName}{subView}";
            grid.Name(gridName);

            //************
            if (gridHeight != CST_Kendo.NEO_DefaultGridHeight)
            {
                grid.HtmlAttributes(new { style = $"height:{gridHeight}px;" });
            }
            //*****************

            string actionRead = $"{_controllerName}{subView}_Read";

            grid.DataSource(data =>
            {
                if (!string.IsNullOrEmpty(idFieldName))
                {
                    data.Ajax().Model(model => model.Id(idFieldName));
                }
                if (string.IsNullOrEmpty(readDataJsFunction))
                {
                    data.Ajax().Read(read => read.Action(actionRead, _controllerName, new { Area = _areaName }))
                    .ServerOperation(CST_Kendo.NEO_DefaultGridPopupServerOperation);
                }
                else
                {
                    data.Ajax().Read(read => read.Action(actionRead, _controllerName, new { Area = _areaName }).Data(readDataJsFunction))
                    .ServerOperation(CST_Kendo.NEO_DefaultGridPopupServerOperation);
                }
                data.Ajax().PageSize(pageSize);
                data.Ajax().Events(events => events.Error("OnKendoGridErrorHandler").RequestEnd($"OnKendoGridSaveEnd('{gridName}')"));
            });
            //**************
            if (gridPageable)
            {
                grid.Pageable(pager => pager
                   .Refresh(true)
                   .Messages(NeoGridUtils.SetPagingMessages(showTitle)));
            }

            //*************
            grid.Scrollable(s => s.Enabled(true).Height(gridHeight - CST_Kendo.NEO_DefaultGridOffsetScroll));

            grid.Selectable(selectable => selectable.Mode(GridSelectionMode.Single).Type(GridSelectionType.Row));
            //******************
            grid.Sortable(s => s.Enabled(gridSortable));
            /// Dans certaines situations, on peut ne pas vouloir
            /// que la subgrid une fois affichée récupère directement les données 
            /// en AJAX Kendo Read. Exemple sur la subGrid d'un planning
            /// qui doit se remplir uniquement si on a cliqué sur un master
            /// (planning de la liste de dessus). Dans ce cas, en JavaScript on invoque   
            /// RefreshGrid("SubGridEngagementDetail_Planning") pour remplir à la demande 
            /// la liste détails. 
            /// Par contre la liste des engagement d'une oeuvre ou talent ou agent doit
            /// se remplir automatiquement dés qu'elle s'affiche
            grid.AutoBind(gridAutoBind);

            grid.Events(events => events.DataBound("OnKendoSubGridDataBound")
            .Sort("OnKendoGridSorting").Filter("OnKendoGridFiltering").Group("OnKendoGridGrouping").Page("OnKendoGridPaging"));
            return grid;
        }


        /// <summary>
        ///  Creates a new <see cref="NeoGridPopup{TModel}"/> bound to the specified data item type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sortWith"></param>
        /// <param name="gridHeight"></param>
        /// <param name="pageSize"></param>
        /// <param name="actions"></param>
        /// <returns></returns>
        public GridBuilder<T> NeoGridPopup<T>(Expression<Func<T, string>> sortWith = null, IEnumerable<T> dataSource = null,
            string subView = null,
            int gridHeight = 0, int pageSize = CST_Kendo.NEO_DefaultGridPageSize, int popupHeigth = CST_Kendo.NEO_DefaultGridPopupHeight, int popupWidth = CST_Kendo.NEO_DefaultGridPopupWidth,
            string popupTitle = "", string readDataJsFunction = "", bool gridAutoBind = true,
            bool gridSortable = false, bool gridFiltrable = false, bool resizable = true,
            EnumListMode listMode = EnumListMode.ListNone, bool gridPageable = true,
            params NeoButtonActions[] actions) where T : class
        {
            GridBuilder<T> grid = Grid<T>();

            if (string.IsNullOrEmpty(subView))
            {
                if (dataSource != null)
                {
                    subView = typeof(T).Name.Replace("VM", "");
                }
            }

            if (string.IsNullOrEmpty(_controllerName))
                return grid;

            string idFieldName = MemberExtensions.GetViewModelKeyProperty<T>();

            string showTitle = string.IsNullOrEmpty(subView) ? _controllerName : subView.Replace("_", " ");

            //**************
            string gridName = $"Grid{_controllerName}{subView}";
            gridName = GetGridName(gridName, listMode);
            grid.Name(gridName);
            //************
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();

            if (gridHeight != CST_Kendo.NEO_DefaultGridHeight)
            {
                htmlAtts.Add("height", $"{gridHeight}px;");
            }

            // Passer le listMode
            htmlAtts.Add("listMode", listMode);

            grid.HtmlAttributes(htmlAtts);


            //**************
            if (gridPageable)
            {
                grid.Pageable(pager => pager
                    .Refresh(true)
                    .Messages(NeoGridUtils.SetPagingMessages(showTitle)));
            }
            //*************
            //grid.Scrollable(s => s.Height(540));
            grid.Selectable(selectable => selectable.Mode(GridSelectionMode.Single).Type(GridSelectionType.Row));
            grid.Resizable(resize => resize.Columns(resizable));
            //******************
            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/436
            grid.Sortable(s => s.Enabled(gridSortable));
            // SST : 23/05/2018
            grid.Scrollable(s => s.Enabled(true).Height(gridHeight - CST_Kendo.NEO_DefaultGridOffsetScroll));

            /// Dans certaines situations, on peut ne pas vouloir
            /// que la subgrid une fois affichée récupère directement les données 
            /// en AJAX Kendo Read. Exemple sur la subGrid d'un planning
            /// qui doit se remplir uniquement si on a cliqué sur un master
            /// (planning de la liste de dessus). Dans ce cas, en JavaScript on invoque   
            /// RefreshGrid("SubGridEngagementDetail_Planning") pour remplir à la demande 
            /// la liste détails. 
            /// Par contre la liste des engagement d'une oeuvre ou talent ou agent doit
            /// se remplir automatiquement dés qu'elle s'affiche
            grid.AutoBind(gridAutoBind);

            if (gridFiltrable)
            {
                grid.Filterable(filter => filter.Mode(GridFilterMode.Menu).Extra(false));
            }
            string actionRead = $"{_controllerName}{subView}_Read";
            string actionDestroy = $"{_controllerName}{subView}_Destroy";
            string actionCreate = $"{_controllerName}{subView}_Save";
            string actionUpdate = $"{_controllerName}{subView}_Save";

            string popupTemplate = $"Popup_{_controllerName}{subView}";

            //*************
            grid.Editable(editing =>
            {
                editing.Mode(GridEditMode.PopUp).Window(w => w.Title($"GDM : {popupTitle}").Width(popupWidth).Height(popupHeigth))
                .TemplateName(popupTemplate).DisplayDeleteConfirmation(string.Format(CST_Kendo.NEO_GridConfirmDeleteMessage, popupTitle));
            });
            //*****************
            //*****************
            grid.DataSource(data =>
            {
                if (string.IsNullOrEmpty(readDataJsFunction))
                {
                    data.Ajax().Read(read => read.Action(actionRead, _controllerName, new { Area = _areaName }))
                    .ServerOperation(CST_Kendo.NEO_DefaultGridPopupServerOperation);
                }
                else
                {
                    data.Ajax().Read(read => read.Action(actionRead, _controllerName, new { Area = _areaName }).Data(readDataJsFunction))
                    .ServerOperation(CST_Kendo.NEO_DefaultGridPopupServerOperation);
                }
                data.Ajax().Destroy(destroy => destroy.Action(actionDestroy, _controllerName, new { Area = _areaName }));
                data.Ajax().Create(actionCreate, _controllerName, new { Area = _areaName });
                data.Ajax().Update(actionUpdate, _controllerName, new { Area = _areaName });

                if (!string.IsNullOrEmpty(idFieldName))
                {
                    data.Ajax().Model(model => model.Id(idFieldName));
                }

                if (sortWith != null)
                {
                    data.Ajax().Sort(sort =>
                    {
                        sort.Add(sortWith).Ascending();
                    });
                }
                if (gridPageable)
                    data.Ajax().PageSize(pageSize);
                data.Ajax().Events(events => events.Error("OnKendoGridErrorHandler").RequestEnd($"OnKendoGridSaveEnd('{gridName}')"));
            });

            // Toolbar Actions
            string toolBarTemplate = "<div class='pull-right'>";
            // SST  : 16/06/2017
            // Le principe est simple : Si on reçoit une collection d'actions, on les dessines
            // dans la toolbar de la grid, sinon, on dessine que le boutpn "Ajouter"
            if (actions == null || actions.Length == 0)
            {
                toolBarTemplate += NeoButtonUtils.GetHtmlToolBarButton(NeoButtonActions.VisualiserPopup, _controllerName, subView);
                toolBarTemplate += NeoButtonUtils.GetHtmlToolBarButton(NeoButtonActions.Ajouter, _controllerName, subView);
            }
            foreach (NeoButtonActions action in actions)
            {
                toolBarTemplate += NeoButtonUtils.GetHtmlToolBarButton(action, _controllerName,
                    subView);
            }
            toolBarTemplate += "</div>";
            grid.ToolBar(toolBar => toolBar.Template(toolBarTemplate));


            grid.Events(events => events.DataBound("OnKendoGridPopupDataBound").Edit("OnKendoGridPopupEdit")
            .Sort("OnKendoGridSorting").Filter("OnKendoGridFiltering").Group("OnKendoGridGrouping").Page("OnKendoGridPaging"));

            return grid;
        }

    }
}
