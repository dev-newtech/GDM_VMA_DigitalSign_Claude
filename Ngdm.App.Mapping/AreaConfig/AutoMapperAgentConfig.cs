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
    public class AutoMapperAgentBaseConfig : NeoAutoMapperConfig
    {
        protected MapperConfigurationExpression GetBaseConfig()
        {
            var baseMappings = new MapperConfigurationExpression();

            baseMappings.CreateMap<Talent, VMTalent>();

            baseMappings.CreateMap<Affaire, VMAffaire>();

            baseMappings.CreateMap<Oeuvre, VMOeuvre>();

            // Entites refData liée  à Agent

            baseMappings.CreateMap<Civilite, VMCivilite>();
            baseMappings.CreateMap<Activite, VMActivite>();
            return baseMappings;
        }
    }


    public class AutoMapperAgentConfig : AutoMapperAgentBaseConfig
    {
        public AutoMapperAgentConfig()
        {

            var mappings = GetBaseConfig();

            // Entites maître Agent
            mappings.CreateMap<Agent, VMAgent>();

            _config = new MapperConfiguration(mappings);

        }

    }
    public class AutoMapperAgentListConfig : AutoMapperAgentBaseConfig
    {
        public AutoMapperAgentListConfig()
        {
            var mappings = GetBaseConfig();

            // Entites maître Agent
            mappings.CreateMap<Agent, VMAgent>();
            //7

            _config = new MapperConfiguration(mappings);

        }

    }
}

