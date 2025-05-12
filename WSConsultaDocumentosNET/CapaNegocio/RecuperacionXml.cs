using Microsoft.Extensions.Configuration;
using System;
using System.Text;
using System.Xml;
using CD_CapaEntidad;
using AWS;

namespace CD_CapaNegocio
{
    public class RecuperacionXml
    {
        private readonly IConfiguration _config;
        private readonly IDownloadFilesAWS _awsService;
        private readonly string _bucketName;
        private readonly string _bucketNameTicket;

        public RecuperacionXml(IConfiguration config, IDownloadFilesAWS awsService)
        {
            _config = config;
            _awsService = awsService;
            _bucketName = _config["AppSettings:bucketNameXml"] ?? throw new ArgumentNullException("bucketNameXml no configurado");
            _bucketNameTicket = _config["AppSettings:bucketNameXmlTickete"] ?? throw new ArgumentNullException("bucketNameTicket no configurado");
        }

        public async Task<string> ObtenerXmlDesdeAwsS3(string prefijoTipoDoc, string nitFacturador, string folio, bool esAppRespDian = false)
        {
            try
            {
                var fileName = $"{prefijoTipoDoc}-{nitFacturador}-{folio}{(esAppRespDian ? "-DIAN" : "")}.xml";
                var bucket = EsDocumentoTickete(prefijoTipoDoc) ? _bucketNameTicket : _bucketName;

                var strBase64Xml = await _awsService.ReadObjectDataAsync(fileName, bucket);

                if (strBase64Xml == "error") return string.Empty;

                return ValidarYDecodificarXml(strBase64Xml);
            }
            catch (Exception ex)
            {
                // Loggear error aquí si usas ILogger
                return string.Empty;
            }
        }

        private bool EsDocumentoTickete(string tipoDoc) =>
            tipoDoc == "ncs" || tipoDoc == "ds" || tipoDoc == "nds";

        private string ValidarYDecodificarXml(string base64Xml)
        {
            try
            {
                var xmlBytes = Convert.FromBase64String(base64Xml);
                var xmlContent = Encoding.UTF8.GetString(xmlBytes);
                new XmlDocument().LoadXml(xmlContent); // Validación XML
                return xmlContent;
            }
            catch
            {
                return string.Empty;
            }
        }

        public string ObtenerPrefijoTipoDoc(TipoDocumentoElectronico AIntTipoDoc)
        {
            string strPrefijoTipo;

            switch (AIntTipoDoc)
            {
                case TipoDocumentoElectronico.Invoice:
                    strPrefijoTipo = "f";
                    break;

                case TipoDocumentoElectronico.CreditNote:
                case TipoDocumentoElectronico.DebitNote:
                    strPrefijoTipo = "n";
                    break;

                case TipoDocumentoElectronico.NominaIndividual:
                    strPrefijoTipo = "ni";
                    break;

                case TipoDocumentoElectronico.NominaIndividualDeAjuste:
                    strPrefijoTipo = "na";
                    break;

                case TipoDocumentoElectronico.Tickete:
                    strPrefijoTipo = "ds";
                    break;

                case TipoDocumentoElectronico.TicketeCreditNote:
                    strPrefijoTipo = "ncs";
                    break;

                case TipoDocumentoElectronico.TicketeDebitNote:
                    strPrefijoTipo = "nds";
                    break;

                default:
                    throw new Exception("No existe prefijo para el tipo de documento " + AIntTipoDoc);
            }
            return strPrefijoTipo;
        }
    }
}
