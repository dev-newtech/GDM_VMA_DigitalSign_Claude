using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Talents
{

    public class ServiceTalentSpecialites : ServiceBase
    {
        MappingContext<AutoMapperTalentConfig> _mappingContext = null;
        public ServiceTalentSpecialites(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperTalentConfig>(SocieteCode);
        }

        public List<VMSpecialite_Talent> Liste(decimal idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMSpecialite_Talent> listViewModel = new List<VMSpecialite_Talent>();
                List<Specialite_Talent> listModel = _context.Specialite_Talent.Where(t => t.TALE_ID == idTalent && t.SOCI_CODE == SocieteCode).OrderBy(t => t.SPTA_RANG).ToList();
                if (listModel != null)
                {
                    listViewModel = _mappingContext.GetListViewModel<Specialite_Talent, VMSpecialite_Talent>(listModel);
                }
                return listViewModel;
            }
        }


        public VMSpecialite_Talent Save(VMSpecialite_Talent item)
        {
            if (item == null)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                Specialite_Talent model = null;
                if (item.SPTA_ID == 0)
                {
                    // Si on est en cas de création
                    model = GetModelForInsert<VMSpecialite_Talent, Specialite_Talent>(_context, item);
                    model.SPTA_DATE_CREA = DateTime.Now;
                    model.SPTA_DATE_MODI = DateTime.Now;
                    model.SPTA_OPER_CODE = CurrentUser.UserLogin;
                    model.SPTA_RANG = getNewRank(item.TALE_ID).ToString();

                    // Ecriture dans la base de données Sql server avec EF6
                    _context.SaveChanges();
                }
                else
                {
                    string sqlpdate = "";
                    sqlpdate = sqlpdate + $"  UPDATE[dbo].[Specialite_Talent]                     ";
                    sqlpdate = sqlpdate + $"  SET [TALE_ID] = {item.TALE_ID}            ";
                    sqlpdate = sqlpdate + $" ,[SPEC_CODE] = '{item.SPEC_CODE}'               ";
                    sqlpdate = sqlpdate + $" ,[SPTA_RANG] = '{item.SPTA_RANG}'                 ";
                    sqlpdate = sqlpdate + $" ,[SPTA_LIST] = '{item.SPTA_LIST}'                  ";
                    sqlpdate = sqlpdate + $" ,[SOCI_CODE] = '{CurrentUser.UserSocieteLoginCode}'               ";
                    sqlpdate = sqlpdate + $" ,[SPTA_OPER_CODE] = '{CurrentUser.UserLogin}'     ";
                    sqlpdate = sqlpdate + $" ,[SPTA_DATE_MODI] = '{DateTime.Now.ToShortDateString()}'      ";
                    sqlpdate = sqlpdate + $" WHERE SPTA_ID = {item.SPTA_ID}      ";

                    // Ecriture dans la base de données Sql server avec Sql direct
                    _context.Database.ExecuteSqlCommand(sqlpdate);

                    // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                    model = _context.Specialite_Talent.FirstOrDefault(s => s.SPTA_ID == item.SPTA_ID);
                }

                // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                item = _mappingContext.GetViewModel<Specialite_Talent, VMSpecialite_Talent>(model);

                return item;
            }
        }
        private int getNewRank(decimal idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Specialite_Talent> listModel = _context.Specialite_Talent.Where(t => t.TALE_ID == idTalent && t.SOCI_CODE == SocieteCode).ToList();
                if (listModel.Any() == false)
                {
                    return 1;
                }
                string maxExistingRank = listModel.OrderByDescending(t => t.SPTA_RANG).Take(1)?.FirstOrDefault()?.SPTA_RANG;
                if (string.IsNullOrEmpty(maxExistingRank))
                    return 1;
                else
                {
                    int rank = 1;
                    if (Int32.TryParse(maxExistingRank, out rank))
                    {
                        return rank + 1;
                    }
                    else
                        return 1;
                }
            }
        }
        public bool SetRang(decimal id, EnumListRowUpDown direction)
        {
            if (id == 0)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                Specialite_Talent model = _context.Specialite_Talent.FirstOrDefault(t => t.SPTA_ID == id && t.SOCI_CODE == SocieteCode);
                if (model == null)
                    return false;

                int rank = model.SPTA_RANG.GetIntValue();
                int rankPrevious = rank - 1;
                int rankNext = rank + 1;

                Specialite_Talent modelPrevious = _context.Specialite_Talent.FirstOrDefault(t => t.TALE_ID == model.TALE_ID &&
                t.SPTA_RANG == rankPrevious.ToString() && t.SOCI_CODE == SocieteCode);

                Specialite_Talent modelNext = _context.Specialite_Talent.FirstOrDefault(t => t.TALE_ID == model.TALE_ID &&
                t.SPTA_RANG == rankNext.ToString() && t.SOCI_CODE == SocieteCode);

                switch (direction)
                {
                    case EnumListRowUpDown.UP:

                        if (modelPrevious != null)
                        {
                            model.SPTA_RANG = rankPrevious.ToString();
                            modelPrevious.SPTA_RANG = rank.ToString();
                        }
                        break;

                    case EnumListRowUpDown.DOWN:

                        if (modelNext != null)
                        {
                            model.SPTA_RANG = rankNext.ToString();
                            modelNext.SPTA_RANG = rank.ToString();
                        }
                        break;
                }
                _context.SaveChanges();

                return true;
            }
        }

        public void Delete(decimal id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Specialite_Talent item = _context.Specialite_Talent.FirstOrDefault(i => i.SPTA_ID == id && i.SOCI_CODE == SocieteCode);
                if (item == null)
                    return;
                _context.Specialite_Talent.Remove(item);
                _context.SaveChanges();
            }
        }

        internal void SpecialiteTransfereCV(EFDbContext _context, VMSpecialite_Talent tSpecialite, string societeReceptrice)
        {
            string strSQL = $"SELECT * FROM SPECIALITE_TALENT WHERE TALE_ID='{ tSpecialite.TALE_ID }' AND SPEC_CODE='{ tSpecialite.SPEC_CODE }' AND SOCI_CODE='{ societeReceptrice }'";
            Specialite_Talent specTalent = _context.Specialite_Talent.SqlQuery(strSQL)?.ToList()?.FirstOrDefault();
            bool ajout = false;
            if (specTalent == null)
            {
                ajout = true;
                specTalent = new Specialite_Talent();
            }
            specTalent.SPTA_DATE_CREA = DateTime.Now;// MMA : Ils font ça dans VB6 même dans l'update
            specTalent.SPTA_DATE_MODI = DateTime.Now;
            if (ajout)
            {
                specTalent.SPEC_CODE = tSpecialite.SPEC_CODE;
                specTalent.TALE_ID = tSpecialite.TALE_ID;
                specTalent.SOCI_CODE = societeReceptrice;
                specTalent.SPTA_RANG = tSpecialite.SPTA_RANG;
                specTalent.SPTA_LIST = tSpecialite.SPTA_LIST;
                specTalent.SPTA_OPER_CODE = tSpecialite.SPTA_OPER_CODE;
                _context.Specialite_Talent.Add(specTalent);
            }
            else
            {
                specTalent.SPTA_RANG = tSpecialite.SPTA_RANG;
                specTalent.SPTA_LIST = tSpecialite.SPTA_LIST;
                specTalent.SPTA_OPER_CODE = tSpecialite.SPTA_OPER_CODE;
                _context.Entry(specTalent).State = System.Data.Entity.EntityState.Modified;
            }
        }
    }
}

