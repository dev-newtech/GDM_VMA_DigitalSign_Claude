using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.MvcItems
{
    public class NeoMvcApp
    {

        private static NeoMvcApp _instance;

        private NeoMvcApp() { }

        private Dictionary<string, NeoMvcArea> _areas { get; set; }

        internal NeoMvcArea this[string areaName]
        { //indexer - read only

            get
            {
                if (string.IsNullOrEmpty(areaName))
                {
                    areaName = CST_Core.NEO_MVC_MAIN_AREA;
                }

                if (_areas.ContainsKey(areaName) == false)
                {
                    return null;
                }
                else
                {
                    return _areas[areaName];
                }
            }
        }

        public static NeoMvcApp Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new NeoMvcApp();

                    _instance._areas = new Dictionary<string, NeoMvcArea>();

                    _instance.configArea(null);
                    // SST : 17/01/2018
                    // Rendre les éditions accessibles à tout le monde
                    //_instance.configArea("Editions", true);
                    _instance.configArea("Editions");
                    _instance.configArea("Affaire");
                    _instance.configArea("Agent");
                    _instance.configArea("Planning");
                    _instance.configArea("Assistant");
                    _instance.configArea("AutresObjets");
                    _instance.configArea("Clause");
                    _instance.configArea("Compta");
                    _instance.configArea("Compteur");
                    _instance.configArea("Encaissement");
                    _instance.configArea("Contractant");
                    _instance.configArea("Echeance");
                    _instance.configArea("Mandat");
                    _instance.configArea("Contrat");
                    _instance.configArea("Oeuvre");
                    _instance.configArea("Parametrage", true);
                    _instance.configArea("RefData", true);
                    _instance.configArea("Security");
                    _instance.configArea("Stat");
                    _instance.configArea("Talent");
                    _instance.configArea("Distinction");
                    _instance.configArea("GestionArchives");
                }
                return _instance;
            }
        }
        private void configArea(string entryKey, bool onlyForHyperviseur = false)
        {
            if (string.IsNullOrEmpty(entryKey))
            {
                entryKey = CST_Core.NEO_MVC_MAIN_AREA;
            }
            _areas.Add(entryKey, new NeoMvcArea(entryKey, onlyForHyperviseur));
        }



    }
}
