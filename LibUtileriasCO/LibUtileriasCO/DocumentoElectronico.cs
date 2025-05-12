using LibUtileriasCO.Propiedades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using LibUtileriasCO.XSD;

namespace LibUtileriasCO
{
    /*!
    *  \brief   DocumentoElectronico
    *  \details Representa un Documento Electrónico de la DIAN.
    */
    /// <summary>
    /// Representa un Documento Electrónico de la DIAN.
    /// </summary>
    public class DocumentoElectronico
    {
        private string _strXmlDocumentoElectronico;
        private TipoDocumentoElectronico _tipoDocumentoElectronico;

        private InvoiceType _invoice;
        private CreditNoteType _creditNote;
        private DebitNoteType _debitNote;

        /*!
         *  \brief   XmlDocumentoElectronico
         *  \details XML del Documento Electrónico.
         */
        /// <summary>
        /// XML del Documento Electrónico.
        /// </summary>
        public string XmlDocumentoElectronico
        {
            get
            {
                return _strXmlDocumentoElectronico;
            }

            set
            {
                _strXmlDocumentoElectronico = value;
            }
        }

        /*!
         *  \brief   TipoDocumentoElectronico
         *  \details Tipo del Documento Electrónico.
         */
        /// <summary>
        /// Tipo del Documento Electrónico.
        /// </summary>
        public TipoDocumentoElectronico TipoDocumentoElectronico
        {
            set
            {
                _tipoDocumentoElectronico = value;
            }
            get
            {
                return _tipoDocumentoElectronico;
            }
        }

        /*!
         * \brief DocumentoElectronico
         * \datails Inicializa una nueva instancia de DocumentoElectronico con el XML del 
         * \datails Documento Electrónico especificado y el tipo de Documento Electrónico especificado.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[in] strXmlDocumentoElectronico es el texto XML del documento electrónico.
         * @param[in] enumTipoDocumentoElectronico es el tipo de documento electrónico. Consultar TipoDocumentoElectronico.
         */
        /// <summary>
        /// Inicializa una nueva instancia de DocumentoElectronico con el XML del 
        /// Documento Electrónico especificado y el tipo de Documento Electrónico especificado.
        /// </summary>
        /// <param name="strXmlDocumentoElectronico">XML del Documento Electrónico.</param>
        /// <param name="enumTipoDocumentoElectronico">Tipo del Documento Electrónico.</param>
        public DocumentoElectronico(string strXmlDocumentoElectronico, TipoDocumentoElectronico enumTipoDocumentoElectronico)
        {
            _strXmlDocumentoElectronico = strXmlDocumentoElectronico;
            _tipoDocumentoElectronico = enumTipoDocumentoElectronico;
            DeserializarXmlDocumento(strXmlDocumentoElectronico, enumTipoDocumentoElectronico);
        }

        /*!
         * \brief DeserializarXmlDocumento
         * \datails Deserializa un XML en el objeto del Documento Electrónico de tipo especificado.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[in] strXmlDocumentoElectronico es el texto XML del documento electrónico.
         * @param[in] enumTipoDocumentoElectronico es el tipo de documento electrónico. Consultar TipoDocumentoElectronico.
         */
        private void DeserializarXmlDocumento(string strXmlDocumentoElectronico, TipoDocumentoElectronico enumTipoDocumentoElectronico)
        {
            XmlSerializer xmlSerializer = null;

            using (StringReader reader = new StringReader(strXmlDocumentoElectronico))
            {
                switch (enumTipoDocumentoElectronico)
                {
                    case TipoDocumentoElectronico.Invoice:
                    case TipoDocumentoElectronico.Tickete:
                        xmlSerializer = new XmlSerializer(typeof(InvoiceType));
                        _invoice = (InvoiceType)xmlSerializer.Deserialize(reader);
                        break;

                    case TipoDocumentoElectronico.CreditNote:
                    case TipoDocumentoElectronico.TicketeCreditNote:
                        xmlSerializer = new XmlSerializer(typeof(CreditNoteType));
                        _creditNote = (CreditNoteType)xmlSerializer.Deserialize(reader);
                        break;

                    case TipoDocumentoElectronico.DebitNote:
                    case TipoDocumentoElectronico.TicketeDebitNote:
                        xmlSerializer = new XmlSerializer(typeof(DebitNoteType));
                        _debitNote = (DebitNoteType)xmlSerializer.Deserialize(reader);
                        break;
                }
            }
        }

        /*!
         * \brief GetID
         * \datails Obtiene el elemento ID del documento.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] Instancia de IDType del documento de la instancia actual de DocumentoElectronico.
         */
        /// <summary>
        /// Obtiene el elemento ID del documento.
        /// </summary>
        /// <returns></returns>
        public IDType GetID()
        {
            var value = new IDType();

            if (_tipoDocumentoElectronico == TipoDocumentoElectronico.Invoice || _tipoDocumentoElectronico == TipoDocumentoElectronico.Tickete)
                value = _invoice.ID;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.CreditNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeCreditNote)
                value = _creditNote.ID;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.DebitNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeDebitNote)
                value = _debitNote.ID;

            return value;
        }

        /*!
         * \brief GetIDValue
         * \datails Obtiene el valor del elemento ID del documento.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] Valor del elemento ID.
         */
        /// <summary>
        /// Obtiene el valor del elemento ID del documento.
        /// </summary>
        /// <returns></returns>
        public string GetIDValue()
        {
            var strValue = "";

            if (_tipoDocumentoElectronico == TipoDocumentoElectronico.Invoice || _tipoDocumentoElectronico == TipoDocumentoElectronico.Tickete)
                strValue = _invoice.ID.Value;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.CreditNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeCreditNote)
                strValue = _creditNote.ID.Value;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.DebitNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeDebitNote)
                strValue = _debitNote.ID.Value;

            return strValue;
        }

        /*!
         * \brief GetAccountingSupplierParty
         * \datails Obtiene el elemento AccountingSupplierParty del documento.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] Objeto SupplierPartyType del documento.
         */
        /// <summary>
        /// Obtiene el elemento AccountingSupplierParty del documento.
        /// </summary>
        /// <returns></returns>
        public SupplierPartyType GetAccountingSupplierParty()
        {
            SupplierPartyType value = null;

            if (_tipoDocumentoElectronico == TipoDocumentoElectronico.Invoice || _tipoDocumentoElectronico == TipoDocumentoElectronico.Tickete)
                value = _invoice.AccountingSupplierParty;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.CreditNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeCreditNote)
                value = _creditNote.AccountingSupplierParty;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.DebitNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeDebitNote)
                value = _debitNote.AccountingSupplierParty;

            return value;
        }

        /*!
         * \brief GetAccountingCustomerParty
         * \datails Obtiene el elemento CustomerPartyType del documento.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] Objeto CustomerPartyType del documento.
         */
        /// <summary>
        /// Obtiene el elemento AccountingCustomerParty del documento.
        /// </summary>
        /// <returns></returns>
        public CustomerPartyType GetAccountingCustomerParty()
        {
            CustomerPartyType value = null;

            if (_tipoDocumentoElectronico == TipoDocumentoElectronico.Invoice || _tipoDocumentoElectronico == TipoDocumentoElectronico.Tickete)
                value = _invoice.AccountingCustomerParty;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.CreditNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeCreditNote)
                value = _creditNote.AccountingCustomerParty;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.DebitNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeDebitNote)
                value = _debitNote.AccountingCustomerParty;

            return value;
        }

        /*!
         * \brief GetCUFEValue
         * \datails Obtiene el valor del elemento UUID o CUFE del documento.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] CUFE o CUFE del documento.
         */
        /// <summary>
        /// Obtiene el valor del elemento UUID o CUFE del documento.
        /// </summary>
        /// <returns></returns>
        public string GetCUFEValue()
        {
            string value = "";

            if (_tipoDocumentoElectronico == TipoDocumentoElectronico.Invoice || _tipoDocumentoElectronico == TipoDocumentoElectronico.Tickete)
                value = _invoice.UUID.Value;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.CreditNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeCreditNote)
                value = _creditNote.UUID.Value;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.DebitNote)
                value = _debitNote.UUID.Value;

            return value;
        }

        /*!
         * \brief GetUUID
         * \datails Obtiene el elemento UUID del documento.
         * \author Rodrigo Sánchez Godínez.
         * \version 1.00.0
         * \date 11/05/2021
         * @param[out] Instancia de UUIDType del documento de la instancia actual de DocumentoElectronico.
         */
        /// <summary>
        /// Obtiene el elemento ID del documento.
        /// </summary>
        /// <returns></returns>
        public UUIDType GetUUID()
        {
            var value = new UUIDType();

            if (_tipoDocumentoElectronico == TipoDocumentoElectronico.Invoice || _tipoDocumentoElectronico == TipoDocumentoElectronico.Tickete)
                value = _invoice.UUID;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.CreditNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeCreditNote)
                value = _creditNote.UUID;

            else if (_tipoDocumentoElectronico == TipoDocumentoElectronico.DebitNote || _tipoDocumentoElectronico == TipoDocumentoElectronico.TicketeDebitNote)
                value = _debitNote.UUID;

            return value;
        }
    }
}
