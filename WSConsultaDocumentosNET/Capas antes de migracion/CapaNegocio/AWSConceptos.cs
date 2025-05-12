using Amazon;
using Amazon.S3;
using Amazon.S3.IO;
using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CD_CapaEntidad;
using System.Configuration;

namespace CD_CapaNegocio
{
    public class AWSConceptos
    {      
        private static string bucketName = ConfigurationManager.AppSettings["bucketName"].ToString();
        private static string keyName = "";

        public static string ConsultaObjetosAWS(Descarga descarga)
        {                
            return DescargaPDFAWS(descarga.documentoid);
        }

        private static string DescargaPDFAWS(String pdfcadena)
        {           
            DescargaArchivos download = new DescargaArchivos();
            keyName = download.ReadObjectDataAsync(pdfcadena, bucketName);
            if (keyName.Equals("ERROR"))
            {
                return "ERROR";
            }
            else
            {
                return keyName;
            }           
        }

    }
}
