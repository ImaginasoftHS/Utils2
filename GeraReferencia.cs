using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImaginaSoft.Utils
{
    public enum Prefixo_Documento
    {
        [StringValue("GS")]
        GuiaSaida = 1,
        [StringValue("GD")]
        GuiaDevolucao,
        [StringValue("RQ")]
        Requisicao,
        [StringValue("NE")]
        NotaEncomenda
    }

    public static class GeraReferencia
    {
        public static string GetReferenciaProduto(string familiaId, int nextProdutoId)
        {
            //001.0001
            string referencia = string.Empty;

            string _familiaID = familiaId.ToString();

            string _produtoID = nextProdutoId.ToString();


            if (_familiaID.Length <= 2)
            {
                while (_familiaID.Length < 2)
                {
                    _familiaID = "0" + _familiaID;
                }
            }
            if (_produtoID.Length <= 4)
            {
                while (_produtoID.Length < 4)
                {
                    _produtoID = "0" + _produtoID;
                }
            }

            referencia = _familiaID + "." + _produtoID;
            return referencia;

        }

        public static string GetReferenciaGuia_ou_Requisicao(int nextId,Prefixo_Documento Prefixo)
        {
            //00001.2012
            string referencia = string.Empty;


            string _Id = nextId.ToString();



            if (_Id.Length <= 5)
            {
                while (_Id.Length < 5)
                {
                    _Id = "0" + _Id;
                }
            }

            referencia = Prefixo.GetStringValue() + _Id + "." + DateTime.Now.Year.ToString();
            return referencia;

        }

        public static string GetReferencia_DocumentoTransporte(int nextId, string Prefixo, string serie)
        {
            // DT 2013/01
            string referencia = string.Empty;


            string _Id = nextId.ToString();

            if (_Id.Length <= 5)
            {
                while (_Id.Length < 5)
                {
                    _Id = "0" + _Id;
                }
            }

            referencia = Prefixo + " " + (!string.IsNullOrEmpty(serie) ? serie : DateTime.Now.Year.ToString()) + "/" + _Id;
            return referencia;
        }

        public static int GetMaxDocumentNumber(string reference)
        {
            int retval = -1;
            if (!string.IsNullOrEmpty(reference))
            {
                string[] coderef = reference.Split('.');

                //xx00001
                string code = coderef[0];
                string year = coderef[1];

                string strnumber = code.Substring(2);

                retval = int.Parse(strnumber);
            }

            if (retval < 0)
                throw new Exception("Erro na obtenção do codigo maximo!");

            return retval;

        }
    }
}
