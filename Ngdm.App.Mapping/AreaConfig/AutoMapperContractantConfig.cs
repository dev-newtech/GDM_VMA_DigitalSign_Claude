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
    public class AutoMapperContractantBaseConfig : NeoAutoMapperConfig
    {
        protected MapperConfigurationExpression GetBaseConfig()
        {
            var baseMappings = new MapperConfigurationExpression();

            baseMappings.CreateMap<Affaire, VMAffaire>();

            baseMappings.CreateMap<Oeuvre, VMOeuvre>();

            baseMappings.CreateMap<Echeance, VMEcheance>();

            baseMappings.CreateMap<Clause, VMClause>();


            baseMappings.CreateMap<Agent, VMAgent>();

            // Entites refData liée  à Contractant

            baseMappings.CreateMap<Societe, VMSociete>();
            baseMappings.CreateMap<Civilite, VMCivilite>();
            baseMappings.CreateMap<Activite, VMActivite>();
            baseMappings.CreateMap<Adresse, VMAdresse>();
            baseMappings.CreateMap<Facture_Commission, VMFacture_Commission>();
            baseMappings.CreateMap<Facture_Remuneration , VMFacture_Remuneration>();
            baseMappings.CreateMap<Historique_Producteur, VMHistorique_Producteur>();
            return baseMappings;
        }
    }


    public class AutoMapperContractantConfig : AutoMapperContractantBaseConfig
    {
        public AutoMapperContractantConfig()
        {

            var mappings = GetBaseConfig();

            // Entites maître Contractant
            mappings.CreateMap<Contractant, VMContractant>();

            _config = new MapperConfiguration(mappings);

        }

    }
    public class AutoMapperContractantListConfig : AutoMapperContractantBaseConfig
    {
        public AutoMapperContractantListConfig()
        {
            var mappings = GetBaseConfig();

            // Entites maître Contractant
            mappings.CreateMap<Contractant, VMContractant>();
            //7

            _config = new MapperConfiguration(mappings);

        }

    }
}
