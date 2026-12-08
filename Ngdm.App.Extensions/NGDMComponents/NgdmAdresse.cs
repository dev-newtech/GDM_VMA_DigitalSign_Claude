using Kendo.Mvc.UI.Fluent;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.Mvc;

namespace Ngdm.App.Extensions
{
    public partial class NeoComponents<TModel>
    {
        public MvcHtmlString NGDMAddress(Expression<Func<TModel, string>> adresse,
          Expression<Func<TModel, string>> codePostale,
          Expression<Func<TModel, string>> ville,
          Expression<Func<TModel, string>> pays, int adressFielsWidth = 300, 
          string unity = "px", double devisor = 3.5, int col_md = 12
            , int label_col_md = 4, int box_col_md = 6, string dataBindAttr = "")
        {
            string propertyName = adresse.PropertyName();
            bool   isRequired = adresse.PropertyIsRequired<TModel>();
            string value = string.Empty;

            IDictionary<string, object> htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {adressFielsWidth}{unity}");

            //********************
            TextBoxBuilder<string> adr = TextBoxFor(adresse);
            htmlatts = setMvvmBindings(adr, htmlatts, dataBindAttr, adresse.PropertyName());
            adr.HtmlAttributes(htmlatts);

            htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {(int)(adressFielsWidth / devisor)}{unity}");
            TextBoxBuilder<string> cp = TextBoxFor(codePostale);
            htmlatts = setMvvmBindings(cp, htmlatts, dataBindAttr, codePostale.PropertyName());
            cp.HtmlAttributes(htmlatts);

            htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {(int)(adressFielsWidth / devisor)}{unity}");
            TextBoxBuilder<string> vl = TextBoxFor(ville);
            htmlatts = setMvvmBindings(vl, htmlatts, dataBindAttr, ville.PropertyName());
            vl.HtmlAttributes(htmlatts);

            htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {(int)(adressFielsWidth / devisor)}{unity}");
            TextBoxBuilder<string> ps = TextBoxFor(pays);
            htmlatts = setMvvmBindings(ps, htmlatts, dataBindAttr, pays.PropertyName());
            ps.HtmlAttributes(htmlatts);

            //********************  
            //MMA 27/02/2017 : On n'a pas besoin de row.                                                              
            // value += "<div class='row'>";
            value += getRoom("Adresse", col_md, label_col_md, box_col_md, $"{adr}", viewModelPropertyName: propertyName, isRequired: isRequired);
            //  value += "</div>";
            //*******************************
            //  value += "<div class='row'>";
            propertyName = codePostale.PropertyName();
            isRequired = codePostale.PropertyIsRequired<TModel>();
            value += getRoom("CP, Ville, Pays", col_md, label_col_md, box_col_md, $"{cp} {vl} {ps}", viewModelPropertyName: propertyName, isRequired: isRequired);
            //  value += "</div>";
            return new MvcHtmlString(value);
        }
    }
}
