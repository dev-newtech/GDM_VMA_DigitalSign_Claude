using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.RefEntities;
using Ngdm.App.Business.Talents;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Business;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static Ngdm.App.Enums.EnumParametrage;


namespace Ngdm.App.Business.Resume
{
    public class ServiceResume : ServiceBase
    {
        MappingContext<AutoMapperAgentConfig> _mappingContext = null;
        public ServiceResume(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperAgentConfig>(SocieteCode);
        }
        /// <summary>
        /// Gets Agent Contrat List
        /// </summary>
        /// <returns>List of Agent</returns>
        public List<VMContrat> Liste(string codeAgent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLTri = new StringBuilder();
                List<VMContrat> lstViewModel = new List<VMContrat>();

                strSQLSelect.AppendLine(" SELECT TALE_PSEU_NOM,TALE_PSEU_PREN,ACTI_CODE, ");
                strSQLSelect.AppendLine(" AFFAIRE.AFFA_ID,AFFA_LIBE,CATE_OEUV_CODE,CONT_NOM ");
                strSQLFrom.AppendLine(" FROM Contrat  ");
               strSQLFrom.AppendLine(" LEFT JOIN Affaire on Contrat.AFFA_ID = Affaire.AFFA_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN TALENT on TALENT.TALE_ID = Affaire.TALE_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT on CONTRACTANT.CONT_ID = Affaire.AFFA_CONT_COUR_ID ");
                strSQLWhere.AppendLine($" and COTY_CODE = '{CST_Contrats.STI_TYPE_CONTRAT_RESUME}' ");
                strSQLWhere.AppendLine($" and AFFA_AGIN_COUR_COD1 = '{codeAgent}' ");
                strSQLWhere.AppendLine($" and Contrat.SOCI_CODE ='{SocieteCode}' ");
                strSQLTri.AppendLine(" ORDER BY  TALE_PSEU_NOM ,ACTI_CODE  ASC ");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLTri.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMContrat>(sqlDb).ToList();
                return lstViewModel;
            }
        }

    }
}