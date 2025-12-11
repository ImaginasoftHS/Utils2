using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Drawing;
using System.IO;
using System.Configuration;
using System.ComponentModel;
using System.Data;
using System.Management;

namespace ImaginaSoft.Utils
{

    public enum EstadoDocumento
    {
        Aberta,
        AbertaDocumento,
        Fechada,
        FechadaDocumento
    }

    public enum NomeRelatorio
    {
        [StringValue("REQUISICAO")]
        Requisicao = 1,
        [StringValue("NOTAENCOMENDA")]
        NotaEncomenda,
        [StringValue("GUIASAIDA")]
        GuiaSaida,
        [StringValue("NOTADEVOLUCAO")]
        NotaDevolucao,
        [StringValue("GUIATRANSPORTE")]
        GuiaTransporte,
    }



    public enum Produto_UnidadeMedida
    {
        [StringValue("E")]
        Embalagem = 1,
        [StringValue("U")]
        Unidade
    }

    public enum TipoMovimentacao
    {
        [StringValue("E")]
        Embalagem = 1,
        [StringValue("U")]
        Unidade
    }

    public enum Stock_Movimentacao_Tipo
    {
        //e,s,d,m
        [StringValue("E")]
        EntradaStock = 1,
        [StringValue("S")]
        SaidaStock,
        [StringValue("D")]
        DevolucaoStock,
        [StringValue("M")]
        MovimentoIterno,
        [StringValue("I")]
        Insercao,
        [StringValue("R")]
        Retirar,

    }

    public enum Estado_PagamentoFatura
    {
        [StringValue("Pago")]
        Pago = 137,
        [StringValue("Não Pago")]
        NaoPago = 138,
    }

    public enum Estado_Requisicao
    {
        [StringValue("Aberto")]
        Aberto = 119,
        [StringValue("Pendente")]
        Pendente = 120,
        [StringValue("Efectivado")]
        Efectivado = 121,
        [StringValue("Anulado")]
        Anulado = 122
    }

    public enum EstadoParametro_DocumentoTransporte
    {
        [StringValue("Aberto")]
        Aberto = 123,
        [StringValue("Fechado")]
        Fechado = 124,
        [StringValue("Submetido")]
        Submetido = 132,
        [StringValue("Anulado")]
        Anulado = 133,
    }

    public enum NumVias_Documento
    {
        [StringValue("2ª Via")]
        SegundaVia = 1,
        [StringValue("3ª Via")]
        TerceiraVia = 2,
        [StringValue("4ª Via")]
        QuartaVia = 3,
        [StringValue("5ª Via")]
        QuintaVia = 4,
    }

    public enum DTUnidade_Medida
    {
        [StringValue("Embalagem")]
        Embalagem = 74,
        [StringValue("Unidade")]
        Unidade = 72,
    }

    public static class Utils
    {
        //pode ser lido do app.config
        public static int CONST_ID_STOCKGERAL = GetIDStockGeral();

        public static int CONST_ID_CCUSTO_DEFEITO = GetIDCentroCustoDefeito();

        private static int GetIDStockGeral()
        {
            int ID = 0;
            if (ConfigurationManager.AppSettings["ID_STOCK_GERAL"] != null)
                int.TryParse(ConfigurationManager.AppSettings["ID_STOCK_GERAL"].ToString(), out ID);

            if (ID == 0)
                ID = 1;

            return ID;
        }

        private static int GetIDCentroCustoDefeito()
        {
            int ID = 0;
            if (ConfigurationManager.AppSettings["ID_STOCK_DEFEITO"] != null)
                int.TryParse(ConfigurationManager.AppSettings["ID_STOCK_DEFEITO"].ToString(), out ID);

            if (ID == 0)
                ID = GetIDStockGeral();

            return ID;
        }


        public static string imagemDefaultCaminho = "";

        public static List<UnidadeMedida> getUnidadeMedidaList()
        {
            List<UnidadeMedida> list = new List<UnidadeMedida>();
            list.Add(new UnidadeMedida { Value = "U", Descricao = "Unidade" });
            list.Add(new UnidadeMedida { Value = "E", Descricao = "Embalagem" });

            return list;
        }

        public static String GetTimestamp(DateTime value)
        {
            return GetTimestamp(value, false);
        }

        public static String GetTimestamp(DateTime value, bool forNameFile)
        {
            if (forNameFile)
                return value.ToString("dd_MM_yyyy_HHmmss");
            else
                return value.ToString("dd/MM/yyyy HH:mm:ss");
        }


        ////Para carregar nas lookupedits as colunas agrupaveis
        //public class ListaColunasAgrupa : System.Collections.CollectionBase
        //{
        //    public ColunasAgrupa this[int index]
        //    {
        //        get { return (ColunasAgrupa)(List[index]); }
        //        set { List[index] = value; }
        //    }

        //    public int Add(ColunasAgrupa value)
        //    {
        //        return List.Add(value);
        //    }
        //}
        //public class ColunasAgrupa
        //{
        //    private string name;
        //    public ColunasAgrupa(string _name)
        //    {
        //        name = _name;
        //    }

        //    public string Name
        //    {
        //        get { return name; }
        //        set { name = value; }
        //    }
        //}



        public static string FormataNomeSemAcentos(string StringOriginal)
        {
            string StringFinal = "";
            StringFinal = StringOriginal.Translate("ÁÀÃÂÄÉÈÊËÍÌÎÏÓÒÕÔÖÚÙÛÜÇÑ", "AAAAAEEEEIIIIOOOOOUUUUCN");
            return StringFinal;
        }


        /// <summary>
        /// Will get the string value for a given enums value, this will
        /// only work if you assign the StringValue attribute to
        /// the items in your enum.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetStringValue(this Enum value)
        {
            // Get the type
            Type type = value.GetType();

            // Get fieldinfo for this type
            FieldInfo fieldInfo = type.GetField(value.ToString());

            // Get the stringvalue attributes
            StringValueAttribute[] attribs = fieldInfo.GetCustomAttributes(
                typeof(StringValueAttribute), false) as StringValueAttribute[];

            // Return the first if there was a match.
            return attribs.Length > 0 ? attribs[0].StringValue : null;
        }


        public static global::System.Drawing.Image getImagem(string p)
        {
            return null;
        }

        public static Image byteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }

        public static byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }


        public static DataTable ToDataTable<T>(this IList<T> data)
        {
            PropertyDescriptorCollection properties =
                TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;
        }

        public static void ByteToFile(byte[] b, string filename)
        {
            //Convert Byte[] b into File Hiren.jpg
            File.WriteAllBytes(filename, b);
        }

        public static byte[] FileToByte(string filename)
        {
            //Convert File into Byte[]           
            byte[] b = File.ReadAllBytes(filename);
            return b;
        }


        public static void FirstAndLastDayOfMonth(DateTime date, out DateTime first, out DateTime last)
        {
            first = new DateTime(date.Year, date.Month, 1);
            DateTime nextFirst;
            if (first.Month == 12) nextFirst = new DateTime(first.Year + 1, 1, 1);
            else nextFirst = new DateTime(first.Year, first.Month + 1, 1);
            last = nextFirst.AddDays(-1);
        }
        



    }

    /// <summary>
    /// This attribute is used to represent a string value
    /// for a value in an enum.
    /// </summary>
    public class StringValueAttribute : Attribute
    {

        #region Properties

        /// <summary>
        /// Holds the stringvalue for a value in an enum.
        /// </summary>
        public string StringValue { get; protected set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Constructor used to init a StringValue Attribute
        /// </summary>
        /// <param name="value"></param>
        public StringValueAttribute(string value)
        {
            this.StringValue = value;
        }

        #endregion

    }

    //Classes de apoio: 


    public class UnidadeMedida
    {
        public string Value { get; set; }
        public string Descricao { get; set; }
    }

    //Para carregar nas lookupedits as colunas agrupaveis
    public class ListaColunasAgrupa : System.Collections.CollectionBase
    {
        public ColunasAgrupa this[int index]
        {
            get { return (ColunasAgrupa)(List[index]); }
            set { List[index] = value; }
        }

        public int Add(ColunasAgrupa value)
        {
            return List.Add(value);
        }
    }
    public class ColunasAgrupa
    {
        private string name;
        public ColunasAgrupa(string _name)
        {
            name = _name;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
    }


    public class LoteDeProduto
    {
        public string Lote { get; set; }
        public DateTime DataValidade { get; set; }
    }


    public class RetornoPesquisaInvntario
    {
        public bool Existe { get; set; }
        public string ReferenciaEAN { get; set; }
        public System.Collections.IList InventarioList { get; set; }

    }


}
