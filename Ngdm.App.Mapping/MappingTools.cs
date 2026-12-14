using AutoMapper;
using Ngdm.App.Entities;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Mapping.Base;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Mapping
{
    public class MappingTools
    {
        public MappingTools()
        {

        }
        public IMapper Mapper<C>() where C : NeoAutoMapperConfig, new()
        {
            // on n'utilise plus es accesseurs statiques 
            // La vision Automapper a changé http://stackoverflow.com/questions/36132457/automapper-moving-away-from-the-obsolete-static-api
            // https://github.com/AutoMapper/AutoMapper/wiki
            // Performance : la configuration AutoMapper (compilation de toutes les correspondances) est construite
            // une seule fois par type de configuration pour toute la vie de l'application, au lieu d'être reconstruite
            // à chaque création de service (une vingtaine de fois par appel serveur). Les configurations ne dépendent
            // ni de l'utilisateur ni de la société, et un IMapper AutoMapper peut être partagé entre requêtes.
            return MapperEnCache<C>.Instance;
        }

        private static class MapperEnCache<C> where C : NeoAutoMapperConfig, new()
        {
            // Initialisation paresseuse et thread-safe garantie par le CLR (constructeur de type statique)
            internal static readonly IMapper Instance = new C().CreateMapper();

            static MapperEnCache() { }
        }
    }
}
