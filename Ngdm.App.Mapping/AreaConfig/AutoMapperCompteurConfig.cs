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
    public class AutoMapperCompteurConfig : NeoAutoMapperConfig
    {
        public AutoMapperCompteurConfig()
        {
            var mappings = new MapperConfigurationExpression();
            mappings.CreateMap<Compteur, VMCompteur>();
            mappings.CreateMap<Comptage, VMComptage>();
            mappings.CreateMap<Texte_Lettre, VMTexte_Lettre>();
            _config = new MapperConfiguration(mappings);
        }

    }
}
