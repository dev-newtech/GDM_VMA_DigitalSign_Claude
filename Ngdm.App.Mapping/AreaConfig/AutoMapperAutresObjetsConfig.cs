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

    public class AutoMapperAutresObjetsBaseConfig : NeoAutoMapperConfig
    {
        protected MapperConfigurationExpression GetBaseConfig()
        {
            var baseMappings = new MapperConfigurationExpression();


            baseMappings.CreateMap<TVA_AD_Compteur, VMTVA_AD_Compteur>();

            baseMappings.CreateMap<Civilite, VMCivilite>();
            baseMappings.CreateMap<Societe, VMSociete>();
            baseMappings.CreateMap<CHARGES_SOCIALES, VMCHARGES_SOCIALES>();
            baseMappings.CreateMap<Contact_presse, VMContact_presse>();
            baseMappings.CreateMap<Contact_compta, VMContact_compta>();
            baseMappings.CreateMap<Adresse, VMAdresse>();
            baseMappings.CreateMap<Journal, VMJournal>();
            baseMappings.CreateMap<TVA, VMTVA>();
            return baseMappings;
        }
    }

    public class AutoMapperAutresObjetsConfig : AutoMapperAutresObjetsBaseConfig
    {
        public AutoMapperAutresObjetsConfig()
        {
            var mappings = GetBaseConfig();
            
            mappings.CreateMap<Ayant_droit, VMAyant_droit>();
            _config = new MapperConfiguration(mappings);

        }
    }
    public class AutoMapperAutresObjetsListConfig : AutoMapperAutresObjetsBaseConfig
    {
        public AutoMapperAutresObjetsListConfig()
        {
            var mappings = GetBaseConfig();

            // Entites maître 
            mappings.CreateMap<Ayant_droit, VMAyant_droit>();

            _config = new MapperConfiguration(mappings);
        }

    }



}
