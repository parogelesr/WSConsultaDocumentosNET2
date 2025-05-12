using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CD_CapaDatos;
using CD_CapaEntidad;
using System.Net;
using System.IO;
using Newtonsoft.Json;
using System.Configuration;
using Amazon.S3;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ServiceModel.Channels;
using LibUtileriasCO;

namespace CD_CapaNegocio
{
    public class Procesa
    {
        private readonly FuncionesWSDIAN21 _funcionesDian;
        private readonly BdConexion _bdConexion;
        private readonly RecuperacionXml _recuperacionXml;
        private readonly IAWSConceptos _awsConceptos;
        private readonly JwtProcesos _jwtProcesos = new JwtProcesos();
        private readonly IConfiguration _configuration;

        // Constructor con DI
        public Procesa(FuncionesWSDIAN21 funcionesDian, BdConexion bdConexion, RecuperacionXml recuperacionXml, IAWSConceptos awsConceptos, JwtProcesos jwtProcesos, IConfiguration configuration)
        {
            _funcionesDian = funcionesDian;
            _bdConexion = bdConexion;
            _recuperacionXml = recuperacionXml;
            _awsConceptos = awsConceptos;
            _jwtProcesos = jwtProcesos;
            _configuration = configuration;
        }

        public async Task<Mensaje> GetDocument(Peticion peticion)
        {
            return peticion.tipoArchivo switch
            {
                1 => await GetPDFAWS(peticion),
                2 => await GetAttachedDocument(peticion),
                3 => await GetAppResponse(peticion),
                4 => await GetXmlFirmado(peticion),
                5 => await PeticionDocumento(peticion),
                _ => new Mensaje
                {
                    codigo = "5",
                    mensaje = "Tipo de archivo no soportado",
                    contenido = null,
                    componente = null
                }
            };
        }

        public async Task<Mensaje> GetPDFAWS(Peticion peticionPdf)
        {
            
            var conexion = _bdConexion.ObtenerConexion();
            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

           
            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticionPdf);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }

          
            if (!_jwtProcesos.DecodeToken(peticionPdf.token, peticionPdf.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }

            
            var descarga = new Descarga();
            _bdConexion.ConsultaDocumento(conexion.cadena, peticionPdf, descarga);

            if (!descarga.pdf || !descarga.documentoid?.EndsWith(".pdf") == true)
            {
                return new Mensaje { codigo = "5" }.ProcesoMensaje();
            }

            
            try
            {
                string pdf = await _awsConceptos.ConsultaObjetosAWSAsync(descarga);

                return pdf == "ERROR"
                    ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                    : new Mensaje
                    {
                        codigo = "1",
                        mensaje = "Se obtuvo el siguiente documento PDF en Base64",
                        contenido = pdf
                    };
            }
            catch
            {
                return new Mensaje { codigo = "-5" }.ProcesoMensaje();
            }
        }

        public async Task<Mensaje> GetAttachedDocument(Peticion peticion)
        {
          
            var conexion = _bdConexion.ObtenerConexion();
            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

            
            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticion);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }

            
            if (!_jwtProcesos.DecodeToken(peticion.token, peticion.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }

            
            try
            {
                string strXmlApplicationResponse = string.Empty; //RRPC 15/07/2019
                string strXmlParaGuardarEnDB = string.Empty;
                var infoDocto = _bdConexion.ConsultaDocto(peticion.cufe);
                var tipoDoc = (TipoDocumentoElectronico)infoDocto.TIPODOCTO;
                
                string prefijo = _recuperacionXml.ObtenerPrefijoTipoDoc(tipoDoc);

                string attachedDoc = await _recuperacionXml.ObtenerXmlDesdeAwsS3(prefijo, infoDocto.NITOFE, infoDocto.FOLIO);
                try
                {
                    var ResultadoresponseDian = await _funcionesDian.GetStatus(peticion.cufe);

                    if(ResultadoresponseDian == null)
                    {
                        return attachedDoc == "ERROR"
                       ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                       : new Mensaje
                       {
                           codigo = "1",
                           mensaje = "Error DIAN",
                           contenido = strXmlParaGuardarEnDB
                       };
                    }
                    string responseDian = Encoding.UTF8.GetString(ResultadoresponseDian.XmlBase64Bytes);
                    // var enumAmbienteDestino = _enumAmbienteDestino;
                    var resultadoDian = await _funcionesDian.GetXmlByUUIDAsync(peticion.cufe);
                    var xmlFirmado = Encoding.UTF8.GetString(Convert.FromBase64String(resultadoDian.XmlBytesBase64));
                    var documentoElectronico = new LibUtileriasCO.DocumentoElectronico(xmlFirmado, (LibUtileriasCO.Propiedades.TipoDocumentoElectronico)tipoDoc);

                    ApplicationResponse applicationResponse = null;
                    applicationResponse = new ApplicationResponse(responseDian);


                    var attachedDocument = new AttachedDocument(documentoElectronico, applicationResponse);
                    attachedDocument.TipoDocumentoElectronico = (LibUtileriasCO.Propiedades.TipoDocumentoElectronico)tipoDoc;
                    // attachedDocument.AmbienteDestino = enumAmbienteDestino;

                    strXmlParaGuardarEnDB = attachedDocument.ObtenerXmlAttachedDocument();
                    FirmaDoc firmaDoc = new FirmaDoc(_configuration);
                    strXmlParaGuardarEnDB = firmaDoc.FirmarAttachedDoc(strXmlParaGuardarEnDB, peticion.nitOfe); //LCY

                    return attachedDoc == "ERROR"
                        ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                        : new Mensaje
                        {
                            codigo = "1",
                            mensaje = "Se obtuvo el siguiente AttachedDocument",
                            contenido = strXmlParaGuardarEnDB
                        };
                }
                
                catch{

                    return attachedDoc == "ERROR"
                        ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                        : new Mensaje
                        {
                            codigo = "1",
                            mensaje = "Error DIAN2",
                            contenido = strXmlParaGuardarEnDB
                        };
                }


            }
            catch
            {
                return new Mensaje { codigo = "-5" }.ProcesoMensaje();
            }
        }

        public async Task<Mensaje> GetXmlFirmado(Peticion peticion)
        {
            
            var conexion = _bdConexion.ObtenerConexion();
            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticion);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }
          
            if (!_jwtProcesos.DecodeToken(peticion.token, peticion.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }
            
            try
            {

                var resultadoDian = await _funcionesDian.GetXmlByUUIDAsync(peticion.cufe);

                if (resultadoDian == null)
                {
                    return resultadoDian.Code != "100"
                   ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                   : new Mensaje
                   {
                       codigo = "1",
                       mensaje = "Error DIAN",
                       contenido = null,
                   };
                }

                return resultadoDian.Code != "100"
                    ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                    : new Mensaje
                    {
                        codigo = "1",
                        mensaje = "Se obtuvo el siguiente XML firmado",
                        contenido = Encoding.UTF8.GetString(Convert.FromBase64String(resultadoDian.XmlBytesBase64)),
                    };
            }
            catch
            {
                return
                new Mensaje
                {
                    codigo = "1",
                    mensaje = "Error DIAN",
                    contenido = null,
                };
            }
        }

        public async Task<Mensaje> GetAppResponse(Peticion peticion)
        {
            
            var conexion = _bdConexion.ObtenerConexion();
            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

            
            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticion);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }

            
            if (!_jwtProcesos.DecodeToken(peticion.token, peticion.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }

            
            try
            {
                var respuestaDian = await _funcionesDian.GetStatusEventsAsync(peticion.cufe);

                if (respuestaDian == null)
                {
                    return respuestaDian.StatusCode == "ERROR"
                   ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                   : new Mensaje
                   {
                       codigo = "1",
                       mensaje = "Error DIAN",
                       contenido = null,
                   };
                }

                return respuestaDian.StatusCode == "ERROR"
                    ? new Mensaje { codigo = "-5" }.ProcesoMensaje()
                    : new Mensaje
                    {
                        codigo = "1",
                        mensaje = "Se obtuvo el siguiente AppResponse",
                        contenido = Encoding.UTF8.GetString(respuestaDian.XmlBase64Bytes) 
                    };
            }
            catch
            {
                return 
                   
                   new Mensaje
                   {
                       codigo = "1",
                       mensaje = "Error DIAN",
                       contenido = null,
                   };
            }
        }


        private Mensaje HandleTokenResponse(int tokenResponse)
        {
            return tokenResponse switch
            {
                6 => new Mensaje { codigo = "2" }.ProcesoMensaje(),
                -2 => new Mensaje { codigo = "-3" }.ProcesoMensaje(),
                _ => new Mensaje { codigo = "3" }.ProcesoMensaje()
            };
        }

        public async Task<Mensaje> PeticionDocumento(Peticion peticion)
        {
            var conexion = _bdConexion.ObtenerConexion();

            if (!conexion.estado)
            {
                return new Mensaje { codigo = "0" }.ProcesoMensaje();
            }

            int respuestaToken = _bdConexion.ValidaToken(conexion.cadena, peticion);
            if (respuestaToken != -1)
            {
                return HandleTokenResponse(respuestaToken);
            }

            if (!_jwtProcesos.DecodeToken(peticion.token, peticion.nitOfe))
            {
                return new Mensaje { codigo = "-1" }.ProcesoMensaje();
            }

            var mensaje = new Mensaje();
            var oDocumento = new List<Documento>();
            var parametrosConsulta = new ParametrosConsulta();

            if (ConsultaRangoDeFechas(peticion, parametrosConsulta))
            {
                double conteo = BdConexion.ContarFacturas(conexion.cadena, peticion, parametrosConsulta);
                BdConexion.ConsultaFactura(conexion.cadena, oDocumento, peticion, parametrosConsulta);

                if (oDocumento == null || oDocumento.Count == 0)
                {
                    mensaje.codigo = "-4"; // Sin documentos
                }
                else
                {
                    PaginadorDocumentos(peticion.numero_pagina, conteo, mensaje, oDocumento);
                }
            }
            else
            {
                mensaje.codigo = "-6"; // Fechas inválidas o fuera de rango
            }

            mensaje.ProcesoMensaje();
            return mensaje;
        }

        private void PaginadorDocumentos(int pagina, double conteo, Mensaje mensaje, List<Documento> oDocumento)
        {
            ComponenteDocumento componente = new ComponenteDocumento();
            int cantidad = int.Parse(_configuration["AppSettings:CantidadPorPagina"]);
            int inicio = (((pagina - 1) * cantidad) + 1);
            int fin = (((pagina - 1) * cantidad) + cantidad);

            string paginas = (pagina == 1) ? pagina + "-" + Math.Ceiling(conteo / cantidad) : pagina + "-" + Math.Ceiling(conteo / cantidad);


            string datos = ((conteo - inicio) < cantidad) ? (inicio > conteo) ? "NO HAY REGISTROS EN LA PÁGINA " + pagina
                : inicio + "-" + (conteo) + " DE " + conteo + " REGISTROS"
                : inicio + "-" + fin + " DE " + conteo + " RESULTADOS";      

            mensaje.codigo = "1";
            mensaje.contenido = ("PÁGINA " + paginas + "  " + datos);
            componente.paginaActual = pagina.ToString();
            componente.paginaTotal = (pagina == 1) ? (Math.Ceiling(conteo / cantidad)).ToString() : (Math.Ceiling(conteo / cantidad)).ToString();
            componente.resultados = Convert.ToInt32(Math.Truncate(conteo)).ToString();
            componente.documento = oDocumento;
            mensaje.componente = componente;
        }

       

        private  bool ConsultaRangoDeFechas(Peticion peticion, ParametrosConsulta parametrosConsulta)
        {
            if(peticion.fechaIni == null || peticion.fechaFin == null || peticion.fechaIni == "" || peticion.fechaFin == "")
            {
                CrearParametrosConsulta(peticion, parametrosConsulta);
                return true;
            }
            else
            {
                DateTime fechaFin = DateTime.Parse(peticion.fechaFin);
                DateTime fechaIni = DateTime.Parse(peticion.fechaIni);
                var dias = (fechaFin - fechaIni).TotalDays;
                if (Math.Floor(dias) <= 30)
                {
                    CrearParametrosConsulta(peticion, parametrosConsulta);
                    return true;
                }
                else
                {
                    return false;
                }
            }
              

        }

        private  void CrearParametrosConsulta(Peticion peticion, ParametrosConsulta parametrosConsulta)
        {
            DateTime Hoy = DateTime.Today;
            int cantidadPorPagina = _configuration.GetValue<int>("AppSettings:CantidadPorPagina");
            try
            {
                parametrosConsulta.paginacion = (peticion.numero_pagina == null || peticion.numero_pagina == 0) ? " ORDER BY fac.ID DESC OFFSET 0 ROWS FETCH NEXT " + cantidadPorPagina + " ROWS ONLY; "
                    : (peticion.numero_pagina == 1) ? " ORDER BY fac.ID DESC OFFSET 0 ROWS FETCH NEXT " + cantidadPorPagina + " ROWS ONLY"
                    : "ORDER BY fac.ID DESC OFFSET " + (((peticion.numero_pagina - 1) * cantidadPorPagina) + 1) + " ROWS FETCH NEXT " +
                    (((peticion.numero_pagina - 1) * cantidadPorPagina) + cantidadPorPagina) + " ROWS ONLY;";

                parametrosConsulta.rangoFechas = (peticion.folio == null || peticion.folio == "") ?
                    (peticion.cufe == null || peticion.cufe == "") ?
                    (peticion.fechaIni == null || peticion.fechaFin == null || peticion.fechaIni == "" || peticion.fechaFin == "") ?
                    " AND CONVERT(varchar,fac.FECHA_REGISTRO,23) = '" + Hoy.ToString("yyyy-MM-dd") + "' " :
                    " AND CONVERT(varchar,fac.FECHA_REGISTRO,23) BETWEEN '" + peticion.fechaIni + "' AND '" + peticion.fechaFin + "' " :
                    "" :
                    "";

                parametrosConsulta.cufeFactura = (peticion.cufe == null || peticion.cufe == "") ? "" : " AND fac.CUFE = '" + peticion.cufe + "' ";

                parametrosConsulta.folioFactura = (peticion.folio == null || peticion.folio == "") ? ""
                    : " AND fac.FOLIO = '" + peticion.folio + "' ";
            }
            catch (Exception e)
            {
            }

        }
      
    }
}
