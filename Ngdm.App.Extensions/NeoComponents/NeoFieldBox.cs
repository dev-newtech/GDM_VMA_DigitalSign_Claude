using Kendo.Mvc.UI.Fluent;
using Ngdm.App.Enums.Core;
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
        /// <summary>
        /// Create new TextBox or DatePicker going with type.
        /// </summary>
        /// <typeparam name="TProperty"></typeparam>
        /// <param name="id"></param>
        /// <param name="labelText"></param>
        /// <param name="expression"></param>
        /// <param name="col_md"></param>
        /// <param name="width"></param>
        /// <returns></returns>
        public MvcHtmlString NeoFieldBox<TProperty>(string labelText, Expression<Func<TModel, TProperty>> expression,
           string ctrlName = null, int col_md = 6, int label_col_md = 4, int box_col_md = 6, int width = 150, string unity = "px", bool readOnly = false, bool uppercase = false,
            bool isPassword = false, string copyFrom = "", bool textChangedEvent = false, string subview = "",
            string dataBindAttr = "")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            string transformUppercase = "";
            bool isRequired = expression.PropertyIsRequired<TModel>();
            int maxLength = expression.PropertyMaxLength<TModel>();

            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            if (uppercase)
                transformUppercase = ";text-transform: uppercase";
            htmlAtts.Add("style", $"width: {width}{unity}{transformUppercase}");
            htmlAtts.Add("autocomplete", "off");
            if (isPassword)
            {
                htmlAtts.Add("type", "password");
            }
            if (maxLength > 0)
            {
                htmlAtts.Add("maxlength", maxLength.ToString());
            }
            if (string.IsNullOrEmpty(copyFrom) == false)
            {
                htmlAtts.Add("copyfrom", copyFrom);
            }
            if (textChangedEvent)
            {
                string changeEventAction = $"fbox_{_controllerName}{subview}_{propertyName}_onchange(this)";
                htmlAtts.Add("onchange", changeEventAction);
            }

            string value = string.Empty;
            if (typeof(TProperty) == typeof(DateTime?))
            {
                //htmlAtts.Add("autocomplete", "off");
                DatePickerBuilder dpn = DatePickerFor(expression as Expression<Func<TModel, DateTime?>>);
                htmlAtts = setMvvmBindings(dpn, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);
                dpn.HtmlAttributes(htmlAtts);
                dpn.Format("dd/MM/yyyy");

                // Si c'est un critère de filtre, affiner le nom car 
                // si +ieurs combo avec le même nom, la combo ne se dessine pas
                if (!string.IsNullOrEmpty(ctrlName))
                {
                    dpn.Name(ctrlName);
                }

                value = getRoom(labelText, col_md, label_col_md, box_col_md, dpn, viewModelPropertyName: propertyName,
                    isRequired: isRequired);
            }
            else if (typeof(TProperty) == typeof(DateTime))
            {
                DatePickerBuilder dp = DatePickerFor(expression as Expression<Func<TModel, DateTime>>);
                htmlAtts = setMvvmBindings(dp, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);
                dp.HtmlAttributes(htmlAtts);
                dp.Format("dd/MM/yyyy");

                // Si c'est un critère de filtre, affiner le nom car 
                // si +ieurs combo avec le même nom, la combo ne se dessine pas
                if (!string.IsNullOrEmpty(ctrlName))
                {
                    dp.Name(ctrlName);
                }

                value = getRoom(labelText, col_md, label_col_md, box_col_md, dp, viewModelPropertyName: propertyName,
                    isRequired: isRequired);
            }
            else
            {
                TextBoxBuilder<TProperty> tb = TextBoxFor<TProperty>(expression);
                htmlAtts = setMvvmBindings(tb, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);
                tb.HtmlAttributes(htmlAtts);

                // Si c'est un critère de filtre, affiner le nom car 
                // si +ieurs combo avec le même nom, la combo ne se dessine pas
                if (!string.IsNullOrEmpty(ctrlName))
                {
                    tb.Name(ctrlName);
                }

                value = getRoom(labelText, col_md, label_col_md, box_col_md, tb, viewModelPropertyName: propertyName,
                    isRequired: isRequired);
            }

            return new MvcHtmlString(value);
        }

        public MvcHtmlString NeoFieldBoxHidden<TProperty>(string labelText, Expression<Func<TModel, TProperty>> expression,
     string ctrlName = null, int col_md = 6, int label_col_md = 4, int box_col_md = 6)
        {
            string propertyName = expression.PropertyName();

            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();

            TextBoxBuilder<TProperty> tb = TextBoxFor<TProperty>(expression);
            htmlAtts = setMvvmBindings(tb, htmlAtts, null, propertyName);
            tb.HtmlAttributes(htmlAtts);
            // si +ieurs combo avec le même nom, la combo ne se dessine pas
            if (!string.IsNullOrEmpty(ctrlName))
            {
                tb.Name(ctrlName);
            }
            string value = getRoom(labelText, col_md, label_col_md, box_col_md, tb, viewModelPropertyName: propertyName, hidden: true);
            return new MvcHtmlString(value);
        }


        public MvcHtmlString NeoMultiBox<TProperty>(string labelText, List<Expression<Func<TModel, TProperty>>> expressions, List<int> widths, List<bool> allReadOnly,
         List<string> copyFrom = null, int col_md = 6, int label_col_md = 4, int box_col_md = 6, string unity = "px", string dataBindAttr = "")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire


            List<IDictionary<string, object>> htmlAtts = new List<IDictionary<string, object>>();
            int nbrFields = expressions.Count;
            //*****
            List<string> propertyNames = new List<string>();
            List<bool> areRequired = new List<bool>();
            List<int> maxLengths = new List<int>();

            //****
            for (int i = 0; i < nbrFields; i++)
            {
                propertyNames.Add(expressions[i].PropertyName());
                areRequired.Add(expressions[i].PropertyIsRequired<TModel>());
                maxLengths.Add(expressions[i].PropertyMaxLength<TModel>());
                Dictionary<string, object> dic = new Dictionary<string, object>();

                if (maxLengths[i] > 0)
                {
                    dic.Add("maxlength", maxLengths[i].ToString());
                }
                dic.Add("style", $"width: {widths[i]}{unity}");
                if (copyFrom != null && string.IsNullOrEmpty(copyFrom[i]) == false)
                    dic.Add("copyfrom", copyFrom[i]);
                htmlAtts.Add(dic);
            }

            string value = string.Empty;

            string fields = string.Empty;
            for (int i = 0; i < nbrFields; i++)
            {
                TextBoxBuilder<TProperty> tb = TextBoxFor<TProperty>(expressions[i]);
                htmlAtts[i] = setMvvmBindings(tb, htmlAtts[i], dataBindAttr, propertyNames[i], allReadOnly[i]);
                tb.HtmlAttributes(htmlAtts[i]);
                fields += $" {tb}";
            }
            fields = fields.TrimStart();
            value = getFieldsRoom(labelText, col_md, label_col_md, box_col_md, fields, isRequired: areRequired.FirstOrDefault());


            return new MvcHtmlString(value);
        }

        public MvcHtmlString NeoRefDataMultiBox(string labelText, List<string> propertyNames, List<int> widths,
            List<bool> allReadOnly,
 int col_md = 6, int label_col_md = 4, int box_col_md = 6, bool isRequired = false, string unity = "px")
        {

            List<IDictionary<string, object>> htmlAtts = new List<IDictionary<string, object>>();
            int nbrFields = propertyNames.Count;


            //****
            for (int i = 0; i < nbrFields; i++)
            {
                Dictionary<string, object> dic = new Dictionary<string, object>();

                dic.Add("style", $"width: {widths[i]}{unity}");
                // SST  : MVVM progressivement intégré dans les contrôles MVC fabriqués côté serveur
                // Cete architcture de code client (MVVM) commence à s'intégre dans le projet GDM Web
                // à partir du module Oeuvre (Mai/2017)
                // Ceci facilite bcp par la suite les règles de gestion côté client 
                // (cinématque écran, validation 1er niveau , ..)


                htmlAtts.Add(dic);
            }

            string value = string.Empty;

            string fields = string.Empty;
            for (int i = 0; i < nbrFields; i++)
            {
                TextBoxBuilder<string> tb = TextBox();
                htmlAtts[i] = setMvvmBindings(tb, htmlAtts[i], null, propertyNames[i], allReadOnly[i]);
                tb.Name(propertyNames[i]);
                tb.HtmlAttributes(htmlAtts[i]);
                fields += $" {tb}";
            }
            fields = fields.TrimStart();
            value = getFieldsRoom(labelText, col_md, label_col_md, box_col_md, fields, isRequired: isRequired);


            return new MvcHtmlString(value);
        }

        public TextBoxBuilder<string> NeoRefDataTextBox(string inputName, int maxLength = 0,
            int width = 150, string unity = "px", bool readOnly = false)
        {
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("style", $"width: {width}{unity}");

            if (maxLength > 0)
            {
                htmlAtts.Add("maxlength", maxLength.ToString());
            }
            TextBoxBuilder<string> tb = TextBox();
            tb.Name(inputName);
            tb.HtmlAttributes(htmlAtts);
            return tb;
        }

        public TextBoxBuilder<string> NeoItemPickerTextBox(string dataMember, EnumListMode serviceName,
            string onChangeHandler = "", bool selectionDisabled = true)
        {
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("style", $"width:100%");
            //MCA : 24.09.2018
            // fiche 637
            if (selectionDisabled)
            {
                htmlAtts.Add("readonly", "readonly");
                htmlAtts.Add("class", "input-disabled");
            }
            htmlAtts.Add("neo-role", "itemPickerInput");
            htmlAtts.Add("pickerServiceName", serviceName.ToString());
           TextBoxBuilder<string> tb = TextBox();
            string dataBinder = null;
            if (!string.IsNullOrEmpty(onChangeHandler))
                dataBinder = $"events: {{ change: {onChangeHandler}}}";
            htmlAtts = setMvvmBindings(tb, htmlAtts, dataBinder, dataMember);
            tb.Name(dataMember); // pour que le binding ait lieu
            tb.HtmlAttributes(htmlAtts);
            return tb;
        }

        public DatePickerBuilder NeoRefDataDateTime(string inputName, int maxLength = 0,
         int width = 150, string unity = "px", bool readOnly = false, DateTime? defaultValue = null)
        {
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("style", $"width: {width}{unity}");

            if (maxLength > 0)
            {
                htmlAtts.Add("maxlength", maxLength.ToString());
            }
            DatePickerBuilder dpn = DatePicker();
            dpn.HtmlAttributes(htmlAtts);
            dpn.Format("dd/MM/yyyy");
            dpn.Name(inputName);
            if (defaultValue != null)
            {
                dpn.Value(defaultValue);

            }

            return dpn;
        }
    }
}
