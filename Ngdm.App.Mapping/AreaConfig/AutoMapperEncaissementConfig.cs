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
    public class AutoMapperEncaissementConfig : NeoAutoMapperConfig
    {
        public AutoMapperEncaissementConfig()
        {
            var mappings = new MapperConfigurationExpression();

            mappings.CreateMap<Affectation, VMAffectation>();
            mappings.CreateMap<Mvt_fond, VMMvt_fond>();

            _config = new MapperConfiguration(mappings);

        }

    }
}
