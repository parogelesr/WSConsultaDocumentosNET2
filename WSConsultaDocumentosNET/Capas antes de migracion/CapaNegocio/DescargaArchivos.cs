using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using CD_CapaEntidad;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace CD_CapaNegocio
{
    public class DescargaArchivos
    {
        private static string userAWS = ConfigurationManager.AppSettings["userAWS"];
        private static string passAWS = ConfigurationManager.AppSettings["passAWS"].ToString();
        private static readonly RegionEndpoint bucketRegion = RegionEndpoint.USEast1;
        private static IAmazonS3 client;

        public DescargaArchivos()
        {
            client = new AmazonS3Client(userAWS, passAWS, bucketRegion);
        }
        public string ReadObjectDataAsync(string StrkeyName, string AstrBucketS3)
        {
            Mensaje mensaje = new Mensaje();
            try
            {
                GetObjectRequest request = new GetObjectRequest();
                request.BucketName = AstrBucketS3;
                request.Key = StrkeyName;
                GetObjectResponse response = client.GetObject(request);
                MemoryStream stream = new MemoryStream();
                response.ResponseStream.CopyTo(stream);
                byte[] bytes = stream.ToArray();
                string cadenab64 = Convert.ToBase64String(bytes);
                return cadenab64;
            }
            catch (AmazonS3Exception e)
            {
                mensaje.mensaje = "Error encountered ***. Message:'"+ e.Message+"' when writing an object";
                return "ERROR";
            }
            catch (Exception e)
            {
                mensaje.mensaje = "Unknown encountered on server. Message:'" + e.Message + "' when writing an object";
                return "ERROR";
            }
        }
    }
}
