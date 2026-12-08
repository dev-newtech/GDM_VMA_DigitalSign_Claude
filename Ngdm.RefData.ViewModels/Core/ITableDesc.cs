using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.RefData.ViewModels.Core
{
    public interface ITableDesc
    {
        List<VMColumnDesc> LibelleColumnDesc { get; set; }
        /// <summary>
        ///  liste des codeRef dont columnName= codeRef  
        /// </summary>
        List<VMColumnDesc> CodeRefColumnDesc { get; set; }
        /// <summary>
        /// liste des boolean
        /// </summary>
        List<VMColumnDesc> BooleanColumnDesc { get; set; }
        /// <summary>
        /// sert dans l'affichage de la liste : true=> 'o' 
        /// </summary>
        List<VMColumnDesc> BooleanToStringColumnDesc { get; set; }
        /// <summary>
        /// liste des dates
        /// </summary>
        List<VMColumnDesc> DateColumnDesc { get; set; }
        /// <summary>
        /// liste des decimal
        /// </summary>
        List<VMColumnDesc> NumericColumnDesc { get; set; }
        /// <summary>
        /// liste des radio button
        /// </summary>
        List<VMColumnDesc> RadioBtnColumnDesc { get; set; }
        /// <summary>
        /// sert dans l'affichage de la liste : true=> 'o' pour le type radio button
        /// </summary>
        List<VMColumnDesc> BooleanRadioToStringColumnDesc { get; set; }
    }
}
