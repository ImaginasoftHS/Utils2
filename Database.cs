using System;

namespace ImaginaSoft.Utils
{

    public sealed class Database
    {

        private Database()
        {
        }

        private static string _databasepath;
        public static string DatabasePath
        {
            get { return _databasepath; }
            set { _databasepath = value; }
        }

        public static System.Data.OleDb.OleDbConnection Connect()
        {
            string connectionstring = "Provider=VFPOLEDB.1;Data Source=" + _databasepath + ";Mode=Share Deny None;Extended Properties=\"\";User ID=\"\";Mask Password=False;Cache Authentication=False;Encrypt Password=False;Collating Sequence=MACHINE;DSN=\"\"";
            System.Data.OleDb.OleDbConnection connection = new System.Data.OleDb.OleDbConnection(connectionstring);

            try
            {
                connection.Open();
                if (connection.State != System.Data.ConnectionState.Open)
                {
                    //System.Windows.Forms.MessageBox.Show("Connecção á base de dados falhada!", "Aviso", System.Windows.Forms.MessageBoxButtons.OK);
                    return null;
                }

                return connection;
            }
            catch
            {
                //System.Windows.Forms.MessageBox.Show("Connecção á base de dados falhada!", "Aviso", System.Windows.Forms.MessageBoxButtons.OK);
                return null;
            }
        }

        public static System.Data.DataTable ExecuteQuery(string expression)
        {
            System.Data.OleDb.OleDbConnection conn = Connect();
            if (conn == null) return null;

            System.Data.OleDb.OleDbCommand command = conn.CreateCommand();
            command.CommandText = expression;

            System.Data.OleDb.OleDbDataAdapter adapter = new System.Data.OleDb.OleDbDataAdapter(command);
            System.Data.DataTable restable = new System.Data.DataTable("Results");
            adapter.Fill(restable);

            adapter.Dispose();
            command.Dispose();
            conn.Close();
            conn.Dispose();

            if (restable == null) return null;
            if (restable.Rows.Count == 0) return null;

            return restable;
        }

        public static System.Data.DataTable ExecuteQuery(string expression, string tablename)
        {
            System.Data.OleDb.OleDbConnection conn = Connect();
            if (conn == null) return null;

            System.Data.OleDb.OleDbCommand command = conn.CreateCommand();
            command.CommandText = expression;

            System.Data.OleDb.OleDbDataAdapter adapter = new System.Data.OleDb.OleDbDataAdapter(command);
            System.Data.DataTable restable = new System.Data.DataTable(tablename);
            adapter.Fill(restable);

            adapter.Dispose();
            command.Dispose();
            conn.Close();
            conn.Dispose();

            if (restable == null) return null;
            if (restable.Rows.Count == 0) return null;

            return restable;
        }

        public static object ExecuteQueryScalar(string expression)
        {
            System.Data.OleDb.OleDbConnection conn = Connect();
            if (conn == null) return null;

            System.Data.OleDb.OleDbCommand command = conn.CreateCommand();
            command.CommandText = expression;

            object res = command.ExecuteScalar();

            command.Dispose();
            conn.Close();
            conn.Dispose();

            return res;
        }

        public static int ExecuteNonQuery(string expression)
        {
            System.Data.OleDb.OleDbConnection conn = Connect();
            if (conn == null) return -1;

            System.Data.OleDb.OleDbCommand command = conn.CreateCommand();
            command.CommandText = expression;

            int numrows = command.ExecuteNonQuery();

            command.Dispose();
            conn.Close();
            conn.Dispose();

            return numrows;
        }

        public static int ExecuteNonQuery(string expression, System.Data.OleDb.OleDbConnection connection)
        {
            System.Data.OleDb.OleDbCommand command = connection.CreateCommand();
            command.CommandText = expression;

            int numrows = command.ExecuteNonQuery();

            command.Dispose();

            return numrows;
        }

        public static int ExecuteNonQuery(string expression, System.Data.OleDb.OleDbConnection connection, System.Data.OleDb.OleDbTransaction transaction)
        {
            System.Data.OleDb.OleDbCommand command = connection.CreateCommand();
            command.CommandText = expression;
            command.Transaction = transaction;

            int numrows = command.ExecuteNonQuery();

            command.Dispose();

            return numrows;
        }
    }
}
