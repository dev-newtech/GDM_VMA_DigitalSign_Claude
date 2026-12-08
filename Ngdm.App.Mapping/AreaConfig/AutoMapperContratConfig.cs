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
    public class AutoMapperContratBaseConfig : NeoAutoMapperConfig
    {
        protected MapperConfigurationExpression GetBaseConfig()
        {
            var baseMappings = new MapperConfigurationExpression();

            baseMappings.CreateMap<Societe, VMSociete>();
            baseMappings.CreateMap<Type_Contrat, VMType_Contrat>();
            baseMappings.CreateMap<Modele_Contrat, VMModele_Contrat>();
            
            return baseMappings;
        }
    }


    public class AutoMapperContratConfig : AutoMapperContratBaseConfig
    {
        public AutoMapperContratConfig()
        {


            var mappings = GetBaseConfig();

            // Entites maître Talent
            mappings.CreateMap<Contrat, VMContrat>();

            _config = new MapperConfiguration(mappings);

        }
    }
}

