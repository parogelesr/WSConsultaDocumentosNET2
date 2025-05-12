using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CD_CapaEntidad
{
    public class Peticion
    {
        public string token { get; set; }

        // SE USA TANTO PARA LAS DOS CONSULTAS
        public string nitOfe { get; set; }

        public string nitAdq { get; set; }

        public string tipoDocumento { get; set; }

        public string fechaIni { get; set; }

        public string fechaFin { get; set; }

        public string RAZON_OFE { get; set; }

        public string ID_OFE { get; set; }

        // SE AGRAGA EL CUFE PARA SOLO USAR UNA PETICION PARA AMBAS CONSULTAS
        public string cufe { get; set; }

        //DATOS AGREGADOS PARA  LA RQ 264047
        public string folio { get; set; }

        public int numero_pagina { get; set; }
        public int tipoArchivo { get; set; }

    }
}
