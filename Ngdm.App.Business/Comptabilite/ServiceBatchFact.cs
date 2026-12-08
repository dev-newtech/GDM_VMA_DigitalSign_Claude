using System;
using Ngdm.App.Business.Base;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.Business.Echeances;
using Ngdm.App.ViewModels;
using System.Collections.Generic;
using Ngdm.App.Business.Services;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Entities;
using System.Linq;
using System.Text;
using System.Data.Entity;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Business.Identifications;

namespace Ngdm.App.Business.Comptabilite
{
    public class ServiceBatchFact : ServiceBase
    {
        ServiceEcheance _serviceEcheance;
        ServiceCommun _serviceCommun;
        ServiceFactureCommission _serviceFactureCommission;
        ServiceFactureTalent _serviceFactureTalent;
        public ServiceBatchFact(VMUserProfile currentUser) : base(currentUser)
        {
            _serviceEcheance = new ServiceEcheance(CurrentUser);
            _serviceCommun = new ServiceCommun(CurrentUser);
            _serviceFactureCommission = new ServiceFactureCommission(CurrentUser);
            _serviceFactureTalent = new ServiceFactureTalent(CurrentUser);
        }

        public bool CreationDesDemandesFact(string Affaire, string DateDeb, string DateFin, string CodeComptable, bool SACD = false)
        {
            bool resultat = true;
            using (EFDbContext _context = new EFDbContext())
            {
                using (DbContextTransaction dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        Facturation_Lock(true);
                        //Recupère la liste des échéance à traiter
                        List<VMEcheance> recEcheance = _serviceEcheance.ListeecheancesPourBacthFact(Affaire, DateDeb, DateFin, CodeComptable, Batch: true, SACD: SACD);
                        VMEcheance tEcheance;
                        VMFacture_Commission FactureComm;
                        if (recEcheance.Count > 0)
                        {
                            foreach (VMEcheance echeance in recEcheance)
                            {
                                tEcheance = _serviceEcheance.GetEcheanceById(echeance.ECHE_ID);
                                if (_serviceEcheance.VerifAnomalie(tEcheance) == true)
                                {
                                    //Cree Facture Commission
                                    if (string.IsNullOrEmpty(tEcheance.ECHE_FACO_TYPE) || tEcheance.ECHE_FACO_TYPE == CST_Factures.STI_AVOIR
                                        && tEcheance.ECHE_COMM_MONT != 0
                                        && tEcheance.ECHE_COMM_RELA != CST_Echeances.STI_ABANDON)
                                    {

                                        FactureComm = _serviceEcheance.TypeEcheanceVersTypeFactureComm(tEcheance, CST_Factures.STI_DEMANDE_FACTURE);
                                        FactureComm.FACO_OPER_CODE = CurrentUser.UserLogin;
                                        AjouterFactureCommission(FactureComm, echeance, _context);
                                    }
                                    if ((string.IsNullOrEmpty(tEcheance.ECHE_FARE_STAT)
                                        || tEcheance.ECHE_FARE_STAT == CST_Factures.STI_AVOIR
                                        || tEcheance.ECHE_FARE_STAT == CST_Factures.STI_ANNULATION_APPEL_ECHEANCE)
                                        && tEcheance.ECHE_TALE_MONT != 0
                                        && tEcheance.ECHE_TALE_RELA != CST_Echeances.STI_ABANDON)
                                    {
                                        //Cree Facture Talent
                                        VMFacture_Remuneration FactureTal = null;
                                        if (tEcheance.TYPE_REMU_CODE == CST_Factures.STI_FACTURE)
                                        {
                                            FactureTal = _serviceEcheance.TypeEcheanceVersTypeFactureTalent(tEcheance, CST_Factures.STI_DEMANDE_FACTURE);
                                        }
                                        else
                                        {
                                            FactureTal = _serviceEcheance.TypeEcheanceVersTypeFactureTalent(tEcheance, CST_Factures.STI_DEMANDE_APPEL_ECHEANCE);
                                        }
                                        FactureTal.FARE_OPER_CODE = CurrentUser.UserSocieteLoginCode;
                                        AjouterFactureTalent(FactureTal, echeance, _context);
                                    }
                                }
                            }
                        }
                        //MCA : 25/01/2018 :
                        // les résultat= false si une exception se léve 
                        //else
                        //{
                        //    resultat = false;
                        //}
                        dbContextTransaction.Commit();
                    }
                    catch (System.Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        resultat = false;
                    }
                    finally
                    {
                        Facturation_Lock(false);
                    }
                }
            }
            return resultat;
        }
        public void Facturation_Lock(bool lockProcess)
        {
            // lockProcess = true --> on obtient un verrou exclusif afin de bloquer la chaine comptable
            // lockProcess = false --> on libère le verrou exclusif qui a été posé pour bloquer la chaine comptable
            _serviceCommun.SetBatchMutexStatus(CST_Common.STI_REDACTEUR, isRunning: lockProcess);
            _serviceCommun.SetBatchMutexStatus(CST_Common.STI_RES_ECRITURE, isRunning: lockProcess);
        }
        public void AjouterFactureCommission(VMFacture_Commission tFacture, VMEcheance MonEche, EFDbContext _context, string typeAdress = "COR")
        {
            decimal maxRang = _serviceFactureCommission.getCurrentEcheance_FactureCommission_MaxRang(MonEche.ECHE_ID);
            if (tFacture.FACO_STAT == "DFA" || tFacture.FACO_STAT == "FAC")
            {
                tFacture.FACO_RANG = _serviceFactureCommission.ModRangFactureComm(tFacture.ECHE_ID, _context);
            }
            else
            {
                tFacture.FACO_RANG = maxRang;
            }
            VMEcheance vmEcheance = _serviceEcheance.MajEcheanceFromFactureCommission(tFacture);
            Facture_Commission model = GetModelForInsert<VMFacture_Commission, Facture_Commission>(_context, tFacture);
            model.FACO_DATE_MODI = DateTime.Now;
            model.FACO_DATE_CREA = DateTime.Now;
            model.FACO_COMP = CST_Common.STI_NON;
            model.FACO_TYPE_ADR = typeAdress;
            model.FACO_NUME = tFacture.FACO_NUME;
            //PAD 1768 - Modification date edition facture à la seconde près
            model.FACO_DATE_EDIT = tFacture.FACO_DATE_EDIT;
            //NBA Fiche Chrono Facture le 04/02/2016 année comptable
            if (SocieteCode == "002")
            {
                if (tFacture.FACO_DATE_EDIT != null)
                {
                    if (tFacture.FACO_DATE_EDIT?.Month < 10)
                    {
                        model.ANNEE_COMPTA = $"{tFacture.FACO_DATE_EDIT?.Year - 1}-{tFacture.FACO_DATE_EDIT?.Year}";
                    }
                    else
                    {
                        model.ANNEE_COMPTA = $"{tFacture.FACO_DATE_EDIT?.Year}-{tFacture.FACO_DATE_EDIT?.Year + 1}";
                    }
                }
            }
            _context.SaveChanges();
            MappingContext<AutoMapperClauseConfig> _mappingContext = new MappingContext<AutoMapperClauseConfig>(SocieteCode);
            _mappingContext.SetViewModel<Facture_Commission, VMFacture_Commission>(model, tFacture);
        }
        public void AjouterFactureTalent(VMFacture_Remuneration tFacture, VMEcheance MonEche, EFDbContext _context)
        {
            decimal maxRang = _serviceFactureTalent.getCurrentEcheance_FactureTalent_MaxRang(MonEche.ECHE_ID);
            if (tFacture.FARE_STAT == CST_Factures.STI_DEMANDE_FACTURE
                || tFacture.FARE_STAT == CST_Factures.STI_DEMANDE_APPEL_ECHEANCE
                || tFacture.FARE_STAT == CST_Factures.STI_FACTURE
                || tFacture.FARE_STAT == CST_Factures.STI_APPEL_ECHEANCE
                )
            {
                tFacture.FARE_RANG = _serviceFactureTalent.ModRangFactureTalent(tFacture.ECHE_ID, _context);
            }
            else
            {
                tFacture.FARE_RANG = maxRang;
            }
            VMEcheance vmEcheance = _serviceEcheance.MajEcheanceFromFactureTalent(tFacture);
            Facture_Remuneration model = GetModelForInsert<VMFacture_Remuneration, Facture_Remuneration>(_context, tFacture);

            model.FARE_DATE_MODI = DateTime.Now;
            model.FARE_DATE_CREA = DateTime.Now;

            model.FARE_CSG_NON_DEDU = (tFacture.FARE_CSG_NON_DEDU == null) ? 0 : tFacture.FARE_CSG_NON_DEDU;
            model.FARE_CSG_DEDU = (tFacture.FARE_CSG_DEDU == null) ? 0 : tFacture.FARE_CSG_DEDU;
            model.FARE_RDS_NON_DEDU = (tFacture.FARE_RDS_NON_DEDU == null) ? 0 : tFacture.FARE_RDS_NON_DEDU;
            model.FARE_RETE_SOUR = (tFacture.FARE_RETE_SOUR == null) ? 0 : tFacture.FARE_RETE_SOUR;
            model.FARE_COTI_MALA_MAJO = (tFacture.FARE_COTI_MALA_MAJO == null) ? 0 : tFacture.FARE_COTI_MALA_MAJO;
            model.FARE_PLLT_SOCI_CONT_ADDI = (tFacture.FARE_PLLT_SOCI_CONT_ADDI == null) ? 0 : tFacture.FARE_PLLT_SOCI_CONT_ADDI;
            model.FARE_NUME = (tFacture.FARE_NUME == null) ? "" : tFacture.FARE_NUME;
            //NBA Fiche Chrono Facture le 04/02/2016 année comptable
            if (SocieteCode == "002")
            {
                if (tFacture.FARE_DATE_EDIT != null)
                {
                    if (tFacture.FARE_DATE_EDIT?.Month < 10)
                    {
                        model.ANNEE_COMPTA = $"{tFacture.FARE_DATE_EDIT?.Year - 1}-{tFacture.FARE_DATE_EDIT?.Year}";
                    }
                    else
                    {
                        model.ANNEE_COMPTA = $"{tFacture.FARE_DATE_EDIT?.Year}-{tFacture.FARE_DATE_EDIT?.Year + 1}";
                    }
                }
            }
            _context.SaveChanges();
            MappingContext<AutoMapperClauseConfig> _mappingContext = new MappingContext<AutoMapperClauseConfig>(SocieteCode);
            _mappingContext.SetViewModel<Facture_Remuneration, VMFacture_Remuneration>(model, tFacture);
        }
        public bool FacturationCommission(string AFFA_LIBE, string debutDate, string finDate, string Comptable, bool AFFA_SACD)
        {
            bool resultat = true;
            using (EFDbContext _context = new EFDbContext())
            {
                using (DbContextTransaction dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        DateTime toDay = DateTime.Now;
                        ServiceEdition serviceEdition = new ServiceEdition(CurrentUser);
                        List<VMFacture_Commission> lstDemandeFactAvoirComm = _serviceFactureCommission.ListeDemandeFactAvoirComm(AFFA_LIBE, Comptable, debutDate, finDate, AFFA_SACD);
                        VMEcheance echeance = _serviceEcheance.ListeecheancesPourBacthFact("", "", "", "", Batch: true, SACD: AFFA_SACD).FirstOrDefault();
                        foreach (VMFacture_Commission tFacture in lstDemandeFactAvoirComm)
                        {
                            switch (tFacture.FACO_STAT)
                            {
                                case CST_Factures.STI_DEMANDE_FACTURE:
                                    tFacture.FACO_STAT = CST_Factures.STI_FACTURE;
                                    break;
                                case CST_Factures.STI_DEMANDE_AVOIR:
                                    tFacture.FACO_STAT = CST_Factures.STI_AVOIR;
                                    break;
                            }
                            tFacture.FACO_NUME = _serviceFactureCommission.IdentifiantFacture9car(_context, CurrentSociete, CST_Common.STI_FACT_COMMISSION);
                            tFacture.FACO_DATE_EDIT = toDay;
                            echeance = _serviceEcheance.MajEcheanceFromFactureCommission(tFacture);
                            tFacture.FACO_NUME = (tFacture.FACO_NUME == null) ? "" : tFacture.FACO_NUME;
                            serviceEdition.RempliTamponEditionFacture(
                                CST_Editions.STI_EDITION_BACTH_FACTURE, CST_Common.STI_FACT_COMMISSION, CurrentUser.UserLogin, tFacture.FACO_NUME);
                        }
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
                    }
                    catch (System.Exception)
                    {
                        dbContextTransaction.Rollback();
                         resultat = false;
                    }
                }
            }
            return resultat;
        }
        public bool FacturationFactTalent(string AFFA_LIBE, string debutDate, string finDate, string Comptable, bool AFFA_SACD)
        {
            bool resultat = true;
            ServiceIdentification _serviceIdentification = new ServiceIdentification();
            using (EFDbContext _context = new EFDbContext())
            {
                using (DbContextTransaction dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        DateTime toDay = DateTime.Now;
                        ServiceEdition serviceEdition = new ServiceEdition(CurrentUser);
                        List<VMFacture_Remuneration> lstFact = _serviceFactureTalent.ListeDemandeFactAvoirTalent(AFFA_LIBE, Comptable, debutDate, finDate, AFFA_SACD);
                        VMEcheance echeance = _serviceEcheance.ListeecheancesPourBacthFact("", "", "", "", Batch: true, SACD: AFFA_SACD).FirstOrDefault();
                        foreach (VMFacture_Remuneration tFacture in lstFact)
                        {
                            switch (tFacture.FARE_STAT)
                            {
                                case CST_Factures.STI_DEMANDE_FACTURE:
                                    tFacture.FARE_STAT = CST_Factures.STI_FACTURE;
                                    break;
                                case CST_Factures.STI_DEMANDE_AVOIR:
                                    tFacture.FARE_STAT = CST_Factures.STI_AVOIR;
                                    break;
                            }
                            tFacture.FARE_NUME = _serviceIdentification.IdentifiantFacture9car(_context, CurrentSociete, CST_Common.STI_FACT_TALENT);
                            tFacture.FARE_DATE_EDIT = toDay;
                            echeance = _serviceEcheance.MajEcheanceFromFactureTalent(tFacture);
                            tFacture.FARE_NUME = (tFacture.FARE_NUME == null) ? "" : tFacture.FARE_NUME;
                            serviceEdition.RempliTamponEditionFactureTalent(
                                CST_Editions.STI_EDITION_BACTH_FACTURE, tFacture.FARE_STAT, tFacture.FARE_NUME);
                        }
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
                    }
                    catch (System.Exception)
                    {
                        dbContextTransaction.Rollback();
                        resultat = false;
                    }
                }
            }
            return resultat;
        }
        public bool FacturationAETalent(string AFFA_LIBE, string debutDate, string finDate, string Comptable, bool AFFA_SACD)
        {
            bool resultat = true;
            ServiceIdentification _serviceIdentification = new ServiceIdentification();
            using (EFDbContext _context = new EFDbContext())
            {
                using (DbContextTransaction dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        DateTime toDay = DateTime.Now;
                        ServiceEdition serviceEdition = new ServiceEdition(CurrentUser);
                        List<VMFacture_Remuneration> lstFact = _serviceFactureTalent.ListeDemandeFactAvoirTalent(AFFA_LIBE, Comptable, debutDate, finDate, AFFA_SACD);
                        VMEcheance echeance = _serviceEcheance.ListeecheancesPourBacthFact("", "", "", "", Batch: true, SACD: AFFA_SACD).FirstOrDefault();
                        foreach (VMFacture_Remuneration tFacture in lstFact)
                        {
                            switch (tFacture.FARE_STAT)
                            {
                                case CST_Factures.STI_DEMANDE_APPEL_ECHEANCE:
                                    tFacture.FARE_STAT = CST_Factures.STI_APPEL_ECHEANCE;
                                    break;
                                case CST_Factures.STI_DEMANDE_ANNULATION_APPEL_ECHEANCE:
                                    tFacture.FARE_STAT = CST_Factures.STI_ANNULATION_APPEL_ECHEANCE;
                                    break;
                            }
                            tFacture.FARE_NUME = _serviceIdentification.IdentifiantFacture9car(_context, CurrentSociete, CST_Common.STI_FACT_TALENT);
                            tFacture.FARE_DATE_EDIT = toDay;
                            echeance = _serviceEcheance.MajEcheanceFromFactureTalent(tFacture);
                            tFacture.FARE_NUME = (tFacture.FARE_NUME == null) ? "" : tFacture.FARE_NUME;
                            serviceEdition.RempliTamponEditionFactureTalent(
                                CST_Editions.STI_EDITION_BACTH_FACTURE, tFacture.FARE_STAT, tFacture.FARE_NUME);
                        }
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
                    }
                    catch (System.Exception)
                    {
                        dbContextTransaction.Rollback();
                        resultat = false;
                    }
                }
            }
            return resultat;
        }
    }
}
