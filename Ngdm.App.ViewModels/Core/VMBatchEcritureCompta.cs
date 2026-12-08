using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Core
{
    public class VMBatchEcritureCompta
    {
        public VMBatchEcritureCompta()
        {
            factProvisionId = new List<decimal>();
        }
        public string sociCode { get; set; }

        public bool hasError { get; set; }

        public char csvSeparator { get; set; }

        public string csvFileName { get; set; }

        public string excelFileName { get; set; }

        public string JnalFacture { get; set; }
        public string JnalOD { get; set; }
        public string CpteContractant { get; set; }
        public string CompteAttente { get; set; }
        public string JnalProv { get; set; }
        public string CompteTVAFactAEtablir { get; set; }
        public string CompteFactureAEtablir { get; set; }
        public string CompteAvoirAEtablir { get; set; }


        public bool verifChampsFacture { get; set; }
        public bool verifChampsMvtfond { get; set; }
        public bool verifChampsAffectation { get; set; }
        public bool verifChampsBordereau { get; set; }
        public decimal numeroLot { get; set; }
        public decimal numeroLotCancel { get; set; }


        public List<decimal> factProvisionId { get; set; }
        public int nbrFacture { get; set; }
        public int nbrMvtFond { get; set; }
        public int nbrProvision { get; set; }
        public bool soldeEquilibre { get; set; }
        public string anomalie { get; set; } = "";


        public void SetAnomalie(string msg)
        {
            if (string.IsNullOrEmpty(msg) == false)
            {
                anomalie += $"<li>{msg}</li>";
                hasError = true;
            }

        }

        public bool EcrituresValidees { get; set; }

        public bool COMPTA_U2000_ACTIF { get; set; }
        public bool COMPTA_LOUMA_ACTIF { get; set; }
        public bool COMPTA_CSV_ACTIF { get; set; }
    }
    public class VMEcritureComptaCibleOp
    {
        public string Intitule { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string CibleOp { get; set; }
        public string MotCle { get; set; }
        public bool bCreer { get; set; }
    }
}
