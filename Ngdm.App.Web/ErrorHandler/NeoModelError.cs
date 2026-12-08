using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Ngdm.App.Web.ErrorHandler
{
    public static class NeoModelError
    {
        public static Dictionary<string, dynamic> ToNeoList(this ModelStateDictionary modelState)
        {
            Dictionary<string, dynamic> dictErrors = new Dictionary<string, dynamic>();
            foreach (string fieldName in modelState.Keys)
            {
                ModelState dict = modelState[fieldName];
                if (dict.Errors != null && dict.Errors.Any())
                {
                    List<string> errorList = dict.Errors
                   .Select(e => e.ErrorMessage)
                   .ToList();
                    dictErrors.Add(fieldName, new { errors = errorList });
                }
            }
            return dictErrors;
        }
    }
}