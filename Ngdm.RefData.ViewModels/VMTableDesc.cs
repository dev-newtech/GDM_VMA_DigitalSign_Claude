using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.RefData.ViewModels
{
    public class VMTableDesc
    {
        public int Id { get; set; }
        public string TableName { get; set; }
        public string Table_Title { get; set; }
        public List<VMColumnDesc> ColumnDesc { get; set; }
    }
}
