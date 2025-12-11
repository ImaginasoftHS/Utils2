using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImaginaSoft.Utils
{
    public static class MathUtils
    {


        public static decimal CalculaValorFinal(decimal PrecoUnitario, decimal PercentagemDesconto, decimal PercentagemIva, bool IvaIncluido)
        {
            decimal _totalIva = 0;
            return CalculaValorFinal(PrecoUnitario, PercentagemDesconto, PercentagemIva, IvaIncluido, out _totalIva);
        }
        public static decimal CalculaValorFinal(decimal PrecoUnitario, decimal PercentagemDesconto, decimal PercentagemIva, bool IvaIncluido, out decimal _totalIva)
        {
            decimal tmpPrecoUnitario = PrecoUnitario;
            if (IvaIncluido)
            {
                //tmpPrecoUnitario -= Math.Round( (PrecoUnitario) * (PercentagemIva / 100),6);
                tmpPrecoUnitario = (PrecoUnitario * 1 /*100%*/) / ((100 + PercentagemIva) / 100);
            }

            decimal desconto = tmpPrecoUnitario * (PercentagemDesconto / 100);
            decimal TotalIva = (tmpPrecoUnitario - desconto) * (PercentagemIva / 100);
            _totalIva = TotalIva;
            return tmpPrecoUnitario - desconto + TotalIva;
        }



        //public static decimal CalculaValorFinal(decimal PrecoUnitario, decimal PercentagemDesconto, decimal PercentagemIva, bool IvaIncluido)
        //{
        //    decimal tmpPrecoUnitario = PrecoUnitario;
        //    if (IvaIncluido)
        //    {
        //        //tmpPrecoUnitario -= Math.Round( (PrecoUnitario) * (PercentagemIva / 100),6);
        //        tmpPrecoUnitario = (PrecoUnitario * 1 /*100%*/) / ((100 + PercentagemIva) / 100);
        //    }

        //    decimal desconto = tmpPrecoUnitario * (PercentagemDesconto / 100);
        //    decimal TotalIva = (tmpPrecoUnitario - desconto) * (PercentagemIva / 100);
        //    return tmpPrecoUnitario - desconto + TotalIva;
        //}

        public static double dateDiff(int interval, DateTime date1, DateTime date2)
        {
            TimeSpan tsDuration;
            tsDuration = date2 - date1;

            if (interval == 0)
            {
                // Resultado em Dias
                return Convert.ToDouble(tsDuration.Days);
            }
            else if (interval == 1)
            {
                // Resultado em Meses
                return Convert.ToDouble((Convert.ToDouble(tsDuration.Days) / 365) * 12);
            }
            else if (interval == 2)
            {
                // Resultado em Anos
                return Convert.ToDouble((Convert.ToDouble(tsDuration.Days) / 365));
            }
            else
            {
                return 0;
            }
        }


    }
}
