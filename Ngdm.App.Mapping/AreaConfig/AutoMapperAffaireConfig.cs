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
    public class AutoMapperAffaireBaseConfig : NeoAutoMapperConfig
    {
        protected MapperConfigurationExpression GetBaseConfig()
    {
        var baseMappings = new MapperConfigurationExpression();

            baseMappings.CreateMap<Societe, VMSociete>();

            //baseMappings.CreateMap<Agent, VMAgent>().ForMember(dest => dest.Talent, opt => opt.Ignore())
            //.ForMember(dest => dest.Affaire, opt => opt.Ignore()).ForMember(dest => dest.Echeance, opt => opt.Ignore())
            //.ForMember(dest => dest.Facture_Remuneration, opt => opt.Ignore());
            //    baseMappings.CreateMap<Contrat, VMContrat>();
            //    baseMappings.CreateMap<Affectation, VMAffectation>();

                baseMappings.CreateMap<Affectation, VMAffectation>();
                baseMappings.CreateMap<Clause, VMClause>();
                baseMappings.CreateMap<Clause_Materiel, VMClause_Materiel>();
                baseMappings.CreateMap<Contrat, VMContrat>();
                baseMappings.CreateMap<Decompte, VMDecompte>();
            baseMappings.CreateMap<Oeuvre, VMOeuvre>();

            baseMappings.CreateMap<Echeance, VMEcheance>();
                baseMappings.CreateMap<Facture_Commission, VMFacture_Commission>();
                baseMappings.CreateMap<Facture_Remuneration, VMFacture_Remuneration>();

                baseMappings.CreateMap<Planning, VMPlanning>();
                baseMappings.CreateMap<Detail_Planning, VMDetail_Planning>();


            return baseMappings;
    }
}


    public class AutoMapperAffaireConfig : AutoMapperAffaireBaseConfig
    {
        public AutoMapperAffaireConfig()
        {


            var mappings = GetBaseConfig();

            // Entites maître Talent
            mappings.CreateMap<Affaire, VMAffaire>();

            _config = new MapperConfiguration(mappings);

        }
    }
        public class AutoMapperAffaireListConfig : AutoMapperAffaireBaseConfig
        {
            public AutoMapperAffaireListConfig()
            {
                var mappings = GetBaseConfig();

            // Entites maître Talent
            mappings.CreateMap<Affaire, VMAffaire>();
                 //.ForMember(dest => dest.Oeuvre, opt => opt.Ignore());


            _config = new MapperConfiguration(mappings);

            }

        }

    }

