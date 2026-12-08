using Ngdm.App.Business.Base;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels.Core;
using System.Collections.Generic;
using System.Linq;
using Ngdm.App.ViewModels;
using Ngdm.App.Entities;
using System;
using System.Text;
using Ngdm.App.Extensions;

namespace Ngdm.App.Business.Comptabilite
{
    public class ServiceRecapRevenu : ServiceBase
    {
        MappingContext<AutoMapperComptaConfig> _mappingContext = null;

        public ServiceRecapRevenu(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperComptaConfig>(SocieteCode);
        }

        #region modele

        public List<VMModele_recap_revenu> ListeModeleRevenu(string typeRemuCode)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Modele_recap_revenu> listModel = _context.Modele_recap_revenu.Where(m => m.TYPE_REMU_CODE == typeRemuCode).OrderBy(m => m.MORE_NOM_MODE).ToList();
                List<VMModele_recap_revenu> listViewModelModel = _mappingContext.GetListViewModel<Modele_recap_revenu, VMModele_recap_revenu>(listModel);
                return listViewModelModel;
            }
        }


        public bool SupprimeTotalite(decimal itemId)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        SupprimeDetailModele(_context, itemId);
                        //SupprimeModele
                        string ChaineSQL2 = " DELETE FROM Modele_recap_revenu ";
                        ChaineSQL2 += $" WHERE MORE_ID= {itemId}";
                        _context.Database.ExecuteSqlCommand(ChaineSQL2);
                        dbContextTransaction.Commit();
                        return true;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        return false;
                        throw;
                    }

                }

            }
        }

        //SupprimeDetailModele
        private void SupprimeDetailModele(EFDbContext _context, decimal idModele)
        {
            string ChaineSQL = " DELETE FROM DETAIL_MODELE ";
            ChaineSQL += $" WHERE MORE_ID= {idModele}";
            _context.Database.ExecuteSqlCommand(ChaineSQL);
        }

        public VMModele_recap_revenu SaveModeleRecapRevenu(VMModele_recap_revenu item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        Modele_recap_revenu model = null;
                        if (item.MORE_ID == 0)
                        {
                            model = GetModelForInsert<VMModele_recap_revenu, Modele_recap_revenu>(_context, item);
                            model.MORE_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            model = GetModelForUpdate<VMModele_recap_revenu, Modele_recap_revenu>(_context, item, i => i.MORE_ID == item.MORE_ID);
                        }
                        model.MORE_DATE_MODI = DateTime.Now;
                        model.MORE_OPER_CODE = CurrentUser.UserLogin;
                        _context.SaveChanges();
                        _mappingContext.SetViewModel<Modele_recap_revenu, VMModele_recap_revenu>(model, item);

                        //Commit de la transaction
                        dbContextTransaction.Commit();
                        return item;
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

        #endregion

        #region detailModele

        public List<VMDetail_modele> ListeModeleDetailRevenu(decimal moreId, decimal demoRang)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                //List<Detail_modele> listModel = _context.Detail_modele.Where(m => m.MORE_ID == moreId
                //&& m.DEMO_RANG_DETA == demoRang).OrderBy(m => m.RUBR_CODE).ToList();
                //List<VMDetail_modele> listViewModelModel = _mappingContext.GetListViewModel<Detail_modele, VMDetail_modele>(listModel);
                //return listViewModelModel;
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMDetail_modele> lstViewModel = new List<VMDetail_modele>();
                strSQLSelect.AppendLine(" SELECT DEMO_ID,Detail_modele.MORE_ID,Detail_modele.CLAS_CODE,Detail_modele.RUBR_CODE,DEMO_RANG_DETA,DEMO_SENS,CLAS_LIBE,RUBR_LIBE ");
                strSQLFrom.AppendLine(" FROM Detail_modele ");
                strSQLFrom.AppendLine(" INNER JOIN Modele_recap_revenu ");
                strSQLFrom.AppendLine(" ON Detail_modele.MORE_ID = Modele_recap_revenu.MORE_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN RUBRIQUE ON  Detail_modele.RUBR_CODE = RUBRIQUE.RUBR_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN CLASSE ON  Detail_modele.CLAS_CODE = CLASSE.CLAS_CODE ");

                strSQLWhere.AppendLine($" and Detail_modele.MORE_ID = {moreId} ");
                strSQLWhere.AppendLine($" and Detail_modele.DEMO_RANG_DETA = '{demoRang}' ");

                strSQLSort.AppendLine(" order by RUBR_CODE ");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMDetail_modele>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public List<VMRubrique> GetListRubriqueParClasseParTypeRemu(string classCode, string typeRemu)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMRubrique> lstViewModel = new List<VMRubrique>();
                strSQLSelect.AppendLine(" SELECT TYPE_REMU_CODE,RUBRIQUE.CLAS_CODE, RUBR_CODE, RUBR_LIBE,RUBR_SENS, RUBR_PRIS_CPTE,  ");
                strSQLSelect.AppendLine(" RUBR_OPER_CODE, RUBR_DATE_CREA, RUBR_DATE_MODI,CLAS_SENS  ");

                strSQLFrom.AppendLine(" FROM Rubrique ");
                strSQLFrom.AppendLine(" LEFT JOIN CLASSE ON RUBRIQUE.CLAS_CODE =  CLASSE.CLAS_CODE ");
                if (!string.IsNullOrEmpty(typeRemu))
                {
                    if (!string.IsNullOrEmpty(classCode))
                    {
                        strSQLWhere.AppendLine($" AND TYPE_REMU_CODE = '{typeRemu}' AND RUBRIQUE.CLAS_CODE= '{classCode}' ");
                    }
                    else
                        strSQLWhere.AppendLine($" AND TYPE_REMU_CODE = '{typeRemu}' ");
                }
                else
                {
                    if (!string.IsNullOrEmpty(classCode))
                    {
                        strSQLWhere.AppendLine($" AND RUBRIQUE.CLAS_CODE= '{classCode}' ");
                    }
                }
                strSQLSort.AppendLine(" ORDER BY RUBR_CODE");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMRubrique>(sqlDb).ToList();
                return lstViewModel;
            }
        }


        public bool SupprimeModelDetail(decimal itemId)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                try
                {
                    string ChaineSQL1 = " DELETE FROM Detail_modele ";
                    ChaineSQL1 += $" WHERE DEMO_ID= {itemId}";
                    _context.Database.ExecuteSqlCommand(ChaineSQL1);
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



        public VMDetail_modele SaveModeleDetail(VMDetail_modele item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        Detail_modele model = null;
                        if (item.DEMO_ID == 0)
                        {
                            model = GetModelForInsert<VMDetail_modele, Detail_modele>(_context, item);
                        }
                        else
                        {
                            model = GetModelForUpdate<VMDetail_modele, Detail_modele>(_context, item, i => i.DEMO_ID == item.DEMO_ID);
                        }
                        _context.SaveChanges();
                        _mappingContext.SetViewModel<Detail_modele, VMDetail_modele>(model, item);

                        //Commit de la transaction
                        dbContextTransaction.Commit();
                        return item;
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

        public List<KeyValuePair<string, string>> RecupDetailModele(decimal id, string classCode = "")
        {
            List<KeyValuePair<string, string>> DicTemp = new List<KeyValuePair<string, string>>();
            List<VMDetail_modele> listVMDetail_modele = new List<VMDetail_modele>();
            using (EFDbContext _context = new EFDbContext())
            {
                DicTemp.Clear();
                if (string.IsNullOrEmpty(classCode))
                {
                    listVMDetail_modele = _context.Database.SqlQuery<VMDetail_modele>(
                                    $"SELECT * FROM DETAIL_MODELE WHERE MORE_ID = {id} ORDER BY DEMO_RANG_DETA "
                                    ).ToList();
                }
                else
                {
                    listVMDetail_modele = _context.Database.SqlQuery<VMDetail_modele>(
                $"SELECT * FROM DETAIL_MODELE WHERE MORE_ID = {id} AND CLAS_CODE = '{classCode}' AND DEMO_RANG_DETA = 1  ORDER BY DEMO_RANG_DETA "
                ).ToList();
                }
                string RUBR_CODE, szRang = listVMDetail_modele?.FirstOrDefault().DEMO_RANG_DETA.GetStringValue();
                int i = 1;
                for (int index = 0; index < listVMDetail_modele.Count() + 1; index++)
                {

                    RUBR_CODE = string.IsNullOrEmpty(listVMDetail_modele[index].RUBR_CODE) ? "*" : listVMDetail_modele[index].RUBR_CODE;
                    DicTemp.Add(
                        new KeyValuePair<string, string>($"{szRang}|{i}",
                        $"{listVMDetail_modele[index].CLAS_CODE}|{RUBR_CODE}|{listVMDetail_modele[index].DEMO_SENS}")
                        );
                    if(index + 1 == listVMDetail_modele.Count()) { return DicTemp; }
                    if (listVMDetail_modele[index + 1].DEMO_RANG_DETA == szRang.GetDecimalValue())
                    {
                        i++;
                    }
                    else
                    {
                        i = 1;
                        szRang = listVMDetail_modele[index + 1].DEMO_RANG_DETA.GetStringValue();
                    }
                }
                return DicTemp;
            }
        }

        public string RecupSigneRubr(string CodeRubr = null)
        {
            string RecupSigneRubr = "";
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = "SELECT  RUBR_SENS FROM RUBRIQUE ";
                if (!string.IsNullOrEmpty(CodeRubr))
                    szSQL += $" WHERE RUBR_CODE = '{CodeRubr}'";

                List<VMRubrique> lstViewModel = _context.Database.SqlQuery<VMRubrique>(szSQL).ToList();

                if (lstViewModel.Any())
                    RecupSigneRubr = lstViewModel.FirstOrDefault().RUBR_SENS;
                return RecupSigneRubr;
            }
        }

        public List<KeyValuePair<string, string>> RecupTitreColonne(decimal idModele)
        {
            List<KeyValuePair<string, string>> DicTitre = new List<KeyValuePair<string, string>>();
            VMModele_recap_revenu vmModeleRecapRev = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = $"SELECT * FROM MODELE_RECAP_REVENU WHERE MORE_ID = {idModele} ";
                List<VMModele_recap_revenu> lstViewModel = _context.Database.SqlQuery<VMModele_recap_revenu>(szSQL).ToList();
                if (lstViewModel.Any())
                {
                    vmModeleRecapRev = lstViewModel.FirstOrDefault();
                    for (int i = 1; i < 11; i++)
                    {
                        for (int j = 1; j < 4; j++)
                        {//contruction dynamique des propreité MORE_TITR_1_1 , MORE_TITR_1_2......
                         //vmModeleRecapRev.GetType().GetProperty($"MORE_TITR_{i}_{j}").GetValue(vmModeleRecapRev, null).ToString()
                            DicTitre.Add(new KeyValuePair<string, string>(
                                           $"{i}|{j}",
                                            vmModeleRecapRev.GetType().GetProperty($"MORE_TITR_{i}_{j}").GetValue(vmModeleRecapRev, null).ToString())
                                            );
                        }
                    }
                }
                return DicTitre;
            }
        }
    }
    #endregion
}
