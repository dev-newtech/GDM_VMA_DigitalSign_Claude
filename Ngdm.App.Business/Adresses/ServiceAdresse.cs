using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Mapping.Base;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Queries;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Adresses
{
    public class ServiceAdresse : ServiceBase
    {
        MappingContext<AutoMapperTalentListConfig> _mappingContext = null;
        public ServiceAdresse(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperTalentListConfig>(SocieteCode);//mapping;
        }



        public void EnregistreAdresses(EFDbContext _context, string repCode, decimal IdTalent, VMAdresse AdresseCorr, VMAdresse AdresseFisc, List<string> MotSigniCorr, List<string> MotSigniFisc, string szSociete = null, bool bEcraseCommentaires = true)
        {
            decimal NouvId;
            bool bModiComment;

            AdresseCorr.ADRE_ADR1 = AdresseCorr.ADRE_ADR1.GetStringValue();
            AdresseCorr.ADRE_ADR2 = AdresseCorr.ADRE_ADR2.GetStringValue();
            AdresseCorr.ADRE_ADR3 = AdresseCorr.ADRE_ADR3.GetStringValue();

            AdresseCorr.ADRE_TITR = AdresseCorr.ADRE_TITR.GetStringValue();
            AdresseCorr.ADRE_VILL = AdresseCorr.ADRE_VILL.GetStringValue();
            AdresseCorr.ADRE_COMM = AdresseCorr.ADRE_COMM.GetStringValue();


            AdresseFisc.ADRE_ADR1 = AdresseFisc.ADRE_ADR1.GetStringValue();
            AdresseFisc.ADRE_ADR2 = AdresseFisc.ADRE_ADR2.GetStringValue();
            AdresseFisc.ADRE_ADR3 = AdresseFisc.ADRE_ADR3.GetStringValue();

            AdresseFisc.ADRE_TITR = AdresseFisc.ADRE_TITR.GetStringValue();
            AdresseFisc.ADRE_VILL = AdresseFisc.ADRE_VILL.GetStringValue();
            AdresseFisc.ADRE_COMM = AdresseFisc.ADRE_COMM.GetStringValue();


            if (CurrentUser.UserSocieteLoginCode == szSociete)
                bModiComment = true;
            else
                bModiComment = false;


            if (AdresseCorr.ADRE_ID == 0)
            {
                AdresseCorr.TYPE_ADRE_CODE = CST_Common.STI_ADRESSE_CORRESP;
                AdresseCorr.REPE_CODE = repCode;
                SaveAdresse(_context, AdresseCorr, MotSigniCorr, out NouvId);
            }
            else
            {
                decimal id;//MMA 14/03/2017 : n'est pas utilisé, mais la méthode est générique et retourne cet id comme out.
                SaveAdresse(_context, AdresseCorr, MotSigniCorr, out id, bEcraseCommentaires: bEcraseCommentaires, bModiComment: bModiComment, isAdd: false);
            }

            if (AdresseFisc.ADRE_ID == 0)
            {
                AdresseFisc.TYPE_ADRE_CODE = CST_Common.STI_ADRESSE_FISCAL;
                AdresseFisc.REPE_CODE = repCode;
                SaveAdresse(_context, AdresseFisc, MotSigniFisc, out NouvId);
            }
            else
            {
                decimal id;
                SaveAdresse(_context, AdresseFisc, MotSigniFisc, out id, bEcraseCommentaires: bEcraseCommentaires, bModiComment: bModiComment, isAdd: false);
            }

        }

        public VMAdresse GetAdresse<VM>(string soci_code, decimal itemId, string type = CST_Common.STI_ADRESSE_CORRESP) where VM : ViewModelBase
        {
            using (EFDbContext _context = new EFDbContext())
            {
                //MMA 16/02/2017 : Pour le moment je prends la première adresse (à voir avec NBA)
                VMAdresse adr = new VMAdresse();
                string vmType = typeof(VM).Name;
                Adresse adrModel = null;
                switch (vmType)
                {
                    case "VMTalent":
                        {
                            adrModel = _context.Adresse?.FirstOrDefault(a => a.TALE_ID == itemId && a.SOCI_CODE == soci_code && a.TYPE_ADRE_CODE == type);
                        }
                        break;

                    case "VMAyant_droit":
                        {
                            adrModel = _context.Adresse?.FirstOrDefault(a => a.AYAN_ID == itemId && a.SOCI_CODE == soci_code && a.TYPE_ADRE_CODE == type);
                        }
                        break;

                    case "VMContractant":
                        {
                            adrModel = _context.Adresse?.FirstOrDefault(a => a.CONT_ID == itemId && a.TYPE_ADRE_CODE == type);
                            //AFA 08/03/2018 
                            //pour le cas du contractant on ne fait pas le filtre par SOCI_CODE
                            //Exp: voir STIAnnuaire.UneAdresse deVB6
                            return _mappingContext.GetViewModel<Adresse, VMAdresse>(adrModel, false);
                        }
                }
                if (adrModel == null)
                    return adr;
                adr = _mappingContext.GetViewModel<Adresse, VMAdresse>(adrModel);
                return adr;
            }
        }
        // Commenté par MBA, SST et MCA le 09/05/2017 et remplacés par du Lambda Expression sur EF6
        /*
        public List<VMAdresse> RecupListeAnnuaire(EFDbContext _context, string ColonneTri = "1", string SensTri = "ASC", string RepeCode = "",
                                   bool Doublon = false, List<string> ListeID = null, string ContID = "", string TalentID = "",
                                   string DernierNomListe = "0", string PrecSuiv = "SUIV", string Recherche = "", string NomPseudo = "",
                                   string PrenomPseudo = "", string AyantDroitId = "", string szSociete = ""
                                   )
        {
            string szSqlFlitreCle = "";
            string ResultRecherche = "";
            string FiltreCle = "";
            if (string.IsNullOrEmpty(Recherche) == false)
                ResultRecherche = FiltreAdresse(Recherche, out FiltreCle);

            string szSQL = "SELECT ADRE_ID, LTRIM(Adresse.ADRE_NOM) + ' ' + ADRE_PREN AS NOM,ADRESSE.TYPE_ADRE_CODE,ADRE_TEL, ";
            szSQL += " ADRE_TEL_PORT,ADRE_COMM,ADRE_FAX,ADRESSE.REPE_CODE,ADRE_SOCI,ADRE_CP,ADRE_VILL,CONVERT(char(10),ADRE_FIN,103), ";
            szSQL += " ADRE_DIGI_CODE,ADRE_MAIL,ADRE_INTE, ";
            szSQL += " ADRE_ADR1,ADRESSE.CONT_ID,ADRE_ADR2,ADRE_ADR3,PAYS_CODE,ADRESSE.NATI_CODE, ";
            szSQL += " ADRE_TEL_POST,ADRE_TEL_PORT,ADRE_CREA,";
            szSQL += " ADRE_MODI,ADRE_OPER_CODE,ADRE_EFFE,ADRE_FIN,ADRE_CONF,REPE_LIBE,";
            szSQL += " ADRE_TITR,ADRE_CORR,TALE_ID,AYAN_ID,ADRESSE.CIVI_CODE,ADRESSE.SOCI_CODE, ADRE_NOM , ADRE_PREN, ADRESSE.SOCI_CODE, ADRE_MAIL_CONT_PCTG ";
            szSQL += " FROM ADRESSE LEFT JOIN REPERTOIRE ON ADRESSE.REPE_CODE = REPERTOIRE.REPE_CODE INNER JOIN Type_adresse ON Adresse.TYPE_ADRE_CODE = Type_adresse.TYPE_ADRE_CODE ";
            szSQL += "WHERE";
            // '            " LEFT JOIN CONTRACTANT c ON ADRESSE.CONT_ID = C.CONT_ID WHERE"

            //  'Si repertoire saisie condition sur répertoire
            if (RepeCode != "Tous" && string.IsNullOrEmpty(RepeCode) == false)
                szSQL = $"{ szSQL} ADRESSE.REPE_CODE = '{ RepeCode }'";

            //  'Si contractant saisie condition sur contractant
            if (string.IsNullOrEmpty(ContID) == false)
            {
                if (szSQL.EndsWith("WHERE") == false)//Right(szSQL, 5) != "WHERE" )
                {
                    szSQL = $"{szSQL} AND ";
                }
                szSQL = $"{szSQL} ADRESSE.CONT_ID = '{ ContID}'";
            }
            //else => 'On n'affiche plus les adresses des contractants Supprimés FC N° 1241

            // 'Si talent saisie condition sur talent
            if (string.IsNullOrEmpty(TalentID) == false)
            {
                if (szSQL.EndsWith("WHERE") == false)
                {
                    szSQL = $"{szSQL} AND ";
                }
                szSQL = $"{szSQL} TALE_ID = '{TalentID}'";

                if (string.IsNullOrEmpty(szSociete) == false)
                    szSQL = $"{szSQL} and ADRESSE.soci_code='{szSociete}'";
                else
                    szSQL = $"{szSQL} and ADRESSE.soci_code='{CurrentUser.UserSocieteLoginCode}'";
            }
            
            //    'Si ayantdroit saisi condition sur ayantdroit
            if (string.IsNullOrEmpty(AyantDroitId) == false)
            {
                if (szSQL.EndsWith("WHERE") == false)
                {
                    szSQL = $"{szSQL} AND ";
                }
                szSQL = $"{szSQL} AYAN_ID = '{AyantDroitId}' AND ADRESSE.SOCI_CODE='{CurrentUser.UserSocieteLoginCode}'";
            }
            //     'Uniquement en recherche
            if (string.IsNullOrEmpty(FiltreCle))
            {
                if (string.IsNullOrEmpty(Recherche) == false)
                {
                    if (szSQL.EndsWith("WHERE") == false)
                    {
                        szSQL = $"{szSQL} AND ";
                    }
                    szSQL = $"{szSQL}{ResultRecherche}";
                }
            }

            //   ' recherche des adresses pour un Talent
            if (string.IsNullOrEmpty(NomPseudo) == false)
            {
                if (szSQL.EndsWith("WHERE") == false)
                {
                    szSQL = $"{szSQL} AND ";
                }
                szSQL = $"{szSQL} ADRE_NOM = '{ NomPseudo }' and ADRE_PREN='{ PrenomPseudo }'";
            }
            if (string.IsNullOrEmpty(FiltreCle) == false)
            {
                szSqlFlitreCle = $"SELECT CLE_ADRE_ID FROM CLE_ADRESSE WHERE { FiltreCle}";
                List<decimal?> recFiltreCle = _context.Database.SqlQuery<decimal?>(szSqlFlitreCle)?.ToList();
                if (recFiltreCle != null && recFiltreCle.Any())
                {
                    if (szSQL.EndsWith("WHERE") == false)
                    {
                        szSQL = $"{szSQL} AND ";
                    }
                    szSQL = $"{szSQL} ADRE_ID IN ( ";
                    recFiltreCle.ForEach(cle =>
                    {
                        if (cle != null)
                            szSQL = $"{szSQL}'{cle.Value}',";
                    });

                    szSQL = szSQL.Remove(szSQL.Length - 1);//Left(szSQL, Len(szSQL) - 1)
                    szSQL = $"{szSQL} ) ";
                }
            }
            //  'Recup uniquement des doublon du tableau Liste ID
            if (Doublon)
            {
                if (szSQL.EndsWith("WHERE") == false)
                {
                    szSQL = $"{szSQL} AND ";
                }
                szSQL = $"{szSQL} (";
                ListeID.ForEach(id =>
                {
                    if (string.IsNullOrEmpty(id) == false)
                    { szSQL = $"{szSQL} ADRE_ID ='{id}' OR "; }
                });
                szSQL = szSQL.Remove(szSQL.Length - 3);
                szSQL = $"{szSQL})";
            }

            //'********************************************************
            if (szSQL.EndsWith("WHERE"))
            {
                szSQL = szSQL.Replace("WHERE", " ");
            }
            //'DEBUT REMPLACEMENT
            //'NBA fiche 1799 le 13/05/2014 modification de l'ordre
            if (ColonneTri != "1")
                szSQL = $"{szSQL} ORDER BY RTRIM(LTRIM(Adresse.ADRE_NOM + ' ' + ADRE_PREN)), ADRESSE.SOCI_CODE, ADRE_ID { SensTri }, Type_adresse.TYPE_ADRE_SYST DESC, Type_adresse.TYPE_ADRE_CODE"; //'Adresse.REPE_CODE,"
            else
                szSQL = $"{szSQL} ORDER BY RTRIM(LTRIM(Adresse.ADRE_NOM + ' ' + ADRE_PREN)), ADRESSE.SOCI_CODE {SensTri}, Type_adresse.TYPE_ADRE_SYST DESC, Type_adresse.TYPE_ADRE_CODE"; //'Adresse.REPE_CODE,
                                                                                                                                                                                          //'FIN REMPLACEMENT
            szSQL = szSQL.Replace(" ORDER BY 11 ", " ORDER BY ADRE_FIN ");

            //  List<QR_Liste_Annuaire> result = _context.Database.SqlQuery<QR_Liste_Annuaire>(szSQL).ToList();
            List<Adresse> result = _context.Adresse.SqlQuery(szSQL).ToList();
            List<VMAdresse> viewModels = _mappingContext.GetListViewModel<Adresse, VMAdresse>(result);
            return viewModels;
        }

    */

        /// <summary>
        /// Si isAdd= true => AjouteAdresse, sinon=> ModifieAdresse 
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="ajoutAdresse"></param>
        /// <param name="ListeMotSigni"></param>
        /// <param name="NouveauId"></param>
        /// <param name="bEcraseCommentaires"></param>
        /// <param name="bModiComment"></param>
        /// <param name="isAdd"></param>
        public void SaveAdresse(EFDbContext _context, VMAdresse ajoutAdresse, List<string> ListeMotSigni, out decimal NouveauId, bool bEcraseCommentaires = true, bool bModiComment = false, bool isAdd = true)
        {
            Adresse adresse = null;
            ajoutAdresse.ADRE_OPER_CODE = CurrentUser.UserLogin;
            if (isAdd)
            {
                ajoutAdresse.ADRE_CREA = DateTime.Now;

            }
            else
            {
                if (!bEcraseCommentaires && !bModiComment)
                {
                    // mette le commentaire à null pour que la méthode 'GetModelWithAppendNullProps' l'ignore => le commentaire n'est pas ecrasé
                    ajoutAdresse.ADRE_COMM = null;
                }
                ajoutAdresse.ADRE_MODI = DateTime.Now;
            }
            int val = 0;
            if (string.IsNullOrEmpty(ajoutAdresse.SOCI_CODE) || int.TryParse(ajoutAdresse.SOCI_CODE, out val) == false)
                ajoutAdresse.SOCI_CODE = CurrentUser.UserSocieteLoginCode;


            if (isAdd)
            {
                adresse = GetModelForInsert<VMAdresse, Adresse>(_context, ajoutAdresse);
                NouveauId = DernierAdresseModifie(_context, ajoutAdresse.ADRE_OPER_CODE);
            }
            else
            {
                adresse = GetModelForUpdate<VMAdresse, Adresse>(_context, ajoutAdresse, adr => adr.ADRE_ID == ajoutAdresse.ADRE_ID);
                NouveauId = ajoutAdresse.ADRE_ID;
            }
            string szNom = $"{ajoutAdresse.ADRE_NOM} {ajoutAdresse.ADRE_PREN}";
            AjoutIndex(_context, szNom, NouveauId);

            if (ListeMotSigni != null && ListeMotSigni.Any())
            {
                EnregMotSigni(_context, ListeMotSigni, NouveauId, ajoutAdresse.ADRE_TEL, ajoutAdresse.ADRE_FAX);
            }

            //   'If Not (UBound(ListeMotSigni) = 0 And LBound(ListeMotSigni) = 0 And ListeMotSigni(0) = "") Then
            EnregMotCle(_context, NouveauId, ajoutAdresse.Cle1, ajoutAdresse.Cle2, ajoutAdresse.Cle3, ajoutAdresse.Cle4);
            EnregEntreprise(_context, NouveauId, ajoutAdresse.SOCI_CODE);
            //   'End If
            // MCa : 16/07/2018
            //
            // solution temporaire pour dépaner le client : vu avec sst 
            _context.SaveChanges();
     
            //MCA : refraichir l'adress aprés le save
            // Ticket N° 147 du 22 - 01 - 2018 : Ayant droit
            _mappingContext.SetViewModel<Adresse, VMAdresse>(adresse, ajoutAdresse);

        }


        public string FiltreAdresse(string strTexte, out string FiltreCle)
        {
            //' prend une chaine au format "critere=texte;critere=texte ..." et la transforme en requete SQL
            FiltreCle = "";
            string strFind = "";
            Dictionary<string, string> criteres = new Dictionary<string, string>();
            string[] tabRecherche = null;
            string[] tabTemp2 = null;

            tabRecherche = strTexte?.Trim().Split(';');//Split(Trim(strTexte), ";")

            if (tabRecherche.Length > 0)
            {
                foreach (string elm in tabRecherche)
                {
                    string[] dicVals = elm?.Split('=');
                    criteres.Add(dicVals?[0], dicVals?[1]);
                }

                foreach (KeyValuePair<string, string> dic in criteres)
                {
                    tabTemp2 = dic.Value?.Split('&');
                    #region switch bloc
                    switch (dic.Key.ToLower())
                    {
                        case "nom":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_NOM like '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "pren":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_PREN like '{ elm.Trim() }' ) AND ";
                            }
                            break;

                        case "societe":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_SOCI like '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "Tel":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_TEL like '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "portable":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_TEL_PORT like '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "fax":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_FAX like '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "adre":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} (( ADRE_ADR1 like '{ elm.Trim() }' ) OR ";
                                strFind = $"{strFind} ( ADRE_ADR2 like '{ elm.Trim() }' ) OR ";
                                strFind = $"{strFind} ( ADRE_ADR3 like '{ elm.Trim() }' )) AND ";
                            }
                            break;
                        case "cp":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_CP like '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "ville":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_VILL like '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "pays":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( PAYS_CODE like '{ elm.Trim() }' ) AND ";
                            }
                            break;

                        case "motcle1":
                        case "motcle2":
                        case "motcle3":
                        case "motcle4":
                            foreach (string elm in tabTemp2)
                            {
                                FiltreCle = $"{FiltreCle} ( CLE_ADRE_MOT like '{ elm.Trim() }' ) OR ";
                            }
                            break;
                        case "datealertdeb":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_NOTE_DATE >= '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "datealertfin":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_NOTE_DATE <= '{ elm.Trim() }' ) AND ";
                            }
                            break;
                        case "datemodifdeb":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_MODI >= '{ elm.Trim() }' ) AND";
                            }
                            break;

                        case "datemodiffin":
                            foreach (string elm in tabTemp2)
                            {
                                strFind = $"{strFind} ( ADRE_MODI <= '{ elm.Trim() }' ) AND";
                            }
                            break;
                    }
                    #endregion
                }

            }
            if (FiltreCle.Length >= 4)
                FiltreCle = FiltreCle.Remove(FiltreCle.Length - 4); //Left(FiltreCle, Len(FiltreCle) - 4)
            if (strFind.Length >= 4)
                strFind = strFind.Remove(strFind.Length - 4);

            if (string.IsNullOrEmpty(strFind) == false)
            {
                strFind = strFind.Replace("*", "%");
                strFind = strFind.Replace("?", "_");
                return strFind;
            }

            FiltreCle = FiltreCle.Replace("*", "%");
            FiltreCle = FiltreCle.Replace("?", "_");
            return FiltreCle;

        }


        public decimal DernierAdresseModifie(EFDbContext _context, string Operateur)
        {
            string szSQL = $"SELECT ADRE_ID FROM ADRESSE WHERE ADRE_TS=(SELECT MAX(ADRE_TS) FROM ADRESSE WHERE ADRE_OPER_CODE='{Operateur}')";
            decimal? id = _context.Database.SqlQuery<decimal>(szSQL)?.ToList()?.FirstOrDefault();

            if (id == null)
                return 0;

            return id.Value;
        }


        public void AjoutIndex(EFDbContext _context, string strNom = "", decimal idAnnuaire = 0)
        {
            List<string> tabIndex = new List<string>();

            string strSQL = $"DELETE FROM Idx_Annuaire WHERE IDX_ANNU_ID={idAnnuaire}";
            // 'suppression des anciens index
            _context.Database.ExecuteSqlCommand(strSQL);

            tabIndex = RecupMotSigni(_context, strNom, "ANNU");
            if (tabIndex == null || tabIndex.Any() == false)
                return;
            //' ajout des nouveaux index
            foreach (string idx in tabIndex)
            {
                _context.Database.ExecuteSqlCommand($"INSERT INTO Idx_Annuaire (IDX_ANNU_NOM,IDX_ANNU_ID) VALUES('{idx}',{idAnnuaire})");
            }
        }


        public void EnregMotSigni(EFDbContext _context, List<string> ListeMot, decimal IdAdresse, string Tel, string Fax)
        {
            //'Recupère les 10 dernier chiffre du téléphone
            Tel = Tel.GetPhoneNumberString();
            //'Recupère les 10 dernier chiffre du fax
            Fax = Fax.GetPhoneNumberString();

            string szSQL = $"DELETE FROM IDX_ADRESSE WHERE IDX_ADRE_ID = {IdAdresse}";
            _context.Database.ExecuteSqlCommand(szSQL);
            szSQL = "";
            if (ListeMot != null && ListeMot.Any())
            {
                ListeMot.ForEach(mot => szSQL = $"{szSQL} INSERT INTO IDX_ADRESSE (IDX_ADRE_MOT,IDX_ADRE_ID,IDX_ADRE_CODE) VALUES ('{ mot}',{IdAdresse },'A') ;");
            }

            if (string.IsNullOrEmpty(Tel) == false)
            {
                szSQL = $"{szSQL} INSERT INTO IDX_ADRESSE (IDX_ADRE_MOT,IDX_ADRE_ID,IDX_ADRE_CODE) VALUES ('{ Tel}',{IdAdresse },'T') ;";
            }
            if (string.IsNullOrEmpty(Fax) == false)
            {
                szSQL = $"{szSQL} INSERT INTO IDX_ADRESSE (IDX_ADRE_MOT,IDX_ADRE_ID,IDX_ADRE_CODE) VALUES ('{ Fax}',{IdAdresse },'F') ;";
            }
            _context.Database.ExecuteSqlCommand(szSQL);
        }

        public void EnregMotCle(EFDbContext _context, decimal IdAdresse, string Cle1, string Cle2, string Cle3, string Cle4)
        {
            string szSQL = $"DELETE FROM CLE_ADRESSE WHERE CLE_ADRE_ID = {IdAdresse}";
            _context.Database.ExecuteSqlCommand(szSQL);
            szSQL = "";
            Cle1 = Cle1?.Trim();
            Cle2 = Cle2?.Trim();
            Cle3 = Cle3?.Trim();
            Cle4 = Cle4?.Trim();
            if (string.IsNullOrEmpty(Cle1) == false)
                szSQL = $"INSERT INTO CLE_ADRESSE (CLE_ADRE_MOT,CLE_ADRE_ID) VALUES ('{ Cle1.FormatSql().Trim() }',{ IdAdresse }) ;";
            if (string.IsNullOrEmpty(Cle2) == false)
                szSQL = $"{szSQL} INSERT INTO CLE_ADRESSE (CLE_ADRE_MOT,CLE_ADRE_ID) VALUES ('{ Cle2.FormatSql().Trim() }',{ IdAdresse }) ;";
            if (string.IsNullOrEmpty(Cle3) == false)
                szSQL = $"{szSQL} INSERT INTO CLE_ADRESSE (CLE_ADRE_MOT,CLE_ADRE_ID) VALUES ('{ Cle3.FormatSql().Trim() }',{ IdAdresse }) ;";
            if (string.IsNullOrEmpty(Cle4) == false)
                szSQL = $"{szSQL} INSERT INTO CLE_ADRESSE (CLE_ADRE_MOT,CLE_ADRE_ID) VALUES ('{ Cle4.FormatSql().Trim() }',{ IdAdresse }) ;";
            if (string.IsNullOrEmpty(szSQL))
                return;
            _context.Database.ExecuteSqlCommand(szSQL);
        }
        public void EnregEntreprise(EFDbContext _context, decimal IdAdresse, string entreprise)
        {
            string szSQL = $"DELETE FROM ENTREPRISE WHERE ENTR_ADRE_ID = {IdAdresse}";
            _context.Database.ExecuteSqlCommand(szSQL);
            entreprise = entreprise?.Trim();
            szSQL = "";
            if (string.IsNullOrEmpty(entreprise) == false)
            {
                szSQL = $"INSERT INTO ENTREPRISE (ENTR_ADRE_MOT,ENTR_ADRE_ID) VALUES ('{entreprise}',{IdAdresse})";
                _context.Database.ExecuteSqlCommand(szSQL);
            }
        }

        public static List<string> RecupListeEntreprise(string SensTri = CST_Common.STI_ASC)
        {
            string szSQL = $"SELECT DISTINCT ENTR_ADRE_MOT FROM ENTREPRISE ORDER BY ENTR_ADRE_MOT { SensTri}";
            using (EFDbContext _context = new EFDbContext())
            {
                List<string> entreprises = _context.Database.SqlQuery<string>(szSQL).ToList();
                return entreprises;
            }
        }

        public static List<string> RecupListeCle(string SensTri = CST_Common.STI_ASC)
        {

            string szSQL = $"SELECT DISTINCT CLE_ADRE_MOT FROM CLE_ADRESSE ORDER BY CLE_ADRE_MOT { SensTri}";
            using (EFDbContext _context = new EFDbContext())
            {
                List<string> motsCles = _context.Database.SqlQuery<string>(szSQL).ToList();
                return motsCles;
            }
        }

        public List<decimal?> TestCreeMotSigniAdre(EFDbContext _context, VMAdresse tAdresse, out List<string> motsSigni, string TypeComparaison = "")
        {

            //'recupère les mot significatifs
            motsSigni = RecupMotSigni(_context, $"{tAdresse.ADRE_ADR1} { tAdresse.ADRE_ADR2 } { tAdresse.ADRE_ADR3}", "ADRES");
            List<QR_Idx_Adresse> indexesAdre = new List<QR_Idx_Adresse>();
            List<QR_Idx_Adresse> indexesTelFax = new List<QR_Idx_Adresse>();
            List<decimal?> ListeID = new List<decimal?>();
            //' 'Test de dedoublonnage sur adresse**********************************************
            if (motsSigni != null && motsSigni.Any())
            {
                var szSQL = "SELECT IDX_ADRE_ID,CONT_ID,TYPE_ADRE_CODE,TALE_ID,ADRE_CP,ADRE_VILL FROM IDX_ADRESSE ";
                szSQL = szSQL + " LEFT JOIN ADRESSE ON IDX_ADRE_ID = ADRE_ID ";
                szSQL = szSQL + " WHERE ";
                if (TypeComparaison.ToUpper() == "CONTRACTANT")
                {
                    szSQL = $"{szSQL} (CONT_ID IS NULL  OR CONT_ID <> {(tAdresse.CONT_ID == null ? 0 : tAdresse.CONT_ID.Value)}) AND";
                }
                if (TypeComparaison.ToUpper() == "ADRESSE")
                {
                    szSQL = $"{szSQL} ADRE_ID <> {tAdresse.ADRE_ID} AND";
                }
                szSQL = $"{szSQL} IDX_ADRE_MOT IN (";
                motsSigni.ForEach(mot =>
                {
                    szSQL = $"{szSQL}'{mot}',";
                });

                szSQL = szSQL.Remove(szSQL.Length - 1);//Left(szSQL, Len(szSQL) - 1)
                szSQL = $"{szSQL}) AND IDX_ADRE_CODE = 'A' ";
                if (string.IsNullOrEmpty(tAdresse.REPE_CODE) == false)
                {
                    string repLib = _context.Repertoire.Where(r => r.REPE_CODE == tAdresse.REPE_CODE)?.ToList()?.FirstOrDefault()?.REPE_LIBE;
                    if (repLib != "Tous")
                        szSQL = $"{szSQL} and REPE_CODE ='{tAdresse.REPE_CODE}'";
                }

                szSQL = $"{szSQL} GROUP BY IDX_ADRE_ID,CONT_ID,TYPE_ADRE_CODE,TALE_ID,ADRE_CP,ADRE_VILL";
                szSQL = $"{szSQL} HAVING COUNT(IDX_ADRE_ID) > 1";

                //  indexesAdre = _context.Idx_Adresse.SqlQuery(szSQL).ToList();
                indexesAdre = _context.Database.SqlQuery<QR_Idx_Adresse>(szSQL).ToList();
            }
            // 'Recupère les 10 dernier chiffre du téléphone
            string Tel = RecupTel(tAdresse.ADRE_TEL);
            string Fax = RecupTel(tAdresse.ADRE_FAX);
            //' 'Test de dedoublonnage sur tel et fax**********************************************
            if (!string.IsNullOrEmpty(Fax) || !string.IsNullOrEmpty(Tel))
            {
                var szSQL = "SELECT IDX_ADRE_ID,CONT_ID,TYPE_ADRE_CODE,TALE_ID,ADRE_CP,ADRE_VILL FROM IDX_ADRESSE ";
                szSQL = $"{szSQL} LEFT JOIN ADRESSE ON IDX_ADRE_ID = ADRE_ID ";
                szSQL = $"{szSQL} WHERE ";
                if (TypeComparaison.ToUpper() == "CONTRACTANT")
                {   //'szsql = szsql & " NOT CONT_ID IS NULL AND CONT_ID <> '" & tAdresse.CodeContractant & "' AND"
                    szSQL = $"{szSQL} (CONT_ID IS NULL  OR CONT_ID <> {(tAdresse.CONT_ID == null ? 0 : tAdresse.CONT_ID.Value)}) AND";
                }
                if (TypeComparaison.ToUpper() == "ADRESSE")
                {
                    szSQL = $"{szSQL} ADRE_ID <> {tAdresse.ADRE_ID } AND";
                }
                szSQL = $"{szSQL} IDX_ADRE_MOT IN (";
                if (string.IsNullOrEmpty(Tel) == false)//Tel != "")
                {
                    szSQL = $"{szSQL}'{Tel}'";
                    if (string.IsNullOrEmpty(Fax) == false)//Fax != "")
                        szSQL = $"{szSQL},'{Fax}')";
                    else
                        szSQL = $"{szSQL})";
                }
                else
                {
                    szSQL = szSQL + Fax + "')";
                }
                szSQL = szSQL.Remove(szSQL.Length - 1);//Left(szSQL, Len(szSQL) - 1)
                szSQL = $"{szSQL}) AND (IDX_ADRE_CODE = 'F' OR  IDX_ADRE_CODE = 'T')";
                if (string.IsNullOrEmpty(tAdresse.REPE_CODE) == false)
                {
                    string repLib = _context.Repertoire.Where(r => r.REPE_CODE == tAdresse.REPE_CODE)?.ToList()?.FirstOrDefault()?.REPE_LIBE;
                    if (repLib != "Tous")
                        szSQL = $"{szSQL} and REPE_CODE ='{tAdresse.REPE_CODE}'";
                }
                szSQL = $"{szSQL} GROUP BY IDX_ADRE_ID,CONT_ID,TYPE_ADRE_CODE,TALE_ID,ADRE_CP,ADRE_VILL";
                indexesTelFax = _context.Database.SqlQuery<QR_Idx_Adresse>(szSQL).ToList();
            }
            switch (TypeComparaison.ToUpper())
            {
                case "ADRESSE":
                    if (indexesAdre != null && indexesAdre.Any())
                    {
                        if (indexesTelFax != null && indexesTelFax.Any())
                        {
                            // MMA : Car on recp les adress id de deux listes à la fois.
                            indexesAdre.AddRange(indexesTelFax);
                        }
                        foreach (var iAdr in indexesAdre)
                        {
                            if (iAdr.ADRE_CP?.ToUpper() == tAdresse.ADRE_CP || iAdr.ADRE_VILL?.ToUpper() == tAdresse.ADRE_VILL)
                            {
                                ListeID.Add(iAdr.IDX_ADRE_ID);
                            }
                        }
                    }
                    break;
                case "CONTRACTANT":
                    if (indexesAdre != null && indexesAdre.Any())
                    {
                        if (indexesTelFax != null && indexesTelFax.Any())
                        {
                            // MMA : Car on recp les adress id de deux listes à la fois.
                            indexesAdre.AddRange(indexesTelFax);
                        }
                        foreach (var iAdr in indexesAdre)
                        {
                            if ((iAdr.ADRE_CP?.ToUpper() == tAdresse.ADRE_CP || iAdr.ADRE_VILL?.ToUpper() == tAdresse.ADRE_VILL) && iAdr.CONT_ID != null)
                            {
                                ListeID.Add(iAdr.IDX_ADRE_ID);
                                //MMA : Normalement => ListeID.Add(iAdr.CONT_ID);
                            }
                        }
                    }
                    break;
                case "TALENT":
                    if (indexesAdre != null && indexesAdre.Any())
                    {
                        if (indexesTelFax != null && indexesTelFax.Any())
                        {
                            // MMA : Car on recp les adress id de deux listes à la fois.
                            indexesAdre.AddRange(indexesTelFax);
                        }
                        foreach (var iAdr in indexesAdre)
                        {
                            if ((iAdr.ADRE_CP?.ToUpper() == tAdresse.ADRE_CP || iAdr.ADRE_VILL?.ToUpper() == tAdresse.ADRE_VILL) && iAdr.TALE_ID != null)
                            {
                                ListeID.Add(iAdr.IDX_ADRE_ID);
                                //MMA : Normalement => ListeID.Add(iAdr.TALE_ID);
                            }
                        }
                    }
                    break;
                    //     Case Else

            }
            return ListeID;
        }

        private string RecupTel(string szChaineComp)
        {
            if (string.IsNullOrEmpty(szChaineComp))
                return "";

            szChaineComp = szChaineComp.TesteChaineAlphaNum();
            szChaineComp = szChaineComp.Substring(szChaineComp.Length - 10);
            return szChaineComp;
        }

            // ------------------------------------------------------------------------------------------
        // E-mail saisi ou modifié dans la fenêtre « Nouvelle demande de signature »
        // ------------------------------------------------------------------------------------------

        /// <summary>Taille de ADRE_MAIL dans la table Adresse.</summary>
        public const int ADRE_MAIL_MAX = 50;

        /// <summary>
        /// Enregistre dans la GDM l'e-mail saisi ou modifié pour un signataire.
        /// Talent, contractant, ayant droit : dans l'adresse de correspondance (COR) ; si plusieurs
        /// adresses COR ont un e-mail, toutes sont mises à jour (DigitalSign lit l'une d'elles) ;
        /// sans e-mail, la première adresse COR est complétée, ou créée si elle n'existe pas.
        /// Agent : dans AGEN_MAIL, seulement si la colonne existe.
        /// </summary>
        /// <returns>null si l'e-mail est enregistré, sinon la raison pour laquelle il ne l'est pas.</returns>
        public string EnregistrerMailSignataire(string type, decimal id, string email, string societe)
        {
            email = (email ?? "").Trim();
            if (email.Length == 0)
                return null;

            using (EFDbContext context = new EFDbContext())
            {
                if (type == "agent")
                    return AjouterMailAgent(context, id, email);

                string colonne, table, colId, nom, prenom, repe;
                bool filtreSociete;
                switch (type)
                {
                    case "talent":
                        colonne = "TALE_ID"; table = "Talent"; colId = "TALE_ID";
                        nom = "TALE_PSEU_NOM"; prenom = "TALE_PSEU_PREN";
                        repe = "(SELECT SOCI_REPE_TALE FROM Societe WHERE SOCI_CODE = @soci)";
                        filtreSociete = true;
                        break;
                    case "contractant":
                        // Comme GetAdresse : pas de filtre par société pour le contractant
                        colonne = "CONT_ID"; table = "Contractant"; colId = "CONT_ID";
                        nom = "CONT_NOM"; prenom = "CONT_PREN";
                        repe = "'" + CST_Common.STI_REPERT_CONTRACTANT + "'";
                        filtreSociete = false;
                        break;
                    case "ayant-droit":
                        // DigitalSign lit l'e-mail de l'ayant droit dans le répertoire AYA
                        colonne = "AYAN_ID"; table = "Ayant_droit"; colId = "AYAN_ID";
                        nom = "AYAN_NOM"; prenom = "AYAN_PREN";
                        repe = "'AYA'";
                        filtreSociete = true;
                        break;
                    default:
                        return "type de signataire inconnu";
                }
                if (email.Length > ADRE_MAIL_MAX)
                    return $"l'e-mail dépasse {ADRE_MAIL_MAX} caractères";

                string filtreAdresse = $" {colonne} = @id AND TYPE_ADRE_CODE = '{CST_Common.STI_ADRESSE_CORRESP}'"
                    + (filtreSociete ? " AND SOCI_CODE = @soci" : "")
                    + (type == "ayant-droit" ? " AND REPE_CODE = 'AYA'" : "");

                using (var transaction = context.Database.BeginTransaction())
                {
                    // Adresses COR qui ont déjà un e-mail (celles que lit DigitalSign) : on le remplace
                    int remplaces = context.Database.ExecuteSqlCommand(
                        "UPDATE Adresse SET ADRE_MAIL = @mail, ADRE_MODI = GETDATE(), ADRE_OPER_CODE = @oper"
                        + $" WHERE {colonne} = @id AND TYPE_ADRE_CODE = '{CST_Common.STI_ADRESSE_CORRESP}'"
                        + (type == "ayant-droit" ? " AND REPE_CODE = 'AYA'" : "")
                        + " AND NULLIF(LTRIM(RTRIM(ADRE_MAIL)), '') IS NOT NULL",
                        new SqlParameter("@mail", email), new SqlParameter("@oper", (object)CurrentUser?.UserLogin ?? DBNull.Value),
                        new SqlParameter("@id", id));
                    if (remplaces > 0)
                    {
                        transaction.Commit();
                        return null;
                    }

                    decimal? adreId = context.Database.SqlQuery<decimal?>(
                        $"SELECT TOP 1 ADRE_ID FROM Adresse WHERE {filtreAdresse} ORDER BY ADRE_ID",
                        new SqlParameter("@id", id), new SqlParameter("@soci", societe ?? "")).FirstOrDefault();

                    if (adreId != null)
                    {
                        context.Database.ExecuteSqlCommand(
                            "UPDATE Adresse SET ADRE_MAIL = @mail, ADRE_MODI = GETDATE(), ADRE_OPER_CODE = @oper"
                            + " WHERE ADRE_ID = @adre",
                            new SqlParameter("@mail", email), new SqlParameter("@oper", (object)CurrentUser?.UserLogin ?? DBNull.Value),
                            new SqlParameter("@adre", adreId.Value));
                    }
                    else
                    {
                        // Pas d'adresse de correspondance : on la crée avec le nom de la personne et l'e-mail
                        // INSERT puis SCOPE_IDENTITY (OUTPUT est refusé si la table a des déclencheurs)
                        decimal? nouvelId = context.Database.SqlQuery<decimal?>(
                            "INSERT INTO Adresse (SOCI_CODE, TYPE_ADRE_CODE, " + colonne + ", REPE_CODE, ADRE_NOM, ADRE_PREN, ADRE_MAIL, ADRE_CREA, ADRE_MODI, ADRE_OPER_CODE)"
                            + $" SELECT @soci, '{CST_Common.STI_ADRESSE_CORRESP}', T.{colId}, {repe}, LEFT(T.{nom}, 50), LEFT(T.{prenom}, 30), @mail, GETDATE(), GETDATE(), @oper"
                            + $" FROM {table} T WHERE T.{colId} = @id" + (filtreSociete ? " AND T.SOCI_CODE = @soci" : "") + ";"
                            + " SELECT CAST(SCOPE_IDENTITY() AS decimal(18, 0));",
                            new SqlParameter("@id", id), new SqlParameter("@soci", societe ?? ""), new SqlParameter("@mail", email),
                            new SqlParameter("@oper", (object)CurrentUser?.UserLogin ?? DBNull.Value)).FirstOrDefault();
                        if (nouvelId == null)
                        {
                            transaction.Rollback();
                            return "personne introuvable dans la GDM";
                        }
                        AdresseCreee cree = context.Database.SqlQuery<AdresseCreee>(
                            "SELECT ADRE_ID AS Id, ADRE_NOM AS Nom, ADRE_PREN AS Prenom FROM Adresse WHERE ADRE_ID = @adre",
                            new SqlParameter("@adre", nouvelId.Value)).First();
                        // Index de l'annuaire, comme pour une adresse saisie dans la fiche
                        AjoutIndex(context, $"{cree.Nom} {cree.Prenom}".Trim(), cree.Id);
                        EnregEntreprise(context, cree.Id, societe);
                    }
                    transaction.Commit();
                }
                return null;
            }
        }

        public class AdresseCreee
        {
            public decimal Id { get; set; }
            public string Nom { get; set; }
            public string Prenom { get; set; }
        }

        private string AjouterMailAgent(EFDbContext context, decimal id, string email)
        {
            // La colonne AGEN_MAIL n'existe pas dans toutes les bases GDM
            int? taille = context.Database.SqlQuery<int?>("SELECT CAST(COL_LENGTH('Agent', 'AGEN_MAIL') AS int)").FirstOrDefault();
            if (taille == null)
                return "la GDM n'a pas de champ e-mail pour les agents";
            if (taille > 0 && email.Length > taille)
                return $"l'e-mail dépasse {taille} caractères";
            context.Database.ExecuteSqlCommand(
                "UPDATE Agent SET AGEN_MAIL = @mail, AGEN_DATE_MODI = GETDATE(), AGEN_OPER_CODE = @oper"
                + " WHERE AGEN_ID = @id",
                new SqlParameter("@mail", email), new SqlParameter("@oper", (object)CurrentUser?.UserLogin ?? DBNull.Value),
                new SqlParameter("@id", id));
            return null;
        }
    }
}
