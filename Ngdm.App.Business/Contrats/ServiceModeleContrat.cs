using Ngdm.App.Business.Base;
using Ngdm.App.Business.Services;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.ViewModels.Search;
using System.Web;
using System.IO;
using Ngdm.App.Tools;

namespace Ngdm.App.Business.Contrats
{
    public class ServiceModeleContrat : ServiceContratBase
    {
        MappingContext<AutoMapperContratConfig> _mappingContext = null;

        public ServiceModeleContrat(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperContratConfig>(SocieteCode);
        }

        public List<VMModele_Contrat> ModeleContrat_Liste(VMSearchCritere critere)
        {

            string typeModel = critere.CritereFiltre;

            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMModele_Contrat> lstViewModel = new List<VMModele_Contrat>();
                strSQLSelect.AppendLine(" SELECT MOCO_NOM , METI_CODE , SEAC_CODE , MOCO_ID, ");
                strSQLSelect.AppendLine(" MOCO_ORIG , MOCO_MAND , MOCO_DATE_CREA , ");
                strSQLSelect.AppendLine(" MOCO_DATE_MODI , MOCO_OPER_CODE ,MOCO_SUPP  ");
                strSQLFrom.AppendLine(" FROM Modele_Contrat ");
                if (typeModel == "Contrat")
                {
                    strSQLSort.AppendLine("  ORDER BY  1 ");
                    strSQLWhere.AppendLine(" AND Substring(MOCO_NOM,1,6) <> 'Mandat' ");
                }
                else
                {
                    if (typeModel == "Mandat")

                    {
                        strSQLSort.AppendLine(" ORDER BY  1 ");
                        strSQLWhere.AppendLine(" AND Substring(MOCO_NOM,1,6) = 'Mandat' ");
                    }
                }
                //If bMandat Then strSQL = strSQL + " and MOCO_MAND='O' "
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMModele_Contrat>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public VMModele_Contrat ModeleContrat_Save(VMModele_Contrat item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        bool renameFile = false;
                        // Set Char(1) Boolean Fields
                        item.MOCO_SUPP = item.MOCO_SUPP_BOOL.ToStrBool();
                        item.MOCO_MAND = item.MOCO_MAND_BOOL.ToStrBool();
                        if (!item.MOCO_NOM.EndsWith(".docx"))
                            item.MOCO_NOM += ".docx";
                        Modele_Contrat model = null;
                        string oldFileName = "";
                        if (item.MOCO_ID == 0)
                        {
                            model = GetModelForInsert<VMModele_Contrat, Modele_Contrat>(_context, item);
                            model.MOCO_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            model = _context.Modele_Contrat.FirstOrDefault(a => a.MOCO_ID == item.MOCO_ID);
                            oldFileName = model.MOCO_NOM;
                            if (oldFileName.Trim() != item.MOCO_NOM.Trim())
                            {
                                renameFile = true;
                            }
                            model = GetModelForUpdate<VMModele_Contrat, Modele_Contrat>(_context, item, model);

                        }
                        model.MOCO_DATE_MODI = DateTime.Now;
                        model.MOCO_OPER_CODE = CurrentUser.UserLogin;

                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();


                        //Recuperer le chemin complet du dossier reseau du modèle
                        string modeleContratPath = CheminModele(item);
                        // fichier modèle nouveau
                        string fullPathModeleNew = Path.Combine(modeleContratPath, item.MOCO_NOM);
                        // Initialisation du fichier
                        if (item.IsNewModeleContrat)
                        {
                            // On crée le document word vierge initial
                            DocXTools.CreateDocument(fullPathModeleNew);
                        }
                        // Renommage du fichier
                        else if (renameFile)
                        {
                            // fichier modèle ancien
                            string fullPathModeleOld = Path.Combine(modeleContratPath, oldFileName);
                            if (File.Exists(fullPathModeleOld))
                            {
                                File.Copy(fullPathModeleOld, fullPathModeleNew, true);
                                File.Delete(fullPathModeleOld);
                            }
                        }
                        // Refresh du ViewModel
                        _mappingContext.SetViewModel<Modele_Contrat, VMModele_Contrat>(model, item);

                        // Refresh existencve de fichier
                        item.FICHIER_MODELE_CONTRAT_EXIST = DocumentModeleContratExiste(item);

                        //Commit de la transaction
                        dbContextTransaction.Commit();
                        return item;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }

            }
        }

        public bool DocumentModeleContratExiste(VMModele_Contrat item)
        {
            string virtualPath = string.Empty;
            //  SST 31/03/2018
            // Trés important, on gère depuis GDM Web que les modèles en OpenXML (.DOCX
            // pas  .DOC) donc le chemin physique du modèle ets extrait à prtir de la propriété 
            // extend MOCO_NOM_WEB et non pas MOCO_NOM
            string physicalPath = GetPhysicalCheminAccesModeleContrat(item);
            bool fileExist = System.IO.File.Exists(physicalPath);
            return fileExist;
        }

        public VMModele_Contrat GetModelContrat(decimal idModelContrat)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Modele_Contrat model = _context.Modele_Contrat.FirstOrDefault(c => c.MOCO_ID == idModelContrat);
                VMModele_Contrat viewModel = _mappingContext.GetViewModel<Modele_Contrat, VMModele_Contrat>(model);
                return viewModel;
            }
        }

        public VMModele_Contrat ModeleContrat_Destroy(VMModele_Contrat item)
        {
            throw new NotImplementedException();
        }

        //recuperer le chemin du fichier modele contrat 
        public string CheminModele(VMModele_Contrat item)
        {
            #region VB6

            #endregion
            string strCheminModele = GetPhysicalCheminAccesModeleContrat();
            // les métiers et secteurs doivent être tous les deux renseignés ou aucun ( ^ represente l'operateur XOR)
            bool paramOk = !(string.IsNullOrEmpty(item.METI_CODE) ^ string.IsNullOrEmpty(item.SEAC_CODE));
            if (paramOk)
            {
                if (!string.IsNullOrEmpty(item.METI_CODE))
                {
                    strCheminModele = Path.Combine(strCheminModele, item.METI_CODE);
                }
                if (!string.IsNullOrEmpty(item.SEAC_CODE))
                {
                    strCheminModele = Path.Combine(strCheminModele, item.SEAC_CODE);
                }
                //'Crée le dossier s'il n'existe pas
                if (!Directory.Exists(strCheminModele))
                {
                    Directory.CreateDirectory(strCheminModele);
                }
                return strCheminModele;
            }
            else
                return null;

        }

        //Remplacer Fichier Reseau par fichier local
        public void RemplaceFichier(HttpPostedFileBase file, VMModele_Contrat item)
        {
            //Recuperer le chemin complet du dossier reseau du modèle
            string modeleContratPath = CheminModele(item);

            // Ancien fichier modèle
            string newModeleFilePath = Path.Combine(modeleContratPath, item.MOCO_NOM);
            if (File.Exists(newModeleFilePath))
            {
                File.Delete(newModeleFilePath);
            }

            file.SaveAs(newModeleFilePath);
        }
    }
}
