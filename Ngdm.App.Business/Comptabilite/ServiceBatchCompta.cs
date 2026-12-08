using Ngdm.App.Business.Base;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Services;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.IO;
using Ngdm.App.Business.Talents;
using Ngdm.App.Business.AutresObjets;
using System.Collections;
using System.Configuration;
using System.Diagnostics;
using Ngdm.App.Tools;
using System.Web.UI.WebControls;

namespace Ngdm.App.Business.Comptabilite
{
    public class ServiceBatchCompta : ServiceBase
    {
        private ServiceCommun _serviceCommun = null;
        private ServiceIncident _serviceIncident = null;
        private ServiceContractant _serviceContractant = null;

        public static List<string> listFactProvisionsId { get; set; } = new List<string>();


        public ServiceBatchCompta(VMUserProfile currentUser) : base(currentUser)
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            _serviceIncident = new ServiceIncident(CurrentUser);
            _serviceContractant = new ServiceContractant(CurrentUser);
        }
        /// <summary>
        ///   GenerationDesEcritures : point d'entrée du batch de comptabilisation
        ///                                - obtient l'accès exclusif à la table Mutex_Ecriture sinon renvoi une erreur
        ///                                - recensement des opérations à comptabiliser selon type Sté
        ///                                - tables factures, mvt_fonds, affectations
        /// </summary>
        /// <param name="Ste"></param>
        /// <param name="NumLot"></param>
        /// <returns></returns>
        public VMBatchEcritureCompta PreparationDesEcritures(VMBatchEcritureCompta viewModel)
        {
            VMSociete Ste = CurrentSociete;
            DataTable dtEcritures = new DataTable();
            // prise de verrou
            // recherche des éléments à comptabiliser
            // création des écritures
            // on vérifie si on peut obtenir un verrou exclusif afin de bloquer la chaine comptable
            if (_serviceCommun.GetBatchMutexStatus(CST_Common.STI_BATCH_COMPTA) ||
                _serviceCommun.GetBatchMutexStatus(CST_Common.STI_RES_ECRITURE))
            {
                viewModel.SetAnomalie("Impossible de générer les écritures comptables pour le moment." + Environment.NewLine + "Un autre utilisateur a déjà lancée cette transaction.");
                return viewModel;
            }

            // lockProcess = true --> on obtient un verrou exclusif afin de bloquer la chaine comptable
            ChaineComptable_Lock(true);

            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                using (DbContextTransaction dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        DataTable dtFactures = null;
                        if (Ste.SOCI_MODE == CST_Common.STI_COMPTABILISATION_ENGAGEMENT)
                        {
                            dtFactures = ListeFacturesAComptabiliser(Ste.SOCI_CODE);
                        }
                        DataTable dtMvtf = ListeMvtfAComptabiliser(Ste.SOCI_CODE);
                        DataTable dtEncaissement = ListeAffectationAComptabiliser(Ste.SOCI_CODE);
                        DataTable dtBordereau = ListeBordereauAComptabiliser(Ste.SOCI_CODE);

                        // On purge la table des écritures
                        // SST : 15/12/2023
                        // VMA : Purge ecriture compta corrigé
                        // Les lignes écritures sont toutes flaguées avec[ECRI_STE] = '020' et non '002'
                        PurgeTableEcriture(Ste.SOCI_CODE_COMP);

                        viewModel = OuvreTableEcriture(Ste, viewModel, ref dtEcritures);
                        if (viewModel.hasError == false)
                        {
                            // On renseigne le # du lot généré
                            viewModel.numeroLot = _serviceCommun.modIdentifiantEcriture(_context);

                            switch (Ste.SOCI_MODE)
                            {
                                case CST_Common.STI_COMPTABILISATION_ENGAGEMENT:  // VMA 
                                    viewModel = CreationEcrituresFactures(_context, dtFactures,
                                        viewModel.numeroLot, viewModel, Ste);
                                    viewModel = CreationEcrituresMvtf(_context, dtBordereau, dtEncaissement, dtMvtf,
                                        viewModel.numeroLot, viewModel, Ste);
                                    break;
                                case CST_Common.STI_COMPTABILISATION_ENCAISSEMENT:  // ARTMEDIA 
                                    viewModel = CreationEcrituresMvtf(_context, dtBordereau, dtEncaissement, dtMvtf,
                                        viewModel.numeroLot, viewModel, Ste);
                                    break;
                            }
                        }

                        // Validation de la transaction
                        dbContextTransaction.Commit();

                        // refresh de la table permettant de stocker les écritures comptables
                        dtEcritures = ListLotEcritures(viewModel.numeroLot);

                        // Renseigner si le solde et équilibré ou pas
                        viewModel.soldeEquilibre = SoldeEquilibre(dtEcritures);

                        // lockProcess = false --> on libère le verrou exclusif qui a été posé pour bloquer la chaine comptable
                        ChaineComptable_Lock(false);

                        return viewModel;
                    }
                    catch (System.Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        viewModel.SetAnomalie($"Error : {ex.Message}");
                        // lockProcess = false --> on libère le verrou exclusif qui a été posé pour bloquer la chaine comptable
                        ChaineComptable_Lock(false);
                        return viewModel;
                    }
                }
            }
        }

        public bool SoldeEquilibre(DataTable dtEcriture)
        {
            // vérifie si le solde des écritures générées est à zéro
            bool result = false;
            decimal solde = 0;

            solde = 0;
            foreach (DataRow iteration_row in dtEcriture.Rows)
            {
                if (iteration_row["ECRI_SENS"].GetStringValue() == CST_Common.STI_DEBIT)
                {
                    solde -= iteration_row["ECRI_MONT"].GetDecimalValue();
                }
                else
                {
                    solde += iteration_row["ECRI_MONT"].GetDecimalValue();
                }
            }

            if (solde == 0)
            {
                result = true;
            }
            else
            {
                result = false;
            }
            return result;
        }


        public void ChaineComptable_Lock(bool lockProcess)
        {
            // lockProcess = true --> on obtient un verrou exclusif afin de bloquer la chaine comptable
            // lockProcess = false --> on libère le verrou exclusif qui a été posé pour bloquer la chaine comptable
            _serviceCommun.SetBatchMutexStatus(CST_Common.STI_BATCH_COMPTA, isRunning: lockProcess);
            _serviceCommun.SetBatchMutexStatus(CST_Common.STI_RES_ECRITURE, isRunning: lockProcess);
        }

        /// <summary>
        ///  ListeFacturesAComptabiliser : liste les factures non comptabilisées
        /// </summary>
        /// <param name="codeSociete"></param>
        /// <returns></returns>
        private DataTable ListeFacturesAComptabiliser(string codeSociete)
        {
            // Les factures 'reprise' sont marquées comme étant comptabilisées
            string strSQLReprise = "UPDATE FACTURE_COMMISSION SET FACO_COMP ='" + CST_Common.STI_OUI + "'";
            strSQLReprise += " WHERE FACO_DATE_EDIT<'" + CST_Reprises.STI_DATE_REPRISE + "' ";
            strSQLReprise += " AND (FACO_COMP ='" + CST_Common.STI_NON + "' OR FACO_COMP is null )";
            SqlCommand TempCommand = gdmSqlConnection.CreateCommand();
            TempCommand.CommandText = strSQLReprise;
            TempCommand.ExecuteNonQuery();

            string strSQL = "SELECT FACO_ID,FACO_TYPE_FACT,FACO_RANG,FACO_STAT,FACO_MONT_HT,FACTURE_COMMISSION.TVA_CODE,";
            strSQL += " FACO_TVA_TAUX,FACO_MONT_TVA, FACO_MONT_TTC, FACO_MODE_REGL,FACO_NUME,FACO_MONN_CODE,";
            strSQL += " FACO_TIER_PAYR,FACTURE_COMMISSION.COMP_CODE,FACO_COMM,FACO_REFE,FACO_COMP,FACO_JNAL,";
            strSQL += " FACO_NUME_PIEC, FACO_OPER_CODE,FACO_COMP_VENT,FACO_COMP_TVA_COLL,FACO_COMP_TVA_PAYE,";
            strSQL += " FACO_NOMB_RAPP,FACO_MODE_COMP,FACTURE_COMMISSION.ECHE_ID,FACO_DATE_EXIG,FACO_DATE,FACO_DATE_EDIT,";
            strSQL += " FACO_DATE_COMP,FACO_DATE_MODI,FACO_DATE_CREA,FACO_DATE_RAPP,FACTURE_COMMISSION.SOCI_CODE,";
            strSQL += " FACO_NUME_ECRI,Echeance.CONT_ID,Echeance.ECHE_TIER_PAYR,Echeance.ECHE_DATE ";
            strSQL += " FROM FACTURE_COMMISSION ";
            strSQL += " LEFT JOIN Echeance ON ECHEANCE.ECHE_ID = FACTURE_COMMISSION.ECHE_ID ";
            strSQL += " WHERE (FACO_COMP ='" + CST_Common.STI_NON + "' OR FACO_COMP is null ) ";
            strSQL += " AND (FACO_STAT='" + CST_Mouvements.STI_FAC + "' OR FACO_STAT='" + CST_Mouvements.STI_AVO + "')";
            //strSQL += " AND  ISNULL(FACO_MONT_HT, 0) != 0 ";
            strSQL += " AND FACTURE_COMMISSION.SOCI_CODE='" + codeSociete + "'" + " ORDER BY FACO_NUME";
            DataTable dtFactures = new DataTable();
            SqlDataAdapter adap = new SqlDataAdapter(strSQL, gdmSqlConnection);
            adap.Fill(dtFactures);
            return dtFactures;
        }
        private DataTable ListeMvtfAComptabiliser(string codeSociete)
        {
            string strSQL = "SELECT TYMO_CODE, MVTF_NUME_OPER,MVTF_NATU, MVTF_LIBE_OPE1,MVTF_LIBE_OPE2, ";
            strSQL += " MVTF_NUME_PIEC, MVTF_COMP_BANQ, MVTF_NOM_BANQ,MVTF_VILL_BANQ, MVTF_PLAC_BANQ, ";
            strSQL += " MVTF_REFE_TIRE, MVTF_NUME_CHQ,MVTF_ETAT_CPTA, MVTF_ETAT_REMI,MVTF_ETAT_REVE,";
            strSQL += " MVTF_SENS, MVTF_CHA, MVTF_AUXI,JNAL_CODE,COUT_GENE,Mvt_fond.SOCI_CODE,MVTF_OPER_CODE,";
            strSQL += " COMP_CODE,MVTF_ETAT_IMPR,MVTF_DATE_OPER,MVTF_DATE_CHQ,MVTF_ETAT_CPTA_DATE,";
            strSQL += " MVTF_ETAT_REMI_DATE,MVTF_ETAT_REVE_DATE,MVTF_DATE_CREA,MVTF_DATE_MODI,MVTF_NUME_ECRI,";
            strSQL += " MVTF_ETAT_IMPR_DATE,MVTF_MONT,MVTF_SOLD,MVTF_REV_SENS,MVTF_REV_COUT_GENE,MVTF_REV_AUXI,";
            strSQL += " MVTF_REV_COMM,MVTF_REV_MODE_REGL,MVTF_REV_NUME_CHQ,MVTF_REV_RIB,MVTF_ODA,MVTF_NUME_BORD,";
            strSQL += " MVTF_TS, Bordereau.SOCI_CODE, BORD_ID ";
            strSQL += " FROM Mvt_fond LEFT JOIN Bordereau ON Mvt_fond.MVTF_NUME_BORD=Bordereau.BORD_ID";
            strSQL += " AND Mvt_fond.SOCI_CODE=Bordereau.SOCI_CODE ";
            strSQL += " WHERE (MVTF_ETAT_CPTA is null or MVTF_ETAT_CPTA='" + CST_Common.STI_NON + "')";
            strSQL += " AND Mvt_fond.MVTF_EN_ATTENTE = 0 ";
            strSQL += " AND Mvt_fond.SOCI_CODE='" + codeSociete + "' ";
            strSQL += " AND (" + " TYMO_CODE IN ('" + CST_Mouvements.STI_ODA + "', ";
            strSQL += "'" + CST_Mouvements.STI_ODD + "'," + "'" + CST_Mouvements.STI_VIR + "', ";
            strSQL += "'" + CST_Mouvements.STI_REV + "')";
            strSQL += " OR (TYMO_CODE IN ('" + CST_Mouvements.STI_CHA + "','" + CST_Mouvements.STI_CHV + "') ";
            strSQL += " AND ((MVTF_NUME_BORD is NULL AND MVTF_REMI_CHQ='" + CST_Common.STI_OUI + "') ";
            strSQL += " OR (NOT(MVTF_NUME_BORD is NULL) AND BORD_COMP_RDC='" + CST_Common.STI_OUI + "')))) ";
            strSQL += " ORDER BY Mvt_fond.MVTF_NUME_BORD ";

            DataTable dtMvtf = new DataTable();
            SqlDataAdapter adap = new SqlDataAdapter(strSQL, gdmSqlConnection);
            adap.Fill(dtMvtf);
            return dtMvtf;
        }

        private List<VMMvtFondAux> MvtfAux(string codeSociete)
        {
            List<VMMvtFondAux> lstMvtFond = null;
            string strSQL = "";
            strSQL += "   select Mvt_fond.MVTF_NUME_OPER, Mvt_fond.TYMO_CODE, Mvt_fond.SOCI_CODE,                                         ";
            strSQL += "   MAX(Affectation.ENCA_COMP_AUXI) AS MVTF_AUXI, MAX(Affectation.FACT_NUME) AS FACT_NUME                                                                 ";
            strSQL += "  from Mvt_fond                                                                                                    ";
            strSQL += "  inner join Affectation on Affectation.MVTF_NUME_OPER = Mvt_fond.MVTF_NUME_OPER                                   ";
            strSQL += "  and affectation.tymo_code = mvt_fond.tymo_code                                                                   ";
            strSQL += " and affectation.soci_code = mvt_fond.soci_code                                                                    ";
            strSQL += " LEFT JOIN Bordereau ON Mvt_fond.MVTF_NUME_BORD = Bordereau.BORD_ID AND Mvt_fond.SOCI_CODE = Bordereau.SOCI_CODE   ";
            strSQL += " where ISNULL(Mvt_fond.MVTF_ETAT_CPTA, 'N')  = 'N'                                                                 ";
            strSQL += $" AND mvt_fond.soci_code = '{codeSociete}'                                                                         ";
            strSQL += " AND Mvt_fond.MVTF_EN_ATTENTE = 0                                                                                  ";
            strSQL += " AND(mvt_fond.TYMO_CODE IN('ODA', 'ODD', 'VIR', 'REV')                                                             ";
            strSQL += "             OR(                                                                                                   ";
            strSQL += "                      mvt_fond.TYMO_CODE IN('CHA', 'CHV')                                                          ";
            strSQL += "                      AND(                                                                                         ";
            strSQL += "                             (Mvt_fond.MVTF_NUME_BORD is NULL AND Mvt_fond.MVTF_REMI_CHQ = 'O')                    ";
            strSQL += "                         OR(                                                                                       ";
            strSQL += "                             NOT(Mvt_fond.MVTF_NUME_BORD is NULL)                                                  ";
            strSQL += "                             AND                                                                                   ";
            strSQL += "                             Bordereau.BORD_COMP_RDC = 'O')                                                        ";
            strSQL += "                             )                                                                                     ";
            strSQL += "                        )                                                                                          ";
            strSQL += " 			 )                                                                                                    ";
            strSQL += " GROUP BY Mvt_fond.MVTF_NUME_OPER, Mvt_fond.TYMO_CODE, Mvt_fond.SOCI_CODE                                          ";
            strSQL += " HAVING count(distinct Affectation.ENCA_COMP_AUXI)  = 1                                                            ";
            strSQL += " order by count(distinct Affectation.ENCA_COMP_AUXI)                                                               ";

            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                lstMvtFond = _context.Database.SqlQuery<VMMvtFondAux>(strSQL).ToList();
            }
            return lstMvtFond;
        }

        private DataTable ListeAffectationAComptabiliser(string codeSociete)
        {
            string strSQL = "SELECT ENCA_ID, AFFECTATION.MVTF_NUME_OPER ,AFFECTATION.TYMO_CODE,MVTF_NOM_BANQ," +
                     " MVTF_NUME_CHQ,ENCA_SENS,MVTF_DATE_OPER,FACO_COMP_TVA_COLL,FACO_COMP_TVA_PAYE, " +
                     " AFFECTATION.AFFA_ID,MVTF_LIBE_OPE1,MVTF_LIBE_OPE2,FACO_NUME,ENCA_BRUT,ENCA_NET," +
                     " FACT_NUME, ENCA_HT,ENCA_TVA,ENCA_TTC,ENCA_TYPE,ECHE_DATE" +
                     " ENCA_LIBE,ENCA_COMP,AFFA_LIBE,AFFAIRE.OEUV_ID,FACO_COMP_VENT,FACO_STAT," +
                     " CONT_NOM,TYPE_REMU_CODE,ENCA_NUME_ECRI,ENCA_COMP_AUXI,FACO_REFE,FACO_TIER_PAYR," +
                     " FACO_NOMB_RAPP,ENCA_COMP_GENE,FACO_DATE_EDIT,ECHEANCE.CONT_ID,FACO_TIER_PAYR" +
                     " FROM Affectation " +
                     " INNER JOIN MVT_FOND ON AFFECTATION.MVTF_NUME_OPER = MVT_FOND.MVTF_NUME_OPER" +
                     " AND AFFECTATION.TYMO_CODE = MVT_FOND.TYMO_CODE" +
                     " AND AFFECTATION.SOCI_CODE = MVT_FOND.SOCI_CODE" +
                     " LEFT JOIN ECHEANCE ON ECHEANCE.AFFA_ID = AFFECTATION.AFFA_ID AND ECHEANCE.ECHE_RANG = AFFECTATION.ECHE_RANG AND ECHEANCE.SOCI_CODE = AFFECTATION.SOCI_CODE" +
                     " LEFT JOIN AFFAIRE ON AFFAIRE.AFFA_ID = AFFECTATION.AFFA_ID AND AFFAIRE.SOCI_CODE = AFFECTATION.SOCI_CODE" +
                     " LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID" +
                     " LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID AND ECHEANCE.SOCI_CODE = TALENT.SOCI_CODE" +
                     " LEFT JOIN CONTRACTANT ON ECHEANCE.CONT_ID = CONTRACTANT.CONT_ID" +
                     " LEFT JOIN FACTURE_COMMISSION ON AFFECTATION.FACT_NUME=REPLACE(FACTURE_COMMISSION.FACO_NUME,'*','') AND AFFECTATION.SOCI_CODE=FACTURE_COMMISSION.SOCI_CODE " +
                     " WHERE AFFECTATION.SOCI_CODE = '" + codeSociete + "' " +
                     //" AND  ISNULL(ENCA_TTC, 0) != 0 " + 
                     " AND (ENCA_COMP is null or ENCA_COMP='" + CST_Common.STI_NON + "') AND Affectation.TYMO_CODE IN ('" + CST_Mouvements.STI_ODA + "','" + CST_Mouvements.STI_ODD + "'" + ",'" + CST_Mouvements.STI_CHA + "','" + CST_Mouvements.STI_CHV + "','" + CST_Mouvements.STI_VIR + "','" + CST_Mouvements.STI_REV + "')";

            DataTable dtEncaissement = new DataTable();
            SqlDataAdapter adap = new SqlDataAdapter(strSQL, gdmSqlConnection);
            adap.Fill(dtEncaissement);
            return dtEncaissement;
        }
        private DataTable ListeBordereauAComptabiliser(string codeSociete)
        {
            string strSQL = "SELECT BORD_ID,BORD_BANQ,BORD_DATE,BORD_MONT,BORD_ETAT_COMP,BORD_ETAT_COMP_DATE,";
            strSQL += " BORD_NUME_ECRI ";
            strSQL += " FROM Bordereau ";
            strSQL += " WHERE (BORD_ETAT_COMP ='" + CST_Common.STI_NON + "' ";
            strSQL += " OR BORD_ETAT_COMP is null ) ";
            strSQL += " AND BORD_COMP_RDC='" + CST_Common.STI_OUI + "'";
            strSQL += " AND SOCI_CODE='" + codeSociete + "'";
            strSQL += " ORDER BY BORD_ID ";

            DataTable dtBordereau = new DataTable();
            SqlDataAdapter adap = new SqlDataAdapter(strSQL, gdmSqlConnection);
            adap.Fill(dtBordereau);
            return dtBordereau;
        }
        private VMBatchEcritureCompta CreationEcrituresFactures(Ngdm.App.Entities.EFDbContext dbContext, DataTable dtFactures,
            decimal numeroLot, VMBatchEcritureCompta viewModel, VMSociete Ste)
        {
            // génération des écritures des factures et avoirs
            // à faire uniquement pour les compta sur engagement
            string movement = "";
            string SensTTC = "";
            string Sens = "";
            int nbLignes = 0;
            string Auxiliaire = "";
            string Libelle = "";

            bool blSigne = Ste.SOCI_MONT_SIGN.IsTrue();
            string CodeSteCompta = Ste.SOCI_CODE_COMP;
            string ModeCompta = Ste.SOCI_MODE;
            bool ExPrecClos = Ste.SOCI_EXCO_PREC_CLOS.IsTrue();
            DateTime? ExDebut = Ste.SOCI_EXCO_COUR_DEBU;

            SqlDataAdapter adapter = new SqlDataAdapter();

            if (dtFactures.Rows.Count > 0 && viewModel.JnalFacture != "" && viewModel.CpteContractant != "" && CodeSteCompta != "")
            {
                foreach (DataRow iteration_row in dtFactures.Rows)
                {
                    // verifie si les champs sont renseignés
                    viewModel = VerifChampFacture(dbContext, iteration_row, viewModel);
                    if (viewModel.verifChampsFacture)
                    {
                        if (iteration_row["FACO_TIER_PAYR"].GetStringValue().Trim() == ""
                        || Convert.IsDBNull(iteration_row["FACO_TIER_PAYR"]))
                        {
                            Auxiliaire = iteration_row["CONT_ID"].GetStringValue();
                        }
                        else
                        {
                            Auxiliaire = iteration_row["FACO_TIER_PAYR"].GetStringValue();
                        }
                        if (iteration_row["faco_stat"].GetStringValue() == CST_Mouvements.STI_FAC)
                        {
                            movement = CST_Mouvements.STI_FAC;
                            SensTTC = CST_Common.STI_DEBIT;
                            Sens = CST_Common.STI_CREDIT;
                        }
                        else if (Convert.ToString(iteration_row["faco_stat"]) == CST_Mouvements.STI_AVO)
                        {
                            movement = CST_Mouvements.STI_AVO;
                            SensTTC = CST_Common.STI_CREDIT;
                            Sens = CST_Common.STI_DEBIT;
                        }
                        else
                        {
                            // On traite que les factures et avoir
                            continue;
                        }

                        //Ecriture TTC
                        string contNom = _serviceContractant.ContractantNom(Convert.ToDecimal(Auxiliaire));

                        Libelle = contNom.Substring(0, Math.Min(20, contNom.Length)) + " - " + Auxiliaire;

                        CreationUneEcriture(dbContext, numeroLot, CodeSteCompta, iteration_row["FACO_MONT_TTC"].GetDecimalValue(),
                            SensTTC, iteration_row["FACO_DATE_EDIT"].GetDateValue(),
                            viewModel.CpteContractant, Auxiliaire,
                            iteration_row["FACO_COMP_VENT"].GetStringValue(), "", Libelle, "",
                            iteration_row["FACO_NUME"].GetStringValue(),
                            iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                            viewModel.JnalFacture, CST_Common.STI_RUPTURE_NOUVELLE);
                        //Ecriture TVA
                        if (iteration_row["FACO_MONT_TVA"].GetDecimalValue() != 0 && !Convert.IsDBNull(iteration_row["FACO_MONT_TVA"]))
                        {
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                                iteration_row["FACO_MONT_TVA"].GetDecimalValue(),
                                Sens, iteration_row["FACO_DATE_EDIT"].GetDateValue(),
                                iteration_row["FACO_COMP_TVA_COLL"].GetStringValue(),
                                "", "", "", Libelle, "",
                                iteration_row["FACO_NUME"].GetStringValue(),
                                iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                                viewModel.JnalFacture, CST_Common.STI_RUPTURE_SUITE);
                        }
                        //Ecriture HT
                        CreationUneEcriture(dbContext, numeroLot, CodeSteCompta, iteration_row["FACO_MONT_HT"].GetDecimalValue(),
                            Sens, iteration_row["FACO_DATE_EDIT"].GetDateValue(),
                            iteration_row["FACO_COMP_VENT"].GetStringValue(),
                            "",
                            viewModel.CpteContractant, Auxiliaire, Libelle, "",
                            iteration_row["FACO_NUME"].GetStringValue(),
                            iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                            viewModel.JnalFacture, CST_Common.STI_RUPTURE_SUITE);
                        nbLignes++;

                        setFactureCommissionNumeroLot(dbContext, iteration_row["FACO_ID"].GetDecimalValue(), numeroLot);
                    }
                }
            }


            // -------------------------------------------------------------------null-----------
            //   PROVISION
            // ------------------------------------------------------------------------------
            CreationEcrituresProvision(dbContext, numeroLot, viewModel, dtFactures, Ste);

            // Renseigner le nombre de factures générées
            viewModel.nbrFacture = nbLignes;

            return viewModel;
        }
        private VMBatchEcritureCompta CreationEcrituresProvision(Ngdm.App.Entities.EFDbContext dbContext, decimal numeroLot,
            VMBatchEcritureCompta viewModel,
            DataTable dtFactures, VMSociete Ste)
        {

            bool blSigne = Ste.SOCI_MONT_SIGN.IsTrue();
            string CodeSteCompta = Ste.SOCI_CODE_COMP;
            string ModeCompta = Ste.SOCI_MODE;
            bool ExPrecClos = Ste.SOCI_EXCO_PREC_CLOS.IsTrue();
            DateTime? ExDebut = Ste.SOCI_EXCO_COUR_DEBU;
            // à faire uniquement pour les compta sur engagement
            string movement = "";
            string SensTTC = "";
            string Sens = "";

            System.DateTime DateFinExPrec = ExDebut.Value.AddDays(-1);
            string Auxiliaire = "";
            string Libelle = "";
            string CompteComptable = "";
            int nbLignesProv = 0;
            // ------------------------------------------------------------------------------------------------------------
            //       ECRITURES DE PROVISIONS (VMA, SI ECHEANCE N-1 ET FACTURE N ET EXERCICE N-1 NON CLOS)
            // -----------------------------------------------------------------------------------------------------------

            viewModel.factProvisionId = new List<decimal>();
            listFactProvisionsId = new List<string>();
            if (ModeCompta == CST_Common.STI_COMPTABILISATION_ENGAGEMENT && dtFactures.Rows.Count > 0 && !ExPrecClos)
            {
                foreach (DataRow iteration_row in dtFactures.Rows)
                {
                    // verifie si les champs sont renseignés
                    viewModel = VerifChampFacture(dbContext, iteration_row, viewModel);
                    if (viewModel.verifChampsFacture)
                    {
                        //Stocke le numéro de facture en mémoire
                        if (iteration_row["ECHE_DATE"].GetDateValue() < ExDebut && iteration_row["FACO_DATE_EDIT"].GetDateValue() >= ExDebut)
                        {

                            viewModel.factProvisionId.Add(iteration_row["FACO_NUME"].GetDecimalValue());
                            listFactProvisionsId.Add(iteration_row["FACO_NUME"].ToString());
                            if (iteration_row["FACO_TIER_PAYR"].GetStringValue().Trim() == ""
                      || Convert.IsDBNull(iteration_row["FACO_TIER_PAYR"]))
                            {
                                Auxiliaire = iteration_row["CONT_ID"].GetStringValue();
                            }
                            else
                            {
                                Auxiliaire = iteration_row["FACO_TIER_PAYR"].GetStringValue();
                            }
                            if (iteration_row["faco_stat"].GetStringValue() == CST_Mouvements.STI_FAC)
                            {
                                movement = CST_Mouvements.STI_PRO;
                                SensTTC = CST_Common.STI_DEBIT;
                                Sens = CST_Common.STI_CREDIT;
                                CompteComptable = viewModel.CompteFactureAEtablir;
                            }
                            else if (Convert.ToString(iteration_row["faco_stat"]) == CST_Mouvements.STI_AVO)
                            {
                                movement = CST_Mouvements.STI_AVO;
                                SensTTC = CST_Common.STI_CREDIT;
                                Sens = CST_Common.STI_DEBIT;
                                CompteComptable = viewModel.CompteAvoirAEtablir;
                            }
                            else
                            {
                                // On traite que les factures et avoir
                                continue;
                            }

                            string contNom = _serviceContractant.ContractantNom(Convert.ToDecimal(Auxiliaire));

                            Libelle = contNom.Substring(0, Math.Min(20, contNom.Length)) + " - " + Auxiliaire;

                            //Ecriture TTC
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta, iteration_row["FACO_MONT_TTC"].GetDecimalValue(),
                            SensTTC, DateFinExPrec, CompteComptable, Auxiliaire, iteration_row["FACO_COMP_VENT"].GetStringValue(), "",
                            Libelle, "", iteration_row["FACO_NUME"].GetStringValue(),
                            iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                            viewModel.JnalProv, CST_Common.STI_RUPTURE_NOUVELLE);

                            //Ecriture TVA
                            if (iteration_row["FACO_MONT_TVA"].GetDecimalValue() != 0 && !Convert.IsDBNull(iteration_row["FACO_MONT_TVA"]))
                            {
                                CreationUneEcriture(dbContext, numeroLot, CodeSteCompta, iteration_row["FACO_MONT_TVA"].GetDecimalValue(),
                                Sens, DateFinExPrec, viewModel.CompteTVAFactAEtablir
                                , "",
                                "", "",
                                Libelle, "", iteration_row["FACO_NUME"].GetStringValue(),
                                iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                                viewModel.JnalProv, CST_Common.STI_RUPTURE_SUITE);
                            }
                            //Ecriture HT
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta, iteration_row["FACO_MONT_HT"].GetDecimalValue(),
                            Sens, DateFinExPrec, iteration_row["FACO_COMP_VENT"].GetStringValue(), "",
                            CompteComptable, Auxiliaire,
                            Libelle, "", iteration_row["FACO_NUME"].GetStringValue(),
                            iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                            viewModel.JnalProv, CST_Common.STI_RUPTURE_SUITE);

                            nbLignesProv++;

                            // annulation
                            //Ecriture TTC
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta, iteration_row["FACO_MONT_TTC"].GetDecimalValue(),
                            Sens, ExDebut, CompteComptable, Auxiliaire, iteration_row["FACO_COMP_VENT"].GetStringValue(), "",
                            Libelle, "", iteration_row["FACO_NUME"].GetStringValue(),
                            iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                            viewModel.JnalProv, CST_Common.STI_RUPTURE_NOUVELLE);

                            //Ecriture TVA
                            if (iteration_row["FACO_MONT_TVA"].GetDecimalValue() != 0 && !Convert.IsDBNull(iteration_row["FACO_MONT_TVA"]))
                            {
                                CreationUneEcriture(dbContext, numeroLot, CodeSteCompta, iteration_row["FACO_MONT_TVA"].GetDecimalValue(),
                                SensTTC, ExDebut, viewModel.CompteTVAFactAEtablir
                                , "", "", "",
                                Libelle, "", iteration_row["FACO_NUME"].GetStringValue(),
                                iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                                viewModel.JnalProv, CST_Common.STI_RUPTURE_SUITE);
                            }

                            //Ecriture HT
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta, iteration_row["FACO_MONT_HT"].GetDecimalValue(),
                            SensTTC, ExDebut, iteration_row["FACO_COMP_VENT"].GetStringValue(), "",
                            CompteComptable, Auxiliaire,
                            Libelle, "", iteration_row["FACO_NUME"].GetStringValue(),
                            iteration_row["FACO_DATE_EDIT"].GetDateValue(), movement,
                            viewModel.JnalProv, CST_Common.STI_RUPTURE_SUITE);

                            nbLignesProv++;
                        }
                    }
                }

            }
           
            // Renseigner le nombre de provisions  générées
            viewModel.nbrProvision = nbLignesProv;

            return viewModel;
        }

        /// <summary>
        /// CreationEcrituresMvtf : génère les écritures pour les mvts de fonds comptabilisables
        /// </summary>
        /// <param name="Ste"></param>
        /// <param name="blSigne"></param>
        /// <param name="CodeSteCompta"></param>
        /// <param name="ModeCompta"></param>
        /// <param name="ExPrecClos"></param>
        /// <param name="ExDebut"></param>
        /// <returns></returns>
        private VMBatchEcritureCompta CreationEcrituresMvtf(Ngdm.App.Entities.EFDbContext dbContext, DataTable dtBordereau,
            DataTable dtEncaissement, DataTable dtMvtFonds, decimal numeroLot, VMBatchEcritureCompta viewModel,
            VMSociete Ste)
        {
            // génère les écritures pour les mvts de fonds
            // ainsi que la contrepartie
            string Jnal = "";
            int nbLignes = 0;
            string incident = "";
            decimal Montant = 0;
            string CpteAuxi = "";
            string DernierNumBordereau = "";
            bool blBordereauEnCours = false;

            bool blSigne = Ste.SOCI_MONT_SIGN.IsTrue();
            string CodeSteCompta = Ste.SOCI_CODE_COMP;
            string ModeCompta = Ste.SOCI_MODE;
            bool ExPrecClos = Ste.SOCI_EXCO_PREC_CLOS.IsTrue();
            DateTime? ExDebut = new DateTime(Ste.SOCI_EXCO_COUR_DEBU.Value.Year, Ste.SOCI_EXCO_COUR_DEBU.Value.Month, 1);

            // Récupérer toute la liste des journeaux
            List<VMJournal> listJourneaux = _serviceCommun.RecupJournaux(Ste.SOCI_CODE);

            // Liste des IDs contractants (AUX) pour les MvtFond 512500
            List<VMMvtFondAux> lstAuxMvtFond = MvtfAux(SocieteCode);

            foreach (DataRow iteration_row in dtMvtFonds.Rows)
            {
                // verifie si les champs sont renseignés
                viewModel = VerifChampMvtf(dbContext, iteration_row, viewModel);
                if (viewModel.verifChampsMvtfond)
                {
                    string numeroMvtFond = iteration_row["MVTF_NUME_OPER"].GetStringValue();
                    decimal montantMvtFond = iteration_row["MVTF_MONT"].GetDecimalValue();
                    DateTime? dateMvtFond = iteration_row["MVTF_DATE_OPER"].GetDateValue();

                    // teste si le mvtf fait partie d'un bordereau de remise de chèques
                    //UPGRADE_WARNING: (1049) Use of Null/IsNull() detected. More Information: http://www.vbtonet.com/ewis/ewi1049.aspx
                    if (Convert.IsDBNull(iteration_row["MVTF_NUME_BORD"]))
                    {
                        blBordereauEnCours = false;
                    }
                    else
                    {
                        blBordereauEnCours = ConfigurationManager.AppSettings["COMPTA_BORDEREAU_MODE"] != "3";
                    }
                    // si changement de n° de bordereau alors écriture du bordereau (CHA et CHV)
                    if (blBordereauEnCours)
                    {
                        DernierNumBordereau = iteration_row["MVTF_NUME_BORD"].GetStringValue();
                        string tempRefParam = iteration_row["COUT_GENE"].GetStringValue();

                        // SST 14/02/2018
                        // Adapter le batch compta pour éclater les écritures comptables des bordereaux sur
                        // les différents Mvt de fond associés pour que l'intégration dans LOUMA 
                        // par exemple du fichier "20171214153206_louma_compta_gdm_web.xls" puisse se faire 
                        bool resultEcritureBordereau = false;
                        switch (ConfigurationManager.AppSettings["COMPTA_BORDEREAU_MODE"])
                        {
                            case "1": // 1 : gérer les écritures groupées bordereaux (par défaut)
                                resultEcritureBordereau = CreationEcritureBordereau(dbContext, dtBordereau, viewModel, listJourneaux, Ste,
                                                    numeroLot, DernierNumBordereau, tempRefParam);
                                break;
                            case "2": // 2 : gérer les écritures bordereaux par MvtFond (LOUMA)
                                resultEcritureBordereau = CreationEcritureBordereau_ParMvtFond(dbContext, dtBordereau, viewModel,
                                                            listJourneaux, Ste, numeroLot, DernierNumBordereau,
                                                            numeroMvtFond, montantMvtFond, dateMvtFond, tempRefParam);
                                break;
                            case "3": // 3 : ne pas gérer les écritures bordereaux
                                // Ne rentre jamais dans ce bloc car blBordereauEnCours = true (AppSettings["COMPTA_BORDEREAU_MODE"] != "3")
                                break;

                        }

                        if (resultEcritureBordereau == false)
                        {
                            incident = $"Les informations du bordereau {DernierNumBordereau} n'ont pas pu être trouvées";
                            viewModel.SetAnomalie(incident);

                        }
                    }
                    if (Convert.IsDBNull(iteration_row["MVTF_AUXI"]) || Convert.ToString(iteration_row["MVTF_AUXI"]) == "")
                    {
                        CpteAuxi = "";
                    }
                    else
                    {
                        CpteAuxi = iteration_row["MVTF_AUXI"].GetStringValue();
                    }

                    switch (iteration_row["TYMO_CODE"].GetStringValue())
                    {
                        case CST_Mouvements.STI_CHA:
                            string tempRefParam2 = iteration_row["COUT_GENE"].GetStringValue();
                            Jnal = _serviceCommun.RecupJournalParBQ(listJourneaux, tempRefParam2);  // compte bancaire                             if (Jnal == "")
                            if (Jnal == "")
                            {
                                // log : le mvtf ne peut pas être comptabilisé
                                incident = $"Le mouvement de fond {iteration_row["MVTF_NUME_OPER"].GetStringValue()} {iteration_row["TYMO_CODE"].GetStringValue()}) ne peut pas être comptabilisé car le journal de banque n'existe pas";
                                _serviceIncident.AddIncident(dbContext, CurrentSociete.SOCI_CODE, incident);
                                viewModel.SetAnomalie(incident);
                            }
                            else
                            {
                                if (!blBordereauEnCours)
                                {
                                    CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                                    iteration_row["MVTF_MONT"].GetDecimalValue(),
                                    iteration_row["mvtf_sens"].GetStringValue(),
                                    iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                                    iteration_row["COUT_GENE"].GetStringValue(),
                                    ""
                                    , "", "",
                                    iteration_row["MVTF_LIBE_OPE1"].GetStringValue(),
                                    iteration_row["MVTF_LIBE_OPE2"].GetStringValue(),
                                    iteration_row["MVTF_NUME_OPER"].GetStringValue(),
                                    iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                                    iteration_row["TYMO_CODE"].GetStringValue(),
                                    Jnal, CST_Common.STI_RUPTURE_NOUVELLE);
                                }

                                CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                                    iteration_row["MVTF_MONT"].GetDecimalValue(),
                                    InverseSens(iteration_row["mvtf_sens"].GetStringValue()),
                                    iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                                    viewModel.CompteAttente,
                                    "", "", "",
                                    Convert.ToString(iteration_row["MVTF_LIBE_OPE1"]),
                                    Convert.ToString(iteration_row["MVTF_LIBE_OPE2"]),
                                    iteration_row["MVTF_NUME_OPER"].GetStringValue(),
                                    iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                                    (blBordereauEnCours) ? CST_Mouvements.STI_RDC : iteration_row["TYMO_CODE"].GetStringValue()
                                    , Jnal, CST_Common.STI_RUPTURE_SUITE);


                                setMvtFondNumeroLot(dbContext, iteration_row["MVTF_NUME_OPER"].GetDecimalValue(), Ste.SOCI_CODE, numeroLot);
                                nbLignes++;

                            }
                            break;
                        case CST_Mouvements.STI_ODA:
                        case CST_Mouvements.STI_ODD:
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                            iteration_row["MVTF_MONT"].GetDecimalValue(),
                            iteration_row["mvtf_sens"].GetStringValue(),
                            iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                            iteration_row["COUT_GENE"].GetStringValue(),
                            CpteAuxi,
                             "", "",
                            Convert.ToString(iteration_row["MVTF_LIBE_OPE1"]),
                            Convert.ToString(iteration_row["MVTF_LIBE_OPE2"]),
                            iteration_row["MVTF_NUME_OPER"].GetStringValue(),
                            iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                            iteration_row["TYMO_CODE"].GetStringValue()
                            , viewModel.JnalOD, CST_Common.STI_RUPTURE_NOUVELLE);

                            setMvtFondNumeroLot(dbContext, iteration_row["MVTF_NUME_OPER"].GetDecimalValue(), Ste.SOCI_CODE, numeroLot);
                            nbLignes++;

                            Montant = ContrePartieEncaissement(dbContext, dtEncaissement, viewModel, Ste, numeroLot
                                , iteration_row["MVTF_NUME_OPER"].GetStringValue()
                                , iteration_row["TYMO_CODE"].GetStringValue()
                                , iteration_row["COUT_GENE"].GetStringValue()
                                , CpteAuxi
                                , viewModel.JnalOD);

                            if (Montant != iteration_row["MVTF_MONT"].GetDecimalValue()
                                * (iteration_row["mvtf_sens"].GetStringValue() == CST_Common.STI_CREDIT ? -1 : 1))
                            {
                                incident = $"L'écriture du mouvement de fond {iteration_row["MVTF_NUME_OPER"].GetStringValue()} ";
                                incident += $" ({iteration_row["TYMO_CODE"].GetStringValue()}) n'est pas équilibrée";
                                viewModel.SetAnomalie(incident);
                            }
                            break;

                        case CST_Mouvements.STI_CHV:
                        case CST_Mouvements.STI_VIR:

                            string tempRefParam3 = iteration_row["COUT_GENE"].GetStringValue();
                            Jnal = _serviceCommun.RecupJournalParBQ(listJourneaux, tempRefParam3);  // compte bancaire 
                            if (Jnal == "")
                            {
                                incident = $"Le mouvement de fond  {iteration_row["MVTF_NUME_OPER"].GetStringValue()} ";
                                incident += $" ({iteration_row["TYMO_CODE"].GetStringValue()}) ";
                                incident += " ne peut pas être comptabilisé car le journal de banque n'existe pas";
                                viewModel.SetAnomalie(incident);

                            }
                            else
                            {
                                if (!blBordereauEnCours)
                                {
                                    CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                                    iteration_row["MVTF_MONT"].GetDecimalValue(),
                                    iteration_row["mvtf_sens"].GetStringValue(),
                                    iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                                    iteration_row["COUT_GENE"].GetStringValue(),
                                    "", "", "",
                                    Convert.ToString(iteration_row["MVTF_LIBE_OPE1"]),
                                    Convert.ToString(iteration_row["MVTF_LIBE_OPE2"]),
                                    iteration_row["MVTF_NUME_OPER"].GetStringValue(),
                                    iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                                    iteration_row["TYMO_CODE"].GetStringValue()
                                    , Jnal, CST_Common.STI_RUPTURE_NOUVELLE);
                                }

                                setMvtFondNumeroLot(dbContext, iteration_row["MVTF_NUME_OPER"].GetDecimalValue(), Ste.SOCI_CODE, numeroLot);
                                nbLignes++;

                                Montant = ContrePartieEncaissement(dbContext, dtEncaissement, viewModel, Ste, numeroLot
                              , iteration_row["MVTF_NUME_OPER"].GetStringValue()
                              , iteration_row["TYMO_CODE"].GetStringValue()
                              , iteration_row["COUT_GENE"].GetStringValue()
                              , "", Jnal, blBordereauEnCours);

                                if (Montant != iteration_row["MVTF_MONT"].GetDecimalValue()
                               * (iteration_row["mvtf_sens"].GetStringValue() == CST_Common.STI_CREDIT ? -1 : 1))
                                {
                                    incident = $"L'écriture du mouvement de fond {iteration_row["MVTF_NUME_OPER"].GetStringValue()} ";
                                    incident += $" ({iteration_row["TYMO_CODE"].GetStringValue()}) n'est pas équilibrée";
                                    viewModel.SetAnomalie(incident);
                                }
                            }

                            break;
                        case CST_Mouvements.STI_REV:

                            string tempRefParam4 = iteration_row["COUT_GENE"].GetStringValue();
                            Jnal = _serviceCommun.RecupJournalParBQ(listJourneaux, tempRefParam4);  // compte bancaire 
                            if (Jnal == "")
                            {
                                incident = $"Le mouvement de fond  {iteration_row["MVTF_NUME_OPER"].GetStringValue()} ";
                                incident += $" ({iteration_row["TYMO_CODE"].GetStringValue()}) ";
                                incident += " ne peut pas être comptabilisé car le journal de banque n'existe pas";
                                viewModel.SetAnomalie(incident);
                            }
                            else
                            {
                                CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                                iteration_row["MVTF_MONT"].GetDecimalValue(),
                                iteration_row["mvtf_sens"].GetStringValue(),
                                iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                                iteration_row["COUT_GENE"].GetStringValue(),
                                 "", "", "",
                                Convert.ToString(iteration_row["MVTF_LIBE_OPE1"]),
                                Convert.ToString(iteration_row["MVTF_LIBE_OPE2"]),
                                iteration_row["MVTF_NUME_OPER"].GetStringValue(),
                                iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                                iteration_row["TYMO_CODE"].GetStringValue()
                                , Jnal, CST_Common.STI_RUPTURE_NOUVELLE);

                                nbLignes++; // contrepartie : !MVTF_REV_COUT_GENE


                                CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                               iteration_row["MVTF_MONT"].GetDecimalValue(),
                               iteration_row["MVTF_REV_SENS"].GetStringValue(),
                               iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                               iteration_row["MVTF_REV_COUT_GENE"].GetStringValue()
                               , iteration_row["MVTF_REV_AUXI"].GetStringValue()
                               , "", "",
                               Convert.ToString(iteration_row["MVTF_LIBE_OPE1"]),
                               Convert.ToString(iteration_row["MVTF_LIBE_OPE2"]),
                               iteration_row["MVTF_NUME_OPER"].GetStringValue(),
                               iteration_row["MVTF_DATE_OPER"].GetDateValue(),
                               iteration_row["TYMO_CODE"].GetStringValue()
                               , Jnal, CST_Common.STI_RUPTURE_SUITE);

                                setMvtFondNumeroLot(dbContext, iteration_row["MVTF_NUME_OPER"].GetDecimalValue(), Ste.SOCI_CODE, numeroLot);
                            }

                            break;
                    }
                }
            }

            // Renseigner le nombre de MvtFonds générées
            viewModel.nbrMvtFond = nbLignes;

            #region COMPTABILISATION_ENCAISSEMENT
            // SST  : Les société sont tous un mode de comptabilisation sur Engagement et pas Encaissement
            // le bloc de code n'est jamais exécuté 
            // ---> Pour lemoment Il faut surtout pas l'intégrer dans GDM Web 
            // Sauf preuve du contraire
            //if (ModeCompta == CST_Common.STI_COMPTABILISATION_ENCAISSEMENT && !bRepriseEngagement)
            //{
            //    CreationDesFacturesEnModeEncaissement(Ste, CodeSteCompta);
            //    if (LignesFacturesGenerees != null)
            //    {
            //        LignesFacturesGenerees(nbLignesFact);
            //    }
            //}
            #endregion

            return viewModel;
        }
        /// <summary>
        /// 
        /// ContrePartieEncaissement : génére les écritures pour les affectations en contrpartie des mvtfs
        ///                           ainsi que les provisions et les factures pour les stés sur encaissement
        ///                           </summary>
        private decimal ContrePartieEncaissement(Ngdm.App.Entities.EFDbContext dbContext, DataTable dtEncaissement,
           VMBatchEcritureCompta viewModel, VMSociete Ste, decimal numeroLot, string NumMvtf,
           string TypeMvtf, string Compte, string Auxi,
          string Jnal, bool blBordereauEnCours = false)
        {
            // création des contreparties affectation
            // ainsi que des factures pour les stés sur encaissement
            decimal Montant = 0;

            string CodeSteCompta = Ste.SOCI_CODE_COMP;
            string ModeCompta = Ste.SOCI_MODE;
            bool ExPrecClos = Ste.SOCI_EXCO_PREC_CLOS.IsTrue();
            DateTime? ExDebut = new DateTime(Ste.SOCI_EXCO_COUR_DEBU.Value.Year, Ste.SOCI_EXCO_COUR_DEBU.Value.Month, 1);

            DataRow[] arrayRows = dtEncaissement.Select("MVTF_NUME_OPER='" + NumMvtf + "' AND TYMO_CODE='" + TypeMvtf + "'");
            foreach (DataRow dataRowAffectation in arrayRows)
            {
                // verifie si les champs sont renseignés
                viewModel = VerifChampAffectation(dbContext, dataRowAffectation, viewModel);
                if (viewModel.verifChampsAffectation)
                {
                    switch (Convert.ToString(dataRowAffectation["ENCA_TYPE"]))
                    {
                        case CST_Common.STI_FACT_COMMISSION:
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                            dataRowAffectation["ENCA_TTC"].GetDecimalValue(),
                            dataRowAffectation["enca_sens"].GetStringValue(),
                            dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                            dataRowAffectation["ENCA_COMP_GENE"].GetStringValue(),
                            dataRowAffectation["ENCA_COMP_AUXI"].GetStringValue(),
                            Compte, Auxi,
                            dataRowAffectation["MVTF_LIBE_OPE1"].GetStringValue(),
                            dataRowAffectation["MVTF_LIBE_OPE2"].GetStringValue(),
                            dataRowAffectation["FACT_NUME"].GetStringValue(),
                            dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                            (blBordereauEnCours) ? CST_Mouvements.STI_RDC : dataRowAffectation["TYMO_CODE"].GetStringValue(),
                            Jnal, CST_Common.STI_RUPTURE_SUITE);

                            setAffectationNumeroLot(dbContext, dataRowAffectation["ENCA_ID"].GetDecimalValue(),
                                numeroLot);

                            Montant += dataRowAffectation["ENCA_TTC"].GetDecimalValue()
                                * (dataRowAffectation["enca_sens"].GetStringValue() == CST_Common.STI_CREDIT ? 1 : -1);

                            // comptabilisation de la tva à payer 
                            if (dataRowAffectation["ENCA_TVA"].GetDecimalValue() != 0)
                            {
                                CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                                dataRowAffectation["ENCA_TVA"].GetDecimalValue(),
                                InverseSens(dataRowAffectation["enca_sens"].GetStringValue()),
                                dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                                dataRowAffectation["FACO_COMP_TVA_COLL"].GetStringValue(),
                                "", "", "",
                               dataRowAffectation["MVTF_LIBE_OPE1"].GetStringValue(),
                                "",
                                dataRowAffectation["FACT_NUME"].GetStringValue(),
                                dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                                (blBordereauEnCours) ? CST_Mouvements.STI_RDC : dataRowAffectation["TYMO_CODE"].GetStringValue(),
                                Jnal, CST_Common.STI_RUPTURE_SUITE);

                                CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                                dataRowAffectation["ENCA_TVA"].GetDecimalValue(),
                                dataRowAffectation["enca_sens"].GetStringValue(),
                                dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                                dataRowAffectation["FACO_COMP_TVA_PAYE"].GetStringValue(),
                                "", "", "",
                                dataRowAffectation["MVTF_LIBE_OPE1"].GetStringValue(),
                                "",
                                Convert.ToString(dataRowAffectation["FACT_NUME"]),
                                dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                                (blBordereauEnCours) ? CST_Mouvements.STI_RDC : dataRowAffectation["TYMO_CODE"].GetStringValue(),
                                 Jnal, CST_Common.STI_RUPTURE_SUITE);
                            }

                            break;

                        case CST_Common.STI_FACT_TALENT:
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                            dataRowAffectation["ENCA_NET"].GetDecimalValue(),
                            dataRowAffectation["enca_sens"].GetStringValue(),
                            dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                            dataRowAffectation["ENCA_COMP_GENE"].GetStringValue(),
                            dataRowAffectation["ENCA_COMP_AUXI"].GetStringValue(),
                            Compte, Auxi,
                            dataRowAffectation["MVTF_LIBE_OPE1"].GetStringValue(),
                            dataRowAffectation["MVTF_LIBE_OPE2"].GetStringValue(),
                            dataRowAffectation["MVTF_NUME_OPER"].GetStringValue(),
                            dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                            (blBordereauEnCours) ? CST_Mouvements.STI_RDC : dataRowAffectation["TYMO_CODE"].GetStringValue(),
                            Jnal, CST_Common.STI_RUPTURE_SUITE);

                            setAffectationNumeroLot(dbContext, dataRowAffectation["ENCA_ID"].GetDecimalValue(),
                            numeroLot);

                            Montant += dataRowAffectation["ENCA_NET"].GetDecimalValue()
                              * (dataRowAffectation["enca_sens"].GetStringValue() == CST_Common.STI_CREDIT ? 1 : -1);
                            break;

                        case CST_Common.STI_OD:
                            CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                            dataRowAffectation["ENCA_TTC"].GetDecimalValue(),
                            dataRowAffectation["enca_sens"].GetStringValue(),
                            dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                            dataRowAffectation["ENCA_COMP_GENE"].GetStringValue(),
                            dataRowAffectation["ENCA_COMP_AUXI"].GetStringValue(),
                            Compte, Auxi,
                            dataRowAffectation["MVTF_LIBE_OPE1"].GetStringValue(),
                            dataRowAffectation["MVTF_LIBE_OPE2"].GetStringValue(),
                            dataRowAffectation["MVTF_NUME_OPER"].GetStringValue(),
                            dataRowAffectation["MVTF_DATE_OPER"].GetDateValue(),
                            (blBordereauEnCours) ? CST_Mouvements.STI_RDC : dataRowAffectation["TYMO_CODE"].GetStringValue(),
                            Jnal, CST_Common.STI_RUPTURE_SUITE);

                            setAffectationNumeroLot(dbContext, dataRowAffectation["ENCA_ID"].GetDecimalValue(),
                            numeroLot);

                            Montant += dataRowAffectation["ENCA_TTC"].GetDecimalValue()
                            * (dataRowAffectation["enca_sens"].GetStringValue() == CST_Common.STI_CREDIT ? 1 : -1);

                            break;
                    }
                }
            }

            #region COMPTABILISATION_ENCAISSEMENT
            // SST  : ALors là c'est la meilleure :  && false
            // Ils avaient du avoir un certain moment le bloc de code actif et ils l'ont
            // désactivé de cette manière au lieu de le commenter
            // ---> Il faut surtout pas l'intégrer dans GDM Web 
            // string AuxiliaireFacture = "";
            if (ModeCompta == CST_Common.STI_COMPTABILISATION_ENCAISSEMENT && dtEncaissement.Rows.Count > 0 && false)
            {
                //foreach (DataRow iteration_row_Encaiss in dtEncaissement.Rows)
                //{
                //    // comptabilisation des factures en mode encaissement
                //    if (Convert.ToString(iteration_row_Encaiss["ENCA_TYPE"]) == CST_Common.STI_FACT_COMMISSION)
                //    {
                //        if (Convert.IsDBNull(iteration_row_Encaiss["FACO_TIER_PAYR"]))
                //        {
                //            AuxiliaireFacture = Convert.ToString(iteration_row_Encaiss["CONT_ID"]);
                //        }
                //        else
                //        {
                //            AuxiliaireFacture = Convert.ToString(iteration_row_Encaiss["FACO_TIER_PAYR"]);
                //        }
                //        Libelle = ContractantNom(AuxiliaireFacture).Substring(0, Math.Min(20, ContractantNom(AuxiliaireFacture).Length)) + " - " + AuxiliaireFacture;
                //        //Ecriture TTC
                //        CreationUneEcriture(CodeSteCompta, Convert.ToString(iteration_row_Encaiss["ENCA_TTC"]), Constantes.STI_DEBIT, Convert.ToString(iteration_row_Encaiss["FACO_DATE_EDIT"]), CpteContractant, AuxiliaireFacture, Convert.ToString(iteration_row_Encaiss["FACO_COMP_VENT"]), "", Libelle, "", Convert.ToString(iteration_row_Encaiss["FACT_NUME"]), Convert.ToString(iteration_row_Encaiss["FACO_DATE_EDIT"]), Constantes.STI_FAC, JnalFacture, Constantes.STI_RUPTURE_NOUVELLE);
                //        nbLignesFact++;
                //        //Ecriture TVA
                //        if (Convert.ToDouble(iteration_row_Encaiss["ENCA_TVA"]) != 0 && Convert.ToString(iteration_row_Encaiss["ENCA_TVA"]) != "" && !Convert.IsDBNull(iteration_row_Encaiss["ENCA_TVA"]))
                //        {
                //            CreationUneEcriture(CodeSteCompta, Convert.ToString(iteration_row_Encaiss["ENCA_TVA"]), Constantes.STI_CREDIT, Convert.ToString(iteration_row_Encaiss["FACO_DATE_EDIT"]), Convert.ToString(iteration_row_Encaiss["FACO_COMP_TVA_COLL"]), "", "", "", Libelle, "", Convert.ToString(iteration_row_Encaiss["FACT_NUME"]), Convert.ToString(iteration_row_Encaiss["FACO_DATE_EDIT"]), Constantes.STI_FAC, JnalFacture, Constantes.STI_RUPTURE_SUITE);
                //        }
                //        //Ecriture HT
                //        CreationUneEcriture(CodeSteCompta, Convert.ToString(iteration_row_Encaiss["ENCA_HT"]), Constantes.STI_CREDIT, Convert.ToString(iteration_row_Encaiss["FACO_DATE_EDIT"]), Convert.ToString(iteration_row_Encaiss["FACO_COMP_VENT"]), "", CpteContractant, AuxiliaireFacture, Libelle, "", Convert.ToString(iteration_row_Encaiss["FACT_NUME"]), Convert.ToString(iteration_row_Encaiss["FACO_DATE_EDIT"]), Constantes.STI_FAC, JnalFacture, Constantes.STI_RUPTURE_SUITE);
                //        iteration_row_Encaiss["ENCA_NUME_ECRI"] = StampJeuEcriture;
                //    }
                //}
            }
            #endregion
            return Montant;
        }

        private string InverseSens(string Sens)
        {
            if (Sens == CST_Common.STI_DEBIT)
            {
                return CST_Common.STI_CREDIT;
            }
            else if (Sens == CST_Common.STI_CREDIT)
            {
                return CST_Common.STI_DEBIT;
            }
            else
            {
                return "";
            }
        }
        private bool CreationEcritureBordereau(Ngdm.App.Entities.EFDbContext dbContext, DataTable dtBordereau,
           VMBatchEcritureCompta viewModel, List<VMJournal> listJourneaux, VMSociete Ste, decimal numeroLot, string NumBordereau, string CompteGeneral)
        {
            const string Sens = CST_Common.STI_DEBIT;
            string Jnal = "";

            bool blSigne = Ste.SOCI_MONT_SIGN.IsTrue();
            string CodeSteCompta = Ste.SOCI_CODE_COMP;
            string ModeCompta = Ste.SOCI_MODE;
            bool ExPrecClos = Ste.SOCI_EXCO_PREC_CLOS.IsTrue();
            DateTime? ExDebut = new DateTime(Ste.SOCI_EXCO_COUR_DEBU.Value.Year, Ste.SOCI_EXCO_COUR_DEBU.Value.Month, 1);

            Jnal = _serviceCommun.RecupJournalParBQ(listJourneaux, CompteGeneral); // compte bancaire

            DataRow[] arrayRows = dtBordereau.Select("BORD_ID=" + NumBordereau);
            if (arrayRows.Length != 0)
            {
                DataRow dataRowBorbereau = arrayRows[0];
                // verifie si les champs sont renseignés
                viewModel = VerifChampBordereau(dbContext, dataRowBorbereau, viewModel);
                if (viewModel.verifChampsBordereau)
                {
                    CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                        dataRowBorbereau["BORD_MONT"].GetDecimalValue(),
                    Sens, dataRowBorbereau["BORD_DATE"].GetDateValue(),
                    dataRowBorbereau["BORD_BANQ"].GetStringValue(), "",
                    "", ""
                    , $"Remise CHQ du {dataRowBorbereau["BORD_DATE"].GetDateValue()?.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}",
                    "",
                    "",
                    dataRowBorbereau["BORD_DATE"].GetDateValue(), CST_Mouvements.STI_RDC,
                    Jnal, CST_Common.STI_RUPTURE_NOUVELLE);
                    // On enregistre le  du lot sur le bordereau
                    setBordereauNumeroLot(dbContext, dataRowBorbereau["BORD_ID"].GetDecimalValue(),
                        Ste.SOCI_CODE, numeroLot);

                    return true;
                }
            }
            return false;
        }

        private bool CreationEcritureBordereau_ParMvtFond(Ngdm.App.Entities.EFDbContext dbContext, DataTable dtBordereau,
     VMBatchEcritureCompta viewModel, List<VMJournal> listJourneaux, VMSociete Ste, decimal numeroLot,
     string NumBordereau, string mvtFondNumero, decimal mvtFondMontant, DateTime? mvtFondDate, string CompteGeneral)
        {
            const string Sens = CST_Common.STI_DEBIT;
            string Jnal = "";

            bool blSigne = Ste.SOCI_MONT_SIGN.IsTrue();
            string CodeSteCompta = Ste.SOCI_CODE_COMP;
            string ModeCompta = Ste.SOCI_MODE;
            bool ExPrecClos = Ste.SOCI_EXCO_PREC_CLOS.IsTrue();
            DateTime? ExDebut = new DateTime(Ste.SOCI_EXCO_COUR_DEBU.Value.Year, Ste.SOCI_EXCO_COUR_DEBU.Value.Month, 1);

            Jnal = _serviceCommun.RecupJournalParBQ(listJourneaux, CompteGeneral); // compte bancaire

            DataRow[] arrayRows = dtBordereau.Select("BORD_ID=" + NumBordereau);
            if (arrayRows.Length != 0)
            {
                DataRow dataRowBorbereau = arrayRows[0];
                // verifie si les champs sont renseignés
                viewModel = VerifChampBordereau(dbContext, dataRowBorbereau, viewModel);
                if (viewModel.verifChampsBordereau)
                {
                    CreationUneEcriture(dbContext, numeroLot, CodeSteCompta,
                   mvtFondMontant,
                    Sens,
                    mvtFondDate,
                    dataRowBorbereau["BORD_BANQ"].GetStringValue(), "",
                    "", ""
                    , $"Remise CHQ du {dataRowBorbereau["BORD_DATE"].GetDateValue()?.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}"
                    , $"Borderau {NumBordereau}",
                    mvtFondNumero,
                    dataRowBorbereau["BORD_DATE"].GetDateValue(), CST_Mouvements.STI_RDC,
                    Jnal, CST_Common.STI_RUPTURE_NOUVELLE);
                    // On enregistre le  du lot sur le bordereau
                    setBordereauNumeroLot(dbContext, dataRowBorbereau["BORD_ID"].GetDecimalValue(),
                        Ste.SOCI_CODE, numeroLot);

                    return true;
                }
            }
            return false;
        }

        private void setBordereauNumeroLot(Ngdm.App.Entities.EFDbContext dbContext, decimal idBordereau,
            string sociCode, decimal numeroLot)
        {
            string szSQLUPDATE = $" UPDATE Bordereau SET BORD_NUME_ECRI = {numeroLot} ";
            szSQLUPDATE += $" WHERE BORD_ID = {idBordereau} AND SOCI_CODE = '{sociCode}'";
            // On met à jour le nouveau rang
            dbContext.Database.ExecuteSqlCommand(szSQLUPDATE);
        }
        private void setMvtFondNumeroLot(Ngdm.App.Entities.EFDbContext dbContext, decimal idMvtFond,
        string sociCode, decimal numeroLot)
        {
            string szSQLUPDATE = $" UPDATE Mvt_fond SET MVTF_NUME_ECRI = {numeroLot} ";
            szSQLUPDATE += $" WHERE MVTF_NUME_OPER = {idMvtFond} AND SOCI_CODE = '{sociCode}'";
            // On met à jour le nouveau rang
            dbContext.Database.ExecuteSqlCommand(szSQLUPDATE);
        }
        private void setAffectationNumeroLot(Ngdm.App.Entities.EFDbContext dbContext, decimal idEnca, decimal numeroLot)
        {
            string szSQLUPDATE = $" UPDATE Affectation SET ENCA_NUME_ECRI = {numeroLot} ";
            szSQLUPDATE += $" WHERE ENCA_ID = {idEnca}";
            // On met à jour le nouveau rang
            dbContext.Database.ExecuteSqlCommand(szSQLUPDATE);
        }
        private void setFactureCommissionNumeroLot(Ngdm.App.Entities.EFDbContext dbContext, decimal idFacture, decimal numeroLot)
        {
            string szSQLUPDATE = $" UPDATE Facture_Commission SET FACO_NUME_ECRI = {numeroLot} ";
            szSQLUPDATE += $" WHERE FACO_ID = {idFacture}";
            // On met à jour le nouveau rang
            dbContext.Database.ExecuteSqlCommand(szSQLUPDATE);
        }
        private void CreationUneEcriture(Ngdm.App.Entities.EFDbContext dbContext,
            decimal numeroLot, string CodeSteCompta, decimal Montant, string Sens, DateTime? DateCompta, string CompteGeneral,
            string CompteAuxiliaire, string ContrePartieGeneral, string ContrePartieAuxiliaire, string Libelle1,
            string Libelle2, string NumDoc, DateTime? DateDoc, string TypeDoc, string Jnal, string CodeRupture)
        {

            // Ne jamais générer des écritures à zéro
            if (Montant == 0)
            {
                return;
            }
            string strSQL = " INSERT INTO[dbo].[Ecriture]";
            strSQL += "   ( ";
            strSQL += "   [ECRI_JNAL]         ";
            strSQL += "  ,[ECRI_STE]          ";
            strSQL += "  ,[ECRI_MONT]         ";
            strSQL += "  ,[ECRI_SENS]";
            strSQL += "  ,[ECRI_DATE_CPTA]    ";
            strSQL += "  ,[ECRI_CPTE_GENE]    ";
            strSQL += "  ,[ECRI_CPTE_AUXI]    ";
            strSQL += "  ,[ECRI_CTPT_GENE]    ";
            strSQL += "  ,[ECRI_CTPT_AUXI]    ";
            strSQL += "  ,[ECRI_LIB1]         ";
            strSQL += "  ,[ECRI_LIB2]         ";
            strSQL += "  ,[ECRI_NUME_DOCU]    ";
            strSQL += "  ,[ECRI_DATE_DOCU]    ";
            strSQL += "  ,[ECRI_TYPE_DOCU]    ";
            strSQL += "  ,[ECRI_EXPT]         ";
            strSQL += "  ,[ECRI_NUME_ECRI]    ";
            strSQL += "  ,[ECRI_CODE_RUPT])   ";
            strSQL += "  VALUES ( ";
            strSQL += "  " + Jnal.ToSqlValue();
            strSQL += " , " + CodeSteCompta.ToSqlValue();
            strSQL += " , " + Montant.ToSqlDecimal();
            strSQL += " , " + Sens.ToSqlValue();
            strSQL += " , '" + DateCompta.ToSqlDate() + "' ";
            strSQL += " , " + CompteGeneral.ToSqlValue();
            strSQL += " , " + CompteAuxiliaire.ToSqlValue();
            strSQL += " , " + ContrePartieGeneral.ToSqlValue();
            strSQL += " , " + ContrePartieAuxiliaire.ToSqlValue();
            strSQL += " , " + Libelle1.ToSqlValue();
            strSQL += " , " + Libelle2.ToSqlValue();
            strSQL += " , " + NumDoc.ToSqlValue();
            strSQL += " , '" + DateDoc.ToSqlDate() + "' ";
            strSQL += " , " + TypeDoc.ToSqlValue();
            strSQL += " , NULL";
            strSQL += " , " + numeroLot.ToSqlDecimal();
            strSQL += " , " + CodeRupture.ToSqlValue();
            strSQL += "  ) ";

            dbContext.Database.ExecuteSqlCommand(strSQL);
        }
        private string IncidentFacture(Ngdm.App.Entities.EFDbContext dbContext, string NumFact, string NomChamp)
        {
            // log : le facture ne peut pas être comptabilisée
            string incident = $"La facture {NumFact.GetStringValue()} ne peut pas être comptabilisée car la zone '{NomChamp}' est manquante";
            _serviceIncident.AddIncident(dbContext, CurrentSociete.SOCI_CODE, incident);
            return incident;
        }
        private string IncidentMvtFond(Ngdm.App.Entities.EFDbContext dbContext, string NumMvtf, string TypeMvtf, string NomChamp)
        {
            // log : le facture ne peut pas être comptabilisée
            string incident = $"Le mvt de fonds {NumMvtf.GetStringValue()} ({TypeMvtf.GetStringValue()}) ne peut pas être comptabilisée car la zone '{NomChamp}' est manquante";
            _serviceIncident.AddIncident(dbContext, CurrentSociete.SOCI_CODE, incident);
            return incident;
        }
        private VMBatchEcritureCompta VerifChampFacture(Ngdm.App.Entities.EFDbContext dbContext, DataRow dtFactureRow, VMBatchEcritureCompta viewModel)
        {
            viewModel.verifChampsFacture = true;

            if (Convert.IsDBNull(dtFactureRow["FACO_DATE_EDIT"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtFactureRow["FACO_NUME"].GetStringValue(), "Date facture"));
                viewModel.verifChampsFacture = false;
            }

            if (Convert.IsDBNull(dtFactureRow["CONT_ID"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtFactureRow["FACO_NUME"].GetStringValue(), "Compte contractant"));
                viewModel.verifChampsFacture = false;
            }

            if (Convert.IsDBNull(dtFactureRow["FACO_REFE"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtFactureRow["FACO_NUME"].GetStringValue(), "Référence facture"));
                viewModel.verifChampsFacture = false;
            }

            if (Convert.IsDBNull(dtFactureRow["FACO_MONT_TTC"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtFactureRow["FACO_NUME"].GetStringValue(), "Montant TTC"));
                viewModel.verifChampsFacture = false;
            }

            if (Convert.IsDBNull(dtFactureRow["FACO_MONT_TVA"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtFactureRow["FACO_NUME"].GetStringValue(), "Montant TVA"));
                viewModel.verifChampsFacture = false;
            }

            if (Convert.IsDBNull(dtFactureRow["FACO_MONT_HT"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtFactureRow["FACO_NUME"].GetStringValue(), "Montant HT"));
                viewModel.verifChampsFacture = false;
            }

            if (Convert.IsDBNull(dtFactureRow["FACO_COMP_TVA_COLL"]) && Convert.ToDouble(dtFactureRow["FACO_MONT_TVA"]) != 0)
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtFactureRow["FACO_NUME"].GetStringValue(), "Compte TVA collectée"));
                viewModel.verifChampsFacture = false;
            }

            if (Convert.IsDBNull(dtFactureRow["FACO_COMP_VENT"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtFactureRow["FACO_NUME"].GetStringValue(), "Compte de vente"));
                viewModel.verifChampsFacture = false;
            }

            return viewModel;
        }
        private VMBatchEcritureCompta VerifChampMvtf(Ngdm.App.Entities.EFDbContext dbContext, DataRow dtMvtFondRow, VMBatchEcritureCompta viewModel)
        {
            viewModel.verifChampsMvtfond = true;

            if (Convert.IsDBNull(dtMvtFondRow["MVTF_MONT"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtMvtFondRow["MVTF_NUME_OPER"].GetStringValue(),
                    dtMvtFondRow["TYMO_CODE"].GetStringValue(), "Montant"));
                viewModel.verifChampsMvtfond = false;
            }
            if (Convert.IsDBNull(dtMvtFondRow["MVTF_DATE_OPER"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtMvtFondRow["MVTF_NUME_OPER"].GetStringValue(),
                    dtMvtFondRow["TYMO_CODE"].GetStringValue(), "Date mvt de fonds"));
                viewModel.verifChampsMvtfond = false;
            }
            if (Convert.IsDBNull(dtMvtFondRow["MVTF_LIBE_OPE1"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtMvtFondRow["MVTF_NUME_OPER"].GetStringValue(),
                    dtMvtFondRow["TYMO_CODE"].GetStringValue(), "Libellé 1"));
                viewModel.verifChampsMvtfond = false;
            }
            if (Convert.IsDBNull(dtMvtFondRow["MVTF_LIBE_OPE2"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtMvtFondRow["MVTF_NUME_OPER"].GetStringValue(),
                    dtMvtFondRow["TYMO_CODE"].GetStringValue(), "Libellé 2"));
                viewModel.verifChampsMvtfond = false;
            }
            if (Convert.IsDBNull(dtMvtFondRow["MVTF_NUME_OPER"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, "",
                    dtMvtFondRow["TYMO_CODE"].GetStringValue(), "N° mvt de fonds"));
                viewModel.verifChampsMvtfond = false;
            }
            if (Convert.IsDBNull(dtMvtFondRow["TYMO_CODE"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, "",
                    dtMvtFondRow["TYMO_CODE"].GetStringValue(), "Type mvt de fonds"));
                viewModel.verifChampsMvtfond = false;
            }
            if (Convert.IsDBNull(dtMvtFondRow["COUT_GENE"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, "",
                    dtMvtFondRow["TYMO_CODE"].GetStringValue(), "Compte général"));
                viewModel.verifChampsMvtfond = false;
            }

            return viewModel;
        }
        private VMBatchEcritureCompta VerifChampBordereau(Ngdm.App.Entities.EFDbContext dbContext, DataRow dtBordereauRow, VMBatchEcritureCompta viewModel)
        {
            viewModel.verifChampsBordereau = true;

            if (Convert.IsDBNull(dtBordereauRow["BORD_DATE"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtBordereauRow["FACO_NUME"].GetStringValue(), "Date"));
                viewModel.verifChampsBordereau = false;
            }
            if (Convert.IsDBNull(dtBordereauRow["BORD_BANQ"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtBordereauRow["FACO_NUME"].GetStringValue(), "Compte banque"));
                viewModel.verifChampsBordereau = false;
            }
            if (Convert.IsDBNull(dtBordereauRow["BORD_MONT"]))
            {
                viewModel.SetAnomalie(IncidentFacture(dbContext, dtBordereauRow["FACO_NUME"].GetStringValue(), "Montant"));
                viewModel.verifChampsBordereau = false;
            }

            return viewModel;
        }
        private VMBatchEcritureCompta VerifChampAffectation(Ngdm.App.Entities.EFDbContext dbContext, DataRow dtAffectationRow, VMBatchEcritureCompta viewModel)
        {
            viewModel.verifChampsAffectation = true;

            if (Convert.IsDBNull(dtAffectationRow["enca_sens"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtAffectationRow["MVTF_NUME_OPER"].GetStringValue(),
                  dtAffectationRow["TYMO_CODE"].GetStringValue(), "Sens affectation"));
                viewModel.verifChampsAffectation = false;
            }
            if (Convert.IsDBNull(dtAffectationRow["ENCA_COMP_GENE"]))
            {
                viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtAffectationRow["MVTF_NUME_OPER"].GetStringValue(),
                  dtAffectationRow["TYMO_CODE"].GetStringValue(), "Compte général affectation"));
                viewModel.verifChampsAffectation = false;
            }

            switch (dtAffectationRow["ENCA_TYPE"].GetStringValue())
            {
                case CST_Common.STI_FACT_COMMISSION:

                    if (Convert.IsDBNull(dtAffectationRow["ENCA_TTC"]))
                    {
                        viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtAffectationRow["MVTF_NUME_OPER"].GetStringValue(),
                          dtAffectationRow["TYMO_CODE"].GetStringValue(), "TTC affectation"));
                        viewModel.verifChampsAffectation = false;
                    }

                    if (Convert.IsDBNull(dtAffectationRow["FACT_NUME"]))
                    {
                        viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtAffectationRow["MVTF_NUME_OPER"].GetStringValue(),
                          dtAffectationRow["TYMO_CODE"].GetStringValue(), "Facture affectation"));
                        viewModel.verifChampsAffectation = false;
                    }

                    if (dtAffectationRow["ENCA_TVA"].GetDecimalValue() != 0 && Convert.IsDBNull(dtAffectationRow["FACO_COMP_TVA_COLL"]))
                    {
                        viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtAffectationRow["MVTF_NUME_OPER"].GetStringValue(),
                         dtAffectationRow["TYMO_CODE"].GetStringValue(), "compte tva collecté"));
                        viewModel.verifChampsAffectation = false;
                    }
                    break;

                case CST_Common.STI_FACT_TALENT:
                    if (Convert.IsDBNull(dtAffectationRow["ENCA_NET"]))
                    {
                        viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtAffectationRow["MVTF_NUME_OPER"].GetStringValue(),
                        dtAffectationRow["TYMO_CODE"].GetStringValue(), "Net affectation"));
                        viewModel.verifChampsAffectation = false;
                    }

                    break;

                case CST_Common.STI_OD:
                    if (Convert.IsDBNull(dtAffectationRow["ENCA_TTC"]))
                    {
                        viewModel.SetAnomalie(IncidentMvtFond(dbContext, dtAffectationRow["MVTF_NUME_OPER"].GetStringValue(),
                        dtAffectationRow["TYMO_CODE"].GetStringValue(), "TTC affectation"));
                        viewModel.verifChampsAffectation = false;
                    }
                    break;
            }

            return viewModel;
        }
        private VMBatchEcritureCompta OuvreTableEcriture(VMSociete Ste, VMBatchEcritureCompta viewModel, ref DataTable dtEcritures)
        {
            // recherche des comptes
            viewModel.JnalFacture = _serviceCommun.RecupJournalParType(Ste.SOCI_CODE, CST_Common.STI_JOURNAL_FACTURE_AVOIR);
            if (viewModel.JnalFacture == "")
            {
                viewModel.SetAnomalie("Le journal des factures est absent");
                return viewModel;
            }
            viewModel.JnalOD = _serviceCommun.RecupJournalParType(Ste.SOCI_CODE, CST_Common.STI_JOURNAL_OD);
            if (viewModel.JnalOD == "")
            {
                viewModel.SetAnomalie("Le journal des opérations diverses est absent");
                return viewModel;
            }

            viewModel.CpteContractant = _serviceCommun.RecupCompteParType(Ste.SOCI_CODE, CST_Comptes.STI_CCO);
            if (viewModel.CpteContractant == "")
            {
                viewModel.SetAnomalie("Le compte collectif contractant est absent");
                return viewModel;
            }

            viewModel.CompteAttente = _serviceCommun.RecupCompteParType(Ste.SOCI_CODE, CST_Comptes.STI_ATT);
            if (viewModel.CompteAttente == "")
            {
                viewModel.SetAnomalie("Le compte d'attente est absent");
                return viewModel;
            }

            // si mode engagement, on vérifie que les journaux et comptes correspondants sont renseignés
            if (Ste.SOCI_MODE == CST_Common.STI_COMPTABILISATION_ENGAGEMENT)
            {
                viewModel.JnalProv = _serviceCommun.RecupJournalParType(Ste.SOCI_CODE, CST_Common.STI_JOURNAL_PROVISION);
                if (viewModel.JnalProv == "")
                {
                    viewModel.SetAnomalie("Le journal des provisions est absent");
                    return viewModel;
                }

                viewModel.CompteTVAFactAEtablir = _serviceCommun.RecupCompteParType(Ste.SOCI_CODE, CST_Comptes.STI_TVA);
                if (viewModel.CompteTVAFactAEtablir == "")
                {
                    viewModel.SetAnomalie("Le compte TVA / avoir ou facture à établir est absent");
                    return viewModel;
                }

                viewModel.CompteFactureAEtablir = _serviceCommun.RecupCompteParType(Ste.SOCI_CODE, CST_Comptes.STI_PFA);
                if (viewModel.CompteFactureAEtablir == "")
                {
                    viewModel.SetAnomalie("Le compte client facture à établir est absent");
                    return viewModel;
                }

                viewModel.CompteAvoirAEtablir = _serviceCommun.RecupCompteParType(Ste.SOCI_CODE, CST_Comptes.STI_PAV);
                if (viewModel.CompteAvoirAEtablir == "")
                {
                    viewModel.SetAnomalie("Le compte client avoir à établir est absent");
                    return viewModel;
                }
            }

            // ouverture de la table permettant de stocker les écritures comptables
            // vérification de l'existance des comptes et journaux
            dtEcritures = new DataTable();
            string strSQL = "";
            strSQL = "SELECT * FROM Ecriture ";
            strSQL += $" WHERE ISNULL(ECRI_EXPT, '') != '" + CST_Common.STI_OUI + "'";
            SqlDataAdapter adap = new SqlDataAdapter(strSQL, gdmSqlConnection);
            adap.Fill(dtEcritures);

            return viewModel;
        }

        private DataTable ListLotEcritures(decimal numeroLot)
        {
            // ouverture de la table permettant de stocker les écritures comptables
            // vérification de l'existance des comptes et journaux
            DataTable dtEcritures = new DataTable();
            string strSQL = "";
            strSQL = "SELECT * FROM Ecriture ";
            strSQL += $" WHERE ECRI_NUME_ECRI =  {numeroLot} ";
            // strSQL += $" ORDER BY ECRI_DATE_DOCU ASC ";

            SqlDataAdapter adap = new SqlDataAdapter(strSQL, gdmSqlConnection);
            adap.Fill(dtEcritures);
            return dtEcritures;
        }


        public void PurgeTableEcriture(string sociCode)
        {
            // efface la table écriture pour la société en cours
            SqlCommand TempCommand = null;
            TempCommand = gdmSqlConnection.CreateCommand();
            TempCommand.CommandText = " DELETE FROM Ecriture WHERE ECRI_STE='" + sociCode + "'";
            TempCommand.ExecuteNonQuery();
        }


        private string _enteteCSV
        {
            get
            {
                string strEcriture = "";
                strEcriture = strEcriture + "Societe" + ";";
                strEcriture = strEcriture + "Journal" + ";";
                strEcriture = strEcriture + "Date ecriture" + ";";// date comptable
                strEcriture = strEcriture + "NUME_DOCU" + ";";
                strEcriture = strEcriture + "CPTE_GENE" + ";";
                strEcriture = strEcriture + "CPTE_AUXI" + ";";
                strEcriture = strEcriture + "Libellé 1" + ";";
                strEcriture = strEcriture + "SENS" + ";";
                strEcriture = strEcriture + "Débit" + ";";
                strEcriture = strEcriture + "Crédit" + ";";
                strEcriture = strEcriture + "Operateur" + ";";
                strEcriture = strEcriture + "TYPE_DOCU" + ";";
                strEcriture = strEcriture + "LIB2" + ";";
                strEcriture = strEcriture + "cible (T: Talent, C: Contracatant, A: Ayant droit)" + ";"; // SST : 06/02/203 manque parenthese fermante dans vb6
                strEcriture = strEcriture + "ID" + ";";
                strEcriture = strEcriture + "Nom" + ";";
                strEcriture = strEcriture + "Prénom";
                return strEcriture;
            }

        }

        public VMEcritureComptaCibleOp _getComptaCibleOp(string sociCode, string typeCompteGene, string compteAuxi)
        {
            VMEcritureComptaCibleOp item = new VMEcritureComptaCibleOp();
            string motCle = "";

            List<VMCompte_utilisable> listTypeCompte = _serviceCommun.RecupAllTypeDeCompte(sociCode);
            VMCompte_utilisable vmTypeCompte = listTypeCompte.FirstOrDefault(t => t.COUT_GENE == typeCompteGene);

            switch (vmTypeCompte?.TYCO_CODE)
            {
                case CST_Comptes.STI_CCO:  // contractant 
                    //MCA 28/09/2017 : voir avec sst 
                    item.Intitule = _serviceContractant.ContractantNom(compteAuxi.GetDecimalValue(), ref motCle);
                    item.Nom = item.Intitule;
                    item.MotCle = motCle.CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " ");
                    item.CibleOp = "C";
                    item.bCreer = true;
                    break;
                case CST_Comptes.STI_CTA:  // talent 
                    ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
                    VMTalent talent = serviceTalent.GetTalentBaseInfo(compteAuxi.GetDecimalValue());
                    item.Intitule = (talent.TALE_PSEU_NOM + " " + talent.TALE_PSEU_PREN).Substring(0, Math.Min(26, (talent.TALE_PSEU_NOM + " " + talent.TALE_PSEU_PREN).Length))
                            .CompleteSaisie(26, ConstantesCoteCompletion.cocDroite, " ");
                    item.Nom = talent.TALE_PSEU_NOM.Substring(0, Math.Min(26, (talent.TALE_PSEU_NOM).Length));
                    item.Prenom = talent.TALE_PSEU_PREN.Substring(0, Math.Min(26, (talent.TALE_PSEU_PREN).Length));
                    item.MotCle = talent.TALE_CODE.CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " ");
                    item.CibleOp = "T";
                    item.bCreer = true;
                    break;
                case CST_Comptes.STI_CCA:  // ayant droit 
                    ServiceAyantDroit serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
                    VMAyant_droit ayantDroit = serviceAyantDroit.GetAyantDroit(compteAuxi.GetDecimalValue());
                    item.Intitule = (ayantDroit.AYAN_NOM + " " + ayantDroit.AYAN_PREN).Substring(0, Math.Min(26, (ayantDroit.AYAN_NOM + " " + ayantDroit.AYAN_PREN).Length))
                        .CompleteSaisie(26, ConstantesCoteCompletion.cocDroite, " ");
                    item.MotCle = ayantDroit.AYAN_MOT_CLE.CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " ");
                    item.CibleOp = "A";
                    item.bCreer = true;
                    break;

                default:
                    item.bCreer = false;
                    break;

            }
            return item;
        }
        public VMBatchEcritureCompta ComptabilisationCSV(VMBatchEcritureCompta viewModel)
        {
            //NBA fiche N°2001 et 2002 Christian le 04/10/2018
            string oldNumeDocu = "";
            string oldLib2 = "";
            string Lib2 = "";
            try
            {

                // prise de verrou
                // recherche des éléments à comptabiliser
                // création des écritures
                // on vérifie si on peut obtenir un verrou exclusif afin de bloquer la chaine comptable
                if (_serviceCommun.GetBatchMutexStatus(CST_Common.STI_BATCH_COMPTA) ||
                    _serviceCommun.GetBatchMutexStatus(CST_Common.STI_RES_ECRITURE))
                {
                    viewModel.SetAnomalie("Impossible de valider les écritures comptables pour le moment." + Environment.NewLine + "Un autre utilisateur a déjà lancée cette transaction.");
                    return viewModel;
                }

                // lockProcess = true --> on obtient un verrou exclusif afin de bloquer la chaine comptable
                ChaineComptable_Lock(true);

                //viewModel = ValidationDesEcritures(CurrentSociete, viewModel);
                //if (viewModel.hasError == true)
                //{
                //    // lockProcess = false --> on libère le verrou exclusif qui a été posé pour bloquer la chaine comptable
                //    ChaineComptable_Lock(false);
                //    return viewModel;
                //}
                // Builder principal du flux à écrire
                StringBuilder sbEcriture = new StringBuilder(_enteteCSV);

                // ouverture de la table permettant de stocker les écritures comptables
                DataTable dtEcritures = ListLotEcritures(viewModel.numeroLot);

                // Séparateur des colonnes dans le ficher .csv à générer, exemple : Tabulatipn "\t" ou ";"
                // Par défaut, on prend le séparateur dans le fichier web.config
                string separator = ConfigurationManager.AppSettings["ComptaCsvSeparator"];

                VMEcritureComptaCibleOp ecritureComptaCibleOp = new VMEcritureComptaCibleOp();

                // création des écritures au format CSV
                foreach (DataRow dataRowEcr in dtEcritures.Rows)
                {

                    var itemCibleOp = _getComptaCibleOp(viewModel.sociCode, dataRowEcr["ECRI_CPTE_GENE"].GetStringValue(), dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue());
                    if (itemCibleOp.bCreer)
                    {
                        ecritureComptaCibleOp = itemCibleOp;
                    }

                    sbEcriture.AppendLine(""); // Nouvelle ligne

                    sbEcriture.Append(" " + dataRowEcr["ECRI_STE"].GetStringValue() + separator);
                    sbEcriture.Append(dataRowEcr["ECRI_JNAL"].GetStringValue() + separator);
                    sbEcriture.Append(dataRowEcr["ECRI_DATE_CPTA"].FormatComptaDateValue("yyyyMMdd") + separator); // date comptable
                    sbEcriture.Append(dataRowEcr["ECRI_NUME_DOCU"].GetStringValue().Substring(Math.Max(dataRowEcr["ECRI_NUME_DOCU"].GetStringValue().Length - 10, 0)) + separator);
                    string cptGene = dataRowEcr["ECRI_CPTE_GENE"].GetStringValue();
                    if (cptGene == "411" || cptGene == "460" || cptGene == "461")
                    {
                        cptGene = cptGene + "000";
                    }
                    sbEcriture.Append(cptGene + separator);
                    //NBA Comptabilisation des provisions
                    if (cptGene != "418100" && cptGene != "419800")
                    {
                        sbEcriture.Append(dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue() + separator);
                    }
                    else
                    {
                        sbEcriture.Append(separator);
                    }

                    if (oldNumeDocu == dataRowEcr["ECRI_NUME_DOCU"].GetStringValue())
                    {
                        if (string.IsNullOrEmpty(dataRowEcr["ECRI_LIB2"].GetStringValue()))
                        {
                            Lib2 = oldLib2;
                        }
                    }
                    else
                    {
                        oldLib2 = "";
                    }

                    if (string.IsNullOrEmpty(dataRowEcr["ECRI_LIB2"].GetStringValue()))
                        sbEcriture.Append(dataRowEcr["ECRI_LIB1"].GetStringValue() + " " + Lib2 + separator);
                    else
                        sbEcriture.Append(dataRowEcr["ECRI_LIB1"].GetStringValue() + " " + dataRowEcr["ECRI_LIB2"].GetStringValue() + separator);

                    sbEcriture.Append(dataRowEcr["ECRI_SENS"].GetStringValue() + separator);
                    // Nouvelle version il faut deux colonne débit et crédit si positif d = montant et credit =0.00 si negatif d = 0.00 et credit = montant
                    string mask = "";
                    mask = "###########0.00";
                    decimal amount = Math.Abs(dataRowEcr["ECRI_MONT"].GetDecimalValue());
                    string strAmount = "";


                    if (dataRowEcr["ECRI_SENS"].GetStringValue() == CST_Common.STI_DEBIT)
                    {
                        strAmount = strAmount + string.Format("{0:###########0.00}", amount) + separator;
                        strAmount = strAmount + "0,00" + separator;
                    }
                    else
                    {
                        strAmount = strAmount + "0,00" + separator;
                        strAmount = strAmount + string.Format("{0:###########0.00}", amount) + separator;
                    }
                    sbEcriture.Append(strAmount);

                    sbEcriture.Append(CurrentUser.UserLogin + separator);
                    sbEcriture.Append(dataRowEcr["ECRI_TYPE_DOCU"].GetStringValue() + separator);
                    sbEcriture.Append(dataRowEcr["ECRI_LIB2"].GetStringValue() + separator);
                    sbEcriture.Append(ecritureComptaCibleOp.CibleOp.GetStringValue() + separator);
                    sbEcriture.Append(dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue() + separator);
                    sbEcriture.Append(ecritureComptaCibleOp.Nom.GetStringValue() + separator);
                    sbEcriture.Append(ecritureComptaCibleOp.Prenom.GetStringValue());

                    if (!string.IsNullOrEmpty(dataRowEcr["ECRI_LIB2"].GetStringValue()))
                    {
                        oldLib2 = dataRowEcr["ECRI_LIB2"].GetStringValue();
                    }

                    oldNumeDocu = dataRowEcr["ECRI_NUME_DOCU"].GetStringValue();

                }
                // Dossier des import csv sur le serveur ne doit pas être exposé sur HTTP
                string comptaCsvFolder = @ConfigurationManager.AppSettings["ComptaCsvFolder"];

                if (Directory.Exists(@comptaCsvFolder) == false)
                {
                    Directory.CreateDirectory(comptaCsvFolder);
                }
                // Chemin compet du fichier csv des écritures comptables à générer sur le serveur
                // Dans le viewModel, on ne garde que le nom du fichier 
                // on va proposer en download depuis l'interface GDM
                
                // SST : 23/03/2023
                // comme convenu, pour t'informer que le fichier compta doit avoir le nom ecritures.csv
                viewModel.csvFileName = "ecritures.csv";

                string fullLocalCsvFilePath = Path.Combine(comptaCsvFolder, viewModel.csvFileName);
                
                string resultEcriture = sbEcriture.ToString();
                byte[] data = Encoding.UTF8.GetBytes(resultEcriture);
                using (FileStream stream = new FileStream(fullLocalCsvFilePath, FileMode.Create))
                {
                    using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8))
                    {
                        // SST : 23/03/2023
                        // Retour NBA  1er ligne des libellé doit avoir les titres suivant avec accent mais dans le bon format
                        // https://powerusers.microsoft.com/t5/Building-Flows/Create-a-csv-file-that-uses-UTF-8-character-encoding/td-p/559864
                        // The solution is to add 3 BOM characters in front of the .csv file content before saving it.
                        writer.Write(Encoding.UTF8.GetPreamble());
                        writer.Write(Encoding.UTF8.GetPreamble());
                        writer.Write(Encoding.UTF8.GetPreamble());
                        writer.Write(data);
                    }
                }



                // lockProcess = false --> on libère le verrou exclusif qui a été posé pour bloquer la chaine comptable
                ChaineComptable_Lock(false);

                // SST : 15/03/2023
                // Est ce qu'on copie le fichier sur des chemins UNC
                bool CsvFolderAllowCopyToUnc = ConfigurationManager.AppSettings["CsvFolderAllowCopyToUnc"].IsTrue();

                string comptaCsvFolderCopyUnc = ConfigurationManager.AppSettings["ComptaListeEcrituresFolder"];
                if (CsvFolderAllowCopyToUnc)
                {
                    LoggerTech.InfoFormat("CsvFolderAllowCopyToUnc = {0}", CsvFolderAllowCopyToUnc);
                    LoggerTech.InfoFormat("CurrentUser.UserLogin = {0}", CurrentUser.UserLogin);
                    if (CurrentUser.UserLogin == "STI")
#if DEBUG

                        comptaCsvFolderCopyUnc = @"\\DESKTOP-I1AGU18\Shared\SST"; // Poste de christine vma139
#else
                        comptaCsvFolderCopyUnc = @"\\192.44.1.124\EBP\NBA TEST"; // Poste de christine vma139
#endif
                    //else 
                    //    comptaCsvFolderCopyUnc = @"\\Artmediappli\ebp\GDM_POURIMPORT"; // Poste de christine vma139


                    LoggerTech.InfoFormat("comptaCsvFolderCopyUnc = \"{0}\"", comptaCsvFolderCopyUnc);
                    if (!string.IsNullOrEmpty(comptaCsvFolderCopyUnc))
                    {
                        string copyNetworkPath = Path.Combine(comptaCsvFolderCopyUnc, viewModel.csvFileName);
                        LoggerTech.InfoFormat("copyPath = \"{0}\"", copyNetworkPath);
                        try
                        {

                                  string ComptaUserAccess = ConfigurationManager.AppSettings["ComptaUserAccess"];
                            string ComptaPwdAccess = ConfigurationManager.AppSettings["ComptaPwdAccess"];
                             bool success = NetworkAccess.CopyFileToNetworkFolder(comptaCsvFolderCopyUnc, ComptaUserAccess, ComptaPwdAccess, fullLocalCsvFilePath);
                            if (success)
                            {
                                if (File.Exists(fullLocalCsvFilePath))
                                    File.Delete(fullLocalCsvFilePath);
                                    Console.WriteLine("Fichier copié avec succès.");
                                LoggerTech.InfoFormat("Copy successfull \"{0}\" to  \"{1}\"", fullLocalCsvFilePath, copyNetworkPath);
                            }
                            else
                            {
                                Console.WriteLine("Échec de la copie du fichier.");
                            }
                      
                        //        if (File.Exists(copyNetworkPath))
                        //            File.Delete(copyNetworkPath);
                        //        File.Copy(fullLocalCsvFilePath, copyNetworkPath);
                        //        if (File.Exists(fullLocalCsvFilePath))
                        //            File.Delete(fullLocalCsvFilePath);
                        //        LoggerTech.InfoFormat("Copy successfull \"{0}\" to  \"{1}\"", fullLocalCsvFilePath, copyNetworkPath);
                        
                        }
                        catch (Exception exFs)
                        {
                            LoggerTech.ErrorFormat("Copy error \"{0}\" to  \"{1}\"", fullLocalCsvFilePath, comptaCsvFolderCopyUnc);
                            LoggerTech.Error(exFs);
                        }

                    }

                }

                return viewModel;
            }
            catch (System.Exception ex)
            {
                viewModel.SetAnomalie($"Error : {ex.Message}");

                // lockProcess = false --> on libère le verrou exclusif qui a été posé pour bloquer la chaine comptable
                ChaineComptable_Lock(false);

                return viewModel;
            }
        }


        /// <summary>
        /// AnnulationLot : permet d'annuler dans le système le Stamp d'un lot de comptabilisation
        ///                          Les écritures seront de nouveaux générées lors du prochain traitement.</summary>
        /// <param name="numLot"></param>
        /// <param name="nbLignes"></param>
        /// <returns></returns>
        public int AnnulationLot(decimal numLot)
        {
            // prend le numéro de lot à annuler
            // met à null les Stamps (s'ils correspondent à la société en cours)
            // les écritures seront de nouveau générées lors de la prochaine comptabilisation

            int nbLignes = 0;

            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                using (DbContextTransaction dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string strSQL = " UPDATE Facture_Commission SET FACO_NUME_ECRI=Null,FACO_COMP='N' ";
                        strSQL += " WHERE FACO_NUME_ECRI=" + numLot.ToString();
                        strSQL += " AND SOCI_CODE='" + CurrentSociete.SOCI_CODE + "'";
                        nbLignes += _context.Database.ExecuteSqlCommand(strSQL);

                        strSQL = " UPDATE Mvt_FOND SET MVTF_NUME_ECRI=Null,MVTF_ETAT_CPTA='N' ";
                        strSQL += " WHERE MVTF_NUME_ECRI=" + numLot.ToString();
                        strSQL += " AND SOCI_CODE='" + CurrentSociete.SOCI_CODE + "'";
                        nbLignes += _context.Database.ExecuteSqlCommand(strSQL);

                        strSQL = " UPDATE Affectation SET ENCA_NUME_ECRI=Null,ENCA_COMP='N' ";
                        strSQL += " WHERE ENCA_NUME_ECRI=" + numLot.ToString();
                        strSQL += " AND SOCI_CODE='" + CurrentSociete.SOCI_CODE + "'";
                        nbLignes += _context.Database.ExecuteSqlCommand(strSQL);

                        strSQL = " UPDATE Bordereau SET BORD_NUME_ECRI=Null,BORD_ETAT_COMP='N',BORD_ETAT_COMP_DATE=Null ";
                        strSQL += " WHERE BORD_NUME_ECRI=" + numLot.ToString();
                        strSQL += " AND SOCI_CODE='" + CurrentSociete.SOCI_CODE + "'";
                        nbLignes += _context.Database.ExecuteSqlCommand(strSQL);


                        dbContextTransaction.Commit();
                        return nbLignes;
                    }
                    catch
                    {
                        dbContextTransaction.Rollback();
                        return -1;
                    }
                }
            }

        }
        public VMBatchEcritureCompta ValidationDesEcritures(VMSociete Ste, VMBatchEcritureCompta viewModel)
        {
            using (Ngdm.App.Entities.EFDbContext _context = new Ngdm.App.Entities.EFDbContext())
            {
                using (DbContextTransaction dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // factures
                        if (Ste.SOCI_MODE == CST_Common.STI_COMPTABILISATION_ENGAGEMENT)
                        { // uniquement VMA
                            string strSQLFact = " UPDATE Facture_Commission  ";
                            strSQLFact += $" SET FACO_COMP = '{CST_Common.STI_OUI}' ";
                            strSQLFact += $" WHERE FACO_NUME_ECRI = '{viewModel.numeroLot}' ";
                            _context.Database.ExecuteSqlCommand(strSQLFact);
                        }

                        // mvts de fonds
                        string strSQL = " UPDATE Mvt_fond  ";
                        strSQL += $" SET MVTF_ETAT_CPTA = '{CST_Common.STI_OUI}', ";
                        strSQL += $"  MVTF_ETAT_CPTA_DATE = '{DateTime.Today.ToSqlDate()}' ";
                        strSQL += $" WHERE MVTF_NUME_ECRI = '{viewModel.numeroLot}' ";
                        _context.Database.ExecuteSqlCommand(strSQL);

                        // affectations
                        // SP le 16/01/2002
                        // Suppression de la maj par le recordset car sur updatebatch les FACT_NUME à NULL passe à ''
                        // remplacement par une requète SQL pour la mise à jour
                        strSQL = " UPDATE Affectation  ";
                        strSQL += $" SET ENCA_COMP = '{CST_Common.STI_OUI}' ";
                        strSQL += $" WHERE ENCA_NUME_ECRI = '{viewModel.numeroLot}' ";
                        _context.Database.ExecuteSqlCommand(strSQL);

                        // table écritures
                        strSQL = " UPDATE ECRITURE  ";
                        strSQL += $" SET ECRI_EXPT = '{CST_Common.STI_OUI}' ";
                        strSQL += $" WHERE ECRI_NUME_ECRI = '{viewModel.numeroLot}' ";
                        _context.Database.ExecuteSqlCommand(strSQL);

                        // table bordereau
                        strSQL = " UPDATE Bordereau  ";
                        strSQL += $" SET BORD_ETAT_COMP = '{CST_Common.STI_OUI}', ";
                        strSQL += $"  BORD_ETAT_COMP_DATE = '{DateTime.Today.ToSqlDate()}' ";
                        strSQL += $" WHERE BORD_NUME_ECRI = '{viewModel.numeroLot}' ";
                        _context.Database.ExecuteSqlCommand(strSQL);

                        // SP le 06/10/2003
                        // Déplacement de l'appel de la fonction MAJFactureProvision()
                        // car elle modifiait les enregistrements de recFactures avant leur validation (recFactures.UpdateBatch)
                        //MAJFactureProvision(_context, Ste.SOCI_CODE, String.Join(";", viewModel.factProvisionId));
                        //NBA le 10/10/2024 MISE A JOUR DES PROVISION NE SE FAIT PAS AU PARAVENT  (viewModel.factProvisionId est toujours vide)
                        MAJFactureProvision(_context, Ste.SOCI_CODE, String.Join(";", listFactProvisionsId));

                        if (Ste.SOCI_TYPE_COMP == CST_Common.STI_COMPTABILITE_UNIVERS)
                        {
                            CopieFichierSofia(Ste.SOCI_CODE);
                        }

                        // Valide la transaction
                        dbContextTransaction.Commit();

                        listFactProvisionsId.Clear();
                        viewModel.EcrituresValidees = true;

                        return viewModel;
                    }
                    catch (System.Exception ex)
                    {
                        // On renseigne l'anomalie dans le viewModel
                        viewModel.SetAnomalie($"Error : {ex.Message}");

                        // Annuleer la transaction
                        dbContextTransaction.Rollback();

                        return viewModel;
                    }
                }

            }
        }

        public void CopieFichierSofia(string CodeSociete)
        {
            //NBA cause de non arret du serveur ArtmediaDC un / a la place d'un \ apres cette modif on peut arreter ArtmediaDC
            //cheminFichiersSofia = RecupereParametreSysteme(psysCheminFichiersSofia) & "/" & gCodeSociete
            string cheminFichiersSofia = Path.Combine(_serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminFichiersSofia),
                CodeSociete);
            // SST  : 23/10/2017 voir avec NBA que fait ce code copie sofia ???????
            //File.Copy(cheminFichiersSofia + "\\uc.usr", Path.GetDirectoryName(Application.ExecutablePath) + "\\uc.usr", true);
            //File.Copy(cheminFichiersSofia + "\\ui2.scr", Path.GetDirectoryName(Application.ExecutablePath) + "\\ui2.scr", true);
        }
        public void MAJFactureProvision(Ngdm.App.Entities.EFDbContext context, string sociCode, string szListeFacture)
        {
            string[] TabListeNumeroFact = null;
            string szSQL = "";

            TabListeNumeroFact = (string[])szListeFacture.Split(';');
            if (szListeFacture != "")
            {

                szSQL = " UPDATE FACTURE_COMMISSION SET FACO_JNAL='" + CST_Common.STI_JOURNAL_PROVISION + "'" +
                        " WHERE SOCI_CODE = '" + sociCode + "' AND  FACO_NUME IN(";

                foreach (string TabListeNumeroFact_item in TabListeNumeroFact)
                {
                    szSQL = szSQL + "'" + TabListeNumeroFact_item + "',";
                }
                szSQL = szSQL.Substring(0, Math.Min(szSQL.Length - 1, szSQL.Length));
                szSQL = szSQL + ")";
                context.Database.ExecuteSqlCommand(szSQL);

            }
        }

        private VMBatchEcritureCompta GenerationFichier(string sociCode, string Repertoire, string CodeOperateur,
            VMBatchEcritureCompta viewModel)
        {
            try
            {
                ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
                ServiceAyantDroit serviceAyantDroit = new ServiceAyantDroit(CurrentUser);

                string Nom = "";
                string Prenom = "";
                string Intitule = "";
                string MotCle = "";

                Hashtable dicoContractant = new Hashtable();
                Hashtable dicoTalent = new Hashtable();
                Hashtable dicoAyantDroit = new Hashtable();
                bool bCreer = false;

                // Builder principal du flux à écrire
                StringBuilder sbEcriture = new StringBuilder();

                // ouverture de la table permettant de stocker les écritures comptables
                // vérification de l'existance des comptes et journaux
                DataTable dtEcritures = ListLotEcritures(viewModel.numeroLot);

                List<VMCompte_utilisable> listTypeCompte = _serviceCommun.RecupAllTypeDeCompte(sociCode);

                // Préparer le stringBuilder
                foreach (DataRow dataRowEcr in dtEcritures.Rows)
                {
                    // création des comptes auxiliaires utilisés dans les écritures
                    // on utilise 3 dictionnaires pour éviter les doublons de création de comptes auxiliaires
                    string typeCompteGene = dataRowEcr["ECRI_CPTE_GENE"].GetStringValue();
                    VMCompte_utilisable vmTypeCompte = listTypeCompte.FirstOrDefault(t => t.COUT_GENE == typeCompteGene);
                    bCreer = false;
                    switch (vmTypeCompte?.TYCO_CODE)
                    {
                        case CST_Comptes.STI_CCO:  // contractant 
                            if (!dicoContractant.ContainsKey(Convert.ToString(dataRowEcr["ECRI_CPTE_AUXI"])))
                            {
                                //MCA 28/09/2017 : voir avec sst 
                                Intitule = _serviceContractant.ContractantNom(dataRowEcr["ECRI_CPTE_AUXI"].GetDecimalValue(), ref MotCle);
                                Intitule = Intitule.CompleteSaisie(26, ConstantesCoteCompletion.cocDroite, " ");
                                MotCle = MotCle.CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " ");
                                dicoContractant.Add(dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue(), "");
                                bCreer = true;
                            }
                            break;
                        case CST_Comptes.STI_CTA:  // talent 
                            if (!dicoTalent.ContainsKey(dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue()))
                            {
                                string tempRefParam3 = dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue();
                                string tempRefParam4 = "0";
                                string tempRefParam5 = "0";
                                string tempRefParam6 = "0";
                                string tempRefParam7 = "0";
                                string tempRefParam8 = "0";
                                string tempRefParam9 = "0";
                                string tempRefParam10 = "0";
                                string tempRefParam11 = "";
                                string tempRefParam12 = "";
                                string tempRefParam13 = "";
                                string tempRefParam14 = "";
                                string tempRefParam15 = "";
                                string tempRefParam16 = "";
                                string tempRefParam17 = "";
                                string tempRefParam18 = "";
                                string tempRefParam19 = "";
                                string tempRefParam20 = "";
                                string tempRefParam21 = "";
                                string tempRefParam22 = "";
                                string tempRefParam23 = "";
                                string tempRefParam24 = "";
                                string tempRefParam25 = "";
                                string tempRefParam26 = "";
                                serviceTalent.TalentDescription(tempRefParam3, ref tempRefParam4, ref tempRefParam5, ref tempRefParam6,
                                    ref tempRefParam7, ref Nom, ref tempRefParam8, ref Prenom, ref tempRefParam9,
                                    ref tempRefParam10, ref MotCle, ref tempRefParam11, ref tempRefParam12,
                                    ref tempRefParam13, ref tempRefParam14, ref tempRefParam15, ref tempRefParam16,
                                    ref tempRefParam17, ref tempRefParam18, ref tempRefParam19, ref tempRefParam20,
                                    ref tempRefParam21, ref tempRefParam22, ref tempRefParam23, ref tempRefParam24,
                                    ref tempRefParam25, ref tempRefParam26);
                                Intitule = (Nom + " " + Prenom).Substring(0, Math.Min(26, (Nom + " " + Prenom).Length))
                                    .CompleteSaisie(26, ConstantesCoteCompletion.cocDroite, " ");
                                MotCle = MotCle.CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " ");
                                dicoTalent.Add(Convert.ToString(dataRowEcr["ECRI_CPTE_AUXI"]), "");
                                bCreer = true;
                            }
                            break;
                        case CST_Comptes.STI_CCA:  // ayant droit 
                            if (!dicoAyantDroit.ContainsKey(dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue()))
                            {
                                string tempRefParam27 = dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue();
                                string tempRefParam28 = "0";
                                string tempRefParam29 = "";
                                string tempRefParam30 = "";
                                string tempRefParam31 = "";
                                serviceAyantDroit.AyantDroitDescription(tempRefParam27, ref Nom, ref Prenom, ref tempRefParam28,
                                    ref MotCle, ref tempRefParam29, ref tempRefParam30, ref tempRefParam31);
                                Intitule = (Nom + " " + Prenom).Substring(0, Math.Min(26, (Nom + " " + Prenom).Length))
                                    .CompleteSaisie(26, ConstantesCoteCompletion.cocDroite, " ");
                                MotCle = MotCle.CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " ");
                                dicoAyantDroit.Add(Convert.ToString(dataRowEcr["ECRI_CPTE_AUXI"]), "");
                                bCreer = true;
                            }
                            break;
                    }
                    // si c'est un compte auxiliaire alors on le crée
                    if (bCreer)
                    {
                        sbEcriture.AppendLine(""); // Nouvelle ligne
                        sbEcriture.Append("N");
                        sbEcriture.Append("C");
                        sbEcriture.Append(dataRowEcr["ECRI_STE"].GetStringValue().CompleteSaisie(3, ConstantesCoteCompletion.cocGauche, " "));
                        sbEcriture.Append(new string(' ', 3)); //journal
                        sbEcriture.Append(new string('0', 2)); //plan
                        sbEcriture.Append(dataRowEcr["ECRI_CPTE_GENE"].GetStringValue().CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " "));
                        sbEcriture.Append(dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue().CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " "));
                        sbEcriture.Append(new string(' ', 12)); //date comptable
                        sbEcriture.Append(new string(' ', 30)); //libellé
                        sbEcriture.Append("D"); // sens
                        sbEcriture.Append("+00000000000000"); // montant
                        sbEcriture.Append(new string(' ', 2)); // code tva
                        sbEcriture.Append("+00000000000000"); // assiette tva
                        sbEcriture.Append(new string(' ', 5)); // tx tva
                        sbEcriture.Append(new string(' ', 3)); //code devise
                        sbEcriture.Append("+00000000000000"); // montant devise
                        sbEcriture.Append("+00000000000000"); // montant tva
                        sbEcriture.Append(CodeOperateur.CompleteSaisie(3, ConstantesCoteCompletion.cocDroite, " "));
                        sbEcriture.Append(new string(' ', 11)); // contrepartie gene
                        sbEcriture.Append(new string(' ', 11)); // contrepartie auxi
                        sbEcriture.Append(Intitule);
                        sbEcriture.Append(MotCle);
                        sbEcriture.Append("O");
                        sbEcriture.Append("A");
                        sbEcriture.Append("O");
                        sbEcriture.Append("N");
                    }
                }

                // création des écritures au format Univers 2000
                foreach (DataRow dataRowEcr in dtEcritures.Rows)
                {
                    sbEcriture.AppendLine(""); // Nouvelle ligne

                    sbEcriture.Append(dataRowEcr["ECRI_CODE_RUPT"].GetStringValue());
                    sbEcriture.Append("G");
                    sbEcriture.Append(dataRowEcr["ECRI_STE"].GetStringValue().CompleteSaisie(3, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_JNAL"].GetStringValue().CompleteSaisie(3, ConstantesCoteCompletion.cocDroite, " ")); //journal
                    sbEcriture.Append(new string('0', 2)); //plan
                    sbEcriture.Append(dataRowEcr["ECRI_CPTE_GENE"].GetStringValue().CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_CPTE_AUXI"].GetStringValue().CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_DATE_CPTA"].FormatComptaDateValue("yyyyMMdd").CompleteSaisie(12, ConstantesCoteCompletion.cocDroite, " ")); // date comptable
                    sbEcriture.Append(dataRowEcr["ECRI_LIB1"].GetStringValue().CompleteSaisie(30, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_SENS"].GetStringValue().CompleteSaisie(1, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(((Math.Sign(dataRowEcr["ECRI_MONT"].GetDecimalValue()) == 1) ? "+" : "-"));

                    decimal amount = Math.Abs(dataRowEcr["ECRI_MONT"].GetDecimalValue());
                    string strAmount = string.Format("{0:0.000}", amount).Replace(",", "").Replace(".", "");
                    strAmount = strAmount.CompleteSaisie(14);
                    sbEcriture.Append(strAmount); // montant

                    sbEcriture.Append(new string(' ', 2)); // code tva
                    sbEcriture.Append("+00000000000000");
                    sbEcriture.Append(new string(' ', 5)); // tx tva
                    sbEcriture.Append(new string(' ', 3)); //code devise
                    sbEcriture.Append("+00000000000000"); // montant devise
                    sbEcriture.Append("+00000000000000"); // montant tva
                    sbEcriture.Append(CodeOperateur.CompleteSaisie(3, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_CTPT_GENE"].GetStringValue().CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_CTPT_AUXI"].GetStringValue().CompleteSaisie(11, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_TYPE_DOCU"].GetStringValue().CompleteSaisie(3, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_NUME_DOCU"].GetStringValue().Substring(Math.Max(dataRowEcr["ECRI_NUME_DOCU"].GetStringValue().Length - 10, 0)).CompleteSaisie(10, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(dataRowEcr["ECRI_DATE_DOCU"].FormatComptaDateValue("yyyyMMdd")); // date docu
                    sbEcriture.Append(dataRowEcr["ECRI_DATE_DOCU"].FormatComptaDateValue("yyyyMMdd")); // date valeur
                    sbEcriture.Append(new string(' ', 3)); // type de reglement
                    sbEcriture.Append(new string(' ', 8)); // date echeance
                    sbEcriture.Append(dataRowEcr["ECRI_LIB2"].GetStringValue().CompleteSaisie(30, ConstantesCoteCompletion.cocDroite, " "));
                    sbEcriture.Append(new string(' ', 4));
                    sbEcriture.Append(dataRowEcr["ECRI_NUME_DOCU"].GetStringValue().Substring(Math.Max(dataRowEcr["ECRI_NUME_DOCU"].GetStringValue().Length - 10, 0)).CompleteSaisie(10, ConstantesCoteCompletion.cocDroite, " "));
                }

                // Ecrire physiquement le fichier
                string fileNameRotWeb = ConfigurationManager.AppSettings["Univers2000FileWeb"];
                //string prefixDate = DateTime.Now.ToString(CST_Core.NEO_SHORT_DATE_FILE_NAME_FORMAT);
                //fileNameRotWeb = $"{prefixDate}_{viewModel.numeroLot}_{fileNameRotWeb}";
                string fileImportPath = Path.Combine(Repertoire, fileNameRotWeb);
                using (StreamWriter writer = File.CreateText(fileImportPath))
                {
                    string resultEcriture = sbEcriture.ToString();
                    writer.Write(resultEcriture);
                }
                return viewModel;
            }
            catch (System.Exception ex)
            {
                viewModel.SetAnomalie("Echec de génération du fichier d'import");
                viewModel.SetAnomalie($"Détails de l'ereur : {ex.Message}");
                return viewModel;
            }
        }
    }
}
