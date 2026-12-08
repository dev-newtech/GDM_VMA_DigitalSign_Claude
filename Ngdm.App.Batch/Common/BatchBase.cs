using log4net;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Batch.Common
{
    public class BatchBase
    {
        private string _sociCode = null;
        protected readonly ILog LoggerTech = null;
        protected VMUserProfile BatchUser = null;
        /// <summary>
        /// A overrider dans les classes filles car chaque Job à une mailing list
        /// de diffusion de résultat
        /// </summary>
        protected virtual string MailingList { get; }

        public BatchBase(string sociCode, string batchMode)
        {
            //https://stackoverflow.com/questions/571876/best-way-to-dynamically-set-an-appender-file-path
            string LogName = GetType().Assembly.GetName().Name + "." + batchMode +  ".log";
            log4net.GlobalContext.Properties["LogName"] = LogName;
            log4net.Config.XmlConfigurator.Configure();
            LoggerTech = LogManager.GetLogger("TechLogAppender");
            _sociCode = sociCode;
            BatchUser = new VMUserProfile() { UserLogin = "BAT", UserSocieteLoginCode = sociCode };
        }

    }
}
