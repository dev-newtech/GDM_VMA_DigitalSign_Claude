using AutoMapper;
using AutoMapper.Configuration;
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
    public class AutoMapperTalentBaseConfig : NeoAutoMapperConfig
    {
        protected MapperConfigurationExpression GetBaseConfig()
        {
            var baseMappings = new MapperConfigurationExpression();

            baseMappings.CreateMap<Statut_Talent, VMStatut_Talent>();

            baseMappings.CreateMap<Herite, VMHerite>();

            baseMappings.CreateMap<Reference_CV, VMReference_CV>();
            baseMappings.CreateMap<Talent_CV_Synchro, VMTalent_CV_Synchro>();

            baseMappings.CreateMap<Historique_Transfere, VMHistorique_Transfere>();

            baseMappings.CreateMap<TVA_Talent_Compteur, VMTVA_Talent_Compteur>();

            // Entites refData liée  à Talent

            baseMappings.CreateMap<Societe, VMSociete>();
            baseMappings.CreateMap<Civilite, VMCivilite>();
            baseMappings.CreateMap<Activite, VMActivite>();
            baseMappings.CreateMap<Sport, VMSport>();
            baseMappings.CreateMap<Langue, VMLangue>();
            baseMappings.CreateMap<Parle, VMParle>();
            baseMappings.CreateMap<Specialite, VMSpecialite>();
            baseMappings.CreateMap<Pratique, VMPratique>();
            baseMappings.CreateMap<Contact_presse, VMContact_presse>();
            baseMappings.CreateMap<Contact_compta, VMContact_compta>();
            baseMappings.CreateMap<Adresse, VMAdresse>();
            baseMappings.CreateMap<Dossier_Archive, VMDossier_Archive>();
            baseMappings.CreateMap<Planning, VMPlanning>();
            baseMappings.CreateMap<Detail_Planning, VMDetail_Planning>();

            return baseMappings;
        }
    }


    public class AutoMapperTalentConfig : AutoMapperTalentBaseConfig
    {
        public AutoMapperTalentConfig()
        {

            var mappings = GetBaseConfig();

            // Entites maître Talent
            mappings.CreateMap<Talent, VMTalent>();
            // Entites associée Talent spécialité
            mappings.CreateMap<Specialite_Talent, VMSpecialite_Talent>();
            // Entites associée Talent distinctions
            mappings.CreateMap<Distinction, VMDistinction>()
              .ForMember(dest => dest.CategorieOeuvre, opt => opt.MapFrom(src => src.Oeuvre.CATE_OEUV_CODE))
              .ForMember(dest => dest.TitreOeuvre, opt => opt.MapFrom(src => src.Oeuvre.OEUV_TITR));

            // Entites associée Herite : Entre Talent et Ayant droit
            mappings.CreateMap<Herite, VMHerite>();
            mappings.CreateMap<Ayant_droit, VMAyant_droit>();
            mappings.CreateMap<Adresse, VMAdresse>();
            mappings.CreateMap<Assistante, VMAssistante>();
            mappings.CreateMap<TalentDocument, VMTalentDocument>();

            mappings.CreateMap<Type_Talent_Document, VMType_Talent_Document>();

            _config = new MapperConfiguration(mappings);

        }

    }
    public class AutoMapperTalentListConfig : AutoMapperTalentBaseConfig
    {
        public AutoMapperTalentListConfig()
        {
            var mappings = GetBaseConfig();

            // Entites maître Talent
            mappings.CreateMap<Talent, VMTalent>();

            _config = new MapperConfiguration(mappings);

        }

    }
}
