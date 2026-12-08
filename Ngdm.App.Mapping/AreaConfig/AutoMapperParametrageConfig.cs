using AutoMapper;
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
    public class AutoMapperParametrageConfig : NeoAutoMapperConfig
    {
        public AutoMapperParametrageConfig()
        {
            _config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Societe, VMSociete>();
                cfg.CreateMap<Compte_utilisable, VMCompte_utilisable>();
                cfg.CreateMap<Operateur, VMOperateur>()
                .ForMember(dest => dest.Societe, opt => opt.Ignore());
            });
        }

    }
}
