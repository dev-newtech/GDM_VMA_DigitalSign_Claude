using Ngdm.App.Business.Base;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Compteurs
{
    public class ServiceComptages : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        MappingContext<AutoMapperCompteurConfig> _mappingContext = null;

        public ServiceComptages(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperCompteurConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
        }

        public List<VMComptage> Liste(ISearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMComptage> listViewModel = new List<VMComptage>();

                if (critere.CritereItemId == null)
                {
                    return listViewModel;
                }

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder();
                StringBuilder strSQLOrderBy = new StringBuilder();

                strSQLSelect.AppendLine(" SELECT CMPT_RANG, CMPT_DATE, CMPT_ENTR, CMPT_PASS_MONT_CESS, ");
                strSQLSelect.AppendLine(" CMPT_BENE, CHAINE.CHAI_LIBE AS CHAI_LIBELLE, CMPT_COMM, ");
                strSQLSelect.AppendLine(" CMPT_COUT_FILM, CMPT_REVE_PROD, CMPT_SALL, CMPT_EXPT, ");
                strSQLSelect.AppendLine(" CMPT_TV, CMPT_SFIN, CMPT_VIDE, CMPT_AUTR, CMPT_VERI, ");
                strSQLSelect.AppendLine(" CMPT_OPER_CODE, CMPT_DATE_CREA, CMPT_DATE_MODI, ");
                strSQLSelect.AppendLine(" COMPTAGE.CHAI_CODE, CMPT_SIGN, ");
                strSQLSelect.AppendLine(" COMPTAGE.CPTR_ID, COMPTEUR.TYCT_CODE AS CPTR_TYCT_CODE ");


                strSQLFrom.AppendLine(" FROM COMPTAGE ");
                strSQLFrom.AppendLine(" LEFT JOIN CHAINE ON CHAINE.CHAI_CODE = COMPTAGE.CHAI_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN COMPTEUR ON COMPTEUR.CPTR_ID = COMPTAGE.CPTR_ID ");

                strSQLWhere.AppendLine($" WHERE COMPTAGE.CPTR_ID = {critere.CritereItemId}");

                strSQLOrderBy.AppendLine(" ORDER BY CMPT_DATE  desc ");

                #region codeVb6SqlList
                /*
                 * Public Function RecupDonneesCompte(IdCompteur As String, Sens As String, ColonneTri As Long, _
                                                    Optional Rang As String) As Recordset

                    Dim szSQL As String

                    On Error GoTo RecupDonneesCompte_Err

                    szSQL = ""
                    szSQL = " SELECT CMPT_RANG, CMPT_DATE, CMPT_ENTR, CMPT_PASS_MONT_CESS, CMPT_BENE, CHAI_LIBE, CMPT_COMM, " & _
                            " CMPT_COUT_FILM, CMPT_REVE_PROD, CMPT_SALL, CMPT_EXPT, CMPT_TV, CMPT_SFIN, CMPT_VIDE, CMPT_AUTR, CMPT_VERI, " & _
                            " CMPT_OPER_CODE, CMPT_DATE_CREA, CMPT_DATE_MODI, COMPTAGE.CHAI_CODE, CPTR_ID, CMPT_SIGN FROM COMPTAGE " & _
                            " LEFT JOIN CHAINE ON CHAINE.CHAI_CODE = COMPTAGE.CHAI_CODE WHERE CPTR_ID = " & IIf(IdCompteur = "", 0, IdCompteur)
                    If Not Rang = "" Then szSQL = szSQL & " AND CMPT_RANG = " & Rang

                'tri et sens du tri
                    szSQL = szSQL & " ORDER BY " & ColonneTri + 1 & " " & Sens

                 */
                #endregion

                #region codeVb6Detail
                // SST : 12/07/2017
                // S'il y a des champs nécessaiers dans le détail (pour le mvvm binding)
                // il faut les ramener même s'ils ne sont pas affichées dans des colonens de la liste
                /*
        If .RecordCount > 0 Then
            .MoveFirst
            If IdCompte <> "" Then
                .Find ("CMPT_RANG ='" & IdCompte & "'")
                Call AfficheTextBox(txtCompte, !CMPT_DATE)
                txtEntrees.Text = !CMPT_ENTR
                cboChaine.Text = TesterNull(!CHAI_LIBE, "")
                txtMontantCession.Text = Replace(!CMPT_PASS_MONT_CESS, ".", ",")
                txtCout.Text = CDbl(Replace(!CMPT_COUT_FILM, ".", ","))
                txtRNPP.Text = Replace(!CMPT_REVE_PROD, ".", ",")
                txtBenef.Text = Replace(!CMPT_BENE, ".", ",")
                txtSalle.Text = Replace(!CMPT_SALL, ".", ",")
                txtTele.Text = Replace(!CMPT_TV, ".", ",")
                txtVideo.Text = Replace(!CMPT_VIDE, ".", ",")
                txtExpt.Text = Replace(!CMPT_EXPT, ".", ",")
                txtSF.Text = Replace(!CMPT_SFIN, ".", ",")
                txtAutres.Text = Replace(!CMPT_AUTR, ".", ",")
                chkComptesVerifies.Value = IIf(!CMPT_VERI = "N", vbUnchecked, vbChecked)
                txtCommentaire.Text = TesterNull(!CMPT_COMM, "")
                txtOperateur.Text = !CMPT_OPER_CODE
                Call AfficheTextBox(txtCreation, !CMPT_DATE_CREA)
                Call AfficheTextBox(txtModif, !CMPT_DATE_MODI)
                If !CMPT_SIGN = STI_POSITIF Then
                    optResultat(0).Value = True
                Else
                    optResultat(1).Value = True
                End If
                DoEvents
            End If
        Else
            MiseABlanc
        End If                  
                 */
                #endregion

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLOrderBy.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMComptage>(sqlDb).ToList();

                return listViewModel;
            }
        }

        public VMChaine GetChaine(string chain_Code)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMChaine> listChaine = _serviceTabRef.LoadTabRefFromDataStore<VMChaine>();
                VMChaine comptageChaine = listChaine.FirstOrDefault(c => c.CHAI_CODE == chain_Code);
                return (comptageChaine != null) ? comptageChaine : null;

            }
        }
        public string GetCodeChaine(string chain_Libelle)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Chaine comptageChaine = _context.Chaine.FirstOrDefault(c => c.CHAI_LIBE.ToLower() == chain_Libelle.ToLower());
                return (comptageChaine != null) ? comptageChaine.CHAI_CODE : null;
            }
        }
        public VMComptage Suppression(VMComptage item, ref VMDataRule dataRule)
        {
            #region Suppression
            /*
             'on vérifie d'abord que, si le type de compteur est résultats ou entrées,
'le compte n'est pas en prise avec un décompte
    If TypeCompteur <> STI_TYPE_COMPTEUR_PASSAGES And cCompte.ExisteDecompte(IdCompteur, IdCompte) Then
        MessageStatus "Ce compte ne peut être supprimé car en prise avec un décompte.", vbCritical + vbOKOnly
    Else
        If cCompte.SuppressionCompte(IdCompteur, IdCompte, tCompteur, TypeCompteur, True) <> 0 Then
            MessageStatus "Problème dans la transaction, opération non validée !!!"
            MsgBox "Problème dans la transaction, opération non validée !!!"
        Else
        'on charge la liste mise à jour
            Call ChargeListe
        'on affiche la sélection
            Call AfficheSelection
        End If
    End If

             */
            #endregion

            VMCompteur cptrReadyForMAJ = GetCptrForDeleteCpte(item, ref dataRule);

            //decimal? idCompte = RecupRangCompte(item.CPTR_ID).CMPT_RANG;
            if (item.CPTR_TYCT_CODE != CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES
                && ExisteDecompte(item.CPTR_ID, item.CMPT_RANG))
            {
                dataRule.Message = "Ce compte ne peut être supprimé car en prise avec un décompte.";
            }
            else
            {
                if (!SuppressionCompte(cptrReadyForMAJ, item))
                {
                    dataRule.Message = "Problème dans la transaction, opération non validée!";
                }

            }
            return item;
        }
        public bool SuppressionCompte(VMCompteur CompteurDepuisCompte, VMComptage unCompte)
        {
            #region SuppressionCompte VB6
            /*
             Public Function SuppressionCompte(ByVal IdCompteur As String, ByVal IdCompte As String, tCompteur As CompteurDepuisCompte, _
                                                                    TypCompteur As String, MAJ As Boolean) As Integer
    
    Dim szSQL As String
    Dim lNbEnreg As Long

    On Error GoTo SuppressionCompte_ERR

    SuppressionCompte = 1

    cn.BeginTrans
    
    szSQL = " DELETE FROM COMPTAGE WHERE CPTR_ID = " & IdCompteur & " AND CMPT_RANG = " & IdCompte
    
    cn.Execute szSQL, lNbEnreg
    
    If lNbEnreg = 0 Then RaiseError 3201, "STICompte.SuppressionCompte"
    ' si on est ici, c'est que tout s'est bien passe
    SuppressionCompte = 0
    
'si MAJ du compteur demandé
    If MAJ And SuppressionCompte = 0 Then
    'si MAJ faite alors on valide la transaction
        If MAJCompteur(tCompteur, TypCompteur) Then
            SuppressionCompte = 0
            cn.CommitTrans
    'sinon on l'invalide
        Else
            SuppressionCompte = 1
            cn.RollbackTrans
        End If
    Else
        SuppressionCompte = 1
        cn.RollbackTrans
    End If

SuppressionCompte_FIN:
    On Error GoTo 0
    Err.Clear
    Exit Function
SuppressionCompte_ERR:
    cn.RollbackTrans
    SuppressionCompte = 1
    Select Case Err.Number
        Case sys_ErreurIntegriteRef
'            RaiseError 3200, "STICompte.SuppressionCompte"
            SuppressionCompte = 3200
        Case sti_erreur To sti_erreur_max
            Err.Raise Err.Number, Err.Source, Err.Description
        Case Else
            RaiseError 9999, "STICompte.SuppressionCompte" & vbLf & Err.Number & vbLf & Err.Description
    End Select
    Resume SuppressionCompte_FIN
    Resume
    
End Function
             */
            #endregion

            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        ServiceCompteurs serviceCompteurs = new ServiceCompteurs(CurrentUser);
                        #region MAJCOMPTEUR
                        /*
                         Public Function MAJCompteur(DonneesCompteur As CompteurDepuisCompte, TypeCompteur As String, Optional Modif As Boolean = False) As Boolean
    
    Dim szSQL As String
    Dim recCompteur As Recordset
    
    On Error GoTo MAJCompteur_Err

    MAJCompteur = False
    
    With DonneesCompteur

        szSQL = ""
        szSQL = " SELECT * FROM COMPTEUR WHERE CPTR_ID = '" & .id & "'"
        
        If recCompteur Is Nothing Then
            Set recCompteur = New ADODB.Recordset
        End If
        
        If Not (recCompteur.State = adStateClosed) Then
            recCompteur.Close
        End If
        'PAD 22102010
           recCompteur.CursorLocation = adUseClient
           recCompteur.Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        recCompteur.Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
           
        recCompteur!CPTR_DATE_DERN_CMPT = .DateDernierCompte
        Select Case TypeCompteur
            Case STI_TYPE_COMPTEUR_ENTREES
                recCompteur!CPTR_CUMU_ENTR = .CumulEntree
            Case STI_TYPE_COMPTEUR_PASSAGES
                recCompteur!CPTR_CUMU_HERT = recCompteur!CPTR_CUMU_HERT + .CumulHertzien
                recCompteur!CPTR_CUMU_NHER = recCompteur!CPTR_CUMU_NHER + .CumulNonHertzien
                recCompteur!CPTR_CUMU_MONT_HERT = recCompteur!CPTR_CUMU_MONT_HERT + Replace(TesterChaineVide(.CumulMontantHertzien, 0), ".", ",")
                recCompteur!CPTR_CUMU_MONT_NHER = recCompteur!CPTR_CUMU_MONT_NHER + Replace(TesterChaineVide(.CumulMontantNonHertzien, 0), ".", ",")
                If .CumulNonHertzien <> 0 Or Modif Then recCompteur!CPTR_DATE_DERN_NHER = TesterChaineVide(.DateDernierPassageNonHertzien)
                If .CumulHertzien <> 0 Or Modif Then recCompteur!CPTR_DATE_DERN_HERT = TesterChaineVide(.DateDernierPassageHertzien)
            Case STI_TYPE_COMPTEUR_RESULTATS
                recCompteur!CPTR_CUMU_RESU = .CumulResultat
                recCompteur!CPTR_CUMU_COUT = .CumulCout
                recCompteur!CPTR_CUMU_BENE = .CumulBenef
                recCompteur!CPTR_CUMU_SIGN = .Signe
        End Select
        
        recCompteur.Update
        
    End With

    
    MAJCompteur = True
    

MAJCompteur_Fin:
    On Error GoTo 0
    Err.Clear
    Exit Function
                          */
                        #endregion
                        Delete(_context, unCompte);
                        //recCompteur!CPTR_DATE_DERN_CMPT = .DateDernierCompte
                        serviceCompteurs.SaveCompteur(CompteurDepuisCompte);

                        dbContextTransaction.Commit();
                        return true;
                    }
                    catch
                    {
                        dbContextTransaction.Rollback();
                        return false;
                    }
                }
            }
        }
        public bool ExisteDecompte(decimal? IdCompteur, decimal? IdCompte)
        {
            #region ExisteDecompte
            /*
              szSQL = " SELECT DECO_RANG FROM DECOMPTE WHERE CPTR_ID = " & IdCompteur & " AND CMPT_RANG = " & RangCompte & _
            " AND NOT DECO_RANG IS NULL "
             */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                /*SELECT DECO_RANG FROM DECOMPTE WHERE CPTR_ID = 14430 AND CMPT_RANG = 1 
                   AND NOT DECO_RANG IS NULL */
                return _context.Decompte.Any(e => e.CPTR_ID == IdCompteur && e.CMPT_RANG == IdCompte && e.DECO_RANG != 0);
            }
        }

        public VMComptage RecupRangCompte(decimal? idCompteur, decimal? idCompte = null)
        {
            VMComptage viewModel = null;
            decimal? dernierRang = null;
            using (EFDbContext _context = new EFDbContext())
            {
                List<Comptage> listComptages = _context.Comptage.Where(c => c.CPTR_ID == idCompteur).ToList();
                if (idCompte != null)
                {
                    listComptages = _context.Comptage.Where(c => c.CMPT_RANG < idCompte).ToList();
                }
                if (listComptages != null && listComptages.Any())
                {
                    dernierRang = listComptages.Max(c => c.CMPT_RANG);
                    Comptage itemComptage = listComptages.FirstOrDefault(d => d.CMPT_RANG == dernierRang);
                    viewModel = _mappingContext.GetViewModel<Comptage, VMComptage>(itemComptage);
                }
            }
            return viewModel;
        }
        /// <summary>
        /// Aprés la récupération des données du compte 
        /// sauvegarde des anciennes valeurs 
        /// pour pouvoir les prendre en compte 
        /// lors de la MAJ du compteur
        /// </summary>
        /// <param name="item"></param>
        /// <param name="dataRule"></param>
        /// <returns></returns>
        public VMCompteur GetCptrForDeleteCpte(VMComptage item, ref VMDataRule dataRule)
        {
            #region
            /*
             Private Sub cmdSupprimer_Click()

    Dim recRecupDonneesDernierCompte    As Recordset
    Dim DateCompteHertzien              As Variant
    Dim DateCompteNonHertzien           As Variant

    On Error GoTo cmdSupprimer_Click_Err

    Action = tacSuppression

    MessageStatus ""

'la suppression est toujours possible pour le type "Passages", seulement sur le dernier compte pour les autres types
    If (IdCompte = cCompte.RecupRangCompte(IdCompteur) - 1) Or _
             TypeCompteur = STI_TYPE_COMPTEUR_PASSAGES 
    Then
    'récupération des données du compte précédent si type de compteur n'est pas "Passages"
        Set recRecupDonneesDernierCompte = cCompte.RecupDonneesCompte(IdCompteur, "", 0, IdCompte - 1)
    'sauvegarde des anciennes valeurs pour pouvoir les prendre en compte lors de la MAJ du compteur
        With tCompteur
            .Id = IdCompteur
        'si le recordset ne renvoie rien, on réinitialise tout
            If recRecupDonneesDernierCompte.RecordCount = 0 And TypeCompteur <> STI_TYPE_COMPTEUR_PASSAGES Then
                .DateDernierCompte = Null
                .CumulEntree = 0
                .CumulCout = 0
                .CumulResultat = 0
                .CumulBenef = 0
                .CumulMontantNonHertzien = 0
                .CumulMontantHertzien = 0
                .CumulHertzien = 0
                .CumulNonHertzien = 0
                .DateDernierPassageHertzien = Null
                .DateDernierPassageNonHertzien = Null
        'sinon on met à jour les bonnes données
            Else
                Select Case TypeCompteur
                    Case STI_TYPE_COMPTEUR_ENTREES
                        .DateDernierCompte = recRecupDonneesDernierCompte!CMPT_DATE
                        .CumulEntree = recRecupDonneesDernierCompte!CMPT_ENTR
                        .CumulCout = 0
                        .CumulResultat = 0
                        .CumulBenef = 0
                        .CumulMontantNonHertzien = 0
                        .CumulMontantHertzien = 0
                        .CumulHertzien = 0
                        .CumulNonHertzien = 0
                        .DateDernierPassageHertzien = Null
                        .DateDernierPassageNonHertzien = Null
                    Case STI_TYPE_COMPTEUR_PASSAGES
                        .DateDernierCompte = cCompte.RecupDateDernierCompte(IdCompteur, IdCompte)
                        .CumulEntree = 0
                        .CumulCout = 0
                        .CumulResultat = 0
                        .CumulBenef = 0
                    'on modifie les dates de dernier passage hertzien et non hertzien si besoin
                        If Not IsNull(.DateDernierCompte) Then
DateCompteHertzien = cCompte.RecupDateDernierPassage(IdCompteur, IdCompte, STI_OUI, _
                                                                                             CDate("01/01/1900"))

DateCompteNonHertzien = cCompte.RecupDateDernierPassage(IdCompteur, IdCompte, STI_NON, _CDate("01/01/1900"))
                            .DateDernierPassageHertzien = DateCompteHertzien
                            .DateDernierPassageNonHertzien = DateCompteNonHertzien
                        Else
                            .DateDernierPassageHertzien = vbNullString
                            .DateDernierPassageNonHertzien = vbNullString
                        End If
                        If txtChaineH.Text = STI_CHAINE_HERTZIEN Then
                            .CumulMontantHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                            .CumulHertzien = -1
                            .CumulNonHertzien = 0
                        Else
                            .CumulMontantNonHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                            .CumulHertzien = 0
                            .CumulNonHertzien = -1
                        End If
                    Case STI_TYPE_COMPTEUR_RESULTATS
                        .DateDernierCompte = recRecupDonneesDernierCompte!CMPT_DATE
                        .CumulEntree = 0
                        .CumulCout = recRecupDonneesDernierCompte!CMPT_COUT_FILM
                        .CumulResultat = recRecupDonneesDernierCompte!CMPT_REVE_PROD
                        .CumulBenef = recRecupDonneesDernierCompte!CMPT_BENE
                        .CumulMontantNonHertzien = 0
                        .CumulMontantHertzien = 0
                        .CumulHertzien = 0
                        .CumulNonHertzien = 0
                        .DateDernierPassageHertzien = Null
                        .DateDernierPassageNonHertzien = Null
                End Select
            End If
        End With
    'on demande la confirmation de la suppression du compteur
        If MsgBox("Voulez-vous vraiment supprimer le compte sélectionné ?", vbYesNo + vbQuestion, App.ProductName) = vbYes Then
            Call Suppression(tCompteur)
        End If
    Else
        MessageStatus "Vous ne pouvez supprimer que le dernier compte."
    End If
             */
            #endregion
            ServiceCompteurs _serviceComteurs = new ServiceCompteurs(CurrentUser);
            // VMCompteur vmCompteur = new VMCompteur();
            VMCompteur vmCompteur = _serviceComteurs.Detail(item.CPTR_ID);
            if (item.CPTR_TYCT_CODE == CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES
                || item.CMPT_RANG == RecupRangCompte(item.CPTR_ID).CMPT_RANG)
            {
                //recRecupDonneesDernierCompte <=> dernierCompte 
                VMComptage dernierCompte = UnCompte(item.CPTR_ID, (item.CMPT_RANG - 1));

                vmCompteur.CPTR_ID = item.CPTR_ID;

                if (item.CPTR_TYCT_CODE != CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES
                    && dernierCompte == null)
                {
                    vmCompteur.CPTR_DATE_DERN_CMPT = null;
                    vmCompteur.CPTR_CUMU_ENTR = 0;
                    vmCompteur.CPTR_CUMU_COUT = 0;
                    vmCompteur.CPTR_CUMU_RESU = 0;
                    vmCompteur.CPTR_CUMU_BENE = 0;
                    vmCompteur.CPTR_CUMU_MONT_NHER = 0;
                    vmCompteur.CPTR_CUMU_MONT_HERT = 0;
                    vmCompteur.CPTR_CUMU_HERT = 0;
                    vmCompteur.CPTR_CUMU_NHER = 0;
                    vmCompteur.CPTR_DATE_DERN_HERT = null; // DateDernierPassageHertzien = null;
                    vmCompteur.CPTR_DATE_DERN_NHER = null; //DateDernierPassageNonHertzien = null;
                }
                else
                {
                    vmCompteur = RemplirCptrSelonTypeCptr(vmCompteur, dernierCompte, item);
                }

            }
            else
            {
                dataRule.Message = "Vous ne pouvez supprimer que le dernier compte.";

            }
            return vmCompteur;
        }

        private VMCompteur RemplirCptrSelonTypeCptr(VMCompteur vmCompteur, VMComptage dernierCompte, VMComptage item)
        {
            #region
            /*Select Case TypeCompteur
                    Case STI_TYPE_COMPTEUR_ENTREES
                        .DateDernierCompte = recRecupDonneesDernierCompte!CMPT_DATE
                        .CumulEntree = recRecupDonneesDernierCompte!CMPT_ENTR
                        .CumulCout = 0
                        .CumulResultat = 0
                        .CumulBenef = 0
                        .CumulMontantNonHertzien = 0
                        .CumulMontantHertzien = 0
                        .CumulHertzien = 0
                        .CumulNonHertzien = 0
                        .DateDernierPassageHertzien = Null
                        .DateDernierPassageNonHertzien = Null
                    Case STI_TYPE_COMPTEUR_PASSAGES
                        .DateDernierCompte = cCompte.RecupDateDernierCompte(IdCompteur, IdCompte)
                        .CumulEntree = 0
                        .CumulCout = 0
                        .CumulResultat = 0
                        .CumulBenef = 0
                    'on modifie les dates de dernier passage hertzien et non hertzien si besoin
                        If Not IsNull(.DateDernierCompte) Then
DateCompteHertzien = cCompte.RecupDateDernierPassage(IdCompteur, IdCompte, STI_OUI, _
                                                                                             CDate("01/01/1900"))

DateCompteNonHertzien = cCompte.RecupDateDernierPassage(IdCompteur, IdCompte, STI_NON, _CDate("01/01/1900"))
                            .DateDernierPassageHertzien = DateCompteHertzien
                            .DateDernierPassageNonHertzien = DateCompteNonHertzien
                        Else
                            .DateDernierPassageHertzien = vbNullString
                            .DateDernierPassageNonHertzien = vbNullString
                        End If
                        If txtChaineH.Text = STI_CHAINE_HERTZIEN Then
                            .CumulMontantHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                            .CumulHertzien = -1
                            .CumulNonHertzien = 0
                        Else
                            .CumulMontantNonHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                            .CumulHertzien = 0
                            .CumulNonHertzien = -1
                        End If
                    Case STI_TYPE_COMPTEUR_RESULTATS
                        .DateDernierCompte = recRecupDonneesDernierCompte!CMPT_DATE
                        .CumulEntree = 0
                        .CumulCout = recRecupDonneesDernierCompte!CMPT_COUT_FILM
                        .CumulResultat = recRecupDonneesDernierCompte!CMPT_REVE_PROD
                        .CumulBenef = recRecupDonneesDernierCompte!CMPT_BENE
                        .CumulMontantNonHertzien = 0
                        .CumulMontantHertzien = 0
                        .CumulHertzien = 0
                        .CumulNonHertzien = 0
                        .DateDernierPassageHertzien = Null
                        .DateDernierPassageNonHertzien = Null
                End Select
             */
            #endregion
            switch (item.CPTR_TYCT_CODE)
            {
                case CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES:
                    vmCompteur.CPTR_DATE_DERN_CMPT = dernierCompte.CMPT_DATE;
                    vmCompteur.CPTR_CUMU_ENTR = dernierCompte.CMPT_ENTR.GetDecimalValue();
                    vmCompteur.CPTR_CUMU_COUT = 0;
                    vmCompteur.CPTR_CUMU_RESU = 0;
                    vmCompteur.CPTR_CUMU_BENE = 0;
                    vmCompteur.CPTR_CUMU_MONT_NHER = 0;
                    vmCompteur.CPTR_CUMU_MONT_HERT = 0;
                    vmCompteur.CPTR_CUMU_HERT = 0;
                    vmCompteur.CPTR_CUMU_NHER = 0;
                    vmCompteur.CPTR_DATE_DERN_HERT = null;
                    vmCompteur.CPTR_DATE_DERN_NHER = null;
                    break;
                case CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES:
                    #region STI_TYPE_COMPTEUR_PASSAGES
                    /*
                     .DateDernierCompte = cCompte.RecupDateDernierCompte(IdCompteur, IdCompte)
                        .CumulEntree = 0
                        .CumulCout = 0
                        .CumulResultat = 0
                        .CumulBenef = 0
                    'on modifie les dates de dernier passage hertzien et non hertzien si besoin
                        If Not IsNull(.DateDernierCompte) Then
DateCompteHertzien = cCompte.RecupDateDernierPassage(IdCompteur, IdCompte, STI_OUI, _
                                                                                             CDate("01/01/1900"))

DateCompteNonHertzien = cCompte.RecupDateDernierPassage(IdCompteur, IdCompte, STI_NON, _CDate("01/01/1900"))
                            .DateDernierPassageHertzien = DateCompteHertzien
                            .DateDernierPassageNonHertzien = DateCompteNonHertzien
                        Else
                            .DateDernierPassageHertzien = vbNullString
                            .DateDernierPassageNonHertzien = vbNullString
                        End If
                        If txtChaineH.Text = STI_CHAINE_HERTZIEN Then
                            .CumulMontantHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                            .CumulHertzien = -1
                            .CumulNonHertzien = 0
                        Else
                            .CumulMontantNonHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                            .CumulHertzien = 0
                            .CumulNonHertzien = -1
                        End If
                      */
                    #endregion
                    #region MAJCOMPTEUR
                    /*
                    Public Function MAJCompteur(DonneesCompteur As CompteurDepuisCompte, TypeCompteur As String, Optional Modif As Boolean = False) As Boolean

      Dim szSQL As String
      Dim recCompteur As Recordset

      On Error GoTo MAJCompteur_Err

      MAJCompteur = False

      With DonneesCompteur

          szSQL = ""
          szSQL = " SELECT * FROM COMPTEUR WHERE CPTR_ID = '" & .id & "'"

          If recCompteur Is Nothing Then
              Set recCompteur = New ADODB.Recordset
          End If

          If Not (recCompteur.State = adStateClosed) Then
              recCompteur.Close
          End If
          'PAD 22102010
             recCompteur.CursorLocation = adUseClient
             recCompteur.Properties("Update Criteria").Value = adCriteriaTimeStamp
          'PAD 22102010
          recCompteur.Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText

          recCompteur!CPTR_DATE_DERN_CMPT = .DateDernierCompte
          Select Case TypeCompteur
              Case STI_TYPE_COMPTEUR_ENTREES
                  recCompteur!CPTR_CUMU_ENTR = .CumulEntree
              Case STI_TYPE_COMPTEUR_PASSAGES
                  recCompteur!CPTR_CUMU_HERT = recCompteur!CPTR_CUMU_HERT + .CumulHertzien
                  recCompteur!CPTR_CUMU_NHER = recCompteur!CPTR_CUMU_NHER + .CumulNonHertzien
                  recCompteur!CPTR_CUMU_MONT_HERT = recCompteur!CPTR_CUMU_MONT_HERT + Replace(TesterChaineVide(.CumulMontantHertzien, 0), ".", ",")
                  recCompteur!CPTR_CUMU_MONT_NHER = recCompteur!CPTR_CUMU_MONT_NHER + Replace(TesterChaineVide(.CumulMontantNonHertzien, 0), ".", ",")
                  If .CumulNonHertzien <> 0 Or Modif Then recCompteur!CPTR_DATE_DERN_NHER = TesterChaineVide(.DateDernierPassageNonHertzien)
                  If .CumulHertzien <> 0 Or Modif Then recCompteur!CPTR_DATE_DERN_HERT = TesterChaineVide(.DateDernierPassageHertzien)
              Case STI_TYPE_COMPTEUR_RESULTATS
                  recCompteur!CPTR_CUMU_RESU = .CumulResultat
                  recCompteur!CPTR_CUMU_COUT = .CumulCout
                  recCompteur!CPTR_CUMU_BENE = .CumulBenef
                  recCompteur!CPTR_CUMU_SIGN = .Signe
          End Select

          recCompteur.Update

      End With


      MAJCompteur = True


  MAJCompteur_Fin:
      On Error GoTo 0
      Err.Clear
      Exit Function
                            */
                    #endregion


                    vmCompteur.CPTR_DATE_DERN_CMPT = RecupDateDernierCompte(item.CPTR_ID);
                    vmCompteur.CPTR_CUMU_ENTR = 0;
                    vmCompteur.CPTR_CUMU_COUT = 0;
                    vmCompteur.CPTR_CUMU_RESU = 0;
                    vmCompteur.CPTR_CUMU_BENE = 0;
                    if (vmCompteur.CPTR_DATE_DERN_CMPT != null)
                    {
                        //; Convert.ToDateTime("01/01/1900")           
                        vmCompteur.CPTR_DATE_DERN_HERT = RecupDateDernierPassage(item.CPTR_ID, item.CMPT_RANG, CST_Common.STI_OUI, new DateTime(1990, 01, 01));
                        vmCompteur.CPTR_DATE_DERN_NHER = RecupDateDernierPassage(item.CPTR_ID, item.CMPT_RANG, CST_Common.STI_NON, new DateTime(1990, 01, 01));
                    }
                    else
                    {
                        vmCompteur.CPTR_DATE_DERN_HERT = null;
                        vmCompteur.CPTR_DATE_DERN_NHER = null;
                    }
                    List<VMChaine> listChaine = _serviceTabRef.LoadTabRefFromDataStore<VMChaine>();
                    VMChaine comptageChaine = listChaine.FirstOrDefault(c => c.CHAI_CODE == dernierCompte.CHAI_CODE);
                    bool chaineIsHertezienne = false;
                    if (comptageChaine != null)
                    {
                        chaineIsHertezienne = comptageChaine.CHAI_HERT.IsTrue();
                    }

                    if (chaineIsHertezienne)
                    {
                        //.CumulMontantHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                        vmCompteur.CPTR_CUMU_MONT_HERT = vmCompteur.CPTR_CUMU_MONT_HERT.GetDecimalValue() - (dernierCompte.CMPT_PASS_MONT_CESS.GetDecimalValue());

                        vmCompteur.CPTR_CUMU_HERT = vmCompteur.CPTR_CUMU_HERT.GetDecimalValue() - 1;
                        // vmCompteur.CPTR_CUMU_NHER = 0;
                    }
                    else
                    {
                        vmCompteur.CPTR_CUMU_MONT_NHER = vmCompteur.CPTR_CUMU_MONT_NHER.GetDecimalValue() - (dernierCompte.CMPT_PASS_MONT_CESS.GetDecimalValue());
                        //vmCompteur.CPTR_CUMU_HERT = 0;
                        vmCompteur.CPTR_CUMU_NHER = vmCompteur.CPTR_CUMU_NHER.GetDecimalValue() - 1;
                    }
                    break;
                case CST_Compteurs.STI_TYPE_COMPTEUR_RESULTATS:
                    vmCompteur.CPTR_DATE_DERN_CMPT = dernierCompte.CMPT_DATE;
                    vmCompteur.CPTR_CUMU_ENTR = 0;
                    vmCompteur.CPTR_CUMU_COUT = dernierCompte.CMPT_COUT_FILM;
                    vmCompteur.CPTR_CUMU_RESU = dernierCompte.CMPT_REVE_PROD;
                    vmCompteur.CPTR_CUMU_BENE = dernierCompte.CMPT_BENE;
                    vmCompteur.CPTR_CUMU_MONT_NHER = 0;
                    vmCompteur.CPTR_CUMU_MONT_HERT = 0;
                    vmCompteur.CPTR_CUMU_HERT = 0;
                    vmCompteur.CPTR_CUMU_NHER = 0;
                    vmCompteur.CPTR_DATE_DERN_HERT = null;
                    vmCompteur.CPTR_DATE_DERN_NHER = null;
                    break;
            }
            return vmCompteur;

        }

        /// <summary>
        /// Validation du compteur
        /// </summary>
        public VMModelStateError ControleSaisie(VMComptage vmComptage)
        {
            // SST 11/07/2017  traitement de STICompte.DateCompteValide

            VMModelStateError modelStateError = new VMModelStateError();



            // SST :  A par dans le viewModelComptage 
            // On a choisi de coder ce contrôle
            // côté serveur pour mieux sécuriser et aussi pour que la comparaison des dates se fait
            // par rapport à la date serveur
            #region codeVb6ControleSaisie 
            /*
             Private Function ControleSaisie() As Boolean

                On Error GoTo Gestion_err

                ControleSaisie = True

                If txtCompte.Text = "" Then
                    MessageStatus "801 Date du compte (" & cService.RecupErreur(801) & ")"
                    txtCompte.SetFocus
                    ControleSaisie = False
                ElseIf IsNull(DateValide(txtCompte.Text)) Then
                    MessageStatus "Date du compte non valide !!!"
                    txtCompte.SetFocus
                    ControleSaisie = False

                Else
                    Select Case TypeCompteur
                        Case STI_TYPE_COMPTEUR_ENTREES
                            If CDate(DateValide(txtCompte.Text)) > Date Then
                                MessageStatus "La date du compte ne doit pas être supérieure à la date du jour"
                                txtCompte.SetFocus
                                ControleSaisie = False
                            ElseIf txtEntrees.Text = "" Then
                                MessageStatus "801 Cumul des entrées (" & cService.RecupErreur(801) & ")"
                                txtEntrees.SetFocus
                                ControleSaisie = False
                            ElseIf Trim(txtCommentaire.Text) = "" Then
                                MessageStatus "801 Commentaire (" & cService.RecupErreur(801) & ")"
                                txtCommentaire.SetFocus
                                ControleSaisie = False
                            End If
                        Case STI_TYPE_COMPTEUR_PASSAGES
                            If CHAI_CODE.Text = "" Then
                                MessageStatus "801 Chaine de passage (" & cService.RecupErreur(801) & ")"
                                CHAI_CODE.SetFocus
                                ControleSaisie = False
                            End If
                        Case STI_TYPE_COMPTEUR_RESULTATS
                            If CDate(DateValide(txtCompte.Text)) > Date Then
                                MessageStatus "La date du compte ne doit pas être supérieure à la date du jour"
                                txtCompte.SetFocus
                                ControleSaisie = False
                            ElseIf txtCout.Text = "" Then
                                MessageStatus "801 Cout du film (" & cService.RecupErreur(801) & ")"
                                txtCout.SetFocus
                                ControleSaisie = False
                            ElseIf CMPT_REVE_PROD.Text = "" Then
                                MessageStatus "801 RNPP (" & cService.RecupErreur(801) & ")"
                                CMPT_REVE_PROD.SetFocus
                                ControleSaisie = False
                            ElseIf Trim(txtCommentaire.Text) = "" Then
                                MessageStatus "801 Commentaire (" & cService.RecupErreur(801) & ")"
                                txtCommentaire.SetFocus
                                ControleSaisie = False
                            ElseIf CMPT_VERI.Value <> vbChecked Then
                                If MsgBox("Voulez-vous cocher 'Comptes vérifiés' ?", vbYesNo) = vbYes Then
                                    CMPT_VERI.Value = vbChecked
                                Else
                                    CMPT_VERI.Value = vbUnchecked
                                End If
                            End If
                    End Select
                End If

                             */
            #endregion


            if (vmComptage.CMPT_DATE == null)
            {
                modelStateError.FieldName = "Date du comptage";
                modelStateError.FieldError = "La date de compte est obligatoire";
                return modelStateError;
            }

            if (string.IsNullOrEmpty(vmComptage.CPTR_TYCT_CODE))
            {
                modelStateError.FieldName = "Type du compteur";
                modelStateError.FieldError = "Le type du compteur n'est pas renseigné : Entrée, Passage ou Sortie";
                return modelStateError;
            }

            switch (vmComptage.CPTR_TYCT_CODE)
            {
                case CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES:
                    if (vmComptage.CMPT_DATE > DateTime.Today)
                    {
                        modelStateError.FieldName = "Date du comptage";
                        modelStateError.FieldError = "ne doit pas être supérieure à la date du jour";
                        return modelStateError;
                    }
                    if (vmComptage.CMPT_ENTR == null)
                    {
                        modelStateError.FieldName = "Cumul des entrées";
                        modelStateError.FieldError = "Champs obligatoire";
                        return modelStateError;
                    }
                    if (string.IsNullOrEmpty(vmComptage.CMPT_COMM))
                    {
                        modelStateError.FieldName = "Commentaire";
                        modelStateError.FieldError = "Champs obligatoire";
                        return modelStateError;
                    }
                    break;
                case CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES:
                    if (string.IsNullOrEmpty(vmComptage.CHAI_CODE))
                    {
                        modelStateError.FieldName = "Chaine de passage";
                        modelStateError.FieldError = "Champs obligatoire";
                        return modelStateError;
                    }
                    break;
                case CST_Compteurs.STI_TYPE_COMPTEUR_RESULTATS:
                    if (vmComptage.CMPT_DATE > DateTime.Today)
                    {
                        modelStateError.FieldName = "Date du comptage";
                        modelStateError.FieldError = "ne doit pas être supérieure à la date du jour";
                        return modelStateError;
                    }
                    if (vmComptage.CMPT_COUT_FILM == null)
                    {
                        modelStateError.FieldName = "Cout du film";
                        modelStateError.FieldError = "Champs obligatoire";
                        return modelStateError;
                    }
                    if (vmComptage.CMPT_REVE_PROD == null)
                    {
                        modelStateError.FieldName = "RNPP";
                        modelStateError.FieldError = "Champs obligatoire";
                        return modelStateError;
                    }
                    if (string.IsNullOrEmpty(vmComptage.CMPT_COMM))
                    {
                        modelStateError.FieldName = "Commentaire";
                        modelStateError.FieldError = "Champs obligatoire";
                        return modelStateError;
                    }


                    //ElseIf CMPT_VERI.Value <> vbChecked Then
                    //    If MsgBox("Voulez-vous cocher 'Comptes vérifiés' ?", vbYesNo) = vbYes Then
                    //        CMPT_VERI.Value = vbChecked
                    //    Else
                    //        CMPT_VERI.Value = vbUnchecked
                    //    End If
                    //End If

                    break;
            }


            // 0 --> "Date de compte non valide !!!"
            // 1 --> "La date de compte doit être supérieure à la date du dernier compte."
            // 2 --> "La date de compte doit être inférieure à la date du compte suivant."
            // 3 --> "La date de compte ne doit pas être inférieure à la date d'effet de la clause."
            using (EFDbContext _context = new EFDbContext())
            {
                // Extraire le compteur depuis le comptage
                Compteur modelCompteur = _context.Compteur.FirstOrDefault(c => c.CPTR_ID == vmComptage.CPTR_ID);

                // Extraire le ViewModelCompteur compteur depuis le model Compteur
                VMCompteur vmCompteur = _mappingContext.GetViewModel<Compteur, VMCompteur>(modelCompteur);


                if (vmCompteur.TYCT_CODE != CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES)
                {
                    // On ne fait pas cette partie si on est en création de resultat

                    // on vérifie les dates antérieures à celle passée
                    DateTime? dateDernierComptage = null;
                    List<Comptage> listComptages = _context.Comptage.Where(c => c.CPTR_ID == vmComptage.CPTR_ID
                    && c.CMPT_RANG < vmComptage.CMPT_RANG).ToList();
                    if (listComptages != null && listComptages.Any())
                    {
                        dateDernierComptage = listComptages.Max(c => c.CMPT_DATE);
                        // si on a un résultat (une date pour un compte antérieur), on vérifie s'il est bien antérieur
                        if (dateDernierComptage != null)
                        {

                            if (vmComptage.CMPT_DATE <= dateDernierComptage.Value)
                            {
                                modelStateError.FieldName = "Date du comptage";
                                modelStateError.FieldError = $"La date de compte doit être supérieure à la date du dernier compte à savoir \"{dateDernierComptage.ToShortDate()}\" )";
                                return modelStateError;
                            }
                        }
                    }
                }
                // MCA : 28/06/2018
                // onjet du mail  Fiche 551.
                // en vb ce traitement n'est jamais utilisé car 
                // bModif = false toujours ( en dure ) 


                // on vérifie les dates postérieures à celle passée si demandé
                //if (vmComptage.IsNewComptage != true)
                //{
                //    // on vérifie les dates antérieures à celle passée
                //    DateTime? dateNextComptage = null;
                //    List<Comptage> listComptages = _context.Comptage.Where(c => c.CPTR_ID == vmComptage.CPTR_ID
                //    && c.CMPT_RANG > vmComptage.CMPT_RANG).ToList();
                //    if (listComptages != null && listComptages.Any())
                //    {
                //        dateNextComptage = listComptages.Min(c => c.CMPT_DATE);
                //        // si on a un résultat (une date pour un compte antérieur), on vérifie s'il est bien antérieur
                //        if (dateNextComptage != null)
                //        {
                //            if (vmComptage.CMPT_DATE >= dateNextComptage.Value)
                //            {
                //                modelStateError.FieldName = "Date du comptage";
                //                modelStateError.FieldError = $"La date de compte doit être inférieure à la date du compte suivant \"{dateNextComptage.ToShortDate()}\" )";
                //                return modelStateError;
                //            }
                //        }
                //    }
                //}

                // on vérifie que, si le compteur où l'on fait ce compte est rattaché à une clause,
                // la date de compte n'est pas inférieure à la date d'effet de la clause
                // SST : 28/01/2020
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/829
                //Clause clauseCompteur = _context.Clause.FirstOrDefault(c => c.CPTR_ID == vmComptage.CPTR_ID);
                //if (clauseCompteur != null)
                //{
                //    // Si on a un résultat (une date pour un compte antérieur), on vérifie s'il est bien antérieur
                //    if (clauseCompteur.CLAU_DATE_EFFE != null && vmComptage.CMPT_DATE < clauseCompteur.CLAU_DATE_EFFE.Value)
                //    {
                //        modelStateError.FieldName = "Date du comptage";
                //        modelStateError.FieldError = $"La date de compte ne doit pas être inférieure à la date d'effet de la clause à savoir \"{clauseCompteur.CLAU_DATE_EFFE.ToShortDate()}\" )";
                //        return modelStateError;
                //    }
                //}

                #region codeVb6
                /*
        Public Function DateCompteValide(IdCompteur As Variant, RangCompte As Variant, DateCompte As Variant, bModif As Boolean, _
                                                                            Optional Passages As Boolean = False, Optional Resultats As Boolean = False) As Integer

        Dim szSQL As String
        Dim recDateCompte As Recordset

        On Error GoTo DateCompteValide_err

        DateCompteValide = 0

        If (Not Passages And RangCompte <> "") Then
            'On ne fait pas cette partie si on est en création de resultat


        'on vérifie les dates antérieures à celle passée

            szSQL = ""
            szSQL = " SELECT MAX(CMPT_DATE) AS DATE_COMPTE FROM COMPTAGE WHERE CPTR_ID = " & IdCompteur & " AND CMPT_RANG < " & _
                      RangCompte

            If recDateCompte Is Nothing Then
                Set recDateCompte = New ADODB.Recordset
            End If
            With recDateCompte
                If Not (.State = adStateClosed) Then
                    .Close
                End If
                'PAD 22102010
                   .CursorLocation = adUseClient
                   .Properties("Update Criteria").Value = adCriteriaTimeStamp
                'PAD 22102010
                .Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText

            'si on a un résultat (une date pour un compte antérieur), on vérifie s'il est bien antérieur
                If .RecordCount > 0 Then
                    .MoveFirst
                    If Not IsNull(!DATE_COMPTE) Then
                        If (CDate(DateCompte) <= CDate(!DATE_COMPTE)) Then DateCompteValide = 1
                    End If
                End If

            End With

        End If

        'on vérifie les dates postérieures à celle passée si demandé

        If bModif And DateCompteValide = 0 And RangCompte <> "" Then

            szSQL = ""
            szSQL = " SELECT MIN(CMPT_DATE) AS DATE_COMPTE FROM COMPTAGE WHERE CPTR_ID = " & IdCompteur & " AND CMPT_RANG > " & _
                                                                                                                RangCompte

            If recDateCompte Is Nothing Then
                Set recDateCompte = New ADODB.Recordset
            End If
            With recDateCompte
                If Not (.State = adStateClosed) Then
                    .Close
                End If
                'PAD 22102010
                   .CursorLocation = adUseClient
                   .Properties("Update Criteria").Value = adCriteriaTimeStamp
                'PAD 22102010
                .Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText

            'si on a un résultat (une date pour un compte postérieur), on vérifie s'il est bien postérieur
                If .RecordCount > 0 Then
                    .MoveFirst
                    If Not IsNull(!DATE_COMPTE) Then
                        If (CDate(DateCompte) >= CDate(!DATE_COMPTE)) Then DateCompteValide = 2
                    End If
                End If

            End With

        End If

        'on vérifie que, si le compteur où l'on fait ce compte est rattaché à une clause,
        'la date de compte n'est pas inférieure à la date d'effet de la clause

        If DateCompteValide = 0 Then

            szSQL = ""
            szSQL = " SELECT CLAU_DATE_EFFE FROM CLAUSE WHERE CPTR_ID = " & IdCompteur

            If recDateCompte Is Nothing Then
                Set recDateCompte = New ADODB.Recordset
            End If
            With recDateCompte
                If Not (.State = adStateClosed) Then
                    .Close
                End If
                'PAD 22102010
                   .CursorLocation = adUseClient
                   .Properties("Update Criteria").Value = adCriteriaTimeStamp
                'PAD 22102010
                .Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText

            'si on a un résultat (une date pour un compte antérieur), on vérifie s'il est bien antérieur
                If .RecordCount > 0 Then
                    .MoveFirst
                    While Not .EOF And DateCompteValide = 0
                        If CDate(DateCompte) < CDate(!CLAU_DATE_EFFE) Then
                            DateCompteValide = 3
                        End If
                        .MoveNext
                    Wend
                End If

            End With
        End If

        End Function             
                 */
                #endregion
                return modelStateError;
            }
        }

        public VMComptage SaveComptage(VMComptage viewModelComptage)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Set Char(1) Boolean Fields
                        viewModelComptage.CMPT_VERI = viewModelComptage.CMPT_VERI_BOOL.ToStrBool();

                        Comptage model = null;
                        if (viewModelComptage.CMPT_RANG == 0)
                        {
                            model = GetModelForInsert<VMComptage, Comptage>(_context, viewModelComptage);
                            model.CMPT_DATE_CREA = DateTime.Now;
                            model.CMPT_RANG = getNewRank(viewModelComptage.CPTR_ID);
                        }
                        else
                        {
                            model = GetModelForUpdate<VMComptage, Comptage>(_context, viewModelComptage, item => item.CPTR_ID == viewModelComptage.CPTR_ID
                            && item.CMPT_RANG == viewModelComptage.CMPT_RANG);
                        }
                        model.CMPT_DATE_MODI = DateTime.Now;
                        model.CMPT_OPER_CODE = CurrentUser.UserLogin;

                        // Mettre à jour les données compteur
                        MAJCompteurFromComptage(_context, viewModelComptage);

                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();

                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de CPTR_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Comptage, VMComptage>(model, viewModelComptage);

                        //Commit de la transaction
                        dbContextTransaction.Commit();

                        return viewModelComptage;
                    }
                    catch
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }
        private decimal getNewRank(decimal idCompteur)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Comptage> listModel = _context.Comptage.Where(t => t.CPTR_ID == idCompteur).ToList();
                if (listModel.Any() == false)
                {
                    return 1;
                }
                decimal maxExistingRank = listModel.OrderByDescending(t => t.CMPT_RANG).FirstOrDefault().CMPT_RANG;
                return maxExistingRank + 1;
            }
        }
        /// <summary>
        /// Met à jour les données du compteur à partir du comptage en cours
        /// Equivalent fonction VB6 MAJCompteur de l'écran frmComptes
        /// On passe le EFDbContext car ce service sera appelée dans la trasaction de SaveComptage
        /// </summary>
        /// <param name="vmComptage"></param>
        /// <returns></returns>
        public void  MAJCompteurFromComptage(EFDbContext _context, VMComptage vmComptage)
        {
            //bool bResult = false;

            DateTime? DateDernierCompte = null;
            DateTime? DateDernierCompteHertz = null;
            DateTime? DateDernierCompteNHertz = null;
            // SST 11/047/2017  : On ne fait pas deux méthodes séparées
            // comme dans Vb6  frmComptes (MAJCompteur) qui prépare l'objet
            // CompteurDepuisCompte et ensuite appelle STIComptes.MAJCompteur
            // en lui passant CompteurDepuisCompte
            // dans GDM Web, à partir du comptage en entrée, on fait la mise à jour
            // en une seule phase du compteur

            // Extraire le compteur depuis le comptage
            Compteur modelCompteur = _context.Compteur.FirstOrDefault(c => c.CPTR_ID == vmComptage.CPTR_ID);

            // Extraire le ViewModelCompteur compteur depuis le model Compteur
            VMCompteur vmCompteur = _mappingContext.GetViewModel<Compteur, VMCompteur>(modelCompteur);

            // Variables locales avant la mise à jour
            DateDernierCompte = vmCompteur.CPTR_DATE_DERN_CMPT;
            DateDernierCompteHertz = vmCompteur.CPTR_DATE_DERN_HERT;
            DateDernierCompteNHertz = vmCompteur.CPTR_DATE_DERN_NHER;

            // On met à jour les données du compteur à partir du comptage en cours
            modelCompteur.CPTR_DATE_DERN_CMPT = vmComptage.CMPT_DATE;

            // On met à jour les montants en fionction du type du compteur
            switch (modelCompteur.TYCT_CODE)
            {
                case CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES:
                    modelCompteur.CPTR_CUMU_ENTR = vmComptage.CMPT_ENTR.GetDecimalValue();
                    break;
                case CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES:

                    // La chaîne  (valable pour les compteur type PASSAGE)
                    // est ce qu'ele est hertézienen ou pas ?


                    // Extraire l'entity chaine depuis le service de tables de références
                    List<VMChaine> listChaine = _serviceTabRef.LoadTabRefFromDataStore<VMChaine>();
                    VMChaine comptageChaine = listChaine.FirstOrDefault(c => c.CHAI_CODE == vmComptage.CHAI_CODE);
                    bool chaineIsHertezienne = false;
                    if (comptageChaine != null)
                    {
                        chaineIsHertezienne = comptageChaine.CHAI_HERT.IsTrue();
                    }

                    if (chaineIsHertezienne)
                    {
                        // si hertzien, on cumule 1 compte
                        modelCompteur.CPTR_CUMU_HERT = modelCompteur.CPTR_CUMU_HERT.GetDecimalValue() + 1;
                        // modelCompteur.CPTR_CUMU_NHER = 0;  !!!  SST : Surtout ne pas affecter !!!! on n'affecte pas car on doit cumuler X + 0 = 0
                        // on cumule le montant correspondant
                        modelCompteur.CPTR_CUMU_MONT_HERT = modelCompteur.CPTR_CUMU_MONT_HERT.GetDecimalValue() + vmComptage.CMPT_PASS_MONT_CESS.GetDecimalValue();
                        //modelCompteur.CPTR_CUMU_MONT_NHER = 0  !!! SST : Surtout ne pas affecter !!!! on n'affecte pas car on doit cumuler X + 0 = 0

                        // on met à jour la date de dernier passage hertzien
                        if (modelCompteur.CPTR_CUMU_HERT.GetDecimalValue() != 0 || vmComptage.IsNewComptage == false)
                        {
                            if (vmComptage.CMPT_DATE > DateDernierCompteHertz)
                            {
                                modelCompteur.CPTR_DATE_DERN_HERT = vmComptage.CMPT_DATE;
                            }
                            else
                            {
                                modelCompteur.CPTR_DATE_DERN_HERT = DateDernierCompteHertz;
                            }

                            if (DateDernierCompteNHertz > modelCompteur.CPTR_DATE_DERN_HERT)
                            {
                                DateDernierCompte = DateDernierCompteNHertz;
                            }
                            else
                            {
                                DateDernierCompte = modelCompteur.CPTR_DATE_DERN_HERT;
                            }
                        }
                    }
                    else
                    {
                        // si non hertzien
                        // modelCompteur.CPTR_CUMU_HERT = 0  !!!SST : Surtout ne pas affecter !!!!on n'affecte pas car on doit cumuler X + 0 = 0
                        modelCompteur.CPTR_CUMU_NHER = modelCompteur.CPTR_CUMU_NHER.GetDecimalValue() + 1;

                        // modelCompteur.CPTR_CUMU_MONT_HERT = 0 !!!SST : Surtout ne pas affecter !!!!on n'affecte pas car on doit cumuler X + 0 = 0

                        // on cumule le montant correspondant
                        modelCompteur.CPTR_CUMU_MONT_NHER = modelCompteur.CPTR_CUMU_MONT_NHER.GetDecimalValue() + vmComptage.CMPT_PASS_MONT_CESS.GetDecimalValue();

                        // on met à jour la date de dernier passage non hertzien
                        if (modelCompteur.CPTR_CUMU_NHER.GetDecimalValue() != 0 || vmComptage.IsNewComptage == false)
                        {
                            if (vmComptage.CMPT_DATE > DateDernierCompteNHertz)
                            {
                                modelCompteur.CPTR_DATE_DERN_NHER = vmComptage.CMPT_DATE;
                            }
                            else
                            {
                                modelCompteur.CPTR_DATE_DERN_NHER = DateDernierCompteNHertz;
                            }
                            if (modelCompteur.CPTR_DATE_DERN_NHER > DateDernierCompteHertz)
                            {
                                modelCompteur.CPTR_DATE_DERN_CMPT = modelCompteur.CPTR_DATE_DERN_NHER;
                            }
                            else
                            {
                                modelCompteur.CPTR_DATE_DERN_CMPT = DateDernierCompteHertz;
                            }
                        }
                    }
                    break;

                case CST_Compteurs.STI_TYPE_COMPTEUR_RESULTATS:
                    modelCompteur.CPTR_CUMU_RESU = vmComptage.CMPT_REVE_PROD;
                    modelCompteur.CPTR_CUMU_COUT = vmComptage.CMPT_COUT_FILM;
                    modelCompteur.CPTR_CUMU_BENE = vmComptage.CMPT_BENE;
                    modelCompteur.CPTR_CUMU_SIGN = vmComptage.CMPT_SIGN;
                    break;
            }
            #region codeVb6AfficheSelection
            /*
             * 
Public Sub AfficheSelection()

    On Error GoTo AfficheSelection_err

    With recListe
    'on récupère l'id du compte sélectionné
        IdCompte = mshListe.TextMatrix(mshListe.RowSel, 0)
        
        'IdCompte = mshListe.TextMatrix(mshListe.Rows - 1, 0)
    
    'on va chercher l'enregistrement correspondant pour renseigner les champs correspondants
        If .RecordCount > 0 Then
            .MoveFirst
            If IdCompte <> "" Then
                .Find ("CMPT_RANG ='" & IdCompte & "'")
                Call AfficheTextBox(txtCompte, !CMPT_DATE)
                txtEntrees.Text = !CMPT_ENTR
                cboChaine.Text = TesterNull(!CHAI_LIBE, "")
                txtMontantCession.Text = Replace(!CMPT_PASS_MONT_CESS, ".", ",")
                txtCout.Text = CDbl(Replace(!CMPT_COUT_FILM, ".", ","))
                txtRNPP.Text = Replace(!CMPT_REVE_PROD, ".", ",")
                txtBenef.Text = Replace(!CMPT_BENE, ".", ",")
                txtSalle.Text = Replace(!CMPT_SALL, ".", ",")
                txtTele.Text = Replace(!CMPT_TV, ".", ",")
                txtVideo.Text = Replace(!CMPT_VIDE, ".", ",")
                txtExpt.Text = Replace(!CMPT_EXPT, ".", ",")
                txtSF.Text = Replace(!CMPT_SFIN, ".", ",")
                txtAutres.Text = Replace(!CMPT_AUTR, ".", ",")
                chkComptesVerifies.Value = IIf(!CMPT_VERI = "N", vbUnchecked, vbChecked)
                txtCommentaire.Text = TesterNull(!CMPT_COMM, "")
                txtOperateur.Text = !CMPT_OPER_CODE
                Call AfficheTextBox(txtCreation, !CMPT_DATE_CREA)
                Call AfficheTextBox(txtModif, !CMPT_DATE_MODI)
                If !CMPT_SIGN = STI_POSITIF Then
                    optResultat(0).Value = True
                Else
                    optResultat(1).Value = True
                End If
                DoEvents
            End If
        Else
            MiseABlanc
        End If
End With
*/
            #endregion
            #region frmComptes.MAJCompteur
            /*
            Private Function MAJCompteur(tCompteur1 As CompteurDepuisCompte, IdCompteur1 As String) As Boolean

                On Error GoTo Ajout_err

                MAJCompteur = False

                With tCompteur1
                'récupération des valeurs de l'écran et utiles pour le compteur
                    .Id = IdCompteur1
                    .DateDernierCompte = DateValide(txtCompte.Text)
                    Select Case TypeCompteur
                        Case STI_TYPE_COMPTEUR_ENTREES
                            .CumulEntree = txtEntrees.Text
                        Case STI_TYPE_COMPTEUR_PASSAGES
                            If txtChaineH.Text = STI_CHAINE_HERTZIEN Then
                            'si hertzien, on cumule 1 compte
                                .CumulHertzien = 1
                                .CumulNonHertzien = 0
                            'on cumule le montant correspondant
                                If txtMontantCession.Text = "" Then
                                    .CumulMontantHertzien = 0
                                Else
                                    .CumulMontantHertzien = Replace(ConvertitTexteEnCurrency(txtMontantCession.Text), ",", ".")
                                End If
                                .CumulMontantNonHertzien = 0
                            'on met à jour la date de dernier passage hertzien
                                If CDate(.DateDernierCompte) > CDate(TesterChaineVide(DateDernierCompteHertz, "0")) Then
                                    .DateDernierPassageHertzien = .DateDernierCompte
                                Else
                                    .DateDernierPassageHertzien = DateDernierCompteHertz
                                End If
                                If CDate(TesterChaineVide(DateDernierComptenonHertz, "0")) > CDate(TesterChaineVide(.DateDernierPassageHertzien, "0")) Then
                                    DateDernierCompte = DateDernierComptenonHertz
                                Else
                                    DateDernierCompte = .DateDernierPassageHertzien
                                End If

                            Else
                            'si non hertzien
                                .CumulHertzien = 0
                            ' on cumule 1 compte
                                .CumulNonHertzien = 1
                                .CumulMontantHertzien = 0
                            'on cumule le montant correspondant
                                If txtMontantCession.Text = "" Then
                                    .CumulMontantNonHertzien = 0
                                Else
                                    .CumulMontantNonHertzien = Replace(ConvertitTexteEnCurrency(txtMontantCession.Text), ",", ".")
                                End If

                            'on met à jour la date de dernier passage non hertzien



                                If CDate(.DateDernierCompte) > CDate(TesterChaineVide(DateDernierComptenonHertz, "0")) Then
                                    .DateDernierPassageNonHertzien = .DateDernierCompte
                                Else
                                    .DateDernierPassageNonHertzien = DateDernierComptenonHertz
                                End If
                                If CDate(TesterChaineVide(.DateDernierPassageNonHertzien, "0")) > CDate(TesterChaineVide(DateDernierCompteHertz, "0")) Then
                                    .DateDernierCompte = .DateDernierPassageNonHertzien
                                Else
                                    .DateDernierCompte = DateDernierCompteHertz
                                End If



                            End If
                        Case STI_TYPE_COMPTEUR_RESULTATS

                            .CumulCout = Replace(ConvertitTexteEnCurrency(txtCout.Text), ",", ".")
                            .CumulResultat = Replace(ConvertitTexteEnCurrency(txtRNPP.Text), ",", ".")
                            .CumulBenef = Replace(ConvertitTexteEnCurrency(txtBenef.Text), ",", ".")
                            .Signe = IIf(optResultat(0).Value = True, STI_POSITIF, STI_NEGATIF)
                    End Select

                    'maj dans la table compteur si la date de ce compte est postérieure à la date du dernier compte
                    ' Sauf pour les comptes de type Passage
                    If TypeCompteur <> STI_TYPE_COMPTEUR_PASSAGES And TypeCompteur <> STI_TYPE_COMPTEUR_RESULTATS Then
                        If TesterNull(DateDernierCompte, "") = "" Then
                            MAJCompteur = True
                        ElseIf CDate(.DateDernierCompte) >= CDate(DateDernierCompte) Then
                            MAJCompteur = True
                        End If
                    Else
                        If CDate(TesterChaineVide(.DateDernierCompte, "0")) >= CDate(TesterChaineVide(DateDernierCompte, "0")) Then
                            '
                        Else
                            .DateDernierCompte = DateDernierCompte
                        End If
                        MAJCompteur = True
                    End If
                End With

            Ajout_fin:
                On Error GoTo 0
                Err.Clear
                Screen.MousePointer = vbDefault
                Exit Function
            Ajout_err:
                Select Case Err.Number
                    Case 0
                        '
                    Case Else
                        MessageStatus Err.Number & ":" & Err.Description, Err.Source, vbBlack
                End Select
                MAJCompteur = False
                Resume Ajout_fin
                Resume
            End Function

             */
            #endregion
            #region STICompte.MAJCompteur
            /*
             Public Function MAJCompteur(DonneesCompteur As CompteurDepuisCompte, 
             TypeCompteur As String, Optional Modif As Boolean = False) As Boolean
    
    Dim szSQL As String
    Dim recCompteur As Recordset
    
    On Error GoTo MAJCompteur_Err

    MAJCompteur = False
    
    With DonneesCompteur

        szSQL = ""
        szSQL = " SELECT * FROM COMPTEUR WHERE CPTR_ID = '" & .Id & "'"
        
        If recCompteur Is Nothing Then
            Set recCompteur = New ADODB.Recordset
        End If
        
        If Not (recCompteur.State = adStateClosed) Then
            recCompteur.Close
        End If
        'PAD 22102010
           recCompteur.CursorLocation = adUseClient
           recCompteur.Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        recCompteur.Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
           
        recCompteur!CPTR_DATE_DERN_CMPT = .DateDernierCompte
        Select Case TypeCompteur
            Case STI_TYPE_COMPTEUR_ENTREES
                recCompteur!CPTR_CUMU_ENTR = .CumulEntree
            Case STI_TYPE_COMPTEUR_PASSAGES
                recCompteur!CPTR_CUMU_HERT = recCompteur!CPTR_CUMU_HERT + .CumulHertzien
                recCompteur!CPTR_CUMU_NHER = recCompteur!CPTR_CUMU_NHER + .CumulNonHertzien
                recCompteur!CPTR_CUMU_MONT_HERT = recCompteur!CPTR_CUMU_MONT_HERT + Replace(TesterChaineVide(.CumulMontantHertzien, 0), ".", ",")
                recCompteur!CPTR_CUMU_MONT_NHER = recCompteur!CPTR_CUMU_MONT_NHER + Replace(TesterChaineVide(.CumulMontantNonHertzien, 0), ".", ",")
                If .CumulNonHertzien <> 0 Or Modif Then recCompteur!CPTR_DATE_DERN_NHER = TesterChaineVide(.DateDernierPassageNonHertzien)
                If .CumulHertzien <> 0 Or Modif Then recCompteur!CPTR_DATE_DERN_HERT = TesterChaineVide(.DateDernierPassageHertzien)
            Case STI_TYPE_COMPTEUR_RESULTATS
                recCompteur!CPTR_CUMU_RESU = .CumulResultat
                recCompteur!CPTR_CUMU_COUT = .CumulCout
                recCompteur!CPTR_CUMU_BENE = .CumulBenef
                recCompteur!CPTR_CUMU_SIGN = .Signe
        End Select
        
        recCompteur.Update
        
    End With

    
    MAJCompteur = True
    
             */
            #endregion



        }

        public VMComptage Delete(EFDbContext _context, VMComptage item)
        {
            // SST 11/07/2017 --> A faire toute la partie region vb6
            #region codeVB6frmComptes.cmdSupprimer_Click
            /*
             
Private Sub cmdSupprimer_Click()

    Dim recRecupDonneesDernierCompte    As Recordset
    Dim DateCompteHertzien              As Variant
    Dim DateCompteNonHertzien           As Variant

    On Error GoTo cmdSupprimer_Click_Err

    Action = tacSuppression

    MessageStatus ""

'la suppression est toujours possible pour le type "Passages", seulement sur le dernier compte pour les autres types
    If (IdCompte = cCompte.RecupRangCompte(IdCompteur) - 1) Or _
                                                                    TypeCompteur = STI_TYPE_COMPTEUR_PASSAGES Then
    'récupération des données du compte précédent si type de compteur n'est pas "Passages"
        Set recRecupDonneesDernierCompte = cCompte.RecupDonneesCompte(IdCompteur, "", 0, IdCompte - 1)
    'sauvegarde des anciennes valeurs pour pouvoir les prendre en compte lors de la MAJ du compteur
        With tCompteur
            .Id = IdCompteur
        'si le recordset ne renvoie rien, on réinitialise tout
            If recRecupDonneesDernierCompte.RecordCount = 0 And TypeCompteur <> STI_TYPE_COMPTEUR_PASSAGES Then
                .DateDernierCompte = Null
                .CumulEntree = 0
                .CumulCout = 0
                .CumulResultat = 0
                .CumulBenef = 0
                .CumulMontantNonHertzien = 0
                .CumulMontantHertzien = 0
                .CumulHertzien = 0
                .CumulNonHertzien = 0
                .DateDernierPassageHertzien = Null
                .DateDernierPassageNonHertzien = Null
        'sinon on met à jour les bonnes données
            Else
                Select Case TypeCompteur
                    Case STI_TYPE_COMPTEUR_ENTREES
                        .DateDernierCompte = recRecupDonneesDernierCompte!CMPT_DATE
                        .CumulEntree = recRecupDonneesDernierCompte!CMPT_ENTR
                        .CumulCout = 0
                        .CumulResultat = 0
                        .CumulBenef = 0
                        .CumulMontantNonHertzien = 0
                        .CumulMontantHertzien = 0
                        .CumulHertzien = 0
                        .CumulNonHertzien = 0
                        .DateDernierPassageHertzien = Null
                        .DateDernierPassageNonHertzien = Null
                    Case STI_TYPE_COMPTEUR_PASSAGES
                        .DateDernierCompte = cCompte.RecupDateDernierCompte(IdCompteur, IdCompte)
                        .CumulEntree = 0
                        .CumulCout = 0
                        .CumulResultat = 0
                        .CumulBenef = 0
                    'on modifie les dates de dernier passage hertzien et non hertzien si besoin
                        If Not IsNull(.DateDernierCompte) Then
                            DateCompteHertzien = cCompte.RecupDateDernierPassage(IdCompteur, IdCompte, STI_OUI, _
                                                                                                    CDate("01/01/1900"))
                            DateCompteNonHertzien = cCompte.RecupDateDernierPassage(IdCompteur, IdCompte, STI_NON, _
                                                                                                    CDate("01/01/1900"))
'                            If Not IsNull(DateCompteHertzien) Then .DateDernierPassageHertzien = DateCompteHertzien
'                            If Not IsNull(DateCompteNonHertzien) Then .DateDernierPassageNonHertzien = DateCompteNonHertzien
                            .DateDernierPassageHertzien = DateCompteHertzien
                            .DateDernierPassageNonHertzien = DateCompteNonHertzien
                        Else
                            .DateDernierPassageHertzien = vbNullString
                            .DateDernierPassageNonHertzien = vbNullString
                        End If
                        If txtChaineH.Text = STI_CHAINE_HERTZIEN Then
                            .CumulMontantHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                            .CumulHertzien = -1
                            .CumulNonHertzien = 0
                        Else
                            .CumulMontantNonHertzien = -(ConvertitTexteEnCurrency(TesterChaineVide(txtMontantCession.Text, 0)))
                            .CumulHertzien = 0
                            .CumulNonHertzien = -1
                        End If
                    Case STI_TYPE_COMPTEUR_RESULTATS
                        .DateDernierCompte = recRecupDonneesDernierCompte!CMPT_DATE
                        .CumulEntree = 0
                        .CumulCout = recRecupDonneesDernierCompte!CMPT_COUT_FILM
                        .CumulResultat = recRecupDonneesDernierCompte!CMPT_REVE_PROD
                        .CumulBenef = recRecupDonneesDernierCompte!CMPT_BENE
                        .CumulMontantNonHertzien = 0
                        .CumulMontantHertzien = 0
                        .CumulHertzien = 0
                        .CumulNonHertzien = 0
                        .DateDernierPassageHertzien = Null
                        .DateDernierPassageNonHertzien = Null
                End Select
            End If
        End With
    'on demande la confirmation de la suppression du compteur
        If MsgBox("Voulez-vous vraiment supprimer le compte sélectionné ?", vbYesNo + vbQuestion, App.ProductName) = vbYes Then
            Call Suppression(tCompteur)
        End If
    Else
        MessageStatus "Vous ne pouvez supprimer que le dernier compte."
    End If
    
             */
            #endregion
            #region codeVB6frmComptes.Suppression
            /*
    Public Sub Suppression(tCompteur As CompteurDepuisCompte)

    On Error GoTo Suppression_Err

    Screen.MousePointer = vbHourglass
    MessageStatus "", vbBlack
    
'on vérifie d'abord que, si le type de compteur est résultats ou entrées,
'le compte n'est pas en prise avec un décompte
    If TypeCompteur <> STI_TYPE_COMPTEUR_PASSAGES And cCompte.ExisteDecompte(IdCompteur, IdCompte) Then
        MessageStatus "Ce compte ne peut être supprimé car en prise avec un décompte.", vbCritical + vbOKOnly
    Else
        If cCompte.SuppressionCompte(IdCompteur, IdCompte, tCompteur, TypeCompteur, True) <> 0 Then
            MessageStatus "Problème dans la transaction, opération non validée !!!"
            MsgBox "Problème dans la transaction, opération non validée !!!"
        Else
        'on charge la liste mise à jour
            Call ChargeListe
        'on affiche la sélection
            Call AfficheSelection
        End If
    End If

             */
            #endregion
            #region STICompte.SuppressionCompte
            /*
             Public Function SuppressionCompte(ByVal IdCompteur As String, ByVal IdCompte As String, tCompteur As CompteurDepuisCompte, _
                                                                    TypCompteur As String, MAJ As Boolean) As Integer
    Dim szSQL As String
    Dim lNbEnreg As Long
    On Error GoTo SuppressionCompte_ERR
    SuppressionCompte = 1
    cn.BeginTrans
    szSQL = " DELETE FROM COMPTAGE WHERE CPTR_ID = " & IdCompteur & " AND CMPT_RANG = " & IdCompte
    cn.Execute szSQL, lNbEnreg
    If lNbEnreg = 0 Then RaiseError 3201, "STICompte.SuppressionCompte"
    ' si on est ici, c'est que tout s'est bien passe
    SuppressionCompte = 0
             */
            #endregion

            string ChaineSQL = " DELETE FROM COMPTAGE ";
            ChaineSQL += $" WHERE CPTR_ID = {item.CPTR_ID}";
            ChaineSQL += $" AND CMPT_RANG  = {item.CMPT_RANG}";
            _context.Database.ExecuteSqlCommand(ChaineSQL);

            return item;
        }
        public void Delete(EFDbContext _context, decimal? idCompteur)
        {
            #region SuppressionComptes VB STICOMPTEUR
            /*
             Public Sub SuppressionComptes(ByVal id As String)
    
    Dim szSQL As String
    
    On Error GoTo SuppressionComptes_ERR
            
    szSQL = "DELETE FROM COMPTAGE WHERE CPTR_ID = " & id
    cn.Execute szSQL
    
             */
            #endregion
            string ChaineSQL = " DELETE FROM COMPTAGE ";
            ChaineSQL += $" WHERE CPTR_ID = {idCompteur}";
            _context.Database.ExecuteSqlCommand(ChaineSQL);

        }
        public DateTime? RecupDatePremierCompte(decimal idCompteur)
        {
            DateTime? returnValue = null;
            /*
             Public Function RecupDatePremierCompte(IdCompteur As String) As Date

    Dim szSQL As String
    Dim recCompte1 As Recordset
    On Error GoTo RecupDatePremierCompte_Err

    RecupDatePremierCompte = CDate("01/01/1900")

    szSQL = ""
    szSQL = " SELECT MIN(CMPT_DATE) AS DATE_PREM_CMPT FROM COMPTAGE WHERE CPTR_ID = " & IdCompteur

              */
            using (EFDbContext _context = new EFDbContext())
            {
                List<Comptage> modelList = _context.Comptage.Where(c => c.CPTR_ID == idCompteur).ToList();
                if (modelList != null && modelList.Any())
                {
                    returnValue = modelList.Min(c => c.CMPT_DATE);
                }
            }
            return returnValue;
        }
        public DateTime? RecupDateDernierCompte(decimal? idCompteur)
        {
            DateTime? returnValue = null;

            using (EFDbContext _context = new EFDbContext())
            {
                List<Comptage> modelList = _context.Comptage.Where(c => c.CPTR_ID == idCompteur).ToList();
                if (modelList != null && modelList.Any())
                {
                    returnValue = modelList.Max(c => c.CMPT_DATE);
                }
            }
            return returnValue;
        }
        public DateTime? RecupDateDernierPassage(decimal? IdCompteur, decimal? IdCompte, string sti_O_N, DateTime? DateCompteCourant)
        {
            #region RecupDateDernierPassage VB6
            /*
             Public Function RecupDateDernierPassage(IdCompteur As String, IdCompte As String, Hertzien As String, _
                                                                                    DateCompteCourant As Date) As Variant
    
    Dim szSQL As String
    Dim recCompt As Recordset
    
    On Error GoTo RecupDateDernierPassage_Err

    
    
    szSQL = ""
    szSQL = " SELECT MAX(CMPT_DATE) AS DATE_COMPTE FROM COMPTAGE " & _
            " LEFT JOIN CHAINE ON CHAINE.CHAI_CODE = COMPTAGE.CHAI_CODE " & _
            " WHERE CPTR_ID = " & IdCompteur & " AND CMPT_RANG <> " & IdCompte
            If Hertzien = "O" Then
                szSQL = szSQL & " AND CHAI_HERT = '" & Hertzien & "' "
            Else
                szSQL = szSQL & " AND CHAI_HERT IS NULL "
            End If
    If recCompt Is Nothing Then
        Set recCompt = New ADODB.Recordset
    End If
    With recCompt
        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
        If .RecordCount > 0 Then
            .MoveFirst
            If DateCompteCourant <> CDate("01/01/1900") Then
                If DateCompteCourant > TesterNull(!DATE_COMPTE, CDate("01/01/1900")) Then
                    RecupDateDernierPassage = DateCompteCourant
                Else
                    RecupDateDernierPassage = !DATE_COMPTE
                End If
            Else
                RecupDateDernierPassage = !DATE_COMPTE
            End If
        End If
    End With
        
RecupDateDernierPassage_Fin:
    On Error GoTo 0
    Err.Clear
    Exit Function
             */
            #endregion
            DateTime? DateDernierPassage = null;
            using (EFDbContext _context = new EFDbContext())
            {

                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT MAX(CMPT_DATE) AS DATE_COMPTE");
                strSQL.AppendLine("FROM COMPTAGE ");
                strSQL.AppendLine(" LEFT JOIN CHAINE ON CHAINE.CHAI_CODE = COMPTAGE.CHAI_CODE ");
                strSQL.AppendLine($" WHERE CPTR_ID ={IdCompteur} AND CMPT_RANG <> {IdCompte}");
                if (sti_O_N == "O")
                    strSQL.AppendLine($" AND CHAI_HERT = '{sti_O_N}'");
                else
                    strSQL.AppendLine(" AND CHAI_HERT IS NULL ");

                string sqlDb = $"{strSQL.ToString()}";
                VMComptage cptagDernierPassage = _context.Database.SqlQuery<VMComptage>(sqlDb).FirstOrDefault();
                if (cptagDernierPassage != null)
                {
                    #region voir avec sst
                    /*
                     If DateCompteCourant <> CDate("01/01/1900") Then
                If DateCompteCourant > TesterNull(!DATE_COMPTE, CDate("01/01/1900")) Then
                    RecupDateDernierPassage = DateCompteCourant
                Else
                    RecupDateDernierPassage = !DATE_COMPTE
                End If
            Else
                RecupDateDernierPassage = !DATE_COMPTE
            End If
                     */
                    #endregion
                    if (DateCompteCourant != new DateTime(1900, 01, 01))
                    {
                        DateTime? DateDernierPassageParam = cptagDernierPassage.DATE_COMPTE == null ? new DateTime(1900, 01, 01) : cptagDernierPassage.DATE_COMPTE;
                        if (DateCompteCourant > DateDernierPassageParam)
                        {
                            DateDernierPassage = DateCompteCourant;
                        }
                        //else
                        //{
                        //    DateDernierPassage = cptagDernierPassage.DATE_COMPTE;
                        //}
                    }
                    else
                    {
                        DateDernierPassage = cptagDernierPassage.DATE_COMPTE;
                    }
                }
            }

            return DateDernierPassage;
        }

        public VMComptage UnCompte(decimal? idCompteur, decimal? idCompte)
        {
            VMComptage viewModel = null;
            if (idCompteur == null || idCompte == null)
            {
                return null;
            }
            else
            {
                using (EFDbContext _context = new EFDbContext())
                {
                    Comptage model = _context.Comptage.FirstOrDefault(c => c.CPTR_ID == idCompteur
                     && c.CMPT_RANG == idCompte);
                    if (model != null)
                    {
                        viewModel = _mappingContext.GetViewModel<Comptage, VMComptage>(model);
                    }
                }
                return viewModel;
            }
        }
        [BatchMethod(STIClass = "STICompte", Vb6Function = "isTraiter")]
        public bool IsCompteurTraiter(decimal? idCompteur, string stDateProg, string codeChaine)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine($" SELECT * FROM COMPTAGE where cptr_id ={idCompteur} and CHAI_CODE ='{codeChaine}' ");
                //strSQL.AppendLine($" and cmpt_date ='{stDateProg}'");
                //YTR 03/09/2018: Correction de la Comparaison des 2 dates
                strSQL.AppendLine($" and cmpt_date = CONVERT(DATETIME, '{stDateProg}', 103)");
                // List<VMComptage> listItem = _context.Database.SqlQuery<VMComptage>(strSQL.ToString())?.ToList();
                return _context.Database.SqlQuery<VMComptage>(strSQL.ToString()).Any();
                // return listItem.Count() > 0;
            }
        }

        [BatchMethod(STIClass = "frmListeCompters.FRM", Vb6Function = "AjoutCmp")]
        public VMComptage AjoutCmp(decimal idCompteur, DateTime dateDiff, string chaineDiff, string commentaire = "")
        {
            VMComptage viewModel = new VMComptage();
            viewModel.CPTR_ID = idCompteur;
            //viewModel.CMPT_RANG ne pas renseigner géré déjà dans Save
            viewModel.CMPT_DATE = dateDiff;
            //on ne récupère pas toutes les données, cela dépend du type du compteur
            viewModel.CMPT_ENTR = 0;
            viewModel.CHAI_CODE = chaineDiff;
            // SST et SDA 16/08/2047
            // On n'a  pas d'UI dans le barch, d'ou on prend le txtMontantCession ?
            //if txtMontantCession.Text = "" Then
            //    viewModel.CMPT_PASS_MONT_CESS = 0
            //else
            //    viewModel.CMPT_PASS_MONT_CESS = Replace(ConvertitTexteEnCurrency(txtMontantCession.Text), ",", ".")
            viewModel.CMPT_COUT_FILM = 0;
            viewModel.CMPT_REVE_PROD = 0;
            viewModel.CMPT_BENE = 0;
            viewModel.CMPT_SALL = 0;
            viewModel.CMPT_EXPT = 0;
            viewModel.CMPT_TV = 0;
            viewModel.CMPT_SFIN = 0;
            viewModel.CMPT_VIDE = 0;
            viewModel.CMPT_AUTR = 0;
            viewModel.CMPT_VERI = CST_Common.STI_NON;
            viewModel.CMPT_SIGN = null;

            //reste des données communes à tous les types de compteur
            viewModel.CMPT_COMM = commentaire;

            viewModel = SaveComptage(viewModel);
            return viewModel;

            #region codeVb6
            /*
    Private Function AjoutCmp(dateDiff As String, chaineDiff As String, Optional commentaire As String = "") As Boolean
        AjoutCmp = False
        With tCompte
        'données communes aux différents types de compteur
            .Id = IdCompteur
            .Rang = cCompte.RecupRangCompte(.Id)
            .DateCompte = dateDiff
            'on ne récupère pas toutes les données, cela dépend du type du compteur
            .CumulEntrees = 0
            .Chaine = chaineDiff
            If txtMontantCession.Text = "" Then
                .MontantCession = 0
            Else
                .MontantCession = Replace(ConvertitTexteEnCurrency(txtMontantCession.Text), ",", ".")
            End If
            .CoutFilm = 0
            .RNPP = 0
            .Benefices = 0
            .Sall = 0
            .Expt = 0
            .TV = 0
            .SF = 0
            .Video = 0
            .Autre = 0
            .CompteVerifie = STI_NON
            .Signe = Null

            'reste des données communes à tous les types de compteur
            If commentaire <> "" Then
                .commentaire = commentaire
            Else
                .commentaire = TesteQuotePourRequete(txtCommentaire.Text)
            End If
            .DateCreation = Date
            .DateModification = Date
            .Operateur = Operateur.Code



        'ajout dans la base
            Select Case cCompte.DateCompteValide(IdCompteur, .Rang, .DateCompte, False, cGestionComboTypeCompteur.LireComboBox = STI_TYPE_COMPTEUR_PASSAGES)
                Case 0
                'si la MAJ du compteur est possible (date du compte postérieure à la date de denier compte)
                    If MAJCompteur(tCompteur, IdCompteur, dateDiff) Then
                        AjoutCmp = cCompte.AjoutCompte(tCompte, True, tCompteur, cGestionComboTypeCompteur.LireComboBox)
                        If Not AjoutCmp Then MessageStatus "Problème dans la transaction, opération non validée !!!"
                    Else
                        MessageStatus "Date de compte non valide !!!"
                    End If
                Case 1
                    MessageStatus "La date de compte doit être supérieure à la date du dernier compte."
                Case 2
                    MessageStatus "La date de compte doit être inférieure à la date du compte suivant."
                Case 3
                    MessageStatus "La date de compte ne doit pas être inférieure à la date d'effet de la clause."
            End Select

        End With
            */
            #endregion
        }
    }
}
