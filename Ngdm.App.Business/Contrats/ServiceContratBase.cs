using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Contrats
{
    public class ServiceContratBase : ServiceBase
    {
        MappingContext<AutoMapperContratConfig> _mappingContext = null;
        public ServiceContratBase(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperContratConfig>(SocieteCode);
        }
        //Recuperer le chemin du dossier contenant les modeles des contrats
        public string GetPhysicalCheminAccesModeleContrat()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strCheminModele = _context.parametres_systeme.Where(m => m.PASY_NOM_DONN == CST_Systeme.STI_CHEMIN_ACCES_MODELE_CONTRAT).FirstOrDefault().PASY_DONN.ToString();
                // SST 31/03/2018 Ajouter le suffixe _Web car 
                // les modèles convertis sont sous Modeles_Web
                return strCheminModele.ToLower().Replace("modeles", "modeles_web");
            }
        }
        public string GetPhysicalCheminAccesModeleContrat(VMModele_Contrat modele)
        {
            string strRootCheminModele = GetPhysicalCheminAccesModeleContrat();
            return Path.Combine(strRootCheminModele, modele?.METI_CODE, modele?.SEAC_CODE, modele?.MOCO_NOM_WEB);
        }
        public string GetVirtualCheminAccesModeleContrat()
        {
            string strCheminModele = ConfigurationManager.AppSettings["URL_ACCES_MODELE_CONTRAT"];
            return strCheminModele;
        }

        public string GetVirtualCheminAccesModeleContrat(VMModele_Contrat modele)
        {
            string strRootCheminModele = GetVirtualCheminAccesModeleContrat();
            return Path.Combine(strRootCheminModele, modele?.METI_CODE, modele?.SEAC_CODE).Replace("\\", "/");
        }

        public string UserTempPath
        {
            get
            {
                //Recuperer le chemin du dossier temporaire pour stocker le nouveau fichier temporaire où on unira le modele et l'annexe
                string folderTempPath = Path.Combine(ConfigTools.GetSetting("TempFolder"), CurrentUser.UserLogin);
                if (Directory.Exists(folderTempPath) == false)
                {
                    Directory.CreateDirectory(folderTempPath);
                }
                return folderTempPath;
            }
        }
        /// <summary>
        /// Copie un fichier vers temp avec horodatage (timestamp)
        /// et renvoie le path complet du fichier temporaire
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public string CopyFileToTempPath(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            //Recuperer le chemin du fichier temporaire
            string FichModelTempPath = Path.Combine(UserTempPath, $"{DateTools.GetTimeSpan()}_{fileName}");
            // ' copie du fichier word modele de base en local
            File.Copy(filePath, FichModelTempPath, true);
            return FichModelTempPath;

        }

        //Recuperer le chemin du dossier où on stocke les contrats des talents
        public string GetCheminAccesContrat(bool virtualPath = false)
        {
            string strCheminContrat = string.Empty;
            string cheminAccesContrat = string.Empty;
            using (EFDbContext _context = new EFDbContext())
            {
                if (virtualPath)
                    cheminAccesContrat = ConfigurationManager.AppSettings["URL_ACCES_CONTRAT"];
                else
                    cheminAccesContrat = _context.parametres_systeme.Where(m => m.PASY_NOM_DONN == CST_Systeme.STI_CHEMIN_ACCES_CONTRAT).FirstOrDefault().PASY_DONN.ToString();

                strCheminContrat = Path.Combine(cheminAccesContrat, CurrentSociete.SOCI_LIBE);
            }
            return strCheminContrat;
        }
    }
}
