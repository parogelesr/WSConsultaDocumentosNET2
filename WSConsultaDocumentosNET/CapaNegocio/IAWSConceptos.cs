namespace CD_CapaNegocio
{
    using CD_CapaEntidad;
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceModel;
    using System.ServiceModel.Security;
    using WSDIAN21;

    public interface IAWSConceptos
    {
        Task<string> ConsultaObjetosAWSAsync(Descarga descarga);
    }
}
