using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.Enums.Core;
using Ngdm.App.Enums.Constants;
using Ngdm.App.ViewModels;
using Ngdm.App.Extensions;

namespace Ngdm.App.Business.Identifications
{
    public class ServiceIdentification : ServiceBase
    {
        #region comment
        /*
        //MMA : à récréer avec les proc stoc !! C'est pour ne pas se bloquer .
        //public static decimal IdentifiantTalent(EFDbContext _context, string societeCode)
        //{
        //    Ident_Talent idnt = _context.Ident_Talent.FirstOrDefault(m => m.SOCI_CODE == societeCode);
        //    decimal newid = ++idnt.IDTA_COMP;
        //    _context.Entry(idnt).State = System.Data.Entity.EntityState.Modified;
        //    return newid;
        //}

        /// <summary>
        /// MMA 10/03/2017
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="societeCode"></param>
        /// <returns></returns>
        public static decimal IdentifiantTalent(EFDbContext _context, string societeCode)
        {
            //szSQL = $" SELECT SOCI_CODE, IDTA_COMP FROM IDENT_TALENT WHERE SOCI_CODE = '{ societeCode }' ";
            using (EFDbContext _selectionContext = new EFDbContext())
            {
                //_selectionContext: Voir : http://stackoverflow.com/questions/8711712/detaching-entities-from-object-context
                decimal id = 0;
                //Ident_Talent identTalent = _selectionContext.Ident_Talent?.Where(i => i.SOCI_CODE == societeCode)?.FirstOrDefault();
                Ident_Talent identTalent= _selectionContext.Ident_Talent?.AsNoTracking()?.Single(i => i.SOCI_CODE == societeCode);
                //_context.Ident_Talent?.Where(i => i.SOCI_CODE == societeCode)?.FirstOrDefault();
                if (identTalent == null)
                {
                    //Ajouter le compteur d'ident talent.
                    id = getValeurInitialeCompteurTalent(_context, societeCode);
                    _context.Ident_Talent.Add(new Ident_Talent()
                    {
                        IDTA_COMP = id,
                        SOCI_CODE = societeCode
                    });
                }
                else
                {
                    id = ++identTalent.IDTA_COMP;
                    _context.Entry(identTalent).State = System.Data.Entity.EntityState.Modified;
                }
                return id;
            }
        }
        */
        #endregion
        public static decimal IdentifiantTalent(EFDbContext _context, string societeCode)
        {
            decimal id = 0;
            Ident_Talent identTalent = _context.Ident_Talent?.AsNoTracking()?.FirstOrDefault(i => i.SOCI_CODE == societeCode);
            string ChaineSQL = string.Empty;
            if (identTalent == null)
            {
                //Ajouter le compteur d'ident talent.
                id = getValeurInitialeCompteurTalent(_context, societeCode);
                ChaineSQL = "INSERT INTO dbo.Ident_Talent (IDTA_COMP,SOCI_CODE) ";
                ChaineSQL += $"VALUES ({id},'{societeCode}')";
            }
            else
            {
                id = identTalent.IDTA_COMP + 1;
                ChaineSQL = $"UPDATE dbo.Ident_Talent SET IDTA_COMP={id} WHERE SOCI_CODE = '{ societeCode }' ";
            }
            _context.Database.ExecuteSqlCommand(ChaineSQL);
            return id;

        }
        private static decimal getValeurInitialeCompteurTalent(EFDbContext _context, string CodeSociete, bool archive = false)
        {
            // szSQL = $" SELECT SOCI_INIT_ARCH FROM SOCIETE WHERE SOCI_CODE = '{ CodeSociete }' ";
            decimal? initVal = 0;
            if (archive)
                initVal = _context.Societe.FirstOrDefault(s => s.SOCI_CODE == CodeSociete).SOCI_INIT_ARCH;
            else
                initVal = _context.Societe.FirstOrDefault(s => s.SOCI_CODE == CodeSociete).SOCI_INIT_TALE;
            //*******************************************
            if (initVal == null)
                return 0; // MMA : Selon le code VB
                          // 'pas de societe trouvee
                          // 'le compteur est mis a un
                          //modValeurInitialeCompteurTalent = 0
            return initVal.Value;
        }

        public static decimal IdentifiantTalentArchive(EFDbContext _context, string societeCode)
        {
            decimal id = 0;
            Ident_Talent_Archive identTalentArchive = _context.Ident_Talent_Archive?.AsNoTracking()?.FirstOrDefault(i => i.SOCI_CODE == societeCode);
            string ChaineSQL = string.Empty;
            if (identTalentArchive == null)
            {
                //Ajouter le compteur d'ident talent archive.
                id = getValeurInitialeCompteurTalent(_context, societeCode, archive: true);
                ChaineSQL = "INSERT INTO dbo.Ident_Talent_Archive (IDTR_COMP,SOCI_CODE) ";
                ChaineSQL += $"VALUES ({id},'{societeCode}')";
            }
            else
            {
                id = identTalentArchive.IDTR_COMP + 1;
                ChaineSQL = $"UPDATE dbo.Ident_Talent_Archive SET IDTR_COMP={id} WHERE SOCI_CODE = '{ societeCode }' ";
            }
            _context.Database.ExecuteSqlCommand(ChaineSQL);
            return id;
        }


        public static decimal IdentifiantAffaire(EFDbContext _context, string SocieteDuCompteur, int AnneeDuCompteur, int MoisDuCompteur)
        {

            decimal IdentifiantAffaire;
            if ((AnneeDuCompteur > 0) && (AnneeDuCompteur < 9999))
            {
                if (modSocieteExiste(_context, SocieteDuCompteur))
                {
                    IdentifiantAffaire = Convert.ToDecimal(modIdentifiantAffaire11car(SocieteDuCompteur, AnneeDuCompteur, MoisDuCompteur));
                }
                else
                {
                    IdentifiantAffaire = 0;
                }

            }
            else
            {
                IdentifiantAffaire = 0;
            }




            return IdentifiantAffaire;
        }

        public static decimal? modRangDossier(EFDbContext _context, string societeCode, decimal TaleArchID, decimal? indexe)
        {
            /*lRetour = 0
    
            szSQL = " SELECT SOCI_CODE, TALE_ARCH_ID, RADO_COMP FROM RANG_Dossier WHERE SOCI_CODE='" & SocieteDuCompteur & "' AND TALE_ARCH_ID = " & TalentArchiveDuCompteur
    
            With recRangDossier
            .CursorLocation = adUseClient
            .Properties("Update Criteria").Value = adCriteriaTimeStamp
            .Open szSQL, _
                    cn, adOpenStatic, adLockPessimistic, adCmdText

        If (.BOF And .EOF) Then
            .AddNew
            !Soci_Code = SocieteDuCompteur
            !TALE_Arch_ID = TalentArchiveDuCompteur
            If PremIndexAuto <> "" Then
                If PremIndexAuto > C_COMPTEUR_VALINIT_DEFAUT Then
                    !RADO_COMP = PremIndexAuto
                    lRetour = PremIndexAuto
                Else
                    !RADO_COMP = C_COMPTEUR_VALINIT_DEFAUT
                    lRetour = C_COMPTEUR_VALINIT_DEFAUT
                End If
            Else
                !RADO_COMP = C_COMPTEUR_VALINIT_DEFAUT
                lRetour = C_COMPTEUR_VALINIT_DEFAUT
            End If
            .Update
            
        Else
            .MoveFirst
            If Val(PremIndexAuto) > Val(!RADO_COMP) Then
                !RADO_COMP = PremIndexAuto
            Else
                !RADO_COMP = !RADO_COMP + 1
            End If
            lRetour = !RADO_COMP
            .Update
        End If
        .Close
    End With
    modRangDossier = lRetour
*/
            List<VMRang_Dossier> listRang_Dossier = new List<VMRang_Dossier>();
            VMRang_Dossier unRangDoss = new VMRang_Dossier();
            StringBuilder strSQLSelect = new StringBuilder();
            StringBuilder strSQLFrom = new StringBuilder();
            StringBuilder strSQLWhere = new StringBuilder();
            // WHERE SOCI_CODE='" & SocieteDuCompteur & "' AND TALE_ARCH_ID = " & TalentArchiveDuCompteur
            strSQLSelect.AppendLine("SELECT SOCI_CODE, TALE_ARCH_ID, RADO_COMP");
            strSQLFrom.AppendLine(" FROM RANG_Dossier");
            strSQLWhere.AppendLine($"WHERE SOCI_CODE='{societeCode}' AND TALE_ARCH_ID ={TaleArchID}");
            string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
            listRang_Dossier = _context.Database.SqlQuery<VMRang_Dossier>(sqlDb).ToList();

            if (listRang_Dossier.Any())
            {
                unRangDoss = _context.Database.SqlQuery<VMRang_Dossier>(sqlDb).ToList().FirstOrDefault();
                if (indexe > unRangDoss.RADO_COMP)
                    unRangDoss.RADO_COMP = indexe;
                else
                    unRangDoss.RADO_COMP += 1;

                string ChaineSQL = $"UPDATE dbo.RANG_Dossier SET RADO_COMP={ unRangDoss.RADO_COMP} WHERE SOCI_CODE = '{societeCode}' AND TALE_ARCH_ID = {TaleArchID} ";
                _context.Database.ExecuteSqlCommand(ChaineSQL);

            }
            else
            {
                // addNew 
                unRangDoss.SOCI_CODE = societeCode;
                unRangDoss.TALE_ARCH_ID = TaleArchID;
                if (indexe != null)
                {
                    unRangDoss.RADO_COMP = (indexe > CST_Core.C_COMPTEUR_VALINIT_DEFAUT) ? indexe : CST_Core.C_COMPTEUR_VALINIT_DEFAUT;
                }
                else
                {
                    unRangDoss.RADO_COMP = CST_Core.C_COMPTEUR_VALINIT_DEFAUT;
                }
                string ChaineSQL = $"Insert into dbo.RANG_Dossier (RADO_COMP,TALE_ARCH_ID,SOCI_CODE)Values({ unRangDoss.RADO_COMP},{TaleArchID},'{societeCode}') ";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return unRangDoss.RADO_COMP;
        }

        public static bool modSocieteExiste(EFDbContext _context, string CodeSociete)
        {
            Societe listSOCI_CODE = new Societe();
            listSOCI_CODE = _context.Societe.FirstOrDefault(c => c.SOCI_CODE == CodeSociete);

            if (listSOCI_CODE == null)
            {
                //'pas de societe trouvee
                return false;
            }
            else
            {
                //'la societe existe
                return true;
            }

        }

        //        Public Function modIdentifiantAffaire11car(ByVal SocieteDuCompteur As String, ByVal AnneeDuCompteur As Long, ByVal MoisDuCompteur As String) As String
        //    modIdentifiantAffaire11car = AnneeDuCompteur & MoisDuCompteur & Format(modIdentifiantAffaire(SocieteDuCompteur, AnneeDuCompteur), "00000")
        //End Function

        public static string modIdentifiantAffaire11car(string SocieteDuCompteur, int AnneeDuCompteur, int MoisDuCompteur)
        {
            //String.Format("{0:00000}", value)
            return AnneeDuCompteur.ToString() + (MoisDuCompteur.ToString().Length == 1 ? "0" + MoisDuCompteur.ToString() : MoisDuCompteur.ToString())//(listTalent.COMP_CODE == null ? listTalent.COMP_CODE : "");
                + String.Format("{0:00000}", modIdentifiantAffaire(SocieteDuCompteur, AnneeDuCompteur));
        }
        public static string modIdentifiantBordereau11car(string SocieteDuCompteur, int AnneeDuCompteur, int MoisDuCompteur)
        {
            //String.Format("{0:00000}", value)
            return AnneeDuCompteur.ToString() + (MoisDuCompteur.ToString().Length == 1 ? "0" + MoisDuCompteur.ToString() : MoisDuCompteur.ToString())//(listTalent.COMP_CODE == null ? listTalent.COMP_CODE : "");
                + String.Format("{0:00000}", modIdentifiantBordereau(SocieteDuCompteur, AnneeDuCompteur));
        }
        //MCH : 05/05/2017
        public static decimal IdentifiantAyantDroit(EFDbContext _context, string societeCode)
        {
            decimal id = 0;
            Ident_AyantDroit identAyantDroit = _context.Ident_AyantDroit?.AsNoTracking()?.FirstOrDefault(i => i.SOCI_CODE == societeCode);
            string ChaineSQL = string.Empty;
            if (identAyantDroit == null)
            {
                //Ajouter le compteur d'ident Ayant Droit.
                id = CST_AyantDroit.C_COMPTEUR_VALINIT_AYANTDROIT;
                ChaineSQL = "INSERT INTO dbo.Ident_AyantDroit (IDAD_COMP) ";
                ChaineSQL += $"VALUES ({id})";
            }
            else
            {
                id = identAyantDroit.IDAD_COMP + 1;
                ChaineSQL = $"UPDATE dbo.Ident_AyantDroit SET IDAD_COMP={id} WHERE SOCI_CODE = '{ societeCode }' ";
            }
            _context.Database.ExecuteSqlCommand(ChaineSQL);
            return id;
        }

        public static decimal IdentifiantOeuvre(EFDbContext _context, int anneeDuCompteur)
        {
            string szSQL = string.Empty;
            decimal lRetour = 0;
            Ident_Oeuvre idt_oeuvre = _context.Ident_Oeuvre.Where(i => i.IDOE_ANNE == anneeDuCompteur)?.FirstOrDefault();
            string ChaineSQL = string.Empty;
            if (idt_oeuvre == null)
            {
                //Ajouter le compteur d'ident oeuvre.
                lRetour = CST_Identification.CST_COMPTEUR_VALINIT_DEFAUT;
                ChaineSQL = "INSERT INTO dbo.Ident_Oeuvre (IDOE_ANNE,IDOE_COMP) ";
                ChaineSQL += $"VALUES ({anneeDuCompteur},'{lRetour}')";
            }
            else
            {
                lRetour = idt_oeuvre.IDOE_COMP.Value + 1;
                ChaineSQL = $"UPDATE dbo.Ident_Oeuvre SET IDOE_COMP={lRetour} WHERE IDOE_ID = '{ idt_oeuvre.IDOE_ID }' ";
            }
            _context.Database.ExecuteSqlCommand(ChaineSQL);

            // Format de retour :
            string result = $"{CST_Identification.CST_COMPTEUR_OEUVRE}{anneeDuCompteur.ToString().Substring(1)}{lRetour.ToString(CST_Identification.CST_COMPTEUR_OEUVRE_FORMAT)}";
            return Convert.ToDecimal(result);
        }





        //----------------------------------------------------
        //        Public Function IdentifiantAffaire(ByVal SocieteDuCompteur As String, _
        //                    ByVal AnneeDuCompteur As String, ByVal MoisDuCompteur As String) As String


        //    On Error GoTo IdentifiantAffaire_Err


        //    If AnneeDuCompteur > 0 And AnneeDuCompteur< 9999 Then
        //        If modSocieteExiste(SocieteDuCompteur) Then
        //            IdentifiantAffaire = modIdentifiantAffaire11car(SocieteDuCompteur, AnneeDuCompteur, MoisDuCompteur)
        //        Else
        //            'la societe n'existe pas
        //            RaiseError 1002, "STIIdentifiantNumerique.IdentifiantAffaire"
        //            IdentifiantAffaire = 0

        //        End If
        //    Else
        //        'Erreur d'annee incorrecte
        //        RaiseError 1003, "STIIdentifiantNumerique.IdentifiantAffaire"
        //        IdentifiantAffaire = 0
        //    End If


        //IdentifiantAffaire_Fin:
        //    On Error GoTo 0
        //    Err.Clear
        //    Exit Function

        //IdentifiantAffaire_Err:
        //    IdentifiantAffaire = 0
        //    If Err.Number = sys_MAJconcurentielle Or Err.Number = sys_ErreurIntegriteRef Then
        //        'dans ce cas il faut relancer la tentative jusqu'au succès
        //        Resume
        //    Else
        //        Select Case Err.Number
        //            Case 1002
        //                ' rien à faire
        //            Case 1003
        //                ' rien à faire aussi
        //            'Case sys_ViolationDeContrainte
        //                ' n'a pas a etre gere
        //            Case sti_erreur To sti_erreur_max
        //                Err.Raise Err.Number, Err.Source, Err.Description
        //            Case Else
        //                RaiseError 1001, "STIIdentifiantNumerique.IdentifiantAffaire"
        //        End Select
        //    End If
        //    Resume IdentifiantAffaire_Fin
        //    Resume
        //End Function
        public static decimal? modIdentifiantAffaire(string SocieteDuCompteur, int AnneeDuCompteur)
        {

            using (EFDbContext _context = new EFDbContext())
            {

                List<VMIdent_Affaire> listIDENT_AFFAIRE = new List<VMIdent_Affaire>();
                VMIdent_Affaire unVMIDENT_AFFAIRE = new VMIdent_Affaire();
                Ident_Affaire unIDENT_AFFAIRE = new Ident_Affaire();
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder();

                strSQLSelect.AppendLine("SELECT SOCI_CODE, IDAF_ANNE, IDAF_COMP");
                strSQLFrom.AppendLine(" FROM IDENT_AFFAIRE");
                strSQLWhere.AppendLine($"WHERE SOCI_CODE='{SocieteDuCompteur}' AND IDAF_ANNE ={AnneeDuCompteur}");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                listIDENT_AFFAIRE = _context.Database.SqlQuery<VMIdent_Affaire>(sqlDb).ToList();

                if (listIDENT_AFFAIRE.Any() == false)
                {// addNew 
                    unIDENT_AFFAIRE.SOCI_CODE = SocieteDuCompteur;
                    unIDENT_AFFAIRE.IDAF_ANNE = AnneeDuCompteur;
                    unIDENT_AFFAIRE.IDAF_COMP = CST_Core.C_COMPTEUR_VALINIT_DEFAUT;

                    _context.Ident_Affaire.Add(unIDENT_AFFAIRE);

                    _context.SaveChanges();

                    //'pas de societe trouvee
                    return CST_Core.C_COMPTEUR_VALINIT_DEFAUT;
                }
                else
                {
                    unVMIDENT_AFFAIRE = _context.Database.SqlQuery<VMIdent_Affaire>(sqlDb).ToList().FirstOrDefault();

                    unIDENT_AFFAIRE.SOCI_CODE = unVMIDENT_AFFAIRE.SOCI_CODE;
                    unIDENT_AFFAIRE.IDAF_ANNE = unVMIDENT_AFFAIRE.IDAF_ANNE;
                    unIDENT_AFFAIRE.IDAF_COMP = unVMIDENT_AFFAIRE.IDAF_COMP++;



                    decimal? lRetour = unIDENT_AFFAIRE.IDAF_COMP + 1;
                    string ChaineSQL = $"UPDATE dbo.IDENT_AFFAIRE SET IDAF_COMP={ lRetour} WHERE SOCI_CODE = '{SocieteDuCompteur}' AND IDAF_ANNE = { AnneeDuCompteur } ";
                    _context.Database.ExecuteSqlCommand(ChaineSQL);

                    //   _context.Entry(unIDENT_AFFAIRE).State = System.Data.Entity.EntityState.Modified;
                    _context.SaveChanges();

                    //'.MoveFirst
                    return unVMIDENT_AFFAIRE.IDAF_COMP++;
                }



            }

        }
        public static decimal? modIdentifiantBordereau(string SocieteDuCompteur, int AnneeDuCompteur)
        {

            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = string.Empty;
                decimal lRetour = 0;
                Ident_Bordereau idt_Bordereau = _context.Ident_Bordereau
                    .Where(i => i.SOCI_CODE == SocieteDuCompteur && i.IDBO_ANNE == AnneeDuCompteur.ToString())?.FirstOrDefault();

                string ChaineSQL = string.Empty;
                if (idt_Bordereau == null)
                {
                    //Ajouter le ident du Bordereau .
                    lRetour = CST_Common.C_COMPTEUR_VALINIT_BORDEREAU;
                    ChaineSQL = "INSERT INTO dbo.Ident_Bordereau (SOCI_CODE,IDBO_ANNE,IDBO_COMP) ";
                    ChaineSQL += $"VALUES ('{SocieteDuCompteur}','{AnneeDuCompteur}',{lRetour})";
                }
                else
                {
                    lRetour = idt_Bordereau.IDBO_COMP.GetDecimalValue() + 1;
                    ChaineSQL = $"UPDATE dbo.Ident_Bordereau SET IDBO_COMP={lRetour} WHERE SOCI_CODE = '{ idt_Bordereau.SOCI_CODE }' ";
                    ChaineSQL += $" AND IDBO_ANNE = '{ idt_Bordereau.IDBO_ANNE }' ";
                    ChaineSQL += $" AND IDBO_COMP = { idt_Bordereau.IDBO_COMP } ";
                }
                _context.Database.ExecuteSqlCommand(ChaineSQL);

                return Convert.ToDecimal(lRetour);
            }
        }
        //public static string modIdentifiantContractant()
        //{

        //    using (EFDbContext _context = new EFDbContext())
        //    {

        //        List<VMIdent_Contractant> listIDENT_AFFAIRE = new List<VMIdent_Contractant>();
        //        VMIdent_Contractant unVMIdent_Contractant = new VMIdent_Contractant();
        //        Ident_Contractant unIdent_Contractant = new Ident_Contractant();
        //        StringBuilder strSQLSelect = new StringBuilder();
        //        StringBuilder strSQLFrom = new StringBuilder();
        //        StringBuilder strSQLWhere = new StringBuilder();

        //        strSQLSelect.AppendLine("SELECT IDCO_COMP");
        //        strSQLFrom.AppendLine(" FROM IDENT_CONTRACTANT");
        //        string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
        //        listIDENT_CONTRACTANT = _context.Database.SqlQuery<VMIdent_Contractant>(sqlDb).ToList();
        //        unVMIDENT_CONTRACTANT = _context.Database.SqlQuery<VMIdent_Contractant>(sqlDb).ToList().FirstOrDefault();
        //        if (listIDENT_CONTRACTANT.Count == 0)
        //        {// addNew 
        //            unIDENT_CONTRACTANT.IDCO_COMP = CST_Core.C_COMPTEUR_VALINIT_DEFAUT;

        //            _context.Ident_Affaire.Add(unIDENT_CONTRACTANT);
        //            //'pas de societe trouvee
        //            return CST_Core.C_COMPTEUR_VALINIT_DEFAUT.ToString();
        //        }
        //        else
        //        {
        //            unIDENT_CONTRACTANT.IDCO_COMP = unVMIDENT_CONTRACTANT.IDCO_COMP++;

        //            _context.Entry(unIDENT_CONTRACTANT).State = System.Data.Entity.EntityState.Modified;


        //            //'.MoveFirst
        //            return (unVMIDENT_CONTRACTANT.IDAF_COMP++).ToString();
        //        }



        //    }

        //}


        public static decimal IdentifiantContractant(EFDbContext _context)
        {
            decimal? id = 0;
            Ident_Contractant identContractant = _context.Ident_Contractant?.AsNoTracking()?.FirstOrDefault();
            string ChaineSQL = string.Empty;
            if (identContractant == null)
            {
                //Ajouter le compteur d'ident Contractant.
                id = CST_Contractant.C_COMPTEUR_VALINIT_CONTRACTANT;// getValeurInitialeCompteurContractant(_context);
                ChaineSQL = "INSERT INTO dbo.Ident_Contractant (IDCO_COMP) ";
                ChaineSQL += $"VALUES ({id})";
            }
            else
            {
                id = identContractant.IDCO_COMP + 1;
                ChaineSQL = $"UPDATE dbo.Ident_Contractant SET IDCO_COMP={id} ";
            }
            _context.Database.ExecuteSqlCommand(ChaineSQL);
            return id.Value;
        }



        public static decimal IdentifiantMvtf(EFDbContext _context, string societeCode,
            int annee, int mois, string type)
        {
            decimal IdentifiantMvtf = modIdentifiantMvtf11car(_context, societeCode, annee, mois, type);
            return IdentifiantMvtf;
        }

        private static decimal modIdentifiantMvtf11car(EFDbContext _context, string societeCode, int annee, int mois, string type)
        {
            string strId = annee.ToString() + (mois.ToString().Length == 1 ? "0" + mois.ToString() : mois.ToString())//(listTalent.COMP_CODE == null ? listTalent.COMP_CODE : "");
                 + String.Format("{0:00000}", modIdentifiantMvtf(_context, societeCode, annee, type));
            return strId.GetDecimalValue();
        }

        private static decimal? modIdentifiantMvtf(EFDbContext _context, string societeCode, int annee, string type)
        {
            decimal? id = 0;
            Ident_Mvtf identMvtFond = _context.Ident_Mvtf?.AsNoTracking()?.FirstOrDefault(i => i.SOCI_CODE == societeCode && i.IDMF_ANNE == annee && i.IDMF_TYPE == type);
            string ChaineSQL = string.Empty;
            if (identMvtFond == null)
            {
                //Ajouter le compteur .
                id = CST_Common.C_COMPTEUR_VALINIT_MVTF;
                ChaineSQL = "INSERT INTO dbo.Ident_Mvtf (IDMF_COMP ,Soci_Code,IDMF_ANNE,IDMF_TYPE ) ";
                ChaineSQL += $"VALUES ({id},'{societeCode}',{annee},'{type}')";
            }
            else
            {
                id = identMvtFond.IDMF_COMP + 1;
                ChaineSQL = $"UPDATE dbo.Ident_Mvtf SET IDMF_COMP ={id} WHERE SOCI_CODE = '{ societeCode }' and IDMF_ANNE = {annee} and IDMF_TYPE = '{type}'";
            }
            _context.Database.ExecuteSqlCommand(ChaineSQL);
            return id;
        }
        /// <summary>
        /// MCA: deplacer cette fonction du service facture Talent crée par AFA => vers le service identification
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="vmSocieteItem"></param>
        /// <param name="typeDeFacture"></param>
        /// <returns></returns>
        public string IdentifiantFacture9car(EFDbContext _context, VMSociete vmSocieteItem, string typeDeFacture)
        {
            decimal? id = null;
            string ChaineSQL = string.Empty;
            string fare_Num = null;
            int anneeDuCompteur = vmSocieteItem.SOCI_EXCO_COUR_DEBU.Value.Year;
            string strExEnCoursDebut = vmSocieteItem.SOCI_EXCO_COUR_DEBU?.ToString("MMyyyy");
            Ident_Facture ident_Facture = _context.Ident_Facture.FirstOrDefault(i => i.SOCI_CODE == vmSocieteItem.SOCI_CODE
            && i.IDFA_ANNE == strExEnCoursDebut && i.IDFA_TYPE == typeDeFacture);

            if (ident_Facture == null)
            {
                ChaineSQL = "INSERT INTO dbo.Ident_Facture (SOCI_CODE, IDFA_ANNE, IDFA_COMP, IDFA_TYPE) ";
                ChaineSQL += $"VALUES ('{vmSocieteItem.SOCI_CODE}', '{ strExEnCoursDebut.ToString()}', '{CST_Core.C_COMPTEUR_VALINIT_DEFAUT}', '{typeDeFacture}') ";
                fare_Num = string.Format("{0}{1:00000}", anneeDuCompteur, CST_Common.C_COMPTEUR_VALINIT_DEFAUT);
            }
            else
            {
                id = ident_Facture.IDFA_COMP + 1;
                ChaineSQL = $"UPDATE dbo.Ident_Facture ";
                ChaineSQL += "SET ";
                ChaineSQL += $" IDFA_COMP = {id} ";
                ChaineSQL += $" WHERE  ";
                ChaineSQL += $" SOCI_CODE = '{vmSocieteItem.SOCI_CODE}'  ";
                ChaineSQL += $" AND IDFA_ANNE = '{strExEnCoursDebut}'  ";
                ChaineSQL += $" AND IDFA_TYPE = '{typeDeFacture}'  ";
                fare_Num = string.Format("{0}{1:00000}", anneeDuCompteur, id);
            }
            // Sauvegarde finale dans la base de donnéers
            _context.Database.ExecuteSqlCommand(ChaineSQL);
            return fare_Num;
            #region Code VB6
            /*
            If(.BOF And.EOF) Then
.AddNew
    !Soci_Code = SocieteDuCompteur
    !IDFA_ANNE = AnneeDuCompteur
    !IDFA_COMP = C_COMPTEUR_VALINIT_DEFAUT
    !IDFA_TYPE = TypeFact
    .Update
    lRetour = C_COMPTEUR_VALINIT_DEFAUT
Else
    .MoveFirst
    !IDFA_COMP = !IDFA_COMP + 1
    lRetour = !IDFA_COMP
    .Update
End If
If HorsConn = False Then
    .Close
End If

                */
            #endregion
        }
        public static decimal IdentifiantBordereau(EFDbContext _context, string societeCode,
            int annee, int mois)
        {
            decimal IdentifiantBordereau;
            if ((annee > 0) && (annee < 9999))
            {
                if (modSocieteExiste(_context, societeCode))
                {
                    IdentifiantBordereau = Convert.ToDecimal(modIdentifiantBordereau11car(societeCode, annee, mois));
                }
                else
                {
                    IdentifiantBordereau = 0;
                }

            }
            else
            {
                IdentifiantBordereau = 0;
            }
            return IdentifiantBordereau;
        }

    }
}
