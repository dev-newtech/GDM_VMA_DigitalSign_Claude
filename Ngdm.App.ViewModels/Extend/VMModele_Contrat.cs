
namespace Ngdm.App.ViewModels
{
    using System;
    using System.Collections.Generic;

    public partial class VMModele_Contrat
    {
        public bool IsNewModeleContrat
        {
            get
            {
                return MOCO_ID == 0;
            }
        }

        public bool MOCO_SUPP_BOOL { get; set; }

        public string MOCO_NOM_WEB
        {
            get
            {
                if (string.IsNullOrEmpty(MOCO_NOM))
                    return "";
                else
                {
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(MOCO_NOM);
                    return $"{fileName}.docx";
                }
            }
        }

        public bool MOCO_MAND_BOOL { get; set; }

        public bool MOCO_IS_SELECTED { get; set; }


        public bool FICHIER_MODELE_CONTRAT_EXIST { get; set; }
    }
}
