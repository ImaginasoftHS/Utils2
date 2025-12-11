using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImaginaSoft.Utils
{
	public sealed class RemoteControl{

		public static void StartUp (){
			try{
				string homedir = System.IO.Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);
				string freetables = "Provider=VFPOLEDB.1;Data Source=" + homedir + ";Mode=Share Deny None;Extended Properties=\"\";User ID=\"\";Mask Password=False;Cache Authentication=False;Encrypt Password=False;Collating Sequence=MACHINE;DSN=\"\"";

				System.Data.OleDb.OleDbConnection _ftconnection = new System.Data.OleDb.OleDbConnection(freetables);

				_ftconnection.Open();
				if (_ftconnection.State == System.Data.ConnectionState.Open){
					System.Data.OleDb.OleDbCommand _ftcommand = _ftconnection.CreateCommand();
					_ftcommand.CommandText = "SELECT PREFIXODBF FROM USRCFG.DBF";
					string dbpath = (string)_ftcommand.ExecuteScalar();
					_ftconnection.Close();
					ShowADME(dbpath.Trim() + (dbpath.EndsWith (System.IO.Path.DirectorySeparatorChar.ToString ()) ? "NSDente.dbc" : "\\NSDente.dbc"));
				}else{
                    throw new Exception("A aplicação não foi capaz de se conectar com sucesso á base de dados.");
					//System.Windows.Forms.MessageBox.Show("A aplicação não foi capaz de se conectar com sucesso á base de dados.", "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
					return;					
				}

			}catch (System.Exception ex){
                throw new Exception("A aplicação não foi capaz de se conectar com sucesso á base de dados.");
				//System.Windows.Forms.MessageBox.Show("A aplicação não foi capaz de se conectar com sucesso á base de dados.", "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
				//System.Windows.Forms.MessageBox.Show(ex.Message, "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

				return;
			}
		}

		public static void ShowADME(string dbpath){
			Database.DatabasePath = dbpath;

			//Skybound.VisualStyles.VisualStyleProvider.EnableVisualStyles ();
            //Form1 newfrm = new Form1();

			//System.Windows.Forms.Application.Run(newfrm);
		}

	}


}
