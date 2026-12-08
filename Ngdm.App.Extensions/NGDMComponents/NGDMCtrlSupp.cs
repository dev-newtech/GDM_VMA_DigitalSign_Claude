using Kendo.Mvc.UI.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Ngdm.App.Extensions
{
    public partial class NeoComponents<TModel>
    {
        /// <summary>
        /// Creates new view footer peronalized for NGDM.
        /// </summary>
        /// <param name="footerCheckExp"></param>
        /// <param name="footerSuppDateExp"></param>
        /// <param name="footerOperateurExp"></param>
        /// <param name="footerCreaDateExp"></param>
        /// <param name="footerModiDateExp"></param>
        /// <returns></returns>
        public MvcHtmlString NGDMCtrlSupp(Expression<Func<TModel, bool>> footerCheckExp = null,
            Expression<Func<TModel, DateTime?>> footerSuppDateExp = null,
            Expression<Func<TModel, string>> footerOperateurExp = null,
            Expression<Func<TModel, DateTime?>> footerCreaDateExp = null,
            Expression<Func<TModel, DateTime?>> footerModiDateExp = null)
        {
            string value = string.Empty;
            int nbr = 0;
            //********************   
            value += "<div class=\"container-fluid\">";
            value += "<div class='form-horizontal'>";
            value += "<div class=\"col-md-12\">";
            if (footerCheckExp != null)
            {
                nbr++;
                value += NeoCheckBox("Supprimé", footerCheckExp, col_md: 3, label_col_md: 4, box_col_md: 6, onClickEvent: true);
            }
            if (footerSuppDateExp != null)
            {
                nbr++;
                value += NeoFieldBox("Date supp.", footerSuppDateExp, col_md: 4, label_col_md: 4, box_col_md: 6, readOnly: true);
            }
            if (footerOperateurExp != null)
            {
                nbr++;
                value += NeoFieldBox("Opérateur", footerOperateurExp, col_md: 3, label_col_md: 4, box_col_md: 6, readOnly: true);
            }
            if (nbr == 3)
            {
                value += "</div></div><div class='form-horizontal'><div class='form-col-md-12'>";
                nbr = 0;
            }
            if (footerCreaDateExp != null)
            {
                nbr++;
                value += NeoFieldBox("Date créa.", footerCreaDateExp, col_md: 3, label_col_md: 4, box_col_md: 6, readOnly: true);
            }
            if (nbr == 3)
            {
                value += "</div></div><div class='form-horizontal'><div class='form-col-md-12'>";
                nbr = 0;
            }
            if (footerCreaDateExp != null)
            {
                nbr++;
                value += NeoFieldBox("Date modif.", footerModiDateExp, col_md: 4, label_col_md: 4, box_col_md: 6, readOnly: true);
            }
            value += "</div>";
            value += "</div>";
            value += "</div>";//fin
            return new MvcHtmlString(value);
        }

    }
}
