using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using CD_CapaEntidad;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using System.Numerics;
using System.Security.Cryptography.Pkcs;


namespace CD_CapaDatos
{
    public class BdConexion
    {
        private readonly IConfiguration _configuration;

        public BdConexion()
        {
            // Cargar la configuración internamente
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            _configuration = builder.Build();
        }

        public Conexion ObtenerConexion()
        {
            try
            {
                // Obtener la cadena de conexión correctamente
                string connStr = _configuration.GetConnectionString("CadenaADMON");

                if (string.IsNullOrWhiteSpace(connStr))
                {
                    return new Conexion()
                    {
                        estado = false,
                        cadena = "NO SE OBTUVO NINGUNA RESPUESTA"
                    };
                }

                return new Conexion()
                {
                    estado = true,
                    cadena = connStr
                };
            }
            catch (Exception e)
            {
                return new Conexion()
                {
                    estado = false,
                    cadena = "Error presentado: " + e.Message // Es mejor usar Message en lugar de ToString para mayor claridad
                };
            }
        }

        public string GetConnectionString_DataConfig()
        {
            string ConnectionString_PST_BD = _configuration.GetConnectionString("dataconfig_test");
            return ConnectionString_PST_BD;
        }
        public string GetConnectionString_PSTDOC()
        {
            string ConnectionString_PSTDOC_BD = _configuration.GetConnectionString("PST_DOC_TEST");
            return ConnectionString_PSTDOC_BD;
        }


        public static void LeerDatosToken(string stringConexion, Peticion peticion)
        {
            using(SqlConnection connection = new SqlConnection(stringConexion))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("select top 1 "+
                                                        "fac.NIT, "+
                                                        "fac.RAZON_SOCIAL, " +
                                                        "fac.ID_FACTURADOR "+
                                                    "from SESIONES se "+
                                                    "inner join FACTURADOR fac "+
                                                    "on fac.ID_FACTURADOR = se.ID_FACTURADOR "+
                                                    "where fac.NIT = '"+peticion.nitOfe+"' "+
                                                    "AND se.TOKEN = '"+peticion.token+"' "+
                                                    "ORDER BY se.ID DESC", connection);

                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 120;
                    using (SqlDataReader dataResp = cmd.ExecuteReader())
                    {
                        if (dataResp.HasRows)
                        {
                            //Console.WriteLine("Se Inicializa la lectura");
                            while (dataResp.Read())
                            {
                                IDataRecord record = (IDataRecord)dataResp;
                                                               
                                peticion.ID_OFE = record["ID_FACTURADOR"].ToString();
                                peticion.nitOfe = record["NIT"].ToString();
                                peticion.RAZON_OFE = record["RAZON_SOCIAL"].ToString();
                               
                            }
                            //Console.WriteLine("Se finalizo la lectura");
                        }
                        else
                        {
                            //Console.WriteLine("No se leyeron Registros");
                        }
                    }
                    connection.Close();
                }
                catch(Exception e)
                {
                    

                }
                
            }
            
        }

        public int ValidaToken(string stringConexion, Peticion peticion)
        {
            using (SqlConnection connection = new SqlConnection(stringConexion))
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand("ConsultaCertificadote", connection))
                    {
                        connection.Open();
                        SqlParameter[] Param = new SqlParameter[3];
                        Param[0] = new SqlParameter("token", SqlDbType.NVarChar);
                        Param[0].Value = peticion.token;
                        Param[0].Direction = ParameterDirection.Input;
                        Param[1] = new SqlParameter("nit", SqlDbType.NVarChar);
                        Param[1].Value = peticion.nitOfe;
                        Param[1].Direction = ParameterDirection.Input;
                        Param[2] = new SqlParameter("resultado", SqlDbType.Int);
                        Param[2].Direction = ParameterDirection.Output;
                        using (SqlCommand command = new SqlCommand())
                        {
                            command.Connection = connection;
                            command.CommandText = "ConsultaAutenticacion";
                            command.CommandType = CommandType.StoredProcedure;
                            AttachParameters(command, Param);
                            command.ExecuteReader();
                            return Convert.ToInt32(command.Parameters["resultado"].Value.ToString());
                        }
                    }

                }
                catch(Exception e)
                {
                    return -2;
                }
            }

        }

        private static void AttachParameters(SqlCommand command, SqlParameter[] commandParameters)
        {
            foreach (SqlParameter p in commandParameters)
            {
                //check for derived output value with no value assigned
                if ((p.Direction == ParameterDirection.InputOutput) && (p.Value == null))
                    p.Value = DBNull.Value;
                command.Parameters.Add(p);
            }
        }

        public static void ConsultaFactura(string stringConexion, List<Documento> documento, Peticion peticion, ParametrosConsulta parametrosConsulta)
        {            
            using (SqlConnection connection = new SqlConnection(stringConexion))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT" +
                                                       " fac.ID AS ID," +
                                                       " fac.TIPO_FACTURA," +
                                                       " fac.FOLIO," +
                                                       " fac.CUFE," +
                                                       " fac.NIT_ADQ," +
                                                       " fac.NIT_OFE," +
                                                       " fac.ADQUIRIENTE AS RAZON_ADQ," +
                                                       " fac.VALORFACTURA," +
                                                       " CASE" +
                                                           " WHEN fac.FORMA_PAGO = 2 THEN CONVERT(varchar(max), 'CREDITO')" +
                                                           " WHEN fac.FORMA_PAGO = 1 THEN CONVERT(varchar(max), 'CONTADO')" +
                                                       " ELSE 'FORMA DE PAGO' END AS FORMA_PAGO," +
                                                       " fo.RAZON_SOCIAL," +
                                                       " fac.FECHA_REGISTRO" +
                                                   " FROM PST_DOC.dbo.FACTURAS fac" +
                                                   " INNER JOIN FACTURADOR fo" +
                                                   " on fo.NIT = fac.NIT_OFE" +
                                                   " WHERE fo.ID_FACTURADOR = '" + peticion.ID_OFE+"'"+
                                                   " AND fac.NIT_ADQ = '" + peticion.nitAdq + "'" +
                                                    parametrosConsulta.cufeFactura +
                                                    parametrosConsulta.folioFactura +
                                                    parametrosConsulta.rangoFechas +
                                                    parametrosConsulta.paginacion, connection);
                    Console.WriteLine(cmd.Container);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 120;
                    using (SqlDataReader dataResp = cmd.ExecuteReader())
                    {
                        if (dataResp.HasRows)
                        {
                            //Console.WriteLine("Se Inicializa la lectura");
                            while (dataResp.Read())
                            {
                                IDataRecord record = (IDataRecord)dataResp;
                                documento.Add(new Documento
                                {
                                    ID_FAC = record["ID"].ToString(),
                                    TIPO_FACTURA = record["TIPO_FACTURA"].ToString(),
                                    FOLIO = record["FOLIO"].ToString(),
                                    CUFE = record["CUFE"].ToString(),
                                    NIT_ADQ = record["NIT_ADQ"].ToString(),
                                    NIT_OFE = record["NIT_OFE"].ToString(),
                                    RAZON_ADQ = record["RAZON_ADQ"].ToString(),
                                    VALORFACTURA = record["VALORFACTURA"].ToString(),
                                    FORMA_PAGO = record["FORMA_PAGO"].ToString(),
                                    RAZON_OFE = record["RAZON_SOCIAL"].ToString(),
                                    FECHA_REGISTRO = record["FECHA_REGISTRO"].ToString()

                                });
                            }
                            //Console.WriteLine("Se finalizo la lectura");
                        }
                        else
                        {
                            //Console.WriteLine("No se leyeron Registros");
                        }
                    }
                    connection.Close();
                }
                catch (Exception e)
                {
                }

            }

        }

        public static void ConsultaPlantillaFactura(string stringConexion,Descarga descarga, Peticion peticionPdf)
        {
            using (SqlConnection connection = new SqlConnection(stringConexion))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 " +
                                                        "p.NOMBRE "+
                                                        "FROM "+
                                                        "FACTURADOR f " +
                                                        "LEFT JOIN PLANTILLAS_PDF p "+
                                                        "ON p.ID_FACTURADOR = f.ID_FACTURADOR AND p.TIPO_DOCUMENTO = '"+peticionPdf.tipoDocumento+"' "+
                                                        "WHERE f.NIT = '"+peticionPdf.nitOfe+ "'", connection);
                    
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 120;
                    using (SqlDataReader dataResp = cmd.ExecuteReader())
                    {
                        if (dataResp.HasRows)
                        {
                            //Console.WriteLine("Se Inicializa la lectura");
                            while (dataResp.Read())
                            {
                                IDataRecord record = (IDataRecord)dataResp;
                                descarga.plantilla = record["NOMBRE"].ToString();
                                descarga.pdf = true;
                            }
                            //Console.WriteLine("Se finalizo la lectura");
                        }
                        else
                        {
                            descarga.pdf = false;
                            //Console.WriteLine("No se leyeron Registros");
                        }
                    }
                    connection.Close();
                }
                catch (Exception e)
                {
                }

            }

        }

        public static void ConsultaIdDocumento(string stringConexion, RespuestaPdf pdf, Peticion peticionPdf, Descarga descarga)
        {
            using (SqlConnection connection = new SqlConnection(stringConexion))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT " +
                                                       "ID AS ID_DOCUMENTO " +
                                                        "FROM PST_DOC.dbo.FACTURAS " +
                                                        "WHERE " +
                                                        "CUFE = '" + peticionPdf.cufe +"'" , connection);

                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 120;
                    using (SqlDataReader dataResp = cmd.ExecuteReader())
                    {
                        if (dataResp.HasRows)
                        {
                            //Console.WriteLine("Se Inicializa la lectura");
                            while (dataResp.Read())
                            {
                                IDataRecord record = (IDataRecord)dataResp;
                                descarga.documentoid = record["ID_DOCUMENTO"].ToString();
                            }
                            //Console.WriteLine("Se finalizo la lectura");
                        }
                        else
                        {
                            descarga.pdf = false;
                            //Console.WriteLine("No se leyeron Registros");
                        }
                    }
                    connection.Close();
                }
                catch (Exception e)
                {
                }

            }

        }

        public void ConsultaDocumento(string stringConexion, Peticion peticionPdf, Descarga descarga)
        {
            using (SqlConnection connection = new SqlConnection(stringConexion))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 PDF.CADENAPDF " +
                                                       "FROM DOCUMENTOSPDF PDF " +                                                        
                                                        "WHERE CUFE = '" + peticionPdf.cufe + "' "+
                                                        "ORDER BY ID DESC ", connection);

                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 120;
                    using (SqlDataReader dataResp = cmd.ExecuteReader())
                    {
                        if (dataResp.HasRows)
                        {
                            //Console.WriteLine("Se Inicializa la lectura");
                            while (dataResp.Read())
                            {
                                IDataRecord record = (IDataRecord)dataResp;
                                descarga.documentoid = record["CADENAPDF"].ToString();
                                descarga.pdf = true;
                            }
                            //Console.WriteLine("Se finalizo la lectura");
                        }
                        else
                        {
                            descarga.pdf = false;
                            //Console.WriteLine("No se leyeron Registros");
                        }
                    }
                    connection.Close();
                }
                catch (Exception e)
                {
                }

            }

        }

        public static double ContarFacturas(string stringConexion, Peticion peticion, ParametrosConsulta parametrosConsulta)
        {
            double respuesta = 0.0;

            using (SqlConnection connection = new SqlConnection(stringConexion))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT count(1) AS CONTEO " +
                                                   " FROM PST_DOC.dbo.FACTURAS fac" +
                                                   " INNER JOIN FACTURADOR fo" +
                                                   " on fo.NIT = fac.NIT_OFE" +
                                                   " WHERE fo.ID_FACTURADOR = '" + peticion.ID_OFE + "'" +
                                                   " AND fac.NIT_ADQ = '" + peticion.nitAdq + "'" +
                                                    parametrosConsulta.cufeFactura +
                                                    parametrosConsulta.folioFactura +
                                                    parametrosConsulta.rangoFechas, connection);

                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 120;
                    using (SqlDataReader dataResp = cmd.ExecuteReader())
                    {
                        if (dataResp.HasRows)
                        {
                            while (dataResp.Read())
                            {
                                IDataRecord record = (IDataRecord)dataResp;
                                respuesta = double.Parse(record["CONTEO"].ToString());

                            }
                        }
                        else {}
                    }
                    connection.Close();
                }
                catch (Exception e){}
            }
            return respuesta;
        }
        public DataConfig ObtenerDataConfig(string llave)
        {
            //string connections = GetConnectionString_DataConfig();
            using (SqlConnection connection = new SqlConnection(GetConnectionString_DataConfig()))
            {
                using (SqlCommand command = new SqlCommand("sp_ObtenerDataConfig", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Llave", SqlDbType.VarChar, 250)).Value = llave;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // Solo leerá un registro
                        {
                            return new DataConfig
                            {
                                Key = reader["LLAVE"].ToString(),
                                Value = reader["VALOR"].ToString()
                            };
                        }
                    }
                }
            }

            return null; // Si no encuentra el registro, retorna null
        }

        public InfoDocumento ConsultaDocto(string cufe)
        {
            using (SqlConnection connection = new SqlConnection(GetConnectionString_PSTDOC()))
            {
                try
                {
                    using (SqlCommand command = new SqlCommand("USP_ConsultarDoc", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@cufe", SqlDbType.VarChar)).Value = cufe;

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Solo leerá un registro
                            {
                                return new InfoDocumento
                                {
                                    FOLIO = reader["FOLIO"].ToString(),
                                    NITOFE = reader["NITOFE"].ToString(),
                                    TIPODOCTO = Convert.ToInt32(reader["TipoDocto"])
                                };
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    return null;
                }

            }
            return null; // Si no encuentra el registro, retorna null

        }

        public List<string> RecuperaCertificados(string AstrNit)
        {
            var resultado = new List<string>();
            using (SqlConnection con = new SqlConnection(ObtenerConexion().cadena))
            {
                con.Open();

                var strSql = "SELECT TOP 1 C.IDENTIFICADOR AS IDENTIFICADOR_CERT " +
                    "FROM CERTIFICADOS AS C " +
                    "INNER JOIN FACTURADOR AS F ON C.ID_FACTURADOR = F.ID_FACTURADOR " +
                    "WHERE F.NIT = '" + AstrNit + "' AND C.ESTATUS = 1 " +
                    "ORDER BY C.VIGENCIA_FINAL DESC";

                SqlCommand cmd = new SqlCommand(strSql, con);
                cmd.CommandType = CommandType.Text;
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    resultado.Add(reader["IDENTIFICADOR_CERT"].ToString());
                }
                return resultado;
            }
        }
        public int ConsultaCertificado(string AstrIdentificador, string AstrPassEncriptacion, string AstrNit, out byte[] AByteCertificado, out string AstrPassword)
        {
            AByteCertificado = null;
            AstrPassword = "";
            int IntRespuesta = 0;
            using (SqlConnection con = new SqlConnection(ObtenerConexion().cadena))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("ConsultaCertificado", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NIT", AstrNit);
                    cmd.Parameters.AddWithValue("@IDENTIFICADOR", AstrIdentificador);
                    cmd.Parameters.AddWithValue("@ENCRIPTACION", AstrPassEncriptacion);
                    using (SqlDataReader dataResp = cmd.ExecuteReader())
                    {
                        while (dataResp.Read())
                        {
                            IDataRecord record = (IDataRecord)dataResp;
                            IntRespuesta = (int)record["RESULTADO"];
                            if (record["CERTIFICADO"] != DBNull.Value)
                                AByteCertificado = (byte[])record["CERTIFICADO"];
                            if (record["PASSWORD"] != DBNull.Value)
                                AstrPassword = record["PASSWORD"].ToString();
                        }
                    }
                }
            }
            return IntRespuesta;
        }


    }
}
