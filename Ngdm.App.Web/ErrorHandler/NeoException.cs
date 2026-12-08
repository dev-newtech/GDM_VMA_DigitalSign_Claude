using log4net;
using Ngdm.App.Business.DbAccess;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Validation;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ngdm.App.Web.ErrorHandler
{
    public static class NeoException
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(NeoException).FullName);
        public static string HandleException(this System.Exception exception
            , string userLogin = null, string message = null)
        {
            string errorMessage = "";
            string error = exception.GetMessages();

            if (!string.IsNullOrEmpty(message))
            {
                errorMessage += $"\n{message}";
            }
            if (userLogin != null)
            {
                errorMessage += $"\nUSER_GDM : {userLogin}";
            }
            if (!string.IsNullOrEmpty(error))
            {
                errorMessage += $"\n{error}";
            }

            _logger.Error(errorMessage);
            return error;
        }
   

    }
}
