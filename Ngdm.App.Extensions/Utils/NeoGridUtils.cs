using Kendo.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.UI.Fluent;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions.Utils
{
    public enum NeoGridEditingMode
    {
        Default,
        Popup,
        InLine,
        InCell
    }

    public static class NeoGridUtils
    {

        public static Action<GridBoundColumnFilterableBuilder> SetFilter(string title)
        {
            Action<GridBoundColumnFilterableBuilder> action = filter => filter.Operators(op => op.ForString(str => str.Clear().StartsWith("Commence par")))
             .Messages(messages => messages.Info("Code opérateur à rechercher :").Filter("Appliquer").Clear("Annuler"));
            return action;
        }

        public static Action<PageableMessagesBuilder> SetPagingMessages(string dataItemTitle)
        {
            Action<PageableMessagesBuilder> action = messages => messages
                                             .Display(string.Concat(CST_Kendo.NEO_GridPagingDisplay, dataItemTitle, "(s)"))
                                             .Empty(string.Format(CST_Kendo.NEO_GridPagingEmpty, dataItemTitle))
                                             .First(CST_Kendo.NEO_GridPagingFirst)
                                             .Last(CST_Kendo.NEO_GridPagingLast)
                                             .Next(CST_Kendo.NEO_GridPagingNext)
                                             .Previous(CST_Kendo.NEO_GridPagingPrevious)
                                             .Refresh(CST_Kendo.NEO_GridPagingRefresh);
            return action;
        }

        public static string ClientTemplate_ID(string columnName)
        {
            string css = BootstrapUtils.GetCssUI(EnumBootStrapColor.Primary, EnumBootStrapTextType.Label);
            string template = $"<span class='pull-right {css}' id='item_#:{columnName}#'>#: data.{columnName} !== null ? data.{columnName} : ''#</span>";
            return template;
        }
        public static string ClientTemplate_FK(string columnName)
        {
            string css = BootstrapUtils.GetCssUI(EnumBootStrapColor.Inverse, EnumBootStrapTextType.Label);
            string fieldValueFormatted = $"#: data.{columnName} !== null ? data.{columnName} : ''#";
            string template = $"<span class='pull-right {css}'>{fieldValueFormatted}</span>";
            return template;
        }

        public static string ClientTemplate_DATE(string columnName)
        {
            string fieldValueFormatted = $"#: data.{columnName} !== null ? kendo.toString(data.{columnName},'{CST_Core.NEO_SHORT_DATE_FORMAT}') : ''#";
            string template = $"<div class='text-center'>{fieldValueFormatted}</div>";
            return template;
        }

        public static string ClientTemplate_DATE_TIME(string columnName)
        {
            string fieldValueFormatted = $"#: data.{columnName} !== null ? kendo.toString(data.{columnName},'{CST_Core.NEO_DATE_TIME_FORMAT}') : ''#";
            string template = $"<div class='text-center'>{fieldValueFormatted}</div>";
            return template;
        }


        [Obsolete("SST 30/06/2017 - Cette méthode affiche les nombre en badge gris s'ils sont à zéro, çà encombre l'écran")]
        public static string ClientTemplate_NUMBER_OLD(string columnName)
        {
            // rouge si < 0, vert si >= 0
            string bsColorExpression = $"#: data.{columnName} !== null && parseInt(data.{columnName}) > 0 ? 'success': 'inverse'#";
            string css = BootstrapUtils.GetCssUIExpression(bsColorExpression, EnumBootStrapTextType.Badge);
            string fieldValueFormatted = $"#: data.{columnName} !== null ? kendo.toString(data.{columnName},'n0') : ''#";
            string template = $"<span class='pull-right {css}'>{fieldValueFormatted}</span>";
            return template;
        }
        public static string ClientTemplate_NUMBER(string columnName)
        {
            // rouge si < 0, vert si >= 0
            string css = BootstrapUtils.GetCssUIExpression_NUMBER(columnName, EnumBootStrapTextType.Badge);
            string fieldValueFormatted = $"#: data.{columnName} !== null ? kendo.toString(data.{columnName},'n0') : ''#";
            string template = $"<span class='pull-right {css}'>{fieldValueFormatted}</span>";
            return template;
        }
        public static string ClientTemplate_PRCT(string columnName)
        {
            // rouge si < 0, vert si >= 0
            string css = BootstrapUtils.GetCssUIExpression_NUMBER(columnName, EnumBootStrapTextType.Badge);
            string fieldValueFormatted = $"#: data.{columnName} !== null ? kendo.toString(data.{columnName} / 100,'p2') : ''#";
            string template = $"<span class='pull-right {css}'>{fieldValueFormatted}</span>";
            return template;
        }
        public static string ClientTemplate_PRICE(string columnName)
        {
            // rouge si < 0, vert si >= 0
            string bsColorExpression = $"#: data.{columnName} !== null && parseFloat(data.{columnName}) > 0 ? 'purple': 'danger'#";
            string css = BootstrapUtils.GetCssUIExpression(bsColorExpression, EnumBootStrapTextType.Label);
            string fieldValueFormatted = $"#: data.{columnName} !== null ? kendo.toString(data.{columnName},'C') : ''#";
            string template = $"<span class='pull-right {css}'>{fieldValueFormatted}</span>";
            return template;
        }
        public static string ClientTemplate_BOOL(string columnName)
        {
            // info si 'N', primary si 'O' 
            string bsColorExpression = $"#: data.{columnName} === 'O' ? 'purple': 'danger' #";
            string css = BootstrapUtils.GetCssUIExpression(bsColorExpression, EnumBootStrapTextType.Label);
            string fieldValueFormatted = $"#: data.{columnName} !== null ? data.{columnName} : ''#";
            string template = $"<div class='text-center'><span class='{css}'>{fieldValueFormatted}</span></div>";
            return template;
        }

        public static FilterDescriptor GetFilterByFieldName(this DataSourceRequest dsRequest, string fieldName)
        {
            FilterDescriptor filter = null;
            if (dsRequest != null && dsRequest.Filters != null && dsRequest.Filters.Count > 0)
            {
                // Cas de ieurs filtres combinés
                // SST : 12/08/2020
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/849
                if (dsRequest.Filters.Any(f => f is CompositeFilterDescriptor))
                {
                    CompositeFilterDescriptor compositeFilterDesc = dsRequest.Filters?.FirstOrDefault(f => f is CompositeFilterDescriptor) as CompositeFilterDescriptor;
                    filter = compositeFilterDesc.FilterDescriptors.FirstOrDefault(f => (f as FilterDescriptor).Member == fieldName) as FilterDescriptor;// f => f.Member == "TALE_PSEU_NOM");

                }
                else if (dsRequest.Filters.Any(f => f is FilterDescriptor))
                {
                    {
                        filter = dsRequest.Filters?.FirstOrDefault(f => (f as FilterDescriptor).Member == fieldName) as FilterDescriptor;// f => f.Member == "TALE_PSEU_NOM");
                    }
                }
            }
            return filter;
        }

        public static DataSourceRequest RemoveFilter(this DataSourceRequest dsRequest, FilterDescriptor filter)
        {
            if (dsRequest != null && dsRequest.Filters != null && dsRequest.Filters.Count > 0)
            {
                // Cas de ieurs filtres combinés
                // SST : 12/08/2020
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/849
                if (dsRequest.Filters.Any(f => f is CompositeFilterDescriptor))
                {
                    CompositeFilterDescriptor compositeFilterDesc = dsRequest.Filters?.FirstOrDefault(f => f is CompositeFilterDescriptor) as CompositeFilterDescriptor;
                    compositeFilterDesc.FilterDescriptors.Remove(filter);

                }
                else if (dsRequest.Filters.Any(f => f is FilterDescriptor))
                {
                    dsRequest.Filters.Remove(filter);
                }
            }
            return dsRequest;
        }

    }
}
