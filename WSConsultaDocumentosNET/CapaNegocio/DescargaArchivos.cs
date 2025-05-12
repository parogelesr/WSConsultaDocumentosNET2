using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace CD_CapaNegocio
{
    public class DescargaArchivos
    {
        private readonly IAmazonS3 _client;

        public DescargaArchivos(IAmazonS3 client)
        {
            _client = client;
        }

        public async Task<string> ReadObjectDataAsync(string keyName, string bucketName)
        {
            try
            {
                var request = new GetObjectRequest
                {
                    BucketName = bucketName,
                    Key = keyName
                };

                using var response = await _client.GetObjectAsync(request);
                using var memoryStream = new MemoryStream();
                await response.ResponseStream.CopyToAsync(memoryStream);

                return Convert.ToBase64String(memoryStream.ToArray());
            }
            catch (AmazonS3Exception e)
            {
                Console.WriteLine($"Error encountered: {e.Message}");
                return "ERROR";
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unknown error: {e.Message}");
                return "ERROR";
            }
        }
    }
}
