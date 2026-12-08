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
    public class AutoMapperArchiveConfig : NeoAutoMapperConfig
    {
        public AutoMapperArchiveConfig()
        {
            var mappings = new MapperConfigurationExpression();

            mappings.CreateMap<Document_Archive_Financement, VMDocument_Archive_Financement>();
            mappings.CreateMap<Dossier_Archive_Financement, VMDossier_Archive_Financement>();

            _config = new MapperConfiguration(mappings);
        }

    }
}
