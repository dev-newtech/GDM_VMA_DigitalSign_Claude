using Kendo.Mvc.UI;
using Kendo.Mvc.UI.Fluent;
using Ngdm.App.Extensions.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Extensions
{

    public partial class NeoComponents<TModel> : WidgetFactory<TModel>
    {
        System.Web.Mvc.HtmlHelper<TModel> htmlHelper;

        /// <summary>
        /// Returns the current controller's name.
        /// </summary>
        private readonly string _areaName;
        private readonly string _controllerName;
        private readonly string _actionName;


        private readonly bool _readOnlyAccess = false;
        public NeoComponents(System.Web.Mvc.HtmlHelper<TModel> htmlHelper) : base(htmlHelper)
        {
            this.htmlHelper = htmlHelper;
            _areaName = (string)htmlHelper.ViewContext.RouteData.DataTokens["area"];
            _controllerName = (string)htmlHelper.ViewContext.RouteData.GetRequiredString("controller");
            _actionName = (string)htmlHelper.ViewContext.RouteData.GetRequiredString("action");
        }

        private IDictionary<string, object> setMvvmBindings(IHtmlString comp, IDictionary<string, object> htmlAtts, string dataBindAttr,
            string propertyName = null, bool readOnly = false)
        {
            string bindValue = "";
            if (!string.IsNullOrEmpty(dataBindAttr))
            {
                if (comp is CheckBoxBuilder || comp is RadioButtonBuilder)
                {
                    if (dataBindAttr.Contains("checked:") == false)
                    {
                        bindValue = string.IsNullOrEmpty(propertyName) ? "" : $"checked:{propertyName},";
                    }
                }
                else if (dataBindAttr.Contains("value:") == false)
                {
                    bindValue = string.IsNullOrEmpty(propertyName) ? "" : $"value:{propertyName},";
                }
            }
            else
            {
                if (comp is CheckBoxBuilder || comp is RadioButtonBuilder)
                {
                    bindValue = string.IsNullOrEmpty(propertyName) ? "" : $"checked:{propertyName},";
                }
                else
                {
                    bindValue = string.IsNullOrEmpty(propertyName) ? "" : $"value:{propertyName},";
                }
            }

            if (readOnly)
            {
                if (!string.IsNullOrEmpty(dataBindAttr))
                {
                    if (dataBindAttr.Contains("enabled") == false && dataBindAttr.Contains("disabled") == false)
                    {
                        htmlAtts.Add("data-bind", $"{bindValue},{dataBindAttr}");
                        htmlAtts.Add("disabled", true);
                    }
                    else
                    {
                        htmlAtts.Add("data-bind", $"{bindValue}{dataBindAttr}");
                    }
                }
                else
                {
                    htmlAtts.Add("data-bind", $"{bindValue}");
                    htmlAtts.Add("disabled", true);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(dataBindAttr))
                {
                    if (dataBindAttr.Contains("enabled") == false && dataBindAttr.Contains("disabled") == false)
                    {
                        htmlAtts.Add("data-bind", $"{bindValue}enabled:isEditable,{dataBindAttr}");
                    }
                    else
                    {
                        htmlAtts.Add("data-bind", $"{bindValue}{dataBindAttr}");
                    }
                }
                else
                {
                    htmlAtts.Add("data-bind", $"{bindValue}enabled:isEditable");
                }
            }

            return htmlAtts;
        }

        private object getDefaultValue(Type type)
        {
            return type.IsValueType ? Activator.CreateInstance(type) : null;
        }
        /// <summary>
        /// Retourne le format (ensemble des DIVs) dans lequel le composant s'affichera.
        /// </summary>
        /// <param name="labelText">Text du libellé du composant</param>
        /// <param name="firstDiv_col_md">col-md-x : préresente le x</param>
        /// <param name="label_col_md">col-md-x : préresente le x</param>
        /// <param name="scdDiv_col_md">col-md-x : préresente le x</param>
        /// <param name="compo">Le composant à afficher</param>
        /// <returns></returns>
        private string getRoom(string labelText, int firstDiv_col_md, int label_col_md, int scdDiv_col_md, object compo,
            bool containsBtns = false, string viewModelPropertyName = "", bool isRequired = false, bool isControlLabel = true,
            string labelAfter = null, bool hidden = false)
        {
            string value = string.Empty;
            string hiddenCss = hidden ? " hidden" : "";
            string cssRequired = isRequired ? " neoRequiredFieldLabel " : " ";
            string forAtrr = string.IsNullOrEmpty(viewModelPropertyName) ? "" : $" for=\"{viewModelPropertyName}\" ";

            value = $"<div class='col-md-{firstDiv_col_md}{hiddenCss}'>";
            value += "<div class='form-group'>";
            if (string.IsNullOrEmpty(labelText) == false)
            {
                //if (string.IsNullOrWhiteSpace(labelText) == false)
                //    labelText += " :";

                string labelCss = isControlLabel ? "control-label" : "text-right";

                value += $"<label {forAtrr} class = '{labelCss} col-md-{label_col_md} {cssRequired}'>{ labelText }</label>";
                value += $"<div class='col-md-{scdDiv_col_md}'>";
            }
            else
            {
                value += $"<div class='{(containsBtns ? "text-center" : "text-left")}'>";
            }

            value += $"{compo}";

            if (string.IsNullOrEmpty(labelAfter))
            {
                value += "</div></div></div>";
            }
            else
            {
                value += "</div>";
                value += "<div class=\"control-label col-md-1\" style=\"text-align:left;\">";
                value += $"<label>{labelAfter}</label>";
                value += "</div>";
                value += "</div></div>";

            }



            return value;
        }



        private string getFieldsRoom(string labelText, int firstDiv_col_md, int label_col_md, int scdDiv_col_md, object compo
         , bool isRequired = false, bool containsBtns = false)
        {
            string value = string.Empty;
            string cssRequired = isRequired ? " neoRequiredFieldLabel " : " ";

            value = $"<div class='col-md-{firstDiv_col_md}'>";
            value += "<div class='form-group'>";
            if (string.IsNullOrEmpty(labelText) == false)
            {
                //if (string.IsNullOrWhiteSpace(labelText) == false)
                //    labelText += " :";
                value += $"<label class='control-label col-md-{label_col_md} {cssRequired}'>{ labelText }</label>";
                value += $"<div class='col-md-{scdDiv_col_md}'>";
            }
            else
            {
                value += $"<div class='{(containsBtns ? "text-center" : "text-left")}'>";
            }

            value += $"{compo}</div></div></div>";
            return value;
        }


    }
}
