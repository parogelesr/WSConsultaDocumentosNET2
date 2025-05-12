using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibUtileriasCO.XSD_Nomina;
using System.Security.Cryptography;
using LibUtileriasCO.Entidades.Propiedades;
using System.Globalization;

namespace LibUtileriasCO
{
    /// <summary>
    /// Proporciona métodos para la generación del CUNE.
    /// </summary>
    public class CUNE
    {
        public string strCune = string.Empty;
        public string StrQRCode = string.Empty;

        // RRPC|19-10-2021|PC-1465|Se agrega parámetro AStrClaveTecnica.
        /// <summary>
        /// Crea una instancia de <see cref="CUNE"/> con el objeto de <see cref="NominaIndividualType"/> especificado.
        /// </summary>
        /// <param name="ADocumentoNomina">Objeto que representa la nómina individual.</param>
        /// <param name="AStrPinSW">Pin del sowftware.</param>
        /// <param name="AStrClaveTecnica">Clave técnica para genración del QR.</param>
        public CUNE(NominaIndividualType ADocumentoNomina, string AStrPinSW, string AStrClaveTecnica = null)
        {
            var listCune = GeneraCuneQRNominaIndividual(ADocumentoNomina, AStrPinSW, AStrClaveTecnica);
            strCune = listCune[0];
            StrQRCode = listCune[1];
        }


        /// <summary>
        /// Crea una instancia de <see cref="CUNE"/> con el objeto de <see cref="NominaIndividualDeAjusteType"/>, 
        /// PIN de sowtware y opción de nómina de ajuste especificados.
        /// </summary>
        /// <param name="ADocumentoNomina">Objeto que representa la nómina individual.</param>
        /// <param name="AStrPinSW">Pin del sowftware.</param>
        /// <param name="AStrClaveTecnica">Clave técnica para genración del QR.</param>
        public CUNE(NominaIndividualDeAjusteType ADocumentoNomina, string AStrPinSW, string AStrClaveTecnica = null)  // RRPC|20-04-2021|PC-1287|Se retira parámetro AEnumOpcionNominaDeAjuste.
        {
            List<string> listCune;

            // RRPC|20-04-2021|PC-1287|Se corrgie generación del CUNE, para la nómina individual de Ajuste.
            if (ADocumentoNomina.TipoNota == TipoNotaNominaIndividualDeAjuste.Reemplazar)
            {
                listCune = GeneraCuneQRNominaIndividualDeAjuste_OpcionReemplazar(ADocumentoNomina, AStrPinSW, AStrClaveTecnica);
            }else
            {
                listCune = GeneraCuneQRNominaIndividualDeAjuste_OpcionEliminar(ADocumentoNomina, AStrPinSW, AStrClaveTecnica);
            }
             
            strCune = listCune[0];
            StrQRCode = listCune[1];
        }

        // RRPC|19-10-2021|PC-1465|Se agrega parámetro AStrClaveTecnica.
        /// <summary>
        /// Genera el CUNE con propiedades del documento especificado.
        /// </summary>
        /// <param name="ADocumentoNomina">Documento como instancia de <see cref="NominaIndividualType"/></param>
        /// <param name="AStrPinSW">Pin del sofwtare</param>
        /// <param name="AStrClaveTecnica">Clave técnica para generar CUNE y QR.</param>
        /// <returns></returns>
        private List<string> GeneraCuneQRNominaIndividual(NominaIndividualType ADocumentoNomina, string AStrPinSW, string AStrClaveTecnica = null)
        {
            var listResultado = new List<string>();

            var NumNE = ADocumentoNomina.NumeroSecuenciaXML.Numero;
            var FecNE = ADocumentoNomina.InformacionGeneral.FechaGen.ToString("yyyy-MM-dd");
            var HorNE = ADocumentoNomina.InformacionGeneral.HoraGen.ToString("HH:mm:sszzz");

            var ValDev = ADocumentoNomina.DevengadosTotal;            
            var ValDed = ADocumentoNomina.DeduccionesTotal;
            //var ValTolNE = Math.Round(ValDev - ValDed, 2); // RRPC|29-04-2021|PC-1311
            var ValTol = ADocumentoNomina.ComprobanteTotal;
            string StrValDev = (ValDev == 0) ? "0.00" : DevuelveConversionCadena(ValDev.ToString()); //LCY|11/08/2021|PC-1400
            string StrValDed = (ValDed == 0) ? "0.00" : DevuelveConversionCadena(ValDed.ToString()); //LCY|11/08/2021|PC-1400
            string StrValTol = (ValTol == 0) ? "0.00" : DevuelveConversionCadena(ValTol.ToString()); //LCY|11/08/2021|PC-1400

            var NitNE = ADocumentoNomina.Empleador.NIT;
            var DocEmp = ADocumentoNomina.Trabajador.NumeroDocumento;
            var TipoXML = ADocumentoNomina.InformacionGeneral.TipoXML;
            var TipAmb = ADocumentoNomina.InformacionGeneral.Ambiente;

            
            // Inicia|RRPC|19-10-2021|PC-1465
            string strCune = "", strCadenaQR = "";

            if (AStrClaveTecnica == "impreso")
            {
                strCune = ADocumentoNomina.InformacionGeneral.CUNE;
                strCadenaQR =
                    "NumNIE:" + ADocumentoNomina.NumeroSecuenciaXML.Numero +
                    "\nFecNIE:" + ADocumentoNomina.InformacionGeneral.FechaGen.ToString("yyyy-MM-dd") +
                    "\nHorNIE:" + ADocumentoNomina.InformacionGeneral.HoraGen.ToString("HH:mm:sszzz") +
                    "\nNitNIE:" + ADocumentoNomina.Empleador.NIT +
                    "\nDocEmp:" + ADocumentoNomina.Trabajador.NumeroDocumento +
                    "\nValDev:" + DevuelveConversionCadena(ADocumentoNomina.DevengadosTotal.ToString()) +
                    "\nValDed:" + DevuelveConversionCadena(ADocumentoNomina.DeduccionesTotal.ToString()) +
                    "\nValTol:" + DevuelveConversionCadena(ADocumentoNomina.ComprobanteTotal.ToString()) +
                    "\nCUNE:" + ADocumentoNomina.InformacionGeneral.CUNE +
                    "\nQRCode:" + ADocumentoNomina.CodigoQR;
            }
            else
            {
                strCune = NumNE + FecNE + HorNE + StrValDev + StrValDed + StrValTol + NitNE + DocEmp + TipoXML + AStrPinSW + TipAmb; //LCY|11/0/2021|PC-1400
                strCune = EncriptaCadena(strCune);
            }

            byte[] utf8Bytes = Encoding.UTF8.GetBytes(strCadenaQR);
            strCadenaQR = Encoding.UTF8.GetString(utf8Bytes);

            listResultado.Add(strCune);
            listResultado.Add(strCadenaQR);
            // Termina|RRPC|19-10-2021|PC-1465

            return listResultado;
        }

        // RRPC|20-04-2021|PC-1287|Se acceso a pública.
        public static string EncriptaCadena(string AStrCune)
        {
            byte[] arrByteData = Encoding.UTF8.GetBytes(AStrCune);            
            SHA384 sha384M = new SHA384Managed();
            byte[] arrByteResult = sha384M.ComputeHash(arrByteData);
            StringBuilder sbCadena = new StringBuilder();

            foreach (byte c in arrByteResult)
            {
                sbCadena.AppendFormat("{0:x2}", c);
            }

            return sbCadena.ToString();
        }

        /// <summary>
        /// Añade el CUNE al XML de nómina.
        /// </summary>
        /// <param name="ADocumentoNomina">Documento como instancia de <see cref="NominaIndividualType"/>.</param>
        /// <param name="AStrCune">Cadena CUNE.</param>
        /// <param name="AStrAmbiente">Ambiente destino de ejecución.</param>
        /// <returns></returns>
        public static NominaIndividualType AddCune(NominaIndividualType ADocumentoNomina, string AStrCune, string AStrAmbiente)
        {
            ADocumentoNomina.InformacionGeneral.CUNE = AStrCune;
            ADocumentoNomina.InformacionGeneral.EncripCUNE = "CUNE-SHA384"; // RRPC|20-04-2021|pC-1287

            return ADocumentoNomina;
        }

        /*!
         * \brief AddCune
         * \datails Añade el CUNE al XML de nómina individual de ajuste.
         * \author Ricardo Raymundo Pacab Canul
         * \version 1.00.1
         * \date 17/03/2021
         * @param[in] NominaIndividualDeAjusteType ADocumentoNomina, Documento como instancia de NominaIndividualDeAjusteType.
         * @param[in] string AStrCune, Cadena CUNE.
         * @param[in] string AStrAmbiente, Ambiente destino de ejecución.
         * @param[out] OpcionNominaIndividualDeAjuste, es la instancia de NominaIndividualDeAjusteType proporcionada con el CUNE agregado.
         */
        // RRPC|20-04-2021|C-1287|Se retira parámetro AEnumOpcionNominaDeAjuste.
        /// <summary>
        /// Añade el CUNE al XML de nómina individual de ajuste.
        /// </summary>
        /// <param name="ADocumentoNomina">Documento como instancia de <see cref="NominaIndividualDeAjusteType"/>.</param>
        /// <param name="AStrCune">Cadena CUNE.</param>
        /// <param name="AStrAmbiente">Ambiente destino de ejecución.</param>        
        /// <returns>Devuelve la instancia de NominaIndividualDeAjusteType proporcionada con el CUNE agregado.</returns>
        public static NominaIndividualDeAjusteType AddCune(NominaIndividualDeAjusteType ADocumentoNomina, string AStrCune, string AStrAmbiente)
        {            
            if (ADocumentoNomina.TipoNota == TipoNotaNominaIndividualDeAjuste.Reemplazar) // RRPC|20-04-2021|C-1287|Se modifica condición.
            {
                ADocumentoNomina.Reemplazar.InformacionGeneral.CUNE = AStrCune;
                ADocumentoNomina.Reemplazar.InformacionGeneral.EncripCUNE = "CUNE-SHA384"; // RRPC|20-04-2021|PC-1287
            }
            else
            {
                ADocumentoNomina.Eliminar.InformacionGeneral.CUNE = AStrCune;
                ADocumentoNomina.Eliminar.InformacionGeneral.EncripCUNE = "CUNE-SHA384"; // RRPC|20-04-2021|PC-1287
            }

            return ADocumentoNomina;
        }

        private List<string> GeneraCuneQRNominaIndividualDeAjuste_OpcionReemplazar(
            NominaIndividualDeAjusteType ADocumentoNomina, string AStrPinSW, string AStrClaveTecnica)
        {
            var listResultado = new List<string>();

            var NumNE = ADocumentoNomina.Reemplazar.NumeroSecuenciaXML.Numero;
            var FecNE = ADocumentoNomina.Reemplazar.InformacionGeneral.FechaGen.ToString("yyyy-MM-dd");
            var HorNE = ADocumentoNomina.Reemplazar.InformacionGeneral.HoraGen.ToString("HH:mm:sszzz");

            var ValDev = ADocumentoNomina.Reemplazar.DevengadosTotal;
            var ValDed = ADocumentoNomina.Reemplazar.DeduccionesTotal;
            //var ValTolNE = Math.Round(ValDed - ValDed, 2); // RRPC|29-04-2021|PC-1311

            var ValTol = ADocumentoNomina.Reemplazar.ComprobanteTotal;

            string StrValDev = (ValDev == 0) ? "0.00" : DevuelveConversionCadena(ValDev.ToString()); //LCY|11/08/2021|PC-1400
            string StrValDed = (ValDed == 0) ? "0.00" : DevuelveConversionCadena(ValDed.ToString()); //LCY|11/08/2021|PC-1400
            string StrValTol = (ValTol == 0) ? "0.00" : DevuelveConversionCadena(ValTol.ToString()); //LCY|11/08/2021|PC-1400

            var NitNE = ADocumentoNomina.Reemplazar.Empleador.NIT;
            var DocEmp = ADocumentoNomina.Reemplazar.Trabajador.NumeroDocumento;
            var TipoXML = ADocumentoNomina.Reemplazar.InformacionGeneral.TipoXML;
            var TipAmb = ADocumentoNomina.Reemplazar.InformacionGeneral.Ambiente;

            // Inicia|RRPC|19-10-2021|PC-1465
            string strCune = "", strCadenaQR = "";

            if (AStrClaveTecnica == "impreso")
            {
                strCune = ADocumentoNomina.Reemplazar.InformacionGeneral.CUNE;
                strCadenaQR =
                    "NumNIE:" + ADocumentoNomina.Reemplazar.NumeroSecuenciaXML.Numero +
                    "\nFecNIE:" + ADocumentoNomina.Reemplazar.InformacionGeneral.FechaGen.ToString("yyyy-MM-dd") +
                    "\nHorNIE:" + ADocumentoNomina.Reemplazar.InformacionGeneral.HoraGen.ToString("HH:mm:sszzz") +
                    "\nTipoNota:" + ADocumentoNomina.TipoNota +
                    "\nNitNIE:" + ADocumentoNomina.Reemplazar.Empleador.NIT +
                    "\nDocEmp:" + ADocumentoNomina.Reemplazar.Trabajador.NumeroDocumento +
                    "\nValDev:" + DevuelveConversionCadena(ADocumentoNomina.Reemplazar.DevengadosTotal.ToString()) +
                    "\nValDed:" + DevuelveConversionCadena(ADocumentoNomina.Reemplazar.DeduccionesTotal.ToString()) +
                    "\nValTol:" + DevuelveConversionCadena(ADocumentoNomina.Reemplazar.ComprobanteTotal.ToString()) +
                    "\nCUNE:" + ADocumentoNomina.Reemplazar.InformacionGeneral.CUNE +
                    "\nQRCode:" + ADocumentoNomina.Reemplazar.CodigoQR;
            }
            else
            {
                // RRPC|29-04-2021|PC-1311|Se cambia variable ValTolNE por ValTol.
                strCune = NumNE + FecNE + HorNE + StrValDev + StrValDed + StrValTol + NitNE + DocEmp + TipoXML + AStrPinSW + TipAmb; //LCY|11/08/2021|PC-1400

                strCune = strCune.Replace(",", ".");

                strCune = EncriptaCadena(strCune);
            }

            byte[] utf8Bytes = Encoding.UTF8.GetBytes(strCadenaQR);
            strCadenaQR = Encoding.UTF8.GetString(utf8Bytes);

            listResultado.Add(strCune);
            listResultado.Add(strCadenaQR);
            // Termina|RRPC|19-10-2021|PC-1465

            return listResultado;
        }

        private List<string> GeneraCuneQRNominaIndividualDeAjuste_OpcionEliminar(
            NominaIndividualDeAjusteType ADocumentoNomina, string AStrPinSW, string AStrClaveTecnica)
        {
            var listResultado = new List<string>();

            var NumNE = ADocumentoNomina.Eliminar.NumeroSecuenciaXML.Numero;
            var FecNE = ADocumentoNomina.Eliminar.InformacionGeneral.FechaGen.ToString("yyyy-MM-dd"); // RRPC|24-09-2021|Por regla NIAE238
            var HorNE = ADocumentoNomina.Eliminar.InformacionGeneral.HoraGen.ToString("HH:mm:sszzz"); // RRPC|24-09-2021|Por regla NIAE238

            var ValDev = 0.00;

            var ValDed = 0.00;

            var ValTolNE = 0.00; // RRPC|24-09-2021

            string strValDev = (ValDev == 0) ? "0.00" : DevuelveConversionCadena(ValDev.ToString()); //RRPC|27/09/2021
            string strValDed = (ValDed == 0) ? "0.00" : DevuelveConversionCadena(ValDed.ToString()); //RRPC|27/09/2021
            string StrValTolNE = (ValTolNE == 0) ? "0.00" : DevuelveConversionCadena(ValTolNE.ToString()); //LCY|11/08/2021|PC-1400

            var NitNE = ADocumentoNomina.Eliminar.Empleador.NIT;
            var DocEmp = 0;
            var TipoXML = ADocumentoNomina.Eliminar.InformacionGeneral.TipoXML;
            var TipAmb = ADocumentoNomina.Eliminar.InformacionGeneral.Ambiente;

            // Inicia|RRPC|19-10-2021|PC-1465
            string strCune = "", strCadenaQR = "";

            if (AStrClaveTecnica == "impreso")
            {
                strCune = ADocumentoNomina.Eliminar.InformacionGeneral.CUNE;
                strCadenaQR =
                    "NumNIE:" + ADocumentoNomina.Eliminar.NumeroSecuenciaXML.Numero +
                    "\nFecNIE:" + ADocumentoNomina.Eliminar.InformacionGeneral.FechaGen.ToString("yyyy-MM-dd") +
                    "\nHorNIE:" + ADocumentoNomina.Eliminar.InformacionGeneral.HoraGen.ToString("HH:mm:sszzz") +
                    "\nTipoNota:" + ADocumentoNomina.TipoNota +
                    "\nNitNIE:" + ADocumentoNomina.Eliminar.Empleador.NIT +
                    "\nDocEmp:" + "0" +
                    "\nValDev:" + "0.00" +
                    "\nValDed:" + "0.00" +
                    "\nValTol:" + "0.00" +
                    "\nCUNE:" + ADocumentoNomina.Eliminar.InformacionGeneral.CUNE +
                    "\nQRCode:" + ADocumentoNomina.Eliminar.CodigoQR;
            }
            else
            {
                strCune = NumNE + FecNE + HorNE + strValDev + strValDed + StrValTolNE + NitNE + DocEmp + TipoXML + AStrPinSW + TipAmb;
                strCune = EncriptaCadena(strCune);
            }

            byte[] utf8Bytes = Encoding.UTF8.GetBytes(strCadenaQR);
            strCadenaQR = Encoding.UTF8.GetString(utf8Bytes);

            listResultado.Add(strCune);
            listResultado.Add(strCadenaQR);
            // Termina|RRPC|19-10-2021|PC-1465            

            return listResultado;
        }

        /*!
        * \brief DevuelveConversionCadena
        * \datails Realiza el ajuste de la cadena que se recibe para dejar la cantidad con dos decimales
        * \author Lucía Yolanda Canul Yam
        * \version 3.0.0.0
        * \date 11/08/2021
        * @param[in] string AStrCadena, cadena que se desea ajustar
        * @param[out] string AStrCadena ajustada
        */
        public static string DevuelveConversionCadena(string AStrCadena)
        {
            if (AStrCadena.Contains(",") || AStrCadena.Contains("."))
            {
                string decimales = string.Empty;
                string[] separadas;
                if (AStrCadena.Contains(","))
                    separadas = AStrCadena.Split(',');
                else
                    separadas = AStrCadena.Split('.');
                if (separadas[1].Length < 2 && separadas[1].Length > 0)
                    decimales = string.Format("{0}0", separadas[1]);
                else if (separadas[1].Length >= 3)
                    decimales = string.Format("{0}", separadas[1].Substring(0, 2));
                else if (separadas[1].Length == 0)
                    decimales = string.Format("00");
                else
                    decimales = separadas[1];
                return string.Format("{0}.{1}", separadas[0], decimales);
            }
            else
                return AStrCadena;
        }
    }

    
}
