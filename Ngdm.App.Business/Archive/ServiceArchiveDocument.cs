using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Messages;
using Ngdm.App.Business.RefEntities;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Business;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Queries;
using Ngdm.App.Enums.Core;
using LinqKit;
using System.Linq.Expressions;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.ViewModels.Base;

namespace Ngdm.App.Business.Oeuvres
{
    public class ServiceArchiveDocument : ServiceBase
    {
        private ServiceArchiveDossier _serviceArchiveDossier = null;
        private MappingContext<AutoMapperArchiveConfig> _mappingContext = null;

        public ServiceArchiveDocument(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperArchiveConfig>(SocieteCode);
            _serviceArchiveDossier = new ServiceArchiveDossier(CurrentUser);
        }
        public List<VMDocument_Archive_Financement> ArchiveFinancement_Document_List(decimal? idOeuvre)
        {
            if (idOeuvre == null || idOeuvre == 0)
                return new List<VMDocument_Archive_Financement>();
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = $" SELECT doc.*, doss.CLASS_ID AS DOAR_CLASS_ID ";
                strSQL += " FROM Document_Archive_Financement doc ";
                strSQL += " LEFT JOIN Dossier_Archive_Financement doss ON doss.OEUVRE_ID = doc.OEUV_ID and doss.SOCI_CODE = doc.SOCI_CODE ";
                strSQL += $" WHERE doc.OEUV_ID = '{idOeuvre}' and doc.SOCI_CODE = '{SocieteCode}'";
                List<VMDocument_Archive_Financement> viewModelList = _context.Database.SqlQuery<VMDocument_Archive_Financement>(strSQL).ToList();
                return viewModelList;
            }
        }

        public VMDocument_Archive_Financement ArchiveFinancement_Document_Save(VMDocument_Archive_Financement document)
        {
            if (document == null)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        Document_Archive_Financement model = null;
                        // Récupérer le dossier archive de financement
                        #region Vb6Code
                        /*
                        Function RecupDocumentArchive()
                            Set cDossierArch = New STIDossierArchive
                            Set cCindoc = New STIgdm.STICindoc
                            Dim Rang As Integer

                            iresult = -1
                            tDossierFinancement = cDossierArch.UnDossierFinancement(IdOeuvre, cboClasseur.BoundText)

                            If ActionArch = tacModificationArch Then
                                tDocument = cDocument.UnDocumentFinancement(IDDocument)
                            End If

                            If tDossierFinancement.IdOeuvre = "" Then
                                Rang = cDossierArch.getMaxDossierFinancementRang(IdOeuvre, STI_ARCHIVE_FINANCEMENT_CODE) + 1 ', cboClasseur.BoundText)
                                remplirDossier
                                tDocument.Rang = Rang
                                tDossierFinancement.Rang = Rang
                                Call cDossierArch.AjoutDossierFinancement(tDossierFinancement)
                            Else
                                remplirDossier
                                If ActionArch = tacModificationArch Then
                                    Call cDossierArch.ModifierDossierFinancement(tDossierFinancement, False)
                                End If
                            End If

                           Set recListeDocuments = cDocument.recListeDocumentArchiveFinancement(CodeSociete, IdOeuvre, tDossierFinancement.Rang)
                            remplirDocument
                            Set cCindoc = Nothing

                        End Function  
                        */
                        #endregion

                        VMDossier_Archive_Financement dossier = _serviceArchiveDossier.UnDossierFinancement(document.OEUV_ID);
                     
                        // Si on n'a encore pas de dossier arh. Financement lié à l'oeuvre
                        if (dossier.DOSS_ID == 0)
                        {
                            // Récupérer le rang à effecter
                            decimal rangDossier = _serviceArchiveDossier.GetNewDossierFinancementRang(document.OEUV_ID, CST_Archives.STI_ARCHIVE_FINANCEMENT_CODE);
                            // Renseigner les propriété du nouvel Dossier archive à insérer dans la base plus loin
                            dossier = _serviceArchiveDossier.RemplirDossier(dossier, document);
                            // Affecter le rang du document 
                            document.DOSS_RANG = rangDossier;
                            // Affecter le rang du dossier
                            dossier.DOSS_RANG = rangDossier;
                        }
                        else // Si on a déjà un dossier arh. Financement lié à l'oeuvre
                        {
                            // Renseigner les propriété du Dossier archive existant à mettre à jour 
                            // la base plus loin
                            dossier = _serviceArchiveDossier.RemplirDossier(dossier, document);
                        }

                        // 1. Sauvegarde du dossier
                        _serviceArchiveDossier.ArchiveFinancement_Dossier_Save(_context, dossier);

                        // 2. Sauvegarde du document
                        if (document.DOAR_ID == 0)
                        {
                            // Si on est en cas de création
                            model = GetModelForInsert<VMDocument_Archive_Financement, Document_Archive_Financement>(_context, document);
                            model.DOAR_DATE_CREA = DateTime.Now;
                            model.DOAR_DATE_MODI = DateTime.Now;
                            model.DOAR_OPER_CODE = CurrentUser.UserLogin;

                            // création de la fiche dans la base Cindoc
                            // SST 31/05/2017*
                            // Voir avec NBA comment interfacer avec Cindoc Web
                            // If iresult <> -1 Then bResult = cCindoc.AjoutFicheCindocFinancement(tDossierFinancement, tDocument)
                        }
                        else
                        {
                            model = GetModelForUpdate<VMDocument_Archive_Financement, Document_Archive_Financement>(_context, document, i => i.DOAR_ID == document.DOAR_ID);
                            model.DOAR_DATE_MODI = DateTime.Now;
                            model.DOAR_OPER_CODE = CurrentUser.UserLogin;
                        }
                        // Ecriture dans la base de données Sql server
                        _context.SaveChanges();

                        //Commit de la transaction
                        dbContextTransaction.Commit();

                        // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                        document = _mappingContext.GetViewModel<Document_Archive_Financement, VMDocument_Archive_Financement>(model);

                        return document;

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

    

        public void ArchiveFinancement_Document_Delete(decimal docArchFinId)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Document_Archive_Financement item = _context.Document_Archive_Financement.FirstOrDefault(i => i.DOAR_ID == docArchFinId);
                if (item == null)
                    return;
                _context.Document_Archive_Financement.Remove(item);
                _context.SaveChanges();
            }

        }

    }

}

