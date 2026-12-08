using AutoMapper;
using Ngdm.App.Entities;
using Ngdm.App.Mapping.Base;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Mapping.AreaConfig
{
    public class AutoMapperRefDataConfig : NeoAutoMapperConfig
    {
        public AutoMapperRefDataConfig()
        {
            _config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Societe, VMSociete>();
                cfg.CreateMap<Civilite, VMCivilite>();
                cfg.CreateMap<Activite, VMActivite>();
                cfg.CreateMap<Affaire, VMAffaire>();
                cfg.CreateMap<Repertoire, VMRepertoire>();
                cfg.CreateMap<Categorie_Oeuvre, VMCategorie_Oeuvre>();
                cfg.CreateMap<Agent, VMAgent>();
                cfg.CreateMap<Type_Planning, VMType_Planning>();
                cfg.CreateMap<Periodicite_Appel, VMPeriodicite_Appel>();

                cfg.CreateMap<Cheveux, VMCheveux>();
                cfg.CreateMap<Yeux, VMYeux>();
                cfg.CreateMap<Sport, VMSport>();
                cfg.CreateMap<Langue, VMLangue>();
                cfg.CreateMap<Assistante, VMAssistante>();
                cfg.CreateMap<Pays, VMPays>();
                cfg.CreateMap<Statut_Talent, VMStatut_Talent>();
                cfg.CreateMap<Situation_Familiale, VMSituation_Familiale>();
                cfg.CreateMap<Nationalite, VMNationalite>();
                cfg.CreateMap<Contact_presse, VMContact_presse>();
                cfg.CreateMap<Contact_compta, VMContact_compta>();
                cfg.CreateMap<Entreprise, VMEntreprise>();
                cfg.CreateMap<Metier, VMMetier>();
                cfg.CreateMap<Specialite, VMSpecialite>();
                cfg.CreateMap<Categorie_Professionnelle, VMCategorie_Professionnelle>();
                cfg.CreateMap<Representant_Societe, VMRepresentant_Societe>();
                cfg.CreateMap<Secteur_Activite, VMSecteur_Activite>();
                cfg.CreateMap<Distributeur, VMDistributeur>();

                cfg.CreateMap<Monnaie, VMMonnaie>();
                cfg.CreateMap<Contact_juridique, VMContact_juridique>();
                cfg.CreateMap<Type_remuneration, VMType_remuneration>();
                cfg.CreateMap<Modele, VMModele>();
                cfg.CreateMap<TVA_Talent, VMTVA_Talent>();
                cfg.CreateMap<CHARGES_SOCIALES, VMCHARGES_SOCIALES>();
                cfg.CreateMap<Chaine, VMChaine>();
                cfg.CreateMap<TVA, VMTVA>();
                cfg.CreateMap<Localisation_fiscale, VMLocalisation_fiscale>();
                cfg.CreateMap<TVA_Talent, VMTVA_Talent>();
                cfg.CreateMap<Journal, VMJournal>();
                cfg.CreateMap<Type_adresse, VMType_adresse>();
                cfg.CreateMap<Type_Contrat, VMType_Contrat>();
                cfg.CreateMap<Type_Document_Mandat, VMType_Document_Mandat>();
                cfg.CreateMap<Type_Mandat, VMType_Mandat>();
                cfg.CreateMap<Statut_Clause, VMStatut_Clause>();
                cfg.CreateMap<Type_Document_Decompte, VMType_Document_Decompte>();
                cfg.CreateMap<Sous_Type_Compteur, VMSous_Type_Compteur>();
                cfg.CreateMap<Type_Compteur, VMType_Compteur>();
                cfg.CreateMap<Classe, VMClasse>();
                cfg.CreateMap<Rubrique, VMRubrique>();
                cfg.CreateMap<Remuneration_Metier, VMRemuneration_Metier>();
                cfg.CreateMap<Detail_Planning, VMDetail_Planning>();
                cfg.CreateMap<Chapitre, VMChapitre>();
                cfg.CreateMap<Qualite_Payeur, VMQualite_Payeur>();
                cfg.CreateMap<Type_journal, VMType_journal>();
                cfg.CreateMap<Nature_Planning, VMNature_Planning>();
                cfg.CreateMap<Type_Document_Financement_Oeuvre, VMType_Document_Financement_Oeuvre>();
                cfg.CreateMap<Type_Contrat_Financement_Oeuvre, VMType_Contrat_Financement_Oeuvre>();
                cfg.CreateMap<Classeur, VMClasseur>();
                cfg.CreateMap<TVA_AD_Compteur, VMTVA_AD_Compteur>();
                cfg.CreateMap<Type_Mvt_fond, VMType_Mvt_fond>();
                cfg.CreateMap<Carton, VMCarton>();
                cfg.CreateMap<Carton_Mandat, VMCarton_Mandat>();
                cfg.CreateMap<Boite, VMBoite>();
                cfg.CreateMap<Armoire, VMArmoire>();
                cfg.CreateMap<Boite_Mandat, VMBoite_Mandat>();
                cfg.CreateMap<Type_Date_Reference, VMType_Date_Reference>();
                cfg.CreateMap<Statut_Contrat, VMStatut_Contrat>();
                cfg.CreateMap<Modele_recap_revenu, VMModele_recap_revenu>();
                cfg.CreateMap<Type_Compte, VMType_Compte>();
                cfg.CreateMap<Type_Talent_Document, VMType_Talent_Document>();
            });
        }
    }
}
