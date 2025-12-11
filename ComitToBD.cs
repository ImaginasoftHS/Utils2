using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImaginaSoft.Utils
{
    public static class ComitToBD
    {
        public static decimal DevolveVendas(int IDSala, string  dtDataIni, string dtDataFim )
        {          
                string query = "";

                try
                {
                    query = "Exec nsRetornaValorSala(" + IDSala  + ",'" +
                     dtDataIni + "','" + dtDataFim + "')";  


                    object returneddata = Database.ExecuteQueryScalar(query);
                    if (returneddata == DBNull.Value || returneddata == null)
                    {

                        return 0;
                    }
                    else
                    {
                        decimal value = (decimal)returneddata;

                        return value;
                      
                    }

                }
                catch (Exception ex)
                {
                    return 0;
                }
            
        }

       
    }
}
