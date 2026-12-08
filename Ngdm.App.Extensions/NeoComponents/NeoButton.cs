using Kendo.Mvc.UI.Fluent;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.Mvc;

namespace Ngdm.App.Extensions
{
    public partial class NeoComponents<TModel>
    {
        public MvcHtmlString NeoButton(int col_md = 6, NeoButtonActions btnAction = NeoButtonActions.Enregistrer,
            bool readOnly = false, string subview = "", int width = 120, string unity = "px", bool drawParent = true,
            string dataBindAttr = "")
        {
            string value = string.Empty;
            string btnName = $"btn_{_controllerName}{subview}_{btnAction}".ToLower();
            //*********************
            ButtonBuilder btn = Button();
            btn.Name(btnName);

            int actionDroit = NeoButtonUtils.GetBtnActionDroit(_controllerName, btnAction);

            IDictionary<string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("type", "button");
            htmlAtts.Add("style", $"width: {width}{unity}");
            htmlAtts.Add("btn-action-id", btnAction.ToString());
            htmlAtts.Add("btn-action-droit", actionDroit);

            htmlAtts = setMvvmBindings(btn, htmlAtts, dataBindAttr, readOnly: readOnly);

            btn.HtmlAttributes(htmlAtts);

            if (string.IsNullOrEmpty(dataBindAttr))
            {
                btn.Events(ev => ev.Click($"{btnName}_onclick"));
            };

            string buttonText = NeoButtonUtils.GetBtnActionText(btnAction);
            string iconHtml = NeoButtonUtils.GetBtnIconHtml(btnAction);
            string htmlContent = $"{iconHtml} {buttonText}";
            btn.Content(htmlContent);
            //*********************
            if (drawParent)
            {
                value = getRoom("", col_md, 4, 6, btn);
                return new MvcHtmlString(value);
            }
            else
            {
                return new MvcHtmlString(btn.ToString());
            }
        }
        public MvcHtmlString NeoButtonItemPicker(EnumListMode targetListMode,  string jsHandler, bool readOnly = false)
        {
            string value = string.Empty;
            //*********************
            ButtonBuilder btn = Button();
            btn.Name($"btnSelect_{targetListMode.ToString()}");

            IDictionary <string, object> htmlAtts = new Dictionary<string, object>();
            htmlAtts.Add("type", "button");
            htmlAtts.Add("style", $"width: 40px");
            htmlAtts.Add("onclick", jsHandler);

            if (readOnly)
            {
                htmlAtts.Add("disabled", true);
            }
            else
            {
                htmlAtts.Add("data-bind", "enabled:isEditable");
            }
            btn.HtmlAttributes(htmlAtts);

            string buttonText = NeoButtonUtils.GetBtnActionText(NeoButtonActions.SelectDataItem);
            string iconHtml = NeoButtonUtils.GetBtnIconHtml(NeoButtonActions.SelectDataItem);
            string htmlContent = $"{iconHtml} {buttonText}";
            btn.Content(htmlContent);
            //*********************
            return new MvcHtmlString(btn.ToString());
        }

        ///// <summary>
        ///// Creates new Ok and Ko buttons : Like 'Valider' & 'Annuler'
        ///// </summary>
        ///// <param name="positiveBtnText">If not set, takes action name</param>
        ///// <param name="negativeBtnText">If not set, takes action name</param>
        ///// <param name="col_md"></param>
        ///// <param name="positiveAction">Positive button action</param>
        ///// <param name="negativeAction">Negative button action</param>
        ///// <returns></returns>
        public MvcHtmlString NeoOkKoButtons(int col_md = 6, NeoButtonActions positiveAction = NeoButtonActions.Enregistrer,
            NeoButtonActions negativeAction = NeoButtonActions.Annuler, int btnWidth = 100, string subview = "")
        {
            string value = string.Empty;
            string pBtnName = $"btn_{_controllerName}{subview}_{positiveAction}".ToLower();
            string nBtnName = $"btn_{_controllerName}{subview}_{negativeAction}".ToLower();
            var htmlAtts = new { type = "button", style = $"width:{btnWidth}px" };
            //*********************
            ButtonBuilder pbtn = Button();
            pbtn.Name(pBtnName);
            pbtn.HtmlAttributes(htmlAtts);
            pbtn.Events(ev => ev.Click($"{pBtnName}_onclick"));
            string positiveBtnText = NeoButtonUtils.GetBtnActionText(positiveAction);

            string iconHtmlFaPosi = NeoButtonUtils.GetBtnIconHtml(positiveAction);
            string htmlContentPosi = $"{iconHtmlFaPosi} {positiveBtnText}";
            pbtn.Content(htmlContentPosi);

            //*********************
            ButtonBuilder nbtn = Button();
            nbtn.Name(nBtnName);
            nbtn.HtmlAttributes(htmlAtts);
            nbtn.Events(ev => ev.Click($"{nBtnName}_onclick"));
            string negativeBtnText = NeoButtonUtils.GetBtnActionText(negativeAction); ;

            string iconHtmlFaNega = NeoButtonUtils.GetBtnIconHtml(negativeAction);
            string htmlContentNega = $"<span class=\"fa {iconHtmlFaNega}\"></span> {negativeBtnText}";
            nbtn.Content(htmlContentNega);
            //*********************
            value = getRoom("", col_md, 4, 6, $"{pbtn} {nbtn}", containsBtns: true);
            return new MvcHtmlString(value);
        }

    }
}
