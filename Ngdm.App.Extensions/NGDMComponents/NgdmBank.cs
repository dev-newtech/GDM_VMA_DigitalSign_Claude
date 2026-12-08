using Kendo.Mvc.UI.Fluent;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace Ngdm.App.Extensions
{
    public partial class NeoComponents<TModel>
    {
        public MvcHtmlString NGDMBank<TRib>(
            Expression<Func<TModel, TRib>> AllRIB, 
            Expression<Func<TModel, string>> BANQUE,
           Expression<Func<TModel, string>> GUICHET,
           Expression<Func<TModel, string>> COMPTE,
           Expression<Func<TModel, string>> CLE,
           Expression<Func<TModel, string>> BIC,
           Expression<Func<TModel, string>> IBAN, int col_md = 12, int label_col_md = 4, int box_col_md = 7, 
           int width = 300, string unity = "px", string dataBindAttr = "")
        {
            string propertyName = AllRIB.PropertyName();
            bool isRequired = AllRIB.PropertyIsRequired<TModel>();
            string value = string.Empty;
            //********************
            
            IDictionary<string, object> htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {(int)(width / 5)}{unity}");


            //**** div pour les labels banque guichet compte et clé ****
            value += "<div class='col-md-12'>";
            value += $"<label class=\"control-label col-md-{label_col_md}\"></label>";
            value += $"<div class=\"col-md-{box_col_md}\">";

            TextBoxBuilder <string> bnq = TextBoxFor(BANQUE);
            htmlatts = setMvvmBindings(bnq, htmlatts, dataBindAttr, BANQUE.PropertyName());
            bnq.HtmlAttributes(htmlatts);
            value += "<div style=\"width:"+$"{(int)(width/5)}{ unity}" + ";float:left;text-align:center;\">Banque</div>";

            TextBoxBuilder <string> gch = TextBoxFor(GUICHET);
            htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {(int)(width / 5)}{unity}");
            htmlatts = setMvvmBindings(gch, htmlatts, dataBindAttr, GUICHET.PropertyName());
            gch.HtmlAttributes(htmlatts);
            value += "<div style=\"width:" + $"{(int)(width / 5)}{ unity}" + ";float:left;text-align:center;\">Guichet</div>";

            TextBoxBuilder<string> cmpt = TextBoxFor(COMPTE);
            htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {(int)(width / 3)}{unity}");
            htmlatts = setMvvmBindings(cmpt, htmlatts, dataBindAttr, COMPTE.PropertyName());
            cmpt.HtmlAttributes(htmlatts);
            value += "<div style=\"width:" + $"{(int)(width / 3)}{unity}" + ";float:left;text-align:center;\">Compte</div>";

            TextBoxBuilder<string> cle = TextBoxFor(CLE);
            htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {(int)(width / 7.3)}{unity}");
            htmlatts = setMvvmBindings(cle, htmlatts, dataBindAttr, CLE.PropertyName());
            cle.HtmlAttributes(htmlatts);
            value += "<div style=\"width:" + $"{(int)(width / 7.3)}{unity}" + ";float:left;text-align:center;\">Clé</div></div></div>";

            TextBoxBuilder<string> bic = TextBoxFor(BIC);
            htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {(int)(width / 2)}{unity}");
            htmlatts = setMvvmBindings(bic, htmlatts, dataBindAttr, BIC.PropertyName());
            bic.HtmlAttributes(htmlatts);

            TextBoxBuilder<string> iban = TextBoxFor(IBAN);
            htmlatts = new Dictionary<string, object>();
            htmlatts.Add("style", $"width: {width}{unity}");
            htmlatts = setMvvmBindings(iban, htmlatts, dataBindAttr, IBAN.PropertyName());
            iban.HtmlAttributes(htmlatts);

            //********************                                                                
            // value += "<div class='row'>";
            value += getRoom("RIB", col_md, label_col_md, box_col_md, $"{bnq} {gch} {cmpt} {cle}", viewModelPropertyName: propertyName, isRequired: isRequired);
            // value += "</div>";
            //********************       
            propertyName = IBAN.PropertyName();
            isRequired = IBAN.PropertyIsRequired<TModel>();
            //  value += "<div class='row'>";
            value += getRoom("IBAN", col_md, label_col_md, box_col_md, $"{iban}", viewModelPropertyName: propertyName, isRequired: isRequired);
           //   value += "</div>";
            //******************************* bic
            propertyName = BIC.PropertyName();
            isRequired = BIC.PropertyIsRequired<TModel>();
            //  value += "<div class='row'>";
            value += getRoom("BIC", col_md, label_col_md, box_col_md, $"{bic}", viewModelPropertyName: propertyName, isRequired: isRequired);
            //   value += "</div>";
            return new MvcHtmlString(value);
        }
    }
}
