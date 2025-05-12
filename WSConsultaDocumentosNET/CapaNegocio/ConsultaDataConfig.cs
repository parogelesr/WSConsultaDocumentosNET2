using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CD_CapaEntidad;
using System.Configuration;
using CD_CapaDatos;
using System.Runtime.Caching;

namespace CD_CapaNegocio
{
    public class ConsultaDataConfig

    {
        private static readonly ObjectCache _cache = MemoryCache.Default;

        public static DataConfig ObtenerDataConfigConCache(string key)
        {
            string cacheKey = $"dataConfig_{key}";

            if (_cache.Contains(cacheKey))
            {
                return (DataConfig)_cache.Get(cacheKey); // Devolver si está en caché
            }

            // Si no está en caché, obtener de la BD
            BdConexion bd = new BdConexion();
            DataConfig dataConfig = bd.ObtenerDataConfig(key);

            if (dataConfig != null)
            {
                _cache.Set(cacheKey, dataConfig, null); // TODO Se almacena sin expiración
            }

            return dataConfig;
        }

        // Método para inicializar variables
        public static ConfiguracionSistema InicializarVariables()
        {
            return new ConfiguracionSistema
            {
                userAWS = ConsultaDataConfig.ObtenerDataConfigConCache("userAWS").Value,
                passAWS = ConsultaDataConfig.ObtenerDataConfigConCache("passAWS").Value
            };
        }
    }
}
