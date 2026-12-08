using System.Data.Entity;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Reflection;
using Ngdm.App.Entities;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System.Collections;
using Ngdm.App.Extensions;
using System.Data.SqlClient;
using System.Configuration;
using Ngdm.App.Business.Parametrage;
using System.IO;
using Ngdm.App.Enums.Constants;
using log4net;

namespace Ngdm.App.Business.Base
{
    public partial class ServiceBase
    {
        protected readonly VMUserProfile CurrentUser = null;
        protected readonly string SocieteCode = null;
        protected readonly ILog LoggerTech = null;

        private SqlConnection _gdmSqlConnection = null;
        public ServiceBase()
        {
            LoggerTech = LogManager.GetLogger("AppGdmLogAppender");
        }
        public ServiceBase(VMUserProfile currentUser) : this()
        {
            CurrentUser = currentUser;
            SocieteCode = currentUser?.UserSocieteLoginCode;
        }
        public ServiceBase(string societeCode) : this()
        {
            SocieteCode = societeCode;
        }


        private VMSociete _currentSociete = null;
        protected VMSociete CurrentSociete
        {

            get
            {
                if (_currentSociete == null)
                {
                    ServiceSociete _serviceSociete = new ServiceSociete(CurrentUser);
                    _currentSociete = _serviceSociete.GetSociete(CurrentUser.UserSocieteLoginCode);
                }
                return _currentSociete;
            }
        }
        protected SqlConnection gdmSqlConnection
        {
            get
            {
                if (_gdmSqlConnection == null)
                {
                    string connectionString = ConfigurationManager.ConnectionStrings["NGDMART"].ConnectionString;
                    _gdmSqlConnection = new SqlConnection(connectionString);
                    _gdmSqlConnection.Open();
                }
                else if (_gdmSqlConnection.State != System.Data.ConnectionState.Open)
                {
                    _gdmSqlConnection.Open();
                }
                return _gdmSqlConnection;
            }
        }


        protected TModel GetModelForUpdate<TViewModel, TModel>(EFDbContext ctx, TViewModel viewModel, Func<TModel, bool> exp,
       bool onlyAttach = true)
      where TModel : EntityBase
      where TViewModel : ViewModelBase
        {
            /*
                http://stackoverflow.com/questions/30987806/dbset-attachentity-vs-dbcontext-entryentity-state-entitystate-modified
                When you do context.Entry(entity).State = EntityState.Modified;, you are not only attaching the entity to the DbContext,
                you are also marking the whole entity as dirty. This means that when you do context.SaveChanges(), 
                EF will generate an update statement that will update all the fields of the entity.
                This is not always desired.
                On the other hand, DbSet.Attach(entity) attaches the entity to the context without marking it dirty. 
                It is equivalent to doing context.Entry(entity).State = EntityState.Unchanged;
                When attaching this way, unless you then proceed to update a property on the entity, the next time you call
                context.SaveChanges(), EF will not generate a database update for this entity.
                Even if you are planning on making an update to an entity, if the entity has a lot of properties (db columns)
                but you only want to update a few, you may find it advantageous to do a DbSet.Attach(entity), and then only 
                update the few properties that need updating. Doing it this way will generate a more efficient update statement from EF. 
                EF will only update the properties you modified (in contrast to context.Entry(entity).State = EntityState.Modified;
                which will cause all properties/columns to be updated)
             */


            TModel model = ctx.Set<TModel>().FirstOrDefault(exp);
            if (onlyAttach)
            {
                ctx.Set<TModel>().Attach(model); // Save intelligent, uniquement les propriétés qui ont changé
            }
            else
            {
                ctx.Entry<TModel>(model).State = System.Data.Entity.EntityState.Modified; // save SQL de tous les champs 
            }
            //MCA : Enlever ce bloc : update echeance : sqldynamique
            // AFA 24/08/2017 
            //le EF6 declenche une exception outOfMemoryException
            // car lors de l'update d'une facture 
            // il va mettre a jour l'echeance de 
            // cette facture et a son role la facture encapsule 
            // une echeance 
            // alors il entre dans une boucle de mise a jour 
            // c'est pour cela j'ai ajouté ce test avec SST
            //if (model is Facture_Remuneration && model.GetType().GetProperty("Echeance") != null)
            //{
            //    //ctx.Entry<TModel>(model).Property(x => x is Echeance).IsModified = false;
            //    ctx.Entry(model).Member("Echeance").EntityEntry.State = EntityState.Unchanged;

            //    //ctx.Entry(model as Facture_Remuneration).ComplexProperty(x => x.Echeance).IsModified = false;
            //}


            return CopyPropFromVMToM(model, viewModel);

        }


        protected TModel GetModelForUpdate<TViewModel, TModel>(EFDbContext ctx, TViewModel viewModel
            , TModel model, bool onlyAttach = true)
      where TModel : EntityBase
      where TViewModel : ViewModelBase
        {
            if (onlyAttach)
            {
                ctx.Set<TModel>().Attach(model); // Save intelligent, uniquement les propriétés qui ont changé
            }
            else
            {
                ctx.Entry<TModel>(model).State = System.Data.Entity.EntityState.Modified; // save SQL de tous les champs 
            }
            return CopyPropFromVMToM(model, viewModel);
        }

        protected TModel GetModelForUpdate<TModel>(EFDbContext ctx, Func<TModel, bool> exp)
      where TModel : EntityBase
        {

            TModel model = ctx.Set<TModel>().FirstOrDefault(exp);
            ctx.Set<TModel>().Attach(model); // Save intelligent, uniquement les propriétés qui ont changé
            return model;

        }

        protected TModel GetModelForUpdate<TModel>(EFDbContext ctx, TModel model)
where TModel : EntityBase
        {
            ctx.Set<TModel>().Attach(model); // Save intelligent, uniquement les propriétés qui ont changé
            return model;
        }

        protected TModel GetModelForInsert<TViewModel, TModel>(EFDbContext ctx, TViewModel viewModel)
            where TModel : EntityBase
             where TViewModel : ViewModelBase
        {
            TModel model = null;
            model = ctx.Set<TModel>().Create();
            ctx.Set<TModel>().Add(model);
            return CopyPropFromVMToM(model, viewModel, isNewModel:true);
        }
        protected TModel GetModelForInsert<TModel>(EFDbContext ctx)
      where TModel : EntityBase
        {
            TModel model = ctx.Set<TModel>().Create();
            ctx.Set<TModel>().Add(model);
            return model;
        }
    }
}
