using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CD_CapaEntidad
{
    /*!
     *  \brief   TipoDocumentoElectronico
     *  \details Representa el tipo de Documento Electrónico de la DIAN.
     */

    /// <summary>
    /// Representa el tipo de Documento Electrónico de la DIAN.
    /// </summary>
    public enum TipoDocumentoElectronico
    {
        /// <summary>
        /// Representa el tipo Invoice de un documento UBL.
        /// </summary>
        Invoice = 1,

        /// <summary>
        /// Representa el tipo CreditNote de un documento UBL.
        /// </summary>
        CreditNote = 2,

        /// <summary>
        /// Representa el tipo DebitNote de un documento UBL.
        /// </summary>
        DebitNote = 3,

        /// <summary>
        /// Representa el tipo Nómina individual de una nota de nómina.
        /// </summary>
        NominaIndividual = 102, // RRPC|09-04-2021|PC-1270|Se agrega para procesos correspondientes a nómina.

        /// <summary>
        /// Representa el tipo Nómina individual de ajuste de una nota de nómina.
        /// </summary>
        NominaIndividualDeAjuste = 103, // RRPC|09-04-2021|PC-1270|Se agrega para procesos correspondientes a nómina.

        /// <summary>
        /// Representa el tipo documento equivalente electrónico.
        /// </summary>
        Tickete = 20,

        /// <summary>
        /// Representa el tipo Nota debito del documento equivalente electrónico.
        /// </summary>
        TicketeDebitNote = 93,

        /// <summary>
        /// Representa el tipo Nota credito del documento equivalente electrónico.
        /// </summary>
        TicketeCreditNote = 94,

    }

    /*!
     *  \brief   AmbienteDestino
     *  \details Representa el Ambiente de destino del Documento.
     */
    /// <summary>
    /// Representa el Ambiente de destino del Documento.
    /// </summary>
    public enum AmbienteDestino
    {
        /// <summary>
        ///  Documentos enviados para el ambiente de producción producen efectos para 
        ///  todas las finalidades legales: tributarios, financieros, económicos, 
        ///  comerciales y de del derecho del consumidor. 
        /// </summary>
        Produccion = 1,
        
        /// <summary>
        /// Documentos enviados para el ambiente de pruebas no producen ningún tipo de efecto.
        /// </summary>
        Pruebas = 2
    }

    /// <summary>
    /// Define los diferentes tipos de documentos y referencias
    /// </summary>
    public class extraeDatosDocumento
    {
        /// <summary>
        ///// objeto tipo factura
        ///// </summary>
        //public InvoiceType factura { get; set; }
        ///// <summary>
        ///// objeto tipo nota de crédito
        ///// </summary>
        //public CreditNoteType notaCredito { get; set; }
        ///// <summary>
        ///// objeto tipo nota de débito
        ///// </summary>
        //public DebitNoteType notaDebito { get; set; }
        ///// <summary>
        ///// representa las extensiones dian del documento
        ///// </summary>
        //public DianExtensionsType dianExtensions { get; set; }
        /// <summary>
        /// puede ser factura, credito o debito
        /// </summary>
        public int tipoDocumento { get; set; }
    }

    public static class tipoDocumento
    {
        /// <summary>
        /// Este metodo define el tipo de documento a procesar
        /// </summary>
        /// <param name="xml">cadena xml del documento electrónico</param>
        /// <returns>Numero entero que representa el tipo de documento</returns>
        public static int defineTipoDocumento(string xml)
        {
            int tipoDoc = tipoDocumento.DocumentoInvalido;
            if (xml.Contains("Invoice "))
            {
                tipoDoc = tipoDocumento.InvoiceDocument;
            }
            if (xml.Contains("CreditNote "))
            {
                tipoDoc = tipoDocumento.CreditNoteDocument;
            }
            if (xml.Contains("DebitNote "))
            {
                tipoDoc = tipoDocumento.DebitNoteDocument;
            }
            return tipoDoc;
        }
        #pragma warning disable CS1591 
        public const int InvoiceDocument = 1;
        public const int CreditNoteDocument = 2;
        public const int DebitNoteDocument = 3;
        public const int DocumentoInvalido = 4;
        #pragma warning restore CS1591
    }
}