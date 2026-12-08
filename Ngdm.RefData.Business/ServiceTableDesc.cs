using Ngdm.App.Mapping;
using Ngdm.App.Mapping.RefDataParamConfig;
using Ngdm.RefData.Entities;
using Ngdm.RefData.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.RefData.Business
{
    public class ServiceTableDesc
    {
        MappingRefDataContext<AutoMapperRefDataParamConfig> _mappingContext = null;

        public ServiceTableDesc()
        {
            _mappingContext = new MappingRefDataContext<AutoMapperRefDataParamConfig>();
        }

        public VMTableDesc GetTableConfig(string tableName)
        {
            using (EFDbRefDataContext _context = new EFDbRefDataContext())
            {
                TableDesc tableDesc= _context.TableDesc.FirstOrDefault(tableConfig => tableConfig.TableName.Trim().ToLower() == tableName.Trim().ToLower());
                VMTableDesc viewmodel = _mappingContext.GetTableDesc(tableDesc);
                return viewmodel;
            }
        }
    }
}
