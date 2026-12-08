using Ngdm.App.Core.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentResumesController : NeoController
    {
        // GET: Talent/TalentResumes
        public ActionResult List()
        {
            return View();
        }
    }
}