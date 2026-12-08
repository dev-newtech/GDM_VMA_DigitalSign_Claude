using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.RefData.ViewModels.Core
{/// <summary>
/// Table qui enveloppe tous tableName,leurs donnés et les listes de Libelles,CodeRef..
/// </summary>
    public class VMTableWrapper : ITableDesc
    {
        public VMTableWrapper()
        {
            LibelleColumnDesc = new List<VMColumnDesc>();
            CodeRefColumnDesc = new List<VMColumnDesc>();
            BooleanColumnDesc = new List<VMColumnDesc>();
            DateColumnDesc = new List<VMColumnDesc>();
            BooleanToStringColumnDesc = new List<VMColumnDesc>();
            NumericColumnDesc = new List<VMColumnDesc>();
            RadioBtnColumnDesc = new List<VMColumnDesc>();
            BooleanRadioToStringColumnDesc = new List<VMColumnDesc>();
        }

        public string TableName { get; set; }
        public string Table_Title { get; set; }
        /// <summary>
        /// liste des données de la table en cours
        /// </summary>
        public List<VMTableItem> Items { get; set; }

        public int NbElements { get; set; }

        /// <summary>
        /// liste des libelles autre que libelleMain
        /// </summary>
        public List<VMColumnDesc> LibelleColumnDesc { get; set; }
        /// <summary>
        /// les libelles dont les valeurs sont des int
        /// </summary>
        public List<VMColumnDesc> NumericColumnDesc { get; set; }

        /// <summary>
        ///  liste des combobox
        /// </summary>
        public List<VMColumnDesc> CodeRefColumnDesc { get; set; }
        /// <summary>
        /// liste des boolean: sert dans l'affichage de pop up 
        /// </summary>
        public List<VMColumnDesc> BooleanColumnDesc { get; set; }
        /// <summary>
        /// liste des string: sert dans l'affichage de la liste 
        /// </summary>
        public List<VMColumnDesc> BooleanToStringColumnDesc { get; set; }
        /// <summary>
        /// liste des date
        /// </summary>
        public List<VMColumnDesc> DateColumnDesc { get; set; }
        public List<VMColumnDesc> RadioBtnColumnDesc { get; set; }
        public List<VMColumnDesc> BooleanRadioToStringColumnDesc { get; set; }
        public Dictionary<string, string> CodeRefValues_Default
        {
            get
            {
                Dictionary<string, string> dict = new Dictionary<string, string>();
                foreach (VMColumnDesc columnDesc in CodeRefColumnDesc)
                {
                    dict.Add(columnDesc.ModelAttri, "");
                }
                return dict;
            }
        }
        public Dictionary<string, string> LibelleValues_Default
        {
            get
            {
                Dictionary<string, string> dict = new Dictionary<string, string>();
                foreach (VMColumnDesc columnDesc in LibelleColumnDesc)
                {
                    dict.Add(columnDesc.ModelAttri, "");
                }
                return dict;
            }
        }
        public Dictionary<string, decimal?> NumericValues_Default
        {
            get
            {
                Dictionary<string, decimal?> dict = new Dictionary<string, decimal?>();
                foreach (VMColumnDesc columnDesc in NumericColumnDesc)
                {
                    dict.Add(columnDesc.ModelAttri, null);
                }
                return dict;
            }
        }
        public Dictionary<string, bool> BooleanValues_Default
        {
            get
            {
                Dictionary<string, bool> dict = new Dictionary<string, bool>();
                foreach (VMColumnDesc columnDesc in BooleanColumnDesc)
                {
                    dict.Add(columnDesc.ModelAttri, false);
                }
                return dict;
            }
        }
        public Dictionary<string, string> BooleanToString_Default
        {
            get
            {
                Dictionary<string, string> dict = new Dictionary<string, string>();
                foreach (VMColumnDesc columnDesc in BooleanToStringColumnDesc)
                {
                    dict.Add(columnDesc.ModelAttri, null);
                }
                return dict;
            }
        }
        public Dictionary<string, DateTime?> DateValues_Default
        {
            get
            {
                Dictionary<string, DateTime?> dict = new Dictionary<string, DateTime?>();
                foreach (VMColumnDesc columnDesc in DateColumnDesc)
                {
                    dict.Add(columnDesc.ModelAttri, null);
                }
                return dict;
            }
        }
        public Dictionary<string, bool> RadioBtnValues_Default
        {
            get
            {
                Dictionary<string, bool> dict = new Dictionary<string, bool>();
                foreach (VMColumnDesc columnDesc in RadioBtnColumnDesc)
                {
                    dict.Add(columnDesc.ModelAttri, false);
                }
                return dict;
            }

        }
        public Dictionary<string, string> BooleanRadioToString_Default
        {
            get
            {
                Dictionary<string, string> dict = new Dictionary<string, string>();
                foreach (VMColumnDesc columnDesc in BooleanRadioToStringColumnDesc)
                {
                    dict.Add(columnDesc.ModelAttri, null);
                }
                return dict;
            }
        }

    }
}
