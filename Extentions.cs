using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Data.Objects;
using System.Configuration;
using System.Diagnostics;

namespace ImaginaSoft.Utils
{
    public static class StringExtensions
    {
        public static string Translate(this string source, string from, string to)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(from))
            {
                return source;
            }

            return string.Join("", source.ToCharArray()
                                       .Select(c => Translate(c, from, to))
                                       .Where(c => c != null)
                                       .ToArray());
        }

        private static string Translate(char c, string from, string to)
        {
            int i = from != null ? from.IndexOf(c) : -1;
            if (i >= 0)
            {
                return (to != null && to.Length > i)
                          ? to[i].ToString()
                          : null;
            }
            else
            {
                return c.ToString();
            }
        }

        //public static string RemoveDiacritics(this String s)
        //{
        //    String normalizedString = s.Normalize(NormalizationForm.FormD);
        //    StringBuilder stringBuilder = new StringBuilder();

        //    for (int i = 0; i < normalizedString.Length; i++)
        //    {
        //        Char c = normalizedString[i];
        //        if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
        //            stringBuilder.Append(c);
        //    }

        //    return stringBuilder.ToString();
        //}

        public static string RemoveDiacritics(this string stIn)
        {
            string stFormD = stIn.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();

            for (int ich = 0; ich < stFormD.Length; ich++)
            {
                UnicodeCategory uc = CharUnicodeInfo.GetUnicodeCategory(stFormD[ich]);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(stFormD[ich]);
                }
            }

            return (sb.ToString().Normalize(NormalizationForm.FormC));
        }

    }

    public static class EntityFrameworkExtentions
    {
        private const string debugSeperator = "-------------------------------------------------------------------------------";

        public static IQueryable<T> TraceQuery<T>(IQueryable<T> query)
        {

            if (query != null)
            {
                ObjectQuery<T> objectQuery = query as ObjectQuery<T>;
                if (objectQuery != null && Boolean.Parse(ConfigurationManager.AppSettings["Debugging"]))
                {
                    StringBuilder queryString = new StringBuilder();
                    queryString.Append(Environment.NewLine)
                        .AppendLine(debugSeperator)
                        .AppendLine("QUERY GENERATED...")
                        .AppendLine(debugSeperator)
                        .AppendLine(objectQuery.ToTraceString())
                        .AppendLine(debugSeperator)
                        .AppendLine(debugSeperator)
                        .AppendLine("PARAMETERS...")
                        .AppendLine(debugSeperator);
                    foreach (ObjectParameter parameter in objectQuery.Parameters)
                    {
                        queryString.Append(String.Format("{0}({1}) \t- {2}", parameter.Name, parameter.ParameterType, parameter.Value)).Append(Environment.NewLine);
                    }
                    queryString.AppendLine(debugSeperator).Append(Environment.NewLine);
                    Console.WriteLine(queryString);
                    Trace.WriteLine(queryString);
                }
            }

            return query;
        }
    }
}
