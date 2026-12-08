using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Fusion
{
    public class SchemaFusion
    {
        public SchemaFusion()
        {
            this.FieldList = new List<Fusion.VMChampFusion>();
        }

        public List<VMChampFusion> FieldList { get; set; }
        public Dictionary<string, string> ToDictionnary()
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            foreach (VMChampFusion champ in FieldList)
            {
                if (dict.ContainsKey(champ.FieldName) == false)
                {
                    dict.Add(champ.FieldName, champ.FieldValue);
                }
            }
            return dict;
        }

    }

    public class VMChampFusion
    {
        public string FieldName { get; set; }
        public string FieldValue { get; set; }
    }
}
