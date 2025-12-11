using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.EntityClient;
using System.Text.RegularExpressions;

namespace ImaginaSoft.Utils
{
    public static class UpdateNSStockBD
    {
        //Função para actualizar BD a partir de Script SQL
        static EntityConnectionStringBuilder entityBuilder = null;

        public static void UpdateBD()
        {
            if (File.Exists(Application.StartupPath.ToString() + "\\UpdateNsDB.sql"))
            {
                string EntityConnStr = ConfigurationManager.ConnectionStrings["NSStockEntities"].ConnectionString;
                entityBuilder = new EntityConnectionStringBuilder(EntityConnStr);
                string connStr = entityBuilder.ProviderConnectionString;

                SqlConnection conn = new SqlConnection(connStr);
                conn.Open();
                //FileInfo ficheiro = new FileInfo(Application.StartupPath.ToString() + "\\UpdateNsDB.sql");
                //string scriptText = ficheiro.OpenText().ReadToEnd();
                string scriptText = File.ReadAllText(Application.StartupPath.ToString() + "\\UpdateNsDB.sql", Encoding.GetEncoding("iso-8859-1"));
                //string[] splitter = new string[] { "PROXIMA" };
                //string[] commandTexts = scriptText.Split(splitter, StringSplitOptions.RemoveEmptyEntries);

                string[] SqlLine;
                Regex regex = new Regex("^GO", RegexOptions.IgnoreCase | RegexOptions.Multiline);


                SqlLine = regex.Split(scriptText);

                foreach (string commandText in SqlLine)
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand(commandText, conn);
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception e)
                    {

                    }
                }
                conn.Close();

                File.Delete(Application.StartupPath.ToString() + "\\UpdateNsDB.sql");
            }
        }

        

        //public static String GetTimestamp(DateTime value)
        //{
        //    return GetTimestamp(value, false);
        //}

        //public static String GetTimestamp(DateTime value, bool forNameFile)
        //{
        //    if (forNameFile)
        //        return value.ToString("dd_MM_yyyy_HHmmss");
        //    else
        //        return value.ToString("dd/MM/yyyy HH:mm:ss");
        //}
    }
}
