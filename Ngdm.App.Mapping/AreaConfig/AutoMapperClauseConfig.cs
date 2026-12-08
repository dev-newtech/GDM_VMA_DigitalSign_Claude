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

    public class AutoMapperClauseConfig : NeoAutoMapperConfig
    {
        public AutoMapperClauseConfig()
        {
            var mappings = new MapperConfigurationExpression();
            mappings.CreateMap<Clause, VMClause>();
            mappings.CreateMap<Decompte, VMDecompte>();
            mappings.CreateMap<Comptage, VMComptage>();

            _config = new MapperConfiguration(mappings);
        }

    }
}

