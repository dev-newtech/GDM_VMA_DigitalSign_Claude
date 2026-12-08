using AutoMapper;
using Ngdm.App.Entities;
using Ngdm.App.Mapping.Base;
using Ngdm.App.ViewModels;
using Ngdm.RefData.Entities;
using Ngdm.RefData.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Mapping.RefDataParamConfig
{
    public class AutoMapperRefDataParamConfig : NeoAutoMapperConfig
    {
        public AutoMapperRefDataParamConfig()
        {
            _config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<TableDesc, VMTableDesc>();
                cfg.CreateMap<ColumnDesc, VMColumnDesc>();

            });
        }
    }
}
