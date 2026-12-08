using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Ngdm.App.Core.Shared
{
    public class JsToCSharpModelBinder : DefaultModelBinder 
    {
        // en post json, pour binder le json en argument des ctions mvc
        // pour ne pas transformer les empty string "" en null
        // https://stackoverflow.com/questions/12734083/string-empty-converted-to-null-when-passing-json-object-to-mvc-controller/12734370
        public override object BindModel(ControllerContext controllerContext,
                                   ModelBindingContext bindingContext)
        {
            bindingContext.ModelMetadata.ConvertEmptyStringToNull = false;
            Binders = new ModelBinderDictionary() { DefaultBinder = this };
            return base.BindModel(controllerContext, bindingContext);
        }
    }
}
