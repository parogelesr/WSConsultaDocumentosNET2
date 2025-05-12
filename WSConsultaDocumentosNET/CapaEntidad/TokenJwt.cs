using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CD_CapaEntidad
{
    public class TokenJwt
    {
        public string FirmaTSP { get; set;}

        public string IpCliente { get; set; }

        public string NitFaturador { get; set; }

        public string iss { get; set; }

        public string aud { get; set; }

        public int exp { get; set; }

        public int nbf { get; set; }
    }
}
