using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibUtileriasCO
{
    /// <summary>
    /// Proporciona métodos estáticos para generar nombres de archivos.
    /// </summary>
    public class NombresArchivos
    {
        /*!
         * \brief GenerarNombreArchivo
         * \datails Genera el nombre de un archivo de acuerdo a la nomenclatura de la DIAN.
         * \author Ricardo Raymundo Pacab Canul
         * \version 1.00.0
         * \date 14/08/2019
         * @param[in] id es el símbolo del documento: fv (factura de venta), nc (Nota de crédito), nd (Nota de débito).
         * @param[in] nit es el identificador del obligado a facturar.
         * @param[in] codigo es el código asignado por la DIAN al PT.
         * @param[in] anio son los dos últimos dígitos del año correspondiente.
         * @param[in] folio es el folio del documento.
         * @param[out] cadenareturn es la cadena resultante de la concatenación de los valores involucrados.
         */
        /// <summary>
        /// Genera el nombre de un archivo de acuerdo a la nomenclatura de la DIAN.
        /// </summary>
        /// <param name="strId">Identificador o símbolo del documento: fv (factura de venta), nc (Nota de crédito), nd (Nota de débito).</param>
        /// <param name="strNit">Identificador o NIT del obligado a facturar.</param>
        /// <param name="strCodigo">Código del PT asignado por la DIAN.</param>
        /// <param name="strFolio">Folio del documento.</param>
        /// <returns></returns>
        public static string GenerarNombreArchivo(string strId, string strNit, string strCodigo, string strFolio)
        {
            char s = '0';
            string strNombreGenerado = string.Empty;

            //Se obtiene las dos últimas cifras del año actual.
            var intAnio = DateTime.Now.Year;
            var strAnio = intAnio.ToString();
            var strAnioDosCifras = strAnio.Substring(2, 2);

            strNombreGenerado = string.Format("{0}{1}{2}{3}{4}", strId, strNit.PadLeft(10, s), strCodigo, strAnioDosCifras, strFolio.PadLeft(8, s));

            return strNombreGenerado;
        }
    }
}
