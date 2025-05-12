using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CD_CapaEntidad
{
    public class Mensaje
    {
        public string codigo { get; set; }

        public string mensaje { get; set; }

        public string contenido { get; set; }

        public ComponenteDocumento componente { get; set; }       
  
        public Mensaje ProcesoMensaje()
        {
            switch (codigo)
            {
                case "1":
                    mensaje = "ÉXITO EN EL PROCESO";
                    break;

                case "-4":
                    mensaje = "NO HAY DATOS RELACIONADOS EN LA BUSQUEDA";
                    componente = null;
                    contenido = null;
                    break;

                case "0":
                    mensaje = "HA OCURRIDO UN ERROR AL GENERAR LA CONSULTA";
                    componente = null;
                    contenido = null;
                    break;

                case "3":
                    mensaje = "USUARIO Y/O TOKEN INCORRECTO";
                    componente = null;
                    contenido = null;
                    break;

                case "-3":
                    mensaje = "HA OCURRIDO UN ERROR AL GENERAR LA CONSULTA";
                    componente = null;
                    contenido = null;
                    break;

                case "2":
                    mensaje = "NO EXISTE UNA SESIÓN INICIADA PARA EL USUARIO";
                    componente = null;
                    contenido = null;
                    break;

                case "-1":
                    mensaje = "USUARIO Y/O TOKEN INCORRECTO";
                    componente = null;
                    contenido = null;
                    break;

                case "5":
                    mensaje = "NO HAY DOCUMENTO EN LA BD";
                    componente = null;
                    contenido = null;
                    break;

                case "-5":
                    if (mensaje.Equals(""))
                    {
                        mensaje = "NO HAY DATOS RELACIONADOS EN LA BUSQUEDA";
                    }
                    componente = null;
                    contenido = null;
                    break;

                case "-6":
                    mensaje = "EL RANGO DE FECHA DEBE SER MENOR A 30 DÍAS";
                    componente = null;
                    contenido = null;
                    break;
            }
            return this;
        }
    }


}
