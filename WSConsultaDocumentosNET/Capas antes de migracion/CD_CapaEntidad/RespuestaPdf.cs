using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CD_CapaEntidad
{
    public class RespuestaPdf
    {
        public string token { get; set; }
        public string nit { get; set; }
        public string tipodocumento { get; set; }
        public Descarga config_descarga { get; set; }
        public string version_modelo { get; set; }
    }
}
