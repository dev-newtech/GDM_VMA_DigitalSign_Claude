    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.RefData.ViewModels
{
    public class VMColumnDesc
    {
        public int Id { get; set; }
        public int Id_Table { get; set; }

        public string Title { get; set; }
        public bool IsVisibleList { get; set; }

        public bool IsVisibleDetail { get; set; }

        public string ModelAttri { get; set; }
        public string ViewModelAttri { get; set; }
        public string RefEntities { get; set; }

        #region propCatalog
        public string DataType { get; set; }
        public bool Required { get; set; }
        public int MaxLength { get; set; }


        #endregion
    }
}
