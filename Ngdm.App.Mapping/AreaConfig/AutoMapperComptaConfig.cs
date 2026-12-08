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
    public class AutoMapperComptaConfig : NeoAutoMapperConfig
    {
        public AutoMapperComptaConfig()
        {
            var mappings = new MapperConfigurationExpression();
            mappings.CreateMap<Facture_Remuneration, VMFacture_Remuneration>();
            mappings.CreateMap<Facture_Commission, VMFacture_Commission>();
            mappings.CreateMap<Echeance, VMEcheance>();
            mappings.CreateMap<Societe, VMSociete>();
            mappings.CreateMap<Ident_Facture, VMIdent_Facture>();
            mappings.CreateMap<Rubrique, VMRubrique>();
            mappings.CreateMap<Mvt_fond, VMMvt_fond>();
            mappings.CreateMap<Affectation, VMAffectation>();
            mappings.CreateMap<Bordereau, VMBordereau>();
            mappings.CreateMap<Modele_recap_revenu, VMModele_recap_revenu>();
            mappings.CreateMap<Detail_modele, VMDetail_modele>();

            _config = new MapperConfiguration(mappings);
        }

    }
}
