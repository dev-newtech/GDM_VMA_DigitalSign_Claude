using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public class ObjectTools
    {

        public static T CastObject<T>(object item) where T : class
        {
            if (item is T)
            {
                return (T)item;
            }
            else
            {
                try
                {
                    return (T)Convert.ChangeType(item, typeof(T));
                }
                catch (InvalidCastException)
                {
                    return default(T);
                }
            }
        }

        public static bool IsVmCrossSociete<T>() where T : class
        {
            string vmDataType = typeof(T).Name;
            if (vmDataType == "VMSociete")
                return true;
            else
                return !HasProp<T>(CST_Core.SOCIETE_CODE_FIELD);
        }
        public static string GetModelSocieteCode<T>(T model) where T : class
        {
            return GetPropValue<T>(model, CST_Core.SOCIETE_CODE_FIELD);
        }
        public static void SetModelSocieteCode<T>(T model, string societeCode) where T : class
        {
            if (GetModelSocieteCode<T>(model) == null)
            {
                SetPropValue<T>(model, CST_Core.SOCIETE_CODE_FIELD, societeCode);
            }
        }
        public static bool HasProp<T>(string propName) where T : class
        {
            var propertyInfo = typeof(T).GetProperty(propName);
            if (propertyInfo == null)
                return false;
            return true;
        }

        public static void SetPropValue<T>(T model, string propName, string propValue) where T : class
        {
            if (HasProp<T>(propName))
            {
                var modelProp = model.GetType().GetProperty(propName);
                modelProp?.SetValue(model, propValue);
            }
        }
        public static string GetPropValue<T>(T model, string propName) where T : class
        {
            string modelPropValue = null;
            if (HasProp<T>(propName))
            {
                var modelProp = model.GetType().GetProperty(propName);
                modelPropValue = modelProp?.GetValue(model)?.ToString();
            }
            return modelPropValue;
        }

    }
}
