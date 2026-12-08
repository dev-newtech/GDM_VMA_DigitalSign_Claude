using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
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

namespace Ngdm.App.Business.Parametrage
{

    public class ServiceOperateur : ServiceBase
    {
        MappingContext<AutoMapperParametrageConfig> _mappingContext = null;
        public ServiceOperateur(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperParametrageConfig>(SocieteCode);
        }


        public List<VMOperateur> GetAll()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Operateur> listModel = _context.Operateur.Where(o => o.OPER_STATUT == CST_Operateurs.STI_OPERATEUR_STATUT_ACTIF).OrderBy(o => o.OPER_NOM).ToList();
                List<VMOperateur> listViewModel = _mappingContext.GetListViewModel<Operateur, VMOperateur>(listModel, autoFilterBySociete: false);
                return listViewModel;
            }
        }

        public VMOperateur GetOperateurById(decimal id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Operateur model = _context.Operateur.FirstOrDefault(o => o.OPER_ID == id);
                // SST 06/01/2018 : Important le passage autoFilterBySociete:false
                // Sinon  le STI ne peut pas administrer (rest password par exemple) des users 
                // de VMA par exemple s'il se connecte avec ARTMEDIA
                VMOperateur item = _mappingContext.GetViewModel<Operateur, VMOperateur>(model, autoFilterBySociete:false);
                return item;
            }
        }

        public VMOperateur SaveOperateur(VMOperateur item)
        {
            if (item == null)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                Operateur model = null;
                if (item.OPER_ID == 0)
                {
                    // Si on est en cas de création, s'assurer que IsuSerWeb  = true
                    item.IsUserWeb = true;
                    model = GetModelForInsert<VMOperateur, Operateur>(_context, item);
                }
                else
                {
                    model = GetModelForUpdate<VMOperateur, Operateur>(_context, item, i => i.OPER_ID == item.OPER_ID);
                }
                _context.SaveChanges();
                // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                item = _mappingContext.GetViewModel<Operateur, VMOperateur>(model);

                return item;
            }
        }

        public VMOperateur DeleteOperateur(VMOperateur item)
        {
            item.OPER_STATUT = CST_Operateurs.STI_OPERATEUR_STATUT_SUPPRIME;
            item = SaveOperateur(item);
            return item;
        }


        public string GetMailingOperateurGroup(string nomGroup)
        {
            string mailingList = "";
            string szSQL = "SELECT OPER_MAIL from detail_Group_Mailing dgm ";
            szSQL += "inner join groupe_mailing  gm on dgm.GROUP_ID = gm.GROUP_ID ";
            szSQL += "inner join operateur o on dgm.OPER_CODE = o.OPER_CODE ";
            szSQL += $"where GROUP_NOM = '{nomGroup}'";
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMOperateur> lstOperateur = _context.Database.SqlQuery<VMOperateur>(szSQL).ToList();
                if (lstOperateur.Any())
                {
                    string[] emailArray = (from op in lstOperateur
                                           where string.IsNullOrEmpty(op.OPER_MAIL) == false
                                           select op.OPER_MAIL.Trim())?.ToArray();
                    if (emailArray?.Length > 0)
                    {
                        mailingList = string.Join(";", emailArray);
                    }
                }
            }
            return mailingList;
        }
    }
}