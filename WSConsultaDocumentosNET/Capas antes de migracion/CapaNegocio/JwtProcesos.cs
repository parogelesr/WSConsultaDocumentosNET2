using CD_CapaEntidad;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CD_CapaNegocio
{
    public class JwtProcesos
    {
        public static bool DecodeToken(string tokenRecibido, string documento)
        {
            TokenJwt tokenJwt = new TokenJwt();
            try
            {
                // Créer un objet JwtSecurityToken à partir du JWT
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwt = tokenHandler.ReadJwtToken(tokenRecibido);

                // Convertir la partie payload en JSON
                string jsonPayload = Newtonsoft.Json.JsonConvert.SerializeObject(jwt.Payload);
                string[] partes = jsonPayload.Split(',');
                partes = partes.Skip(1).ToArray();
                string token = string.Join(",", partes);
                string nuevoToken = "{" + token;
                tokenJwt = JsonSerializer.Deserialize<TokenJwt>(nuevoToken);

                if (tokenJwt.NitFaturador.Equals(documento))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}
