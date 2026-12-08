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
    public class AutoMapperMandatBaseConfig : NeoAutoMapperConfig
    {
        protected MapperConfigurationExpression GetBaseConfig()
        {
            var baseMappings = new MapperConfigurationExpression();
            return baseMappings;
        }
    }


    public class AutoMapperMandatConfig : AutoMapperMandatBaseConfig
    {
        public AutoMapperMandatConfig()
        {


            var mappings = GetBaseConfig();

            // Entites maître Talent
            mappings.CreateMap<Mandat, VMMandat>();
       


            _config = new MapperConfiguration(mappings);

        }
    }
    public class AutoMapperMandatListConfig : AutoMapperMandatBaseConfig
    {
        public AutoMapperMandatListConfig()
        {
            var mappings = GetBaseConfig();

            // Entites maître Talent
            mappings.CreateMap<Societe, VMSociete>();
            mappings.CreateMap<Mandat, VMMandat>();
            //.ForMember(dest => dest.Affectation, opt => opt.Ignore())
            //.ForMember(dest => dest.Clause, opt => opt.Ignore())
            //.ForMember(dest => dest.Clause_Materiel, opt => opt.Ignore())
            //.ForMember(dest => dest.Contrat, opt => opt.Ignore())
            //.ForMember(dest => dest.Decompte, opt => opt.Ignore())
            //.ForMember(dest => dest.Echeance, opt => opt.Ignore())
            //.ForMember(dest => dest.Planning, opt => opt.Ignore());


            _config = new MapperConfiguration(mappings);

        }

    }

}

