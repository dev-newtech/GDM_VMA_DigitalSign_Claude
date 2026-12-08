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
    public class AutoMapperSecurityConfig : NeoAutoMapperConfig
    {
        public AutoMapperSecurityConfig()
        {
            _config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Operateur, VMOperateur>()
              .ForMember(dest => dest.Societe, opt => opt.MapFrom(src => src.Societe));

                cfg.CreateMap<Societe, VMSociete>();

            });
        }
   
    }
}
