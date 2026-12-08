using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Affaires
{
    public class ServiceClauseMat : ServiceBase
    {
        MappingContext<AutoMapperAffaireConfig> _mappingContext = null;
        
           

        public ServiceClauseMat(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperAffaireConfig>(SocieteCode);
        

        }
        public List<VMClause_Materiel> List(decimal? affaireId)
        {
            List<VMClause_Materiel> listViewModel = null;
            using (EFDbContext _context = new EFDbContext())
            {
                List<Clause_Materiel> listModel = _context.Clause_Materiel.Where(c => c.AFFA_ID == affaireId && c.SOCI_CODE == SocieteCode).ToList();
                if (listModel != null)
                {
                    listViewModel = _mappingContext.GetListViewModel<Clause_Materiel, VMClause_Materiel>(listModel);
                }
            }
            return listViewModel;
        }
        public VMClause_Materiel Save(VMClause_Materiel item)
        {
            if (item == null)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
               Clause_Materiel model = null;
                if (item.CLMA_ID == 0)
                {
                    // Si on est en cas de création
                    model = GetModelForInsert<VMClause_Materiel, Clause_Materiel>(_context, item);
                    model.CLMA_DATE_CREA = DateTime.Now;
                    model.CLMA_DATE_MODI = DateTime.Now;
                    model.CLMA_OPER_CODE = CurrentUser.UserLogin;
               

                }
                else
                {
                    model = GetModelForUpdate<VMClause_Materiel, Clause_Materiel>(_context, item, i => i.CLMA_ID == item.CLMA_ID);
                    model.CLMA_DATE_MODI = DateTime.Now;
                    model.CLMA_OPER_CODE = CurrentUser.UserLogin;
                }
                // Ecriture dans la base de données Sql server
                _context.SaveChanges();
                // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                item = _mappingContext.GetViewModel<Clause_Materiel, VMClause_Materiel>(model);

                return item;
            }
        }
        public void Delete(decimal idClauses)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Clause_Materiel item = _context.Clause_Materiel.FirstOrDefault(i => i.CLMA_ID == idClauses && i.SOCI_CODE == SocieteCode);
                if (item == null)
                    return;
                _context.Clause_Materiel.Remove(item);
                _context.SaveChanges();

            }
        }
        public VMClause_Materiel Getclauses_Materiel(decimal id)
        {
            if (id == 0)
                return new VMClause_Materiel();

            using (EFDbContext _context = new EFDbContext())
            {
                VMClause_Materiel viewModel = new VMClause_Materiel();
                  Clause_Materiel model = _context.Clause_Materiel.FirstOrDefault(A => A.CLMA_ID == id);
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Clause_Materiel, VMClause_Materiel>(model);
                }
                return viewModel;
            }
        }



    }
}
