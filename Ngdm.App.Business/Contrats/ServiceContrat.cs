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
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Talents;
using System.IO;
using System.Web;
using System.Configuration;
using Ngdm.App.ViewModels.Fusion;
using Ngdm.App.Enums.Core;
using Ngdm.App.Tools;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.TabRef;
using Ngdm.App.OpenXmlTools;

namespace Ngdm.App.Business.Contrats
{
    public class ServiceContrat : ServiceContratBase
    {
        MappingContext<AutoMapperContratConfig> _mappingContext = null;

        public ServiceContrat(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperContratConfig>(SocieteCode);
        }

        public VMContrat GetContrat(decimal idAffaire, string typeDoc)
        {
            /*= cContrat.UnContrat(tSociete.Code, frmDossier.txtAffaId, cboRef.BoundText)*/
            using (EFDbContext _context = new EFDbContext())
            {
                Contrat model = _context.Contrat.FirstOrDefault(t => t.AFFA_ID == idAffaire && t.COTY_CODE == typeDoc && t.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    return _mappingContext.GetViewModel<Contrat, VMContrat>(model);
                }
                return null;
            }

        }

        public List<VMContrat> Liste(VMSearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                List<VMContrat> lstViewModel = new List<VMContrat>();
                strSQLSelect.AppendLine(" SELECT COTY_LIBE, STTU_LIBE , COTR_DATE_RETO,COTR_DATE_DOCU, COTR_REDA , ");
                strSQLSelect.AppendLine("  COTR_DATE_NUME, COTR_ACCE , COTR_OPER_CODE,");
                strSQLSelect.AppendLine("  COTR_DATE_CREA, COTR_DATE_MODI, Modele_Contrat.MOCO_ID , COTR_NOM_FICH, ");
                strSQLSelect.AppendLine("  COTR_ANN1 , COTR_ANN2 , COTR_ANN3, ");
                strSQLSelect.AppendLine("  Contrat.COTY_CODE, Contrat.STTU_CODE, COTR_COMM, Contrat.AFFA_ID, ");
                strSQLSelect.AppendLine("  Contrat.SOCI_CODE, ");
                strSQLSelect.AppendLine("  Contrat.METI_CODE, Contrat.SEAC_CODE, COTR_TALE_CODE,COTR_DATE_CLAS,COTR_DESC ,COTR_ID,Affaire.TALE_ID ");
                strSQLSelect.AppendLine(" ,Modele_Contrat.MOCO_NOM ");
                strSQLFrom.AppendLine("  FROM Contrat ");
                strSQLFrom.AppendLine("  LEFT JOIN  Affaire on Affaire.AFFA_ID = Contrat.AFFA_ID and Affaire.SOCI_CODE=Contrat.SOCI_CODE");
                strSQLFrom.AppendLine("  LEFT OUTER JOIN  Type_Contrat on Contrat.COTY_CODE = Type_Contrat.COTY_CODE");
                strSQLFrom.AppendLine("  LEFT OUTER JOIN  Statut_Contrat on Contrat.STTU_CODE=Statut_Contrat.STTU_CODE");
                strSQLFrom.AppendLine(" LEFT JOIN Modele_Contrat ON Contrat.MOCO_ID = Modele_Contrat.MOCO_ID ");
                strSQLWhere.AppendLine($"  and Contrat.SOCI_CODE = '{SocieteCode}'");

                if (!string.IsNullOrEmpty(critere.CritereFiltre))
                    strSQLWhere.AppendLine($"AND {critere.CritereFiltre} ");
                if (critere.CritereItemId != null)
                    strSQLWhere.AppendLine($" AND Contrat.AFFA_ID={critere.CritereItemId} ");

                strSQLSort.AppendLine($" ORDER BY COTY_LIBE ASC");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMContrat>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public VMContrat SaveContrat(VMContrat item)
        {
            ServiceModeleContrat _serviceModeleContrat = new ServiceModeleContrat(CurrentUser);
            ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        //préparer les annexe pour les utiliser dans GenererContrat
                        List<VMModele_Contrat> lstAnnexes = GetInfoAnnexe(item);
                        if (item.COTR_REDA == CST_Mandats.STI_CONTRAT_EXTERNE_LIB
                          && string.IsNullOrEmpty(item.cheminFichierLocal) == false)
                        {
                            // TO DO : ne pas oublier de vider les annexes 
                            // ValeurModele(szValeur, "", "", "", "", "")
                            ValeurModele(item);
                        }
                        Contrat model = null;
                        if (item.COTR_ID == 0)
                        {
                            model = GetModelForInsert<VMContrat, Contrat>(_context, item);
                            model.COTR_DATE_CREA = DateTime.Now;
                            #region Ajout
                            /* Result = Ajout
                ' création du document Word
                If Result Then
                    Result = GenererContrat
                    If Not Result Then
                        'il faut suprimer le nouveau contrat qu'on vient de le creer
                        Call cContrat.SuppressionContrat(szMotCleTalent, txtNomFichier.Text, cboTypeContrat.BoundText, szIdAffaire)
                    End If
                End If*/
                            #endregion
                            bool Result = GenererContrat(item);
                            //MCA : ajouter la deuxéme condition car 
                            // dans generer contrat la partie else de
                            // cette condition est faite coté client avec sst 
                            // dans viewmodelAffaireContrats : success du save 

                            // 'il faut suprimer le nouveau contrat qu'on vient de le creer
                            if (!Result && !(item.COTR_REDA == CST_Mandats.STI_CONTRAT_EXTERNE_LIB
                                  || item.COTY_CODE == CST_Contrats.STI_TYPE_CONTRAT_RESUME
                                  || item.COTY_CODE == CST_Contrats.STI_TYPE_CONTRAT_CONTRAT_NUMERISE))
                                SuppressionContrat(_context, item);
                        }
                        else
                        {
                            model = GetModelForUpdate<VMContrat, Contrat>(_context, item, i => i.COTR_ID == item.COTR_ID);
                        }
                        model.COTR_DATE_MODI = DateTime.Now;
                        model.COTR_OPER_CODE = CurrentUser.UserLogin;
                        VMModele_Contrat modeleContrat = _serviceModeleContrat.GetModelContrat(item.MOCO_ID.GetDecimalValue());
                        model.METI_CODE = modeleContrat?.METI_CODE;
                        model.SEAC_CODE = modeleContrat?.SEAC_CODE;
                        model.COTR_TALE_CODE = _serviceTalent.GetTalent(item.TALE_ID.GetDecimalValue()).TALE_CODE;

                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();

                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de AGEN_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Contrat, VMContrat>(model, item);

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
        /// <summary>
        /// vu avec sst 02/04/2018
        /// Mail : L’opérateur a la possibilité d’envoyer directement des contrats par mail depuis la GDM.
        ///Il lui suffit de sélectionner les documents dans la liste des contrats puis de cliquer sur le bouton mail.
        /// L’application demande si l’opérateur veut envoyer d’autres documents rattachés à une autre affaire.
        /// </summary>
        /// <param name="lstIds"></param>
        public void SendMailContrat(string[] lstIds)
        {
            ServiceMandat _serviceMandat = new ServiceMandat(CurrentUser);
            VMContrat item;
            List<string> pAttachment = new List<string>();
            string szCheminMail = "";
            //préparer la piéce jointe 
            foreach (string idContrat in lstIds)
            {
                item = GetContrat(idContrat.GetDecimalValue());
                szCheminMail = _serviceMandat.FolderTalentMandatPath(item.COTR_TALE_CODE, item.COTR_NOM_FICH);
                pAttachment.Add(szCheminMail);
            }
#if DEBUG
            string dest = "chaabane.marwa@neoconcept.tn";
#else
            string dest = CurrentUser.UserEmail;
#endif
            SmtpTools _smtpTools = new SmtpTools();
            SmtpTools.SendMail(dest, "", "Contrats", null, null, pAttachment);
        }

        public VMContrat GetContrat(decimal idContart)
        {

            using (EFDbContext _context = new EFDbContext())
            {
                Contrat model = _context.Contrat.FirstOrDefault(t => t.COTR_ID == idContart);
                if (model != null)
                {
                    return _mappingContext.GetViewModel<Contrat, VMContrat>(model);
                }
                return null;
            }
        }

        /// <summary>
        /// Not Finished yet.
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="item"></param>
        public void SuppressionContrat(EFDbContext _context, VMContrat item)
        {
            if (!string.IsNullOrEmpty(item.COTY_CODE))
            {
                string strSQL = $"DELETE FROM Contrat WHERE COTY_CODE='{item.COTY_CODE}' "
                   + $" and AFFA_ID={item.AFFA_ID} and soci_code='{SocieteCode}'";
                _context.Database.ExecuteSqlCommand(strSQL);
            }
            #region
            /*  CheminFic = CheminContrat(CodeTalent, NomFichier)
    ' suppression du contrat
    If Not IsNull(TypeContrat) Then
        strSQL = "DELETE FROM Contrat WHERE COTY_CODE='" & TypeContrat & "' and AFFA_ID=" _
                  & IdAffaire & " and soci_code='" & gCodeSociete & "'"
        cn.Execute strSQL
    End If
    ' ajoute l'extension .old au fchier word et l'envoi dans dans un dossier du suppression
    If fso.FileExists(CheminFic) Then
        Set fic = fso.GetFile(CheminFic)
        If fso.FileExists(CheminFic & ".old") Then Call fso.DeleteFile(CheminFic & ".old", True)
        fic.Name = fic.Name & ".old"
        Call fso.CopyFile(CheminFic & ".old", strCheminContratSupp & "\" & NomFichier & ".old", True)
        Call fso.DeleteFile(CheminFic & ".old", True)
    End If*/
            #endregion
        }
        /// <summary>
        /// version sans context en parametre
        /// </summary>
        /// <param name="item"></param>
        public void SuppressionContrat(VMContrat item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                if (!string.IsNullOrEmpty(item.COTY_CODE))
                {
                    string strSQL = $"DELETE FROM Contrat WHERE COTY_CODE='{item.COTY_CODE}' "
                       + $" and AFFA_ID={item.AFFA_ID} and soci_code='{SocieteCode}'";
                    _context.Database.ExecuteSqlCommand(strSQL);
                }
            }
            #region
            /*  CheminFic = CheminContrat(CodeTalent, NomFichier)
    ' suppression du contrat
    If Not IsNull(TypeContrat) Then
        strSQL = "DELETE FROM Contrat WHERE COTY_CODE='" & TypeContrat & "' and AFFA_ID=" _
                  & IdAffaire & " and soci_code='" & gCodeSociete & "'"
        cn.Execute strSQL
    End If
    ' ajoute l'extension .old au fchier word et l'envoi dans dans un dossier du suppression
    If fso.FileExists(CheminFic) Then
        Set fic = fso.GetFile(CheminFic)
        If fso.FileExists(CheminFic & ".old") Then Call fso.DeleteFile(CheminFic & ".old", True)
        fic.Name = fic.Name & ".old"
        Call fso.CopyFile(CheminFic & ".old", strCheminContratSupp & "\" & NomFichier & ".old", True)
        Call fso.DeleteFile(CheminFic & ".old", True)
    End If*/
            #endregion
        }
        public bool GenererContrat(VMContrat item)
        {
            #region
            /*        'Recupere le dossier temporaire
    Set objDossier = objFSO.GetSpecialFolder(TemporaryFolder)

    ' chemin du modele
    strFicModele = cContrat.CheminModele(szMetier, szSecteur, txtModele.Text)
    strFicTemp = objDossier.Path & "\" & txtNomFichier.Text
    strFicFusion = objDossier.Path & "\" & STI_CONTRAT_FIC_FUSION_DONNEES
    strFicContrat = cContrat.CheminContrat(szMotCleTalent, txtNomFichier.Text)

    'chemin des annexes
    If szIdAnnexe1 <> "" Then
        strFicAnnexe1 = cContrat.CheminModele(szMetAnnexe1, szSectAnnexe1, szNomAnnexe1)
        strFicModele = Left(strFicModele, Len(strFicModele) - 9) ' on separe le mot Annexe
        'verifie l'existence du fichier modele
        If Not ExistFichier(strFicAnnexe1) Then
            GoTo Gestion_fin
        End If
    Else
        strFicAnnexe1 = ""
    End If

    If szIdAnnexe2 <> "" Then
        strFicAnnexe2 = cContrat.CheminModele(szMetAnnexe2, szSectAnnexe2, szNomAnnexe2)
        'verifie l'existence du fichier modele
        If Not ExistFichier(strFicAnnexe2) Then
            GoTo Gestion_fin
        End If
    Else
        strFicAnnexe2 = ""
    End If

    If szIdAnnexe3 <> "" Then
        strFicAnnexe3 = cContrat.CheminModele(szMetAnnexe3, szSectAnnexe3, szNomAnnexe3)
        'verifie l'existence du fichier modele
        If Not ExistFichier(strFicAnnexe3) Then
            GoTo Gestion_fin
        End If
    Else
        strFicAnnexe3 = ""
    End If

    'verifie l'existence du fichier modele
    If Not ExistFichier(strFicModele) Then
        GoTo Gestion_fin
    End If


    ' copie du fichier word modele de base en local
    Call objFSO.CopyFile(strFicModele, strFicTemp, True)
    Call objFSO.CopyFile(objFSO.GetFolder(cContrat.CheminModele) & "\" & STI_CONTRAT_FIC_FUSION, objDossier.Path & "\" & STI_CONTRAT_FIC_FUSION, True)

    Call cContrat.CreationChampsDeFusion(szIdAffaire, CodeSociete)

    If FaireFusion(strFicTemp, strFicFusion, strFicContrat, _
                    strFicAnnexe1, strFicAnnexe2, strFicAnnexe3) Then
        ' visu du document généré
        Set wrdVisu = CreateObject("Word.Application")
        wrdVisu.Visible = True
        Set doc = wrdVisu.Documents.Open(strFicContrat, False, False, False)
        wrdVisu.Left = 0
        wrdVisu.Top = 0
        'wrdVisu.ActiveWindow.WindowState = wdWindowStateMaximize
        ' modification VSS 03/07/2002
        wrdVisu.WindowState = wdWindowStateMaximize
    End If
else            If optContrat(1).Value = True And txtCheminFichierLocal <> "" Then

          If objFSO.FolderExists(cContrat.CheminContrat(szMotCleTalent)) = False Then

              objFSO.CreateFolder(cContrat.CheminContrat(szMotCleTalent))

          End If

          strFicContrat = cContrat.CheminContrat(szMotCleTalent, txtNomFichier.Text)

          Call objFSO.CopyFile(txtCheminFichierLocal, strFicContrat, True)

      End If
      End If*/
            #endregion
            bool genererContrat = false;
            string strFicModele = null;
            string folderSourcePath = null;
            string strFicContrat = null;
            string strFicAnnexe1 = null;
            string strFicAnnexe2 = null;
            string strFicAnnexe3 = null;
            string fichModelAnnexe2Path = null;
            string fichModelAnnexe3Path = null;
            Modele_Contrat modele_Contrat = null;
            ServiceMandat _serviceMandat = new ServiceMandat(CurrentUser);
            ServiceAffaire _serviceAffaire = new ServiceAffaire(CurrentUser);
            List<VMModele_Contrat> lstAnnexes = GetInfoAnnexe(item);
            VMAffaire tAffaire = _serviceAffaire.GetAffaire(item.AFFA_ID);
            //recup code du talent
            string codeTalent = _serviceMandat.GetCodeClient(tAffaire.TALE_ID.GetDecimalValue());
            //Recuperer le chemin du dossier talent 
            string folderTalentPath = _serviceMandat.FolderTalentMandatPath(codeTalent, null);
            //Recuperer la chaine url du document contrat du talent
            folderSourcePath = GetPhysicalCheminAccesModeleContrat();
            using (EFDbContext _context = new EFDbContext())
            {    //    ' on génère un contrat word si on n'a pas un résume ou si c'est en interne*
                if (!(item.COTR_REDA == CST_Mandats.STI_CONTRAT_EXTERNE_LIB
                || item.COTY_CODE == CST_Contrats.STI_TYPE_CONTRAT_RESUME
                  || item.COTY_CODE == CST_Contrats.STI_TYPE_CONTRAT_CONTRAT_NUMERISE))
                {
                    modele_Contrat = _context.Modele_Contrat.Where(m => m.MOCO_ID == item.MOCO_ID)?.FirstOrDefault();
                    VMModele_Contrat vmModele = _mappingContext.GetViewModel<Modele_Contrat, VMModele_Contrat>(modele_Contrat);
                    //    ' chemin du modele
                    strFicModele = GetPhysicalCheminAccesModeleContrat(vmModele);
                    //recupérer le dossier 
                    strFicContrat = _serviceMandat.FolderTalentMandatPath(codeTalent, item.COTR_NOM_FICH);

                    if (Directory.Exists(folderSourcePath))
                    {
                        VMSearchCritere critere = new VMSearchCritere()
                        {
                            CritereItemId = item.AFFA_ID
                        };

                        ServiceFusion _serviceFusion = new ServiceFusion(CurrentUser);
                        SchemaFusion schemaFusion = _serviceFusion.CreationChampsDeFusion_Contrat(critere, item);
                        //voir avec sst
                        /*FaireFusion(strFicTemp, strFicFusion, strFicContrat, _
                        strFicAnnexe1, strFicAnnexe2, strFicAnnexe3)*/

                        if (!Directory.Exists(folderTalentPath))
                        {
                            Directory.CreateDirectory(folderTalentPath);
                        }
                        //'verifie l'existence du fichier modele
                        if (File.Exists(strFicModele))
                        {
                            // copie du fichier word modele de base en local
                            // SST : 31/03/2018
                            // remplacer DocXTools.FusionDocument par MailMerge
                            //YTR:creation et sauvegarde du merge des document à partir du modèle principale                        
                            //et l'annexe1 dans un fichier temporaire "FichModelTempPath" contenant dejà le modele principale
                            //Seulement si un annexe existe
                            if (item.COTR_ANN1 != null)
                            {
                                strFicAnnexe1 = GetcheminAnnexes(item.COTR_ANN1.GetDecimalValue());
                                if (File.Exists(strFicAnnexe1))
                                {
                                    //Recuperer le chemin du dossier temporaire pour stocker le nouveau fichier temporaire où on unira le modele et l'annexe
                                    string folderTempPath = UserTempPath;

                                    // Copier / Recuperer le chemin du fichier temporaire
                                    string FichModelTempPath = CopyFileToTempPath(strFicModele);

                                    // Copier / Recuperer  le chemin du fichier temporaire
                                    string fichModelAnnexe1Path = CopyFileToTempPath(strFicAnnexe1);

                                    if (item.COTR_ANN2 != null)
                                    {
                                        strFicAnnexe2 = GetcheminAnnexes(item.COTR_ANN2.GetDecimalValue());
                                        if (File.Exists(strFicAnnexe2))
                                            fichModelAnnexe2Path = CopyFileToTempPath(strFicAnnexe2);
                                    }

                                    if (item.COTR_ANN3 != null)
                                    {
                                        strFicAnnexe3 = GetcheminAnnexes(item.COTR_ANN3.GetDecimalValue());
                                        if (File.Exists(strFicAnnexe3))
                                            fichModelAnnexe3Path = CopyFileToTempPath(strFicAnnexe3);
                                    }
                                    // Fichier résultat de l'union
                                    string unionFile = Path.Combine(folderTempPath, $"{DateTools.GetTimeSpan()}_UNION_{vmModele.MOCO_NOM_WEB}");

                                    bool resultatUnion = NeoOpenXmlUtils.UnionDocumentsPowerBuilder(unionFile, FichModelTempPath, fichModelAnnexe1Path, fichModelAnnexe2Path, fichModelAnnexe3Path);
                                    if (strFicAnnexe1 != null && resultatUnion)
                                    {
                                        // Fusion des champs dans le fichier talent à partir du fichier temporaire contenant les modele mergés
                                        genererContrat = NeoOpenXmlUtils.MailMergeDoc(schemaFusion.ToDictionnary(), unionFile, strFicContrat);

                                        // delete temps files      
                                        File.Delete(FichModelTempPath);
                                        File.Delete(fichModelAnnexe1Path);
                                        if (strFicAnnexe2 != null)
                                            File.Delete(fichModelAnnexe2Path);
                                        if (strFicAnnexe3 != null)
                                            File.Delete(fichModelAnnexe3Path);
                                        File.Delete(unionFile);
                                    }
                                    else
                                        genererContrat = false;
                                }
                                else
                                {
                                    genererContrat = false;
                                }

                            }
                            else
                            {    //Sinon  Fusion des champs depuis le modele principale dans le fichier talent 
                                genererContrat = NeoOpenXmlUtils.MailMergeDoc(schemaFusion.ToDictionnary(), strFicModele, strFicContrat);
                            }
                        }
                    }
                }
            }
            return genererContrat;
        }

        private string GetcheminAnnexes(decimal IdAnnexe)
        {
            string strFicAnnexe = "";
            ServiceModeleContrat _serviceModeleContrat = new ServiceModeleContrat(CurrentUser);
            ServiceMandat _serviceMandat = new ServiceMandat(CurrentUser);
            VMModele_Contrat _vmModelContratAnnexe = _serviceModeleContrat.GetModelContrat(IdAnnexe);
            //'chemin des annexes
            strFicAnnexe = GetPhysicalCheminAccesModeleContrat(_vmModelContratAnnexe);
            return strFicAnnexe;
        }

        private List<VMModele_Contrat> GetInfoAnnexe(VMContrat item)
        {
            List<VMModele_Contrat> lstViewModel = new List<VMModele_Contrat>();
            if (item.COTR_ANN1 != null)
            {
                string strSQL = "SELECT MOCO_ID ,MOCO_NOM  , METI_CODE , SEAC_CODE  "
                    + " FROM Modele_Contrat "
                    + $" Where MOCO_ID = {item.COTR_ANN1} ";

                if (item.COTR_ANN2 != null)
                {
                    strSQL += $"  OR MOCO_ID = {item.COTR_ANN2} ";
                }
                if (item.COTR_ANN3 != null)
                {
                    strSQL += $"  OR MOCO_ID = {item.COTR_ANN3} ";
                }

                using (EFDbContext _context = new EFDbContext())
                {
                    lstViewModel = _context.Database.SqlQuery<VMModele_Contrat>(strSQL).ToList();

                }
            }
            return lstViewModel;
        }

        public VMContrat ValeurModele(VMContrat contratAffaire)
        {
            ServiceAffaire _serviceAffaire = new ServiceAffaire(CurrentUser);
            ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
            VMAffaire tAffaire = _serviceAffaire.GetAffaire(contratAffaire.AFFA_ID);
            VMTalent tTalent = _serviceTalent.GetTalent(tAffaire.TALE_ID.GetDecimalValue());
            string strNomFichier = "";
            if (string.IsNullOrEmpty("" + tTalent.TALE_PSEU_PREN) == false)
                strNomFichier = "" + tTalent.TALE_PSEU_PREN[0];
            if (string.IsNullOrEmpty("" + tTalent.TALE_PSEU_NOM) == false)
                strNomFichier += "" + tTalent.TALE_PSEU_NOM[0] + "-";
            /*
              If Not IsNull(Valeur) Then szIdModele = Valeur Else szIdModele = ""
      If Not IsNull(Annexe1) Then szIdAnnexe1 = Annexe1 Else szIdAnnexe1 = ""
      If Not IsNull(Annexe2) Then szIdAnnexe2 = Annexe2 Else szIdAnnexe2 = ""
      If Not IsNull(Annexe3) Then szIdAnnexe3 = Annexe3 Else szIdAnnexe3 = ""
      If Not IsNull(ValSecteur) Then szSecteur = ValSecteur Else szSecteur = ""
      If Not IsNull(ValMetier) Then szMetier = ValMetier Else szMetier = ""
               */

            contratAffaire.COTY_LIBE = GetTypeContrat(contratAffaire.COTY_CODE)?.COTY_LIBE;

            strNomFichier += contratAffaire.AFFA_ID.ToString().Substring(0, 4) + "-"
                            + contratAffaire.AFFA_ID.ToString().Substring(4, 2) + "-"
                            //todo
                            + contratAffaire.AFFA_ID.ToString().Substring(6, (contratAffaire.AFFA_ID.ToString().Length - 6)) + "-"
                            + contratAffaire.COTY_LIBE;

            string szExt = (contratAffaire.COTR_REDA == CST_Mandats.STI_CONTRAT_EXTERNE_LIB) ? "Ext" : "";
            strNomFichier += szExt + ".docx";
            contratAffaire.COTR_NOM_FICH = strNomFichier;
            contratAffaire = AfficheModele(contratAffaire);
            return contratAffaire;
        }

        private VMContrat AfficheModele(VMContrat contratAffaire)
        {
            if (contratAffaire.MOCO_ID != null)
            {
                VMModele_Contrat unModele = DetailModele(contratAffaire.MOCO_ID);

                contratAffaire.MOCO_NOM = (contratAffaire.COTR_ANN1 != null) ? unModele.MOCO_NOM + " & Annexes" : unModele.MOCO_NOM;
            }
            return contratAffaire;
        }

        public VMModele_Contrat DetailModele(decimal? idModele)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Modele_Contrat model = _context.Modele_Contrat.FirstOrDefault(t => t.MOCO_ID == idModele);
                if (model != null)
                {
                    return _mappingContext.GetViewModel<Modele_Contrat, VMModele_Contrat>(model);
                }
                return null;
            }
        }

        public VMType_Contrat GetTypeContrat(string typeDoc)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Type_Contrat model = _context.Type_Contrat.FirstOrDefault(t => t.COTY_CODE == typeDoc);
                if (model != null)
                {
                    return _mappingContext.GetViewModel<Type_Contrat, VMType_Contrat>(model);
                }
                return null;
            }

        }

        /*Public Function recListeContrats(ByVal strSociete As String, _
                                Optional ByVal strFiltre As String = "", _
                                Optional ByVal strCritere As String = "", _
                                Optional ByVal strTri As String = "Creation", _
                                Optional ByVal strSens As String = "ASC", _
                                Optional ByVal IdContractant As String = "", _
                                Optional ByVal idAffaire As String = "", _
                                Optional ByVal ListeDesContrats As String = "" _
                                ) As ADODB.Recordset
         ListeContrats
           StringBuilder strSQLSelect = new StringBuilder();




            If ListeDesContrats <> "" Then
                 strSQL = strSQL & "AND " & ListeDesContrats
            End If
            If Not idAffaire = "" Then strSQL = strSQL & " AND AFFA_ID=" & idAffaire

            strSQL = strSQL & " ORDER BY " & strTri & " " & strSens
      string sqlDb = $" {strSQLSelect.ToString()} "
                listViewModel = _context.Database.SqlQuery<VMContrat>(sqlDb).ToList();

                return listViewModel;
         */


        /// <summary>
        /// 
        /// </summary>
        /// <param name="idAffaire"></param>
        /// <param name="typeDocument"></param>
        public void SupprimeDateClassDateNume(decimal? idAffaire, string typeDocument)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "UPDATE Contrat SET COTR_DATE_CLAS = NULL, COTR_DATE_NUME= NULL ";
                strSQL += $" WHERE AFFA_ID='{idAffaire}' AND COTY_CODE='{typeDocument}' AND SOCI_CODE ='{SocieteCode}'";
                _context.Database.ExecuteSqlCommand(strSQL);
            }
        }
        public VMContrat FindDocAttachedToContrat(VMDocument_Archive item)
        {
            VMContrat vmContrat = GetContrat(item.DOSS_AFFA_ID.GetDecimalValue(), item.COTY_CODE);
            if (vmContrat != null)
                vmContrat.isDocAttachedTpContrat = vmContrat.AFFA_ID != 0 && !string.IsNullOrEmpty(vmContrat.COTR_NOM_FICH);
            return vmContrat;
        }

        /// <summary>
        /// Aprés numérisation , mettre à jour la date num du contrat
        /// </summary>
        /// <param name="idAffaire"></param>
        /// <param name="typeDocument"></param>
        /// <returns></returns>
        public void MiseContratGdm(VMDocument_Archive item)
        {
            //Call cCindoc.MiseContratGdm(frmListeDocuments.cboRef.BoundText, frmDossier.txtAffaId, Date)
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " UPDATE Contrat  ";
                ChaineSQL += $" SET COTR_DATE_NUME ={DateTime.Today.ToSqlValue()}";
                ChaineSQL += $" WHERE AFFA_ID = '{item.DOSS_AFFA_ID}'";
                ChaineSQL += $" AND COTY_CODE = '{item.COTY_CODE}'";
                ChaineSQL += $" AND SOCI_CODE   = '{SocieteCode}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
        }

        public void MiseContratGdmClassement(EFDbContext _context, VMDocument_Archive item)
        {

            #region
            /* 
    Dim i As Integer
    i = 0
    If AncientypeDocument <> "" Then
        SQL = "UPDATE Contrat SET COTY_CODE ='" & tDocument.typeDocument & "'," & _
                                " COTR_DESC ='" & TesteQuotePourRequete(tDocument.Descriptif) & "'," & _
                                " COTR_DATE_CLAS ='" & tDocument.DateClassement & "',"
        If Not IsDate(tDocument.DateNumerisation) Then
            SQL = SQL & " COTR_DATE_NUME = NULL,"
        Else
            SQL = SQL & " COTR_DATE_NUME ='" & tDocument.DateNumerisation & "',"
        End If
        SQL = SQL & " COTR_DATE_DOCU ='" & tDocument.DateDocument & "'," & _
                " COTR_COMM ='" & TesteQuotePourRequete2(tDocument.Commentaire) & "'" & _
                " WHERE AFFA_ID='" & idAffaire & "' AND COTY_CODE='" & AncientypeDocument & "' AND SOCI_CODE ='" & gtSociete.Code & "'"
        cn.Execute SQL, i
    End If
      //MCA : TODO ;
    If i > 0 Then
        'Si une occurrence existe en Gdm
        'Si la date de retour signé est absente dans le contrat Gdm on la renseigne avec la date de classement du document Gda
        SQL = "UPDATE Contrat SET COTR_DATE_RETO ='" & tDocument.DateDocument & "'" & _
        " WHERE AFFA_ID='" & idAffaire & "' AND COTY_CODE='" & tDocument.typeDocument & "' AND SOCI_CODE ='" & gtSociete.Code & "'" & _
        " AND COTR_DATE_RETO is NULL "
        cn.Execute SQL
    Else
        'Si aucune occurrence n'a été mise à jour on doit créer l'occurrence en Gdm
        SQL = "INSERT Contrat (AFFA_ID,COTY_CODE,SOCI_CODE," & _
        "STTU_CODE,COTR_DATE_CLAS,COTR_COMM,COTR_DATE_CREA,COTR_DATE_MODI," & _
        "COTR_OPER_CODE,COTR_DESC,COTR_DATE_DOCU,COTR_DATE_RETO,COTR_REDA,COTR_DATE_NUME) " & _
        "VALUES ('" & idAffaire & "','" & tDocument.typeDocument & "','" & gtSociete.Code & "'," & _
        "'DEF','" & tDocument.DateClassement & "','" & TesteQuotePourRequete2(tDocument.Commentaire) & "','" & Now & "','" & Now & "','" & gOperateur & "'," & _
        "'" & TesteQuotePourRequete(tDocument.Descriptif) & "','" & tDocument.DateDocument & "',"

          'Si un document est classé on renseigne la date de retour signé du contrat Gdm avec la date de classement du contrat Gda
        If IsNull(tDocument.DateClassement) Then
            SQL = SQL & "NULL,'" & STI_CONTRAT_INTERNE_LIB & "',"
        Else
            SQL = SQL & "'" & tDocument.DateClassement & "','" & STI_CONTRAT_INTERNE_LIB & "',"
        End If

        If IsNull(tDocument.DateNumerisation) Then
            SQL = SQL & "NULL)"
        Else
            SQL = SQL & "'" & tDocument.DateNumerisation & "')"
        End If
        cn.Execute SQL
    End If */

            #endregion
            string SQL = "";
            SQL = $"UPDATE Contrat SET COTY_CODE ='{item.COTY_CODE}',";
            // NBA le 12/10/2021 annulation de l'affectation de la descriotion GDA dans le description contrat GdM
            //SQL += $" COTR_DESC ={item.DOAR_DESC.ToSqlValue()},";
            SQL += $" COTR_DATE_CLAS ={item.DOAR_DATE_CLASS.ToSqlValue()},";
            //  MCA : 16/01/2018 => voir avec sst
            //  TesteQuotePourRequete(tDocument.Descriptif)
            //If Not IsDate(tDocument.DateNumerisation) Then
            //    SQL = SQL & " COTR_DATE_NUME = NULL,"
            //Else
            SQL += $" COTR_DATE_NUME ={item.DOAR_DATE_NUME.ToSqlValue()},"; // MCA :.ToSqlDate() => null retourne "null" => exception!
            SQL += $" COTR_DATE_DOCU ={item.DOAR_DATE_DOCU.ToSqlValue()},";
            SQL += $" COTR_COMM ={item.DOAR_COMM.ToSqlValue()}";
            SQL += $" WHERE AFFA_ID='{item.DOSS_AFFA_ID}' AND COTY_CODE='{item.COTY_CODE}' AND SOCI_CODE ='{SocieteCode}'";
            int nbrUpdate = _context.Database.ExecuteSqlCommand(SQL);
            SQL = "";
            if (nbrUpdate > 0)
            { //Si une occurrence existe en Gdm
              //Si la date de retour signé est absente dans le contrat Gdm on la renseigne avec la date de classement du document Gda
                SQL += $"UPDATE Contrat SET COTR_DATE_RETO ={item.DOAR_DATE_DOCU.ToSqlValue()}";
                SQL += $" WHERE AFFA_ID={item.DOSS_AFFA_ID} AND COTY_CODE='{item.COTY_CODE}' AND SOCI_CODE ='{SocieteCode}'";
                SQL += " AND COTR_DATE_RETO is NULL ";
                _context.Database.ExecuteSqlCommand(SQL);
            }
            else
            {
                SQL = "";
                //Si aucune occurrence n'a été mise à jour on doit créer l'occurrence en Gdm
                SQL += $"INSERT Contrat (AFFA_ID,COTY_CODE,SOCI_CODE,";
                SQL += $"STTU_CODE,COTR_DATE_CLAS,COTR_COMM,COTR_DATE_CREA,COTR_DATE_MODI,";
                SQL += $"COTR_OPER_CODE,COTR_DESC,COTR_DATE_DOCU,COTR_DATE_RETO,COTR_REDA,COTR_DATE_NUME) ";
                SQL += $"VALUES ('{item.DOSS_AFFA_ID}','{item.COTY_CODE}','{SocieteCode}',";
                SQL += $"'DEF',{item.DOAR_DATE_CLASS.ToSqlValue()},{item.DOAR_COMM.ToSqlValue()},{DateTime.Today.ToSqlValue()},";
                SQL += $"{DateTime.Today.ToSqlValue()},'{CurrentUser.UserLogin}',";
                SQL += $"{item.DOAR_DESC.ToSqlValue()},{item.DOAR_DATE_DOCU.ToSqlValue()},";


                // //Si un document est classé on renseigne la date de retour signé du contrat Gdm avec la date de classement du contrat Gda
                if (item.DOAR_DATE_CLASS == null)
                    SQL += $" NULL,'{CST_Mandats.STI_CONTRAT_INTERNE_LIB}',";
                else
                    SQL += $"{item.DOAR_DATE_CLASS.ToSqlValue()},'{CST_Mandats.STI_CONTRAT_INTERNE_LIB}',";


                if (item.DOAR_DATE_NUME == null)
                    SQL += "  NULL)";
                else
                    SQL += $"{item.DOAR_DATE_NUME.ToSqlValue()})";

                _context.Database.ExecuteSqlCommand(SQL);
            }
        }
        /// <summary>
        /// Ajout de type_contrat depuis la combo type document
        /// ecran : Affaire -> contrat
        /// ou : GDA : Doss Affaire -> document -> btn classer
        /// </summary>
        /// <param name="typeCtrLibe"></param>
        /// <returns></returns>
        public VMType_Contrat AjoutTypeContrat(string typeCtrLibe)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                VMType_Contrat viewModel = new VMType_Contrat();
                decimal maxCodeSaisieManual = 0;
                List<Type_Contrat> lstModel = _context.Type_Contrat.Where(a => a.COTY_OPER_CODE == "SYS").ToList();
                if (lstModel != null)
                {
                    // find max des coty_code pour l'incrémnter
                    string cotyMAx = lstModel.Max(a => a.COTY_CODE);
                    maxCodeSaisieManual = cotyMAx.GetDecimalValue();
                    maxCodeSaisieManual++;
                }
                //COTY_CODE sous FOrme "###"
                viewModel.COTY_CODE = maxCodeSaisieManual.ToString().CompleteSaisie(3);
                viewModel.COTY_LIBE = typeCtrLibe;
                Type_Contrat model = null;

                model = GetModelForInsert<VMType_Contrat, Type_Contrat>(_context, viewModel);
                //SYS ==> ajout des contrat à partir du combo (pour différentier les ajout manuelle)
                model.COTY_OPER_CODE = "SYS";
                model.COTY_DATE_CREA = DateTime.Now;
                model.COTY_DATE_MODI = DateTime.Now;
                // Sauvegarde finale dans la base de donnéers
                _context.SaveChanges();
                _mappingContext.SetViewModel<Type_Contrat, VMType_Contrat>(model, viewModel);
                return viewModel;
            }
        }
    }
}
