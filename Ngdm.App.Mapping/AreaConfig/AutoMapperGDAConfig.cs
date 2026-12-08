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
    public class AutoMapperGDABaseConfig : NeoAutoMapperConfig
    {
        protected MapperConfigurationExpression GetBaseConfig()
        {
            var baseMappings = new MapperConfigurationExpression();
            baseMappings.CreateMap<Contrat, VMContrat>();
            return baseMappings;
        }
    }


    public class AutoMapperGDAConfig : AutoMapperGDABaseConfig
    {
        public AutoMapperGDAConfig()
        {

            var mappings = GetBaseConfig();

            // Entites maître 
            mappings.CreateMap<Boite, VMBoite>();
            mappings.CreateMap<Talent_Archive, VMTalent_Archive>();
            mappings.CreateMap<Dossier_Archive, VMDossier_Archive>();
            mappings.CreateMap<Document_Archive, VMDocument_Archive>();
            mappings.CreateMap<Document_Archive_Mandat, VMDocument_Archive_Mandat>();
            mappings.CreateMap<Document_Archive_Acte_Notorite, VMDocument_Archive_Acte_Notorite>();
            mappings.CreateMap<Document_Archive_Decompte, VMDocument_Archive_Decompte>();
            mappings.CreateMap<Classeur, VMClasseur>();
            _config = new MapperConfiguration(mappings);

        }

    }
}

