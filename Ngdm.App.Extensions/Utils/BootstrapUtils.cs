using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions.Utils
{
    public class BootstrapUtils
    {
        public static string GetCssUI(EnumBootStrapColor bsColor, EnumBootStrapTextType bsTextType)
        {
            string _bsColor = bsColor.ToString().ToLower();
            string _bsTextType = bsTextType.ToString().ToLower();
            string css = $"{_bsTextType} {_bsTextType }-{_bsColor}";
            /*
                css = "<span class="label label-default">
                css = "<span class="label label-success">
                css = "<span class="label label-primary">
                css = "<span class="label label-info">   
                css = "<span class="label label-warning">
                css = "<span class="label label-danger"> 
                css = "<span class="label label-purple"> 
                css = "<span class="label label-inverse">
                css = "<span class="label label-pink">   
            */
            return css;
        }
        // utilisé 
        public static string GetCssUIExpression(string bsColorExpression, EnumBootStrapTextType bsTextType)
        {
            string _bsTextType = bsTextType.ToString().ToLower();
            string css = $"{_bsTextType} {_bsTextType }-{bsColorExpression}";
            /*
                css = "<span class="label label-default">
                css = "<span class="label label-success">
                css = "<span class="label label-primary">
                css = "<span class="label label-info">   
                css = "<span class="label label-warning">
                css = "<span class="label label-danger"> 
                css = "<span class="label label-purple"> 
                css = "<span class="label label-inverse">
                css = "<span class="label label-pink">   
            */
            return css;
        }

        public static string GetCssUIExpression_NUMBER(string columnName, EnumBootStrapTextType bsTextType)
        {
            string _bsTextType = bsTextType.ToString().ToLower();
            string cssDefault = $"{_bsTextType} {_bsTextType }-dark";
            string css = $"#: data.{columnName} !== null && parseInt(data.{columnName}) > 0 ? '{cssDefault}': ''#";
            return css;
        }
    }
}
