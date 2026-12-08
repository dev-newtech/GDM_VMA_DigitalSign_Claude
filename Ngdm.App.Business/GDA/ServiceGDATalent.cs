using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Parametrage;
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
using Ngdm.App.ViewModels.Reports;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static Ngdm.App.Enums.EnumParametrage;
using Ngdm.App.ViewModels.Search;

namespace Ngdm.App.Business.GDA
{
    public class ServiceGDATalent : ServiceBase
    {
        MappingContext<AutoMapperGDAConfig> _mappingContext = null;
        public ServiceGDATalent(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperGDAConfig>(SocieteCode);
        }

        public VMTalent_Archive GetTalentArchive(decimal? idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Talent_Archive model = _context.Talent_Archive.FirstOrDefault(t => t.TALE_ARCH_ID == idTalent
                 && t.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    return _mappingContext.GetViewModel<Talent_Archive, VMTalent_Archive>(model);
                }
                //MCA : en cas de null retourner l'objet initiliser 
                return new VMTalent_Archive();

            }
        }

        public List<VMTalent_Archive> Liste(ISearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMTalent_Archive> lstViewModel = new List<VMTalent_Archive>();
                strSQLSelect.AppendLine(" SELECT TALE_ARCH_ID , TALE_ARCH_NOM , TALE_ARCH_PREN ,");
                strSQLSelect.AppendLine(" TALE_ARCH_STAT,TALE_ID ,SOCI_CODE, TALE_ARCH_AUTO,TALE_ARCH_INDX,TALE_ARCH_COMM, ");
                strSQLSelect.AppendLine(" TALE_ARCH_OPER_CODE,TALE_ARCH_DATE_CREA,TALE_ARCH_DATE_MODI ");
                strSQLFrom.AppendLine(" From Talent_Archive ");
                strSQLWhere.AppendLine($" and Talent_Archive.SOCI_CODE ='{SocieteCode}'");
                strSQLSort.AppendLine(" order by TALE_ARCH_NOM ");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMTalent_Archive>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public VMTalent_Archive SaveTalentArchive(VMTalent_Archive item)
        {
            using (EFDbContext _context = new EFDbContext())
            {

                Talent_Archive model = null;
                if (item.TALE_ARCH_ID == 0)
                {
                    item.TALE_ARCH_ID = ServiceIdentification.IdentifiantTalentArchive(_context, SocieteCode);
                    model = GetModelForInsert<VMTalent_Archive, Talent_Archive>(_context, item);
                    model.TALE_ARCH_DATE_CREA = DateTime.Now;
                }
                else
                {
                    model = GetModelForUpdate<VMTalent_Archive, Talent_Archive>(_context, item, m => m.TALE_ARCH_ID == item.TALE_ARCH_ID);
                }
                model.TALE_ARCH_DATE_MODI = DateTime.Now;
                model.TALE_ARCH_OPER_CODE = CurrentUser.UserLogin;
                _context.SaveChanges();
                _mappingContext.SetViewModel<Talent_Archive, VMTalent_Archive>(model, item);
                return item;
            }
        }

        public VMTalent_Archive Delete(VMTalent_Archive item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " DELETE FROM TALENT_ARCHIVE  ";
                ChaineSQL += $" WHERE TALE_ARCH_ID = '{item.TALE_ARCH_ID}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }
    }
}
