using Kendo.Mvc;
using Kendo.Mvc.UI;
using System;
using Ngdm.App.Business.Base;
using System.Collections.Generic;

namespace Ngdm.App.Business.Affaires
{
    /// <summary>
    /// Tri, filtres et pagination de la grille des affaires faits par SQL Server (voir RequeteGrilleSql).
    /// </summary>
    public class AffaireRequeteSql : RequeteGrilleSql
    {
        // Colonnes présentes dans le SELECT de ServiceAffaire.Liste (tous modes de liste)
        private static readonly HashSet<string> ColonnesAutorisees = new HashSet<string>(StringComparer.Ordinal)
        {
            "AFFA_ID", "CATE_OEUV_CODE", "AFFA_PROL", "AFFA_LIBE", "AFFA_TALE_NOM", "ACTI_CODE", "METI_CODE",
            "AFFA_CONT_ORIG_ID", "AFFA_CONT_NOM", "AFFA_CONT_COUR_ID", "AFFA_CONT_SUBR_ID",
            "AFFA_AGIN_ORIG_COD1", "AFFA_AGIN_ORIG_COD2", "AFFA_AGIN_ORIG_COD3",
            "AFFA_AGIN_COUR_COD1", "AFFA_AGIN_COUR_COD2", "AFFA_AGIN_COUR_COD3", "AFFA_AGEX_COUR_CODE",
            "AFFA_TYPE_CLOT", "AFFA_COMM_MODE", "AFFA_CLAU_PCTG", "AFFA_PREV_GLOB", "AFFA_TALE_DCD",
            "OEUV_ID", "OEUV_TITR", "MONN_CODE", "AFFA_PREV_DEVI", "AFFA_TERM_DATE",
            "ASSI_CODE", "COMP_CODE", "PRES_CODE", "AFFA_OPER_CODE", "AFFA_DATE_MODI", "AFFA_ROLE_TENU",
            "SOCI_CODE", "AFFA_VALI", "AFFA_DATE_CREA", "AFFA_COMM_TAUX", "TALE_ID", "AFFA_DATE_FIN_DROI"
        };

        private AffaireRequeteSql() : base(ColonnesAutorisees, "Q.[AFFA_DATE_CREA] DESC", "AFFA_ID", "DESC") { }

        public static bool TryCreer(DataSourceRequest dsRequest, out AffaireRequeteSql requete)
        {
            requete = new AffaireRequeteSql();
            if (!requete.Initialiser(dsRequest))
            {
                requete = null;
                return false;
            }
            return true;
        }
    }
}
