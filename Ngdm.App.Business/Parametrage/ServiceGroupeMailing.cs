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
    public class ServiceGroupeMailing : ServiceBase
    {
        MappingContext<AutoMapperParametrageConfig> _mappingContext = null;

        public ServiceGroupeMailing(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperParametrageConfig>(SocieteCode);
        }

        public List<VMOperateur> RecupListeOperateur()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMOperateur> listItem = new List<VMOperateur>();
                StringBuilder strSQL = new StringBuilder("");
                strSQL.AppendLine(" SELECT OPER_CODE, OPER_NOM,OPER_PREN,OPER_TYPE, ");
                strSQL.AppendLine(" OPER_DROI_STE,OPER_DROI_CLAS,SOCI_CODE,OPER_MDP,SOCI_CODE,OPER_USER,OPER_NUME_PCB,OPER_MDP_PCB,OPER_GROU,OPER_USER_CIND,OPER_MDP_CIND,OPER_ID, OPER_MAIL, OPER_STATUT ");
                strSQL.AppendLine(" FROM OPERATEUR ");
                strSQL.AppendLine(" WHERE OPER_STATUT = 'A' ");
                strSQL.AppendLine(" ORDER BY OPER_NOM ASC");
                listItem = _context.Database.SqlQuery<VMOperateur>(strSQL.ToString()).ToList();
                return listItem;
            }
        }
        public List<VMGroupe_Mailing> ServGroupMail()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMGroupe_Mailing> listItem = new List<VMGroupe_Mailing>();
                string strSQL = "SELECT GROUP_ID,GROUP_NOM FROM GROUPE_MAILING  ";
                listItem = _context.Database.SqlQuery<VMGroupe_Mailing>(strSQL).ToList();
                return listItem;
            }
        }

        public List<VMDETAIL_GROUP_MAILING> GetOperateurByGroupMailing(int idGroupe)
        {
            List<VMDETAIL_GROUP_MAILING> listItem = new List<VMDETAIL_GROUP_MAILING>();
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "SELECT GROUP_NOM, OPER_NOM, OPER_PREN, OPER_MAIL,dgm.OPER_CODE,dgm.GROUP_ID from detail_Group_Mailing dgm ";
                strSQL += " inner join groupe_mailing  gm on dgm.GROUP_ID = gm.GROUP_ID ";
                strSQL += " inner join operateur o on dgm.OPER_CODE = o.OPER_CODE ";
                strSQL += $" where dgm.GROUP_ID = {idGroupe} ";
                listItem = _context.Database.SqlQuery<VMDETAIL_GROUP_MAILING>(strSQL).ToList();
                return listItem;
            }
        }
        public bool AjoutGroupMailing(string nomGroup)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                if (!String.IsNullOrEmpty(nomGroup))
                {
                    string strSQL = $"insert into Groupe_Mailing values({nomGroup.ToSqlValue()}, '') ";
                    _context.Database.ExecuteSqlCommand(strSQL);
                    return true;
                }
                else
                    return false;
            }
        }

        public bool AjoutOperateurInGroupMailing(VMDETAIL_GROUP_MAILING item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                try
                {
                    string strSQL = $"insert into DETAIL_GROUP_MAILING values({item.GROUP_ID},{item.OPER_CODE.ToSqlValue()}) ";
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

        public bool SpprimOperateurInGroupMailing(VMDETAIL_GROUP_MAILING item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                try
                {
                    string strSQL = $"delete DETAIL_GROUP_MAILING where GROUP_ID ={item.GROUP_ID} AND OPER_CODE={item.OPER_CODE.ToSqlValue()} ";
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
