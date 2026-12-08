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
        /// <summary>
        /// Creates new RadioBox Group with 2 values (Ok/Ko).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="labelText"></param>
        /// <param name="positiveText"></param>
        /// <param name="negativeText"></param>
        /// <param name="expression"></param>
        /// <param name="col_md"></param>
        /// <returns></returns>
public MvcHtmlString NeoRadioBox(string labelText, string positiveText,
              string negativeText, Expression<Func<TModel, string>> expression,
              string positiveValue = "O", string negativeValue = "N", 
              int col_md = 6, int label_col_md = 4, int box_col_md = 6,
              bool readOnly = false, string dataBindAttr = "")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();

            string value = string.Empty;

            //*********************
            RadioButtonBuilder rbTrue = RadioButtonFor<string>(expression);
            if (string.IsNullOrEmpty(positiveText) == false)
                rbTrue.Label(positiveText);
            rbTrue.Value(positiveValue);
            IDictionary<string, object> htmlAttsTrue = new Dictionary<string, object>();
            htmlAttsTrue = setMvvmBindings(rbTrue, htmlAttsTrue, dataBindAttr, propertyName, readOnly: readOnly);
            rbTrue.HtmlAttributes(htmlAttsTrue);

            //*********************
            RadioButtonBuilder rbFalse = RadioButtonFor<string>(expression);
            if (string.IsNullOrEmpty(negativeText) == false)
                rbFalse.Label(negativeText);
            rbFalse.Value(negativeValue);
            IDictionary<string, object> htmlAttsFalse = new Dictionary<string, object>();
            htmlAttsFalse = setMvvmBindings(rbFalse, htmlAttsFalse, dataBindAttr, propertyName, readOnly: readOnly);
            rbFalse.HtmlAttributes(htmlAttsFalse);


            //*********************
            value = getRoom(labelText, col_md, label_col_md, box_col_md, $"{rbTrue} {rbFalse}", isControlLabel: false, viewModelPropertyName: propertyName, isRequired: isRequired);
            return new MvcHtmlString(value);
        }

        /// <summary>
        /// Creates new RadioBox Group with 3 values (Ok, Ko and Null)
        /// </summary>
        /// <param name="labelText"></param>
        /// <param name="positiveText"></param>
        /// <param name="negativeText"></param>
        /// <param name="nullValueText"></param>
        /// <param name="expression"></param>
        /// <param name="col_md"></param>
        /// <param name="enabled"></param>
        /// <returns></returns>
        public MvcHtmlString NeoRadioBox(string labelText, string positiveText, string negativeText, string nullValueText, Expression<Func<TModel, string>> expression, int col_md = 6, bool enabled = true)
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();

            string value = string.Empty;
            //*********************
            RadioButtonBuilder rbTrue = RadioButtonFor<string>(expression);
            if (string.IsNullOrEmpty(positiveText) == false)
                rbTrue.Label(positiveText);
            rbTrue.Value("O");
            //*********************
            RadioButtonBuilder rbFalse = RadioButtonFor<string>(expression);
            if (string.IsNullOrEmpty(negativeText) == false)
                rbFalse.Label(negativeText);
            rbFalse.Value("N");
            RadioButtonBuilder rbNull = RadioButtonFor<string>(expression);
            if (string.IsNullOrEmpty(nullValueText) == false)
                rbNull.Label(nullValueText);
            rbNull.Value("NO");
            //*********************
            value = getRoom(labelText, col_md, 4, 6, $"{rbTrue} {rbFalse} {rbNull}", isControlLabel: false, viewModelPropertyName: propertyName, isRequired: isRequired);
            return new MvcHtmlString(value);
        }
        /// <summary>
        /// Utilisé par le moteur
        /// MCH: 17/04/2017
        /// </summary>
        /// <param name="radioName"></param>
        /// <param name="positiveText"></param>
        /// <param name="negativeText"></param>
        /// <returns></returns>
        public MvcHtmlString NeoRefdataRadioButton(string radioName,string positiveText,string negativeText)
        {
            string value = string.Empty;
            RadioButtonBuilder rbTrue = RadioButton();
            if (string.IsNullOrEmpty(positiveText) == false)
                rbTrue.Label(positiveText);
            rbTrue.Value(true);
            rbTrue.Name(radioName);
           // return rbTrue;
            RadioButtonBuilder rbFalse = RadioButton();
            if (string.IsNullOrEmpty(negativeText) == false)
                rbFalse.Label(negativeText);
            rbFalse.Value(false);
            rbFalse.Name(radioName);
            value = $"{ rbTrue }{ rbFalse}";
            //This is because the property is of type bool that's why it's displayed uppercase
            value = value.Replace("value=\"True\"","value=\"true\"");
            value = value.Replace("value=\"False\"", "value=\"false\"");
            return new MvcHtmlString(value);
        }
    }
}
