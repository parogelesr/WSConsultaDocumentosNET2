using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CD_CapaEntidad
{
    public class ComponenteDocumento
    {
        public string paginaActual { get; set; }

        public string paginaTotal { get; set; }

        public string resultados { get; set; }

        public List<Documento> documento { get; set; }
    }
}
