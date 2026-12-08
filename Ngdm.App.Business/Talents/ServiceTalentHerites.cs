using LinqKit;
using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Talents
{

    public class ServiceTalentHerite : ServiceBase
    {
        MappingContext<AutoMapperTalentConfig> _mappingContext = null;
        public ServiceTalentHerite(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperTalentConfig>(SocieteCode);
        }

        public List<VMHerite> Liste(EnumListMode listMode, decimal idItem)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMHerite> listViewModel = new List<VMHerite>();

                var clauseInit = PredicateBuilder.New<Herite>(true);

                Expression<Func<Herite, bool>> clauseWhere = clauseInit.And(d => d.SOCI_CODE == SocieteCode);

                switch (listMode)
                {
                    case EnumListMode.ListTalentAyDroit:
                        clauseWhere = clauseWhere.And(d => d.TALE_ID == idItem);
                        break;

                }
                List<Herite> listModel = _context.Herite.AsExpandable().Where(clauseWhere).OrderBy(c => c.Ayant_droit.AYAN_BANC_NOM).ToList();
                if (listModel != null)
                {
                    listViewModel = _mappingContext.GetListViewModel<Herite, VMHerite>(listModel);
                }
                return listViewModel;
            }
        }


        public VMHerite Save(VMHerite item)
        {
            if (item == null)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                Herite model = null;
                if (item.HERI_ID == 0)
                {
                    // Si on est en cas de création
                    model = GetModelForInsert<VMHerite, Herite>(_context, item);
                    model.HERI_DATE_CREA = DateTime.Now;
                    model.HERI_DATE_MODI = DateTime.Now;
                    model.HERI_OPER_CODE = CurrentUser.UserLogin;
                }
                else
                {
                    model = GetModelForUpdate<VMHerite, Herite>(_context, item, i => i.AYAN_ID == item.AYAN_ID);
                    model.HERI_DATE_MODI = DateTime.Now;
                    model.HERI_OPER_CODE = CurrentUser.UserLogin;
                }
                // Ecriture dans la base de données Sql server
                _context.SaveChanges();
                // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                item = _mappingContext.GetViewModel<Herite, VMHerite>(model);

                return item;
            }
        }
        public void Delete(decimal id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Herite item = _context.Herite.FirstOrDefault(i => i.HERI_ID == id && i.SOCI_CODE == SocieteCode);
                if (item == null)
                    return;
                _context.Herite.Remove(item);
                // Ecriture dans la base de données Sql server
                _context.SaveChanges();
            }
        }
    }
}
