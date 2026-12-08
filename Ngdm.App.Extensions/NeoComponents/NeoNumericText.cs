using Kendo.Mvc.UI.Fluent;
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

        public MvcHtmlString NeoNumericText(string labelText, Expression<Func<TModel, int?>> expression,
     string inputName = null, int col_md = 6, int label_col_md = 4, int box_col_md = 6, int width = 150, string unity = "px", bool readOnly = false,
    bool textChangedEvent = false, string subview = "", int numericNDecimal = 0, string numericFormat = "n2",
    int? numericMinValue = null, int? numericMaxValue = null, string labelAfter = null,
     string dataBindAttr = "")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();
            int maxLength = expression.PropertyMaxLength<TModel>();

            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();

            htmlAtts.Add("style", $"width: {width}{unity}");

            if (maxLength > 0)
            {
                htmlAtts.Add("maxlength", maxLength.ToString());
            }
            if (textChangedEvent)
            {
                string changeEventAction = $"fbox_{_controllerName}{subview}_{propertyName}_onchange(this)";
                htmlAtts.Add("onchange", changeEventAction);
            }

            string value = string.Empty;
            NumericTextBoxBuilder<int> tb = NumericTextBoxFor<int>(expression);
            htmlAtts = setMvvmBindings(tb, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);

            // Si c'est un critère de filtre, affiner le nom car 
            // si +ieurs combo avec le même nom, la combo ne se dessine pas
            if (!string.IsNullOrEmpty(inputName))
            {
                tb.Name(inputName);
            }

            tb.Min(numericMinValue);
            tb.Max(numericMaxValue);
            tb.Decimals(numericNDecimal);
            tb.Format(numericFormat);
            tb.HtmlAttributes(htmlAtts);
            value = getRoom(labelText, col_md, label_col_md, box_col_md, tb, viewModelPropertyName: propertyName,
                isRequired: isRequired, labelAfter: labelAfter);
            return new MvcHtmlString(value);
        }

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
        public MvcHtmlString NeoNumericText(string labelText, Expression<Func<TModel, decimal?>> expression,
            int col_md = 6, int label_col_md = 4, int box_col_md = 6, int width = 150, string unity = "px", bool readOnly = false,
            bool textChangedEvent = false, string subview = "", int numericNDecimal = 0,  string numericFormat = "n2",
            decimal? numericMinValue = null, decimal? numericMaxValue = null, string labelAfter = null,
            string dataBindAttr = "")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();
            int maxLength = expression.PropertyMaxLength<TModel>();

            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
         
            htmlAtts.Add("style", $"width: {width}{unity}");

            if (maxLength > 0)
            {
                htmlAtts.Add("maxlength", maxLength.ToString());
            }
            if (textChangedEvent)
            {
                string changeEventAction = $"fbox_{_controllerName}{subview}_{propertyName}_onchange(this)";
                htmlAtts.Add("onchange", changeEventAction);
            }

            string value = string.Empty;
            NumericTextBoxBuilder<decimal> tb = NumericTextBoxFor<decimal>(expression);
            htmlAtts = setMvvmBindings(tb, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);
            tb.Min(numericMinValue);
            tb.Max(numericMaxValue);
            tb.Decimals(numericNDecimal);
            tb.Format(numericFormat);
            tb.HtmlAttributes(htmlAtts);
            value = getRoom(labelText, col_md, label_col_md, box_col_md, tb, viewModelPropertyName: propertyName, 
                isRequired: isRequired, labelAfter:labelAfter);
            return new MvcHtmlString(value);
        }
        public NumericTextBoxBuilder<decimal> NeoRefDataTextBoxNumeric(string inputName, int maxLength = 0,
          int width = 150, string unity = "px", bool readOnly = false)
        {
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("style", $"width: {width}{unity}");

            if (maxLength > 0)
            {
                htmlAtts.Add("maxlength", maxLength.ToString());
            }

            NumericTextBoxBuilder<decimal> tb = NumericTextBox<decimal>();
            tb.Name(inputName);
            tb.HtmlAttributes(htmlAtts);
            return tb;
        }

    }
}
