using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Base;
using DataSourceRequest = Kendo.Mvc.UI.DataSourceRequest;
using DataSourceResult = Kendo.Mvc.UI.DataSourceResult;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.RefEntities;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static Ngdm.App.Enums.EnumParametrage;


namespace Ngdm.App.Business.Contractants
{
    public class ServiceContractant : ServiceBase
    {
        MappingContext<AutoMapperContractantConfig> _mappingContext = null;
        MappingContext<AutoMapperContractantListConfig> _mappingContextList = null;

        public ServiceContractant(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperContractantConfig>(SocieteCode);
            _mappingContextList = new MappingContext<AutoMapperContractantListConfig>(SocieteCode);
        }
        /// <summary>
        /// Gets Contractants List.
        /// </summary>
        /// <returns>List of Contractant</returns>
        public List<VMContractant> Liste(ISearchCritere critere)
        {
            return (List<VMContractant>)ListeGrille(critere, null).Data;
        }

        // Colonnes du SELECT de ListeGrille utilisables pour le tri et les filtres de la grille faits par SQL Server
        private static readonly HashSet<string> ColonnesGrille = new HashSet<string>(StringComparer.Ordinal)
        {
            "CONT_ID", "CONT_TYPE", "CIVI_CODE", "CONT_NOM", "CONT_PREN", "CONT_REPR_LEGA", "CONT_SIRE", "CONT_FISC",
            "QUAL_PAYE_CODE", "CONT_SUPP", "CONT_COMP_VMA", "CONT_COMP_ARTM", "CONT_DATE_CREA", "CONT_DATE_MODI", "CONT_OPER_CODE"
        };

        /// <summary>
        /// Liste des contractants pour la grille : seule la page affichée est lue (tri, filtres de colonne et pagination
        /// faits par SQL Server, voir RequeteGrilleSql.LirePage). Si la grille demande un tri ou un filtre non traduisible
        /// en SQL, ou si dsRequest est null : liste complète, triée/filtrée en mémoire par Kendo (ancien fonctionnement).
        /// </summary>
        public DataSourceResult ListeGrille(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();



                strSQLSelect.AppendLine(" SELECT CONT_ID, CONT_TYPE, CIVI_CODE, CONT_NOM, ");
                strSQLSelect.AppendLine(" CONT_PREN, CONT_REPR_LEGA, CONT_SIRE, ");
                strSQLSelect.AppendLine(" CONT_FISC, QUAL_PAYE_CODE, CONT_SUPP, ");
                strSQLSelect.AppendLine(" CONT_COMP_VMA, CONT_COMP_ARTM, ");
                strSQLSelect.AppendLine(" CONT_DATE_CREA, CONT_DATE_MODI, CONT_OPER_CODE ");

                strSQLFrom.AppendLine(" FROM Contractant ");

                if (critere != null && (critere.CritereItemId != null || critere.CritereItemCode != null))
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListContractantAffaire:
                            strSQLWhere.AppendLine($" AND ( ");
                            strSQLWhere.AppendLine($" ( CONT_ID IN (SELECT AFFA_CONT_ORIG_ID FROM Affaire WHERE AFFA_ID = {critere.CritereItemId}) )  ");
                            strSQLWhere.AppendLine($" OR ");
                            strSQLWhere.AppendLine($" ( CONT_ID IN (SELECT AFFA_CONT_COUR_ID FROM Affaire WHERE AFFA_ID = {critere.CritereItemId}) )  ");
                            strSQLWhere.AppendLine($" OR ");
                            strSQLWhere.AppendLine($" ( CONT_ID IN (SELECT AFFA_CONT_SUBR_ID FROM Affaire WHERE AFFA_ID = {critere.CritereItemId}) )  ");
                            strSQLWhere.AppendLine($" ) ");
                            break;
                    }
                }

                // YTR  : 16/07/2019
                // Gestion des doubons de contractants
                if (critere != null && critere.ListMode == EnumListMode.Selector_ListContractantDoublons)
                {
                    if (critere.CritereItemId.GetDecimalValue() != 0)
                    {
                        strSQLWhere.AppendLine($" AND CONT_ID != {critere.CritereItemId}  ");
                    }

                    if (String.IsNullOrEmpty(critere.CritereFiltre) == false)
                    {
                        strSQLWhere.AppendLine($" AND LOWER(LTRIM(RTRIM(CONT_NOM))) =LOWER(LTRIM(RTRIM({critere.CritereFiltre.ToSqlValue()}))) ");
                    }
                    if (String.IsNullOrEmpty(critere.CritereEtat) == false)
                    {
                        strSQLWhere.AppendLine($" AND LOWER(LTRIM(RTRIM(CONT_SIRE))) =LOWER(LTRIM(RTRIM({critere.CritereEtat.ToSqlValue()}))) ");
                    }
                }

                string sqlListe = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                DataSourceResult page = RequeteGrilleSql.LirePage<VMContractant>(_context.Database, sqlListe, dsRequest, ColonnesGrille,
                    "Q.[CONT_NOM] ASC", "CONT_ID", "ASC");
                if (page != null)
                    return page;

                strSQLSort.AppendLine(" ORDER BY CONT_NOM ");

                string sqlDb = $"{sqlListe} {strSQLSort.ToString()}";

                List<VMContractant> lstViewModel = _context.Database.SqlQuery<VMContractant>(sqlDb).ToList();
                return RequeteGrilleSql.ResultatComplet(lstViewModel, dsRequest);

            }
        }

        public string GetContractantName(decimal id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Contractant.FirstOrDefault(t => t.CONT_ID == id)?.CONT_NOM;
            }
        }

        public bool IsContractantDouteux(decimal id)
        {
            #region CodeVb6
            /*
Public Function ContractantDouteux(Code As String) As Boolean
    Dim strSQL As String
    Dim recCode As ADODB.Recordset
    
    On Error GoTo Gestion_Err
    
    Set recCode = New ADODB.Recordset
    strSQL = "SELECT QUAL_PAYE_CODE FROM Contractant WHERE CONT_ID=" & Code & ""
    
    recCode.Open strSQL, cn, adOpenStatic, adLockReadOnly, adCmdText
    If recCode.RecordCount > 0 Then
        recCode.MoveFirst
        If recCode!QUAL_PAYE_CODE <> "" And recCode!QUAL_PAYE_CODE <> STI_QUAL_PAYEUR_BON And Not IsNull(recCode!QUAL_PAYE_CODE) Then
            ContractantDouteux = True
        Else
            ContractantDouteux = False
        End If
    End If
Gestion_fin:
    On Error GoTo 0
    Err.Clear
    Set recCode = Nothing
    Exit Function
Gestion_Err:
    Select Case Err.Number
        Case 0
            '
        Case sys_SQLerreurConversion
            RaiseError 820, "STIContractant.ContractantDouteux"
        Case sti_erreur To sti_erreur_max
            Err.Raise Err.Number, Err.Source, Err.Description
        Case Else
            RaiseError 9999, "STIContractant.ContractantDouteux" & vbLf & Err.Number & vbLf & Err.Description
    End Select
End Function             
             */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                Contractant model = _context.Contractant.FirstOrDefault(t => t.CONT_ID == id);
                if (model != null)
                {
                    return string.IsNullOrEmpty(model.QUAL_PAYE_CODE) == false && model.QUAL_PAYE_CODE != CST_Common.STI_QUAL_PAYEUR_BON;
                }
            }
            return false;
        }

        public VMContractant GetContractant(decimal id)
        {
            VMContractant viewModel = null;
            if (id == 0)
            {
                viewModel = new VMContractant();
                // Par défaut, le type ets société (et non personne)
                viewModel.CONT_TYPE = "S";
                viewModel.CONT_DATE_CREA = DateTime.Now;
                viewModel.CONT_DATE_MODI = DateTime.Now;
                viewModel.CONT_OPER_CODE = CurrentUser.UserLogin;
                return viewModel;
            }


            using (EFDbContext _context = new EFDbContext())
            {
                Contractant model = _context.Contractant.FirstOrDefault(t => t.CONT_ID == id);
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Contractant, VMContractant>(model);
                }
                // à voir avec NBA : le code société de celle de login?
                viewModel.CONT_ADRE_CORR = getAdresseContractant(CurrentUser.UserSocieteLoginCode, viewModel.CONT_ID, CST_Common.STI_ADRESSE_CORRESP);
                viewModel.CONT_ADRE_FISC = getAdresseContractant(CurrentUser.UserSocieteLoginCode, viewModel.CONT_ID, CST_Common.STI_ADRESSE_FISCAL);

                return viewModel;
            }
        }
        public VMContractant GetContractant(decimal id, bool loadExtraData = false)
        {
            VMContractant viewModel = null;
            if (id == 0)
            {
                viewModel = new VMContractant();
                return viewModel;
            }


            using (EFDbContext _context = new EFDbContext())
            {
                Contractant model = _context.Contractant.FirstOrDefault(t => t.CONT_ID == id);
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Contractant, VMContractant>(model);
                }
                if (loadExtraData)
                {
                    // à voir avec NBA : le code société de celle de login?
                    viewModel.CONT_ADRE_CORR = getAdresseContractant(CurrentUser.UserSocieteLoginCode, viewModel.CONT_ID, CST_Common.STI_ADRESSE_CORRESP);
                    viewModel.CONT_ADRE_FISC = getAdresseContractant(CurrentUser.UserSocieteLoginCode, viewModel.CONT_ID, CST_Common.STI_ADRESSE_FISCAL);
                }
                return viewModel;
            }
        }

        private VMAdresse getAdresseContractant(string soci_code, decimal cont_id, string type = CST_Common.STI_ADRESSE_CORRESP)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                //MMA 16/02/2017 : Pour le moment je prends la première adresse (à voir avec NBA)
                VMAdresse adr = new VMAdresse();
                Adresse adrModel = _context.Adresse?.FirstOrDefault(a => a.CONT_ID == cont_id && a.TYPE_ADRE_CODE == type);
                if (adrModel == null)
                    return adr;
                adr = _mappingContext.GetViewModel<Adresse, VMAdresse>(adrModel, autoFilterBySociete: false);
                return adr;
            }
        }

        public string ContractantNom(EFDbContext _context, decimal? id, ref string MotCle)
        {

            Contractant unContractant = new Contractant();

            string ContractantNom = "";

            unContractant = _context.Contractant.FirstOrDefault(c => c.CONT_ID == id);



            if (id != 0)
            {
                if (unContractant != null)
                {

                    ContractantNom = unContractant.CONT_NOM;
                    MotCle = (unContractant.CONT_CODE == null ? unContractant.CONT_CODE : "");
                }
                else
                {
                    ContractantNom = "";
                }
            }
            else
            {
                ContractantNom = "";
            }

            return ContractantNom;


        }
        public string ContractantNom(decimal? id, ref string MotCle)
        {

            Contractant unContractant = new Contractant();

            string ContractantNom = "";
            using (EFDbContext _context = new EFDbContext())
            {
                unContractant = _context.Contractant.FirstOrDefault(c => c.CONT_ID == id);



                if (id != 0)
                {
                    if (unContractant != null)
                    {

                        ContractantNom = unContractant.CONT_NOM;
                        MotCle = (unContractant.CONT_CODE == null ? unContractant.CONT_CODE : "");
                    }
                    else
                    {
                        ContractantNom = "";
                    }
                }
                else
                {
                    ContractantNom = "";
                }
            }
            return ContractantNom;


        }

        public string ContractantNom(decimal? id)
        {
            Contractant unContractant = null;
            using (EFDbContext _context = new EFDbContext())
            {
                unContractant = _context.Contractant.FirstOrDefault(c => c.CONT_ID == id);
            }
            return unContractant?.CONT_NOM;
        }

        public VMContractant EnregisterContractant(VMContractant tContractant)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/623
                        tContractant.CONT_SUPP = tContractant.CONT_SUPP_BOOL.ToStrBool();
                        //17/04/2018

                        tContractant.CONT_PREN = tContractant.CONT_PREN.GetStringValue();
                        tContractant.CONT_FISC = tContractant.CONT_FISC.GetStringValue();
                        tContractant.CONT_COMM = tContractant.CONT_COMM.GetStringValue();


                        //end 
                        List<string> ListeMotSigniCorresp = null;
                        List<string> ListeMotSigniFisc = null;

                        tContractant.CONT_ADRE_FISC.ADRE_NOM = tContractant.CONT_ADRE_CORR.ADRE_NOM = tContractant.CONT_NOM;
                        tContractant.CONT_ADRE_FISC.ADRE_PREN = tContractant.CONT_ADRE_CORR.ADRE_PREN = tContractant.CONT_PREN;
                        tContractant.CONT_ADRE_FISC.ADRE_OPER_CODE = tContractant.CONT_ADRE_FISC.ADRE_OPER_CODE = CurrentUser.UserLogin;

                        if (tContractant.CONT_ID == 0)
                        {
                            decimal newId = ServiceIdentification.IdentifiantContractant(_context);

                            // appel méthode ajout
                            SaveContractant(_context, tContractant, ListeMotSigniCorresp, ListeMotSigniFisc, newContractantID: newId, ajout: true);
                        }
                        else
                        {
                            // appel méthode modif
                            SaveContractant(_context, tContractant, ListeMotSigniCorresp, ListeMotSigniFisc, newContractantID: tContractant.CONT_ID, ajout: false);
                        }
                        _context.SaveChanges();
                        dbContextTransaction.Commit();

                        // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                        VMContractant itemSaved = GetContractant(tContractant.CONT_ID);
                        return itemSaved;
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

        public void SaveContractant(EFDbContext _context, VMContractant tContractant, List<string> MotSigniCorr, List<string> MotSigniFisc, decimal newContractantID, bool ajout = true)
        {
            /* MotSigniCorr = new List<string>();
             MotSigniFisc = new List<string>();*/
            VMAdresse AdresseCorr = tContractant.CONT_ADRE_CORR;
            VMAdresse AdresseFisc = tContractant.CONT_ADRE_FISC;


            ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);

            decimal origContractantId = tContractant.CONT_ID;
            //Recup info nouvelle société : passée en paramètre.
            //Dim ttalentarchive2 As TalentArchive
            Contractant rec1Contractant = new Contractant();


            // signalétique générale
            tContractant.CONT_ID = newContractantID;
            tContractant.CONT_NOM = tContractant.CONT_NOM?.Trim();
            tContractant.CONT_PREN = tContractant.CONT_PREN?.Trim();
            if (ajout)
            {



                string codeContractant = "";
                if (string.IsNullOrEmpty(tContractant.CONT_CODE))
                {
                    bool motCleOk = MotCleComptableValide(_context, codeContractant);
                    if (string.IsNullOrEmpty(codeContractant) == false)
                        tContractant.CONT_CODE = codeContractant;
                }
                tContractant.CONT_DATE_CREA = DateTime.Now;
            }
            tContractant.CONT_DATE_MODI = DateTime.Now;

            //******************* Enregistrer le talent:
            if (ajout)
            {
                rec1Contractant = GetModelForInsert<VMContractant, Contractant>(_context, tContractant);
                rec1Contractant.CONT_ID = newContractantID;
                _context.Contractant.Add(rec1Contractant);
            }
            else
            {
                // 04/01/2017 YTR & SST
                // Optimisation perf  à cause de
                // TModel model = ctx.Set<TModel>().FirstOrDefault(exp);
                // dans GetModelForUpdate
                // On passe de 42 sec à 2 sec en envoyant directement le model
                //MCA : 09/01/2017
                //ajout di critere du filtre tymo_code et soci_Code
                Contractant contModel = _context.Contractant.FirstOrDefault(c => c.CONT_ID == newContractantID);
                rec1Contractant = GetModelForUpdate<VMContractant, Contractant>(_context, tContractant, contModel);
                _context.Entry(rec1Contractant).State = System.Data.Entity.EntityState.Modified;
            }


            AdresseCorr.CONT_ID = AdresseFisc.CONT_ID = newContractantID;
            serviceAdresse.EnregistreAdresses(_context, CST_Common.STI_REPERT_CONTRACTANT, newContractantID, AdresseCorr, AdresseFisc, MotSigniCorr, MotSigniFisc);


        }

        private bool MotCleComptableValide(EFDbContext _context = null, string code = "")
        {
            if (string.IsNullOrEmpty(code))
                return false;
            if (_context == null)
            {
                using (EFDbContext ctx = new EFDbContext())
                {
                    return ctx.Contractant.Any(t => t.CONT_CODE == code) == false;
                }
            }
            return _context.Contractant.Any(t => t.CONT_CODE == code) == false;
        }

        public List<VMSelectItem> ListContractantComptable()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQLQuery = $"SELECT COMP_CODE as ItemCode, COMP_LIBE as ItemLabel ";
                strSQLQuery += " FROM Contact_compta ";
                strSQLQuery += $" WHERE SOCI_CODE ={SocieteCode} ";
                strSQLQuery += " ORDER BY ItemLabel";
                List<VMSelectItem> listItem = _context.Database.SqlQuery<VMSelectItem>(strSQLQuery)?.ToList();
                return listItem;
            }
        }
        public List<VMContact_compta> ListContractantComptableStat()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQLQuery = $"SELECT COMP_CODE , COMP_LIBE  ";
                strSQLQuery += " FROM Contact_compta ";
                strSQLQuery += $" WHERE SOCI_CODE ={SocieteCode} ";
                strSQLQuery += " ORDER BY COMP_LIBE";
                List<VMContact_compta> listItem = _context.Database.SqlQuery<VMContact_compta>(strSQLQuery)?.ToList();
                return listItem;
            }
        }
        private string FiltreContractant(string strTexte, string strCritere)
        {

            string[] strRecherche;
            // int l;
            string strFind = "";
            strRecherche = strTexte.Split(' '); //MMA 16/03/2017 => Pourquoi le split et le variable 'l' alros qu'il n'y a pas  une boucle.
            if (strRecherche != null && strRecherche.Any())
            {
                int position = 0;
                strRecherche[position] = strRecherche[position].FormatSql();
                if (strCritere == "id")
                {
                    strFind += " ( " + ("Contractant.CONT_ID").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
                if (strCritere == "siren")
                {
                    strFind += " ( " + ("Contractant.CONT_SIRE").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
                if (strCritere == "representant")
                {
                    strFind += " ( " + ("Contractant.CONT_REPR_LEGA").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
                if (strCritere == "nom" && strTexte != "Tous")
                {
                    string left = (strTexte.Replace("[", "").Replace("]", "").Split('-')[0]);
                    string right = (strTexte.Replace("[", "").Replace("]", "").Split('-')[1]);
                    strFind += $" ( LEFT({ ("Contractant.CONT_NOM").ElimineAccentSQL() },1) between '{left}' and '{right}')";
                }
                else if (strCritere == "type")
                {
                    strFind += " ( " + ("Contractant.CONT_TYPE").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
                else if (strCritere == "supprime")
                {
                    strFind += " ( " + ("Contractant.CONT_SUPP").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
                else if (strCritere == "type")
                {
                    strFind += " ( " + ("Contractant.CONT_TYPE").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
                else if (strCritere == "payeur")
                {
                    strFind += " ( " + ("Contractant.QUAL_PAYE_CODE").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
                else if (strCritere == "liste")
                {
                    strFind += " ( " + ("Contractant.CONT_ID").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
                else if (strCritere == "prenom")
                {
                    strFind += " ( " + ("Contractant.CONT_PREN").ElimineAccentSQL() + " like '" + strRecherche[position].ElimineAccents() + "' )";
                }
            }
            strFind = strFind.Replace("*", "%");
            strFind = strFind.Replace("?", "_");
            return strFind;
        }
        /// <summary>
        /// renvoi un objet VMTVA
        /// </summary>
        /// <param name="vmTvaContractant">est un objet VMTVA
        /// on a besoin des props suivantes de cet objet 
        /// TVATaux, TVACode, LocaFisc, CompVent, CompTVAColl, CompTVAPaye
        /// </param>
        /// <param name="IdContractant">l'id du contractant</param>
        /// <returns></returns>
        public VMTVA GetTvaContractant(decimal? idContractant = 0)
        {
            //Les props qu'on a besoin de l'objet vmTvaContractant
            //string TVATaux = null,
            //string TVACode = null,
            //string LocaFisc = null,
            //string CompVent = null,
            //string CompTVAColl = null,
            //string CompTVAPaye = null

            VMTVA vmTvaContractant = null;
            idContractant = (idContractant == null) ? 0 : idContractant;
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQLQuery = "SELECT CONTRACTANT.LOCA_FISC_CODE,TVA.TVA_TAUX,TVA.TVA_CODE, ";
                strSQLQuery += " TVA.TVA_COMP_VENT,TVA.TVA_COMP_TVA_COLL,TVA_COMP_TVA_PAYE ";
                strSQLQuery += " FROM CONTRACTANT ";
                strSQLQuery += " LEFT JOIN LOCALISATION_FISCALE ON CONTRACTANT.LOCA_FISC_CODE = LOCALISATION_FISCALE.LOCA_FISC_CODE ";
                strSQLQuery += $" LEFT JOIN TVA_DEFAUT ON TVA_DEFAUT.LOCA_FISC_CODE = LOCALISATION_FISCALE.LOCA_FISC_CODE AND TVA_DEFAUT.SOCI_CODE = '{SocieteCode}' ";
                strSQLQuery += " LEFT JOIN TVA ON TVA_DEFAUT.TVA_CODE = TVA.TVA_CODE ";
                strSQLQuery += $" WHERE CONT_ID='{idContractant}' ";
                strSQLQuery += $" AND TVA.SOCI_CODE='{SocieteCode}' ";

                vmTvaContractant = _context.Database.SqlQuery<VMTVA>(strSQLQuery).ToList().FirstOrDefault();
                if (vmTvaContractant == null)
                {
                    strSQLQuery = "SELECT CONTRACTANT.LOCA_FISC_CODE,TVA.TVA_TAUX,TVA.TVA_CODE, ";
                    strSQLQuery += " TVA.TVA_COMP_VENT,TVA.TVA_COMP_TVA_COLL,TVA_COMP_TVA_PAYE ";
                    strSQLQuery += " FROM CONTRACTANT  ";
                    strSQLQuery += " LEFT JOIN LOCALISATION_FISCALE ON CONTRACTANT.LOCA_FISC_CODE = LOCALISATION_FISCALE.LOCA_FISC_CODE";
                    strSQLQuery += " LEFT JOIN TVA ON TVA.LOCA_FISC_CODE = LOCALISATION_FISCALE.LOCA_FISC_CODE ";

                    strSQLQuery += $" WHERE CONT_ID='{idContractant}' ";
                    strSQLQuery += $" AND TVA.SOCI_CODE='{SocieteCode}' ";

                    vmTvaContractant = _context.Database.SqlQuery<VMTVA>(strSQLQuery).ToList().FirstOrDefault();
                }
                return vmTvaContractant;
            }
        }
        public bool ContractantExiste(decimal? idContractant)
        {
            if (idContractant == null)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Contractant.Any(c => c.CONT_ID == idContractant);
            }
        }


        public List<VMDataRule> ControleSuppressionContractant(decimal idContractant)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            using (EFDbContext _context = new EFDbContext())
            {
                if (_context.Affaire.Any(m => m.AFFA_CONT_ORIG_ID == idContractant || m.AFFA_CONT_COUR_ID == idContractant))
                {
                    modelStateErrorList.Add(new VMDataRule("Vous ne pouvez pas supprimer un Contractant ayant des affaires !"));
                }
                return modelStateErrorList;
            }
        }

        public void SuppressionPhysique(decimal idContractant)
        {
            ServiceOeuvre serviceOeuvre = new ServiceOeuvre(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        var list = _context.Oeuvre.Where(o => o.OEUV_PROD_DROI == idContractant
                        || o.OEUV_PROD_INIT == idContractant);
                        var queryIds = from o in list.ToList() select o.OEUV_ID;
                        List<decimal> oeuvreIDs = queryIds.ToList();
                        foreach (decimal idOeuvre in oeuvreIDs)
                        {
                            serviceOeuvre.SuppressionPhysique(_context, idOeuvre);
                        }
                        int nbrRowsDeleted = _context.PS_DELETE_CONTRACTANT(idContractant, SocieteCode);
                        dbContextTransaction.Commit();
                    }
                    catch
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }

        //public void DeleteContractant(decimal idContractant)
        //{
        //    using (EFDbContext _context = new EFDbContext())
        //    {
        //        using (var dbContextTransaction = _context.Database.BeginTransaction())
        //        {
        //            try
        //            {
        //                string ChaineSQL = " DELETE FROM  Contractant ";
        //                ChaineSQL += $" WHERE CONT_ID ={idContractant.GetDecimalValue()}";
        //                _context.Database.ExecuteSqlCommand(ChaineSQL);

        //                //ou Suppression logique
        //                //string ChaineSQL = " UPDATE Contractant ";
        //                //ChaineSQL += " SET ";
        //                //ChaineSQL += " CONT_SUPP = 'O', ";
        //                //ChaineSQL += " CONT_SUPP_EFFE = GETDATE() ";
        //                //ChaineSQL += $" WHERE CONT_ID ={idContractant.GetDecimalValue()}";
        //                //_context.Database.ExecuteSqlCommand(ChaineSQL);

        //                // Valider la transaction
        //                dbContextTransaction.Commit();
        //            }

        //            catch (System.Exception ex)
        //            {
        //                dbContextTransaction.Rollback();
        //                throw;
        //            }
        //        }
        //    }


    }
}