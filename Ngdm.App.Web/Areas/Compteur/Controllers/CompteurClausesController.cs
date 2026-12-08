using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Compteur.Controllers
{
    public class CompteurClausesController : NeoController
    {
        // GET: Compteur/CompteurClauses
        // GET: Talent/TalentAffaires
        public ActionResult List(decimal idCompteur)
        {
            return RedirectToAction("List", "Clause", new { Area = "Clause",
                listMode = EnumListMode.ListClauseCompteur, idItem = idCompteur
            });
        }
    }
}