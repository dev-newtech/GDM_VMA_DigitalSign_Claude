using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.RefData.ViewModels.Core
{/// <summary>
/// VMTableItem contient les données de la table en cour.
/// </summary>
    public class VMTableItem : ViewModelBase
    {

        public VMTableItem()
        {
            InitDictionnaries();
        }
        // SST et MCH  : 17/04/2017
        // Correction BUG "Failed to load resource: the server responded with a status of 500 
        // (Internal Server Error)"
        // Une exception a été levée par la cible d'un appel
        // Remplir les propriétés dictionnaires qui sont mises à null
        // à l'issue du post kendo ajax save
        //viewModelTableItem.InitDictionnaries();
        public void InitDictionnaries()
        {
            if (CodeRefValues == null)
                CodeRefValues = new Dictionary<string, string>();

            if (LibelleValues == null)
                LibelleValues = new Dictionary<string, string>();

            if (NumericValues == null)
                NumericValues = new Dictionary<string, decimal?>();

            if (BooleanValues == null)
                BooleanValues = new Dictionary<string, bool>();

            if (BooleanToStringValues == null)
                BooleanToStringValues = new Dictionary<string, string>();

            if (DateValues == null)
                DateValues = new Dictionary<string, DateTime?>();

            if (RadioBtnValues == null)
                RadioBtnValues = new Dictionary<string, bool>();

            if (BooleanRadioToStringValues == null)
                BooleanRadioToStringValues = new Dictionary<string, string>();

        }

        // Sert dans l'opération write pour se rappeler de la table dans TableDesc
        public string TableName { get; set; }

        #region ColMain: section commune entre tous les tables
        [Key]
        public int id { get; set; }
        [DisplayName("Code Société")]
        public string SocieteMain { get; set; }
        [Required]
        [DisplayName("Code")]
        [StringLength(3)]
        public string CodeMain { get; set; }
        [Required]
        [DisplayName("Libellé")]
        [StringLength(30)]
        public string LibelleMain { get; set; }

        // [DisplayName("Supp")] marwa chaabane: le 21/03/2017 valider avec SST => ne pas mettre le display name pour un check box pour ne pas avoir le label en double
        public bool IsDeleted { get; set; }
        public string IsDeletedStr { get; set; }

        [DisplayName("Date de création")]
        [DataType(DataType.Date)]
        public DateTime? CreateDate { get; set; }

        [DisplayName("Date de suppression")]
        [DataType(DataType.Date)]
        public DateTime? DeleteDate { get; set; }

        [DisplayName("Date de mise à jour")]
        [DataType(DataType.Date)]
        public DateTime? UpdateDate { get; set; }

        [DisplayName("Opérateur")]
        public string UpdateUser { get; set; }
        #endregion

        #region ColDictionnary: se base sur des enums répartis par type.

        public Dictionary<string, string> CodeRefValues { get; set; }
        public Dictionary<string, string> LibelleValues { get; set; }

        public Dictionary<string, decimal?> NumericValues { get; set; }

        //dict sert dans l'affichage des check box dans pop up !
        public Dictionary<string, bool> BooleanValues { get; set; }
        //dict pour transfomer bool en string : sert dans l'affichage de la liste .
        public Dictionary<string, string> BooleanToStringValues { get; set; }
        public Dictionary<string, DateTime?> DateValues { get; set; }

        public Dictionary<string, bool> RadioBtnValues { get; set; }
        public Dictionary<string, string> BooleanRadioToStringValues { get; set; }
        #endregion
        //public string AuxiliaireDicti
        //{ get;  set;}
    }
}
