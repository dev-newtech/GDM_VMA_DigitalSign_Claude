using Kendo.Mvc.UI.Fluent;
using Ngdm.App.Extensions.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;


namespace Ngdm.App.Extensions
{
    public partial class NeoComponents<TModel>
    {

        public MvcHtmlString NeoCombo<TProperty, TRef>(string labelText, IEnumerable<TRef> bindTo,
            Expression<Func<TModel, TProperty>> expression
            , string ctrlName = null, string valueFieldSuffix = "_CODE", string textFieldSuffix = "_LIBE",
            int col_md = 6, int label_col_md = 4, int box_col_md = 6, int width = 150, string unity = "px",
            bool readOnly = false, bool hasActionChange = false, string copyFrom = "",
            string dataBindAttr = "") where TRef : class
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();

            DropDownListBuilder ddl = DropDownListFor<TProperty>(expression);
            ddl.BindTo(bindTo);

            ddl.OptionLabel(new { Text = "...", Value = getDefaultValue(typeof(TProperty)) });

            string dataValueField = ModelsUtils.GetPropNameIfExists<TRef>(valueFieldSuffix);
            string dataTextField = ModelsUtils.GetPropNameIfExists<TRef>(textFieldSuffix);
            ddl.DataValueField(dataValueField);
            ddl.DataTextField(dataTextField);

            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts = setMvvmBindings(ddl, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);

            htmlAtts.Add("style", $"width: {width}{unity}");
            if (string.IsNullOrEmpty(copyFrom) == false)
            {
                htmlAtts.Add("copyfrom", copyFrom);
            }

            // Si c'est un critère de filtre, affiner le nom car 
            // si +ieurs combo avec le même nom, la combo ne se dessine pas
            if (!string.IsNullOrEmpty(ctrlName))
            {
                ddl.Name(ctrlName);
            }
            ddl.ValuePrimitive(true);

            ddl.HtmlAttributes(htmlAtts);
            if (hasActionChange)
            {
                string actionFunction = $"fn_{expression.PropertyName().ToLower()}_{_controllerName.ToLower()}_onchanged";
                ddl.Events(ev => ev.Change(actionFunction));
            }
            string value = getRoom(labelText, col_md, label_col_md, box_col_md, ddl, viewModelPropertyName: propertyName, isRequired: isRequired);
            return new MvcHtmlString(value);
        }

        public MvcHtmlString NeoCombo<TProperty>(string labelText, SelectList bindTo, Expression<Func<TModel, TProperty>> expression,
            string ctrlName = null, int col_md = 6, int label_col_md = 4, int box_col_md = 6,
            int width = 150, string unity = "px", bool readOnly = false
            , bool hasActionChange = false, string copyFrom = "",
            string dataBindAttr = "", string optionLabel = "...")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();

            DropDownListBuilder ddl = DropDownListFor<TProperty>(expression);
            ddl.BindTo(bindTo);
            if (!isRequired)
            {
                ddl.OptionLabel(new { Text = optionLabel, Value = getDefaultValue(typeof(TProperty)) });
            }

            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts = setMvvmBindings(ddl, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);
            htmlAtts.Add("style", $"width: {width}{unity}");
            if (string.IsNullOrEmpty(copyFrom) == false)
            {
                htmlAtts.Add("copyfrom", copyFrom);
            }

            // Si c'est un critère de filtre, affiner le nom car 
            // si +ieurs combo avec le même nom, la combo ne se dessine pas
            if (!string.IsNullOrEmpty(ctrlName))
            {
                ddl.Name(ctrlName);
            }
            ddl.ValuePrimitive(true);

            ddl.HtmlAttributes(htmlAtts);
            if (hasActionChange)
            {
                string actionFunction = string.Empty;
                if (string.IsNullOrEmpty(ctrlName))
                    actionFunction = $"fn_{expression.PropertyName().ToLower()}_{_controllerName.ToLower()}_onchanged";
                else actionFunction = $"fn_{ctrlName.ToLower()}_onchanged";
                ddl.Events(ev => ev.Change(actionFunction));
            }
            string value = getRoom(labelText, col_md, label_col_md, box_col_md, ddl, viewModelPropertyName: propertyName,
                isRequired: isRequired);
            return new MvcHtmlString(value);
        }

        /// <summary>
        /// Creates new editable combo.
        /// </summary>
        /// <typeparam name="TProperty"></typeparam>
        /// <param name="labelText"></param>
        /// <param name="bindTo"></param>
        /// <param name="expression"></param>
        /// <param name="col_md"></param>
        /// <param name="label_col_md"></param>
        /// <param name="box_col_md"></param>
        /// <param name="width"></param>
        /// <param name="unity"></param>
        /// <param name="readOnly"></param>
        /// <param name="hasActionChange"></param>
        /// <param name="copyfrom"></param>
        /// <returns></returns>
        public MvcHtmlString NeoComboEdit<TProperty>(string labelText, SelectList bindTo, Expression<Func<TModel, TProperty>> expression,
                  int col_md = 6, int label_col_md = 4, int box_col_md = 6,
                  int width = 150, string unity = "px", bool readOnly = false, bool hasActionChange = false, string copyFrom = "")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();

            ComboBoxBuilder ddl = ComboBoxFor<TProperty>(expression);
            ddl.BindTo(bindTo);
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("style", $"width: {width}{unity}");
            if (string.IsNullOrEmpty(copyFrom) == false)
            {
                htmlAtts.Add("copyfrom", copyFrom);
            }
            htmlAtts = setMvvmBindings(ddl, htmlAtts, null, propertyName, readOnly);
            ddl.HtmlAttributes(htmlAtts);
            if (hasActionChange)
            {
                string actionFunction = $"fn_{expression.PropertyName().ToLower()}_{_controllerName.ToLower()}_onchanged";
                ddl.Events(ev => ev.Change(actionFunction));
            }
            string value = getRoom(labelText, col_md, label_col_md, box_col_md, ddl, viewModelPropertyName: propertyName, isRequired: isRequired);
            return new MvcHtmlString(value);
        }


        public DropDownListBuilder NeoRefDataCombo(string comboName, SelectList bindTo,
        int width = 150, string unity = "px", bool readOnly = false, bool hasActionChange = false,
        string defaultValue = null)
        {
            DropDownListBuilder ddl = DropDownList();
            ddl.Name(comboName);
            ddl.BindTo(bindTo);
            ddl.OptionLabel("...");
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("style", $"width: {width}{unity}");

            // Si aucune valeur par défaut alors positionner sur la 1ère
            if (string.IsNullOrEmpty(defaultValue))
            {
                defaultValue = bindTo?.First()?.Value;
            }
            ddl.Value(defaultValue);
            ddl.HtmlAttributes(htmlAtts);
            if (hasActionChange)
            {
                string actionFunction = $"fn_{comboName}_onchanged";
                ddl.Events(ev => ev.Change(actionFunction));
            }
            return ddl;
        }


        public MvcHtmlString NeoMultiSelect<TRef>(string name, string labelText, List<TRef> bindTo,
            Expression<Func<TModel, List<TRef>>> expression, string dataValueField = "", string dataTextField = "",
            int col_md = 6, int width = 150, string unity = "px", int maxSelectedItems = 5
            , bool readOnly = false, string dataBindAttr = "") where TRef : class
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();

            if (string.IsNullOrEmpty(dataValueField) || string.IsNullOrEmpty(dataTextField))
            {
                dataValueField = ModelsUtils.GetPropNameIfExists<TRef>("_CODE");
                dataTextField = ModelsUtils.GetPropNameIfExists<TRef>("_LIBE");
            }

            MultiSelectBuilder ms = MultiSelect();
            ms.Name(name);
            ms.DataValueField(dataValueField);
            ms.DataTextField(dataTextField);
            ms.BindTo(bindTo);
            ms.MaxSelectedItems(maxSelectedItems);
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("style", $"width: {width}{unity}");
            htmlAtts = setMvvmBindings(ms, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);

            ms.HtmlAttributes(htmlAtts);
            string value = getRoom(labelText, col_md, 4, 6, ms, viewModelPropertyName: propertyName, isRequired: isRequired);
            return new MvcHtmlString(value);
        }

        /// <summary>
        /// Creates Combo with action Read
        /// </summary>
        /// <typeparam name="TProperty"></typeparam>
        /// <param name="labelText"></param>
        /// <param name="expression"></param>
        /// <param name="col_md"></param>
        /// <param name="label_col_md"></param>
        /// <param name="box_col_md"></param>
        /// <param name="width"></param>
        /// <param name="unity"></param>
        /// <param name="readOnly"></param>
        /// <param name="hasActionChange"></param>
        /// <param name="copyfrom"></param>
        /// <returns></returns>
        public MvcHtmlString NeoCombo<TProperty>(string labelText, Expression<Func<TModel, TProperty>> expression,
        int col_md = 6, int label_col_md = 4, int box_col_md = 6,
        int width = 150, string unity = "px", bool readOnly = false, bool hasActionChange = false,
        string copyFrom = "", string dataBindAttr = "")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();
            string readAction = $"{_controllerName}_{propertyName}_Read";
            DropDownListBuilder ddl = DropDownListFor<TProperty>(expression);
            ddl.DataTextField("Text");
            ddl.DataValueField("Value");

            ddl.OptionLabel(new { Text = "...", Value = getDefaultValue(typeof(TProperty)) });

            ddl.DataSource(source =>
             {
                 source.Read(read =>
                 {
                     read.Action(readAction, _controllerName);
                 });
             });
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts = setMvvmBindings(ddl, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);

            htmlAtts.Add("style", $"width: {width}{unity}");
            if (string.IsNullOrEmpty(copyFrom) == false)
            {
                htmlAtts.Add("copyfrom", copyFrom);
            }

            ddl.HtmlAttributes(htmlAtts);
            if (hasActionChange)
            {
                string actionFunction = $"fn_{expression.PropertyName().ToLower()}_{_controllerName.ToLower()}_onchanged";
                ddl.Events(ev => ev.Change(actionFunction));
            }
            string value = getRoom(labelText, col_md, label_col_md, box_col_md, ddl, viewModelPropertyName: propertyName, isRequired: isRequired);
            return new MvcHtmlString(value);
        }


    }
}
