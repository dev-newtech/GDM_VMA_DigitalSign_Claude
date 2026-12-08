using LinqKit;
using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace Ngdm.App.Business.Plannings
{
    public class ServiceEngagement : ServiceBase
    {
        MappingContext<AutoMapperPlanningConfig> _mappingContext = null;

        public ServiceEngagement(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperPlanningConfig>(SocieteCode);
        }

        public List<VMDetail_Planning> List(decimal? idPlanning)
        {
            List<VMDetail_Planning> vmDetailsList = new List<VMDetail_Planning>();
            if (idPlanning == null)
                return vmDetailsList;

            using (EFDbContext _context = new EFDbContext())
            {
                Planning modelPlanning = _context.Planning.FirstOrDefault(p => p.PLAN_ID == idPlanning);
                vmDetailsList = _mappingContext.GetViewModel<Planning, VMPlanning>(modelPlanning)?.Detail_Planning;
                return vmDetailsList;
            }

        }

        private VMDetail_Planning SetEngagementDates(VMDetail_Planning vmDetailPlanning)
        {
            // Compléter les champs calculés
            if (vmDetailPlanning.EngaYear != null && !string.IsNullOrEmpty(vmDetailPlanning.EngaMonth))
            {
                // La date de l'engagement c'est toujours le jour 01 du le mois et l'année saisies
                // Exemple : Mois:03 Annee:2005 -> 01/03/2015 
                vmDetailPlanning.ENGA_DATE = new DateTime(vmDetailPlanning.EngaYear.Value, Convert.ToInt32(vmDetailPlanning.EngaMonth), 1);

                // La date de début de l'engagement c'est toujours le jour minimal de la plage du mois et l'année saisies
                // Exemple : Mois:03 Annee:2005 Plage;12-13;24;26-28 -> 12/03/2015
                vmDetailPlanning.ENGA_DATE_DEBU = DateTools.GetPlageDatStart(vmDetailPlanning.ENGA_PLAG, vmDetailPlanning.ENGA_DATE.Value);

                // La date de fin  de l'engagement c'est toujours le jour maximal de la plage du mois et l'année saisies
                // Exemple : Mois:03 Annee:2005 Plage;12-13;24;26-28 -> 28/03/2015
                vmDetailPlanning.ENGA_DATE_FIN = DateTools.GetPlageDateEnd(vmDetailPlanning.ENGA_PLAG, vmDetailPlanning.ENGA_DATE.Value);
            }
            // Si problème de date, ou plage de date ne pas continuer
            if (vmDetailPlanning.ENGA_DATE == null)
            {
                throw (new System.Exception(string.Format(CST_Core.NEO_MSG_INVALID_DATE, "Mois/Année de l'engagement")));
            }
            if (!string.IsNullOrEmpty(vmDetailPlanning.ENGA_PLAG) && vmDetailPlanning.ENGA_DATE_DEBU == null)
            {
                throw (new System.Exception(string.Format(CST_Core.NEO_MSG_INVALID_DATE, "Date de début de plage")));
            }
            if (!string.IsNullOrEmpty(vmDetailPlanning.ENGA_PLAG) && vmDetailPlanning.ENGA_DATE_FIN == null)
            {
                throw (new System.Exception(string.Format(CST_Core.NEO_MSG_INVALID_DATE, "Date de fin de plage")));
            }
            return vmDetailPlanning;
        }


        public VMDetail_Planning Save(VMDetail_Planning vmDetailPlanning)
        {
            // Compléter les champs dates
            vmDetailPlanning = SetEngagementDates(vmDetailPlanning);

            using (EFDbContext _context = new EFDbContext())
            {

                // New model
                Detail_Planning model = null;

                if (vmDetailPlanning.DETP_ID == 0)
                {
                    model = GetModelForInsert<VMDetail_Planning, Detail_Planning>(_context, vmDetailPlanning);
                    model.ENGA_RANG = _context.Detail_Planning.Count(item => item.PLAN_ID == vmDetailPlanning.PLAN_ID) + 1;
                }
                else
                {
                    // Apel avec onlyAttcach  = true pour n'enregisrrer réellement dans
                    // la base que si le model a été réelement changé  de valeur de champs
                    model = GetModelForUpdate<VMDetail_Planning, Detail_Planning>(_context, vmDetailPlanning, i => i.DETP_ID == vmDetailPlanning.DETP_ID);
                }
                _context.SaveChanges();

                // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
                vmDetailPlanning = _mappingContext.GetViewModel<Detail_Planning, VMDetail_Planning>(model);
                return vmDetailPlanning;
            }

        }

        public void Delete(decimal id)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Detail_Planning item = _context.Detail_Planning.FirstOrDefault(i => i.DETP_ID == id);
                if (item == null)
                    return;
                _context.Detail_Planning.Remove(item);
                _context.SaveChanges();
            }
        }

    }
}
