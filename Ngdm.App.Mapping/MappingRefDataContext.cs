using AutoMapper;
using Ngdm.App.Entities;
using Ngdm.App.Mapping.Base;

using Ngdm.App.ViewModels;
using Ngdm.RefData.Entities;
using Ngdm.RefData.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Mapping
{
    public class MappingRefDataContext<C> where C : NeoAutoMapperConfig, new()
    {
        private IMapper _mapper = null;
        public MappingRefDataContext()
        {
            MappingTools mappingTools = new Mapping.MappingTools();
            _mapper = mappingTools.Mapper<C>();
        }

        public List<VMTableDesc> GetListTableDesc(List<TableDesc> listModel)
        {
            List<VMTableDesc> listViewModel = _mapper.Map<List<TableDesc>, List<VMTableDesc>>(listModel);
            return listViewModel;
        }

        public VMTableDesc GetTableDesc(TableDesc model)
        {
            VMTableDesc viewModel = _mapper.Map<TableDesc, VMTableDesc>(model);
            return viewModel;
        }
    }
}
