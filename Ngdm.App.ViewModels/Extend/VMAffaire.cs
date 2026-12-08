using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMAffaire : ViewModelBase
    {
        public bool IsNewAffaire
        {
            get
            {
                return AFFA_ID == 0;
            }
        }

        public decimal AFFA_ID_GENERE { get; set; }

        public string AFFA_RESUME { get; set; }
        public string AFFA_ETAT { get; set; }

        public decimal? AFFA_PLAN_ID { get; set; }

        // Nouveau contractant courant
        public decimal? AFFA_CONT_COUR_ID_NEW { get; set; }
        public string AFFA_CONT_COUR_NOM_NEW { get; set; }


        public bool AFFA_ECHE_RELANCABLE_NON_SOLDEE_EXIST { get; set; }
        public bool AFFA_ECHE_RELANCABLE_EXIST { get; set; }
        public bool AFFA_ECHE_EXIST { get; set; }
        public bool AFFA_CLAUSES_NON_TERMINEES_EXIST { get; set; }
        public bool AFFA_CONTRAT_EXISTE { get; set; }
        public string AFFA_CONT_COUR_NOM { get; set; }
        public string AFFA_CONT_SUBR_NOM { get; set; }

        public string AFFA_CONT_SACD_NOM { get; set; }

        // pour les histo contrt et agent
        public bool MuterContractant { get; set; }
        public bool ModifierContractant { get; set; }
        public bool MuterAgent { get; set; }
        public bool ModifierAgent{ get; set; }
        public string Prolongation
        {
            get
            {
                return (AFFA_PROL == "O") ? "P" : "";
            }
        }

        // Alimentée da sle service Affaire_Terminer pour rendre dispo dan sla dropDown de type
        // de trminaison d'affaire que les modes autorisés
        public List<string> AFFA_TYPE_CLOT_AUTORISES { get; set; }
        
        public string TalentDcd
        {
            get
            {
                return AFFA_TALE_DCD == "O" ? "dc" : "";
            }
        }
        public bool AFFA_IS_TERMINEE
        {
            get
            {
                return AFFA_TERM_DATE != null;
            }
        }

        public string CATE_OEUV_WEB { get; set; }
        public string CATE_OEUV_GEST { get; set; }
        public string CATE_OEUV_TYPE { get; set; }


        // Libellé de l'affaire origine
        public string AFFA_ORIG_LIBE { get; set; }

        public bool AFFA_CLAU_PCTG_BOOL { get; set; }

        public bool AFFA_MG_INDEX_BOOL { get; set; }
        

        public bool AFFA_VALI_BOOL { get; set; }

        public bool AFFA_TRAN_WEB_BOOL { get; set; }
        public bool AFFA_PLAN_PRIS_CPTE_BOOL { get; set; }

        public bool AFFA_PROL_BOOL { get; set; }

        public bool AFFA_PROT_LEGA_BOOL { get; set; }


        // booléen pour le message de confirmation
        // "Cette action créera une ligne dans le CV du talent avec l'année 
        // de l'oeuvre , Etes-vous d'accord? "
        public bool AFFA_CONFIRM_CVANNEE { get; set; }



        public string AFFA_PLAN_DECL_MONTH_YEAR
        {
            get
            {
                return AFFA_PLAN_DECL.MonthYear();
            }

        }

        // Est ce que la frale Web est enabled ?
        public bool TRANSFERT_WEB_FRAME_ENABLED { get; set; }
        // Deux entiers nécesssaire au trensfert sur le web
        public decimal ANNEE_CV { get; set; }
        public decimal ANNEE_FIN_CV { get; set; }

        public int ANNEE { get; set; }
        public int MOIS { get; set; }
        public int NUMERO { get; set; }
        //IIf(recCode!TALE_DCD = "O", " (Décédé)", "")
        public string NomPrenomTalentDcd
        {
            get
            {
                return AFFA_TALE_NOM + AFFA_TALE_DCD == "O" ? "(Décédé)" : "";
            }
        }
        public string OEUV_TITR { get; set; }

        public string METI_CODE_ACTI_WEB { get; set; }
        public string SEAC_CODE_CATE_OEUV_CODE { get; set; }


        // champs jointure avec oeuvre - begin
        public string OEUV_REAL { get; set; }
        public string OEUV_AUTE { get; set; }
        public string OEUV_ADAP { get; set; }
        public string OEUV_COAU { get; set; }
        public string CHAI_CODE { get; set; }
        public DateTime? OEUV_DATE_SORT { get; set; }
        public Nullable<decimal> OEUV_ANNE { get; set; }
        public string OEUV_TEXT_LIBR { get; set; }
        public Nullable<decimal> OEUV_REGR { get; set; }
        // champs jointure avec oeuvre - end

        public string DOSS_ARCH_STAT { get; set; }
        public string DOSS_RANG_STAT { get; set; }

        public VMDossier_Archive DOSS_ARCHIVE { get; set; }
        public Nullable<decimal> SommeTalent { get; set; }
        public Nullable<decimal> SommeComm { get; set; }
        public string DossierRangement
        {
            get
            {
                if (DOSS_RANG_STAT == "O")
                {
                    return "RANGEE";
                }
                else if (DOSS_ARCH_STAT == "O")
                {
                    return "ARCHIVEE";
                }
                else
                {
                    return "EN COURS";
                }

            }

        }


    }
}
