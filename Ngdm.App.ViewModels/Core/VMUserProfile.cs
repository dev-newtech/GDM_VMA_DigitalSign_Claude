using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    using Enums;
    using Enums.Constants;
    using Enums.Core;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Script.Serialization;

    public partial class VMUserProfile
    {
        public decimal OPER_ID { get; set; }
        [Required]
        [DisplayName("Code opérateur")]
        public string UserLogin { get; set; }
        [Required]
        [DisplayName("Mot de passe")]
        public string UserPassword { get; set; }
        public string UserSocieteCode { get; set; }
        public string UserSocieteLibelle { get; set; }
        public string UserGroup { get; set; }

        public EnumCurrentApplication CurrentApplication { get; set; } = EnumCurrentApplication.AccessGDM;

        [Required]
        [DisplayName("Société")]
        public string UserSocieteLoginCode { get; set; }
        public decimal UserSocieteLoginId { get; set; }
        public string UserSocieteLoginLibelle { get; set; }

        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public string UserEmail { get; set; }


        public string StrDroitSocietes { get; set; }
        public string StrDroitDomaines { get; set; }

        public List<int> DroitSocietes { get; set; }
        public List<CST_Droits> DroitDomaines { get; set; }

        public string UserThemeAppUI { get; set; }
        public string UserThemeKendo { get; set; }

        public string OperateurType { get; set; }

        public string UserFullName => $"{UserFirstName} {UserLastName}";

        [ScriptIgnore]
        public string OperateurTypeLibelle
        {
            get
            {
                string sType = "";
                if (OperateurType == CST_Operateurs.STI_HYPERVISEUR)
                {
                    sType = CST_Operateurs.STI_HYPERVISEUR_LIB;
                }
                else if (OperateurType == CST_Operateurs.STI_SUPERVISEUR)
                {
                    sType = CST_Operateurs.STI_SUPERVISEUR_LIB;
                }
                else if (OperateurType == CST_Operateurs.STI_OPERATEUR)
                {
                    sType = CST_Operateurs.STI_OPERATEUR_LIB;
                }
                else
                {
                    sType = CST_Operateurs.STI_OPERATEUR_LIB;
                }
                return sType;
            }
        }

        [ScriptIgnore]
        public bool IsHyperviseur
        {
            get
            {
                return OperateurType == CST_Operateurs.STI_HYPERVISEUR;
            }
        }
        /// <summary>
        /// AFA 19/07/2017 prop a utilisé lors de la validation de l'echeance par le serveur
        /// </summary>
        public DateTime? SocieteExerciePrecedentDebut{ get; set; }
        /// <summary>
        /// AFA 19/07/2017 prop a utilisé lors de la validation de l'echeance par le serveur
        /// </summary>
        public DateTime? SocieteExercieCourantDebut { get; set; }
        public DateTime? SocieteExercieCourantFin { get; set; }
        /// <summary>
        /// AFA 19/07/2017 prop a utilisé lors de la validation de l'echeance par le serveur
        /// </summary>
        public bool SocieteExerciePrecedentClos { get; set; }
        /// <summary>
        /// MCA 03/11/2017  prop utilisé dans viewModelAffectationCommission.js lors de la validation
        /// </summary>
        public bool? MontantSigne { get; set; }
        /// <summary>
        /// MCA : prop utilisé pour charger le champs signature dans l'ecrans affectationOD_REV: viewmodelAffectationOD_Rev.js
        /// </summary>
        public string SOCI_1ER_SIGN { get; set; }
        public string SOCI_2EME_SIGN { get; set; }
        public DateTime? SOCI_DATE_ARRE { get; set; }
        public string User_MDP_WEB { get; set; }
    }
}
