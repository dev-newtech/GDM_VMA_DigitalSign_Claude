using Kendo.Mvc;
using Kendo.Mvc.UI;
using System;
using Ngdm.App.Business.Base;
using System.Collections.Generic;

namespace Ngdm.App.Business.Talents
{
    /// <summary>
    /// Tri, filtres et pagination de la grille des talents faits par SQL Server (voir RequeteGrilleSql).
    /// </summary>
    public class TalentRequeteSql : RequeteGrilleSql
    {
        // Colonnes de la table Talent affichées dans la liste (sous-requête de ServiceTalent.Liste : Talent.*)
        private static readonly HashSet<string> ColonnesAutorisees = new HashSet<string>(StringComparer.Ordinal)
        {
            "TALE_ID", "CIVI_CODE", "TALE_PSEU_NOM", "TALE_PSEU_PREN", "AGEN_CODE", "TALE_AGEN_AUT1", "TALE_AGEN_AUT2",
            "ASSI_CODE", "PRES_CODE", "COMP_CODE", "STAT_TALE_CODE", "TALE_RESI_FRAN", "TALE_DATE_CREA",
            "TALE_NOM", "TALE_PREN", "TALE_NOM_MARI", "TALE_TRAN_WEB", "TALE_REGR_OEUV", "TALE_SUPR_CHAP",
            "TALE_AGEN_REFE_PCT", "SOCI_CODE"
        };

        private TalentRequeteSql() : base(ColonnesAutorisees, "Q.[TALE_PSEU_NOM] ASC", "TALE_ID", "ASC") { }

        public static bool TryCreer(DataSourceRequest dsRequest, out TalentRequeteSql requete)
        {
            requete = new TalentRequeteSql();
            if (!requete.Initialiser(dsRequest))
            {
                requete = null;
                return false;
            }
            return true;
        }
    }
}
