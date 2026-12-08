using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Base
{

    public class NeoMinValueAttribute : ValidationAttribute
    {
        private readonly int _minValue;
        private const string CST_VALIDATION_MSG = "La valeur doit être supérieure à {0}";

        public NeoMinValueAttribute(int minValue)
        {
            _minValue = minValue;
        }

        public override bool IsValid(object value)
        {
            return value.GetDecimalValue() >= _minValue;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} : {string.Format(CST_VALIDATION_MSG, _minValue.ToString())}";
        }
    }

    public class NeoMaxValueAttribute : ValidationAttribute
    {
        private readonly int _maxValue;
        private const string CST_VALIDATION_MSG = "La valeur doit être inférieure à {0}";

        public NeoMaxValueAttribute(int maxValue)
        {
            _maxValue = maxValue;
        }

        public override bool IsValid(object value)
        {
            return value.GetDecimalValue() <= _maxValue;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} : {string.Format(CST_VALIDATION_MSG, _maxValue.ToString())}";
        }
    }
}
