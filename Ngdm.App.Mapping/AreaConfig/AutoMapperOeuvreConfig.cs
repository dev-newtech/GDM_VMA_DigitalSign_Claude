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
    public class AutoMapperOeuvreConfig : NeoAutoMapperConfig
    {
        public AutoMapperOeuvreConfig()
        {
            var mappings = new MapperConfigurationExpression();
            mappings.CreateMap<Oeuvre, VMOeuvre>();

            _config = new MapperConfiguration(mappings);
        }

    }
}
