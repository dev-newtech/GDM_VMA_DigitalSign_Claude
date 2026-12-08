using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Mapping.Base
{
    public class NeoAutoMapperConfig
    {
        protected MapperConfiguration _config = null;
        public IMapper CreateMapper()
        {
            return _config.CreateMapper();
        }
    }
}
