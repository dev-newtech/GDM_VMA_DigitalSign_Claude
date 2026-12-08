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
    public class ServiceArchiveDossier : ServiceBase
    {
        private ServiceOeuvre _serviceOeuvre = null;
        MappingContext<AutoMapperArchiveConfig> _mappingContext = null;

        public ServiceArchiveDossier(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperArchiveConfig>(SocieteCode);
            _serviceOeuvre = new ServiceOeuvre(CurrentUser);
        }
        public VMDossier_Archive_Financement UnDossierFinancement(decimal idOeuvre)
        {
            VMDossier_Archive_Financement viewModel = new VMDossier_Archive_Financement();
            using (EFDbContext _context = new EFDbContext())
            {
                Dossier_Archive_Financement model = _context.Dossier_Archive_Financement.FirstOrDefault(
                  o => o.OEUVRE_ID == idOeuvre && o.DOSS_TYPE == CST_Archives.STI_ARCHIVE_FINANCEMENT_CODE
                 );
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Dossier_Archive_Financement, VMDossier_Archive_Financement>(model);
                }
                else
                {
                    //Affecter le type "FIN" au nouveau dossier
                    viewModel.DOSS_TYPE = CST_Archives.STI_ARCHIVE_FINANCEMENT_CODE;
                    // Recupérer le nouveau rang du dossier
                    viewModel.DOSS_RANG = GetNewDossierFinancementRang(idOeuvre, CST_Archives.STI_ARCHIVE_FINANCEMENT_CODE);
                }
            }
            return viewModel;
        }


        /// <summary>
        /// A appeler en autonome (en dehors d'une transaction)
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public VMDossier_Archive_Financement ArchiveFinancement_Dossier_Save(VMDossier_Archive_Financement item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return ArchiveFinancement_Dossier_Save(_context, item);
            }
        }

        /// <summary>
        /// A appeler dans une transaction donc passer EFDbContext _context
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public VMDossier_Archive_Financement ArchiveFinancement_Dossier_Save(EFDbContext _context, VMDossier_Archive_Financement item)
        {
            if (item == null)
                return null;

            Dossier_Archive_Financement model = null;
            if (item.DOSS_ID == 0)
            {
                #region vb6Code
                /*
                 * public Sub AjoutDossierFinancement(tDossierFinancement As DossierFinancement, Optional PremIndexAuto As String = "")
    cn.BeginTrans
    recDossiersArchivesFinancement.AddNew
    With tDossierFinancement
        ' signalétique générale
        recDossiersArchivesFinancement!Soci_Code = .societe
        If .Rang = "" Then
            RangDossier = modRangDossier(tDossierFinancement.societe, tDossierFinancement.IdOeuvre, PremIndexAuto)
            recDossiersArchivesFinancement!DOSS_RANG = RangDossier
            .Rang = RangDossier
        Else
            recDossiersArchivesFinancement!DOSS_RANG = .Rang
        End If
        recDossiersArchivesFinancement!oeuvre_ID = .IdOeuvre
        recDossiersArchivesFinancement!DOSS_TYPE = .Type
        recDossiersArchivesFinancement!DOSS_AFFA_GDM = .AffaireGdm
        recDossiersArchivesFinancement!DOSS_AFFA_ID = TesterChaineVide(.idAffaire)
        recDossiersArchivesFinancement!DOSS_TITR_OEUV = .TitreOeuvre
        recDossiersArchivesFinancement!DossierCategorie = TesterChaineVide(.Categorie)
        recDossiersArchivesFinancement!DossierActivite = TesterChaineVide(.Activite)
        recDossiersArchivesFinancement!DOSS_TITR_OEUV_REGR = .OeuvreRegr
        recDossiersArchivesFinancement!DOSS_OEUV_REGR_ID = Null
        recDossiersArchivesFinancement!DOSS_CONT_LIBE = .Contractant
        recDossiersArchivesFinancement!DOSS_CONT_ID = TesterChaineVide(.IdContractant)
        recDossiersArchivesFinancement!DOSS_POUR = .Pourcentage
        recDossiersArchivesFinancement!DOSS_TYPE_CLOT = .TypeCloture
        recDossiersArchivesFinancement!DOSS_RANG_STAT = .Range
        recDossiersArchivesFinancement!DOSS_RANG_ARMO = .Armoire
        recDossiersArchivesFinancement!DOSS_RANG_DATE = .DateRangement
        recDossiersArchivesFinancement!DOSS_RANG_DATE_MOUV = .DateMvtRangement
        recDossiersArchivesFinancement!DOSS_RANG_MOUV = .CommMvtRangement
        recDossiersArchivesFinancement!DOSS_ARCH_STAT = .Archive
        recDossiersArchivesFinancement!BOIT_CODE = TesterChaineVide(.Boite)
        recDossiersArchivesFinancement!CLASS_ID = TesterChaineVide(.Classeur)
        recDossiersArchivesFinancement!DOSS_ARCH_DATE = .DateArchivage
        recDossiersArchivesFinancement!DOSS_ARCH_DATE_MOUV = .DateMvtArchivage
        recDossiersArchivesFinancement!DOSS_ARCH_MOUV = .CommMvtArchivage
        recDossiersArchivesFinancement!DOSS_ETIQ = STI_OUI
        recDossiersArchivesFinancement!DOSS_HS = .HorsSequence
        recDossiersArchivesFinancement!DOSS_OPER_CODE = .Operateur
        recDossiersArchivesFinancement!DOSS_DATE_CREA = Now
        recDossiersArchivesFinancement!DOSS_DATE_MODI = Now
        recDossiersArchivesFinancement.Update
        .Id = ""
    End With

    cn.CommitTrans
    tDossierFinancement.Id = recDossiersArchivesFinancement!DOSS_ID
    'RaiseEvent MiseAJour("Mise à jour terminée")

AjoutDossierFinancement_fin:
    On Error GoTo 0
    Err.Clear
    Exit Sub
AjoutDossierFinancement_err:
    cn.RollbackTrans
    If recDossiersArchives.EditMode <> adEditNone Then recDossiersArchives.CancelUpdate
    Select Case Err.Number
        Case sys_SQLerreurConversion
            RaiseError 820, "STIDossier.AjoutDossierFinancement"
        Case sys_ErreurIntegriteRef, sys_ViolationDeContrainte
            RaiseError 502, "STIDossier.AjoutDossierFinancement"
        Case sys_MAJconcurentielle
            RaiseError 505, "STIDossier.AjoutDossierFinancement"
        'Case 106
            'RaiseError 106, "STIDossier.AjoutDossierFinancement"
        Case sti_erreur To sti_erreur_max
            Err.Raise Err.Number, Err.Source, Err.Description
        Case Else
            RaiseError 9999, "STIDossier.AjoutDossierFinancement" & vbLf & Err.Number & vbLf & Err.Description
    End Select
    Resume AjoutDossierFinancement_fin
    Resume
End Sub
                 */
                #endregion
                // Si on est en cas de création
                model = GetModelForInsert<VMDossier_Archive_Financement, Dossier_Archive_Financement>(_context, item);
                model.SOCI_CODE = SocieteCode;
                model.DOSS_ETIQ = CST_Common.STI_OUI;

                model.DOSS_DATE_CREA = DateTime.Now;
                model.DOSS_DATE_MODI = DateTime.Now;
                model.DOSS_OPER_CODE = CurrentUser.UserLogin;
            }
            else
            {
                #region vb6Code
                /*
                 * Public Sub ModifierDossierFinancement(tDossier As DossierFinancement, bReeditionetiquette As Boolean)

                Dim cIdent As New STIIdentifiantNumerique
                Dim RangDossier As Long

                On Error GoTo ModifierDossierFinancement_err

                cn.BeginTrans

                With tDossier
                recDossiersArchivesFinancement!DOSS_TYPE = .Type
                recDossiersArchivesFinancement!DOSS_RANG = .Rang
                recDossiersArchivesFinancement!DOSS_AFFA_GDM = .AffaireGdm
                recDossiersArchivesFinancement!DOSS_AFFA_ID = TesterChaineVide(.idAffaire)
                recDossiersArchivesFinancement!DOSS_TITR_OEUV = .TitreOeuvre
                recDossiersArchivesFinancement!DOSS_OEUV_ID = TesterChaineVide(.IdOeuvre)
                recDossiersArchivesFinancement!DossierCategorie = .Categorie
                recDossiersArchivesFinancement!DossierActivite = .Activite
                recDossiersArchivesFinancement!DOSS_TITR_OEUV_REGR = .OeuvreRegr
                recDossiersArchivesFinancement!DOSS_OEUV_REGR_ID = Null
                recDossiersArchivesFinancement!DOSS_CONT_LIBE = .Contractant
                recDossiersArchivesFinancement!DOSS_CONT_ID = TesterChaineVide(.IdContractant)
                recDossiersArchivesFinancement!DOSS_POUR = .Pourcentage
                recDossiersArchivesFinancement!DOSS_TYPE_CLOT = TesterChaineVide(.TypeCloture)
                recDossiersArchivesFinancement!DOSS_RANG_STAT = .Range
                recDossiersArchivesFinancement!DOSS_RANG_ARMO = .Armoire
                recDossiersArchivesFinancement!CLASS_ID = TesterChaineVide(.Classeur)
                recDossiersArchivesFinancement!DOSS_RANG_DATE = .DateRangement
                recDossiersArchivesFinancement!DOSS_RANG_DATE_MOUV = .DateMvtRangement
                recDossiersArchivesFinancement!DOSS_RANG_MOUV = .CommMvtRangement
                recDossiersArchivesFinancement!DOSS_ARCH_STAT = .Archive
                recDossiersArchivesFinancement!BOIT_CODE = TesterChaineVide(.Boite)
                recDossiersArchivesFinancement!DOSS_ARCH_DATE = .DateArchivage
                recDossiersArchivesFinancement!DOSS_ARCH_DATE_MOUV = .DateMvtArchivage
                recDossiersArchivesFinancement!DOSS_ARCH_MOUV = .CommMvtArchivage
                If bReeditionetiquette Then
                recDossiersArchivesFinancement!DOSS_ETIQ = STI_OUI
                End If
                recDossiersArchivesFinancement!DOSS_HS = .HorsSequence
                recDossiersArchivesFinancement!DOSS_OPER_CODE = .Operateur
                recDossiersArchivesFinancement!DOSS_DATE_MODI = Now
                recDossiersArchivesFinancement.Update
                End With

                cn.CommitTrans



                ModifierDossierFinancement_fin:
                On Error GoTo 0
                Err.Clear
                Exit Sub
                ModifierDossierFinancement_err:
                cn.RollbackTrans
                If recDossiersArchivesFinancement.EditMode <> adEditNone Then recDossiersArchivesFinancement.CancelUpdate
                Select Case Err.Number
                Case sys_SQLerreurConversion
                RaiseError 820, "STIDossier.ModifierDossierFinancement"
                Case sys_ErreurIntegriteRef
                RaiseError 502, "STIDossier.ModifierDossierFinancement"
                Case sys_MAJconcurentielle
                RaiseError 505, "STIDossier.ModifierDossierFinancement"
                'Case 106
                'RaiseError 106, "STIDossier.ModifierDossier"
                Case sti_erreur To sti_erreur_max
                Err.Raise Err.Number, Err.Source, Err.Description
                Case Else
                RaiseError 9999, "STIDossier.ModifierDossierFinancement" & vbLf & Err.Number & vbLf & Err.Description
                End Select
                Resume ModifierDossierFinancement_fin
                Resume
                End Sub

                    */
                #endregion
                model = GetModelForUpdate<VMDossier_Archive_Financement, Dossier_Archive_Financement>(_context, item, i => i.DOSS_ID == item.DOSS_ID);
                model.DOSS_DATE_MODI = DateTime.Now;
                model.DOSS_OPER_CODE = CurrentUser.UserLogin;
            }
            // Ecriture dans la base de données Sql server
            _context.SaveChanges();

            // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
            item = _mappingContext.GetViewModel<Dossier_Archive_Financement, VMDossier_Archive_Financement>(model);

            return item;

        }

        public VMDossier_Archive_Financement RemplirDossier(VMDossier_Archive_Financement dossier, VMDocument_Archive_Financement item)
        {
            VMOeuvre vmOeuvre = _serviceOeuvre.UneOeuvre(item.OEUV_ID);

            dossier.SOCI_CODE = SocieteCode;
            dossier.OEUVRE_ID = item.OEUV_ID;
            dossier.DOSS_TITR_OEUV = vmOeuvre?.OEUV_TITR;
            dossier.DOSS_TYPE = CST_Archives.STI_ARCHIVE_FINANCEMENT_CODE;
            dossier.DOSS_RANG_STAT = CST_Common.STI_OUI;
            dossier.DOSS_ARCH_STAT = CST_Common.STI_NON;
            dossier.CLASS_ID = item.DOAR_CLASS_ID;
            dossier.DOSS_RANG_DATE = item.DOAR_DATE_CLASS;
            dossier.DOSS_RANG_DATE_MOUV = DateTime.Now;
            dossier.DOSS_RANG_MOUV = item.DOAR_COMM;
            dossier.BOIT_CODE = null;
            dossier.DOSS_RANG_ARMO = item.DOAR_CLASS_ID.ToString();
            dossier.DOSS_ARCH_DATE = null;
            dossier.DOSS_ARCH_DATE_MOUV = null;
            dossier.DOSS_ARCH_MOUV = item.DOAR_COMM;
            dossier.DOSS_OPER_CODE = CurrentUser.UserLogin;

            return dossier;
        }

        public decimal GetNewDossierFinancementRang(decimal idOeuvre, string typeDoc)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Dossier_Archive_Financement> listModel = _context.Dossier_Archive_Financement.Where(o =>
                o.OEUVRE_ID == idOeuvre && o.DOSS_TYPE == typeDoc).ToList();
                if (listModel != null && listModel.Any())
                {
                    decimal maxRang = listModel.Max(d => d.DOSS_RANG);
                    return maxRang + 1;
                }
            }
            return 1;
        }



    }

}

