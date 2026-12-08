using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Ngdm.App.Extensions
{
    public static class NeoHtmlHelperExtention
    {
        public static NeoComponents<TModel> NeoMvcControls<TModel>(this HtmlHelper<TModel> helper)
        {
            return new NeoComponents<TModel>(helper);
        }
    }
}
