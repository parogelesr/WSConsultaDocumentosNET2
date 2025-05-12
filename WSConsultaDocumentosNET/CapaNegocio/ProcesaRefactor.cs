using CD_CapaDatos;
using CD_CapaEntidad;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.ServiceModel.Channels;
using Amazon.S3;
using Microsoft.Extensions.Configuration;

namespace CD_CapaNegocio
{
    public class ProcesaRefactor
    {
        private readonly FuncionesWSDIAN21 _funcionesDian;
        private readonly BdConexion _bdConexion;
        private readonly RecuperacionXml _recuperacionXml;
        private readonly AWSConceptos _awsConceptos;
        private readonly JwtProcesos _jwtProcesos = new JwtProcesos();

        // Constructor con DI
        public ProcesaRefactor( FuncionesWSDIAN21 funcionesDian, BdConexion bdConexion, RecuperacionXml recuperacionXml, AWSConceptos awsConceptos, JwtProcesos jwtProcesos)
        {
            _funcionesDian = funcionesDian;
            _bdConexion = bdConexion;
            _recuperacionXml = recuperacionXml;
            _awsConceptos = awsConceptos;
            _jwtProcesos = jwtProcesos;
        }

        public async Task<Mensaje> GetDocument(Peticion peticion)
        {
            return peticion.tipoArchivo switch
            {
                1 => await ConsultarAWS(peticion),
                2 => await GetAttachedDocument(peticion),
                3 => await GetAppResponse(peticion),
                4 => await GetXmlFirmado(peticion),
                _ => new Mensaje
                {
                    codigo = "5",
                    mensaje = "Tipo de archivo no soportado",
                    contenido = null,
                    componente = null
                }
            };
        }

        public async Task<Mensaje> ConsultarAWS(Peticion peticionPdf)
        {
            // 1. Validar conexión BD
            var conexion = _bdConexion.ObtenerConexion();
            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

            // 2. Validar token
            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticionPdf);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }

            // 3. Decodificar JWT
            if (!_jwtProcesos.DecodeToken(peticionPdf.token, peticionPdf.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }

            // 4. Consultar documento
            var descarga = new Descarga();
            _bdConexion.ConsultaDocumento(conexion.cadena, peticionPdf, descarga);

            if (!descarga.pdf || !descarga.documentoid?.EndsWith(".pdf") == true)
            {
                return new Mensaje { codigo = "5" }.ProcesoMensaje();
            }

            // 5. Consultar AWS
            try
            {
                string pdf = await _awsConceptos.ConsultaObjetosAWSAsync(descarga);

                return pdf == "ERROR"
                    ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                    : new Mensaje
                    {
                        codigo = "1",
                        mensaje = "SE OBTUVO EL SIGUIENTE DOCUMENTO PDF",
                        contenido = pdf
                    }.ProcesoMensaje();
            }
            catch
            {
                return new Mensaje { codigo = "-5" }.ProcesoMensaje();
            }
        }

        public async Task<Mensaje> GetAttachedDocument(Peticion peticion)
        {
            // 1. Validar conexión BD
            var conexion = _bdConexion.ObtenerConexion();
            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

            // 2. Validar token
            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticion);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }

            // 3. Validar JWT
            if (!_jwtProcesos.DecodeToken(peticion.token, peticion.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }

            // 4. Consultar documento
            try
            {
                var infoDocto = _bdConexion.ConsultaDocto(peticion.cufe);
                var tipoDoc = (TipoDocumentoElectronico)infoDocto.TIPODOCTO;
                string prefijo = _recuperacionXml.ObtenerPrefijoTipoDoc(tipoDoc);

                string attachedDoc = await _recuperacionXml.ObtenerXmlDesdeAwsS3(prefijo, infoDocto.NITOFE, infoDocto.FOLIO);


                return attachedDoc == "ERROR"
                    ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                    : new Mensaje
                    {
                        codigo = "1",
                        mensaje = "SE OBTUVO EL SIGUIENTE DOCUMENTO PDF",
                        contenido = attachedDoc
                    }.ProcesoMensaje();
            }
            catch
            {
                return new Mensaje { codigo = "-5" }.ProcesoMensaje();
            }
        }

        public async Task<Mensaje> GetXmlFirmado(Peticion peticion)
        {
            // 1. Validar conexión BD
            var conexion = _bdConexion.ObtenerConexion();
            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

            // 2. Validar token
            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticion);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }

            // 3. Validar JWT
            if (!_jwtProcesos.DecodeToken(peticion.token, peticion.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }

            // 4. Consultar DIAN
            try
            {
                
                var resultadoDian = await _funcionesDian.GetXmlByUUIDAsync(peticion.cufe);


                return resultadoDian.Code == "ERROR"
                    ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                    : new Mensaje
                    {
                        codigo = "1",
                        mensaje = "SE OBTUVO EL SIGUIENTE DOCUMENTO PDF",
                        contenido = resultadoDian.Code
                    }.ProcesoMensaje();
            }
            catch
            {
                return new Mensaje { codigo = "-5" }.ProcesoMensaje();
            }
        }

        public async Task<Mensaje> GetAppResponse(Peticion peticion)
        {
            // 1. Validar conexión BD
            var conexion = _bdConexion.ObtenerConexion();
            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

            // 2. Validar token
            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticion);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }

            // 3. Validar JWT
            if (!_jwtProcesos.DecodeToken(peticion.token, peticion.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }

            // 4. Consultar DIAN
            try
            {
                var respuestaDian = await _funcionesDian.GetStatusEventsAsync(peticion.cufe);

                return respuestaDian.StatusCode == "ERROR"
                    ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                    : new Mensaje
                    {
                        codigo = "1",
                        mensaje = "SE OBTUVO EL SIGUIENTE DOCUMENTO PDF",
                        contenido = respuestaDian.StatusCode
                    }.ProcesoMensaje();
            }
            catch
            {
                return new Mensaje { codigo = "-5" }.ProcesoMensaje();
            }
        }


        private Mensaje HandleTokenResponse(int tokenResponse)
        {
            return tokenResponse switch
            {
                6 => new Mensaje { codigo = "2" },
                -2 => new Mensaje { codigo = "-3" },
                _ => new Mensaje { codigo = "3" }
            };
        }
    }
}