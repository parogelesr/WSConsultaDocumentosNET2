using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using CD_CapaEntidad;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace CD_CapaNegocio
{
    public class AWSConceptos : IAWSConceptos
    {
        private readonly IAmazonS3 _client;
        private readonly string _bucketName;

        public AWSConceptos(IAmazonS3 client, IConfiguration configuration)
        {
            _client = client;
            _bucketName = "pt-siesa";
        }

        public async Task<string> ConsultaObjetosAWSAsync(Descarga descarga)
        {
            return await DescargaPDFAWSAsync(descarga.documentoid);
        }

        private async Task<string> DescargaPDFAWSAsync(string pdfCadena)
        {
            var download = new DescargaArchivos(_client);
            string keyName = await download.ReadObjectDataAsync(pdfCadena, _bucketName);
            return keyName.Equals("ERROR") ? "ERROR" : keyName;
        }
    }
}
