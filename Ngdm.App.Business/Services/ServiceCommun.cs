using Ngdm.App.Business.Base;
using Ngdm.App.Business.Talents;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.SyncCV;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;

namespace Ngdm.App.Business.Services
{
    public class ServiceCommun : ServiceBase
    {
        MappingContext<AutoMapperAutresObjetsConfig> _mappingContextList = null;

        public ServiceCommun(VMUserProfile currentUser) : base(currentUser)
        {

            _mappingContextList = new MappingContext<AutoMapperAutresObjetsConfig>(SocieteCode);
        }


        public List<Categorie_Oeuvre> RecupCatOeuvreWeb(EFDbContext _context, bool WEB = false)
        {

            List<Categorie_Oeuvre> listCategorie_oeuvre = new List<Categorie_Oeuvre>();
            listCategorie_oeuvre = _context.Categorie_Oeuvre.OrderBy(c => c.CATE_OEUV_LIBE).ToList();
            if (WEB == true)
            {
                listCategorie_oeuvre = listCategorie_oeuvre.Where(c => c.CATE_OEUV_WEB == CST_Common.STI_OUI).ToList();
            }
            return listCategorie_oeuvre;
        }

        public string RecupLibeChapPourMetier(EFDbContext _context, string Metier, ref string CodeChap)
        {
            List<Chapitre> listChapitre = new List<Chapitre>();
            listChapitre = _context.Chapitre.ToList<Chapitre>();

            if (Metier != "")
            {

                listChapitre = _context.Chapitre.Where(c => c.METI_CODE == Metier).ToList<Chapitre>();
            }

            if (listChapitre.Any())
            {
                Chapitre chapitre = listChapitre.FirstOrDefault();
                CodeChap = chapitre.CHAP_CODE;
                return chapitre.CHAP_CODE;

            }

            return "";
        }

        public List<VMTVA> GetListTVA()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<TVA> lstModel = _context?.TVA.OrderBy(t => t.TVA_LIBE).ToList();
                return _mappingContextList.GetListViewModel<TVA, VMTVA>(lstModel);
            }
        }

        public string GetLibelleException(int? code)
        {
            if (code == 0)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Exception.FirstOrDefault(A => A.EXCE_CODE == code)?.EXCE_LIBE;
            }
        }

        /// <summary>
        /// AFA 06/07/2017 elle renvoi les informations du type d'échéance dans un objet VMEcheance puisqu'il regroupe tous les paramètres 
        /// </summary>
        /// <param name="echeance"> l'objet contenant tous criteres de filtre, et aussi celui qui va etre retourné</param>
        /// <returns>renvoi l'échéance passée en parametres apres l'avoir modifié</returns>
        public VMEcheance GetTypeRemunerationInfo(string typeRemu, decimal? idTalent,
            decimal? idAyantDroit, decimal? szCodeTVA)
        {

            if (string.IsNullOrEmpty(typeRemu))
            {
                return new VMEcheance();
            }

            using (EFDbContext _context = new EFDbContext())
            {
                bool AssuTVA = false;
                string OptTVA;

                //Recup type de gestion en fonction du type de remuneration
                string strSQLQuery = "SELECT type_remuneration.TTVA_CODE, TVA_TALENT.TTVA_TAUX AS ECHE_TALE_TAUX_TVA ";
                strSQLQuery += "  FROM type_remuneration ";
                strSQLQuery += "  LEFT JOIN TVA_TALENT ON TVA_TALENT.TTVA_CODE = type_remuneration.TTVA_CODE";
                strSQLQuery += $" WHERE type_remu_code='{typeRemu}' ";

                VMEcheance echeance = _context.Database.SqlQuery<VMEcheance>(strSQLQuery).ToList().FirstOrDefault();


                if (echeance.TTVA_CODE != null)
                {
                    if (szCodeTVA == 7)
                    {
                        echeance.ECHE_TALE_TAUX_TVA = 7;
                        echeance.TTVA_CODE = szCodeTVA;
                    }
                    //else
                    //{
                    //    szCodeTVA = echeance.TTVA_CODE;
                    //    // AFA  07/07/2017 
                    //    // Afecttaion inutile car alimenté directement par 
                    //    // le SqlQuery
                    //    // echeance.TTVA_TAUX = echeance.TTVA_TAUX;
                    //}
                }

                //Recup si talent ou ayant droit a l'option TVA et son cumul de l'annee en cours _
                //et de l'annee precedente
                if (idAyantDroit == null)
                {
                    strSQLQuery = " SELECT A.TALE_TVA AS ECHE_TALE_OPT_TVA,B.TVAT_MONT,B.TVAT_ANNE, ";
                    strSQLQuery += " B.TVAT_DATE,B.SOCI_CODE ";
                    strSQLQuery += " FROM TALENT as A ";
                    strSQLQuery += " LEFT JOIN (SELECT TVAT_MONT,TALE_ID,TVAT_ANNE,TVAT_DATE,SOCI_CODE ";
                    strSQLQuery += " FROM TVA_TALENT_COMPTEUR ";
                    strSQLQuery += $" WHERE TVA_TALENT_COMPTEUR.TVAT_ANNE = {DateTime.Now.Year} ";
                    strSQLQuery += $" OR TVA_TALENT_COMPTEUR.TVAT_ANNE = {DateTime.Now.Year - 1}) as B ";
                    strSQLQuery += " ON B.TALE_ID=A.TALE_ID AND B.SOCI_CODE=A.SOCI_CODE ";
                    strSQLQuery += $" Where A.TALE_ID = {idTalent} ";
                    strSQLQuery += $" AND A.SOCI_CODE='{SocieteCode}' ";
                    strSQLQuery += " ORDER BY B.TVAT_ANNE ";
                }
                else
                {
                    strSQLQuery = " SELECT A.AYAN_TVA AS ECHE_TALE_OPT_TVA,B.TVAA_MONT,B.TVAA_ANNE,";
                    strSQLQuery += " B.TVAA_DATE,B.SOCI_CODE ";
                    strSQLQuery += " FROM AYANT_DROIT as A ";
                    strSQLQuery += " LEFT JOIN (select TVAA_MONT,AYAN_ID,TVAA_ANNE,TVAA_DATE,";
                    strSQLQuery += " SOCI_CODE from TVA_AD_COMPTEUR";
                    strSQLQuery += $" WHERE TVA_AD_COMPTEUR.TVAA_ANNE = { DateTime.Now.Year} ";
                    strSQLQuery += $" OR  TVA_AD_COMPTEUR.TVAA_ANNE = { DateTime.Now.Year - 1 }) as B ";
                    strSQLQuery += " ON B.AYAN_ID=A.AYAN_ID AND B.SOCI_CODE=A.SOCI_CODE ";
                    strSQLQuery += $" WHERE A.AYAN_ID = {idAyantDroit } ";
                    strSQLQuery += $" AND A.SOCI_CODE='{SocieteCode}'";
                    strSQLQuery += " ORDER BY B.TVAA_ANNE ";
                }

                List<VMEcheance> listVMEcheance = _context.Database.SqlQuery<VMEcheance>(strSQLQuery).ToList();
                VMEcheance echeanceAvecTVA = listVMEcheance.FirstOrDefault();
                if (echeanceAvecTVA == null)
                {
                    OptTVA = "N";
                    AssuTVA = false;
                }
                else
                {
                    //rec.MoveFirst
                    if (string.IsNullOrEmpty(echeanceAvecTVA.ECHE_TALE_OPT_TVA))
                    {
                        OptTVA = "N";
                    }

                    if (idAyantDroit == null)
                    {
                        if (echeanceAvecTVA.TVAT_DATE != null)
                        {
                            AssuTVA = true;
                        }
                    }
                    else
                    {
                        if (echeanceAvecTVA.TVAA_DATE != null)
                        {
                            AssuTVA = true;
                        }
                    }
                    OptTVA = echeanceAvecTVA.ECHE_TALE_OPT_TVA;
                    //rec.MoveNext
                    echeanceAvecTVA = listVMEcheance.ElementAtOrDefault(1);
                    if (echeanceAvecTVA != null)
                    {
                        if (idAyantDroit == null)
                        {
                            if (echeanceAvecTVA.TVAT_DATE != null)
                            {
                                AssuTVA = true;
                            }
                        }
                        else
                        {
                            if (echeanceAvecTVA.TVAA_DATE != null)
                            {
                                AssuTVA = true;
                            }
                        }
                    }
                }

                switch (typeRemu)
                {
                    case CST_Remunerations.STI_SALAIRE:
                    case CST_Remunerations.STI_INDEMNITE:
                    case CST_Remunerations.STI_PRODUIT_FINANCIER:
                        echeance = setTVA_CodeTo7(echeance, szCodeTVA);
                        echeance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_APPEL_ECHEANCE;
                        break;
                    case CST_Remunerations.STI_DROIT_AUTEUR:
                        if (OptTVA == "O")
                        {
                            echeance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_FACTURE;
                        }
                        else
                        {
                            echeance = setTVA_CodeTo7(echeance, szCodeTVA);
                        }
                        echeance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_APPEL_ECHEANCE;
                        break;

                    /*
                 Case STI_REDEVANCE, STI_REDEVANCE_DISQUE, STI_REDEVANCE_MANNEQUIN
            If AssuTVA = True Then
                szTypeFacture = STI_FACTURE
            Else
                If szCodeTVA = "7" Then
                    szTvaDef = "7"
                Else
                    szCodeTVA = ""
                    szTvaDef = ""
                End If
                szTypeFacture = STI_APPEL_ECHEANCE
            End If    
                 */

                    case CST_Remunerations.STI_REDEVANCE:
                    case CST_Remunerations.STI_REDEVANCE_DISQUE:
                    case CST_Remunerations.STI_REDEVANCE_MANNEQUIN:
                        if (AssuTVA == true)
                        {
                            echeance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_FACTURE;
                        }
                        else
                        {
                            echeance = setTVA_CodeTo7(echeance, szCodeTVA);
                            echeance.ECHE_TALE_TYPE_FACT = CST_Factures.STI_APPEL_ECHEANCE;
                        }
                        break;
                }
                return echeance;
            }
        }

        public int TraitementCV(string agentCode, string typeTransfert, string talent = "")
        {
            ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
            string cvHomeCsspath = System.Web.HttpContext.Current.Server.MapPath("~/Content/TalentCv/home.css");
            string tempPath = ConfigTools.GetSetting("TempFolder");
            List<VMTalent> recTalent = null;
            /*
For Each objFile In objDossier.Files
'Verifie si on est sur la bonne société
If Left(objFile.Name, 7) = Left(tSociete.Code & "_" & CompleteSaisie(szAgent, 3, cocDroite, "0"), 7) Then
    objFile.Delete
End If
Next
             */
            string cheminCV = RecupereParametreSysteme(ParametresSysteme.psysCheminAccesTransfertWeb);
            if (Directory.Exists(cheminCV))
            {
                string pathToCompareWith =
                    $"{CurrentSociete.SOCI_CODE}_{agentCode.CompleteSaisie(3, ConstantesCoteCompletion.cocDroite, "0")}"
                    .Substring(0, 7);
                List<string> filesNames = Directory.GetFiles(cheminCV).ToList();
                filesNames = filesNames.Select(i => { return i.Replace(cheminCV, ""); }).ToList();
                foreach (string fileName in filesNames)
                {
                    //'Verifie si on est sur la bonne société
                    if (fileName.Substring(0, 7) == pathToCompareWith)
                    {
                        File.Delete(Path.Combine(cheminCV, fileName));
                    }
                }
            }
            if (string.IsNullOrEmpty(talent))
            {
                recTalent = serviceTalent.ListeTalentARafraichir(agentCode);
            }
            else
            {
                recTalent = serviceTalent.ListeTalentARafraichir("ZZZ");
            }
            if (recTalent.Count > 0)
            {
                if (typeTransfert == "0")
                {
                    foreach (VMTalent vmTalen in recTalent)
                    {
                        serviceTalent.CreationCVHtml(vmTalen.TALE_ID, false, agentCode, withRawHtml: true);
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(talent) == false && typeTransfert == "0")
                {
                    serviceTalent.CreationCVHtml(talent.GetDecimalValue(), false, agentCode, withRawHtml: true);
                }
            }
            return serviceTalent.TansfertTousCV(agentCode, talent);
        }

        public List<VMSelectItem> GetListSocieteAccessible()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string sqlDb = "SELECT Societe.SOCI_CODE AS ItemCode, Societe.SOCI_LIBE AS ItemLabel ";
                sqlDb += "FROM ACCESS_SOCIETE INNER JOIN Societe ON ACCESS_SOCIETE.ID_SOCI_DST = Societe.SOCI_CODE ";
                sqlDb += $" WHERE  (ACCESS_SOCIETE.ID_SOCI_SRC = '{ SocieteCode}') ";
                sqlDb += "ORDER BY SOCI_LIBE";
                List<VMSelectItem> lstViewModel = _context.Database.SqlQuery<VMSelectItem>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public List<VMTVA> GetListTVAByLocalisationFiscale(string localisationFiscale)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQLQuery = "SELECT * ";
                strSQLQuery += " FROM TVA ";
                strSQLQuery += $" WHERE SOCI_CODE={SocieteCode} AND LOCA_FISC_CODE='{localisationFiscale}' ";
                strSQLQuery += " ORDER BY TVA_CODE ";
                List<VMTVA> tvaItem = _context.Database.SqlQuery<VMTVA>(strSQLQuery).ToList();
                return tvaItem;
            }
        }
        [StiMethodAttribute(STIClass = "STIEcheance", Vb6Function = "RecupTauxTva")]
        public VMTVA GetTVA(decimal? idTVA)
        {
            if (idTVA == null)
            {
                return new VMTVA();
            }
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQLQuery = "SELECT TVA_taux,TVA_COMP_VENT,";
                strSQLQuery += " TVA_COMP_TVA_COLL,TVA_COMP_TVA_PAYE";
                strSQLQuery += " FROM TVA ";
                strSQLQuery += $" WHERE TVA_CODE ='{idTVA}' AND SOCI_CODE={SocieteCode} ";
                strSQLQuery += " ORDER BY TVA_CODE ";
                VMTVA tvaItem = _context.Database.SqlQuery<VMTVA>(strSQLQuery).ToList().FirstOrDefault();
                return tvaItem;
            }
        }
        //public bool Prend(string typeVerrou, string ressource, bool societe = true)
        //{
        //    using (EFDbContext _context = new EFDbContext())
        //    {
        //        // verrou par société
        //        ressource = (societe) ? $"{ressource}_{SocieteCode}" : ressource;
        //        //test existence de la table
        //        // la créer avec les droits opérateurs si elle n'existe pas
        //        StringBuilder strSQLSelect = new StringBuilder();
        //        strSQLSelect.AppendLine($"if not exists (select * from sysobjects where id = object_id(N'[{ressource}]') ");
        //        strSQLSelect.AppendLine(" and OBJECTPROPERTY(id, N'IsUserTable') = 1) ");
        //        strSQLSelect.AppendLine($" CREATE TABLE [{ressource}] (");
        //        strSQLSelect.AppendLine(" BEGIN");
        //        strSQLSelect.AppendLine(" [MUEC_ID] [numeric](18, 0) IDENTITY (1, 1) NOT NULL");
        //        strSQLSelect.AppendLine(" ) ON [PRIMARY]");
        //        strSQLSelect.AppendLine($" GRANT  SELECT ,  INSERT ,  DELETE ,  UPDATE  ON [{ressource}]  TO [{CST_Operateurs.STI_ROLE_OPERATEUR}]");
        //        strSQLSelect.AppendLine($" EXEC sp_changeobjectowner '{ressource}', 'dbo'");
        //        strSQLSelect.AppendLine(" End");

        //        string sqlDb = $"{strSQLSelect.ToString()}";
        //        int executionResult = _context.Database.ExecuteSqlCommand(sqlDb);
        //        //pose du verrou toutes socéiétés
        //        // a voir avec SST, et a completer (STIExclusion.Prend)
        //        // !!! ATTENTION MODIFIER LA VALEUR DE RETOUR !!!!!!
        //        return false;
        //    }

        #region Code VB6
        /*
             ' verrou par société
If bsociete Then Ressource = Ressource & "_" & gCodeSociete

' test existence de la table
' la créer avec les droits opérateurs si elle n'existe pas
szSQL = "if not exists (select * from sysobjects where id = object_id(N'[" & Ressource & "]') " _
    & " and OBJECTPROPERTY(id, N'IsUserTable') = 1)" _
    & " BEGIN" _
    & " CREATE TABLE [" & Ressource & "] (" _
    & " [MUEC_ID] [numeric](18, 0) IDENTITY (1, 1) NOT NULL" _
    & " ) ON [PRIMARY]" _
    & " GRANT  SELECT ,  INSERT ,  DELETE ,  UPDATE  ON [" & Ressource & "]  TO [" & STI_ROLE_OPERATEUR & "]" _
    & " EXEC sp_changeobjectowner '" & Ressource & "', 'dbo'" _
    & " End" _
    & " "
cn.Execute szSQL

' pose du verrou toutes socéiétés
If Not bsociete Then
    If TransactionVerrouEnCoursAll = 0 Then
        'version sql2005
        'szSQL = "SELECT * FROM " & Ressource & " TABLOCKX HOLDLOCK"
        'version sql2014
        'szSQL = "SELECT * FROM " & Ressource & " with(TABLOCKX, HOLDLOCK)"
        szSQL = "SELECT * FROM " & Ressource & " with(TABLOCK, HOLDLOCK)"
        VerrouAll = TypeVerrou
        If recVerrouAll Is Nothing Then
            Set recVerrouAll = New ADODB.Recordset
        End If
        With recVerrouAll
            If Not (.State = adStateClosed) Then
                .Close
            End If
            cnVerrouAll.BeginTrans
            cnVerrouAll.CommandTimeout = 2
            If TypeVerrou = STI_LECTEUR Then
                .Open szSQL, cnVerrouAll, adOpenStatic, adLockOptimistic, adCmdText
            Else
                .Open szSQL, cnVerrouAll, adOpenStatic, adLockPessimistic, adCmdText
            End If

        End With
        Prend = True
    Else
        Prend = False
    End If
End If

' pose du verrou par société
If bsociete Then
    If TransactionVerrouEnCours = 0 And bsociete Then
        'version sql2005
        'szSQL = "SELECT * FROM " & Ressource & " TABLOCKX HOLDLOCK"
        'version sql2014
        'szSQL = "SELECT * FROM " & Ressource & " with(TABLOCKX, HOLDLOCK)"
        szSQL = "SELECT * FROM " & Ressource & " with(TABLOCK, HOLDLOCK)"
        Verrou = TypeVerrou
        If recVerrou Is Nothing Then
            Set recVerrou = New ADODB.Recordset
        End If
        With recVerrou
            If Not (.State = adStateClosed) Then
                .Close
            End If
            cnVerrou.BeginTrans
            cnVerrou.CommandTimeout = 2
            If TypeVerrou = STI_LECTEUR Then
                .Open szSQL, cnVerrou, adOpenStatic, adLockOptimistic, adCmdText
            Else
                .Open szSQL, cnVerrou, adOpenStatic, adLockPessimistic, adCmdText
            End If

        End With
        Prend = True
    Else
        Prend = False
    End If
End If
Gestion_fin:
On Error GoTo 0
Err.Clear
Exit Function
Gestion_Err:
If TransactionVerrouEnCours = 1 Then cnVerrou.RollbackTrans
If TransactionVerrouEnCoursAll = 1 Then cnVerrouAll.RollbackTrans
Prend = False
Select Case Err.Number
    Case 0
        '
    Case sys_ExpirationDuDelai, sys_ErreurOleDbMulipleStep
        Prend = False
    Case sti_erreur To sti_erreur_max
        Err.Raise Err.Number, Err.Source, Err.Description
    Case Else
        RaiseError 9999, "STIExclusion.Prend" & vbLf & Err.Number & vbLf & Err.Description
End Select
Resume Gestion_fin
Resume
         */
        #endregion
        /// <summary>
        /// AFA 06/07/2017 utilisée just dans la methode GetTypeRemunerationInfo du service ServiceCommun
        /// pour simplifier le code ni +, ni-
        /// </summary>
        /// <param name="echeance"></param>
        /// <returns></returns>
        private VMEcheance setTVA_CodeTo7(VMEcheance echeance, decimal? szCodeTVA)
        {
            if (szCodeTVA == 7)
            {
                //szTvaDef = "7"
                echeance.ECHE_TALE_TAUX_TVA = 7;
            }
            else
            {
                //szTvaDef = null
                echeance.TTVA_CODE = null;
                echeance.ECHE_TALE_TAUX_TVA = null;
            }
            return echeance;
        }

        public decimal GetNewEntityRank<VM>(EFDbContext _context, VM viewModel) where VM : ViewModelBase
        {
            #region codeVB6
            /*

            Public Function modRangFactureTalent(ByVal SocieteDuCompteur As String, ByVal EcheanceDuCompteur As Long) As Long

                Dim recRangFacture As ADODB.Recordset
                Dim szSQL As String
                Dim lRetour As Long

                On Error GoTo modRangFactureTalent_Err

                Set recRangFacture = New ADODB.Recordset

                lRetour = 0

                szSQL = " SELECT SOCI_CODE, ECHE_ID, RAFA_TALE_COMP FROM RANG_FACTURE_TALENT " & _
                " WHERE SOCI_CODE='" & SocieteDuCompteur & "' AND ECHE_ID = " & EcheanceDuCompteur

                With recRangFacture
                    .CursorLocation = adUseClient
                    .Properties("Update Criteria").Value = adCriteriaTimeStamp
                    .Open szSQL, _
                            cn, adOpenStatic, adLockPessimistic, adCmdText

                    If (.BOF And .EOF) Then
                        .AddNew
                        !Soci_Code = SocieteDuCompteur
                        !ECHE_ID = EcheanceDuCompteur
                        !RAFA_TALE_COMP = C_COMPTEUR_VALINIT_DEFAUT
                        .Update
                        lRetour = C_COMPTEUR_VALINIT_DEFAUT
                    Else
                        .MoveFirst
                        !RAFA_TALE_COMP = !RAFA_TALE_COMP + 1
                        lRetour = !RAFA_TALE_COMP
                        .Update
                    End If
                    .Close
                End With
                modRangFactureTalent = lRetour
            modRangFactureTalent_Fin:
            End Function 
             */
            #endregion
            string rangTable = "";
            string pkGroupField = "";
            decimal? pkGroupValue = 0;
            string rangField = "";
            string societeCode = "";

            // SST  : ne plus passer pas Rang_Decompte
            // Que des problèmes : 15/03/2018
            //if (viewModel is VMDecompte)
            //{
            //    // MCA et SST 18/08/2018 : la table Rang_Decompte ne gère pas SocieteCode
            //    //societeCode = (viewModel as VMDecompte).SOCI_CODE;
            //    pkGroupValue = (viewModel as VMDecompte).CLAU_ID;
            //    rangTable = "Rang_Decompte";
            //    pkGroupField = "CLAU_ID";
            //    rangField = "RADE_COMP";

            //}
            //else 
            if (viewModel is VMDossier_Archive)
            {
                societeCode = (viewModel as VMDossier_Archive).SOCI_CODE;
                pkGroupValue = (viewModel as VMDossier_Archive).TALE_ARCH_ID;
                rangTable = "Rang_Dossier";
                pkGroupField = "TALE_ARCH_ID";
                rangField = "RADO_COMP";
            }

            // SST  / AFA  : ne plus passer pas Rang_Decompte
            // Que des problèmes : 22/03/2018
            //else if (viewModel is VMEcheance)
            //{
            //    societeCode = (viewModel as VMEcheance).SOCI_CODE;
            //    pkGroupValue = (viewModel as VMEcheance).AFFA_ID;
            //    rangTable = "Rang_echeance";
            //    pkGroupField = "AFFA_ID";
            //    rangField = "RAEC_COMP";
            //}
            else if (viewModel is VMFacture_Remuneration)
            {
                societeCode = (viewModel as VMFacture_Remuneration).SOCI_CODE;
                pkGroupValue = (viewModel as VMFacture_Remuneration).ECHE_ID;
                rangTable = "Rang_Facture_talent";
                pkGroupField = "ECHE_ID";
                rangField = "RAFA_TALE_COMP";
            }
            else if (viewModel is VMFacture_Commission)
            {
                societeCode = (viewModel as VMFacture_Commission).SOCI_CODE;
                pkGroupValue = (viewModel as VMFacture_Commission).ECHE_ID;
                rangTable = "Rang_Facture_Commission";
                pkGroupField = "ECHE_ID";
                rangField = "RAFA_COMM_COMP";
            }
            string szSQL = "";

            // Cas des tables de Rang cross Société comme VMDecompte
            if (string.IsNullOrEmpty(societeCode))
            {
                szSQL = $" SELECT {pkGroupField} AS ID, {rangField} AS RANG FROM {rangTable} ";
                szSQL += $" WHERE {pkGroupField} = {pkGroupValue}";

                List<VMRangTable> rangList = _context.Database.SqlQuery<VMRangTable>(szSQL).ToList();
                if (rangList.Any() == false)
                {
                    string szSQLINSERT = "";

                    szSQLINSERT = $" INSERT INTO {rangTable} ({pkGroupField}, {rangField}) ";
                    szSQLINSERT += $" VALUES ({pkGroupValue}, 1) ";
                    return CST_Identification.CST_COMPTEUR_VALINIT_DEFAUT;
                }
                else
                {
                    decimal nextRang = rangList.FirstOrDefault().RANG + 1;
                    string szSQLUPDATE = $" UPDATE {rangTable} SET {rangField} = {nextRang} ";
                    szSQLUPDATE += $" WHERE {pkGroupField} = {pkGroupValue}";

                    // On met à jour le nouveau rang
                    _context.Database.ExecuteSqlCommand(szSQLUPDATE);
                    return nextRang;
                }
            }// Cas des tables de Rang gérées par socité 
            else
            {

                szSQL = $" SELECT SOCI_CODE, {pkGroupField} AS ID, {rangField} AS RANG FROM {rangTable} ";
                szSQL += $" WHERE SOCI_CODE='{societeCode}' AND {pkGroupField} = {pkGroupValue}";

                List<VMRangTable> rangList = _context.Database.SqlQuery<VMRangTable>(szSQL).ToList();
                if (rangList.Any() == false)
                {
                    string szSQLINSERT = "";

                    szSQLINSERT = $" INSERT INTO {rangTable} (SOCI_CODE, {pkGroupField}, {rangField}) ";
                    szSQLINSERT += $" VALUES ('{societeCode}', {pkGroupValue}, 1) ";

                    return CST_Identification.CST_COMPTEUR_VALINIT_DEFAUT;
                }
                else
                {
                    decimal nextRang = rangList.FirstOrDefault().RANG + 1;

                    string szSQLUPDATE = $" UPDATE {rangTable} SET {rangField} = {nextRang} ";
                    szSQLUPDATE += $" WHERE SOCI_CODE='{societeCode}' AND {pkGroupField} = {pkGroupValue}";

                    // On met à jour le nouveau rang
                    _context.Database.ExecuteSqlCommand(szSQLUPDATE);
                    return nextRang;
                }
            }

        }

        public void ReduceEntityRank<T>(EFDbContext _context, T viewModel)
        {
            //Call DecrementeRangFactureTalent(CodeSociete, IdEche)
            string rangTable = "";
            string pkGroupField = "";
            decimal? pkGroupValue = 0;
            string rangField = "";
            string societeCode = "";

            if (viewModel is VMDecompte)
            {
                pkGroupValue = (viewModel as VMDecompte).CLAU_ID;
                rangTable = "Rang_Decompte";
                pkGroupField = "CLAU_ID";
                rangField = "RADE_COMP";

            }
            else if (viewModel is VMDossier_Archive)
            {
                pkGroupValue = (viewModel as VMDossier_Archive).TALE_ARCH_ID;
                societeCode = (viewModel as VMDossier_Archive).SOCI_CODE;
                rangTable = "Rang_Dossier";
                pkGroupField = "TALE_ARCH_ID";
                rangField = "RADO_COMP";
            }
            else if (viewModel is VMEcheance)
            {
                pkGroupValue = (viewModel as VMEcheance).AFFA_ID;
                societeCode = (viewModel as VMEcheance).SOCI_CODE;
                rangTable = "Rang_echeance";
                pkGroupField = "AFFA_ID";
                rangField = "RAEC_COMP";
            }
            else if (viewModel is VMFacture_Remuneration)
            {
                pkGroupValue = (viewModel as VMFacture_Remuneration).ECHE_ID;
                societeCode = (viewModel as VMFacture_Remuneration).SOCI_CODE;
                rangTable = "Rang_Facture_talent";
                pkGroupField = "ECHE_ID";
                rangField = "RAFA_TALE_COMP";
            }
            else if (viewModel is VMFacture_Commission)
            {
                pkGroupValue = (viewModel as VMFacture_Commission).ECHE_ID;
                societeCode = (viewModel as VMFacture_Commission).SOCI_CODE;
                rangTable = "Rang_Facture_Commission";
                pkGroupField = "ECHE_ID";
                rangField = "RAFA_COMM_COMP";
            }

            // Cas des tables de Rang cross Société comme VMDecompte
            if (string.IsNullOrEmpty(societeCode))
            {
                string szSQL = $" SELECT {pkGroupField} AS ID, {rangField} AS RANG FROM {rangTable} ";
                szSQL += $" WHERE {pkGroupField} = {pkGroupValue}";

                List<VMRangTable> rangList = _context.Database.SqlQuery<VMRangTable>(szSQL).ToList();

                if (rangList.Count == 0)
                {
                    return;
                }
                else if (rangList.Count == 1)
                {
                    string szSQLDELETE = $" DELETE FROM {rangTable} ";
                    szSQLDELETE += $" WHERE {pkGroupField} = {pkGroupValue.ToSqlValue()}";
                    _context.Database.ExecuteSqlCommand(szSQLDELETE);
                }
                else
                {
                    decimal nextRang = rangList.FirstOrDefault().RANG - 1;
                    string szSQLUPDATE = $" UPDATE {rangTable} SET {rangField} = {nextRang} ";
                    szSQLUPDATE += $" WHERE {pkGroupField} = {pkGroupValue.ToSqlValue()}";
                    // On met à jour le nouveau rang
                    _context.Database.ExecuteSqlCommand(szSQLUPDATE);
                }
            }// Cas des tables de Rang gérées par socité 
            else
            {
                string szSQL = $" SELECT SOCI_CODE, {pkGroupField} AS ID, {rangField} AS RANG FROM {rangTable} ";
                szSQL += $" WHERE SOCI_CODE='{societeCode}' AND {pkGroupField} = {pkGroupValue}";

                List<VMRangTable> rangList = _context.Database.SqlQuery<VMRangTable>(szSQL).ToList();

                if (rangList.Count == 0)
                {
                    return;
                }
                else if (rangList.Count == 1)
                {
                    string szSQLDELETE = $" DELETE FROM {rangTable} ";
                    szSQLDELETE += $" WHERE SOCI_CODE={societeCode.ToSqlValue()} AND {pkGroupField} = {pkGroupValue.ToSqlValue()}";
                    _context.Database.ExecuteSqlCommand(szSQLDELETE);
                }
                else
                {
                    decimal nextRang = rangList.FirstOrDefault().RANG - 1;
                    string szSQLUPDATE = $" UPDATE {rangTable} SET {rangField} = {nextRang} ";
                    szSQLUPDATE += $" WHERE SOCI_CODE={societeCode.ToSqlValue()} AND {pkGroupField} = {pkGroupValue.ToSqlValue()}";
                    // On met à jour le nouveau rang
                    _context.Database.ExecuteSqlCommand(szSQLUPDATE);
                }


            }
        }
        public decimal modIdentifiantEcriture(EFDbContext context)
        {
            Ident_Ecriture model = context.Ident_Ecriture.FirstOrDefault();
            if (model == null)
            {
                model = GetModelForInsert<Ident_Ecriture>(context);
                model.IDEC_COMP = CST_Common.C_COMPTEUR_VALINIT_ECRITURE;
                context.SaveChanges();
                return model.IDEC_COMP.Value;
            }
            else
            {
                decimal newIdent = model.IDEC_COMP.Value + 1;

                string szSQLUPDATE = $" UPDATE Ident_Ecriture SET IDEC_COMP = {newIdent} ";
                // On met à jour le nouveau rang
                context.Database.ExecuteSqlCommand(szSQLUPDATE);
                return newIdent;
            }

        }

        public List<VMCHARGES_SOCIALES> ListChargesSociales()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<CHARGES_SOCIALES> listItem = _context.CHARGES_SOCIALES.ToList();
                return _mappingContextList.GetListViewModel<CHARGES_SOCIALES, VMCHARGES_SOCIALES>(listItem);
            }
        }
        [StiMethodAttribute(STIClass = "STIservice", Vb6Function = "RecupCompteNonSupprimeParType")]
        public string RecupCompteNonSupprimeParType(string CodeSociete, string TypeCompte, string LibeCompte = null)
        {

            //UPGRADE_TODO: (1065) Error handling statement (On Error Goto) could not be converted. More Information: http://www.vbtonet.com/ewis/ewi1065.aspx
            string result = "";
            DataSet recCNSPT = new DataSet();
            string szSQL = "";

            szSQL = "";
            szSQL = " SELECT COUT_GENE,COUT_LIBE " +
                    " FROM Compte_Utilisable WHERE SOCI_CODE='" + CodeSociete + "'" +
                    " AND TYCO_CODE = '" + TypeCompte + "' AND COUT_SUPP = '" + CST_Common.STI_NON + "'";

            SqlDataAdapter adap = new SqlDataAdapter(szSQL, gdmSqlConnection);
            recCNSPT.Tables.Clear();
            adap.Fill(recCNSPT);
            //UPGRADE_ISSUE: (2064) ADODB.Recordset property recCNSPT.BOF was not upgraded. More Information: http://www.vbtonet.com/ewis/ewi2064.aspx
            //if (recCNSPT.Tables[0].Rows.Count == 0 && recCNSPT.getBOF())
            //{
            //    result = "";
            //    LibeCompte = "";
            //}
            //else
            //{
            //    //UPGRADE_ISSUE: (2064) ADODB.Recordset method recCNSPT.MoveFirst was not upgraded. More Information: http://www.vbtonet.com/ewis/ewi2064.aspx
            //    recCNSPT.MoveFirst();
            //UPGRADE_WARNING: (2077) Change the default 0 index in the Rows property with the correct one. More Information: http://www.vbtonet.com/ewis/ewi2077.aspx
            result = Convert.ToString(recCNSPT.Tables[0].Rows[0]["COUT_GENE"]);
            //UPGRADE_WARNING: (2077) Change the default 0 index in the Rows property with the correct one. More Information: http://www.vbtonet.com/ewis/ewi2077.aspx
            LibeCompte = Convert.ToString(recCNSPT.Tables[0].Rows[0]["COUT_LIBE"]);
            //}

            return result;
        }

        public string RecupCompteNonSupprimeParCODE(List<VMCompte_utilisable> listCompte_utilisables, string CodeCompte)
        {
            return listCompte_utilisables.FirstOrDefault(c => c.SOCI_CODE == SocieteCode && c.COUT_SUPP == CST_Common.STI_NON && c.COUT_GENE == CodeCompte)?.COUT_LIBE;
        }

        public string RecupCompteNonSupprimeParCODE(string CodeSociete, string CodeCompte)
        {
            string result = "";
            DataSet recCNSPT = new DataSet();
            string szSQL = "";

            szSQL = "";
            szSQL = " SELECT COUT_LIBE " +
                    " FROM Compte_Utilisable WHERE SOCI_CODE='" + CodeSociete + "'" +
                    " AND COUT_GENE = '" + CodeCompte + "' AND COUT_SUPP = '" + CST_Common.STI_NON + "'";

            SqlDataAdapter adap = new SqlDataAdapter(szSQL, gdmSqlConnection);
            recCNSPT.Tables.Clear();
            adap.Fill(recCNSPT);
            //if (recCNSPT.Tables[0].Rows.Count == 0 && recCNSPT.getBOF())
            //{
            //    result = "";
            //}
            //else
            //{
            //    //UPGRADE_ISSUE: (2064) ADODB.Recordset method recCNSPT.MoveFirst was not upgraded. More Information: http://www.vbtonet.com/ewis/ewi2064.aspx
            //    recCNSPT.MoveFirst();
            //    //UPGRADE_WARNING: (2077) Change the default 0 index in the Rows property with the correct one. More Information: http://www.vbtonet.com/ewis/ewi2077.aspx
            //    result = Convert.ToString(recCNSPT.Tables[0].Rows[0]["COUT_LIBE"]);
            //}
            //UPGRADE_TODO: (1065) Error handling statement (On Error Goto) could not be converted. More Information: http://www.vbtonet.com/ewis/ewi1065.aspx
            result = Convert.ToString(recCNSPT.Tables[0].Rows[0]["COUT_LIBE"]);
            return result;
        }


        [StiMethodAttribute(STIClass = "STIservice", Vb6Function = "RecupTypeDeCompte")]
        public string RecupTypeDeCompte(string Ste, string Cpte, ref string LibeCompte)
        {
            string result = "";
            string szSQL = "";

            szSQL = "";
            szSQL = " SELECT TYCO_CODE,COUT_LIBE " +
                    " FROM Compte_Utilisable WHERE SOCI_CODE='" + Ste + "'" +
                    " AND COUT_GENE = '" + Cpte + "'";


            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                List<VMCompte_utilisable> listViewModel = _context.Database.SqlQuery<VMCompte_utilisable>(szSQL)?.ToList();
                if (listViewModel.Any())
                {
                    LibeCompte = listViewModel.FirstOrDefault().COUT_LIBE;
                    result = listViewModel.FirstOrDefault().TYCO_CODE;
                }
                else
                {
                    result = "";
                    LibeCompte = "";
                }
            }
            return result;
        }

        public List<VMCompte_utilisable> RecupAllTypeDeCompte(string Ste)
        {
            List<VMCompte_utilisable> listViewModel = new List<VMCompte_utilisable>();
            string szSQL = " SELECT COUT_GENE, TYCO_CODE, COUT_LIBE, SOCI_CODE, COUT_SUPP " +
                    " FROM Compte_Utilisable WHERE SOCI_CODE='" + Ste + "'";
            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                listViewModel = _context.Database.SqlQuery<VMCompte_utilisable>(szSQL)?.ToList();
            }
            return listViewModel;
        }

        [StiMethodAttribute(STIClass = "STIservice", Vb6Function = "RecupJournalParType")]
        public string RecupJournalParType(string Ste, string TypeJ)
        {
            string result = "";
            string szSQL = "";
            szSQL = "";
            szSQL = " SELECT JNAL_CODE " +
                    " FROM Journal WHERE SOCI_CODE='" + Ste + "'" +
                    " AND TYJO_CODE = '" + TypeJ + "' AND JNAL_SUPP='" + CST_Common.STI_NON + "'";

            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                List<VMJournal> listViewModel = _context.Database.SqlQuery<VMJournal>(szSQL)?.ToList();
                if (listViewModel.Any())
                {
                    result = listViewModel.FirstOrDefault().JNAL_CODE;

                }
            }

            return result;
        }
        [StiMethodAttribute(STIClass = "STIservice", Vb6Function = "RecupCompteParType")]
        public string RecupCompteParType(string Ste, string TypeCpte)
        {

            //UPGRADE_TODO: (1065) Error handling statement (On Error Goto) could not be converted. More Information: http://www.vbtonet.com/ewis/ewi1065.aspx
            string result = "";
            string szSQL = "";

            szSQL = "";
            szSQL = " SELECT COUT_GENE " +
                    " FROM Compte_Utilisable WHERE SOCI_CODE='" + Ste + "'" +
                    " AND TYCO_CODE = '" + TypeCpte + "'";


            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                List<VMCompte_utilisable> listViewModel = _context.Database.SqlQuery<VMCompte_utilisable>(szSQL)?.ToList();
                if (listViewModel.Any())
                {
                    result = listViewModel.FirstOrDefault().COUT_GENE;

                }
            }
            return result;
        }
        [StiMethodAttribute(STIClass = "STIservice", Vb6Function = "RecupJournalParBQ")]
        public string RecupJournalParBQ(string cpteGene)
        {
            return RecupJournalParBQ(SocieteCode, cpteGene);
        }

        public string RecupJournalParBQ(string Ste, string Bq)
        {
            string result = "";
            string szSQL = " SELECT JNAL_CODE " +
                    " FROM Journal WHERE SOCI_CODE='" + Ste + "'" +
                    " AND JNAL_CPTE_BANQ = '" + Bq + "'";

            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                List<VMJournal> listViewModel = _context.Database.SqlQuery<VMJournal>(szSQL)?.ToList();
                if (listViewModel.Any())
                {
                    result = listViewModel.FirstOrDefault().JNAL_CODE;
                }
            }

            return result;
        }

        public string RecupJournalParBQ(List<VMJournal> listJourneaux, string Bq)
        {
            return listJourneaux.FirstOrDefault(j => j.JNAL_CPTE_BANQ == Bq)?.JNAL_CODE;
        }

        public List<VMJournal> RecupJournaux(string Ste)
        {
            List<VMJournal> listViewModel = new List<VMJournal>();
            string szSQL = "SELECT JNAL_CODE";
            szSQL += ", SOCI_CODE";
            szSQL += ", TYJO_CODE";
            szSQL += ", JNAL_LIBE";
            szSQL += ", JNAL_CPTE_BANQ";
            szSQL += ", JNAL_SUPP";
            szSQL += ", JNAL_SUPP_EFFE";
            szSQL += ", JNAL_OPER_CODE";
            szSQL += ", JNAL_DATE_CREA";
            szSQL += ", JNAL_DATE_MODI";
            szSQL += ",  JNAL_ID";
            szSQL += " FROM Journal ";
            szSQL += " WHERE SOCI_CODE='" + Ste + "'";
            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                listViewModel = _context.Database.SqlQuery<VMJournal>(szSQL)?.ToList();
            }
            return listViewModel;
        }

        /// <summary>
        /// Initialiser la nouvelle table de verroru GDM Web pour l a
        /// toute première fois pour la société en cours
        /// </summary>
        private void initMutex()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                // Initialisationd e la table Mutex
                if (_context.Mutex.Any(m => m.SOCI_CODE == SocieteCode) == false)
                {
                    Mutex model = _context.Set<Mutex>().Create();
                    model.IdMutex = SocieteCode.ToIntValue();
                    model.SOCI_CODE = SocieteCode;
                    model.IsBatchComptaRunning = false;
                    model.IsBatchEcritureRunning = false;
                    model.IsBatchFactRunning = false;
                    _context.Set<Mutex>().Add(model);
                    _context.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Interroge le statut Mutex du batch pour savoir son exécution arrêté ou démarré
        /// </summary>
        /// <param name="batch">Le type du batch</param>
        /// <param name="status">start / stop</param>
        public bool GetBatchMutexStatus(string batch, bool isRunning = true)
        {
            bool returnValue = false;

            /// Initialiser la nouvelle table de verroru GDM Web pour la toute première fois pour la société en cours
            this.initMutex();

            using (EFDbContext _context = new EFDbContext())
            {
                switch (batch)
                {
                    case CST_Common.STI_RES_ECRITURE:
                        returnValue = _context.Mutex.Any(m => m.SOCI_CODE == SocieteCode && m.IsBatchEcritureRunning == isRunning);
                        break;
                    case CST_Common.STI_BATCH_FACTURE:
                        returnValue = _context.Mutex.Any(m => m.SOCI_CODE == SocieteCode && m.IsBatchFactRunning == isRunning);
                        break;
                    case CST_Common.STI_BATCH_COMPTA:
                        returnValue = _context.Mutex.Any(m => m.SOCI_CODE == SocieteCode && m.IsBatchComptaRunning == isRunning);
                        break;
                }
            }
            return returnValue;
        }
        /// <summary>
        /// Met à jour le statut Mutex du batch pour signaler son exécution ou son arrêt
        /// </summary>
        /// <param name="batch">Le type du batch</param>
        /// <param name="isRunning">start / stop</param>
        public void SetBatchMutexStatus(string batch, bool isRunning = true)
        {
            /// Initialiser la nouvelle table de verroru GDM Web pour la toute première fois pour la société en cours
            this.initMutex();

            Mutex model = null;
            using (EFDbContext _context = new EFDbContext())
            {
                model = _context.Mutex.FirstOrDefault(m => m.SOCI_CODE == SocieteCode);
                switch (batch)
                {
                    case CST_Common.STI_RES_ECRITURE:
                        model.IsBatchEcritureRunning = isRunning;
                        break;
                    case CST_Common.STI_BATCH_FACTURE:
                        model.IsBatchFactRunning = isRunning;
                        break;
                    case CST_Common.STI_BATCH_COMPTA:
                        model.IsBatchComptaRunning = isRunning;
                        break;
                }
                _context.Set<Mutex>().Attach(model);
                _context.SaveChanges();
            }
        }
        public string RecupereParametreSysteme(ParametresSysteme QuelParametre)
        {

            string result = "";
            DataSet recParSys = null;
            string szNomParametre = "";
            string szSQL = "";

            //definition du nom de parametre en fonction de l'argument passe
            switch (QuelParametre)
            {
                //voir definition des associations enumeration<->constantes dans le module CST_Systeme.bas
                case ParametresSysteme.psysPlafondTVAAnneeEnCours:
                    szNomParametre = CST_Systeme.STI_PLAFOND_ANNEE_EN_COURS;
                    break;
                case ParametresSysteme.psysPlafondTVAAnneePrecedente:
                    szNomParametre = CST_Systeme.STI_PLAFOND_ANNEE_PRECEDENTE;
                    break;
                case ParametresSysteme.psysVersionBaseGDM:
                    szNomParametre = CST_Systeme.STI_VERSION_BASE_GDM;
                    break;
                case ParametresSysteme.psysVersionBaseAnnu:
                    szNomParametre = CST_Systeme.STI_VERSION_BASE_ANNU;
                    break;
                case ParametresSysteme.psysCheminAccesModeleContrat:
                    szNomParametre = CST_Systeme.STI_CHEMIN_ACCES_MODELE_CONTRAT;
                    break;
                case ParametresSysteme.psysCheminAccesContrat:
                    szNomParametre = CST_Systeme.STI_CHEMIN_ACCES_CONTRAT;
                    break;
                case ParametresSysteme.psysCheminAccesTransfertWeb:
                    szNomParametre = CST_Systeme.STI_CHEMIN_TANSFERT_WEB;
                    break;
                case ParametresSysteme.psysProxy:
                    szNomParametre = CST_Systeme.STI_PROXY;
                    break;
                case ParametresSysteme.psysPort:
                    szNomParametre = CST_Systeme.STI_PORT;
                    break;
                case ParametresSysteme.psysCheminHost:
                    szNomParametre = CST_Systeme.STI_CHEMIN_HOST;
                    break;
                case ParametresSysteme.psysUser:
                    szNomParametre = CST_Systeme.STI_USER;
                    break;
                case ParametresSysteme.psysPassword:
                    szNomParametre = CST_Systeme.STI_PASSWORD;
                    break;
                case ParametresSysteme.psysCheminFichiersScan:
                    szNomParametre = CST_Systeme.STI_CHEMIN_FICHIERS_SCAN;
                    break;
                case ParametresSysteme.psysCheminBaseScan:
                    szNomParametre = CST_Systeme.STI_CHEMIN_BASE_SCAN;
                    break;
                case ParametresSysteme.psysCheminProgrammeScan:
                    szNomParametre = CST_Systeme.STI_CHEMIN_PROGRAMME_SCAN;
                    break;
                case ParametresSysteme.psysCheminVisuScan:
                    szNomParametre = CST_Systeme.STI_CHEMIN_VISU_SCAN;

                    break;
                case ParametresSysteme.psysCheminDocSupp:
                    szNomParametre = CST_Systeme.STI_CHEMIN_ACCES_CONTRAT_SUPP;
                    break;
                case ParametresSysteme.psysVersionBaseGdc:
                    szNomParametre = CST_Systeme.STI_VERSION_BASE_GDC;
                    break;
                case ParametresSysteme.psysVersionBaseGda:
                    szNomParametre = CST_Systeme.STI_VERSION_BASE_GDA;
                    break;
                case ParametresSysteme.psysBaseArchive:
                    szNomParametre = CST_Systeme.STI_BASE_ARCHIVE;
                    break;
                case ParametresSysteme.psysCheminFichiersSofia:
                    szNomParametre = CST_Systeme.STI_CHEMIN_FICHIERS_SOFIA;


                    break;
                case ParametresSysteme.psysPortFTP:
                    szNomParametre = CST_Systeme.STI_PORT_FTP;
                    break;
                case ParametresSysteme.psysCheminHostFTP:
                    szNomParametre = CST_Systeme.STI_CHEMIN_HOST_FTP;
                    break;
                case ParametresSysteme.psysUserFTP:
                    szNomParametre = CST_Systeme.STI_USER_FTP;
                    break;
                case ParametresSysteme.psysPasswordFTP:
                    szNomParametre = CST_Systeme.STI_PASSWORD_FTP;
                    break;
                case ParametresSysteme.psysCheminDifTV:
                    szNomParametre = CST_Systeme.STI_CHEMIN_DIFFUSION_TV;
                    break;
                case ParametresSysteme.psysCheminSortieCine:
                    szNomParametre = CST_Systeme.STI_CHEMIN_SORTIE_CINE;
                    break;

                case ParametresSysteme.psysCheminDifTV_Web:
                    szNomParametre = CST_Systeme.STI_CHEMIN_DIFFUSION_TV_WEB;
                    break;
                case ParametresSysteme.psysCheminSortieCine_Web:
                    szNomParametre = CST_Systeme.STI_CHEMIN_SORTIE_CINE_WEB;
                    break;

                case ParametresSysteme.psysHostFtpPlurimedia:
                    szNomParametre = CST_Systeme.STI_HOST_FTP_PLURIMEDIA;
                    break;
                case ParametresSysteme.psysPortFtpPlurimedia:
                    szNomParametre = CST_Systeme.STI_PORT_FTP_PLURIMEDIA;
                    break;
                case ParametresSysteme.psysUserFtpPlurimedia:
                    szNomParametre = CST_Systeme.STI_USER_FTP_PLURIMEDIA;
                    break;
                case ParametresSysteme.psysPwdFtpPlurimedia:
                    szNomParametre = CST_Systeme.STI_PWD_FTP_PLURIMEDIA;
                    break;
                case ParametresSysteme.psysPlafondDroitAuteurAnnuelAgessa:
                    szNomParametre = CST_Systeme.STI_PLAFOND_DROIT_AUTEUR_ANNUEL_AGESSA;
                    break;
                default:
                    szNomParametre = "";
                    break;
            }
            using (EFDbContext _context = new EFDbContext())
            {
                parametres_systeme model = _context.parametres_systeme.FirstOrDefault(p => p.PASY_NOM_DONN == szNomParametre);
                if (model != null)
                {
                    result = model.PASY_DONN;
                }
            }
            return result;
        }
        public bool UpdateParamPlafondTVA(VMPlafondTVA item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string sqlUpdate1 = $"UPDATE PARAMETRES_SYSTEME SET PASY_DONN='{item.TVA_AN_ENCOUR}'";
                        sqlUpdate1 += $" WHERE PASY_NOM_DONN = '{CST_Systeme.STI_PLAFOND_ANNEE_EN_COURS}'";
                        _context.Database.ExecuteSqlCommand(sqlUpdate1);
                        string sqlUpdate2 = $"UPDATE PARAMETRES_SYSTEME SET PASY_DONN='{item.TVA_AN_PRECEDENTE}'";
                        sqlUpdate2 += $" WHERE PASY_NOM_DONN = '{CST_Systeme.STI_PLAFOND_ANNEE_PRECEDENTE}'"; ;
                        _context.Database.ExecuteSqlCommand(sqlUpdate2);
                        //Commit de la transaction
                        dbContextTransaction.Commit();
                        return true;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        return false;
                        throw;
                    }

                }

            }
        }

        public decimal TvaPlafondAnneeEnCours()
        {
            return GetTvaPlafond(CST_Systeme.STI_PLAFOND_ANNEE_EN_COURS);
        }
        public decimal TvaPlafondAnneePrecedente()
        {
            return GetTvaPlafond(CST_Systeme.STI_PLAFOND_ANNEE_PRECEDENTE);
        }
        private decimal GetTvaPlafond(string plafondAnnee)
        {
            string returnStrValue = "";
            decimal returnValue = 0;
            string sql = $"SELECT PASY_DONN FROM PARAMETRES_SYSTEME  ";
            sql += $" WHERE PASY_NOM_DONN = '{plafondAnnee}'";
            using (EFDbContext _context = new EFDbContext())
            {
                returnStrValue = _context.Database.SqlQuery<string>(sql).FirstOrDefault();
                returnValue = returnStrValue.GetDecimalValue();
            }
            return returnValue;
        }
        public Type GetEntityType(string entityName)
        {
            string nameSpace = "Ngdm.App.Entities";
            Type type = System.Reflection.Assembly.Load(nameSpace).GetType($"{nameSpace}.{entityName}");
            return type;
        }

        public string GetEmailAdresseByTypeUser(string typeuser, decimal idUser)
        {
            string returnEmailValue = "";

            string sql = "select adr.ADRE_MAIL from Adresse adr   ";
            switch (typeuser.ToLower())
            {
                case "talent":
                    sql += $" left join Talent_Archive tal on adr.TALE_ID=tal.TALE_ID ";
                    sql += $" where adr.TYPE_ADRE_CODE = 'COR' ";
                    sql += $" and tal.TALE_ARCH_ID = {idUser} ";
                    break;
                case "contractant":
                    sql += $" where adr.TYPE_ADRE_CODE = 'COR'";
                    sql += $" and adr.CONT_ID = {idUser} ";
                    break;
            }
            using (EFDbContext _context = new EFDbContext())
            {
                returnEmailValue = _context.Database.SqlQuery<string>(sql).FirstOrDefault();
            }
            return returnEmailValue;

        }

        public List<VMApiTalentActif> GetListTalentActif()
        {
            List<VMApiTalentActif> listTalentActif = new List<VMApiTalentActif>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT CAST(Talent.TALE_ID as INTEGER) as gdm_id ,CAST(arch.TALE_ARCH_ID as INTEGER) as archive_id,");
                strSQL.AppendLine(" Talent.TALE_PSEU_PREN as prenom ,Talent.TALE_PSEU_NOM as nom ,Talent.TALE_SEXE as genre, ");
                strSQL.AppendLine(" Agent.AGEN_ID as agent_id ");
                strSQL.AppendLine(" FROM Talent ");
                strSQL.AppendLine(" LEFT JOIN Talent_Archive arch ON Talent.TALE_ID =arch.TALE_ID ");
                strSQL.AppendLine(" LEFT JOIN Agent ON Talent.AGEN_CODE=Agent.AGEN_CODE ");
                //YTR 20191016 mail karl seulement les talents à l'effectif
                //strSQL.AppendLine(" WHERE Talent.STAT_TALE_CODE not in ('DCD','DCG')");
                strSQL.AppendLine(" WHERE Talent.STAT_TALE_CODE = 'EFF' ");
                strSQL.AppendLine(" AND Talent.SOCI_CODE='001' ");
                listTalentActif = _context.Database.SqlQuery<VMApiTalentActif>(strSQL.ToString())?.ToList();
                return listTalentActif;
            }
        }

        public List<VMApiAgentActif> GetListAgent()
        {
            List<VMApiAgentActif> listAgent = new List<VMApiAgentActif>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT AGEN_ID as gdm_id,AGEN_NOM as nom,AGEN_PREN as prenom,null as agent_id,");
                //strSQL.AppendLine(" CASE WHEN AGEN_TYPE ='I' THEN 'Interne' ELSE  CASE WHEN AGEN_TYPE ='E' THEN 'Externe' END END as type,");
                strSQL.AppendLine(" Adresse.ADRE_MAIL as email,Adresse.ADRE_TEL as phone,");
                strSQL.AppendLine(" 'Agent' as type,'Agent Talents' as service ");
                strSQL.AppendLine(" FROM Agent ");
                strSQL.AppendLine(" Left Join Adresse on Agent.AGEN_PREN=Adresse.ADRE_PREN AND Agent.AGEN_NOM=Adresse.ADRE_NOM");
                strSQL.AppendLine(" where AGEN_SUPP='N' and Agent.SOCI_CODE='001'");

                strSQL.AppendLine(" UNION ");

                //Assistante
                //Cast Assi_Id to int car ASSI_ID de type decimal et agent_id de type int gdm_id
                strSQL.AppendLine(" SELECT CAST(ASSI_ID as INTEGER)as gdm_id,ASSI_LIBE as nom ,null as prenom,AGEN_ID as agent_id, ");
                strSQL.AppendLine(" ASSI_EMAIL as email, ASSI_TELEPHONE as phone, ");
                strSQL.AppendLine(" 'Assistant' as type, 'Assistant Agent Talents' as service ");
                strSQL.AppendLine(" FROM Assistante ");
                strSQL.AppendLine(" left join Agent on Assistante.ASSI_CODE=Agent.ASSI_CODE OR Assistante.ASSI_CODE=Agent.ASSI_COD2 ");
                strSQL.AppendLine(" where ASSI_SUPP='N' and ASSI_LIBE!='sans' and Agent.AGEN_SUPP='N' and Assistante.SOCI_CODE='001' ");

                strSQL.AppendLine(" UNION ");
                //Contact_compta
                strSQL.AppendLine(" select CAST(COMP_ID as INTEGER) as gdm_id,COMP_LIBE as nom, null as prenom,null as agent_id, ");
                strSQL.AppendLine(" COMP_EMAIL as email,COMP_TEL as phone, ");
                strSQL.AppendLine(" 'administratif' as type, 'Comptabilité Talents' as service ");
                strSQL.AppendLine(" FROM Contact_compta ");
                strSQL.AppendLine(" where COMP_SUPP='N' and SOCI_CODE='001' ");

                strSQL.AppendLine(" UNION ");
                //Contact_juridique
                strSQL.AppendLine(" select CAST(JURI_ID as INTEGER)as gdm_id,JURI_LIBE as nom, null as prenom,null as agent_id, ");
                strSQL.AppendLine(" null as email,null as phone, ");
                strSQL.AppendLine(" 'administratif' as type, 'Contact Juridique' as service ");
                strSQL.AppendLine(" FROM Contact_juridique ");
                strSQL.AppendLine(" where JURI_SUPP='N' and SOCI_CODE='001' ");

                strSQL.AppendLine(" Order by service,nom");

                listAgent = _context.Database.SqlQuery<VMApiAgentActif>(strSQL.ToString())?.ToList();
                foreach (VMApiAgentActif agentActif in listAgent)
                {
                    switch (agentActif.service)
                    {
                        case "Assistant Agent Talents":
                        case "Comptabilité Talents":
                        case "Contact Juridique":
                            if (!string.IsNullOrEmpty(agentActif.nom))
                            {
                                string nameWithoutSpecialCaracter = agentActif.nom.Trim(new Char[] { ' ', '#' });
                                string[] fullName = nameWithoutSpecialCaracter.Split(' ');
                                if (fullName.Length > 1)
                                {
                                    agentActif.prenom = fullName[0];
                                    agentActif.nom = fullName[1];
                                }
                            }
                            break;
                    }
                }
                return listAgent;
            }
        }
    }
}
