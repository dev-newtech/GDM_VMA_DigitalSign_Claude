using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Parametrage
{
    public class ServiceCompteUtilisable : ServiceBase
    {
        MappingContext<AutoMapperParametrageConfig> _mappingContext = null;

        public ServiceCompteUtilisable(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperParametrageConfig>(SocieteCode);
        }

        public List<VMCompte_utilisable> RecupCompteUtil(string TypeCompte = null)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMCompte_utilisable> listItem = new List<VMCompte_utilisable>();
                StringBuilder strSQL = new StringBuilder("");
                strSQL.AppendLine(" SELECT COUT_ID,COUT_GENE, COUT_LIBE, TYCO_CODE,COUT_SIGL_MOTC, COUT_SUPP, ");
                strSQL.AppendLine(" COUT_OPER_CODE,SOCI_CODE,COUT_DATE_CREA, COUT_DATE_MODI, COUT_BANC_RIB,COUT_BANC_VILL, ");
                strSQL.AppendLine(" COUT_BANC_CP, COUT_BANC_ADR1, COUT_BANC_ADR2, COUT_BANC_NOM,COUT_SUPP_EFFE ");
                strSQL.AppendLine(" FROM Compte_Utilisable ");
                strSQL.AppendLine($" WHERE SOCI_CODE='{SocieteCode}'");

                if (!String.IsNullOrEmpty(TypeCompte))
                {
                    strSQL.AppendLine($" AND TYCO_CODE={TypeCompte.ToSqlValue()}");
                }
                strSQL.AppendLine($" ORDER BY COUT_LIBE ASC ");
                listItem = _context.Database.SqlQuery<VMCompte_utilisable>(strSQL.ToString()).ToList();
                return listItem;
            }
        }

        public VMCompte_utilisable SaveCompteUtilisable(VMCompte_utilisable viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Set Char(1) Boolean Fields
                        viewModel.COUT_SUPP = viewModel.COUT_SUPP_BOOL.ToStrBool();
                        viewModel.COUT_BANC_RIB = $"{viewModel.BANQUE.CompleteSaisie(5)} {viewModel.GUICHET.CompleteSaisie(5)} {viewModel.COMPTE.CompleteSaisie(11)} {viewModel.CLE}";

                        Compte_utilisable model = null;
                        if (viewModel.COUT_ID == 0)
                        {
                            model = GetModelForInsert<VMCompte_utilisable, Compte_utilisable>(_context, viewModel);
                            model.COUT_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            model = GetModelForUpdate<VMCompte_utilisable, Compte_utilisable>(_context, viewModel, item => item.COUT_ID == viewModel.COUT_ID);
                        }
                        model.COUT_DATE_MODI = DateTime.Now;
                        model.COUT_OPER_CODE = CurrentUser.UserLogin;

                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();

                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de AGEN_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Compte_utilisable, VMCompte_utilisable>(model, viewModel);

                        //Commit de la transaction
                        dbContextTransaction.Commit();
                        return viewModel;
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

        public bool SupprimeCompteUtil(VMCompte_utilisable item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                try
                {
                    string strSQL = $"DELETE FROM Compte_utilisable ";
                    strSQL += $" WHERE COUT_ID ={item.COUT_ID} AND SOCI_CODE='{SocieteCode}'";
                    _context.Database.ExecuteSqlCommand(strSQL);
                    return true;
                }
                catch (System.Exception ex)
                {
                    string str = ex.Message;
                    return false;
                    throw;
                }
            }
        }
    }
}
