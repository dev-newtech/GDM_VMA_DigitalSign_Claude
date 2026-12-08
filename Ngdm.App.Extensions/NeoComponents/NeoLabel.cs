using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Mvc.Html;

namespace Ngdm.App.Extensions
{
    public partial class NeoComponents<TModel>
    {
        /// <summary>
        /// Draws a simple label with colored text.
        /// </summary>
        /// <param name="labelText"></param>
        /// <param name="textColor"></param>
        /// <returns></returns>
        public MvcHtmlString NeoLabel(string labelText, string textColor)
        {
            MvcHtmlString label = LabelExtensions.Label(htmlHelper, labelText, new { style = $"color:{textColor}" });
            return label;
        }
    }
}
