using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Talents
{
    public class ServiceTalentArchive : ServiceBase
    {
        public ServiceTalentArchive(VMUserProfile currentUser) : base(currentUser)
        { }
        public Talent_Archive ChercheTalentGdaparNomPrenomTalentGdm(string szNomTalentGDM, string szPrenTalentGDM, string CodeSociete)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = $"SELECT * FROM TALENT_ARCHIVE WHERE TALE_ARCH_NOM ='{szNomTalentGDM.FormatSql()}' AND TALE_ARCH_PREN ='{szPrenTalentGDM.FormatSql()}' AND SOCI_CODE='{ CodeSociete}'";
                Talent_Archive recTemp = _context.Talent_Archive.SqlQuery(szSQL)?.ToList()?.FirstOrDefault();
                return recTemp;
            }
        }
    }
}
