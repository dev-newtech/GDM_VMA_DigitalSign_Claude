using AutoMapper;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping.Base;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Mapping
{
    public class MappingContext<C> where C : NeoAutoMapperConfig, new()
    {
        private string _societeCode = null;
        private IMapper _mapper = null;
        public MappingContext(string societeCode)
        {
            _societeCode = societeCode;
            MappingTools mappingTools = new Mapping.MappingTools();
            _mapper = mappingTools.Mapper<C>();
        }

        public List<VM> GetListViewModel<M, VM>(List<M> listModel, Expression<Func<VM, bool>> clauseWhere = null
            , bool autoFilterBySociete = true)
            where M : EntityBase
            where VM : ViewModelBase
        {

            List<VM> listViewModel = _mapper.Map<List<M>, List<VM>>(listModel);
            if (clauseWhere != null)
            {
                listViewModel = listViewModel.AsQueryable().Where(clauseWhere).ToList();
            }

            if (autoFilterBySociete && !ObjectTools.IsVmCrossSociete<VM>() && !string.IsNullOrEmpty(_societeCode))
            {
                listViewModel = listViewModel.Where(f => ObjectTools.GetModelSocieteCode(f) == _societeCode).ToList();
            }
            return listViewModel;

        }

        public VM GetViewModel<M, VM>(M model, bool autoFilterBySociete = true)
            where M : EntityBase
            where VM : ViewModelBase
        {
            VM viewModel = _mapper.Map<M, VM>(model);
            if (!ObjectTools.IsVmCrossSociete<VM>() && !string.IsNullOrEmpty(_societeCode))
            {
                if (autoFilterBySociete && ObjectTools.GetModelSocieteCode(viewModel) != _societeCode)
                {
                    return null;
                }
            }
            return viewModel;
        }

        public void SetViewModel<M, VM>(M model, VM viewModel)
       where M : EntityBase
       where VM : ViewModelBase
        {
            //https://stackoverflow.com/questions/2374689/automapper-update-property-values-without-creating-a-new-object
            // SST : 17/06/2017
            // Automapper: Update property values without creating a new object
            // How can I use automapper to update the properties values of another object without creating a new one?
            // Use the overload that takes the existing destination:
            // Mapper.Map<Source, Destination>(source, destination);
            // Yes, it returns the destination object, but that's just for some other obscure scenarios. It's the same object.
            if (viewModel != null)
            {
                // SST : 17/06/2017
                // Si on a passé un objet non null, on le complète 
                // avec les propriétés existanted des deux côtés (dans la source et dans la destination)
                // ceci a l'extrême avantage de ne pas perdre les propriétés destination
                // non présentes dans la source
                // Exemple un VMPlanning ayant des propriétés supplémentaires (issues de jointure
                // avec Engagement comme ENGA_LIBE) et qui n'existe pas dan sla table Planning
                _mapper.Map<M, VM>(model, viewModel);
            }
        }



    }
}
