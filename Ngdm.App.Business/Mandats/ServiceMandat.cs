using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Business.Base;
using DataSourceRequest = Kendo.Mvc.UI.DataSourceRequest;
using DataSourceResult = Kendo.Mvc.UI.DataSourceResult;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Queries;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.Enums.Core;
using Ngdm.App.Business.Talents;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.Contrats;
using Ngdm.App.ViewModels.Fusion;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Adresses;
using System.IO;
using System.Web;
using Ngdm.App.OpenXmlTools;

namespace Ngdm.App.Business.Mandats
{
    public class ServiceMandat : ServiceContratBase
    {
        MappingContext<AutoMapperMandatConfig> _mappingContext = null;
        MappingContext<AutoMapperMandatListConfig> _mappingContextList = null;
        MappingContext<AutoMapperContratConfig> _mappingContextContrat = null;

        public ServiceMandat(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperMandatConfig>(SocieteCode);
            _mappingContextList = new MappingContext<AutoMapperMandatListConfig>(SocieteCode);
            _mappingContextContrat = new MappingContext<AutoMapperContratConfig>(SocieteCode);

        }

        public List<VMMandat> Liste(ISearchCritere critere)
        {
            return (List<VMMandat>)ListeGrille(critere, null).Data;
        }

        // Colonnes du SELECT de ListeGrille utilisables pour le tri et les filtres de la grille faits par SQL Server
        private static readonly HashSet<string> ColonnesGrille = new HashSet<string>(StringComparer.Ordinal)
        {
            "TALE_ID", "TALE_PSEU_NOM", "TALE_PSEU_PREN", "Agent", "METI_CODE", "TYMA_CODE", "TALE_REPR", "MAND_DATE_DEBU",
            "MAND_DURE_INIT", "MAND_SOCI_ORIG", "MAND_RELA_SIGN", "MAND_TACI_RECO", "MAND_DURE_TACI", "MAND_PREA_1",
            "MAND_NOM_FICH", "MAND_DATE_RESI", "MAND_DATE_FIN", "MAND_PREA_2", "ACTI_CODE", "MAND_COMP_SOCI", "MAND_ID",
            "MAND_COMM", "MAND_DATE_DOCU", "TALE_DATE_CREA", "MAND_DATE_CREA", "MAND_DATE_MODI", "MAND_OPER_CODE",
            "SOCI_CODE", "MAND_DATE_SCAN", "MAND_ARCH", "MOCO_NOM"
        };

        /// <summary>
        /// Liste des mandats pour la grille : seule la page affichée est lue (tri, filtres de colonne et pagination
        /// faits par SQL Server). Si la grille demande un tri ou un filtre non traduisible en SQL, ou si dsRequest est null :
        /// liste complète, triée/filtrée en mémoire par Kendo (ancien fonctionnement).
        /// </summary>
        public DataSourceResult ListeGrille(ISearchCritere critere, DataSourceRequest dsRequest)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMMandat> listViewModel = new List<VMMandat>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLOrderBy = new StringBuilder();

                strSQLSelect.AppendLine("SELECT Talent.TALE_ID,Talent.TALE_PSEU_NOM, Talent.TALE_PSEU_PREN, ");
                strSQLSelect.AppendLine(" (Talent.AGEN_CODE + ' ' + CASE WHEN TALE_AGEN_AUT1 IS NULL THEN '' ELSE TALE_AGEN_AUT1 END +");
                strSQLSelect.AppendLine(" ' ' + CASE WHEN TALE_AGEN_AUT2 IS NULL THEN '' ELSE TALE_AGEN_AUT2 END) as Agent, Mandat.METI_CODE,Mandat.TYMA_CODE,Talent.TALE_REPR,");
                strSQLSelect.AppendLine("Mandat.MAND_DATE_DEBU, Mandat.MAND_DURE_INIT,Mandat.MAND_SOCI_ORIG,Mandat.MAND_RELA_SIGN, ");
                strSQLSelect.AppendLine(" Mandat.MAND_TACI_RECO,Mandat.MAND_DURE_TACI, Mandat.MAND_PREA_1,Mandat.MAND_NOM_FICH, ");
                strSQLSelect.AppendLine("Mandat.MAND_DATE_RESI,Mandat.MAND_DATE_FIN,Mandat.MAND_PREA_2,Mandat.ACTI_CODE,");
                strSQLSelect.AppendLine(" Mandat.MAND_COMP_SOCI, Mandat.MAND_ID,Mandat.MAND_COMM,MAND_DATE_DOCU,");
                strSQLSelect.AppendLine(" Talent.TALE_DATE_CREA,");
                strSQLSelect.AppendLine(" Mandat.MAND_DATE_CREA,Mandat.MAND_DATE_MODI, Mandat.MAND_OPER_CODE,Mandat.SOCI_CODE,MAND_DATE_SCAN,MAND_ARCH, ");
                strSQLSelect.AppendLine("Modele_Contrat.MOCO_NOM ");


                strSQLFrom.AppendLine(" FROM Talent INNER JOIN Mandat ON Talent.TALE_ID = Mandat.TALE_ID AND Talent.SOCI_CODE = Mandat.SOCI_CODE ");

                strSQLWhere.AppendLine($" AND Talent.SOCI_CODE='{SocieteCode}' ");
                strSQLFrom.AppendLine(" LEFT JOIN Modele_Contrat ON Mandat.MOCO_ID = Modele_Contrat.MOCO_ID ");

                strSQLOrderBy.AppendLine(" ORDER BY  TALE_PSEU_NOM,TALE_PSEU_PREN,Mandat.METI_CODE,Mandat.MAND_ID DESC");


                string sqlListe = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                DataSourceResult page = RequeteGrilleSql.LirePage<VMMandat>(_context.Database, sqlListe, dsRequest, ColonnesGrille,
                    "Q.[TALE_PSEU_NOM] ASC, Q.[TALE_PSEU_PREN] ASC, Q.[METI_CODE] ASC", "MAND_ID", "DESC");
                if (page != null)
                    return page;

                string sqlDb = $"{sqlListe}  {strSQLOrderBy.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMMandat>(sqlDb).ToList();

                return RequeteGrilleSql.ResultatComplet(listViewModel, dsRequest);
            }
        }

        ///valeurs retournees par MandatValide
        ///0 : mandat valide
        ///1 : pas de mandat trouve
        ///2 : mandat trouve, mais non valide (date de fin depassee)
        ///

        ///  Farouk TO do avec aide Sofiane  / Noureddine : 
        ///  Voir le code source Vb6 dans D:\PFE\NGDM\Ngdm.App\Ngdm.App.VB6\STIGDM\cls\STIMandats.cls
        ///  Ligne #637
        public int MandatValide(string talent, string metier, DateTime dateValidite, ref DateTime dtButoir)
        {

            return 1;
        }

        public List<VMMandat> RecupListMandatATranferer(EFDbContext _context, decimal idTalent, DateTime dateValidite, string steTransf, ref DateTime? dtButoir)
        {
            int nbreRecupListMandatATranferer = -1;
            List<VMMandat> lstVMMandat = new List<VMMandat>();
            List<Mandat> lstMandat = _context.Mandat.Where(m => m.TALE_ID == idTalent && m.SOCI_CODE == CurrentUser.UserSocieteLoginCode
            && (m.MAND_DATE_FIN == null || m.MAND_DATE_FIN >= dateValidite) && m.TYMA_CODE == CST_Mandats.STI_MANDAT_NORMAL)?.ToList();
            //     szSQL = " SELECT TYMA_CODE,TALE_ID, METI_CODE, MAND_DATE_DEBU, MAND_DATE_FIN, MAND_ID FROM MANDAT WHERE TALE_ID=" & Talent & " and soci_code='" & gCodeSociete & "' " & _
            //   "AND (MAND_DATE_FIN IS NULL OR MAND_DATE_FIN >= '" & DateValidite & "')"
            DateTime? dtb = dtButoir;
            if (lstMandat != null && lstMandat.Any())
            {
                lstVMMandat = _mappingContextList.GetListViewModel<Mandat, VMMandat>(lstMandat);
                //calcul de la date butoir la +proche

                lstVMMandat.ForEach(m =>
                {
                    DateTime? PFP = null;
                    DateTime? Butoir = null;
                    CalculFinMandat(m, out PFP, out Butoir);
                    if ((dtb == null || DateTime.Compare(dtb.Value, Butoir.Value) > 0) && Butoir.Value > dateValidite)
                        dtb = Butoir;
                    //If PFP >= Date Then RecupListMandatATranferer = 0
                    // vérification que la date de début soit bien inférieure à la date de validité
                    if (m.METI_CODE != "SCD")
                    {
                        if (m.MAND_DATE_DEBU <= dateValidite)
                        {
                            m.TYMA_CODE = CST_Mandats.STI_MANDAT_ATTENTE_AVENANT;
                            m.MAND_DATE_TRAN = DateTime.Now;
                            m.MAND_SOCI_ORIG = m.SOCI_CODE;
                            m.SOCI_CODE = steTransf;
                            m.TALE_ID = null;
                            nbreRecupListMandatATranferer = nbreRecupListMandatATranferer + 1;
                            //ReDim Preserve listMandat(nbreRecupListMandatATranferer)
                            //listMandat(nbreRecupListMandatATranferer) = tMandat
                        }
                    }
                });
            }
            dtButoir = dtb;
            return lstVMMandat;
        }

        public void UpdateMandatStatutArchivage(decimal? idMandat, string statut)
        {
            //szSQL = "UPDATE MANDAT SET MAND_ARCH='" & Statut & "' WHERE MAND_ID = " & IdMandat
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "UPDATE MANDAT  ";
                ChaineSQL += $" SET MAND_ARCH='{statut}'  WHERE MAND_ID   = '{idMandat}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
        }
        public void AnnuleDateScanMandat(decimal? idMandat)
        {
            //szSQL = "UPDATE MANDAT SET MAND_ARCH='" & Statut & "' WHERE MAND_ID = " & IdMandat
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "UPDATE MANDAT  ";
                ChaineSQL += $" SET MAND_DATE_SCAN= NULL  WHERE MAND_ID   = '{idMandat}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
        }
        public bool isMandatCreatInGDA(decimal? idMandat)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Mandat model = _context.Mandat.FirstOrDefault(t => t.MAND_ID == idMandat && t.MAND_CREA_IN_GDA == CST_Common.STI_OUI && t.SOCI_CODE == SocieteCode);
                return (model != null) ? true : false;
            }
        }
        public void SupprimerMandatCreaInGDA(decimal? idMandat)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "DELETE FROM Mandat  ";
                ChaineSQL += $" WHERE MAND_ID   = '{idMandat}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
        }
        public void UpdateMandatDateScannage(decimal? idMandat)
        {
            //Call cCindoc.MiseContratGdm(frmListeDocuments.cboRef.BoundText, frmDossier.txtAffaId, Date)
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "";
                ChaineSQL = " UPDATE MANDAT  ";
                ChaineSQL += $" SET MAND_DATE_SCAN ='{DateTime.Today.ToSqlDate()}'";
                ChaineSQL += $" WHERE MAND_ID = {idMandat}";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
        }
        public void CalculFinMandat(VMMandat tMandat, out DateTime? dtPFP, out DateTime? dtButoir)
        {

            var dtDebut = tMandat.MAND_DATE_DEBU == null ? DateTime.Now : tMandat.MAND_DATE_DEBU;//TesterNull(tMandat.dateDebut, Date)
            var blRecond = (tMandat.MAND_TACI_RECO == CST_Common.STI_OUI);
            var lInit = tMandat.MAND_DURE_INIT == null ? 0 : tMandat.MAND_DURE_INIT;//TesterNull(tMandat.DureeInitiale, 0)
            var lPreavis1 = tMandat.MAND_PREA_1 == null ? 0 : tMandat.MAND_PREA_1; //TesterNull(tMandat.DureePreavis1, 0);
            var lRecond = tMandat.MAND_DURE_TACI == null ? 0 : tMandat.MAND_DURE_TACI;// TesterNull(tMandat.DureeReconduction, 0);
            var lPreavis2 = tMandat.MAND_PREA_2 == null ? 0 : tMandat.MAND_PREA_2;// TesterNull(tMandat.DureePreavis2, 0);
            var dtJour = DateTime.Now;// Date;
            // teste existence d'une date de fin
            if (tMandat.MAND_DATE_FIN != null || blRecond == false || lRecond <= 0)
            {
                // si date de fin alors dtPFP et dtButoir = tMandat.DateFin
                // on conserve le TesterNull par sécurité
                dtPFP = tMandat.MAND_DATE_FIN == null ? null : tMandat.MAND_DATE_FIN;
                dtButoir = dtPFP;
                return;
            }
            // calcul du nb de reconduction ayant déjà eu lieu
            var d = dtDebut.Value.AddMonths((int)lInit);
            //var lNbRecond = (dtJour.Month - d.Month) / lRecond;
            // SST  : 12/04/2018
            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/343
            var lNbRecond =  (dtJour.Subtract(d).Days / (lRecond * 30)).GetAmount(0); // 30 jours  / mois
            // var lNbRecond = CLng(STIDateDiff("m", DateAdd("m", lInit, dtDebut), dtJour) / lRecond)
            if (lNbRecond == 0)
            {
                if (dtJour < dtDebut.Value.AddMonths((int)(lInit - lPreavis1)))//DateAdd("m", lInit - lPreavis1, dtDebut) Then
                {
                    // 1er préavis non atteint, cas simple
                    dtPFP = dtDebut.Value.AddMonths((int)lInit);//DateAdd("m", lInit, dtDebut)
                    dtButoir = dtPFP.Value.AddMonths((int)(-lPreavis1));//DateAdd("m", -lPreavis1, dtPFP)
                }
                else
                {
                    //1er préavis atteint, fin possible après la 1ère reconduction
                    dtPFP = dtDebut.Value.AddMonths((int)(lInit + lRecond));//DateAdd("m", lInit, dtDebut)
                    dtButoir = dtPFP.Value.AddMonths((int)(-lPreavis2));//DateAdd("m", -lPreavis1, dtPFP)
                }
            }
            else
            {
                var date = dtDebut.Value.AddMonths((int)(lInit + (lNbRecond * lRecond)));
                var diff = (dtJour.Subtract(date).Days / (lRecond * 30)).GetAmount(0);
                if (diff >= lPreavis2)
                {
                    // n reconduction, préavis non atteint
                    dtPFP = dtDebut.Value.AddMonths((int)(lInit + ((lNbRecond + 0) * lRecond)));//DateAdd("m", lInit + ((lNbRecond + 0) * lRecond), dtDebut)
                    dtButoir = dtPFP.Value.AddMonths((int)-lPreavis2);//DateAdd("m", -lPreavis2, dtPFP)
                }
                else
                { // n reconduction, préavis atteint
                    dtPFP = dtDebut.Value.AddMonths((int)(lInit + ((lNbRecond + 1) * lRecond)));//DateAdd("m", lInit + ((lNbRecond + 1) * lRecond), dtDebut)
                    dtButoir = dtPFP.Value.AddMonths((int)-lPreavis2);//DateAdd("m", -lPreavis2, dtPFP)
                }
            }
        }

        public void BlockMandatSocieteOrigine(EFDbContext _context, string codeSociOrig, decimal IdTalent)
        {
            string ChaineSQL = $"UPDATE dbo.Mandat SET mand_date_tran='{DateTime.Now.ToSQLFormat()}', mand_date_fin='{DateTime.Now.ToSQLFormat()}', MAND_TACI_RECO='N'";
            ChaineSQL += $"WHERE soci_code='{codeSociOrig}' and tyma_code='NOR' and tale_id={ IdTalent } and MAND_DATE_FIN IS NULL ";
            _context.Database.ExecuteSqlCommand(ChaineSQL);
        }
        public long MandatValide2(decimal? idTalent, string Metier, DateTime? DateValidite, DateTime? dtButoir = null)
        {   //        'valeurs retournees par MandatValide
            //'0 : mandat valide
            //'1 : pas de mandat trouve
            //'2 : mandat trouve, mais non valide (date de fin depassee)
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder();
                List<VMMandat> listViewModel = new List<VMMandat>();
                List<VMMandat> listeMandatsPourUnTalent = new List<VMMandat>();
                long returnMandatValide = 1;// ' par défaut : pas de mandat
                VMMandat tMandat = new VMMandat();

                strSQLSelect.AppendLine("SELECT TYMA_CODE,TALE_ID, METI_CODE, MAND_DATE_DEBU, MAND_DATE_FIN, MAND_ID ");
                strSQLFrom.AppendLine(" FROM MANDAT ");
                strSQLWhere.AppendLine($" WHERE TALE_ID = {idTalent}  and SOCI_CODE = {SocieteCode}");
                strSQLWhere.AppendLine($"AND METI_CODE ='{Metier}'");
                strSQLWhere.AppendLine($"AND   (   ");
                strSQLWhere.AppendLine($"MAND_DATE_FIN IS NULL OR MAND_DATE_FIN >='{DateValidite}'");
                strSQLWhere.AppendLine($"   )   ");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMMandat>(sqlDb).ToList();


                if (listViewModel.Count == 0)
                {

                    //'pas de mandat trouve
                    returnMandatValide = 1;

                }
                else
                {
                    // listeMandatsPourUnTalent = ListeMandatsPourUnTalent(idTalent);//???

                    int i = 0;
                    while ((!(listViewModel.Count == i)) && (returnMandatValide == 1))
                    {
                        switch (listViewModel[i].TYMA_CODE)
                        {
                            case CST_Mandats.STI_MANDAT_NORMAL:
                            case CST_Mandats.STI_MANDAT_SUCCESSORAL_NORMAL:
                            case CST_Mandats.STI_MANDAT_SOCIETE:
                                tMandat = UnMandat(listViewModel[i].MAND_ID);
                                DateTime? PFP = null;
                                DateTime? Butoir = null;
                                CalculFinMandat(tMandat, out PFP, out Butoir);
                                if (((dtButoir > Butoir) || dtButoir == null) && Butoir > DateValidite)
                                { dtButoir = Convert.ToDateTime(Butoir); }
                                if (PFP >= DateTime.Now)
                                {
                                    returnMandatValide = 0;
                                }
                                //  ' vérification que la date de début soit bien inférieure à la date de validité
                                if ((listViewModel[i].TYMA_CODE == CST_Mandats.STI_MANDAT_NORMAL))
                                {
                                    if (tMandat.MAND_DATE_DEBU > DateValidite)
                                    {
                                        returnMandatValide = 1;
                                    }
                                    else
                                    {
                                        returnMandatValide = 0;
                                    }
                                }
                                break;
                            case CST_Mandats.STI_MANDAT_IMPLICITE:
                            case CST_Mandats.STI_MANDAT_SUCCESSORAL_IMPLICITE:
                                if (listViewModel[i].MAND_DATE_DEBU <= DateValidite)
                                {
                                    if (!(listViewModel[i].MAND_DATE_FIN == null))
                                    {
                                        if (listViewModel[i].MAND_DATE_FIN > DateValidite)
                                        {
                                            returnMandatValide = 0;
                                        }

                                    }
                                    else
                                    {
                                        returnMandatValide = 0;
                                    }
                                }
                                break;
                            case CST_Mandats.STI_MANDAT_OCCASIONNEL:
                            case CST_Mandats.STI_MANDAT_ESSAI:
                                if (listViewModel[i].MAND_DATE_DEBU <= DateValidite)
                                {
                                    if (!(listViewModel[i].MAND_DATE_FIN == null))
                                    {
                                        if (listViewModel[i].MAND_DATE_FIN > DateValidite)
                                        {
                                            returnMandatValide = 0;
                                        }

                                    }
                                    else
                                    {
                                        returnMandatValide = 0;
                                    }
                                }
                                break;
                        }
                        i++;
                    }


                }

                return returnMandatValide;
            }
        }

        internal decimal? MiseMandatGdmClassement(EFDbContext _context, VMDocument_Archive_Mandat item, decimal idTalentGdm)
        {

            DateTime? dateDedut = item.DOAA_DATE_DOCU;
            DateTime? dateResil = item.DOAA_DATE_DEBU_MAND_RESI;
            Mandat mandatInitial = null;

            if (dateDedut == null) { return null; }

            Mandat mandat = _context.Mandat.FirstOrDefault(m => m.TYMA_CODE == item.TYDM_CODE && m.TALE_ID == idTalentGdm
               && m.METI_CODE == item.METI_CODE && m.SOCI_CODE == SocieteCode
              && m.MAND_DATE_DEBU != null
              && m.MAND_DATE_DEBU.Value.Year == dateDedut.Value.Year
              && m.MAND_DATE_DEBU.Value.Month == dateDedut.Value.Month
              && m.MAND_DATE_DEBU.Value.Day == dateDedut.Value.Day);

            if (dateResil != null)
            {
                mandatInitial = _context.Mandat.FirstOrDefault(m => m.TYMA_CODE == "NOR" && m.TALE_ID == idTalentGdm
                && m.METI_CODE == item.METI_CODE && m.SOCI_CODE == SocieteCode
                 && m.MAND_DATE_DEBU != null
                 && m.MAND_DATE_DEBU.Value.Year == dateResil.Value.Year
                  && m.MAND_DATE_DEBU.Value.Month == dateResil.Value.Month
                  && m.MAND_DATE_DEBU.Value.Day == dateResil.Value.Day);
            }

            if (mandat != null)
            {
                // Si une occurrence existe en Gdm
                // Si la date de retour signé est absente dans le contrat Gdm on la renseigne avec la date de classement du document Gda
                mandat.MAND_DATE_MODI = DateTime.Now;
                mandat.MAND_DATE_DOCU = dateDedut;
                mandat.MAND_ARCH = "O";
                mandat = GetModelForUpdate<Mandat>(_context, mandat);
            }

            else
            {
                // Si aucune occurrence n'a été mise à jour on doit créer l'occurrence en Gdm
                mandat = GetModelForInsert<Mandat>(_context);
                mandat.METI_CODE = item.METI_CODE;
                mandat.TALE_ID = idTalentGdm;
                mandat.SOCI_CODE = SocieteCode;
                mandat.TYMA_CODE = item.TYDM_CODE;
                mandat.MAND_DATE_DEBU = dateDedut;
                mandat.MAND_DATE_CREA = DateTime.Now;
                mandat.MAND_DATE_MODI = DateTime.Now;
                mandat.MAND_COMM = item.DOAA_COMM;
                mandat.MAND_OPER_CODE = CurrentUser.UserLogin;
                mandat.MAND_ARCH = "O";
                mandat.MAND_DATE_DOCU = dateDedut;
                mandat.MAND_CREA_IN_GDA = "O";
                mandat.MAND_DATE_SCAN = item.DOAA_DATE_NUME;

                // Mise a jour de Tacite reconduction si le type document est Avenant
                if (item.TYDM_CODE == "AVT" && dateResil != null)
                {
                    if (mandatInitial != null && string.IsNullOrEmpty(mandat.MAND_TACI_RECO) == false)
                    {
                        mandat.MAND_DURE_INIT = mandatInitial.MAND_DURE_INIT;
                        mandat.MAND_PREA_1 = mandatInitial.MAND_PREA_1;
                        mandat.MAND_PREA_2 = mandatInitial.MAND_PREA_2;
                        mandat.MAND_TACI_RECO = mandatInitial.MAND_TACI_RECO;
                        mandat.MAND_SOCI_ORIG = mandatInitial.MAND_SOCI_ORIG;
                    }
                }

            }
            // Enregistrer dans la base de données 
            _context.SaveChanges();

            // Mise a jour du mandat initial  :  date résiliation si c'est une lettre de résiliation
            if (mandatInitial != null && item.TYDM_CODE == "LR1" && item.DOAA_DATE_RESI != null && dateResil != null)
            {
                mandatInitial.MAND_DATE_RESI = dateResil;
                mandatInitial.MAND_DATE_FIN = item.DOAA_DATE_RESI;
                mandatInitial = GetModelForUpdate<Mandat>(_context, mandatInitial);
                _context.SaveChanges();
            }

            decimal idMandat = mandat.MAND_ID;
            return idMandat;
        }

        //Public Function ListeMandatsPourUnTalent(ByVal TalentConcerne As String, _
        //                                Optional ColonneTri As String = "MAND_ID", _
        //                                Optional SensTri As String = "ASC", _
        //                                Optional strCritere As String = "") As ADODB.Recordset
        //public List<VMMandat> ListeMandatsPourUnTalent(decimal? idTalentConcerne, string ColonneTri = "MAND_ID", string SensTri = "ASC", string strCritere = "")
        //{
        public List<VMMandat> ListeMandatsPourUnTalent(ISearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder();


                List<VMMandat> listViewModel = new List<VMMandat>();

                //ColonneTri = ColonneTri.Replace(" 4 ", " MAND_DATE_DEBU ");
                //ColonneTri = ColonneTri.Replace(" 5 ", " MAND_DATE_FIN ");
                //ColonneTri = ColonneTri.Replace(" 10 ", " MAND_DATE_RESI ");
                //ColonneTri = ColonneTri.Replace(" 12 ", " MAND_DATE_MODI ");

                strSQLSelect.AppendLine("SELECT  MAND_ID ,");
                strSQLSelect.AppendLine("CASE WHEN MAND_SOCI_ORIG IS NULL THEN MANDAT.SOCI_CODE ELSE MAND_SOCI_ORIG END AS SOCIETE_CODE,");
                strSQLSelect.AppendLine("CASE WHEN TYMA_CODE='ATT' THEN 'MANDAT' WHEN TYMA_CODE='NOR' THEN 'MANDAT' WHEN TYMA_CODE='IMP' THEN 'MANDAT' ");
                strSQLSelect.AppendLine(" WHEN TYMA_CODE='OCC' THEN 'MANDAT' WHEN TYMA_CODE='SOC' THEN 'MANDAT' WHEN TYMA_CODE='SCN' THEN 'MANDAT' WHEN TYMA_CODE='SCI' THEN 'MANDAT' WHEN TYMA_CODE='ESS' THEN 'MANDAT' ");
                strSQLSelect.AppendLine(" WHEN TYMA_CODE='AVT' THEN 'AVENANT' WHEN TYMA_CODE='ATS' THEN 'AVENANT' WHEN TYMA_CODE='SIG' THEN 'AVENANT' WHEN TYMA_CODE='AAV' THEN 'MANDAT' WHEN TYMA_CODE='AUT' THEN 'AUTRE' ");
                strSQLSelect.AppendLine(" WHEN TYMA_CODE='LET' THEN 'LETTRE'");
                strSQLSelect.AppendLine(" WHEN TYMA_CODE='LR1' THEN 'LETTRE Résil' END as STATUT, ");

                strSQLSelect.AppendLine("Mandat.METI_CODE, ACTI_CODE , TYMA_CODE ,MAND_DATE_DEBU,MAND_DATE_FIN,MAND_DATE_TRAN, MAND_DURE_INIT , MAND_PREA_1 , ");
                strSQLSelect.AppendLine("MAND_TACI_RECO, MAND_DURE_TACI,MAND_DATE_RESI, MAND_COMP_SOCI ,");
                strSQLSelect.AppendLine("MAND_DATE_MODI, MAND_OPER_CODE,");
                strSQLSelect.AppendLine("Mandat.TALE_ID, MAND_RELA_SIGN, MAND_DATE_CREA, MAND_DATE_MODI, MAND_DATE_DEBU, MAND_DATE_FIN, ");
                strSQLSelect.AppendLine("MAND_DATE_SIGN, MAND_DATE_RESI, MAND_COMM,Mandat.SOCI_CODE, MAND_PREA_2,Mandat.MOCO_ID, MAND_NOM_FICH, MAND_ARCH, ");
                strSQLSelect.AppendLine("MAND_DATE_SCAN, MAND_SOCI_ORIG, MAND_DATE_DOCU, ");
                strSQLSelect.AppendLine("Talent.TALE_DCD, talent.TALE_DATE_DECE,TALE_PSEU_NOM,TALE_PSEU_PREN, ");
                strSQLSelect.AppendLine("Modele_Contrat.MOCO_NOM ");

                //strSQLFrom.AppendLine(" FROM MANDAT ");

                strSQLFrom.AppendLine(" FROM Mandat INNER JOIN Talent ON Talent.TALE_ID = Mandat.TALE_ID AND Talent.SOCI_CODE = Mandat.SOCI_CODE ");
                strSQLFrom.AppendLine($" AND Talent.SOCI_CODE='{SocieteCode}' ");
                strSQLFrom.AppendLine(" LEFT JOIN Modele_Contrat ON Mandat.MOCO_ID = Modele_Contrat.MOCO_ID ");


                strSQLWhere.AppendLine($" WHERE Mandat.TALE_ID = {critere.CritereItemId}  and Mandat.SOCI_CODE = {SocieteCode}");
                if (critere.ListMode == EnumListMode.ListMandatsPourUnTalent)
                {
                    strSQLWhere.AppendLine($"AND tyma_code in ('ATT', 'AAV', 'ESS', 'IMP', 'NOR', 'OCC', 'SOC', 'SCI', 'SCN', 'SAN', 'ATS', 'SIG') ");
                }
                if (!string.IsNullOrEmpty(critere.CritereFiltre))
                {
                    strSQLWhere.AppendLine($"AND {critere.CritereFiltre} ");
                }
                strSQLWhere.AppendLine($"ORDER BY MAND_ID  ASC");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMMandat>(sqlDb).ToList();
                return listViewModel;



            }
        }
        public VMMandat UnMandat(decimal Id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                VMMandat viewModel = new VMMandat();

                string strSql = $"SELECT * FROM Mandat WHERE MAND_ID={Id}";
                viewModel = _context.Database.SqlQuery<VMMandat>(strSql).FirstOrDefault();
                return viewModel;

            }
        }

        public VMMandat SaveMandat(VMMandat viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
                        viewModel.MAND_TACI_RECO = viewModel.MAND_TACI_RECO_BOOL.ToStrBool();
                        //If.SocieteOrigine <> "" Then
                        //    cboSocieteOrigine.Text = .SocieteOrigine
                        //Else
                        //    cboSocieteOrigine.Text = tSociete.Code
                        //End If
                        if (viewModel.MAND_SOCI_ORIG != null)
                        {
                            viewModel.MAND_SOCI_ORIG = viewModel.SOCIETE_CODE;
                        }

                        viewModel.SOCI_CODE = viewModel.SOCIETE_CODE;

                        Mandat model = null;
                        if (viewModel.MAND_ID == 0)
                        {
                            model = GetModelForInsert<VMMandat, Mandat>(_context, viewModel);
                            if (viewModel.MOCO_NOM != null)
                            {
                                GenererContrat(viewModel);
                            }

                        }
                        else
                        {
                            model = GetModelForUpdate<VMMandat, Mandat>(_context, viewModel, m => m.MAND_ID == viewModel.MAND_ID);
                            model.MAND_DATE_MODI = DateTime.Now;
                        }
                        _context.SaveChanges();

                        ServiceIncident _serviceIncident = new ServiceIncident(CurrentUser);
                        if (viewModel.TYMA_CODE == CST_Mandats.STI_MANDAT_OCCASIONNEL)
                        {
                            string incident = "";
                            //'ajouter au fichier log la creation d'un mandat exception
                            if (viewModel.MAND_ID == 0)
                                incident = $"Ajout d'un mandat de type occasionnel : {model.MAND_ID} (Talent: {model.TALE_ID})";
                            else
                                incident = $"Modification d'un mandat de type occasionnel : {model.MAND_ID} (Talent: {model.TALE_ID})";
                            _serviceIncident.AddIncident(_context, CurrentUser.UserLogin, incident);
                        }
                        if (viewModel.TYMA_CODE == CST_Mandats.STI_MANDAT_ESSAI)
                        {
                            string incident = "";
                            //'ajouter au fichier log la creation d'un mandat exception
                            if (viewModel.MAND_ID == 0)
                                incident = $"Ajout d'un mandat de type essai : {model.MAND_ID} (Talent: {model.TALE_ID}";
                            else
                                incident = $"dification d'un mandat de type essai : {model.MAND_ID} (Talent: {model.TALE_ID}";
                            _serviceIncident.AddIncident(_context, CurrentUser.UserLogin, incident);
                        }
                        if (viewModel.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_SIGNE)
                        {
                            MAJStatusMandatdeAvenantConcerne(_context, viewModel.TALE_ID.GetDecimalValue(), viewModel.METI_CODE, CST_Mandats.STI_MANDAT_ATTENTE_AVENANT, CST_Mandats.STI_MANDAT_NORMAL);
                        }
                        if (viewModel.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_ATTENTE)
                        {
                            MAJStatusMandatdeAvenantConcerne(_context, viewModel.TALE_ID.GetDecimalValue(), viewModel.METI_CODE, CST_Mandats.STI_MANDAT_NORMAL, CST_Mandats.STI_MANDAT_ATTENTE_AVENANT);
                        }
                        // Aprés le save, récupérer le viewModel final
                        _mappingContext.SetViewModel<Mandat, VMMandat>(model, viewModel);

                        //Commit de la transaction
                        dbContextTransaction.Commit();

                        return viewModel;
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

        public void MAJStatusMandatdeAvenantConcerne(EFDbContext _context, decimal talentId, string codeMetier, string oldTypeMandat, string newTypeMandat)
        {
            string ChaineSQL = $"UPDATE MANDAT SET TYMA_CODE='{newTypeMandat}'";
            ChaineSQL += $"WHERE TALE_ID={talentId.ToSqlValue()} and meti_code='{codeMetier}' and TYMA_CODE='{oldTypeMandat}'";
            _context.Database.ExecuteSqlCommand(ChaineSQL);
        }


        public VMModelStateError ControleSaisieMandat(VMMandat item)
        {
            bool blDoublon = false;
            VMModelStateError modelStateError = new VMModelStateError();
            // recherche si mandat deja existant sauf si le mandat créé ou modifié est en attente (car n'existe pas officiellement)
            if (item.TYMA_CODE == CST_Comptes.STI_ATT)
            {
                //blDoublon = ControleRecouvrementPeriodeMandatEnAttente(item.TALE_ID.GetDecimalValue(), item.METI_CODE, item.MAND_DATE_DEBU.GetDateValueNotNullable(), item.MAND_DATE_FIN,item.MAND_ID);
                blDoublon = ControleRecouvrementPeriodeMandatEnAttente(item);
                if (blDoublon == false)
                {
                    modelStateError.FieldName = "Mandat:";
                    modelStateError.FieldError = "Il existe déjà un mandat en attente pour ce métier. ";
                    return modelStateError;
                }
            }
            else
            {
                //'On ne fait pas le test pour les mandats de Type SACD FC N° 1240
                //'On ne fait pas le test pour les mandats de Type Avenant
                if (item.METI_CODE != "SCD" && item.TYMA_CODE != CST_Mandats.STI_MANDAT_AVENANT
                    && item.TYMA_CODE != CST_Mandats.STI_MANDAT_AVENANT_ATTENTE && item.TYMA_CODE != CST_Mandats.STI_MANDAT_AVENANT_SIGNE)
                {
                    blDoublon = ControleRecouvrementPeriode(item);
                    if (blDoublon == false)
                    {
                        modelStateError.FieldName = "Mandat:";
                        modelStateError.FieldError = "Il existe déjà un mandat avec ces périodes de validité. Modifiez votre saisie. ";
                        return modelStateError;
                    }
                }
            }

            return modelStateError;
        }

        public bool ControleRecouvrementPeriodeMandatEnAttente(VMMandat item)
        {
            bool ControleRecouvrementPeriodeMandatEnAttente = true;

            #region VB6
            /*
             * Public Function ControleRecouvrementPeriodeMandatEnAttente(ByVal Talent As String, _
                                            ByVal Metier As String, _
                                            ByVal dateDebut As Variant, _
                                            ByVal DateFin As String, _
                                            Optional ByVal IdMandat = "0") As Boolean
                        'renvoi True si pas de recouvrement
                        'renvoi false si recouvrement : creation interdite
                        'Le controle est effectué sur le metier, le talent, les dates debut et fin passés en paramètre en
                        'comparaison des mandats déjà saisis
                        Dim strSQL As String
                        Dim recMandat As ADODB.Recordset

                            On Error GoTo ControleRecouvrementPeriodeMandatEnAttente_Err

                            ControleRecouvrementPeriodeMandatEnAttente = True

                            ' on cherche tous les mandats en attente pour le  métier
                            strSQL = " SELECT MAND_ID FROM MANDAT WHERE TALE_ID=" & Talent & " and soci_code='" & gCodeSociete & _
                                        "'" & " AND METI_CODE='" & Metier & "' AND MAND_ID<> " & IdMandat & " AND TYMA_CODE = '" & STI_ATT & "'"


                            Set recMandat = New ADODB.Recordset
                            recMandat.Open strSQL, cn, adOpenStatic, adLockReadOnly, adCmdText

                            ' si on a trouvé au moins un mandat, on renvoie faux
                            If recMandat.RecordCount > 0 Then ControleRecouvrementPeriodeMandatEnAttente = False

                            recMandat.Close
             * */
            #endregion

            //'renvoi True si pas de recouvrement
            //'renvoi false si recouvrement : creation interdite
            //'Le controle est effectué sur le metier, le talent, les dates debut et fin passés en paramètre en
            //'comparaison des mandats déjà saisis
            //' on cherche tous les mandats en attente pour le  métier
            using (EFDbContext _context = new EFDbContext())
            {
                string strSql = "SELECT MAND_ID FROM MANDAT ";
                strSql += $"WHERE TALE_ID={item.TALE_ID.ToSqlValue()} and soci_code='{SocieteCode}' ";
                strSql += $"AND METI_CODE='{item.METI_CODE}' AND MAND_ID <> {item.MAND_ID.ToSqlValue()} AND TYMA_CODE = '{item.TYMA_CODE}'";
                //' si on a trouvé au moins un mandat, on renvoie faux
                List<VMMandat> lst = _context.Database.SqlQuery<VMMandat>(strSql).ToList();
                if (lst.Count() > 0)
                    ControleRecouvrementPeriodeMandatEnAttente = false;
            }

            return ControleRecouvrementPeriodeMandatEnAttente;
        }


        public bool ControleRecouvrementPeriode(VMMandat item)
        {

            #region vb6
            /*
              *  ControleRecouvrementPeriode = True

                 ' si on n'a pas de date de fin, on cherche tous les mandats quelque soit la date de fin recouvrant la période
                 If DateFin = "00:00:00" Then
                     ' ... mandats avec une date de fin
                     strSQL = " SELECT MAND_ID FROM MANDAT WHERE TALE_ID=" & Talent & " and soci_code='" & gCodeSociete & _
                                 "'" & " AND METI_CODE='" & Metier & "' AND MAND_ID<> " & IdMandat & " AND MAND_DATE_FIN IS NOT NULL AND " & _
                                 "('" & dateDebut & "'<MAND_DATE_FIN AND '" & dateDebut & "'>=MAND_DATE_DEBU ) AND " & _
                                 " TYMA_CODE NOT IN ('" & STI_MANDAT_ATTENTE & "','" & STI_MANDAT_AVENANT & "','" & STI_MANDAT_AVENANT_ATTENTE & "','" & STI_MANDAT_AVENANT_SIGNE & "', '" & STI_MANDAT_ATTENTE_AVENANT & "')"
                     ' ... mandats sans date de fin
                     strSQL = strSQL & " UNION SELECT MAND_ID FROM MANDAT WHERE TALE_ID=" & Talent & " and soci_code='" & gCodeSociete & _
                                 "'" & " AND METI_CODE='" & Metier & "' AND MAND_ID<> " & IdMandat & "  AND MAND_DATE_FIN IS NULL AND " & _
                                 " TYMA_CODE NOT IN ('" & STI_MANDAT_ATTENTE & "','" & STI_MANDAT_AVENANT & "','" & STI_MANDAT_AVENANT_ATTENTE & "','" & STI_MANDAT_AVENANT_SIGNE & "', '" & STI_MANDAT_ATTENTE_AVENANT & "') AND MAND_CREA_IN_GDA <> 'O'"
                 ' si on a une date de fin, on cherche les mandats recouvrant la période...
                 Else
                     ' ... mandats avec une date de fin
                     strSQL = " SELECT MAND_ID FROM MANDAT WHERE TALE_ID=" & Talent & " and soci_code='" & gCodeSociete & "'" & " AND METI_CODE='" & _
                                 Metier & "' AND MAND_DATE_FIN IS NOT NULL AND MAND_ID<> " & IdMandat & " AND ( " & _
                                 "('" & dateDebut & "'< MAND_DATE_FIN AND '" & dateDebut & "'>= MAND_DATE_DEBU ) OR " & _
                                 "('" & DateFin & "'< MAND_DATE_FIN AND '" & DateFin & "'> MAND_DATE_DEBU ) OR " & _
                                 "('" & dateDebut & "'<= MAND_DATE_DEBU AND '" & DateFin & "'>= MAND_DATE_FIN" & ") ) AND " & _
                                 " TYMA_CODE NOT IN ('" & STI_MANDAT_ATTENTE & "','" & STI_MANDAT_AVENANT & "','" & STI_MANDAT_AVENANT_ATTENTE & "','" & STI_MANDAT_AVENANT_SIGNE & "', '" & STI_MANDAT_ATTENTE_AVENANT & "')"
                     ' ... mandats sans date de fin
                     strSQL = strSQL & " UNION SELECT MAND_ID FROM MANDAT WHERE TALE_ID=" & Talent & " and soci_code='" & gCodeSociete & "'" & " AND METI_CODE='" & _
                                 Metier & "' AND MAND_DATE_FIN IS NULL AND MAND_ID<> " & IdMandat & " AND  '" & DateFin & "'> MAND_DATE_DEBU AND " & _
                                 " TYMA_CODE NOT IN ('" & STI_MANDAT_ATTENTE & "','" & STI_MANDAT_AVENANT & "','" & STI_MANDAT_AVENANT_ATTENTE & "','" & STI_MANDAT_AVENANT_SIGNE & "', '" & STI_MANDAT_ATTENTE_AVENANT & "') AND MAND_CREA_IN_GDA <> 'O'"
                 End If

                 Set recMandat = New ADODB.Recordset
                 recMandat.Open strSQL, cn, adOpenStatic, adLockReadOnly, adCmdText

                 ' si on a trouvé au moins un mandat, on renvoie faux
                 If recMandat.RecordCount > 0 Then ControleRecouvrementPeriode = False
             * */
            #endregion
            /*
             * 'renvoi True si pas de recouvrement
            'renvoi false si recouvrement : creation interdite
            'Le controle est effectué sur le metier, le talent, les dates debut et fin passés en paramètre en
            'comparaison des mandats déjà saisis
             * */
            bool ControleRecouvrementPeriode = true;
            string strSql = "";
            using (EFDbContext _context = new EFDbContext())
            {
                //' si on n'a pas de date de fin, on cherche tous les mandats quelque soit la date de fin recouvrant la période
                if (item.MAND_DATE_FIN == null)
                {
                    //mandats avec une date de fin

                    strSql = "SELECT MAND_ID FROM MANDAT";
                    strSql += $" WHERE TALE_ID={item.TALE_ID.ToSqlValue()} and soci_code='{SocieteCode}'";
                    strSql += $" AND METI_CODE='{item.METI_CODE}' AND MAND_ID <> {item.MAND_ID.ToSqlValue()} AND TYMA_CODE = '{item.TYMA_CODE}'";
                    strSql += $" AND MAND_DATE_FIN IS NOT NULL";
                    strSql += $" AND (CONVERT(DATE, '{item.MAND_DATE_DEBU.ToSqlDate()}', 103) < CONVERT(DATE, MAND_DATE_FIN, 103)";
                    strSql += $" AND CONVERT(DATE, '{item.MAND_DATE_DEBU.ToSqlDate()}', 103) <= CONVERT(DATE, MAND_DATE_DEBU, 103))";
                    strSql += $" AND TYMA_CODE NOT IN ('{CST_Mandats.STI_MANDAT_ATTENTE}','{CST_Mandats.STI_MANDAT_AVENANT}',";
                    strSql += $" '{CST_Mandats.STI_MANDAT_AVENANT_ATTENTE}','{CST_Mandats.STI_MANDAT_AVENANT_SIGNE}','{CST_Mandats.STI_MANDAT_ATTENTE_AVENANT}')";
                    //' ... mandats sans date de fin
                    strSql += $"  UNION SELECT MAND_ID FROM MANDAT";
                    strSql += $" WHERE TALE_ID={item.TALE_ID.ToSqlValue()} and soci_code='{SocieteCode}'";
                    strSql += $" AND METI_CODE='{item.METI_CODE}' AND MAND_ID <> {item.MAND_ID.ToSqlValue()}";
                    strSql += $" AND MAND_DATE_FIN IS NULL";
                    strSql += $" AND TYMA_CODE NOT IN ('{CST_Mandats.STI_MANDAT_ATTENTE}','{CST_Mandats.STI_MANDAT_AVENANT}',";
                    strSql += $" '{CST_Mandats.STI_MANDAT_AVENANT_ATTENTE}','{CST_Mandats.STI_MANDAT_AVENANT_SIGNE}','{CST_Mandats.STI_MANDAT_ATTENTE_AVENANT}')";
                    strSql += " AND MAND_CREA_IN_GDA <> 'O'";

                }
                //' si on a une date de fin, on cherche les mandats recouvrant la période...
                else
                {
                    //' ... mandats avec une date de fin
                    strSql = "SELECT MAND_ID FROM MANDAT ";
                    strSql += $" WHERE TALE_ID={item.TALE_ID.ToSqlValue()} and soci_code='{SocieteCode}'";
                    strSql += $" AND METI_CODE='{item.METI_CODE}' AND MAND_ID <> {item.MAND_ID.ToSqlValue()} AND TYMA_CODE = '{item.TYMA_CODE}' ";
                    strSql += $" AND MAND_DATE_FIN IS NOT NULL ";
                    strSql += $" AND (";
                    strSql += $" (CONVERT(DATE, '{item.MAND_DATE_DEBU.ToSqlDate()}', 103) < CONVERT(DATE, MAND_DATE_FIN, 103)";
                    strSql += $" AND CONVERT(DATE, '{item.MAND_DATE_DEBU.ToSqlDate()}', 103) >= CONVERT(DATE, MAND_DATE_DEBU, 103))";

                    strSql += $" OR (CONVERT(DATE, '{item.MAND_DATE_FIN.ToSqlDate()}', 103) < CONVERT(DATE, MAND_DATE_FIN, 103)";
                    strSql += $" AND CONVERT(DATE, '{item.MAND_DATE_FIN.ToSqlDate()}', 103) > CONVERT(DATE, MAND_DATE_DEBU, 103))";

                    strSql += $" OR (CONVERT(DATE, '{item.MAND_DATE_DEBU.ToSqlDate()}', 103) <= CONVERT(DATE, MAND_DATE_DEBU, 103)";
                    strSql += $" AND CONVERT(DATE, '{item.MAND_DATE_FIN.ToSqlDate()}', 103) >= CONVERT(DATE, MAND_DATE_FIN, 103)))";
                    strSql += $" AND TYMA_CODE NOT IN ('{CST_Mandats.STI_MANDAT_ATTENTE}','{CST_Mandats.STI_MANDAT_AVENANT}',";
                    strSql += $" '{CST_Mandats.STI_MANDAT_AVENANT_ATTENTE}','{CST_Mandats.STI_MANDAT_AVENANT_SIGNE}','{CST_Mandats.STI_MANDAT_ATTENTE_AVENANT}')";

                    //' ... mandats sans date de fin
                    strSql += $" UNION SELECT MAND_ID FROM MANDAT ";
                    strSql += $"WHERE TALE_ID={item.TALE_ID.ToSqlValue()} and soci_code='{SocieteCode}'";
                    strSql += $" AND METI_CODE='{item.METI_CODE}' AND MAND_ID <> {item.MAND_ID.ToSqlValue()}";
                    strSql += $" AND MAND_DATE_FIN IS NULL";

                    strSql += $" AND CONVERT(DATE, '{item.MAND_DATE_FIN.ToSqlDate()}', 103) > CONVERT(DATE, MAND_DATE_DEBU, 103)";

                    strSql += $" AND TYMA_CODE NOT IN ('{CST_Mandats.STI_MANDAT_ATTENTE}','{CST_Mandats.STI_MANDAT_AVENANT}',";
                    strSql += $"'{CST_Mandats.STI_MANDAT_AVENANT_ATTENTE}','{CST_Mandats.STI_MANDAT_AVENANT_SIGNE}','{CST_Mandats.STI_MANDAT_ATTENTE_AVENANT}')";
                    strSql += " AND MAND_CREA_IN_GDA <> 'O'";
                }
                List<VMMandat> lst = _context.Database.SqlQuery<VMMandat>(strSql).ToList();
                // ' si on a trouvé au moins un mandat, on renvoie faux
                if (lst.Count() > 0)
                    ControleRecouvrementPeriode = false;
            }
            return ControleRecouvrementPeriode;
        }


        public string GetCodeClient(decimal idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Talent.Where(m => m.TALE_ID == idTalent)?.FirstOrDefault().TALE_CODE;
            }
        }

        //Remplacer Fichier Reseau par fichier local

        public bool DocumentContratExiste(string codeClient, string fileName)
        {
            string filePath = FolderTalentMandatPath(codeClient, fileName);
            return File.Exists(filePath);
        }


        //recuperer le chemin du fichier contrat du talent 
        public string FolderTalentMandatPath(string codeTalent, string nomFichier, bool virtualPath = false)
        {

            string strCheminContrat = GetCheminAccesContrat(virtualPath);
            if (!string.IsNullOrEmpty(codeTalent))
                strCheminContrat = Path.Combine(strCheminContrat, codeTalent);
            //strCheminContrat += $"{codeTalent}\\";
            if (!string.IsNullOrEmpty(nomFichier))
                strCheminContrat = Path.Combine(strCheminContrat, nomFichier);
            //strCheminContrat += $"{nomFichier}";
            return strCheminContrat;
        }
        public bool RemplaceFichier(HttpPostedFileBase file, decimal? idTalent, string nomFichierReseau)
        {
            bool _remplaceFichier = false;
            if (idTalent != null && !String.IsNullOrEmpty(nomFichierReseau))
            {
                //Recuperer le code client pour en créer le nom du dossier
                string codeTalent = GetCodeClient(idTalent.GetDecimalValue());
                //Recuperer le chemin du dossier talent specifique
                string folderTalentPath = FolderTalentMandatPath(codeTalent, null);
                //Recuperer le chemin complet du fichier reseau du talent
                string talentContratPath = FolderTalentMandatPath(codeTalent, nomFichierReseau);
                //'Crée le dossier s'il n'existe pas
                if (!Directory.Exists(folderTalentPath))
                {
                    Directory.CreateDirectory(folderTalentPath);
                }

                //'On renomme l'ancien fichier en .old
                //'Effacement du fichier contrat si il existe déjà
                if (File.Exists(talentContratPath))
                {
                    //On efface la version .old du document s'il existe 
                    if (File.Exists(talentContratPath + ".old"))
                    {
                        File.Delete(talentContratPath + ".old");
                    }
                    File.Copy(talentContratPath, talentContratPath + ".old", true);
                    File.Delete(talentContratPath);
                }
                //'Copie du fichier local vers le réseau
                file.SaveAs(talentContratPath);
                _remplaceFichier = true;
            }
            return _remplaceFichier;
        }
        public bool GenererContrat(VMMandat item)
        {
            bool genererContrat = false;
            string strFicModele = null;
            string folderSourcePath = null;
            string strFicContrat = null;
            string strFicAnnexe1 = null;
            Modele_Contrat modele_Contrat = null;
            //on génère un mandat word si on n'a pas un résume ou si c'est en interne
            //If Not (optContrat(1).Value Or cboTypeContrat.BoundText = STI_TYPE_CONTRAT_RESUME Or cboTypeContrat.BoundText = STI_TYPE_CONTRAT_CONTRAT_NUMERISE) Then
            //'Recupere le dossier temporaire
            using (EFDbContext _context = new EFDbContext())
            {
                modele_Contrat = _context.Modele_Contrat.Where(m => m.MOCO_ID == item.MOCO_ID)?.FirstOrDefault();
                // Aprés le save, récupérer le viewModel final
                VMModele_Contrat vmModele = _mappingContextContrat.GetViewModel<Modele_Contrat, VMModele_Contrat>(modele_Contrat);
                folderSourcePath = GetPhysicalCheminAccesModeleContrat();
                string codeTalent = GetCodeClient(item.TALE_ID.GetDecimalValue());

                if (Directory.Exists(folderSourcePath))
                {
                    //    ' chemin du modele
                    //strFicModele = cContrat.CheminModele(szMetier, szSecteur, txtModele.Text)
                    //strFicTemp = objDossier.Path & "\" & txtNomFichier.Text
                    //strFicFusion = objDossier.Path & "\" & STI_CONTRAT_FIC_FUSION_DONNEES
                    strFicModele = GetPhysicalCheminAccesModeleContrat(vmModele);
                    //Recuperer la chaine url du document contrat du talent
                    strFicContrat = FolderTalentMandatPath(codeTalent, item.MAND_NOM_FICH);
                    //Recuperer le chemin du dossier talent 
                    string folderTalentPath = FolderTalentMandatPath(codeTalent, null);
                    VMSearchCritere critere = new VMSearchCritere()
                    {
                        CritereItemId = item.TALE_ID,
                        SocieteCode = item.SOCIETE_CODE,
                        CritereItemCode = item.MAND_ID.ToString(),
                        CritereType = item.TYMA_CODE
                    };

                    //List <VMChampFusion> lstChamps = CreationChampsDeFusion2_Mandat(item.TALE_ID.GetDecimalValue(), item.SOCIETE_CODE, item.MAND_ID, item.MAND_DATE_DEBU);
                    ServiceFusion _serviceFusion = new ServiceFusion(CurrentUser);
                    SchemaFusion schemaFusion = _serviceFusion.CreationChampsDeFusion_Mandat(critere, item);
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
                        if (item.szIdAnnexe1 != null)
                        {
                            //  'un seul annexe pour le mandat
                            ServiceModeleContrat _serviceModeleContrat = new ServiceModeleContrat(CurrentUser);
                            VMModele_Contrat _vmModelContratAnnexe = _serviceModeleContrat.GetModelContrat(item.szIdAnnexe1.GetDecimalValue());
                            //'chemin des annexes
                            strFicAnnexe1 = GetPhysicalCheminAccesModeleContrat(_vmModelContratAnnexe);
                            if (File.Exists(strFicAnnexe1))
                            {
                                //Recuperer le chemin du dossier temporaire pour stocker le nouveau fichier temporaire où on unira le modele et l'annexe
                                string folderTempPath = UserTempPath;

                                // Copier / Recuperer le chemin du fichier temporaire
                                string FichModelTempPath = CopyFileToTempPath(strFicModele);

                                // Copier / Recuperer  le chemin du fichier temporaire
                                string fichModelAnnexePath = CopyFileToTempPath(strFicAnnexe1);

                                // Fichier résultat de l'union
                                string unionFile = Path.Combine(folderTempPath, $"{DateTools.GetTimeSpan()}_UNION_{vmModele.MOCO_NOM_WEB}");

                                bool resultatUnion = NeoOpenXmlUtils.UnionDocumentsPowerBuilder(unionFile, FichModelTempPath, fichModelAnnexePath);
                                if (strFicAnnexe1 != null && resultatUnion)
                                {
                                    // Fusion des champs dans le fichier talent à partir du fichier temporaire contenant les modele mergés
                                    genererContrat = NeoOpenXmlUtils.MailMergeDoc(schemaFusion.ToDictionnary(), unionFile, strFicContrat);

                                    // delete temps files      
                                    File.Delete(FichModelTempPath);
                                    File.Delete(fichModelAnnexePath);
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
            return genererContrat;
        }
        public DateTime? GetDateTransfere(string codeSociete, decimal idTalent)
        {
            #region VB6
            /*
             * 
                    ChaineSQL = "SELECT tale_pseu_nom, tale_pseu_pren " & _
                                "FROM Talent " & _
                                "WHERE tale_id='" & IdTalent & "'"
                    With rs
                        .Open ChaineSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
                        Nom = ![TALE_PSEU_NOM]
                        Pren = ![TALE_PSEU_PREN]
                        .Close
                    End With
                    Set rs = Nothing

                    ChaineSQL = "SELECT tale_date_tran " & _
                                "FROM Talent " & _
                                "WHERE soci_code='" & codeSoci & "' AND tale_pseu_nom='" & TesteQuotePourRequete(Nom) & "' AND tale_pseu_pren='" & TesteQuotePourRequete(Pren) & "'"
                    With rs
                        .Open ChaineSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
                        If Not .BOF And Not .EOF Then
                            If ![Tale_date_tran] <> "" Then
                                GetDateTransfere = Format(![Tale_date_tran], "ddmmyyyy")
                            Else
                                GetDateTransfere = ""
                            End If
                        Else
                            GetDateTransfere = ""
                        End If
             * */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
                VMTalent talent = _serviceTalent.GetTalent(_context, idTalent);
                string ChaineSQL = "SELECT tale_date_tran ";
                ChaineSQL += "FROM Talent ";
                ChaineSQL += $"WHERE soci_code='{codeSociete}' AND tale_pseu_nom='{talent.TALE_PSEU_NOM}'";
                ChaineSQL += $"AND tale_pseu_pren='{talent.TALE_PSEU_PREN}'";
                var dateResult = _context.Database.SqlQuery<DateTime>(ChaineSQL).FirstOrDefault();

                return dateResult.GetDateValue();
            }
        }


        public VMDocument_Archive_Mandat GetDocumentArchiveMandat(string codeSoci, decimal idMandat)
        {
            VMDocument_Archive_Mandat viewModel = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "SELECT DOAR_ID,TALE_ARCH_ID,DOSS_RANG,DOSS_TYPE,TYDM_CODE ";
                ChaineSQL += " FROM DOCUMENT_Archive_MANDAT ";
                ChaineSQL += $" Where MAND_ID = {idMandat} AND SOCI_CODE='{codeSoci}'";
                viewModel = _context.Database.SqlQuery<VMDocument_Archive_Mandat>(ChaineSQL).FirstOrDefault();
            }
            return viewModel;
        }



    }
}

