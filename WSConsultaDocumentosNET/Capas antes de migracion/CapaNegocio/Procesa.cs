using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CD_CapaDatos8;
using CD_CapaEntidad;
using System.Net;
using System.IO;
using Newtonsoft.Json;
using System.Configuration;


namespace CD_CapaNegocio
{
    public class Procesa
    {
        public static Mensaje PeticionDocumento(Peticion peticion)
        {
            List<Conexion> conexion = new List<Conexion>();
            BdConexion bdConexion = new BdConexion(); // Creas una instancia de BdConexion
            bdConexion.ObtenerConexion(conexion); // Obtienes la conexión

            Mensaje mensaje = new Mensaje();

            if (conexion[0].estado is true)
            {
                List<Documento> oDocumento = new List<Documento>();
                BdConexion.LeerDatosToken(conexion[0].cadena, peticion);
                int respuestaToken = BdConexion.ValidaToken(conexion[0].cadena, peticion);
                if(respuestaToken == -1)
                {
                    bool estado = JwtProcesos.DecodeToken(peticion.token, peticion.nitOfe);
                    if (estado.Equals(true))
                    {
                        ParametrosConsulta parametrosConsulta = new ParametrosConsulta();
                        if (ConsultaRangoDeFechas(peticion, parametrosConsulta).Equals(true))
                        {
                            double conteo = BdConexion.ContarFacturas(conexion[0].cadena, peticion, parametrosConsulta);
                            BdConexion.ConsultaFactura(conexion[0].cadena, oDocumento, peticion, parametrosConsulta);
                            if (oDocumento.Capacity == 0)
                            {
                                mensaje.codigo = "-4";
                            }
                            else
                            {
                                PaginadorDocumentos(peticion.numero_pagina, conteo, mensaje, oDocumento);
                            }
                        }
                        else
                        {
                            mensaje.codigo = "-6";
                        }                                              
                    }
                    else
                    {
                        mensaje.codigo = "-1";
                    }
                }
                else if(respuestaToken == 6)
                {
                    mensaje.codigo = "2";
                }
                else if (respuestaToken == -2)
                {
                    mensaje.codigo = "-3";
                }
                else
                {
                    mensaje.codigo = "3";                   
                }
            }
            else
            {
                mensaje.codigo = "0"; 
            }
            mensaje.ProcesoMensaje();
            return mensaje;
        }
        
        public static Mensaje ConsultarAWS(Peticion peticionPdf)
        {           
            List<Conexion> conexion = new List<Conexion>();
            Mensaje mensaje = new Mensaje();
            BdConexion bdConexion = new BdConexion(); // Creas una instancia de BdConexion
            bdConexion.ObtenerConexion(conexion); // Obtienes la conexión
            if (conexion[0].estado.Equals(true))
            {
                int respuestaToken = BdConexion.ValidaToken(conexion[0].cadena, peticionPdf);
                if (respuestaToken == -1)
                {
                    bool estado = JwtProcesos.DecodeToken(peticionPdf.token, peticionPdf.nitOfe);
                    if (estado.Equals(true))
                    {
                        Descarga descarga = new Descarga();
                        BdConexion.ConsultaDocumento(conexion[0].cadena, peticionPdf, descarga);
                        if (descarga.pdf.Equals(true))
                        {
                            if (descarga.documentoid.Substring(descarga.documentoid.Length - 4).Equals(".pdf"))
                            {
                                string pdf = AWSConceptos.ConsultaObjetosAWS(descarga);
                                if(pdf.Equals("ERROR"))
                                {
                                    mensaje.codigo = "-5";
                                }
                                else
                                {
                                    mensaje.codigo = "1";
                                    mensaje.mensaje = "SE OBTUVO EL SIGUIENTE DOCUMENTO PDF";
                                    mensaje.componente = null;
                                    mensaje.contenido = pdf;
                                }
                            }
                        }
                        else
                        {
                            mensaje.codigo = "5";
                        }
                    }
                    else
                    {
                        mensaje.codigo = "-1";
                    }
                }
                else if (respuestaToken == 6)
                {
                    mensaje.codigo = "2";
                }
                else if (respuestaToken == -2)
                {
                    mensaje.codigo = "-3";
                }
                else
                {
                    mensaje.codigo = "3";
                }
            }
            else
            {
                mensaje.codigo = "0";
            }
            mensaje.ProcesoMensaje();
            return mensaje;
        }

        private static void PaginadorDocumentos(int pagina, double conteo, Mensaje mensaje, List<Documento> oDocumento)
        {
            ComponenteDocumento componente = new ComponenteDocumento();
            int cantidad = int.Parse(ConfigurationManager.AppSettings["CantidadPorPagina"]);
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

        private static bool ConsultaRangoDeFechas(Peticion peticion, ParametrosConsulta parametrosConsulta)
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

        private static void CrearParametrosConsulta(Peticion peticion, ParametrosConsulta parametrosConsulta)
        {
            DateTime Hoy = DateTime.Today;
            int cantidadPorPagina = int.Parse(ConfigurationManager.AppSettings["CantidadPorPagina"]);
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
        //public static void PeticionPdf(Peticion peticionPdf)
        //{
        //    List<Conexion> conexion = new List<Conexion>();
        //    Mensaje mensaje = new Mensaje();
        //    RespuestaPdf pdf = new RespuestaPdf();
        //    BdConexion.ObtenerConexion(conexion); 
        //    if (conexion[0].estado.Equals(true))
        //    {
        //        int respuestaToken = BdConexion.ValidaToken(conexion[0].cadena, peticionPdf);
        //        if (respuestaToken == -1)
        //        {
        //            bool estado = DecodeToken(peticionPdf.token, peticionPdf.nitOfe);
        //            if (estado.Equals(true))
        //            {
        //                Descarga descarga = new Descarga();
        //                BdConexion.ConsultaPlantillaFactura(conexion[0].cadena, descarga, peticionPdf);
        //                BdConexion.ConsultaIdDocumento(conexion[0].cadena, pdf, peticionPdf, descarga);
        //                ProcesaPdf.GeneraPeticionPDF(pdf, descarga, peticionPdf);

        //            }
        //            else
        //            {
        //                mensaje.codigo = "-1";
        //                mensaje.mensaje = "USUARIO Y/O TOKEN INCORRECTO";
        //                mensaje.documento = null;
        //            }
        //        }
        //        else if (respuestaToken == 6)
        //        {
        //            mensaje.codigo = "2";
        //            mensaje.mensaje = "NO EXISTE UNA SESIÓN INICIADA PARA EL USUARIO";
        //            mensaje.documento = null;
        //        }
        //        else if (respuestaToken == -2)
        //        {
        //            mensaje.codigo = "-3";
        //            mensaje.mensaje = "HA OCURRIDO UN ERROR AL GENERAR LA CONSULTA";
        //            mensaje.documento = null;
        //        }
        //        else
        //        {
        //            mensaje.codigo = "3";
        //            mensaje.mensaje = "USUARIO Y/O TOKEN INCORRECTO";
        //            mensaje.documento = null;
        //        }

        //    }
        //    else
        //    {

        //    }
        //}         
    }
}
