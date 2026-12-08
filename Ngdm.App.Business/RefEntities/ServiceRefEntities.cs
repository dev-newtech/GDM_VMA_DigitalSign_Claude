using Ngdm.App.Business.Base;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Entities;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.RefEntities
{
    public class ServiceRefEntities : ServiceBase
    {
        public void SaveTalentSports(EFDbContext _context, decimal talentId, List<VMSport> sports, string societeCode)
        {
            if (sports == null)
                return;

            // SST 07/07/2017 
            // Commencer par suprimer ceux qui ont été supprimé (cad exs=ostent en base et pas dans List<VMSport> sports)
            List<Pratique> itemsDb = _context.Pratique.Where(i => i.SOCI_CODE == societeCode && i.TALE_ID == talentId).ToList();
            foreach (Pratique itemDb in itemsDb)
            {
                if (sports.Any(c => c.SPOR_CODE == itemDb.SPOR_CODE) == false)
                {
                    _context.Pratique.Remove(itemDb);
                }
            }

            foreach (VMSport vmSport in sports)
            {
                bool exist = _context.Pratique.Any(p => p.SOCI_CODE == societeCode && p.SPOR_CODE == vmSport.SPOR_CODE && p.TALE_ID == talentId);
                if (exist)
                    continue;
                Pratique pratique = new Pratique();
                pratique.SOCI_CODE = societeCode;
                pratique.SPOR_CODE = vmSport.SPOR_CODE;
                pratique.TALE_ID = talentId;
                _context.Pratique.Add(pratique);
            }
        }
        public void SaveTalentLangues(EFDbContext _context, decimal talentId, List<VMLangue> langues, string societeCode)
        {
            if (langues == null)
                return;

            // SST 07/07/2017 
            // Commencer par suprimer ceux qui ont été supprimé (cad existent en base et pas dans List<VMLangue> langues)
            List<Parle> itemsDb = _context.Parle.Where(i => i.SOCI_CODE == societeCode && i.TALE_ID == talentId).ToList();
            foreach (Parle itemDb in itemsDb)
            {
                if (langues.Any(c => c.LANG_CODE == itemDb.LANG_CODE) == false)
                {
                    _context.Parle.Remove(itemDb);
                }
            }


            foreach (VMLangue vmLg in langues)
            {
                bool exist = _context.Parle.Any(p => p.SOCI_CODE == societeCode && p.LANG_CODE == vmLg.LANG_CODE && p.TALE_ID == talentId);
                if (exist)
                    continue;
                Parle parle = new Parle();
                parle.SOCI_CODE = societeCode;
                parle.LANG_CODE = vmLg.LANG_CODE;
                parle.TALE_ID = talentId;
                _context.Parle.Add(parle);
            }
        }
        public void MajTVA(EFDbContext _context, decimal talentId, decimal? CompteurTVAn, decimal? CompteurTVAn1, string societeCode)
        {
            int Annee = DateTime.Now.Year;
            if (CompteurTVAn == null) CompteurTVAn = 0;
            if (CompteurTVAn1 == null) CompteurTVAn1 = 0;

            if (string.IsNullOrEmpty(societeCode))
                societeCode = SocieteCode;
            decimal dPlafondAnneeEnCours = ServiceParaSysteme.GetPlafondAnneeEnCours();
            // pour Annee 1
            SaveTVACompteur(_context, talentId, Annee, DateTime.Now.Month, dPlafondAnneeEnCours, CompteurTVAn, societeCode);
            // pour Annee 0
            SaveTVACompteur(_context, talentId, Annee - 1, 1, dPlafondAnneeEnCours, CompteurTVAn1, societeCode);

        }

        private void SaveTVACompteur(EFDbContext _context, decimal talentId, int annee, int month, decimal dPlafondAnneeEnCours, decimal? compteurTVA, string societeCode)
        {
            TVA_Talent_Compteur item = _context.TVA_Talent_Compteur.FirstOrDefault(t => t.TALE_ID == talentId && t.TVAT_ANNE == annee && t.SOCI_CODE == societeCode);
            bool ajout = false;
            if (item == null)
            {
                ajout = true;
                item = new TVA_Talent_Compteur();
            }
            item.SOCI_CODE = societeCode;
            item.TALE_ID = talentId;
            item.TVAT_MONT = compteurTVA;
            item.TVAT_ANNE = annee;
            if (item.TVAT_MONT >= dPlafondAnneeEnCours && item.TVAT_DATE == null)
                item.TVAT_DATE = new DateTime(DateTime.Now.Year, month, 1);
            if (item.TVAT_MONT < dPlafondAnneeEnCours && item.TVAT_DATE != null)
                item.TVAT_DATE = null;

            //' NBA le 16/09/2013 fiche 1728
            string identTva = _context.Talent.Where(t => t.TALE_ID == talentId).FirstOrDefault().TALE_NUME_IDEN_TVA;

            if (string.IsNullOrEmpty(identTva) == false)
            {
                item.TVAT_DATE = new DateTime(DateTime.Now.Year, 1, 1);
            }


            if (ajout)
                _context.TVA_Talent_Compteur.Add(item);
            else
                _context.Set<TVA_Talent_Compteur>().Attach(item);

        }
    }
}
