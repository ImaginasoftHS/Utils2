using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImaginaSoft.Utils
{
    public enum Tipo_Log
    {
        Debug,
        Information,
        Warnings,
        Error,
        Fatal
    }

    public static class UtilsLogging
    {
        private static log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static void EscreveLog(string NomeDaClasse, string metodo, string mensagem)
        {
            EscreveLog(NomeDaClasse, metodo, mensagem, Tipo_Log.Error);
        }

        public static void EscreveLog(string NomeDaClasse, string metodo, string mensagem, Tipo_Log tipo)
        {
            string _mensagem = "[" + NomeDaClasse + "] - [" + metodo + "] -- " + mensagem;
            switch (tipo)
            {
                case Tipo_Log.Debug:
                    log.Debug(_mensagem);
                    break;
                case Tipo_Log.Error:
                    log.Error(_mensagem);
                    break;
                case Tipo_Log.Fatal:
                    log.Fatal(_mensagem);
                    break;
                case Tipo_Log.Information:
                    log.Info(_mensagem);
                    break;
                case Tipo_Log.Warnings:
                    log.Warn(_mensagem);
                    break;
            }
        }

    }
}
