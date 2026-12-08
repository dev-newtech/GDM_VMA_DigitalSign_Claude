using Kendo.Mvc.UI.Fluent;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.Mvc;
using System.Web.Mvc.Html;

namespace Ngdm.App.Extensions
{
    public partial class NeoComponents<TModel>
    {
        /// <summary>
        /// Creates new text Editor.
        /// </summary>
        /// <typeparam name="TProperty"></typeparam>
        /// <param name="id"></param>
        /// <param name="labelText"></param>
        /// <param name="expression"></param>
        /// <param name="hasTools"></param>
        /// <param name="col_md"></param>
        /// <param name="width"></param>
        /// <param name="readOnly"></param>
        /// <returns></returns>
        public MvcHtmlString NeoEditor(string labelText, Expression<Func<TModel, string>> expression, int col_md = 6, int label_col_md = 4,
            int box_col_md = 6, int width = 60, string unity = "px", int height = 120, 
            bool readOnly = false, string dataBindAttr = "")
        {
            // SST : 25/02/2017
            // Extraire le nom de propriété et savoir en dynamique si elle est obligatoire
            string propertyName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();

            //for***
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("style", $"@class='k-textbox'; width: {width}{unity}; height:{height}px;");

            MvcHtmlString editor = null;
            htmlAtts = setMvvmBindings(editor, htmlAtts, dataBindAttr, propertyName, readOnly: readOnly);
            editor = htmlHelper.TextAreaFor(expression, htmlAtts);
            
            string value = getRoom(labelText, col_md, label_col_md, box_col_md, editor, viewModelPropertyName: propertyName,
                isRequired: isRequired);
            return new MvcHtmlString(value);
        }


    }
}
