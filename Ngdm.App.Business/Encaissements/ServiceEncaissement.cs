using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Encaissements
{
    public class ServiceEncaissement : ServiceBase
    {
        MappingContext<AutoMapperEncaissementConfig> _mappingContext = null;
        public ServiceEncaissement(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperEncaissementConfig>(SocieteCode);

        }
        public List<VMAffectation> Liste(ISearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMAffectation> listViewModel = new List<VMAffectation>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder($" WHERE AFFECTATION.SOCI_CODE = '{SocieteCode}' ");

                 strSQLSelect.AppendLine(" SELECT ENCA_ID, MVTF_DATE_OPER, AFFA_LIBE, ");
                 strSQLSelect.AppendLine(" ECHE_LIBE, ENCA_HT, ENCA_BRUT, ENCA_NET, ENCA_TVA, ENCA_TTC,  ");
                strSQLSelect.AppendLine("  TALE_PSEU_NOM + ' ' + TALE_PSEU_PREN AS TALENT_FULL_NAME, CONT_NOM, ");
                 strSQLSelect.AppendLine(" AFFAIRE.OEUV_ID, AFFECTATION.TYMO_CODE, AFFECTATION.MVTF_NUME_OPER, ENCA_SENS,  ");
                 strSQLSelect.AppendLine(" ECHE_FACO_DATE_EXIG, AFFECTATION.AFFA_ID, AFFECTATION.ECHE_RANG, ");
                 strSQLSelect.AppendLine(" FACT_NUME, ENCA_COMP, TYPE_REMU_CODE, ECHE_COMM_SOLD, ECHE_TALE_SOLD ");

                 strSQLFrom.AppendLine(" From Affectation  ");
                 strSQLFrom.AppendLine(" inner join MVT_FOND ON AFFECTATION.MVTF_NUME_OPER = MVT_FOND.MVTF_NUME_OPER ");
                 strSQLFrom.AppendLine(" AND AFFECTATION.TYMO_CODE = MVT_FOND.TYMO_CODE ");
                 strSQLFrom.AppendLine(" AND AFFECTATION.SOCI_CODE = MVT_FOND.SOCI_CODE ");
                 strSQLFrom.AppendLine(" LEFT JOIN ECHEANCE ON ECHEANCE.AFFA_ID = AFFECTATION.AFFA_ID  ");
                 strSQLFrom.AppendLine(" AND  ECHEANCE.ECHE_RANG = AFFECTATION.ECHE_RANG AND ECHEANCE.SOCI_CODE = AFFECTATION.SOCI_CODE ");
                 strSQLFrom.AppendLine(" LEFT JOIN AFFAIRE ON AFFAIRE.AFFA_ID = AFFECTATION.AFFA_ID AND AFFAIRE.SOCI_CODE = AFFECTATION.SOCI_CODE  ");
                 strSQLFrom.AppendLine(" LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID  ");
                 strSQLFrom.AppendLine(" LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID AND ECHEANCE.SOCI_CODE = TALENT.SOCI_CODE  ");
                 strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT ON ECHEANCE.CONT_ID = CONTRACTANT.CONT_ID ");

                strSQLWhere.AppendLine(critere.ToSqlClause<VMAffectation>());

                switch (critere.ListMode)
                {
                    case EnumListMode.ListEncaCommAffaire:
                    case EnumListMode.ListEncaCommTalent:
                    case EnumListMode.ListEncaCommContractant:
                    case EnumListMode.ListEncaCommOeuvre:
                    case EnumListMode.ListEncaCommEcheance :
                        strSQLWhere.AppendLine(" AND AFFECTATION.ENCA_TYPE = 'COM' ");
                        break;
                    case EnumListMode.ListEncaTalAffaire:
                    case EnumListMode.ListEncaTalTalent:
                    case EnumListMode.ListEncaTalContractant:
                    case EnumListMode.ListEncaTalOeuvre:
                    case EnumListMode.ListEncaTalEcheance:
                        strSQLWhere.AppendLine(" AND AFFECTATION.ENCA_TYPE = 'TAL' ");
                        break;

                }
                if (critere.CritereItemId != null)
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListEncaCommAffaire:
                        case EnumListMode.ListEncaTalAffaire:
                            strSQLWhere.AppendLine($" AND AFFECTATION.AFFA_ID = {critere.CritereItemId} ");
                            break;
                        case EnumListMode.ListEncaCommTalent:
                        case EnumListMode.ListEncaTalTalent:
                            strSQLWhere.AppendLine($" AND ECHEANCE.TALE_ID = {critere.CritereItemId} ");
                            break;
                        case EnumListMode.ListEncaCommContractant:
                        case EnumListMode.ListEncaTalContractant:
                            strSQLWhere.AppendLine($" AND ECHEANCE.CONT_ID = {critere.CritereItemId} ");
                            break;
                        case EnumListMode.ListEncaCommOeuvre:
                        case EnumListMode.ListEncaTalOeuvre:
                            strSQLWhere.AppendLine($" AND AFFAIRE.OEUV_ID = {critere.CritereItemId} ");
                            break;

                        case EnumListMode.ListEncaTalEcheance :
                        case EnumListMode.ListEncaCommEcheance:
                            strSQLWhere.AppendLine($" AND ECHEANCE.ECHE_ID = {critere.CritereItemId} ");
                            break;

                    }
                }

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMAffectation>(sqlDb).ToList();

                return listViewModel;
            }
        }
    }
}