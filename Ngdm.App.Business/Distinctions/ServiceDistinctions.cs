using LinqKit;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Cv;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Distinctions
{

    public class ServiceDistinctions : ServiceBase
    {
        MappingContext<AutoMapperTalentConfig> _mappingContext = null;
        private ServiceReferenceCv _serviceCv = null;
        public ServiceDistinctions(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperTalentConfig>(SocieteCode);
            _serviceCv = new ServiceReferenceCv(CurrentUser);
        }
        public List<VMDistinction> Liste(EnumListMode  listMode =  EnumListMode.ListDistinctionTalent, decimal? itemId = null)
        {
            VMSearchCritere critere = new VMSearchCritere()
            {
                ListMode = listMode,
                CritereItemId = itemId
            };
            return Liste(critere);
        }
        public List<VMDistinction> Liste(ISearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMDistinction> listViewModel = new List<VMDistinction>();

                var clauseInit = PredicateBuilder.New<Distinction>(true);

                Expression<Func<Distinction, bool>> clauseWhere = clauseInit.And(d => d.SOCI_CODE == SocieteCode);

                switch (critere.ListMode)
                {
                    case EnumListMode.ListDistinctionTalent:
                        clauseWhere = clauseWhere.And(d => d.TALE_ID == critere.CritereItemId);
                        break;
                    case EnumListMode.ListDistinctionOeuvre:
                        clauseWhere = clauseWhere.And(d => d.OEUV_ID == critere.CritereItemId && d.TALE_ID == null);
                        break;
                }
                List<Distinction> listModel = _context.Distinction.AsExpandable().Where(clauseWhere).OrderByDescending(c => c.DIST_ANNE)
                    .ThenBy(c => c.DIST_RANG).ToList();
                if (listModel != null)
                {
                    listViewModel = _mappingContext.GetListViewModel<Distinction, VMDistinction>(listModel);
                }
                return listViewModel;
            }
        }


        public VMDistinction Save(VMDistinction item)
        {
            if (item == null)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                Distinction model = null;
                if (item.DIST_ID == 0)
                {
                    // Si on est en cas de création
                    model = GetModelForInsert<VMDistinction, Distinction>(_context, item);
                    model.DIST_DATE_CREA = DateTime.Now;
                    model.DIST_DATE_MODI = DateTime.Now;
                    model.DIST_OPER_CODE = CurrentUser.UserLogin;
                    model.DIST_RANG = getNewRank(item);
                }
                else
                {
                    model = GetModelForUpdate<VMDistinction, Distinction>(_context, item, i => i.DIST_ID == item.DIST_ID);
                    model.DIST_DATE_MODI = DateTime.Now;
                    model.DIST_OPER_CODE = CurrentUser.UserLogin;
                }
                // Ecriture dans la base de données Sql server
                _context.SaveChanges();
                // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                item = _mappingContext.GetViewModel<Distinction, VMDistinction>(model);

                return item;
            }
        }
        private decimal getNewRank(VMDistinction item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Distinction> listModel = null;
                if (item.TALE_ID == null && item.OEUV_ID != null)
                {
                    listModel = _context.Distinction.Where(d => d.SOCI_CODE == item.SOCI_CODE && d.DIST_ANNE == item.DIST_ANNE && d.OEUV_ID == item.OEUV_ID && d.TALE_ID == null).ToList();
                }
                else if (item.TALE_ID != null)
                {
                    listModel = _context.Distinction.Where(d => d.SOCI_CODE == item.SOCI_CODE && d.DIST_ANNE == item.DIST_ANNE && d.TALE_ID == item.TALE_ID).ToList();
                }

                if (listModel.Any() == false)
                {
                    return 1;
                }
                decimal? maxExistingRank = listModel.OrderByDescending(t => t.DIST_RANG).Take(1)?.FirstOrDefault()?.DIST_RANG;
                if (maxExistingRank == null)
                    return 1;
                else
                {
                    return maxExistingRank.Value + 1;
                }
            }
        }
        public bool SetRang(decimal id, EnumListRowUpDown direction)
        {
            if (id == 0)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                Distinction model = _context.Distinction.FirstOrDefault(t => t.DIST_ID == id && t.SOCI_CODE == SocieteCode);
                if (model == null)
                    return false;

                int rank = model.DIST_RANG.GetIntValue();
                int rankPrevious = rank - 1;
                int rankNext = rank + 1;

                Distinction modelPrevious = null;
                Distinction modelNext = null;

                if (model.TALE_ID == null && model.OEUV_ID != null)
                {

                    modelPrevious = _context.Distinction.FirstOrDefault(d => d.TALE_ID == null && d.OEUV_ID == model.OEUV_ID
                    && d.DIST_ANNE == model.DIST_ANNE && d.SOCI_CODE == SocieteCode && d.DIST_RANG == rankPrevious);

                    modelNext = _context.Distinction.FirstOrDefault(d => d.TALE_ID == null && d.OEUV_ID == model.OEUV_ID
                    && d.DIST_ANNE == model.DIST_ANNE && d.SOCI_CODE == SocieteCode && d.DIST_RANG == rankNext);
                }
                else if (model.TALE_ID != null)
                {
                    modelPrevious = _context.Distinction.FirstOrDefault(d => d.TALE_ID == model.TALE_ID
                    && d.DIST_ANNE == model.DIST_ANNE && d.SOCI_CODE == SocieteCode && d.DIST_RANG == rankPrevious);

                    modelNext = _context.Distinction.FirstOrDefault(d => d.TALE_ID == model.TALE_ID
                    && d.DIST_ANNE == model.DIST_ANNE && d.SOCI_CODE == SocieteCode && d.DIST_RANG == rankNext);
                }

                switch (direction)
                {
                    case EnumListRowUpDown.UP:

                        if (modelPrevious != null)
                        {
                            model.DIST_RANG = rankPrevious;
                            modelPrevious.DIST_RANG = rank;
                        }
                        break;

                    case EnumListRowUpDown.DOWN:

                        if (modelNext != null)
                        {
                            model.DIST_RANG = rankNext;
                            modelNext.DIST_RANG = rank;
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
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        Distinction item = _context.Distinction.FirstOrDefault(i => i.DIST_ID == id && i.SOCI_CODE == SocieteCode);
                        if (item == null)
                            return;

                        string sociCode = item.SOCI_CODE;
                        decimal? talentId = item.TALE_ID;
                        decimal? annee = item.DIST_ANNE;
                        decimal? oeuvreId = item.OEUV_ID;

                        _context.Distinction.Remove(item);

                        // Réordonner la liste
                        List<Distinction> listModel = null;
                        if (talentId == null && oeuvreId != null)
                        {
                            listModel = _context.Distinction.Where(d => d.SOCI_CODE == sociCode && d.DIST_ANNE == annee && d.OEUV_ID == oeuvreId && d.TALE_ID == null).ToList();
                        }
                        else if (talentId != null)
                        {
                            listModel = _context.Distinction.Where(d => d.SOCI_CODE == sociCode && d.DIST_ANNE == annee && d.TALE_ID == talentId).ToList();
                        }
                        int idx = 1;
                        listModel.ForEach(d =>
                        {
                            d.DIST_RANG = idx;
                            idx++;
                        });

                        _context.SaveChanges();
                        dbContextTransaction.Commit();

                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }


    }
}
