using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;

namespace ImaginaSoft.Utils
{
    public static class ErrorUtils
    {
       

        public static void SetErrors(object view, List<System.Collections.Generic.KeyValuePair<string, List<string>>> errors)
        {
            PropertyInfo[] properties = view.GetType().GetProperties();


            foreach (System.Collections.Generic.KeyValuePair<string, List<string>> pair in errors)
            {
                foreach (PropertyInfo info in properties)
                {
                    if (info.Name == pair.Key + "_error")
                    {
                        info.SetValue(view, pair.Value[0], null);
                    }
                }
            }

        }

        public static void ResetErrors(object view)
        {
            PropertyInfo[] properties = view.GetType().GetProperties();

            foreach (PropertyInfo info in properties)
            {
                if (info.Name.EndsWith("_error"))
                {
                    info.SetValue(view, string.Empty, null);
                }
            }

        }
    }
}
