namespace CD_CapaNegocio
{
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceModel;
    using System.ServiceModel.Security;
    using WSDIAN21;

    public interface IWcfDianService
    {
        WcfDianCustomerServicesClient GetClienteDian();
    }

    public class WcfDianService : IWcfDianService
    {
        private readonly WcfDianCustomerServicesClient _clienteDian;

        public WcfDianService()
        {
            WSHttpBinding wSHttpBinding = new WSHttpBinding(SecurityMode.TransportWithMessageCredential)
            {
                Name = "WSHttpBinding_IWcfDianCustomerServices",
                Security =
                {
                    Transport = { ClientCredentialType = HttpClientCredentialType.None },
                    Message =
                    {
                        ClientCredentialType = MessageCredentialType.Certificate,
                        AlgorithmSuite = SecurityAlgorithmSuite.Basic256Sha256,
                        EstablishSecurityContext = false
                    }
                }
            };

            EndpointAddress endPoint = new EndpointAddress("https://vpfe.dian.gov.co/WcfDianCustomerServices.svc");
            _clienteDian = new WcfDianCustomerServicesClient(wSHttpBinding, endPoint);

            _clienteDian.ClientCredentials.ClientCertificate.SetCertificate(
                StoreLocation.LocalMachine,
                StoreName.TrustedPeople,
                X509FindType.FindBySerialNumber,
                "69f515772526177f66f56960a226d88c"
            );
        }

        public WcfDianCustomerServicesClient GetClienteDian()
        {
            return _clienteDian;
        }
    }
}
