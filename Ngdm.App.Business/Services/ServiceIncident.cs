using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Services
{
    public class ServiceIncident : ServiceBase
    {
        public ServiceIncident(VMUserProfile currentUser) : base(currentUser)
        {
        }
        public void AddIncident(VMDataRule dataRule)
        {
            VMIncident viewModel = new VMIncident()
            {
                INCI_DATE = DateTime.Now,
                INCI_ID = 0,
                INCI_TYPE = null,
                // SST 20/10/2017 : Pour distinguer les incidents isus de GDM Web
                // on préfixe par GDM WEB : 
                INCI_LIBE = $"GDM WEB : {dataRule.Message}",
                INCI_OPER_CODE = CurrentUser.UserLogin
            };
            using (EFDbContext _context = new EFDbContext())
            {
                Incident model = GetModelForInsert<VMIncident, Incident>(_context, viewModel);
                // Sauvegarde finale dans la base de donnéers
                _context.SaveChanges();
            }
        }
        public void AddIncident(EFDbContext context, string operCode, string message)
        {
            Incident model = GetModelForInsert<Incident>(context);
            model.INCI_DATE = DateTime.Now;
            model.INCI_ID = 0;
            model.INCI_TYPE = null;
            // SST 20/10/2017 : Pour distinguer les incidents isus de GDM Web
            // on préfixe par GDM WEB : 
            model.INCI_LIBE = $"GDM WEB : {message}";
            model.INCI_OPER_CODE = operCode;
            // Sauvegarde finale dans la base de donnéers
            context.SaveChanges();
        }

        public void AddIncident(string message)
        {
            using (EFDbContext context = new EFDbContext())
            {

                Incident model = GetModelForInsert<Incident>(context);
                model.INCI_DATE = DateTime.Now;
                model.INCI_ID = 0;
                model.INCI_TYPE = null;
                // SST 20/10/2017 : Pour distinguer les incidents isus de GDM Web
                // on préfixe par GDM WEB : 
                model.INCI_LIBE = $"GDM WEB : {message}";
                model.INCI_OPER_CODE = CurrentUser.UserLogin;
                // Sauvegarde finale dans la base de donnéers
                context.SaveChanges();

            }
        }

        public void  CreeIncidentMod (EFDbContext _context,  string OperCode, string LibeIncident)
        {
            string szSQL = "";

            LibeIncident = (LibeIncident == "") ? "Erreur langage." : LibeIncident;

            szSQL = "INSERT INCIDENT  (INCI_OPER_CODE,INCI_LIBE,INCI_DATE) VALUES ('" +
                    OperCode + "','" + LibeIncident.FormatSql() + "','" + DateTime.Now.ToSqlValue() + "')";

            _context.Database.ExecuteSqlCommand(szSQL);

        }
    }
}