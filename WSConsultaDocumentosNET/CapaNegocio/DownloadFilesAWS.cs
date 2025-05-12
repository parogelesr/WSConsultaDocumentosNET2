using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using CD_CapaNegocio;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AWS
{
   public class DownloadFilesAWS : IDownloadFilesAWS, IDisposable
   {
        private readonly IAmazonS3 _client;

        public DownloadFilesAWS(string accessKey, string secretKey)
        {
            _client = new AmazonS3Client(accessKey, secretKey, RegionEndpoint.USEast1);
        }

        public async Task<string> ReadObjectDataAsync(string keyName, string bucketName)
        {
            try
            {
                var request = new GetObjectRequest { BucketName = bucketName, Key = keyName };
                using (var response = await _client.GetObjectAsync(request))
                using (var stream = new MemoryStream())
                {
                    await response.ResponseStream.CopyToAsync(stream);
                    return Convert.ToBase64String(stream.ToArray());
                }
            }
            catch (AmazonS3Exception e)
            {
                    Console.WriteLine($"Error desconocido: {e.Message}");
                    return "error";
            
            }

        }
        public void Dispose() => _client?.Dispose();
   }
}
