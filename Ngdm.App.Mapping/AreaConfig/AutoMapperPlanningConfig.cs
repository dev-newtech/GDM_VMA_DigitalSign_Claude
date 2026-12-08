using AutoMapper;
using AutoMapper.Configuration;
using Ngdm.App.Entities;
using Ngdm.App.Mapping.Base;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Mapping.AreaConfig
{
    public class AutoMapperPlanningConfig : NeoAutoMapperConfig
    {
        public AutoMapperPlanningConfig()
        {
            var mappings = new MapperConfigurationExpression();

            mappings.CreateMap<Planning, VMPlanning>();
            mappings.CreateMap<Detail_Planning, VMDetail_Planning>();
            mappings.CreateMap<Nature_Planning, VMNature_Planning>();


            _config = new MapperConfiguration(mappings);

        }

    }
}