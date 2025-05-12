namespace CD_CapaNegocio
{
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceModel;
    using System.ServiceModel.Security;
    using WSDIAN21;

    public interface IDownloadFilesAWS
    {
        Task<string> ReadObjectDataAsync(string keyName, string bucketName);
    }
}
