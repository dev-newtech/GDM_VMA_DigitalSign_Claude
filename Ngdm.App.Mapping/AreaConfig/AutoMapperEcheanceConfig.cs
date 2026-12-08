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
    public class AutoMapperEcheanceConfig : NeoAutoMapperConfig
    {
        public AutoMapperEcheanceConfig()
        {
            var mappings = new MapperConfigurationExpression();

            mappings.CreateMap<Echeance, VMEcheance>();
            mappings.CreateMap<Facture_Commission, VMFacture_Commission>();
            mappings.CreateMap<Facture_Remuneration, VMFacture_Remuneration>();

            _config = new MapperConfiguration(mappings);

        }

    }
}
