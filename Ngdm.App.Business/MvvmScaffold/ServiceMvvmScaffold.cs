using Microsoft.VisualBasic.CompilerServices;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Services;
using Ngdm.App.Entities;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Extend;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.MvvmScaffold
{
    public class ServiceMvvmScaffold : ServiceBase
    {

        MappingContext<AutoMapperParametrageConfig> _mappingContext = null;
        ServiceCommun _serviceCommun = null;
        public ServiceMvvmScaffold(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperParametrageConfig>(SocieteCode);
            _serviceCommun = new ServiceCommun(currentUser);
        }
        public List<TModel> MvvmScaffold_List<TModel>()
         where TModel : EntityBase
        {
            List<TModel> lst = null;
            using (EFDbContext _context = new EFDbContext())
            {
                lst = _context.Set<TModel>().ToList();
            }
            return lst;
        }
        public async Task<List<object>> GetListItem(string entitieName = null)
        {
            List<object> listItem = null;

            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder("");
                Type t = System.Reflection.Assembly.Load("Ngdm.App.Entities").GetType($"Ngdm.App.Entities.{entitieName}");
                //string strSQL = $"SELECT  *  from {entitieName}";
                //switch (entitieName)
                //{
                //    case "Remuneration_Metiera":
                //        strSQL.AppendLine(" SELECT REMU_METI_ID,REMUNERATION_METIER.METI_CODE , METIER.METI_LIBE,REMUNERATION_METIER.TYPE_REMU_CODE,TYPE_REMUNERATION.TYPE_REMU_LIBE ,");
                //        strSQL.AppendLine(" REMU_METI_OPER_CODE,REMU_METI_DATE_CREA,REMU_METI_SUPP,REMU_METI_SUPP_EFFE ");
                //        strSQL.AppendLine(" FROM REMUNERATION_METIER ");
                //        strSQL.AppendLine(" LEFT JOIN TYPE_REMUNERATION ON TYPE_REMUNERATION.TYPE_REMU_CODE = REMUNERATION_METIER.TYPE_REMU_CODE ");
                //        strSQL.AppendLine(" LEFT JOIN METIER ON METIER.METI_CODE = REMUNERATION_METIER.METI_CODE ");
                //        strSQL.AppendLine(" ORDER BY REMUNERATION_METIER.METI_CODE ");
                //        break;
                //    default:
                //        strSQL.AppendLine($"SELECT  *  from {entitieName}");
                //        break;
                //}
                strSQL.AppendLine($"SELECT  *  from {entitieName}");
                listItem = await _context.Database.SqlQuery(t, strSQL.ToString()).ToListAsync();
            }
            return listItem;
        }
        public List<VMMvvmItem> MvvmScaffold_List(string entitieName = null)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMMvvmItem> listItem = new List<VMMvvmItem>();
                StringBuilder strSQL = new StringBuilder("");
                switch (entitieName)
                {
                    case "Situation_Familiale":
                        strSQL.AppendLine("select STFM_ID as ID,STFM_LIBE as Libelle,STFM_SUPP as Supp,STFM_SUPP_EFFE as DATE_SUPP, ");
                        strSQL.AppendLine("STFM_OPER_CODE as OPER_CODE, STFM_DATE_CREA as DATE_CREA, STFM_DATE_MODI as DATE_MODIF ");
                        strSQL.AppendLine("from Situation_Familiale");
                        break;
                    case "Remuneration_Metier":
                        strSQL.AppendLine(" SELECT REMU_METI_ID as ID,REMUNERATION_METIER.METI_CODE as Code , METIER.METI_LIBE as Libelle,REMUNERATION_METIER.TYPE_REMU_CODE,TYPE_REMUNERATION.TYPE_REMU_LIBE ,");
                        strSQL.AppendLine(" REMU_METI_OPER_CODE as OPER_CODE,REMU_METI_DATE_CREA as DATE_CREA,REMU_METI_SUPP ,REMU_METI_SUPP_EFFE as DATE_SUPP");
                        strSQL.AppendLine(" FROM REMUNERATION_METIER ");
                        strSQL.AppendLine(" LEFT JOIN TYPE_REMUNERATION ON TYPE_REMUNERATION.TYPE_REMU_CODE = REMUNERATION_METIER.TYPE_REMU_CODE ");
                        strSQL.AppendLine(" LEFT JOIN METIER ON METIER.METI_CODE = REMUNERATION_METIER.METI_CODE ");
                        strSQL.AppendLine(" ORDER BY REMUNERATION_METIER.METI_CODE ");
                        break;

                }
                listItem = _context.Database.SqlQuery<VMMvvmItem>(strSQL.ToString()).ToList();



                return listItem;
            }
        }



        public object Save(string entityName, object item, string idField, int idValue)
        {
            object model = null;
            using (EFDbContext _context = new EFDbContext())
            {
                Type type = _serviceCommun.GetEntityType(entityName);
                if (idValue == 0)
                {
                    model = _context.Set(type).Create();
                    _context.Set(type).Add(model);

                    //var convertedObject = Convert.ChangeType(item, type);

                    //Copy prop frim object "item" to model
                    model = CopyPropFromObjectToModel(item, model);
                }
                else
                {
                    string sqlItem = $"SELECT  * FROM {entityName} WHERE {idField} = {idValue}";
                    DbSqlQuery dbQuery = _context.Set(type).SqlQuery(sqlItem);
                    //IEnumerable<T> mySequence;
                    var sequenceEnum = dbQuery.GetEnumerator();
                    while (sequenceEnum.MoveNext())
                    {
                        model = sequenceEnum.Current;
                        if (model != null)
                            break;
                    }
                    _context.Set(type).Attach(model); // Save intelligent, uniquement les propriétés qui ont changé

                }
                // FAIRE EN JS --> model.COUT_DATE_MODI = DateTime.Now;
                // FAIRE EN JS --> model.COUT_OPER_CODE = CurrentUser.UserLogin;

                //// Sauvegarde finale dans la base de donnéers
                _context.SaveChanges();

                return model;
            }

        }

        public object CopyPropFromObjectToModel(object sourceObject, object targetObject)
        {
            var sourceProps = sourceObject.GetType().GetProperties().ToList();
            var destinationProps = targetObject.GetType().GetProperties().ToList();
            sourceProps.ForEach(p =>
            {
                var vmPropValue = p.GetValue(sourceObject);
                if (IsSampleProp(vmPropValue) && destinationProps.Exists(s => s.Name == p.Name))
                {
                    {
                        var prop = destinationProps?.FirstOrDefault(s => s.Name == p.Name);
                        prop?.SetValue(destinationProps, vmPropValue);
                    }
                }
            });
            // Set SocieteCode systématiquement
            //ObjectTools.SetModelSocieteCode<TModel>(model, SocieteCode);
            return targetObject;
        }

        private bool IsSampleProp(object item)
        {
            return !IsList(item) & !IsViewModel(item);
        }
    }
}
