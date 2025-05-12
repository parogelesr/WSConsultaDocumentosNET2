using LibUtileriasCO.Propiedades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using LibUtileriasCO.XSD;

namespace LibUtileriasCO
{
    /*!
    *  \brief   AttachedDocument
    *  
    *  \details Proporciona métodos que permiten crear un XML de un documento AttachedDocument.
    */
    /// <summary>
    /// Proporciona métodos que permiten crear un XML de un documento AttachedDocument.
    /// </summary>
    public class AttachedDocument
    {
        private TipoDocumentoElectronico _enumTipoDocumentoElectronico;
        private AmbienteDestino _enumAmbienteDestino = AmbienteDestino.Pruebas;
        private DocumentoElectronico _documentoElectronico;
        private ApplicationResponse _applicationResponse;

        /*!
         *  \brief   TipoDocumentoElectronico
         *  \details Tipo del Documento Electrónico que procesa.
         */
        /// <summary>
        /// Tipo del Documento Electrónico que procesa.
        /// </summary>
        public TipoDocumentoElectronico TipoDocumentoElectronico
        {
            get
            {
                return _enumTipoDocumentoElectronico;
            }

            set
            {
                _enumTipoDocumentoElectronico = value;
            }
        }

        /*!
         *  \brief   AmbienteDestino
         *  \details Ambiente de destino donde será procesada la validación previa de este Documento Electrónico.
         */
        /// <summary>
        /// Ambiente de destino donde será procesada la validación previa de este Documento Electrónico.
        /// </summary>
        public AmbienteDestino AmbienteDestino
        {
            get
            {
                return _enumAmbienteDestino;
            }

            set
            {
                _enumAmbienteDestino = value;
            }
        }

        /*!
         *  \brief   DocumentoElectronico
         *  \details Documento electrónico que se procesa.
         */
        /// <summary>
        /// Documento electrónico que se procesa.
        /// </summary>
        public DocumentoElectronico DocumentoElectronico
        {
            get
            {
                return _documentoElectronico;
            }

            set
            {
                _documentoElectronico = value;
            }
        }

        /*!
         *  \brief   ApplicationResponse
         *  \details ApplicationResponse que se procesa.
         */
        /// <summary>
        /// ApplicationResponse que se procesa.
        /// </summary>
        public ApplicationResponse ApplicationResponse
        {
            get
            {
                return _applicationResponse;
            }

            set
            {
                _applicationResponse = value;
            }
        }

        /*!
         * \brief AttachedDocument
         * \datails Inicializa una nueva instancia de AttachedDocument.
         * \author Ricardo Raymundo Pacab Canul
         * \version 1.00.0
         * \date 18/07/2019
         */
        /// <summary>
        /// Inicializa una nueva instancia de AttachedDocument.
        /// </summary>
        public AttachedDocument()
        {
            
        }

        /*!
         * \brief AttachedDocument
         * \datails Inicializa una nueva instancia de AttachedDocument con el DocumentoElectronico especificado y 
         * \datails el ApplicationResponse especificado.
         * \author Ricardo Raymundo Pacab Canul
         * \version 1.10.0
         * \date 18/07/2019
         * \update El parámetro applicationResponse se estable como opcional.
         * @param[in] documentoElectronico es la instancia de DocumentoElectronico que contiene los datos del mismo.
         * @param[in] applicationResponse es la instancia de ApplicationResponse que contiene los datos del mismo.         
         */
        /// <summary>
        /// Inicializa una nueva instancia de AttachedDocument con el <see cref="DocumentoElectronico"/> especificado y 
        /// el <see cref="ApplicationResponse"/> especificado.
        /// </summary>
        /// <param name="documentoElectronico">Representación del Documento Electrónico (Invoice, CreditNote, DebitNote).</param>
        /// <param name="applicationResponse">Representación del ApplicationResponse con los eventos del Documento Electrónico.</param>
        public AttachedDocument(DocumentoElectronico documentoElectronico, ApplicationResponse applicationResponse = null)
        {
            _documentoElectronico = documentoElectronico;
            _applicationResponse = applicationResponse;
        }

        /*!
         * \brief ObtenerXmlAttachedDocument
         * \datails Obtiene el documento XML de la instancia actual de AttachedDocument.
         * \author Ricardo Raymundo Pacab Canul
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] Texto XML del AttachedDocument.
         */
        /// <summary>
        /// Obtiene el documento XML de la instancia actual de AttachedDocument.
        /// </summary>
        /// <returns>XML del AttachedDocument.</returns>
        public string ObtenerXmlAttachedDocument()
        {
            string strXmlAttachedDocument = "";

            var attachedDocument = ObtenerAttachedDocument();

            var ns = EstablecerNameSpacesParaXmlAttachedDocument();

            //El objeto attachedDocument de tipo AttachedDocumentType se
            //serializa a texto XML legible.
            var serXml = new XmlSerializer(typeof(AttachedDocumentType));
            var ms = new MemoryStream();
            XmlTextWriter tw = new XmlTextWriter(ms, Encoding.UTF8);
            serXml.Serialize(tw, attachedDocument, ns);
            strXmlAttachedDocument = Encoding.UTF8.GetString(ms.ToArray()).Remove(0,1);

            //La serialización provoca que algunos caracteres especiales se interpreten con 
            //unos distintos dentro del texto XML recién obtenido. Por eso, hay que reemplazar 
            //esos caracteres por los correctos.
            strXmlAttachedDocument = strXmlAttachedDocument.Replace("&lt;", "<");
            strXmlAttachedDocument = strXmlAttachedDocument.Replace("&gt;", ">");
            if (strXmlAttachedDocument.Contains("&amp;gt;"))
            {
                strXmlAttachedDocument = strXmlAttachedDocument.Replace("&amp;gt;", "&gt;");
            }           
            strXmlAttachedDocument = strXmlAttachedDocument.Replace("&amp;amp;", "&amp;");
            strXmlAttachedDocument = strXmlAttachedDocument.Replace(".0000000-05:00</cbc:IssueTime>", "-05:00</cbc:IssueTime>");
            strXmlAttachedDocument = strXmlAttachedDocument.Replace(".0000000-05:00</cbc:ValidationTime>", "-05:00</cbc:ValidationTime>");
            strXmlAttachedDocument = strXmlAttachedDocument.Replace("<sts:DianExtensions xmlns:cbc=\"urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2\" xmlns:sts=\"dian:gov:co:facturaelectronica:Structures-2-1\" />", "");//LCY|09/03/2021|PC-1233 RQ-Agregar consumo de librería firma en las generaciones de AttachedDocument
            return strXmlAttachedDocument;
        }

        /*!
         * \brief ObtenerAttachedDocument
         * \datails Construye el objeto AttachedDocumentType con las propiedades del Documento Electrónico y las 
         * \datails propiedades del ApplicationResponse que se definieron en un principio.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] Instancia de la clase AttachedDocumentType con propiedades asignadas de los documentos involucrados.
         */
        /// <summary>
        /// Construye el objeto AttachedDocumentType con las propiedades del Documento Electrónico y las 
        /// propiedades del ApplicationResponse que se definieron en un principio.
        /// </summary>
        /// <returns>Instancia de la clase AttachedDocumentType con propiedades asignadas.</returns>
        private AttachedDocumentType ObtenerAttachedDocument()
        {
            var attachedDocument = new AttachedDocumentType();

            var documentoElectronico = _documentoElectronico;
            var applicationResponse = _applicationResponse;
            var enumAmbienteDestino = _enumAmbienteDestino;
            attachedDocument.UBLExtensions = UBLExtensionTypeArray();//LCY|09/03/2021|PC-1233 RQ-Agregar consumo de librería firma en las generaciones de AttachedDocument
            attachedDocument.UBLVersionID = new UBLVersionIDType
            {
                Value = "UBL 2.1" //valor fijo
            };

            attachedDocument.CustomizationID = new CustomizationIDType
            {
                Value = "Documentos adjuntos" //valor fijo
            };

            attachedDocument.ProfileID = new ProfileIDType
            {
                Value = "Factura Electrónica de Venta" //valor fijo
            };

            attachedDocument.ProfileExecutionID = new ProfileExecutionIDType
            {
                Value = ((int)enumAmbienteDestino).ToString() //El enumerable se convirte a entero.
            };

            //TODO: No especifica la DIAN, colocar el mismo del documento principal.
            //Acordar con líder que se hará con esta propiedad.
            //Ver anexo capítulo 3.4 Contenedor de Documentos: AttachedDocument.
            attachedDocument.ID = documentoElectronico.GetID();

            attachedDocument.IssueDate = new IssueDateType
            {
                Value = DateTime.Today
            };

            attachedDocument.IssueTime = new IssueTimeType
            {
                //Value = DateTime.Now
                Value = EliminarMilisegundosDeFechaHora(DateTime.Now)
            };

            attachedDocument.DocumentType = new DocumentTypeType
            {
                Value = "Contenedor de Factura Electrónica" //Valor fijo
            };

            //TODO: No especifica la DIAN, colocar el mismo del documento principal.
            //Ver anexo capítulo 3.4 Contenedor de Documentos: AttachedDocument.
            attachedDocument.ParentDocumentID = new ParentDocumentIDType
            {
                Value = documentoElectronico.GetIDValue()
            };

            attachedDocument.SenderParty = new PartyType
            {
                PartyTaxScheme = ObtenerPartyTaxSchemeParaSendParty(documentoElectronico)
            };

            attachedDocument.ReceiverParty = new PartyType
            {
                PartyTaxScheme = ObtenerPartyTaxSchemeParaReceiverParty(documentoElectronico)
            };

            attachedDocument.Attachment = new AttachmentType
            {
                ExternalReference = ObtenerExternalReference(documentoElectronico)
            };

            //RRPC|29-05-2020|Si applicationResponse es null, es posible que sea por contingencia. Por lo tanto no se agrega al AttachedDocument.
            if (applicationResponse != null) 
            {
                //RSG|11-05-2021|Pasamos documentoElectronico para poder extraer información requerida.
                attachedDocument.ParentDocumentLineReference = ObtenerParentDocumentLineReference(applicationResponse, documentoElectronico);
            }

            return attachedDocument;
        }

        /*!
         * \brief ObtenerPartyTaxSchemeParaSendParty
         * \datails Construye el array de tipo PartyTaxSchemeParaSendParty con las propiedades del DocumentoElectronico especificado.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[in] documentoElectronico es la instancia de DocumentoElectronico que contiene los datos del mismo.
         * @param[out] Array de tipo PartyTaxSchemeType con propiedades asignadas del documentos involucrado.
         */
        private PartyTaxSchemeType[] ObtenerPartyTaxSchemeParaSendParty(DocumentoElectronico pDocumentoElectronico)
        {
            var arrPartyTaxSchemeType = new PartyTaxSchemeType[1];
            arrPartyTaxSchemeType[0] = new PartyTaxSchemeType
            {
                //NO ESPECIFICA LA DIAN, COLOCAR cac:Party/cac:PartyTaxScheme/cbc:RegistrationName DEL ACCOUNTINGSUPPLIERPARTY
                //Ver anexo capítulo 3.4 Contenedor de Documentos: AttachedDocument.
                RegistrationName = new RegistrationNameType()
                {
                    Value = pDocumentoElectronico.GetAccountingSupplierParty().Party.PartyTaxScheme[0].RegistrationName.Value
                },

                //NO ESPECIFICA LA DIAN, @schemeAgencyID es fijo 195; @schemeID, @schemeName y cbc:CompanyID corresponden a 
                //sus equivalentes en cac:Party/cac:PartyTaxScheme/cbc:CompanyID DEL ACCOUNTINGSUPPLIERPARTY.
                //Ver anexo capítulo 3.4 Contenedor de Documentos: AttachedDocument.
                CompanyID = new CompanyIDType
                {
                    schemeAgencyID = "195", //Valor fijo
                    schemeID = pDocumentoElectronico.GetAccountingSupplierParty().Party.PartyTaxScheme[0].CompanyID.schemeID, //"8"
                    schemeName = pDocumentoElectronico.GetAccountingSupplierParty().Party.PartyTaxScheme[0].CompanyID.schemeName,
                    Value = pDocumentoElectronico.GetAccountingSupplierParty().Party.PartyTaxScheme[0].CompanyID.Value
                },

                //NO ESPECIFICA LA DIAN, COLOCAR cac:Party/cac:PartyTaxScheme/cbc:TaxLevelCode DEL ACCOUNTINGSUPPLIERPARTY
                TaxLevelCode = pDocumentoElectronico.GetAccountingSupplierParty().Party.PartyTaxScheme[0].TaxLevelCode,

                //NO ESPECIFICA LA DIAN, COLOCAR cac:Party/cac:PartyTaxScheme/cac:TaxScheme DEL ACCOUNTINGSUPPLIERPARTY
                TaxScheme = pDocumentoElectronico.GetAccountingSupplierParty().Party.PartyTaxScheme[0].TaxScheme
            };

            return arrPartyTaxSchemeType;
        }

        /*!
         * \brief ObtenerPartyTaxSchemeParaReceiverParty
         * \datails Construye un array de tipo PartyTaxSchemeParaReceiverParty con las propiedades del DocumentoElectronico especificado.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[in] documentoElectronico es la instancia de DocumentoElectronico que contiene los datos del mismo.
         * @param[out] Array de tipo PartyTaxSchemeParaReceiverParty con propiedades asignadas del documentos involucrado.
         */
        private PartyTaxSchemeType[] ObtenerPartyTaxSchemeParaReceiverParty(DocumentoElectronico pDocumentoElectronico)
        {
            var arrTaxSchemeType = new PartyTaxSchemeType[1];

            arrTaxSchemeType[0] = new PartyTaxSchemeType
            {
                //NO ESPECIFICA LA DIAN, COLOCAR cac:Party/cac:PartyTaxScheme/cbc:RegistrationName DEL ACCOUNTINGCUSTOMERPARTY
                RegistrationName = pDocumentoElectronico.GetAccountingCustomerParty().Party.PartyTaxScheme[0].RegistrationName,

                //NO ESPECIFICA LA DIAN, @schemeAgencyID es fijo 195; @schemeID, @schemeName y cbc:CompanyID corresponden a 
                //sus equivalentes en cac:Party/cac:PartyTaxScheme/cbc:CompanyID DEL ACCOUNTINGCUSTOMERPARTY
                CompanyID = new CompanyIDType
                {
                    schemeAgencyID = "195", //valor fijo
                    schemeID = pDocumentoElectronico.GetAccountingCustomerParty().Party.PartyTaxScheme[0].CompanyID.schemeID,
                    schemeName = pDocumentoElectronico.GetAccountingCustomerParty().Party.PartyTaxScheme[0].CompanyID.schemeName,
                    Value = pDocumentoElectronico.GetAccountingCustomerParty().Party.PartyTaxScheme[0].CompanyID.Value
                },

                //NO ESPECIFICA LA DIAN, COLOCAR cac:Party/cac:PartyTaxScheme/cbc:TaxLevelCode DEL ACCOUNTINGCUSTOMERPARTY
                TaxLevelCode = pDocumentoElectronico.GetAccountingCustomerParty().Party.PartyTaxScheme[0].TaxLevelCode,

                //NO ESPECIFICA LA DIAN, COLOCAR cac:Party/cac:PartyTaxScheme/cac:TaxScheme DEL ACCOUNTINGCUSTOMERPARTY
                TaxScheme = pDocumentoElectronico.GetAccountingCustomerParty().Party.PartyTaxScheme[0].TaxScheme
            };

            return arrTaxSchemeType;
        }

        /*!
         * \brief ObtenerExternalReference
         * \datails Construye el objeto ExternalReferenceType con las propiedades del DocumentoElectronico especificado.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[in] documentoElectronico es la instancia de DocumentoElectronico que contiene los datos del mismo.
         * @param[out] Instancia de ExternalReferenceType con propiedades asignadas del documentos involucrado.
         */
        private ExternalReferenceType ObtenerExternalReference(DocumentoElectronico documentoElectronico)
        {
            ExternalReferenceType externalReferenceType = null;

            externalReferenceType = new ExternalReferenceType
            {
                MimeCode = new MimeCodeType
                {
                    Value = "text/xml" //valor fijo
                },

                EncodingCode = new EncodingCodeType
                {
                    Value = "UTF-8" //valor fijo
                },

                Description = new DescriptionType[]
                {
                    new DescriptionType { Value = "<![CDATA[" + documentoElectronico.XmlDocumentoElectronico  + "]]>" }
                }
            };

            return externalReferenceType;
        }

        /*!
         * \brief ObtenerParentDocumentLineReference
         * \datails Construye el array de tipo ExternalReferenceType con las propiedades del DocumentoElectronico especificado.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[in] applicationResponse es la instancia de ApplicationResponse que contiene los datos del mismo.
         * @param[in] documentoElectronico es la instancia de DocumentoElectronico que contiene los datos del mismo.
         * @param[out] Array de tipo ExternalReferenceType con propiedades asignadas del documentos involucrado.
         */
        private LineReferenceType[] ObtenerParentDocumentLineReference(ApplicationResponse applicationResponse, DocumentoElectronico documentoElectronico)
        {
            LineReferenceType[] lineReferenceType = new LineReferenceType[1];

            lineReferenceType[0] = new LineReferenceType
            {
                LineID = new LineIDType
                {
                    Value = "1" //NO ESPECIFICA LA DIAN, se queda fijo por el momento.
                },

                DocumentReference = new DocumentReferenceType
                {
                    //Número del DFE
                    ID = documentoElectronico.GetID(),

                    //CUFE de la FE o CUDE para otro DFE
                    UUID = documentoElectronico.GetUUID(),

                    //NO ESPECIFICA LA DIAN, COLOCAR cbc:IssueDate DEL APPLICATIONRESPONSE DE ACEPTACIÓN DE LA DIAN
                    IssueDate = applicationResponse.ApplicationResponseDocument.IssueDate,

                    DocumentType = new DocumentTypeType
                    {
                        Value = "ApplicationResponse" //Valor fijo.
                    },

                    Attachment = new AttachmentType
                    {
                        ExternalReference = new ExternalReferenceType
                        {
                            MimeCode = new MimeCodeType
                            {
                                Value = "text/xml" //Valor fijo.
                            },

                            EncodingCode = new EncodingCodeType
                            {
                                Value = "UTF-8" //Valor fijo.
                            },

                            Description = new DescriptionType[1]
                            {
                                new DescriptionType
                                {
                                    //AQUÍ VA EL XML APPLICATIONRESPONSE DE APROBACIÓN DE LA DIAN.
                                    Value = "<![CDATA[" + applicationResponse.XmlApplicationResponse + "]]>"
                                }
                            }
                        }
                    },

                    ResultOfVerification = new ResultOfVerificationType
                    {
                        ValidatorID = new ValidatorIDType
                        {
                            Value = "Unidad Especial Dirección de Impuestos y Aduanas Nacionales" //Valor fijo.
                        },

                        ValidationResultCode = new ValidationResultCodeType
                        {
                            Value = "02" //Valor fijo.
                        },

                        //NO ESPECIFICA LA DIAN, COLOCAR cbc:IssueDate DEL APPLICATIONRESPONSE DE ACEPTACIÓN DE LA DIAN
                        ValidationDate = new ValidationDateType
                        {
                            Value = applicationResponse.ApplicationResponseDocument.IssueDate.Value
                        },

                        //NO ESPECIFICA LA DIAN, COLOCAR cbc:IssueTime DEL APPLICATIONRESPONSE DE ACEPTACIÓN DE LA DIAN
                        ValidationTime = new ValidationTimeType
                        {
                            Value = applicationResponse.ApplicationResponseDocument.IssueTime.Value
                        }
                    }
                }
            };

            return lineReferenceType;
        }

        /*!
         * \brief EstablecerNameSpacesParaXmlAttachedDocument
         * \datails Estable los namespace para XML del AttachedDocument.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] Intancia de XmlSerializerNamespaces con los namespace cbc, cac y ext asignados.
         */
        private XmlSerializerNamespaces EstablecerNameSpacesParaXmlAttachedDocument()
        {
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
            ns.Add("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");
            ns.Add("ext", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");
            ns.Add("ds", "http://www.w3.org/2000/09/xmldsig#");
            ns.Add("ccts", "urn:un:unece:uncefact:data:specification:CoreComponentTypeSchemaModule:2");
            ns.Add("xades", "http://uri.etsi.org/01903/v1.3.2#");
            ns.Add("xades141", "http://uri.etsi.org/01903/v1.4.1#");
            return ns;
        }

        /*!
         * \brief EliminarMilisegundosDeFechaHora
         * \datails Toma una hora especificada y elimina los milisegundos.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019
         * @param[out] Objeto DateTime con milisegundos en ceros.
         */
        private DateTime EliminarMilisegundosDeFechaHora(DateTime hora)
        {
            var horaFormateada = new DateTime(
                    hora.Year, 
                    hora.Month, 
                    hora.Day, 
                    hora.Hour, 
                    hora.Minute, 
                    hora.Second
                );
            return horaFormateada;
        }

        /*!
        * \brief UBLExtensionTypeArray
        * \datails Genera el nodo de UBLExtension
        * \author Lucía Yolanda Canul Yam
        * \version 2.0.1.0
        * \date 09/03/2021

        */
        public UBLExtensionType[] UBLExtensionTypeArray()
        {
            UBLExtensionType[] array = new UBLExtensionType[1];
            for (int i = 0; i < 1; i++)
            {
                array[i] = new UBLExtensionType { ExtensionContent = SerializeToXmlElement() };
            }
            return array;
        }

        /*!
        * \brief SerializeToXmlElement
        * \datails Función que se encarga de serializar el nodo requerido
        * \author Lucía Yolanda Canul Yam
        * \version 1.00.0
        * \date 09/03/2021
        */
        public XmlElement SerializeToXmlElement()
        {
            DianExtensionsType Diandocument = new DianExtensionsType();
            XmlDocument doc = new XmlDocument();
            using (XmlWriter writer = doc.CreateNavigator().AppendChild())
            {
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
                ns.Add("sts", "dian:gov:co:facturaelectronica:Structures-2-1");
                new XmlSerializer(Diandocument.GetType()).Serialize(writer, Diandocument, ns);
            }
            return doc.DocumentElement;
        }

    }
}
