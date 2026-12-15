using LinqKit;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Base;
using DataSourceRequest = Kendo.Mvc.UI.DataSourceRequest;
using DataSourceResult = Kendo.Mvc.UI.DataSourceResult;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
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
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.AutresObjets
{

    public class ServiceAyantDroit : ServiceBase
    {
        MappingContext<AutoMapperAutresObjetsConfig> _mappingContext = null;
        MappingContext<AutoMapperAutresObjetsListConfig> _mappingContextList = null;
        public ServiceAyantDroit(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperAutresObjetsConfig>(SocieteCode);
            _mappingContextList = new MappingContext<AutoMapperAutresObjetsListConfig>(SocieteCode);
        }

        public List<VMAyant_droit> Liste(ISearchCritere critere)
        {
            return (List<VMAyant_droit>)ListeGrille(critere, null).Data;
        }

        // Colonnes du SELECT de ListeGrille utilisables pour le tri et les filtres de la grille faits par SQL Server
        // (AYAN_CONS exclue : colonne text, non triable par SQL Server)
        private static readonly string[] ColonnesGrille =
        {
            "AYAN_ID", "CIVI_CODE", "AYAN_NOM", "AYAN_PREN", "AYAN_TVA", "TalentFullName", "AYAN_DATE_CREA", "AYAN_SUPP",
            "AYAN_SUPP_EFFE", "AYAN_OPER_CODE", "AYAN_DATE_MODI", "CIVI_SEXE", "NATI_CODE", "AYAN_MOT_CLE", "AYAN_RESI_FISC_PAYS",
            "AYAN_DATE_TVA", "AYAN_NUME_IDEN_TVA", "AYAN_NUM_SS", "AYAN_ADRE_SS", "AYAN_RESI_FRAN", "AYAN_BANC_NOM",
            "AYAN_BANC_ADRE", "AYAN_BANC_CP", "AYAN_BANC_VILL", "AYAN_BANC_IBAN", "AYAN_BANC_RIB", "AYAN_MODE_REGL", "AYAN_BANC_BIC"
        };

        /// <summary>
        /// Liste des ayants droit pour la grille : seule la page affichée est lue (tri, filtres de colonne et pagination
        /// faits par SQL Server, voir RequeteGrilleSql.LirePage). Si la grille demande un tri ou un filtre non traduisible
        /// en SQL, ou si dsRequest est null : liste complète, triée/filtrée en mémoire par Kendo (ancien fonctionnement).
        /// Un ayant droit lié à plusieurs talents (Herite) apparaît sur plusieurs lignes, comme avant : CLE_GRILLE
        /// (ayant droit + lien Herite) départage ces lignes pour que la pagination reste stable.
        /// </summary>
        public DataSourceResult ListeGrille(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMAyant_droit> listViewModel = new List<VMAyant_droit>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder($" WHERE Ayant_droit.soci_code='{SocieteCode}'");

                strSQLSelect.AppendLine("SELECT Ayant_Droit.AYAN_ID, Ayant_Droit.CIVI_CODE, AYAN_NOM, ");
                strSQLSelect.AppendLine(" AYAN_PREN, AYAN_TVA,tale_pseu_nom + ' ' + tale_pseu_pren as TalentFullName,");
                strSQLSelect.AppendLine(" AYAN_DATE_CREA, AYAN_SUPP, AYAN_SUPP_EFFE, ");
                // AYAN_DATE_CREA et AYAN_TVA n'apparaissent qu'une fois (colonnes en double interdites dans une sous-requête ;
                // sans effet, Entity Framework lisait déjà la première)
                strSQLSelect.AppendLine(" AYAN_OPER_CODE, AYAN_DATE_MODI");
                //Ajouté le 4.5.2017
                strSQLSelect.AppendLine(" , Civilite.CIVI_SEXE");
                strSQLSelect.AppendLine(" , Ayant_Droit.NATI_CODE, AYAN_CONS,AYAN_MOT_CLE,AYAN_RESI_FISC_PAYS,AYAN_DATE_TVA");
                strSQLSelect.AppendLine(" , AYAN_NUME_IDEN_TVA, AYAN_NUM_SS, AYAN_ADRE_SS,AYAN_RESI_FRAN");
                strSQLSelect.AppendLine(" , AYAN_BANC_NOM, AYAN_BANC_ADRE, AYAN_BANC_CP, AYAN_BANC_VILL");
                //*   *****************                                                                                                                 
                strSQLSelect.AppendLine(" , AYAN_BANC_IBAN, AYAN_BANC_RIB, AYAN_MODE_REGL ,AYAN_BANC_BIC ");
                // Clé unique de la ligne, pour l'ordre de pagination seulement (non lue par le modèle)
                strSQLSelect.AppendLine(" , CONVERT(VARCHAR(20), Ayant_Droit.AYAN_ID) + '-' + ISNULL(CONVERT(VARCHAR(20), Herite.HERI_ID), '0') AS CLE_GRILLE ");

                strSQLFrom.AppendLine(" FROM Ayant_Droit ");

                strSQLFrom.AppendLine(" left JOIN Herite on Ayant_Droit.AYAN_id= Herite.AYAN_ID  and Ayant_Droit.soci_code= Herite.soci_code ");
                strSQLFrom.AppendLine(" left join Talent on Herite.Tale_id = talent.tale_id and herite.soci_code=talent.soci_code ");
                //Ajouté le 4.5.2017                                                                                                        
                strSQLFrom.AppendLine(" left join Civilite on Civilite.civi_code = Ayant_droit.civi_code");
                //*********************                                                                                                     
                strSQLWhere.AppendLine(critere.ToSqlClause<VMAyant_droit>());

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                DataSourceResult page = RequeteGrilleSql.LirePage<VMAyant_droit>(_context.Database, sqlDb, dsRequest,
                    new HashSet<string>(ColonnesGrille, StringComparer.Ordinal), "Q.[AYAN_NOM] ASC", "CLE_GRILLE", "ASC");
                if (page != null)
                {
                    CompleterLignes((List<VMAyant_droit>)page.Data);
                    return page;
                }

                listViewModel = _context.Database.SqlQuery<VMAyant_droit>(sqlDb).ToList();
                CompleterLignes(listViewModel);
                return RequeteGrilleSql.ResultatComplet(listViewModel, dsRequest);
            }
        }

        /// <summary>Booléens d'affichage calculés à partir des colonnes O/N lues (inchangé)</summary>
        private static void CompleterLignes(List<VMAyant_droit> listViewModel)
        {
            foreach (VMAyant_droit viewModel in listViewModel)
            {
                // Boolean - Read
                viewModel.AYAN_RESI_FRAN_BOOL = viewModel.AYAN_RESI_FRAN.IsTrue();
                viewModel.AYAN_TVA_BOOL = viewModel.AYAN_TVA.IsTrue();
                viewModel.AYAN_SUPP_BOOL = viewModel.AYAN_SUPP.IsTrue();
                viewModel.AYAN_CHQ_DIRE_BQ_BOOL = viewModel.AYAN_CHQ_DIRE_BQ.IsTrue();
                //viewModel.AYAN_DROI_HIST_TVA=
                viewModel.AYAN_DROIT_ADRE_CORR.ADRE_CONF_BOOL = viewModel.AYAN_DROIT_ADRE_CORR.ADRE_CONF.IsTrue();
                viewModel.AYAN_DROIT_ADRE_FISC.ADRE_CONF_BOOL = viewModel.AYAN_DROIT_ADRE_FISC.ADRE_CONF.IsTrue();
            }
        }

        //private VMAdresse getAdresseAyantDroit(string userSocieteLoginCode, decimal aYAN_ID, string type)
        //{
        //    using (EFDbContext _context = new EFDbContext())
        //    {
        //        VMAdresse adr = new VMAdresse();
        //        Adresse adrModel = _context.Adresse?.FirstOrDefault(a => a.AYAN_ID == aYAN_ID && a.SOCI_CODE == userSocieteLoginCode && a.TYPE_ADRE_CODE == type);
        //        if (adrModel == null)
        //            return adr;
        //        adr = _mappingContext.GetViewModel<Adresse, VMAdresse>(adrModel);
        //        return adr;
        //    }
        //}

        public List<VMTVA_AD_Compteur> GetHistoriqueTVA(string userSocieteLoginCode, decimal aYAN_ID)
        {

            List<VMTVA_AD_Compteur> lst = new List<VMTVA_AD_Compteur>();

            using (EFDbContext _context = new EFDbContext())
            {
                var tvaAD = _context.TVA_AD_Compteur.Where(t => t.AYAN_ID == aYAN_ID && t.SOCI_CODE == userSocieteLoginCode).ToList();
                if (tvaAD == null || tvaAD.Any() == false)
                    return lst;
                // tvaAD = tvaAD.FindAll(t => t.AYAN_ID == aYAN_ID && t.SOCI_CODE == userSocieteLoginCode);
                lst = _mappingContextList.GetListViewModel<TVA_AD_Compteur, VMTVA_AD_Compteur>(tvaAD);
                return lst;
            }

        }

        public string GetCiviSexe(string civiCode, out string civiSexe, EFDbContext _context = null)
        {
            string strCiviSexe = "";
            string strSQL = "";
            strSQL = $"select * from Civilite where CIVI_CODE='{ civiCode }'";
            using (EFDbContext ctx = new EFDbContext())
            {
                List<Civilite> test = ctx.Database.SqlQuery<Civilite>(strSQL).ToList();
                strCiviSexe = test.First().CIVI_SEXE;
            }
            civiSexe = strCiviSexe;
            return civiSexe;
        }

        public bool CreationMotCleComptable(string Nom, string Prenom, string Sexe, out string MotCle, EFDbContext _context = null)
        {
            try
            {
                // renvoi true si mot clé OK, false si existe déjà
                string strMotCle = "";
                string strSQL = "";
                //  string Sexe = GetCiviSexe();
                if (Sexe == CST_Common.STI_SOCIETE)
                {
                    if (Nom.Length >= 11)
                        //strMotCle = Nom.TesteChaineAlphaNum().Remove(11);
                      //  strMotCle = Nom.ElimineAccents().TesteChaineAlphaNum().Remove(11);
                    strMotCle =  FormatMotCle(Nom,11);
                    else
                        strMotCle = Nom.ElimineAccents().TesteChaineAlphaNum();
                }
                else
                {//   strMotCle = Left(TesteChaineAlphaNum(Nom), 9) & Left(TesteChaineAlphaNum(ElimineAccents(Prenom)), 2)

                    if (Nom.Length >= 9)
                        //  strMotCle = Nom.TesteChaineAlphaNum().Remove(9) + Prenom.ElimineAccents().TesteChaineAlphaNum().Remove(2);
                        strMotCle = FormatMotCle(Nom, 9) + FormatMotCle(Prenom, 2);
                    else
                        // strMotCle = Nom.TesteChaineAlphaNum() + Prenom.ElimineAccents().TesteChaineAlphaNum().Remove(2);
                        strMotCle = Nom.TesteChaineAlphaNum() + FormatMotCle(Prenom, 2);
                }

                //   strSQL = "SELECT * FROM Ayant_Droit WHERE AYAN_MOT_CLE='" & strMotCle & "'"
                //Vérifier l'existance du code!
                strSQL = $"SELECT Count(*) FROM Ayant_Droit WHERE AYAN_MOT_CLE='{ strMotCle }'";

                int existantCount = 0;
                if (_context == null)
                {
                    using (EFDbContext ctx = new EFDbContext())
                    {
                        existantCount = ctx.Database.SqlQuery<int>(strSQL).ToList().FirstOrDefault();
                    }
                }
                else
                {
                    existantCount = _context.Database.SqlQuery<int>(strSQL).ToList().FirstOrDefault();
                }

                MotCle = strMotCle;
                return existantCount <= 0;
            }
            catch (System.Exception ex)
            {
                string msg = ex.Message;
                MotCle = null;
                return false;
            }
        }
        private string FormatMotCle(string input, int index)
        {
            string output = input.ElimineAccents().TesteChaineAlphaNum();
            if (output.Length > index)
            {
                output = output.Remove(index);
            }
            else if (output.Length < index)
            {
                return output;
            }
            return output;
        }

        private void MajTva(EFDbContext _context, VMAyant_droit item, int annee, decimal ?mont)
        {
            if (mont == null)
                return;

            List<TVA_AD_Compteur>  lstTva = _context.TVA_AD_Compteur.Where( tva => tva.AYAN_ID == item.AYAN_ID).ToList();
            string strSQL = ""; 
            if (lstTva.Any(tva => tva.TVAA_ANNE == annee))
            {
                strSQL += " UPDATE TVA_AD_Compteur ";
                strSQL += $" SET TVAA_DATE = '{annee}-01-01', ";
                strSQL += $" TVAA_MONT = {mont.ToSqlDecimal()} ";
                strSQL += $" WHERE AYAN_ID = {item.AYAN_ID} ";
                strSQL += $" AND TVAA_ANNE = {annee} ";
            }
            else
            {
                strSQL += " insert into TVA_AD_Compteur (AYAN_ID, SOCI_CODE, TVAA_ANNE, TVAA_MONT, TVAA_DATE) ";
                strSQL += $" Values ({item.AYAN_ID}, '{SocieteCode}',{annee}, {mont.ToSqlDecimal()} ,'{annee}-01-01')";
            }
            _context.Database.ExecuteSqlCommand(strSQL);
        }

        public VMAyant_droit Save(VMAyant_droit item)
        {
            if (item == null)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // MCA / SST : 25/04/2018
                        // Champ SS - Write
                        item.AYAN_NUM_SS = $"{item.SS_PREFIX.GetStringValue()}{item.SS_SUFFIX.GetStringValue()}";

                        item.AYAN_BANC_RIB = $"{item.BANQUE.CompleteSaisie(5)} {item.GUICHET.CompleteSaisie(5)} {item.COMPTE.CompleteSaisie(11)} {item.CLE}";
                        List<string> ListeMotSigniCorresp = null;
                        List<string> ListeMotSigniFisc = null;
                        item.SOCI_CODE = SocieteCode;
                        string repCode = _context.Societe.Where(s => s.SOCI_CODE == item.SOCI_CODE)?.ToList()?.FirstOrDefault().SOCI_REPE_AYAN;
                        item.AYAN_DROIT_ADRE_FISC.ADRE_NOM = item.AYAN_DROIT_ADRE_CORR.ADRE_NOM = item.AYAN_NOM;
                        item.AYAN_DROIT_ADRE_FISC.ADRE_PREN = item.AYAN_DROIT_ADRE_CORR.ADRE_PREN = item.AYAN_PREN;
                        item.AYAN_DROIT_ADRE_FISC.REPE_CODE = item.AYAN_DROIT_ADRE_FISC.REPE_CODE = repCode;
                        item.AYAN_DROIT_ADRE_FISC.ADRE_OPER_CODE = item.AYAN_DROIT_ADRE_FISC.ADRE_OPER_CODE = item.AYAN_OPER_CODE = CurrentUser.UserLogin;

                        // Boolean - Write
                        item.AYAN_RESI_FRAN = item.AYAN_RESI_FRAN_BOOL.ToStrBool();
                        item.AYAN_TVA = item.AYAN_TVA_BOOL.ToStrBool();
                        item.AYAN_SUPP = item.AYAN_SUPP_BOOL.ToStrBool();
                        item.AYAN_CHQ_DIRE_BQ = item.AYAN_CHQ_DIRE_BQ_BOOL.ToStrBool();
                        item.AYAN_DROIT_ADRE_CORR.ADRE_CONF = item.AYAN_DROIT_ADRE_CORR.ADRE_CONF_BOOL.ToStrBool();
                        item.AYAN_DROIT_ADRE_FISC.ADRE_CONF = item.AYAN_DROIT_ADRE_FISC.ADRE_CONF_BOOL.ToStrBool();
                        Societe ste = _context.Societe.Where(s => s.SOCI_CODE == SocieteCode)?.FirstOrDefault();
                        VMSociete vmSte = _mappingContext.GetViewModel<Societe, VMSociete>(ste);

                        // Save TVA année en cours
                        MajTva(_context, item, DateTime.Now.Year, item.AD_COMP_TVA_M);
                        // Save TVA année pred
                        MajTva(_context, item, DateTime.Now.Year-1, item.AD_COMP_TVA_N);


                        if (item.AYAN_ID == 0)
                        {
                            //// Si on est en cas de création
                            //model = GetModelForInsert<VMAyant_droit, Ayant_droit>(_context, item);
                            //model.AYAN_DATE_CREA = DateTime.Now;
                            //model.AYAN_DATE_MODI = DateTime.Now;
                            //model.AYAN_OPER_CODE = CurrentUser.UserLogin;
                            //model.SOCI_CODE = SocieteCode;
                            decimal newId = ServiceIdentification.IdentifiantAyantDroit(_context, SocieteCode);
                            AjoutAyantDroit(_context, item, vmSte.SOCI_REPE_AYAN, ListeMotSigniCorresp, ListeMotSigniFisc, newAyantDroitID: newId, ajout: true);
                            // item.AYAN_ID = newId;


                        }
                        else
                        {
                            //model = GetModelForUpdate<VMAyant_droit, Ayant_droit>(_context, item, i => i.AYAN_ID == item.AYAN_ID && i.SOCI_CODE == SocieteCode);
                            //model.AYAN_DATE_MODI = DateTime.Now;
                            //model.AYAN_OPER_CODE = CurrentUser.UserLogin;
                            AjoutAyantDroit(_context, item, vmSte.SOCI_REPE_AYAN, ListeMotSigniCorresp, ListeMotSigniFisc, newAyantDroitID: item.AYAN_ID, ajout: false);
                            item.AYAN_DATE_MODI = DateTime.Now;
                        }
                        // Ecriture dans la base de données Sql server
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
                        //MCA : bug : Ticket N° 147 du 22-01-2018 : Ayant droit
                        // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                        VMAyant_droit itemSaved = GetAyantDroit(item.AYAN_ID, true);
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

        public VMAyant_droit GetAyantDroit(decimal? id, bool loadExtraData = false)
        {
            VMAyant_droit viewModel = new VMAyant_droit();
            using (EFDbContext _context = new EFDbContext())
            {
                Ayant_droit model = _context.Ayant_droit.FirstOrDefault(t => t.AYAN_ID == id && t.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Ayant_droit, VMAyant_droit>(model);
                }
                // MCA / SST : 25/04/2018
                // Champ SS - Read
                if (string.IsNullOrEmpty(viewModel.AYAN_NUM_SS) == false)
                {
                    viewModel.SS_PREFIX = viewModel.AYAN_NUM_SS?.Substring(0, viewModel.AYAN_NUM_SS.Length - 2);
                    viewModel.SS_SUFFIX = viewModel.AYAN_NUM_SS?.Substring(viewModel.AYAN_NUM_SS.Length - 2);
                }

                if (loadExtraData)
                {
                    ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);
                    List<VMTVA_AD_Compteur> lstTva = GetHistoriqueTVA(CurrentUser.UserSocieteLoginCode, viewModel.AYAN_ID);
                    viewModel.AD_COMP_TVA_M = lstTva?.FirstOrDefault(t => t.TVAA_ANNE == DateTime.Now.Year)?.TVAA_MONT;
                    viewModel.AD_COMP_TVA_N = lstTva?.FirstOrDefault(t => t.TVAA_ANNE == DateTime.Now.Year-1)?.TVAA_MONT;
                    viewModel.AYAN_DROIT_ADRE_CORR = serviceAdresse.GetAdresse<VMAyant_droit>(CurrentUser.UserSocieteLoginCode, viewModel.AYAN_ID, CST_Common.STI_ADRESSE_CORRESP);
                    viewModel.AYAN_DROIT_ADRE_FISC = serviceAdresse.GetAdresse<VMAyant_droit>(CurrentUser.UserSocieteLoginCode, viewModel.AYAN_ID, CST_Common.STI_ADRESSE_FISCAL);
                }             
                return viewModel;
            }

        }

        private void AjoutAyantDroit(EFDbContext _context, VMAyant_droit tAyantDroit, string repAyantDroit, List<string> MotSigniCorr, List<string> MotSigniFisc, decimal newAyantDroitID, bool ajout = true)
        {
            VMAdresse AdresseCorr = tAyantDroit.AYAN_DROIT_ADRE_CORR;
            VMAdresse AdresseFisc = tAyantDroit.AYAN_DROIT_ADRE_FISC;


            ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);

            decimal origTalentId = tAyantDroit.AYAN_ID;
            Ayant_droit rec1AyantDroit = new Ayant_droit();
            // signalétique générale
            tAyantDroit.AYAN_ID = newAyantDroitID;
            tAyantDroit.AYAN_SUPP = tAyantDroit.AYAN_SUPP_BOOL.ToStrBool();
            tAyantDroit.AYAN_TVA = tAyantDroit.AYAN_TVA_BOOL.ToStrBool();
            tAyantDroit.AYAN_RESI_FRAN = tAyantDroit.AYAN_RESI_FRAN_BOOL.ToStrBool();
            if (ajout)
            {
                string motCleAyantDroit = "";
                if (string.IsNullOrEmpty(tAyantDroit.AYAN_MOT_CLE))
                {
                    bool motCleOk = CreationMotCleComptable(tAyantDroit.AYAN_NOM, tAyantDroit.AYAN_PREN, tAyantDroit.CIVI_SEXE, out motCleAyantDroit, _context);
                    if (string.IsNullOrEmpty(motCleAyantDroit) == false)
                        tAyantDroit.AYAN_MOT_CLE = motCleAyantDroit;
                }
                tAyantDroit.AYAN_DATE_CREA = DateTime.Now;

            }
            tAyantDroit.AYAN_DATE_MODI = DateTime.Now;

            //******************* Enregistrer Ayant Droit :
            if (ajout)
            {
                rec1AyantDroit = GetModelForInsert<VMAyant_droit, Ayant_droit>(_context, tAyantDroit);
                rec1AyantDroit.AYAN_ID = newAyantDroitID;
            }
            else
            {
                rec1AyantDroit = GetModelForUpdate<VMAyant_droit, Ayant_droit>(_context, tAyantDroit, t => t.AYAN_ID == newAyantDroitID && t.SOCI_CODE == CurrentUser.UserSocieteLoginCode);
                rec1AyantDroit.AYAN_SUPP_EFFE = tAyantDroit.AYAN_SUPP_EFFE;
            }


            AdresseCorr.AYAN_ID = AdresseFisc.AYAN_ID = newAyantDroitID;
            serviceAdresse.EnregistreAdresses(_context, repAyantDroit, newAyantDroitID, AdresseCorr, AdresseFisc, MotSigniCorr, MotSigniFisc);


        }

        public void DeleteAyantDroit(decimal id)
        {
            string sqlDelete = $"Delete from Ayant_droit where AYAN_ID={id} and SOCI_CODE={SocieteCode} ";
            using (EFDbContext _context = new EFDbContext())
            {
                //Ayant_droit item = _context.Ayant_droit.FirstOrDefault(i => i.AYAN_ID == id && i.SOCI_CODE == SocieteCode);
                //if (item == null)
                //    return;
                //_context.Ayant_droit.Remove(item);

                int nbrDelete = _context.Database.ExecuteSqlCommand(sqlDelete);
            }
        }
        public string AyantDroitDescription(string id, ref string Nom, ref string Prenom, ref string Consignes, ref string MotCle, ref string RIB, ref string NomBanque, ref string Iban)
        {
            string strRetour = "";
            if (id != "")
            {
                VMAyant_droit ayantDroit = GetAyantDroit(Convert.ToDecimal(id));
                if (ayantDroit != null)
                {
                    strRetour = ayantDroit.AYAN_NOM + " " + ayantDroit.AYAN_PREN;
                    Nom = ayantDroit.AYAN_NOM;
                    Prenom = ayantDroit.AYAN_PREN;
                    Consignes = ayantDroit.AYAN_CONS;
                    MotCle = ayantDroit.AYAN_MOT_CLE;
                    RIB = ayantDroit.AYAN_BANC_RIB;
                    NomBanque = ayantDroit.AYAN_BANC_NOM;
                    Iban = ayantDroit.AYAN_BANC_IBAN;
                }
            }
            else
            {
                strRetour = "";
            }
            return strRetour;
        }

        public void IncComptTVA(EFDbContext _context, decimal? id, decimal? strTVA_N, int strTVA_N1)
        {
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            int annee = DateTime.Now.Year;
            string szSQL = $" SELECT * FROM TVA_AD_COMPTEUR ";
            szSQL += $" WHERE TVAA_ANNE > {annee - 2} and soci_code='{SocieteCode}'";
            List<VMTVA_AD_Compteur> lstTVA_AyanDroi = _context.Database.SqlQuery<VMTVA_AD_Compteur>(szSQL).ToList();
            VMTVA_AD_Compteur tva_AD_CptAnneeCourante = null;
            VMTVA_AD_Compteur tva_AD_CptAnneePrece = null;
            if (lstTVA_AyanDroi.Any())
            {//Annee courante
                tva_AD_CptAnneeCourante = IncrementeCptTVA_AD(_context, lstTVA_AyanDroi, id, strTVA_N, annee);
            }
            else
            {
                tva_AD_CptAnneeCourante = AjoutTva_AD_Compteur(_context, id, annee, strTVA_N);
            }
            //assusjetti si montant perçu superieur ou egal a dPlafondAnneeEnCours   
            int dPlafondAnneeEnCours = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPlafondTVAAnneeEnCours).ToIntValue();
            if (tva_AD_CptAnneeCourante.TVAA_MONT.GetDecimalValue() >= dPlafondAnneeEnCours && tva_AD_CptAnneeCourante.TVAA_DATE == null)
            {
                DateTime upDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 01);
                updateDateTva_AD_Cptr(_context, tva_AD_CptAnneeCourante, upDate);
            }
            //annee precedente
            tva_AD_CptAnneePrece = IncrementeCptTVA_AD(_context, lstTVA_AyanDroi, id, strTVA_N1, annee - 1);
            int dPlafondAnneePrecedente = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPlafondTVAAnneePrecedente).ToIntValue();
            if (tva_AD_CptAnneePrece.TVAA_MONT.GetDecimalValue() >= dPlafondAnneePrecedente && tva_AD_CptAnneePrece.TVAA_DATE == null)
            {
                DateTime upDate = new DateTime(DateTime.Now.Year, 01, 01);
                updateDateTva_AD_Cptr(_context, tva_AD_CptAnneeCourante, upDate);
            }
            //' NBA le 16/09/2013 fiche 1728
            VMAyant_droit tAyanDroi = GetAyantDroit(id);
            if (string.IsNullOrEmpty(tAyanDroi.AYAN_NUME_IDEN_TVA))
            {
                DateTime upDate = new DateTime(DateTime.Now.Year, 01, 01);
                updateDateTva_AD_Cptr(_context, tva_AD_CptAnneeCourante, upDate);
            }

        }

        private void updateDateTva_AD_Cptr(EFDbContext _context, VMTVA_AD_Compteur tva_AD_Cpt, DateTime TVAA_DATE)
        {
            string sqlUpdate = "";
            sqlUpdate = " Update TVA_AD_COMPTEUR ";
            sqlUpdate += $" set TVAA_DATE= {TVAA_DATE.ToSqlValue()} ";
            sqlUpdate += $" where TVAA_ID= {tva_AD_Cpt.TVAA_ID} ";
            int nbrupdate = _context.Database.ExecuteSqlCommand(sqlUpdate);
        }

        private VMTVA_AD_Compteur IncrementeCptTVA_AD(EFDbContext _context, List<VMTVA_AD_Compteur> lstTVA_AyanDroi, decimal? id, decimal? strTVA, int annee)
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser);
            VMTVA_AD_Compteur vmTva = lstTVA_AyanDroi.FirstOrDefault(e => e.AYAN_ID == id && e.TVAA_ANNE == annee);
            if (vmTva != null)
            {
                //decimal montSum = ((vmTva.TVAA_MONT.GetDecimalValue() + strTVA.GetDecimalValue()) < 0) ? 0 : vmTva.TVAA_MONT.GetDecimalValue() + strTVA.GetDecimalValue();
                decimal montSum = vmTva.TVAA_MONT.GetDecimalValue() + strTVA.GetDecimalValue();
                string sqlUpdate = " Update TVA_AD_COMPTEUR ";
                sqlUpdate += $" set TVAA_MONT= {montSum.ToSqlValue()} ";
                sqlUpdate += $" where TVAA_ID= {vmTva.TVAA_ID} ";
                int nbrupdate = _context.Database.ExecuteSqlCommand(sqlUpdate);

            }
            else
            {
                vmTva = AjoutTva_AD_Compteur(_context, id, annee, strTVA);
            }
            return vmTva;
        }

        private VMTVA_AD_Compteur AjoutTva_AD_Compteur(EFDbContext _context, decimal? id,
            int annee, decimal? tva)
        {
            string sqlInsert = "";
            sqlInsert = " INSERT INTO TVA_AD_COMPTEUR (AYAN_ID,SOCI_CODE,TVAA_ANNE,TVAA_MONT) ";
            sqlInsert += $" VALUES({id} , '{SocieteCode}', {annee} , {tva.ToSqlValue()})";
            int nbrInsert = _context.Database.ExecuteSqlCommand(sqlInsert);
            //MCA 08/11/2017 : order by : important => dans les cas de IncComptTVA : si la liste est vide on insert un element 
            //puis on le récupére le dérnier inséré .
            TVA_AD_Compteur tvaAD = _context.TVA_AD_Compteur.OrderByDescending(e => e.TVAA_ID).FirstOrDefault();
            VMTVA_AD_Compteur vmTva = _mappingContext.GetViewModel<TVA_AD_Compteur, VMTVA_AD_Compteur>(tvaAD);
            return vmTva;
        }
    }
}
