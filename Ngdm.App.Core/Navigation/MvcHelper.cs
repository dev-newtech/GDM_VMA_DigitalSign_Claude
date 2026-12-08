using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Ajax;

namespace Ngdm.App.Core.Navigation
{
    public static class MvcHelper
    {

        public static IHtmlString NeoSubMenuActionLink(this HtmlHelper htmlHelper, AjaxHelper ajaxHelper, string containerId, bool initTabs, string linkText, string actionName, string controllerName, string areaName, object routedValues = null, object htmlAttributes = null)
        {
            string hrefInner = string.Format("<span class= \"sub-menu-text\">{0}</span>", linkText);

            string functionBegin = string.Format("return OnContentBeforeCall(xhr, '{0}');", containerId);
            string functionSuccess = string.Format("OnContentSuccess(data, xhr, status, '{0}', {1});", containerId, initTabs ? "true" : "false");
            string functionError = string.Format("OnContentFail(xhr, status, error, '{0}');", containerId);
            routedValues = new { Area = areaName, Controller = controllerName };


            /*
             
             OnBegin – xhr
            OnComplete – xhr, status
            OnSuccess – data, status, xhr
            OnFailure – xhr, status, error
 
             */
            MvcHtmlString strHtmlLink = System.Web.Mvc.Ajax.AjaxExtensions.ActionLink(ajaxHelper,
                         linkText, actionName,
                        controllerName,
                        routedValues,
                        new AjaxOptions
                        {
                            HttpMethod = "GET",
                            InsertionMode = InsertionMode.Replace,
                            UpdateTargetId = containerId,
                            OnBegin = functionBegin,
                            OnSuccess = functionSuccess,
                            OnFailure = functionError
                        },
                        htmlAttributes
                        );

            IHtmlString strHtmlMenu = htmlHelper.Raw(strHtmlLink.ToHtmlString());

            return strHtmlMenu;

        }


        public static IHtmlString NeoMenuActionLink(this HtmlHelper htmlHelper, AjaxHelper ajaxHelper, string containerId, bool initTabs, string linkText, string actionName, string controllerName, string areaName, string iconFa, string topicId = null)
        {
            string hrefInner = string.Format("<i class=\" fa {0}\"></i> <span id=\"spanMenuText\"class=\"menu-text\">{1}</span>", iconFa, linkText);
            //string hrefInner = string.Format("<i class=\" fa {0}\"></i> {1}", iconFa, linkText);
            object routedValues = null;

            string functionBegin = string.Format("return OnContentBeforeCall(xhr, '{0}');", containerId);
            string functionSuccess = string.Format("OnContentSuccess(data, xhr, status, '{0}', {1});", containerId, initTabs ? "true" : "false");
            string functionError = string.Format("OnContentFail(xhr, status, error, '{0}');", containerId);

            if (topicId != null)
                routedValues = new { Area = areaName, Controller = controllerName, topic = topicId };
            else
                routedValues = new { Area = areaName, Controller = controllerName };

            MvcHtmlString strHtmlLink = System.Web.Mvc.Ajax.AjaxExtensions.ActionLink(ajaxHelper,
                        "[replacetext]", actionName,
                        controllerName,
                        routedValues,
                        new AjaxOptions
                        {
                            HttpMethod = "GET",
                            InsertionMode = InsertionMode.Replace,
                            UpdateTargetId = containerId,
                            OnBegin = functionBegin,
                            OnSuccess = functionSuccess,
                            OnFailure = functionError
                        },
                        null
                        );

            IHtmlString strHtmlMenu = htmlHelper.Raw(strHtmlLink.ToHtmlString().Replace("[replacetext]", hrefInner));

            return strHtmlMenu;

        }
        public static IHtmlString NeoMenuBarActionLink(this HtmlHelper htmlHelper, AjaxHelper ajaxHelper, string containerId,
            bool initTabs, string linkText, string actionName, string controllerName, string areaName, object htmlAttributes = null)
        {
            string functionBegin = string.Format("return OnContentBeforeCall(xhr, '{0}');", containerId);
            string functionSuccess = string.Format("OnContentSuccess(data, xhr, status, '{0}', {1});", containerId, initTabs ? "true" : "false");
            string functionError = string.Format("OnContentFail(xhr, status, error, '{0}');", containerId);
            object routedValues = new { Area = areaName, Controller = controllerName };

            MvcHtmlString strHtmlLink = System.Web.Mvc.Ajax.AjaxExtensions.ActionLink(ajaxHelper,
                        linkText, actionName,
                        controllerName,
                        routedValues,
                        new AjaxOptions
                        {
                            HttpMethod = "GET",
                            InsertionMode = InsertionMode.Replace,
                            UpdateTargetId = containerId,
                            OnBegin = functionBegin,
                            OnSuccess = functionSuccess,
                            OnFailure = functionError
                        },
                        htmlAttributes
                        );

            IHtmlString strHtmlMenu = htmlHelper.Raw(strHtmlLink.ToHtmlString());

            return strHtmlMenu;

        }

        public static IHtmlString NeoMenuBarMvvmActionLink(this HtmlHelper htmlHelper, AjaxHelper ajaxHelper, string containerId,
        bool initTabs, string linkText, string actionName, string controllerName, string areaName,
            string mvvmBindService, object htmlAttributes = null)
        {
            string functionBegin = $"return navigationContext.OnContentMvvmBeforeCall(xhr, '{containerId}')";
            string functionSuccess = $"navigationContext.OnContentMvvmSuccess(data, xhr, status, '{containerId}', '{mvvmBindService}');";
            string functionError = $"navigationContext.OnContentMvvmFail(xhr, status, error, '{containerId}')";
            object routedValues = new { Area = areaName, Controller = controllerName };

            MvcHtmlString strHtmlLink = System.Web.Mvc.Ajax.AjaxExtensions.ActionLink(ajaxHelper,
                        linkText, actionName,
                        controllerName,
                        routedValues,
                        new AjaxOptions
                        {
                            HttpMethod = "GET",
                            InsertionMode = InsertionMode.Replace,
                            UpdateTargetId = containerId,
                            OnBegin = functionBegin,
                            OnSuccess = functionSuccess,
                            OnFailure = functionError
                        },
                        htmlAttributes
                        );

            IHtmlString strHtmlMenu = htmlHelper.Raw(strHtmlLink.ToHtmlString());

            return strHtmlMenu;

        }


        public static IHtmlString NeoMenuBarRefDataActionLink(this HtmlHelper htmlHelper, AjaxHelper ajaxHelper,
            string linkText, string tableName)
        {
            string areaName = "RefData";
            string controllerName = "Main";
            string actionName = "Index";
            string containerId = "content-inner";

            string functionBegin = string.Format("return OnContentBeforeCall(xhr, '{0}');", containerId);
            string functionSuccess = string.Format("OnContentSuccess(data, xhr, status, '{0}', {1});", containerId, "false");
            string functionError = string.Format("OnContentFail(xhr, status, error, '{0}');", containerId);

            object routedValues = new { Area = areaName, Controller = controllerName, tableName = tableName, listTitle = linkText };

            MvcHtmlString strHtmlLink = System.Web.Mvc.Ajax.AjaxExtensions.ActionLink(ajaxHelper,
                        linkText, actionName,
                        controllerName,
                        routedValues,
                        new AjaxOptions
                        {
                            HttpMethod = "GET",
                            InsertionMode = InsertionMode.Replace,
                            UpdateTargetId = containerId,
                            OnBegin = functionBegin,
                            OnSuccess = functionSuccess,
                            OnFailure = functionError
                        },
                        null
                        );

            IHtmlString strHtmlMenu = htmlHelper.Raw(strHtmlLink.ToHtmlString());

            return strHtmlMenu;

        }

        public static IHtmlString NeoMenuActionLink(this HtmlHelper htmlHelper, AjaxHelper ajaxHelper, string containerId, bool initTabs, IEnumerable<VMMenu> menus, string moduleName, string iconFa)
        {
            VMMenu menu = menus.FirstOrDefault(m => m.LinkText.ToLower() == moduleName.ToLower());
            if (menu == null)
            {
                return new MvcHtmlString(string.Empty);
            }

            IHtmlString strHtmlMenu = NeoMenuActionLink(htmlHelper, ajaxHelper, containerId, initTabs, menu.LinkText, menu.ActionName, menu.ControllerName, menu.Area, iconFa);

            return strHtmlMenu;

        }

        public static IHtmlString NeoMenuBarActionLink(this HtmlHelper htmlHelper, AjaxHelper ajaxHelper, string containerId, bool initTabs, string linkText, string actionName, string controllerName, string areaName, string iconFa, string topicId = null)
        {
            string functionBegin = string.Format("return OnContentBeforeCall(xhr, '{0}');", containerId);
            string functionSuccess = string.Format("OnContentSuccess(data, xhr, status, '{0}', {1});", containerId, initTabs ? "true" : "false");
            string functionError = string.Format("OnContentFail(xhr, status, error, '{0}');", containerId);
            object routedValues = new { Area = areaName, Controller = controllerName };
            MvcHtmlString strHtmlLink = System.Web.Mvc.Ajax.AjaxExtensions.ActionLink(ajaxHelper,
            linkText, actionName,
            controllerName,
            routedValues,
            new AjaxOptions
            {
                HttpMethod = "GET",
                InsertionMode = InsertionMode.Replace,
                UpdateTargetId = containerId,
                OnBegin = functionBegin,
                OnSuccess = functionSuccess,
                OnFailure = functionError
            },
            null
            );
            IHtmlString strHtmlMenu = htmlHelper.Raw(strHtmlLink.ToHtmlString());
            return strHtmlMenu;
        }
    }
}