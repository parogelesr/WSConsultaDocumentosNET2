using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CD_CapaEntidad;

namespace CD_CapaNegocio
{
    public class ProcesaPdf
    {
        public static void GeneraPeticionPDF(RespuestaPdf pdf, Descarga descarga, Peticion peticionPdf)
        {
            bool estadoCreacion = false;
            try
            {
                pdf.config_descarga = descarga;
                pdf.nit = peticionPdf.nitOfe;
                pdf.tipodocumento = peticionPdf.tipoDocumento;
                pdf.token = peticionPdf.token;
                pdf.version_modelo = "2.1";
                estadoCreacion = true;
            }
            catch (Exception e)
            {
                estadoCreacion = false;
            }

            if(estadoCreacion == true)
            {

            }



        }

        public static void GeneraPDFApi()
        {
            //creacionCliente c = new creacionCliente() { dpi = 20200003, name = "Peter", lastNameOne = "Colorado", lastNameTwo = "Xitai", type = 3, bornDate = "1994-05-10" };
            var url = $"http://servername/consulta/registro";
            var request = (HttpWebRequest)WebRequest.Create(url);

            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.Headers.Add("Authorization", "Bearer " + "eyJhbGciO...");

            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                string json = JsonConvert.SerializeObject("");
                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();
                Console.WriteLine("Se envia JSON");
            }
            try
            {
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null) return;
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            string responseBody = objReader.ReadToEnd();

                            Console.WriteLine(responseBody);
                        }
                    }
                }
            }
            catch (WebException ex)
            {

            }

        }
    }
}
