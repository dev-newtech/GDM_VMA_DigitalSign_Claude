using AutoMapper;
using Ngdm.App.Entities;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Mapping.Base;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Mapping
{
    public class MappingTools
    {
        public MappingTools()
        {

        }
        public IMapper Mapper<C>() where C : NeoAutoMapperConfig, new()
        {
            IMapper mapper = null;
            // on n'utilise plus es accesseurs statiques 
            // La vision Automapper a changé http://stackoverflow.com/questions/36132457/automapper-moving-away-from-the-obsolete-static-api
            // https://github.com/AutoMapper/AutoMapper/wiki
            NeoAutoMapperConfig config = new C();
            mapper = config.CreateMapper();
            return mapper;
        }
    }
}
