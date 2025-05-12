using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AspelSignXmlCo;
using System.Text;
using System.Configuration;
//using System.Web.Hosting;
using System.IO;
using CD_CapaDatos;
using Microsoft.Extensions.Configuration;

namespace CD_CapaNegocio
{
   
    public class FirmaDoc
    {
        private readonly IConfiguration _configuration;
        public FirmaDoc(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string FirmarAttachedDoc(string AstrAttachedDoc, string AstrNit)
        {
            var gf = new GeneraFirma();
            var respuestafirma = new RespuestaFirma();
            string StrAttachedDocFirmado, StrContraseñaPFX, StrRutaPfx, StrIdCertificado = null;
            byte[] StrBytesCert = null;
            string fechaFirmaDocto = string.Empty;


            fechaFirmaDocto = "0";
                           
            BdConexion conexion = new BdConexion();
            var objcertificado = conexion.RecuperaCertificados(AstrNit);
            if (objcertificado.Count > 0)
            {
                StrIdCertificado = objcertificado[0];
            }

            AstrAttachedDoc = AstrAttachedDoc.Replace("<ext:ExtensionContent></ext:ExtensionContent>", "<ext:ExtensionContent/>");
            var utf = Encoding.UTF8;

            if (!string.IsNullOrWhiteSpace(AstrNit) && !string.IsNullOrWhiteSpace(StrIdCertificado))
            {
                int IntResultado;
                //se hace la consulta
                IntResultado = conexion.ConsultaCertificado(StrIdCertificado, "RN!O4H>", AstrNit, out StrBytesCert, out StrContraseñaPFX);
                StrContraseñaPFX = DecodificaBase64(StrContraseñaPFX);
                //se valida que los  valores de password y certificado no sean vacíos
                if (IntResultado != -1)
                {
                    string ErrorCertificado = "ERROR:El certificado no está vigente";
                    return ErrorCertificado;
                }
            }
            else
            {
                StrContraseñaPFX = _configuration["AppSettings:ContrasenaPfx"];

                StrRutaPfx = Path.Combine(
                    AppContext.BaseDirectory,
                    _configuration["AppSettings:CertificadoFirma"]
                        .TrimStart('~', '/')
                        .Replace("/", Path.DirectorySeparatorChar.ToString())
                );
                StrBytesCert = File.ReadAllBytes(StrRutaPfx);
            }
            var bytes = utf.GetBytes(AstrAttachedDoc);
            AstrAttachedDoc = utf.GetString(bytes, 0, bytes.Length);
            try 
            {
                respuestafirma = gf.GeneraFirmaCo(StrBytesCert, AstrAttachedDoc, StrContraseñaPFX, out StrAttachedDocFirmado, fechaFirmaDocto: fechaFirmaDocto);
                return StrAttachedDocFirmado;
            }
            catch(Exception e) 
            { 
                Console.WriteLine(e);                
                return null;
            }
            

            
        }

        /*!
* \brief DecodificaBase64
* \datails Funcion que se encarga de decodificar el texto que se encuentra en base64
* \author Lucía Yolanda Canul Yam
* \version 2.0.0.0
* \date 25/03/2021
* @param[in] string AstrTextoBase64, cadena codificada en base64
* @param[out] string cadena decodificada
*/
        public static string DecodificaBase64(string AstrTextoBase64)
        {
            var base64EncodedBytes = Convert.FromBase64String(AstrTextoBase64);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }
    }
}