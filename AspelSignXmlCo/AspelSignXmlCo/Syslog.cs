//using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AspelSignXmlCo
{
    public static class Syslog
        {
           // private static Logger logger = NLog.LogManager.GetCurrentClassLogger();
            private static bool bEscribirLog = true;

            static Syslog()
            {
                //try
                //{
                //    string strOpcionEscribirLog = ConfigurationManager.AppSettings["EscribirLogs"];
                //    bEscribirLog = Convert.ToBoolean(strOpcionEscribirLog);
                //}
                //catch (Exception)
                //{
                //    bEscribirLog = true;
                //}
            }

            public static void Info(string strMensaje)
            {
                if (!bEscribirLog)
                    return;

                //logger.Info(strMensaje);
            }

            public static void Warn(string strMensaje)
            {
                if (!bEscribirLog)
                    return;

                //logger.Warn(strMensaje);
            }

            public static void Debug(string strMensaje)
            {
                if (!bEscribirLog)
                    return;

               // logger.Debug(strMensaje);
            }

            public static void Error(string strMensaje)
            {
                if (!bEscribirLog)
                    return;

               // logger.Error(strMensaje);
            }

            public static void Trace(string strMensaje)
            {
                if (!bEscribirLog)
                    return;

               // logger.Trace(strMensaje);
            }

            public static void Fatal(string strMensaje)
            {
                if (!bEscribirLog)
                    return;

                //logger.Fatal(strMensaje);
            }
        
    }
}
