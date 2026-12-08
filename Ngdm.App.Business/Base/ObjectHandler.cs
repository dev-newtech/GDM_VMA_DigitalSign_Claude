using Ngdm.App.Entities;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Base
{
    public partial class ServiceBase
    {
        protected TModel CopyPropFromVMToM<TViewModel, TModel>(TModel model, TViewModel viewModel, bool isNewModel = false)
        where TModel : class
       where TViewModel : class
        {
            var viewModelProps = viewModel.GetType().GetProperties().ToList();
            var modelProps = model.GetType().GetProperties().ToList();
            viewModelProps.ForEach(p =>
            {
                var vmPropValue = p.GetValue(viewModel);
                // 16/03/2018 : uniquement société et operateur restent en mdoe js : 
                // var inputData = $("form#frmFicheSociete").serialize();
                // var inputData = $("form#frmResetPwd").serialize();
                if (IsSampleProp(vmPropValue) && modelProps.Exists(s => s.Name == p.Name))
                {
                    if (viewModel is VMSociete && vmPropValue != null)
                    {
                        var prop = modelProps?.FirstOrDefault(s => s.Name == p.Name);
                        prop?.SetValue(model, vmPropValue);
                    }
                    // SST  / YTR : 20/08/2018
                    /*
                        Le champs DATE_CREA change seulement après une modification d’un viewmodel , 
                        vue que l’input dans la vue est généré coté serveur par DatePickerBuilder 
                        et non DateTimePickerBuilder donc sans horodatage ,et lors du sauvegarde 
                        dans la méthode CopyPropFromVMToM(model, viewModel) il modifier 
                        la  DATE_CREA par celle récupéré de la vue (sans horodatage).                     
                     */
                     //en cas de creation copier tous les prop ...
                    else if (isNewModel)
                    {
                        var prop = modelProps?.FirstOrDefault(s => s.Name == p.Name);
                        prop?.SetValue(model, vmPropValue);
                    }
                    //si non ne pas copier le champs EndsWith("DATE_CREA")
                    else if (p.Name.Trim().ToUpper().EndsWith("DATE_CREA") == false)
                    {
                        var prop = modelProps?.FirstOrDefault(s => s.Name == p.Name);
                        prop?.SetValue(model, vmPropValue);
                    }
                }
            });

            // Set SocieteCode systématiquement
            ObjectTools.SetModelSocieteCode<TModel>(model, SocieteCode);

            return model;
        }

        //protected IEnumerable<string> GetReferenceProperies<T>(EFDbContext context)
        //{
        //    var oc = ((IObjectContextAdapter)context).ObjectContext;
        //    var entityType = oc.MetadataWorkspace.GetItems(DataSpace.OSpace)
        //                       .OfType<EntityType>()
        //                       .FirstOrDefault(et => et.Name == typeof(T).Name);
        //    if (entityType != null)
        //    {
        //        foreach (NavigationProperty np in entityType.NavigationProperties
        //                .Where(p => p.ToEndMember.RelationshipMultiplicity
        //                                     == RelationshipMultiplicity.One
        //                         || p.ToEndMember.RelationshipMultiplicity
        //                                     == RelationshipMultiplicity.ZeroOrOne))
        //        {
        //            yield return np.Name;
        //        }
        //    }
        //}

        private bool IsSampleProp(object item)
        {
            return !IsList(item) & !IsViewModel(item);
        }
        public bool IsList(object item)
        {
            if (item == null) return false;
            return item is IList &&
                   item.GetType().IsGenericType &&
                   item.GetType().GetGenericTypeDefinition().IsAssignableFrom(typeof(List<>));
        }
        public bool IsViewModel(object item)
        {
            return item is ViewModelBase;
        }

    }
}
