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
        /// Creates a new CheckBox.
        /// </summary>
        /// <param name="labelText"></param>
        /// <param name="expression"></param>
        /// <param name="col_md"></param>
        /// <param name="enabled"></param>
        /// <returns></returns>
        public MvcHtmlString NeoCheckBox(string labelText, Expression<Func<TModel, bool>> expression,
            int col_md = 6, int label_col_md = 8, int box_col_md = 1,
            bool onClickEvent = false, bool readOnly = false,
            string dataBindAttr = "")
        {
            string value = string.Empty;
            string memberName = expression.PropertyName();
            bool isRequired = expression.PropertyIsRequired<TModel>();
            CheckBoxBuilder cb = CheckBoxFor<bool>(expression);
            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts = setMvvmBindings(cb, htmlAtts, dataBindAttr, memberName, readOnly: readOnly);
            if (onClickEvent)
            {
                if (string.IsNullOrEmpty(memberName) == false)
                {
                    memberName = memberName.ToLower().Replace("_bool", "");
                    htmlAtts.Add("onclick" , $"{memberName}_onclick(this)");
                }
            }
            cb.HtmlAttributes(htmlAtts);

            value = getRoom(labelText, col_md, label_col_md, box_col_md, cb, isControlLabel: false, isRequired: isRequired);
            return new MvcHtmlString(value);
        }

        public CheckBoxBuilder NeoRefDataCheckBox(string checkName)
        {
            string value = string.Empty;
            CheckBoxBuilder cb = CheckBox();
            cb.Name(checkName);
            return cb;
        }

    }
}
