using Microsoft.VisualBasic;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Messages;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Parametrage
{

    public class ServiceSociete : ServiceBase
    {
        MappingContext<AutoMapperParametrageConfig> _mappingContext = null;
        public ServiceSociete(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperParametrageConfig>(SocieteCode);
        }

        /// <summary>
        /// Retourne un code société par défaut dont le user peut modifier.
        /// </summary>
        public string DefaultNewSociCode
        {
            get
            {
                using (EFDbContext _context = new EFDbContext())
                {
                    string lastCode = _context.Societe.Max(i => i.SOCI_CODE);
                    int code = -1;
                    if (int.TryParse(lastCode, out code) == false)
                        return "";

                    return (code + 1).ToString().PadLeft(3, '0');
                }
            }
        }

        /// <summary>
        /// Renvoi la première société. 
        /// </summary>
        public VMSociete FirstSociete => GetAll()?.OrderBy(s => s.SOCI_CODE)?.FirstOrDefault();

        /// <summary>
        /// Renvoi toute la liste des sociétés.
        /// </summary>
        /// <returns>Liste des VMSociete</returns>
        public List<VMSociete> GetAll()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Societe> _societes = _context.Societe.ToList();
                List<VMSociete> _items = _mappingContext.GetListViewModel<Societe, VMSociete>(_societes);
                return _items;
            }
        }

        public VMSociete GetSociete(string code)
        {
            var lst = GetAll();
            if (lst == null || lst.Any() == false)
                return null;

            VMSociete item = lst?.FirstOrDefault(s => s.SOCI_CODE == code);
            return item;
        }
        public List<VMSociete> GetListSocieteAccess()
        {
            List<VMSociete> listSociete = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string strSql = "";
                #region
                /*
                szSQL = "SELECT Societe.* " & _
                "FROM   ACCESS_SOCIETE INNER JOIN Societe ON ACCESS_SOCIETE.ID_SOCI_DST = Societe.SOCI_CODE " & _
                "WHERE  (ACCESS_SOCIETE.ID_SOCI_SRC = '" & Trim(SocieteAppelante) & "') " & _
                "ORDER BY SOCI_LIBE"
                */
                #endregion
                strSql = " SELECT Societe.SOCI_CODE, Societe.SOCI_LIBE ";
                strSql += " FROM ACCESS_SOCIETE ";
                strSql += " INNER JOIN Societe ON ACCESS_SOCIETE.ID_SOCI_DST = Societe.SOCI_CODE ";
                strSql += $" WHERE ACCESS_SOCIETE.ID_SOCI_SRC = '{SocieteCode}'";
                strSql += " ORDER BY SOCI_LIBE ASC ";
                listSociete = _context.Database.SqlQuery<VMSociete>(strSql)?.ToList();
                return listSociete;
            }
        }
        public void SaveSociete(VMSociete item)
        {

            if (item == null)
                return;

            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {

                    bool codeSocieteExist = _context.Societe.Any(s => s.SOCI_CODE == item.SOCI_CODE);
                    if (codeSocieteExist && item.SOCI_ID == 0)
                        throw new System.Exception(NeoMessages.GetString("Societe_Societe_Save_CODE_EXISTS"));
                    try
                    {
                        if (item.SOCI_ID == 0)
                        {
                            Societe model = GetModelForInsert<VMSociete, Societe>(_context, item);
                            model.SOCI_DATE_CREA = DateTime.Now;
                            model.SOCI_DATE_MODI = DateTime.Now;
                            model.SOCI_OPER_CODE = CurrentUser.UserLogin;
                        }
                        else
                        {
                            Societe model = GetModelForUpdate<VMSociete, Societe>(_context, item, i => i.SOCI_CODE == item.SOCI_CODE);
                            model.SOCI_DATE_MODI = DateTime.Now;
                            model.SOCI_OPER_CODE = CurrentUser.UserLogin;
                        }
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
                    }
                    catch (System.Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }

                }
            }
        }



        [StiMethodAttribute(STIClass = "STIsociete", Vb6Function = "UpdateDateArrete")]
        public bool UpdateDateArrete(System.DateTime DateArre)
        {
            try
            {
                using (EFDbContext _context = new EFDbContext())
                {
                    string szSQL = "UPDATE SOCIETE SET SOCI_DATE_ARRE='" + DateArre.ToSqlDate() + "' WHERE SOCI_CODE ='" + SocieteCode + "'";
                    _context.Database.ExecuteSqlCommand(szSQL);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<VMSociete> ListSocieteAccessible()
        {
            string szSQL = " SELECT Societe.* "
                          + " FROM   ACCESS_SOCIETE INNER JOIN Societe ON ACCESS_SOCIETE.ID_SOCI_DST = Societe.SOCI_CODE "
                          + $" WHERE  (ACCESS_SOCIETE.ID_SOCI_SRC = '{SocieteCode}') "
                          + " ORDER BY SOCI_LIBE";
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMSociete> listSociete = _context.Database.SqlQuery<VMSociete>(szSQL)?.ToList();
                return listSociete;
            }
        }
    }
}
