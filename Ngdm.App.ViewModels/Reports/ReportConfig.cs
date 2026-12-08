using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Reports
{
    public interface IReportKendoConfig
    {
        string reportKendoFileName { get; set; }
        Dictionary<string, object> reportKendoParameters { get; set; }
        string reportKendoTitle { get; set; }
    }

    public class ReportConfig : IReportKendoConfig
    {
        #region reportConfigFromMVVM
        /// <summary>
        /// AFA 03/11/2017 : Contient la liste des id pour renvoyer au JS (le resultat apres remplissage du TAMPON)
        /// </summary>
        public List<string> ListId { get; set; }
        public string RemplirTamponMethodName { get; set; }
        public int nbTamponDataRows { get; set; }

        public string reportName { get; set; }
        public string reportFolder { get; set; }
        public string reportAppCode { get; set; }

        public string reportExportFormat { get; set; }


        /// <summary>
        /// SST et YTR 08/08/2018
        /// pour ne plus écrire dans le flux response HTTP
        /// si l'appelelant est $.post (json)
        /// </summary>
        public bool jsonCall { get; set; }
        /// <summary>
        /// SST et YTR 08/08/2018
        /// erreur détaillée ne mode $.post (json)
        /// </summary>        
        /// 
        public bool success { get; set; }
        public string jsonMessage { get; set; }

        public List<VMReportParam> reportParams { get; set; }

        #endregion

        #region interfaceReportKendoConfig
        public string reportKendoFileName { get; set; }
        public Dictionary<string, object> reportKendoParameters { get; set; }
        public string reportKendoTitle { get; set; }
        #endregion


        public string getSTIParam(string stiParam)
        {
            //AFA 10/10/2017 renvoyer toujour une chaine vide et pas null
            string paramValue = reportParams.FirstOrDefault(p => p.stiParam?.ToUpper() == stiParam?.ToUpper())?.paramValue;
            return (string.IsNullOrEmpty(paramValue) == true) ? string.Empty : paramValue;
        }
        public List<string> getListSTIParam(string stiParam)
        {
            List<string> paramListValue = reportParams.FirstOrDefault(p => p.stiParam?.ToUpper() == stiParam?.ToUpper())?.paramListValue;
            return  paramListValue ;
        }
    }

    public class VMReportParam
    {
        public string paramName { get; set; }
        public string paramValue { get; set; }
        public string stiParam { get; set; }
        public List<string> paramListValue { get; set; }
    }
}

