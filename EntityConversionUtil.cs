using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.ComponentModel;
using System.Data.Objects.DataClasses;

namespace ImaginaSoft.Utils
{
    public static class EntityConversionUtil
    {
        public static void PassDataFromTo(object objectFrom, object objectTo)
        {
            PropertyInfo[] propertiesFom = objectFrom.GetType().GetProperties();
            PropertyInfo[] propertiesTo = objectTo.GetType().GetProperties();

            foreach (PropertyInfo infoFrom in propertiesFom)
            {
                foreach (PropertyInfo infoTo in propertiesTo)
                {
                    if (!infoFrom.PropertyType.Name.Contains("EntityCollection") && !infoTo.Name.EndsWith("Reference") && infoTo.Name != "EntityKey" && infoTo.Name != GetKeyPropertyName(objectTo) && infoTo.Name == infoFrom.Name && infoTo.CanWrite && infoFrom.CanRead)
                    {
                        if (infoFrom.GetValue(objectFrom, null) != null)
                            infoTo.SetValue(objectTo, infoFrom.GetValue(objectFrom, null), null);
                    }
                }
            }

        }

       

        public static string GetKeyPropertyName(object obj)
        {
            string retVal = string.Empty;

            PropertyInfo[] props = obj.GetType().GetProperties();
            foreach (PropertyInfo prop in props)
            {
                object[] atts = prop.GetCustomAttributes(true);
                foreach (object att in atts)
                {
                    if (att.GetType() == typeof(EdmScalarPropertyAttribute))
                    {
                        if (((EdmScalarPropertyAttribute)att).EntityKeyProperty)
                        {
                            retVal = prop.Name;
                            break;
                        }

                    }
                }
            }
            return retVal;
        }
        


        public static void PassDataFromToTypeDescriptor(object objectFrom, object objectTo)
        {
            PropertyDescriptorCollection propsFrom = TypeDescriptor.GetProperties(objectFrom);
            PropertyDescriptorCollection propsTo = TypeDescriptor.GetProperties(objectTo);

            foreach (PropertyDescriptor pdFrom in propsFrom)
            {
                foreach (PropertyDescriptor pdTo in propsTo)
                {
                    if (!pdTo.Name.EndsWith("Reference") && pdTo.Name != "EntityKey" && pdTo.Name == pdFrom.Name)
                    {
                        pdTo.SetValue(objectTo, pdFrom.GetValue(objectFrom));
                    }
                }
            }
        }
    }
}
