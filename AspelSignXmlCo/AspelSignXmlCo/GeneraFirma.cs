using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.IO;
using System.Globalization;
using System.Reflection;
using System.Threading;
//using System.Deployment.Internal.CodeSigning;

namespace AspelSignXmlCo
{
    public class RSAPKCS1SHA256SignatureDescription : SignatureDescription
    {
        public RSAPKCS1SHA256SignatureDescription()
        {
            KeyAlgorithm = typeof(RSACryptoServiceProvider).FullName;
            DigestAlgorithm = typeof(SHA256CryptoServiceProvider).FullName;
            FormatterAlgorithm = typeof(RSAPKCS1SignatureFormatter).FullName;
            DeformatterAlgorithm = typeof(RSAPKCS1SignatureDeformatter).FullName;
        }

        public override AsymmetricSignatureDeformatter CreateDeformatter(AsymmetricAlgorithm key)
        {
            var deformatter = new RSAPKCS1SignatureDeformatter(key);
            deformatter.SetHashAlgorithm("SHA256");
            return deformatter;
        }

        public override AsymmetricSignatureFormatter CreateFormatter(AsymmetricAlgorithm key)
        {
            var formatter = new RSAPKCS1SignatureFormatter(key);
            formatter.SetHashAlgorithm("SHA256");
            return formatter;
        }
    }
    public class GeneraFirma
    {
        public RespuestaFirma GeneraFirmaCo(byte[] pfx, string xml, string contrasena, out string xmlfirmado, int firmaPropia = 0, string fechaFirmaDocto = null)
        {
            //Syslog.Info("<=================  ENTRANDO A GENERA FIRMA CO =================>");
            string tipodoc;

                tipodoc = TipoDocumento(xml);

                //VARIABLES DE SALIDA
                xmlfirmado = null;


                RespuestaFirma rsp = new RespuestaFirma();
                rsp.Codigo = -1;
                string xmlDuplicate = xml;
                var indexDuplicate = xmlDuplicate.IndexOf("<?xml");
                if (indexDuplicate > 0)
                    xmlDuplicate = xmlDuplicate.Substring(indexDuplicate);

                XmlDocument documentoXml = new XmlDocument();
                documentoXml.PreserveWhitespace = true;               
                documentoXml.LoadXml(xmlDuplicate); 

                XmlNode signNode = documentoXml.SelectSingleNode(String.Format("/*[local-name()='{0}']/*[local-name()='UBLExtensions']/*[local-name()='UBLExtension']/*[local-name()='ExtensionContent']/*[local-name()='Signature']", tipodoc));
            try
            {
                //Si ya se tiene el nodo Signature se devuelve.
                if (signNode != null)
                {
                    rsp.Codigo = 401;
                    rsp.Mensaje = "El archivo ya contiene una firma";
                    return rsp;
                }
                else
                {
                    //Si no se tiene el nodo Signature se procede a agregar los nodos UBLExtension y Extension Content
                    XmlNamespaceManager vObjXmlManager = new XmlNamespaceManager(documentoXml.NameTable);
                    vObjXmlManager.AddNamespace("fe", "http://www.dian.gov.co/contratos/facturaelectronica/v1");
                    //'Se definen los prefijos y namespace para poder acceder al nodo
                    vObjXmlManager.AddNamespace("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
                    vObjXmlManager.AddNamespace("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");
                    vObjXmlManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    vObjXmlManager.AddNamespace("ext", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");
                    vObjXmlManager.AddNamespace("sts", "http://www.dian.gov.co/contratos/facturaelectronica/v1/Structures");

                    //se crea el certificado
                    X509Certificate2 x509;
                    //se intenta importar
                    try
                    {
                        x509 = new X509Certificate2
                        (
                            pfx,
                            contrasena,
                            X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable
                        );
                    }
                    catch (Exception ex)
                    {
                        //Si ocurre un error se regresa un codigo de error en el archivo
                        rsp.Codigo = 402;
                        rsp.Mensaje = "Error al importar certificado: " + ex.Message;
                        return rsp;
                    }

                    //SE VALIDA EL CERTIFICADO SPRINT 26
                    try
                    {
                        ValidaCertificado(x509, rsp);
                        if (x509.Verify() != true)
                        {
                            X509Chain chain = new X509Chain();
                            var chainBuilt = chain.Build(x509);
                            string ErrorCertificado = "";

                                //if (!chainBuilt)
                                //{
                                //Validacion firma
                                //string errorMessages = ""; 
                                //foreach (X509ChainStatus status in chain.ChainStatus) {
                                //    errorMessages += $"Status: {status.Status}, Info: {status.StatusInformation}\n"; }
                                //ErrorCertificado = $"Error building certificate chain. Details: {errorMessages}";    
                                //// Aquí puedes manejar el error, ya sea registrándolo, lanzando una excepción, etc.
                                //}

                            if (chainBuilt == false)
                            {

                                foreach (X509ChainStatus chainStatus in chain.ChainStatus)
                                {
                                    int codigo = ErroresCertificado(chainStatus);

                                    if (codigo == 406)
                                    {
                                        ErrorCertificado = chainStatus.StatusInformation;
                                        rsp.Codigo = 406;
                                        throw new Exception(ErrorCertificado);
                                    }
                                    else if (codigo == 410)
                                    {
                                        ErrorCertificado = chainStatus.StatusInformation;
                                        rsp.Codigo = 410;
                                        throw new Exception(ErrorCertificado);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //Si no se especifica por que el certificado es inválido se regresa un codigo de error genérico
                        if (rsp.Codigo == -1)
                            rsp.Codigo = 403;

                        rsp.Mensaje = ex.Message;
                        return rsp;
                    }


                    #region EnvelopedSignature
                    //Se crea el objeto signedxml
                    CustomIdSigned objSigned = new CustomIdSigned(documentoXml);
                    Guid objGuid = Guid.NewGuid(); //clave unica para el Id

                    try
                    {
                        //Se agrega el Id del nodo Signature
                        objSigned.Signature.Id = "xmldsig-" + objGuid;

                        objSigned.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigExcC14NTransformUrl;
                        //objSigned.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigC14NTransformUrl;
                        objSigned.SignedInfo.SignatureMethod = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256"; //cambio de algoritmo febrero 2018
                                                                                                                    //Se obtiene la llave
                                                                                                                    //RSACryptoServiceProvider key = (RSACryptoServiceProvider)x509.PrivateKey;
                                                                                                                    //Se tiene que cargar el algoritmo 256
                        CryptoConfig.AddAlgorithm(typeof(RSAPKCS1SHA256SignatureDescription), "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256");


                        CspParameters cspParams = new CspParameters(24);
                        cspParams.KeyContainerName = "XML_DISG_RSA_KEY";
                        cspParams.Flags = CspProviderFlags.UseMachineKeyStore;
                        //RSACryptoServiceProvider key = new RSACryptoServiceProvider(cspParams);
                        RSACryptoServiceProvider key = new RSACryptoServiceProvider();

                        var intento = 1;
                        try
                            {
                                if (!x509.HasPrivateKey)
                                    throw new Exception("No fue posible extraer la llave privada del certificado, por favor solicitar nuevamente el certificado a su proveedor indicando la inconsistencia.");
                                //X509Certificate2 aaa = null;
                                // Evitar reprocesamiento si no puede acceder a la llave
                                extraerLlave(key, x509, intento);
                                //key.FromXmlString(x509.PrivateKey.ToXmlString(true));
                                
                            }
                            catch (Exception e)
                            {
                                    rsp.Codigo = 400;
                                    Syslog.Info("*****No fue posible extraer la llave privada del certificado, por favor solicitar nuevamente el certificado a su proveedor indicando la inconsistencia." + e.Message + " * ***");
                                    rsp.Mensaje = "No fue posible extraer la llave privada del certificado, por favor solicitar nuevamente el certificado a su proveedor indicando la inconsistencia.";
                                    return rsp;
                            }
                        
                        //se agrega la llave a la propiedad SigningKey de la variable objSigned
                        objSigned.SigningKey = key;

                        //se agregan las referencias
                        //Referencia a todo el documento uri =""
                        objSigned.AddReference(ReferenciaDocumento(objSigned));
                        //Referencia al KeyInfo
                        objSigned.AddReference(ReferenciaKeyInfo(objSigned));
                        //Referencia al elemento SignedProperties encontrado en el nodo Objeto
                        objSigned.AddReference(ReferenciaSignedProperties(objSigned));

                        //Se agrega el KeyInfo al objeto Signed
                        objSigned.KeyInfo = GeneraKeyInfo(x509);
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        rsp.Codigo = 400;
                        rsp.Mensaje = "Error al configurar el algoritmo: " + ex.Message;
                        return rsp;
                    }


                    #region XAdES
                    try
                    {
                        //Se agrega el objeto que contiene los elementos xades al objeto Signed
                        objSigned.AddObject(XadesNodes(x509, documentoXml, objSigned, tipodoc, firmaPropia,fechaFirmaDocto:fechaFirmaDocto));
                    }
                    catch (Exception ex)
                    {

                        rsp.Codigo = 405;
                        rsp.Mensaje = "Error al generar el elemento XADES: " + ex.Message;
                        return rsp;
                    }

                    #endregion

                    try
                    {
                        objSigned.ComputeSignature("ds");
                    }
                    catch (Exception ex)
                    {
                        rsp.Codigo = 400;
                        rsp.Mensaje = "Error al generar la firma: " + ex.Message;

                    }

                    #region SelloDigital
                    try
                    {
                        rsp.SelloDigital = Convert.ToBase64String(objSigned.SignatureValue);
                    }
                    catch (Exception ex)
                    {

                        rsp.Codigo = 404;
                        rsp.Mensaje = "Error al generar el sello: " + ex.Message;
                        return rsp;
                    }
                    #endregion


                    XmlElement xmlDigitalSignature = objSigned.GetXml("ds");

                    string strNew = "<ext:UBLExtension><ext:ExtensionContent>" + xmlDigitalSignature.OuterXml + "</ext:ExtensionContent></ext:UBLExtension>";
                    string strOld = "<ext:UBLExtension><ext:ExtensionContent/></ext:UBLExtension>";
                    //var index = xml.IndexOf("<ext:UBLExtension><ext:ExtensionContent/></ext:UBLExtension>");

                    xmlfirmado = xml.Replace(strOld, strNew);

                    rsp.Codigo = -1;
                    rsp.Mensaje = "Se generó correctamente la firma";

                    x509.Reset();//RSG 24/07/18 Para evitar creación de múltiples files RSA Key

            //Syslog.Info("<=================  SALIENDO A GENERA FIRMA CO =================>");

                }
            }
            catch(Exception e)
            {
                Syslog.Info("Error referenciado "+e.Message);
            }
            return rsp;

        }

        private static void ValidaCertificado(X509Certificate2 x509, RespuestaFirma rsp)
        {

            //Se validan los algoritmos de la firma

            string algoritmo = x509.SignatureAlgorithm.Value;
            //SE VALIDAN LOS OID DE LOS ALGORITMOS 256, 512 Y 384 EN ESE ORDEN
            if (algoritmo != "1.2.840.113549.1.1.11")
            {
                rsp.Codigo = 408;
                throw new Exception("El Certificado no contiene el algoritmo válido para la firma de documentos.");
            }

            //Se validan los elementos del uso
            foreach (X509KeyUsageExtension usage_extension in x509.Extensions.OfType<X509KeyUsageExtension>())
            {
                if ((usage_extension.KeyUsages.HasFlag(X509KeyUsageFlags.DigitalSignature) == false) || (usage_extension.KeyUsages.HasFlag(X509KeyUsageFlags.NonRepudiation) == false))
                {
                    rsp.Codigo = 409;
                    throw new Exception("El Certificado no es válido. Uso de la clave pública del certificado digital carece de los propósitos 'firma digital' o 'no repudio'");
                }
            }
        }

        private int ErroresCertificado(X509ChainStatus chainStatus)
        {
            int codigo = 0;

            switch (chainStatus.Status)
            {
                case (X509ChainStatusFlags.NotTimeValid):
                    codigo = 406;
                    break;
                case (X509ChainStatusFlags.PartialChain):
                    codigo = 407;
                    break;
                case (X509ChainStatusFlags.Revoked):
                    codigo = 408;
                    break;
                case (X509ChainStatusFlags.UntrustedRoot):
                    codigo = 409;
                    break;              
                case (X509ChainStatusFlags.NotValidForUsage):
                    codigo = 410;
                    break;
                case (X509ChainStatusFlags.RevocationStatusUnknown):
                    codigo = 411;
                    break;
                case (X509ChainStatusFlags.OfflineRevocation):
                    codigo = 412;
                    break;
            }

            return codigo;

        }

        private string TipoDocumento(string documento)
        {
            string tipoDocumento= "Invoice";

            if (documento.Contains("fe:Invoice"))
                tipoDocumento = "Invoice";              
            else if (documento.Contains("fe:CreditNote"))
                tipoDocumento = "CreditNote";       
            else if (documento.Contains("fe:DebitNote"))
                tipoDocumento = "DebitNote";                              
            else if (documento.Contains("ApplicationResponse"))
                tipoDocumento = "ApplicationResponse";
            else if (documento.Contains("AttachedDocument"))
                tipoDocumento = "AttachedDocument";
            else if (documento.Contains("<Invoice"))
                tipoDocumento = "Invoice";
            else if (documento.Contains("<CreditNote"))
                tipoDocumento = "CreditNote";
            else if (documento.Contains("<DebitNote"))
                tipoDocumento = "DebitNote";
            else if (documento.Contains("<NominaIndividualDeAjuste"))
                tipoDocumento = "NominaIndividualDeAjuste";
            else if (documento.Contains("<NominaIndividual"))
                tipoDocumento = "NominaIndividual";
            
            return tipoDocumento;
        }

        private Reference ReferenciaDocumento(SignedXml objSigned)
        {
            Reference referencia = new Reference();
            referencia.Uri = "";
            //Se agrega un enveloped transformation a la referencia
            XmlDsigEnvelopedSignatureTransform env = new XmlDsigEnvelopedSignatureTransform();
            referencia.AddTransform(env);
            referencia.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256"; //linea agregada por el algoritmo solicitado por la DIAN      
            referencia.Id = objSigned.Signature.Id + "-ref0";
            return referencia;
        }

        private Reference ReferenciaKeyInfo(SignedXml objSigned)
        {
            Reference referencia = new Reference();
            referencia.Uri = "#KeyInfo";
            referencia.AddTransform(new XmlDsigExcC14NTransform());
            referencia.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256"; //linea agregada por el algoritmo solicitado por la DIAN
            referencia.Id = objSigned.Signature.Id + "-ref1";
            return referencia;
        }

        private Reference ReferenciaSignedProperties(SignedXml objSigned)
        {
            Reference referencia = new Reference();
            referencia.Uri = "#SignedPropertiesId";
            referencia.Type = "http://uri.etsi.org/01903#SignedProperties";
            referencia.AddTransform(new XmlDsigExcC14NTransform());
            referencia.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256"; //linea agregada por el algoritmo solicitado por la DIAN
            referencia.Id = objSigned.Signature.Id + "-ref2";
            return referencia;
        }

        private KeyInfo GeneraKeyInfo(X509Certificate2 x509)
        {
            KeyInfoX509Data keyInfoData = new KeyInfoX509Data(x509);
            KeyInfo keyInfo = new KeyInfo();            
            keyInfo.Id = "KeyInfo";
            keyInfo.AddClause(keyInfoData);

            return keyInfo;
        }

        private DataObject XadesNodes(X509Certificate2 x509, XmlDocument documentoXml, SignedXml objSigned, string tipodoc, int firmaPropia,string fechaFirmaDocto=null)
        {
            
            XmlElement QualifyingProperties;
            XmlElement SignatureProperties;            

            string URI = "http://uri.etsi.org/01903/v1.3.2#";

            //Se crea el nodo QualifyingProperties
            QualifyingProperties = documentoXml.CreateElement("xades", "QualifyingProperties", URI);
            QualifyingProperties.SetAttribute("Target", "#" + objSigned.Signature.Id);
            QualifyingProperties.SetAttribute("xmlns:xades141", "http://uri.etsi.org/01903/v1.4.1#");

            //Se crea el nodo SignedProperties
            SignatureProperties = documentoXml.CreateElement("xades", "SignedProperties", URI);
            SignatureProperties.SetAttribute("Id", "SignedPropertiesId");

            //Se crea el nodo SignedSignatureProperties
            XmlElement SignedSignatureProperties = documentoXml.CreateElement("xades", "SignedSignatureProperties", URI);

            //Se agrega el nodo SigningTime (Fecha y hora de firma)
            SignedSignatureProperties.AppendChild(SigningTimeNode(documentoXml, URI, tipodoc, fechaFirmaDocto:fechaFirmaDocto));

            #region SigningCertificade
            //Se crea el nodo SigningCertificate
            XmlElement SigningCertificate = documentoXml.CreateElement("xades", "SigningCertificate", URI);

            //SE CREA LA CADENA DE CERTS
            X509Chain chain = new X509Chain();
            chain.Build(x509);

            foreach (X509ChainElement c in chain.ChainElements)
            {
                //Por cada cadena se crea un nodo cert
                SigningCertificate.AppendChild(CertNode(documentoXml, URI, c.Certificate));

            }
           
            //Se agrega el SigningCertificade al elemento SignedSignatureProperties
            SignedSignatureProperties.AppendChild(SigningCertificate);

            #endregion
            //Se agregan los elementos del SignaturePolicyIdentifier
            SignedSignatureProperties.AppendChild(SignaturePolicyIdentifierNode(documentoXml, URI));
            
            //Se agregan los elementos de SignerRole
            SignedSignatureProperties.AppendChild(SignerRoleNode(documentoXml, firmaPropia, URI));

            
            SignatureProperties.AppendChild(SignedSignatureProperties);

            QualifyingProperties.AppendChild(SignatureProperties);

            DataObject dataObject = new DataObject
            {
                Data = QualifyingProperties.SelectNodes("."),
            };

            return dataObject;
        }

        private XmlElement SigningTimeNode(XmlDocument documentoXml, string URI, string tipodoc, string fechaFirmaDocto=null)
        {
            XmlElement SigningTime = documentoXml.CreateElement("xades", "SigningTime", URI);
            DateTimeOffset now = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);
            string formattedNow = string.Empty;
            //if (retrasoInt != 0)
            //{
            //    if (retrasoInt > 0)
            //        retrasoInt = -(retrasoInt);

            //    DateTimeOffset retraso = now.AddMilliseconds(retrasoInt);
            //    ////PARCHE PARA QUITARLE N SEGUNDOS


            //    ////SE COMPARA QUE LA HORA ASIGNADA NO SEA MENOR A LA HORA DE LA FACTURA
            //    XmlNode fechaFactura = documentoXml.SelectSingleNode(String.Format("/*[local-name()='{0}']/*[local-name()='IssueDate']", tipodoc));
            //    XmlNode horaFactura = documentoXml.SelectSingleNode(String.Format("/*[local-name()='{0}']/*[local-name()='IssueTime']", tipodoc));

            //    DateTimeOffset tiempoFactura = DateTime.Parse(fechaFactura.InnerText + " " + horaFactura.InnerText);

            //    int comparacion = retraso.CompareTo(tiempoFactura);

            //    ////SI AL AGREGAR EL RETRASO LA HORA DE FIRMA SIGUE SIENDO MAYOR A LA HORA DEL DOCUMENTO TOMO ESA COMO LA HORA DE LA FIRMA
            //    if (comparacion == 1)
            //        now = retraso;
            //    else
            //    {
            //        do
            //        {
            //            //SI CON EL RETRASO MI HORA DE FIRMA ES MENOR A LA HORA DEL DOCUMENTO ES DECIR SE "FIRMO" ANTES DE CREARSE EL DOC
            //            TimeSpan dif = tiempoFactura.Subtract(retraso);
            //            Thread.Sleep(dif);
            //            now = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);
            //            retraso = now.AddSeconds(retrasoInt);
            //            comparacion = retraso.CompareTo(tiempoFactura);;
            //            now = retraso;
            //        }
            //        while (comparacion == -1);
            //    }
            //}

            string documentoValidacion = documentoXml.SelectSingleNode("/*").LocalName;
            if (fechaFirmaDocto=="1" && !documentoValidacion.Contains("AttachedDocument")  && tipodoc != "NominaIndividual" && tipodoc != "NominaIndividualDeAjuste")
            {
                XmlNode fechaFactura;
                XmlNode horaFactura;
                //if (tipodoc == "NominaIndividual" || tipodoc == "NominaIndividualDeAjuste")
                //{
                //    fechaFactura = documentoXml.SelectSingleNode(String.Format("/*[local-name()='{0}']/*[local-name()='InformacionGeneral']", tipodoc))?.Attributes["FechaGen"];
                //    horaFactura = documentoXml.SelectSingleNode(String.Format("/*[local-name()='{0}']/*[local-name()='InformacionGeneral']", tipodoc))?.Attributes["HoraGen"];
                //}
                //else
                //{
                    fechaFactura = documentoXml.SelectSingleNode(String.Format("/*[local-name()='{0}']/*[local-name()='IssueDate']", tipodoc));
                    horaFactura = documentoXml.SelectSingleNode(String.Format("/*[local-name()='{0}']/*[local-name()='IssueTime']", tipodoc));
                //}

             
                DateTimeOffset.TryParse(horaFactura.InnerText, out DateTimeOffset hora);
                DateTimeOffset horafirma = hora.AddMilliseconds(10);

                formattedNow = $"{fechaFactura.InnerText}T{horafirma.ToString("HH:mm:ss.fffzzz")}";

                DateTime fechaActual = DateTime.Now;
                DateTime fechaFirma = DateTime.Parse(formattedNow);

                TimeSpan diferencia = fechaActual - fechaFirma;

                if (diferencia.TotalDays > 10)
                {
                    formattedNow = now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz");
                }

                if (fechaFirma >  fechaActual)
                {
                    formattedNow = now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz");
                }



            }
            else
            {
                formattedNow = now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz");
            }   
            
            SigningTime.InnerText = formattedNow;


            return SigningTime;
        }

        private XmlElement CertNode(XmlDocument documentoXml, string URI, X509Certificate2 x509)
        {

            XmlElement Cert = documentoXml.CreateElement("xades", "Cert", URI);

            XmlElement CertDigest = documentoXml.CreateElement("xades", "CertDigest", URI);

            XmlElement DigestMethod = documentoXml.CreateElement("ds", "DigestMethod", "http://www.w3.org/2000/09/xmldsig#");
            //DigestMethod.SetAttribute("Algorithm", SignedXml.XmlDsigSHA1Url);
            DigestMethod.SetAttribute("Algorithm", "http://www.w3.org/2001/04/xmlenc#sha256"); //actualizacion algoritmo febrero 2018

            XmlElement DigestValue = documentoXml.CreateElement("ds", "DigestValue", "http://www.w3.org/2000/09/xmldsig#");
            //DigestValue.InnerText = Convert.ToBase64String(x509.GetCertHash());

            //se obitene el hash 256 del certificado

            SHA256 cryptoServiceProvider2 = SHA256.Create();
            var hash = cryptoServiceProvider2.ComputeHash(x509.GetRawCertData());
            DigestValue.InnerText = Convert.ToBase64String(hash);
            

            CertDigest.AppendChild(DigestMethod);
            CertDigest.AppendChild(DigestValue);


            Cert.AppendChild(CertDigest);

            var index = x509.IssuerName.Name.IndexOf("1.3.6.1.4.1.31136.1.1.10.2");

            Cert.AppendChild(IssuerSerialNode(documentoXml, URI, x509));
            ////Se crea el elemento IssuerSerial
            //if (index < 0)
            //    Cert.AppendChild(IssuerSerialNode(documentoXml, URI, x509));
            //else
            //    Cert.AppendChild(IssuerSerialNodeTwo(documentoXml, URI, x509));

            return Cert;
        }

        private XmlElement IssuerSerialNode(XmlDocument documentoXml, string URI, X509Certificate2 x509)
        {
            string IssuerSerialStr = string.Empty;
            XmlElement IssuerSerial = documentoXml.CreateElement("xades", "IssuerSerial", URI);
            XmlElement X509IssuerName = documentoXml.CreateElement("ds", "X509IssuerName", "http://www.w3.org/2000/09/xmldsig#");
            string nameEncoding;
            char[] bytes = x509.IssuerName.Name.ToArray();
            byte[] utfBytes = Encoding.UTF8.GetBytes(bytes);
            nameEncoding = Encoding.UTF8.GetString(utfBytes);
            nameEncoding = nameEncoding.Replace(@"""", string.Empty);
            string IssuerNameStr = nameEncoding;

            //Declaracion variables
            var oid = "";           
            var SERIALNUMBER = "";
            var T = "";           
            var E = "";
            var Description = "";

            var oid_R = "";
            var T_R = "";
            var SERIALNUMBER_R = "";
            var Descripcion_R = "";
            var E_R = "";

            if (IssuerNameStr.Contains("1.3.6.1.4.1.31136.1.1.10.2"))
            {
                oid_R = Parse(IssuerNameStr, "1.3.6.1.4.1.31136.1.1.10.2").FirstOrDefault();
                oid = ToHex(oid_R);
                //IssuerNameStr = IssuerNameStr.Replace("1.3.6.1.4.1.31136.1.1.10.2=", "1.3.6.1.4.1.31136.1.1.10.2=#0c");
                IssuerNameStr = IssuerNameStr.Replace(oid_R, ("#0c" + oid));
            }

            if (IssuerNameStr.Contains("BOGOTÁ,"))
            {
                IssuerNameStr = IssuerNameStr.Replace("BOGOTÁ,", "BOGOTÁ\\,");
            }


            if (IssuerNameStr.Contains(", T="))
            {
                T_R = Parse(IssuerNameStr, ", T").FirstOrDefault();
                T = ToHex(T_R);
                IssuerNameStr = IssuerNameStr.Replace((", T=" + T_R), (", T=" + T));
                IssuerNameStr = IssuerNameStr.Replace(", T=", ",2.5.4.12=#0c");

            }


            if (IssuerNameStr.Contains("E="))
            {
                E_R = Parse(IssuerNameStr, "E").FirstOrDefault();
                E = ToHex(E_R);
                IssuerNameStr = IssuerNameStr.Replace(("E=" + E_R), ("E=" + E));
                IssuerNameStr = IssuerNameStr.Replace("E=", "1.2.840.113549.1.9.1=#16");

            }

            if (IssuerNameStr.Contains("SERIALNUMBER"))
            {
                SERIALNUMBER_R = Parse(IssuerNameStr, "SERIALNUMBER").FirstOrDefault();
                SERIALNUMBER = ToHex(SERIALNUMBER_R);
                IssuerNameStr = IssuerNameStr.Replace(("SERIALNUMBER=" + SERIALNUMBER_R), ("SERIALNUMBER=" + SERIALNUMBER));
                IssuerNameStr = IssuerNameStr.Replace("SERIALNUMBER=", "2.5.4.5 =#13");

            }

            if (IssuerNameStr.Contains("Description="))
            {
                Descripcion_R = Parse(IssuerNameStr, "Description").FirstOrDefault();
                Description = ToHex(Descripcion_R);
                IssuerNameStr = IssuerNameStr.Replace(("Description=" + Descripcion_R), ("Description=" + Description));
                IssuerNameStr = IssuerNameStr.Replace("Description=", "2.5.4.13=#0c");

            }
            
            IssuerSerialStr = IssuerNameStr;

            X509IssuerName.InnerText = IssuerSerialStr;
            XmlElement X509SerialNumber = documentoXml.CreateElement("ds", "X509SerialNumber", "http://www.w3.org/2000/09/xmldsig#");
            //Se convierte el valor hexadecimal que tiene el x509.serialnumber en decimal           
            X509SerialNumber.InnerText = HexToDecimal(x509.SerialNumber);

            IssuerSerial.AppendChild(X509IssuerName);
            IssuerSerial.AppendChild(X509SerialNumber);

            return IssuerSerial;
        }

        private string HexToDecimal(string hex)
        {
            List<int> dec = new List<int> { 0 };   // decimal result

            foreach (char c in hex)
            {
                int carry = Convert.ToInt32(c.ToString(), 16);
                // initially holds decimal value of current hex digit;
                // subsequently holds carry-over for multiplication

                for (int i = 0; i < dec.Count; ++i)
                {
                    int val = dec[i] * 16 + carry;
                    dec[i] = val % 10;
                    carry = val / 10;
                }

                while (carry > 0)
                {
                    dec.Add(carry % 10);
                    carry /= 10;
                }
            }

            var chars = dec.Select(d => (char)('0' + d));
            var cArr = chars.Reverse().ToArray();
             return new string(cArr);
        }

        private static List<string> Parse(string data, string delimiter)
        {
            if (data == null) return null;
            if (!delimiter.EndsWith("=")) delimiter = delimiter + "=";
            if (!data.Contains(delimiter)) return null;
            //base case
            var result = new List<string>();
            int start = data.IndexOf(delimiter) + delimiter.Length;
            int length = data.IndexOf(',', start) - start;
            if (length == 0) return null; //the group is empty
            if (length > 0)
            {
                result.Add(data.Substring(start, length));
                //only need to recurse when the comma was found, because there could be more groups
                var rec = Parse(data.Substring(start + length), delimiter);
                if (rec != null) result.AddRange(rec); //can't pass null into AddRange() :(
            }
            else //no comma found after current group so just use the whole remaining string
            {
                result.Add(data.Substring(start));
            }
            return result;
        }

        private string ToHex(string cadena)
        {
            string cadenaHex = string.Empty;
            byte[] bytes = Encoding.UTF8.GetBytes(cadena);
            if (bytes.Length < 128)
            {
                cadenaHex = bytes.Length.ToString("x2");
            }
            else
            {
                int num = 0;
                do
                {
                    ++num;
                }
                while (bytes.Length > (256 ^ num));
                cadenaHex = "8" + num.ToString() + bytes.Length.ToString("x" + (num * 2).ToString());
            }

            cadenaHex = cadenaHex + BitConverter.ToString(bytes).Replace("-", string.Empty).ToLower();

            return cadenaHex;
        }

        private XmlElement SignaturePolicyIdentifierNode(XmlDocument documentoXml, string URI)
        {
            //Se crea el elemento SignaturePolicyIdentifier
            XmlElement SignaturePolicyIdentifier = documentoXml.CreateElement("xades", "SignaturePolicyIdentifier", URI);

            //Se crea el elemento signaturepolicyid
            XmlElement SignaturePolicyId = documentoXml.CreateElement("xades", "SignaturePolicyId", URI);

            //Se crean los elementos internos de signaturepolicyid SigPolicyId & SigPolicyHash
            XmlElement SigPolicyId = documentoXml.CreateElement("xades", "SigPolicyId", URI);
            //Nodo interno de SigPolicyId
            XmlElement Identifier = documentoXml.CreateElement("xades", "Identifier", URI);
            
            Identifier.InnerText = "https://facturaelectronica.dian.gov.co/politicadefirma/v2/politicadefirmav2.pdf";
            SigPolicyId.AppendChild(Identifier);

            XmlElement Description = documentoXml.CreateElement("xades", "Description", URI);
            Description.InnerText = "Política de firma para facturas electrónicas de la República de Colombia.";
            SigPolicyId.AppendChild(Identifier);
            XmlElement SigPolicyHash = documentoXml.CreateElement("xades", "SigPolicyHash", URI);
            //elementos internos de SigPolicyHash
            XmlElement DigestMethodPolicy = documentoXml.CreateElement("ds", "DigestMethod", "http://www.w3.org/2000/09/xmldsig#");
            //DigestMethodPolicy.SetAttribute("Algorithm", SignedXml.XmlDsigSHA1Url);
            DigestMethodPolicy.SetAttribute("Algorithm", "http://www.w3.org/2001/04/xmlenc#sha256"); //actualizacion firma febrero 2018

            XmlElement DigestValuePolicy = documentoXml.CreateElement("ds", "DigestValue", "http://www.w3.org/2000/09/xmldsig#");
            //CODIGO PARA GENERAR EL HASH DEL PDF, DE SER NECESARIO SE DESCOMENTA, POR AHORA SE ASIGNA LA CADENA DEL HASH POR DEFAULT PARA NO CONSUMIR MAS RECURSOS
            /*
                WebClient wc = new WebClient();         
                byte[] pdfPolicy = wc.DownloadData("https://facturaelectronica.dian.gov.co/politicadefirma/v2/politicadefirmav2.pdf");
                SHA256 cryptoServiceProvider2 = new SHA256CryptoServiceProvider();
                byte[] sha3 = cryptoServiceProvider2.ComputeHash(pdfPolicy);
                DigestValuePolicy.InnerText = Convert.ToBase64String(sha3);
            */
            
            //DigestValuePolicy.InnerText = "XJBT29ZUlz0WFCFtZYjbuGhitex7zbVsDa2Jw+JMDgc="; //politicadefirmav1 con SHA256
            DigestValuePolicy.InnerText = "dMoMvtcG5aIzgYo0tIsSQeVJBDnUnfSOfBpxXrmor0Y="; //politicadefirmav1 con SHA256
            SigPolicyHash.AppendChild(DigestMethodPolicy);
            SigPolicyHash.AppendChild(DigestValuePolicy);

            SignaturePolicyId.AppendChild(SigPolicyId);
            SignaturePolicyId.AppendChild(SigPolicyHash);

            SignaturePolicyIdentifier.AppendChild(SignaturePolicyId);

            return SignaturePolicyIdentifier;
        }

        private XmlElement SignerRoleNode(XmlDocument documentoXml, int firmaPropia, string URI)
        {
            XmlElement SignerRole = documentoXml.CreateElement("xades", "SignerRole", URI);
            XmlElement ClaimedRoles = documentoXml.CreateElement("xades", "ClaimedRoles", URI);
            XmlElement ClaimedRole = documentoXml.CreateElement("xades", "ClaimedRole", URI);
            if (firmaPropia == 0)
            {
                ClaimedRole.InnerText = "third party";
            }
            else
            {
                ClaimedRole.InnerText = "supplier";
            }

            //ClaimedRole.InnerText = "third party";
            //ClaimedRole.InnerText = "supplier";
            ClaimedRoles.AppendChild(ClaimedRole);
            SignerRole.AppendChild(ClaimedRoles);

            return SignerRole;
        }

        private void extraerLlave(RSACryptoServiceProvider key, X509Certificate2 x509, int intento) {
            try {
                    //Syslog.Info("** Intento: " + intento + " De obtener la llave privada ");
                    key.FromXmlString(x509.PrivateKey.ToXmlString(true));
                    //Syslog.Info("** Intento: " + intento + " Exitoso De obtener la llave privada ");
            }
            catch (Exception e) {
                if (intento < 10)
                {
                    intento++;
                    Thread.Sleep(500);
                    extraerLlave(key, x509, intento);
                }
                else {
                    throw new Exception("No fue posible extraer la llave privada del certificado, por favor solicitar nuevamente el certificado a su proveedor indicando la inconsistencia.");
                }
            }

           
        }

      
                   
    }
}
