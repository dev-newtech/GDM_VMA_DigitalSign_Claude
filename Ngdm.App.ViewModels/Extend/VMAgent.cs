using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels
{
    public partial class VMAgent : ViewModelBase
    {
        public string FULL_NAME => $"{AGEN_PREN} {AGEN_NOM}";

        public bool IsNewAgent
        {
            get
            {
                return AGEN_ID == 0;
            }
        }
        public bool AGEN_SUPP_BOOL { get; set; }
        //{
        //    get { return AGEN_SUPP.IsTrue(); }
        //    set { AGEN_SUPP = value.ToStrBool(); }
        //}
        public string Supp { get; set; }
        /// <summary>E-mail de l'agent (colonne AGEN_MAIL, absente de certaines bases GDM).</summary>
        public string AGEN_MAIL { get; set; }
        //public string TypeAgentRadioBtn
        //{
        //    get
        //    {
        //        if (AGEN_TYPE == "I")
        //        {
        //            return "AGENT_INTERNE";
        //        }
        //        else 
        //        {
        //            return "AGENT_EXTERNE";
        //        }

        //    }

        //}
        public string codeAssistantePrec { get; set; }
        public string AGEN_CLEF_NOUV { get; set; }
        public string ANCIEN_Clef { get; set; }        
        public string AGEN_CLEF_CONFORM { get; set; }
        //rempli coté client depuis popup statistique agent 
        public int Annee_Recup { get; set; }
        public string FactuEncaiss { get; set; }
    }
}
