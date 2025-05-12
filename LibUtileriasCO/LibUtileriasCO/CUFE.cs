using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using LibUtileriasCO.Propiedades;
using LibUtileriasCO.XSD;

namespace LibUtileriasCO
{
    public class CUFE
    {
        public string strCufe = string.Empty;
        public string strQRCode = string.Empty;

        public CUFE(string documento, string claveTecnica, string ambiente, string pinSW)
        {
            var objDocumento = extraInfoXML(documento, Propiedades.tipoDocumento.defineTipoDocumento(documento));

            List<string> CufeQR ;

            // RRPC|24-02-2021|Se comenta por su complicada lectura.
            //CufeQR = (tipoDocumento.defineTipoDocumento(documento) == tipoDocumento.InvoiceDocument) ? generaCufeQR(objDocumento, claveTecnica, ambiente, pinSW) : (tipoDocumento.defineTipoDocumento(documento) == tipoDocumento.CreditNoteDocument) ? generaUUIDNCQR(objDocumento, claveTecnica, ambiente, pinSW) : generaUUIDNDQR(objDocumento, claveTecnica, ambiente, pinSW);

            // Inicia|RRPC|24-21-2021|Reemplaza la línea anterior para facilitar la lectura.
            if (tipoDocumento.defineTipoDocumento(documento) == tipoDocumento.InvoiceDocument)
            {
                CufeQR = generaCufeQR(objDocumento, claveTecnica, ambiente, pinSW);
            }
            else
            {
                if (tipoDocumento.defineTipoDocumento(documento) == tipoDocumento.CreditNoteDocument)
                {
                    CufeQR = generaUUIDNCQR(objDocumento, claveTecnica, ambiente, pinSW);
                }
                else
                {
                    CufeQR = generaUUIDNDQR(objDocumento, claveTecnica, ambiente, pinSW);
                }
            }
            // Termina|RRPC|24-21-2021|

            strCufe = CufeQR[0];
            strQRCode = CufeQR[1];
        }

        public extraeDatosDocumento extraInfoXML(string xml, int tipoDoc)
        {
            extraeDatosDocumento objetoInfo = new extraeDatosDocumento();
            switch (tipoDoc)
            {
                case tipoDocumento.InvoiceDocument:
                    InvoiceType midocInvoice = new InvoiceType();
                    XmlSerializer serializerfac = new System.Xml.Serialization.XmlSerializer(typeof(InvoiceType));
                    XmlDocument docfac = new XmlDocument();
                    docfac.LoadXml(xml);
                    XmlReader readerfac = new XmlNodeReader(docfac);
                    objetoInfo.factura = (InvoiceType)serializerfac.Deserialize(readerfac);
                    DianExtensionsType dianExtensions = new DianExtensionsType();
                    serializerfac = new XmlSerializer(typeof(DianExtensionsType));
                    docfac.LoadXml(objetoInfo.factura.UBLExtensions[0].ExtensionContent.OuterXml);
                    readerfac = new XmlNodeReader(docfac);
                    objetoInfo.dianExtensions = (DianExtensionsType)serializerfac.Deserialize(readerfac);
                    break;
                case tipoDocumento.DebitNoteDocument:
                    DebitNoteType debit = new DebitNoteType();
                    XmlSerializer serializaDebit = new XmlSerializer(typeof(DebitNoteType));
                    XmlDocument docDebit = new XmlDocument();
                    docDebit.LoadXml(xml);
                    XmlReader readerDebit = new XmlNodeReader(docDebit);
                    objetoInfo.notaDebito = (DebitNoteType)serializaDebit.Deserialize(readerDebit);
                    serializaDebit = new XmlSerializer(typeof(DianExtensionsType));
                    docDebit.LoadXml(objetoInfo.notaDebito.UBLExtensions[0].ExtensionContent.OuterXml);
                    readerDebit = new XmlNodeReader(docDebit);
                    objetoInfo.dianExtensions = (DianExtensionsType)serializaDebit.Deserialize(readerDebit);
                    break;
                case tipoDocumento.CreditNoteDocument:
                    CreditNoteType midocCredit = new CreditNoteType();
                    XmlSerializer serializercredit = new XmlSerializer(typeof(CreditNoteType));
                    XmlDocument doccredit = new XmlDocument();
                    doccredit.LoadXml(xml);
                    XmlReader readercredit = new XmlNodeReader(doccredit);
                    objetoInfo.notaCredito = (CreditNoteType)serializercredit.Deserialize(readercredit);
                    DianExtensionsType dianExtensionscredit = new DianExtensionsType();
                    serializercredit = new XmlSerializer(typeof(DianExtensionsType));
                    doccredit.LoadXml(objetoInfo.notaCredito.UBLExtensions[0].ExtensionContent.OuterXml);
                    readercredit = new XmlNodeReader(doccredit);
                    objetoInfo.dianExtensions = (DianExtensionsType)serializercredit.Deserialize(readercredit);
                    break;
            }
            return objetoInfo;
        }

        private static List<string> generaCufeQR(extraeDatosDocumento objDocumento, string clavetecnica, string ambiente, string pinsw)
        {
            var resultado = new List<string>();
            string folio = objDocumento.factura.ID.Value;
            DateTime fecha = objDocumento.factura.IssueDate.Value;
            DateTime hora = objDocumento.factura.IssueTime.Value;
            decimal totalsinimpuestos = objDocumento.factura.LegalMonetaryTotal.LineExtensionAmount.Value;
            decimal resolucion = objDocumento.dianExtensions.InvoiceControl.InvoiceAuthorization.Value;
            string prefijo = objDocumento.dianExtensions.InvoiceControl.AuthorizedInvoices.Prefix;
            decimal totalconimpuestos = objDocumento.factura.LegalMonetaryTotal.PayableAmount.Value;
            string nitemisor = objDocumento.factura.AccountingSupplierParty.Party.PartyTaxScheme[0].CompanyID.Value;
            string nitadquiriente = objDocumento.factura.AccountingCustomerParty.Party.PartyTaxScheme[0].CompanyID.Value;
            string fechacufe = fecha.ToString("yyyy-MM-dd");
            string horacufe = hora.ToString("HH:mm:sszzz");
            decimal total01 = 0;
            decimal total04 = 0;
            decimal total03 = 0;
            decimal otrosimp = 0;
            if (objDocumento.factura.TaxTotal != null)
            {
                foreach (var taxtotal in objDocumento.factura.TaxTotal)
                {
                    if (taxtotal.TaxSubtotal != null)
                    {
                        foreach (var subtotal in taxtotal.TaxSubtotal)
                        {
                            if (subtotal.TaxCategory != null)
                            {
                                if (subtotal.TaxCategory.TaxScheme != null)
                                {
                                    if (subtotal.TaxCategory.TaxScheme.ID != null)
                                    {
                                        switch (subtotal.TaxCategory.TaxScheme.ID.Value)
                                        {
                                            case "01":
                                                total01 = total01 + subtotal.TaxAmount.Value;
                                                break;
                                            case "04":
                                                total04 = total04 + subtotal.TaxAmount.Value;
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                            case "03":
                                                total03 = total03 + subtotal.TaxAmount.Value;
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                            default:
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                        }
                                    }
                                }
                            }
                            //por si la suma no cuadra
                            decimal total01DIAN = 0;
                            if (subtotal.TaxCategory.TaxScheme.ID.Value == "01")
                            {
                                total01DIAN = taxtotal.TaxAmount.Value;
                                if (total01 != total01DIAN)
                                {
                                    total01 = total01DIAN;
                                }
                            }
                        }
                    }
                }
            }
            string cadena01 = (total01 == 0) ? "0.00" : DevuelveConversionCadena(total01.ToString());
            string cadena04 = (total04 == 0) ? "0.00" : DevuelveConversionCadena(total04.ToString());
            string cadena03 = (total03 == 0) ? "0.00" : DevuelveConversionCadena(total03.ToString());
            string cadenaotrosimp = (otrosimp == 0) ? "0.00" : DevuelveConversionCadena((otrosimp).ToString());

            string cufe = string.Empty;
            string cadenaqr = string.Empty;
            if (clavetecnica == "impreso")
            {
                cufe = objDocumento.factura.UUID.Value;
                if (objDocumento.factura.InvoiceTypeCode.Value == "05")
                {
                    //Docto Soporte
                    cadenaqr = string.Format("NumDS:{0}\nFecDS:{1}\nHorDS:{2}\nNumSNO:{3}\nDocABS:{4}\nValDS:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolDS:{8}\nCUDS:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, objDocumento.dianExtensions.QRCode);
                }
                else
                {
                    cadenaqr = string.Format("NumFac:{0}\nFecFac:{1}\nHorFac:{2}\nNitFac:{3}\nDocAdq:{4}\nValFac:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolFac:{8}\nCUFE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, objDocumento.dianExtensions.QRCode);
                }
            }
            else
            {
                string cadenacufe = string.Empty;
                if (objDocumento.factura.InvoiceTypeCode.Value == "20")
                {
                    //POS Tiequete Electronico
                    cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}{11}{12}{13}{14}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, "04", cadena04, "03", cadena03, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, "11981", ambiente);
                    cufe = encriptaCadena(cadenacufe);
                    cadenaqr = string.Format("NumDE:{0}\nFecDE:{1}\nHorDE:{2}\nNumSNO:{3}\nDocABS:{4}\nValDE:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolDE:{8}\nCUDE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
                }
                else if (objDocumento.factura.InvoiceTypeCode.Value != "03" && objDocumento.factura.InvoiceTypeCode.Value != "05")//LCY|11/03/2021|PC-1232 RQ-Incorporar compatibilidad con Documentos Soporte en el Servicio de Recepción
                { 
                    cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}{11}{12}{13}{14}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, "04", cadena04, "03", cadena03, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, clavetecnica, ambiente);
                    cufe = encriptaCadena(cadenacufe);
                    cadenaqr = string.Format("NumFac:{0}\nFecFac:{1}\nHorFac:{2}\nNitFac:{3}\nDocAdq:{4}\nValFac:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolFac:{8}\nCUFE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
                }
                else if (objDocumento.factura.InvoiceTypeCode.Value != "05")
                { 
                    cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}{11}{12}{13}{14}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, "04", cadena04, "03", cadena03, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, pinsw, ambiente);
                    cufe = encriptaCadena(cadenacufe);
                    cadenaqr = string.Format("NumFac:{0}\nFecFac:{1}\nHorFac:{2}\nNitFac:{3}\nDocAdq:{4}\nValFac:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolFac:{8}\nCUFE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
                }
                
                if (objDocumento.factura.InvoiceTypeCode.Value == "05")
                {
                    //Docto Soporte
                    cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, pinsw, ambiente);
                    cufe = encriptaCadena(cadenacufe);
                    cadenaqr = string.Format("NumDS:{0}\nFecDS:{1}\nHorDS:{2}\nNumSNO:{3}\nDocABS:{4}\nValDS:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolDS:{8}\nCUDS:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
                }

                //if (objDocumento.factura.InvoiceTypeCode.Value == "20")
                //{
                //    //POS Tiequete Electronico
                //    cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, pinsw, ambiente);
                //    cufe = encriptaCadena(cadenacufe);
                //    cadenaqr = string.Format("NumDS:{0}\nFecDS:{1}\nHorDS:{2}\nNumSNO:{3}\nDocABS:{4}\nValDS:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolDS:{8}\nCUDS:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
                //}
            }
            
            Encoding utf_8 = System.Text.Encoding.UTF8;
            if (cadenaqr.Contains("&") && !cadenaqr.Contains("&amp;"))
            {
                cadenaqr = cadenaqr.Replace("&", "&amp;");
            }
            string s_unicode = cadenaqr;
            byte[] utf8Bytes = Encoding.UTF8.GetBytes(s_unicode);
            cadenaqr = Encoding.UTF8.GetString(utf8Bytes);
            resultado.Add(cufe);
            resultado.Add(cadenaqr);
            resultado.Add(clavetecnica);
            return resultado;
        }

        public static List<string> generaUUIDNDQR(extraeDatosDocumento objDocumento, string clavetecnica, string ambiente, string pinsw)
        {
            var resultado = new List<string>();
            DateTime fecha = objDocumento.notaDebito.IssueDate.Value;
            DateTime hora = objDocumento.notaDebito.IssueTime.Value;
            decimal totalsinimpuestos = objDocumento.notaDebito.RequestedMonetaryTotal.LineExtensionAmount.Value;
            decimal totalconimpuestos = objDocumento.notaDebito.RequestedMonetaryTotal.PayableAmount.Value;
            string fechacufe = fecha.ToString("yyyy-MM-dd");
            string horacufe = hora.ToString("HH:mm:sszzz");
            string folio = objDocumento.notaDebito.ID.Value;
            string nitemisor = objDocumento.notaDebito.AccountingSupplierParty.Party.PartyTaxScheme[0].CompanyID.Value;
            string nitadquiriente = objDocumento.notaDebito.AccountingCustomerParty.Party.PartyTaxScheme[0].CompanyID.Value;
            decimal total01 = 0;
            decimal total04 = 0;
            decimal total03 = 0;
            decimal otrosimp = 0;
            if (objDocumento.notaDebito.TaxTotal != null)
            {
                foreach (var taxtotal in objDocumento.notaDebito.TaxTotal)
                {
                    if (taxtotal.TaxSubtotal != null)
                    {
                        foreach (var subtotal in taxtotal.TaxSubtotal)
                        {
                            if (subtotal.TaxCategory != null)
                            {
                                if (subtotal.TaxCategory.TaxScheme != null)
                                {
                                    if (subtotal.TaxCategory.TaxScheme.ID != null)
                                    {
                                        switch (subtotal.TaxCategory.TaxScheme.ID.Value)
                                        {
                                            case "01":
                                                total01 = total01 + subtotal.TaxAmount.Value;
                                                break;
                                            case "04":
                                                total04 = total04 + subtotal.TaxAmount.Value;
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                            case "03":
                                                total03 = total03 + subtotal.TaxAmount.Value;
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                            default:
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }
            string cadena01 = (total01 == 0) ? "0.00" : DevuelveConversionCadena(total01.ToString());
            string cadena04 = (total04 == 0) ? "0.00" : DevuelveConversionCadena(total04.ToString());
            string cadena03 = (total03 == 0) ? "0.00" : DevuelveConversionCadena(total03.ToString());
            string cadenaotrosimp = (otrosimp == 0) ? "0.00" : DevuelveConversionCadena((otrosimp).ToString());

            string cufe = string.Empty;
            string cadenaqr = string.Empty;
            if (clavetecnica == "impreso")
            {
                cufe = objDocumento.notaDebito.UUID.Value;
                cadenaqr = string.Format("NumFac:{0}\nFecFac:{1}\nHorFac:{2}\nNitFac:{3}\nDocAdq:{4}\nValFac:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolFac:{8}\nCUDE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, objDocumento.dianExtensions.QRCode);
            }
            else
            {
                string cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}{11}{12}{13}{14}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, "04", cadena04, "03", cadena03, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, pinsw, ambiente);
                cufe = encriptaCadena(cadenacufe);
                cadenaqr = string.Format("NumFac:{0}\nFecFac:{1}\nHorFac:{2}\nNitFac:{3}\nDocAdq:{4}\nValFac:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolFac:{8}\nCUDE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
            }

            System.Text.Encoding utf_8 = System.Text.Encoding.UTF8;
            string s_unicode = cadenaqr;
            byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(s_unicode);
            cadenaqr = System.Text.Encoding.UTF8.GetString(utf8Bytes);
            resultado.Add(cufe);
            resultado.Add(cadenaqr);
            return resultado;
        }

        public static List<string> generaUUIDNCQR(extraeDatosDocumento objDocumento, string clavetecnica, string ambiente, string pinsw)
        {
            var resultado = new List<string>();
            DateTime fecha = objDocumento.notaCredito.IssueDate.Value;
            DateTime hora = objDocumento.notaCredito.IssueTime.Value;
            decimal totalsinimpuestos = objDocumento.notaCredito.LegalMonetaryTotal.LineExtensionAmount.Value;
            decimal totalconimpuestos = objDocumento.notaCredito.LegalMonetaryTotal.PayableAmount.Value;
            string fechacufe = fecha.ToString("yyyy-MM-dd");
            string horacufe = hora.ToString("HH:mm:sszzz");
            string folio = objDocumento.notaCredito.ID.Value;
            string nitemisor = objDocumento.notaCredito.AccountingSupplierParty.Party.PartyTaxScheme[0].CompanyID.Value;
            string nitadquiriente = objDocumento.notaCredito.AccountingCustomerParty.Party.PartyTaxScheme[0].CompanyID.Value;
            decimal total01 = 0;
            decimal total04 = 0;
            decimal total03 = 0;
            decimal otrosimp = 0;
            if (objDocumento.notaCredito.TaxTotal != null)
            {
                foreach (var taxtotal in objDocumento.notaCredito.TaxTotal)
                {
                    if (taxtotal.TaxSubtotal != null)
                    {
                        foreach (var subtotal in taxtotal.TaxSubtotal)
                        {
                            if (subtotal.TaxCategory != null)
                            {
                                if (subtotal.TaxCategory.TaxScheme != null)
                                {
                                    if (subtotal.TaxCategory.TaxScheme.ID != null)
                                    {
                                        switch (subtotal.TaxCategory.TaxScheme.ID.Value)
                                        {
                                            case "01":
                                                total01 = total01 + subtotal.TaxAmount.Value;
                                                break;
                                            case "04":
                                                total04 = total04 + subtotal.TaxAmount.Value;
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                            case "03":
                                                total03 = total03 + subtotal.TaxAmount.Value;
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                            default:
                                                otrosimp = otrosimp + subtotal.TaxAmount.Value;
                                                break;
                                        }
                                    }
                                }
                            }

                            //por si la suma no cuadra
                            decimal total01DIAN = 0;
                            if (subtotal.TaxCategory.TaxScheme.ID.Value == "01")
                            {
                                total01DIAN = taxtotal.TaxAmount.Value;
                                if (total01 != total01DIAN)
                                {
                                    total01 = total01DIAN;
                                }
                            }

                        }
                    }

                }
            }
            string cadena01 = (total01 == 0) ? "0.00" : DevuelveConversionCadena(total01.ToString());
            string cadena04 = (total04 == 0) ? "0.00" : DevuelveConversionCadena(total04.ToString());
            string cadena03 = (total03 == 0) ? "0.00" : DevuelveConversionCadena(total03.ToString());
            string cadenaotrosimp = (otrosimp == 0) ? "0.00" : DevuelveConversionCadena((otrosimp).ToString());

            string cufe = string.Empty;
            string cadenaqr = string.Empty;
            if (clavetecnica == "impreso")
            {
                cufe = objDocumento.notaCredito.UUID.Value;
                if (objDocumento.notaCredito.CreditNoteTypeCode != null && objDocumento.notaCredito.CreditNoteTypeCode.Value == "95")
                    cadenaqr = string.Format("NumDS:{0}\nFecDS:{1}\nHorDS:{2}\nNumSNO:{3}\nDocABS:{4}\nValDS:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolDS:{8}\nCUDS:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, objDocumento.dianExtensions.QRCode);
                else
                    cadenaqr = string.Format("NumFac:{0}\nFecFac:{1}\nHorFac:{2}\nNitFac:{3}\nDocAdq:{4}\nValFac:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolFac:{8}\nCUDE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, objDocumento.dianExtensions.QRCode);
                              
            }
            else
            {
                string cadenacufe = string.Empty;
                if (objDocumento.notaCredito.CreditNoteTypeCode != null && objDocumento.notaCredito.CreditNoteTypeCode.Value == "95")
                {
                    //Docto Soporte
                    cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, pinsw, ambiente);
                    cufe = encriptaCadena(cadenacufe);
                    cadenaqr = string.Format("NumDS:{0}\nFecDS:{1}\nHorDS:{2}\nNumSNO:{3}\nDocABS:{4}\nValDS:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolDS:{8}\nCUDS:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
                }
                else if (objDocumento.notaCredito.CreditNoteTypeCode != null && objDocumento.notaCredito.CreditNoteTypeCode.Value == "94")
                {
                    //POS Tiequete Electronico Ajuste
                    cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}{11}{12}{13}{14}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, "04", cadena04, "03", cadena03, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, "11981", ambiente);
                    cufe = encriptaCadena(cadenacufe);
                    cadenaqr = string.Format("NumDE:{0}\nFecDE:{1}\nHorDE:{2}\nNumSNO:{3}\nDocABS:{4}\nValDE:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolDE:{8}\nCUDE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
                }
                else
                {
                    cadenacufe = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}{11}{12}{13}{14}", folio, fechacufe, horacufe, DevuelveConversionCadena(totalsinimpuestos.ToString()), "01", cadena01, "04", cadena04, "03", cadena03, DevuelveConversionCadena(totalconimpuestos.ToString()), nitemisor, nitadquiriente, pinsw, ambiente);
                    cufe = encriptaCadena(cadenacufe);
                    cadenaqr = string.Format("NumFac:{0}\nFecFac:{1}\nHorFac:{2}\nNitFac:{3}\nDocAdq:{4}\nValFac:{5}\nValIva:{6}\nValOtroIm:{7}\nValTolFac:{8}\nCUDE:{9}\nQRCode:{10}", folio, fechacufe, horacufe, nitemisor, nitadquiriente, DevuelveConversionCadena(totalsinimpuestos.ToString()), cadena01, cadenaotrosimp, DevuelveConversionCadena(totalconimpuestos.ToString()), cufe, string.Format("{0}{1}", (ambiente == "2") ? ConfigurationManager.AppSettings["urlCUFEHab"].ToString() : ConfigurationManager.AppSettings["urlCUFEProd"].ToString(), cufe));
                }
            }

            if (cadenaqr.Contains("&"))
            {
                cadenaqr = cadenaqr.Replace("&", "&amp;");
            }
            System.Text.Encoding utf_8 = System.Text.Encoding.UTF8;
            string s_unicode = cadenaqr;
            byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(s_unicode);
            cadenaqr = System.Text.Encoding.UTF8.GetString(utf8Bytes);
            resultado.Add(cufe);
            resultado.Add(cadenaqr);
            return resultado;
        }

        public static string encriptaCadena(string cadenacufe)
        {
            byte[] data = ASCIIEncoding.UTF8.GetBytes(cadenacufe);
            byte[] result;
            SHA384 shaM = new SHA384Managed();
            result = shaM.ComputeHash(data);
            StringBuilder cadena = new StringBuilder();
            foreach (byte i in result)
            {
                cadena.AppendFormat("{0:x2}", i);
            }
            return cadena.ToString();
        }

        public static string DevuelveConversionCadena(string cadena)
        {
            if (cadena.Contains(",") || cadena.Contains("."))
            {
                //cadena = Convert.ToString(Math.Round(Convert.ToDecimal(cadena), 2, MidpointRounding.AwayFromZero));
                string decimales = string.Empty;
                string[] separadas;
                if (cadena.Contains(","))
                    separadas = cadena.Split(',');
                else
                    separadas = cadena.Split('.');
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
                return cadena;
        }

        public static string AddCUFE(string vXmlDocumento, string cufe, string tipo, string tipofactura, string ambiente)
        {
            XmlDocument vXmlDocto = new XmlDocument();
            vXmlDocto.LoadXml(vXmlDocumento);
            XmlNamespaceManager vObjXmlManagerBase;
            vObjXmlManagerBase = new XmlNamespaceManager(vXmlDocto.NameTable);
            //vObjXmlManagerBase.AddNamespace("fe", "http://www.dian.gov.co/contratos/facturaelectronica/v1");
            vObjXmlManagerBase.AddNamespace("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
            vObjXmlManagerBase.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
            vObjXmlManagerBase.AddNamespace("ext", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");
            vObjXmlManagerBase.AddNamespace("sts", "dian:gov:co:facturaelectronica:Structures-2-1");
            vObjXmlManagerBase.AddNamespace("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");
            if (tipo.ToLower().Equals("fc") && tipofactura != "03")
            {
                XmlNode nodoID = vXmlDocto.SelectSingleNode("//cbc:ID", vObjXmlManagerBase);
                XmlNode node = vXmlDocto.CreateNode(XmlNodeType.Element, "cbc", "UUID", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
                System.Text.Encoding utf_8 = System.Text.Encoding.UTF8;
                string s_unicode = cufe;
                byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(s_unicode);
                string s_unicode2 = System.Text.Encoding.UTF8.GetString(utf8Bytes);
                node.InnerText = s_unicode2;
                XmlElement root = vXmlDocto.DocumentElement;
                XmlAttribute vAtschemeID = vXmlDocto.CreateAttribute("schemeID");
                vAtschemeID.Value = ambiente;
                node.Attributes.Append(vAtschemeID);
                XmlAttribute vAtschemeName = vXmlDocto.CreateAttribute("schemeName");
                if (tipofactura.Equals("05"))
                    vAtschemeName.Value = "CUDS-SHA384"; //LCY 24-05-19 Valor requerido por la DIAN
                else if (tipofactura.Equals("20"))
                    vAtschemeName.Value = "CUDE-SHA384"; //LCY 24-05-19 Valor requerido por la DIAN
                else
                    vAtschemeName.Value = "CUFE-SHA384";

                node.Attributes.Append(vAtschemeName);
                /*XmlAttribute vAtschemeAgencyID = vXmlDocto.CreateAttribute("schemeAgencyID");
                vAtschemeAgencyID.Value = "195";
                node.Attributes.Append(vAtschemeAgencyID);
                XmlAttribute vAtschemeAgencyName = vXmlDocto.CreateAttribute("schemeAgencyName");
                vAtschemeAgencyName.Value = "CO, DIAN(Direccion de Impuestos y Aduanas Nacionales)";
                node.Attributes.Append(vAtschemeAgencyName);
                XmlAttribute vAtschemeURI = vXmlDocto.CreateAttribute("schemeURI");
                vAtschemeURI.Value = "http://www.dian.gov.co/contratos/facturaelectronica/v1/anexo_v1_0.pdf#CUFE";
                node.Attributes.Append(vAtschemeURI);*/
                root.InsertAfter(node, nodoID);
                return vXmlDocto.InnerXml;
            }
            else
            {
                XmlNode nodoID = vXmlDocto.SelectSingleNode("//cbc:ID", vObjXmlManagerBase);
                XmlNode node = vXmlDocto.CreateNode(XmlNodeType.Element, "cbc", "UUID", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
                System.Text.Encoding utf_8 = System.Text.Encoding.UTF8;
                string s_unicode = cufe;
                byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(s_unicode);
                string s_unicode2 = System.Text.Encoding.UTF8.GetString(utf8Bytes);
                node.InnerText = s_unicode2;
                XmlElement root = vXmlDocto.DocumentElement;
                XmlAttribute vAtSchemeID2 = vXmlDocto.CreateAttribute("schemeID");
                vAtSchemeID2.Value = ambiente;
                node.Attributes.Append(vAtSchemeID2);
                XmlAttribute vAtEsquema = vXmlDocto.CreateAttribute("schemeName");
                vAtEsquema.Value = "CUDE-SHA384";  //LCY 24-05-19 Valor requerido por la DIAN
                node.Attributes.Append(vAtEsquema);
                /*XmlAttribute vAtschemeAgencyID = vXmlDocto.CreateAttribute("schemeAgencyID");
                vAtschemeAgencyID.Value = "195";
                node.Attributes.Append(vAtschemeAgencyID);
                XmlAttribute vAtschemeAgencyName = vXmlDocto.CreateAttribute("schemeAgencyName");
                vAtschemeAgencyName.Value = "CO, DIAN(Direccion de Impuestos y Aduanas Nacionales)";
                node.Attributes.Append(vAtschemeAgencyName);*/
                root.InsertAfter(node, nodoID);
                return vXmlDocto.InnerXml;
            }
        }

    }
}