using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Parametrage
{
    public class ServiceParaSysteme : ServiceBase
    {
        public static decimal GetPlafondAnneeEnCours()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strPlafond = _context.parametres_systeme.FirstOrDefault(p => p.PASY_NOM_DONN == CST_Systeme.STI_PLAFOND_ANNEE_EN_COURS).PASY_DONN;
                decimal plafond = 0;
                decimal.TryParse(strPlafond, out plafond);
                return plafond;
            }
        }
    }
}
