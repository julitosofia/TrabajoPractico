using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using TrabajoPracticoBE;

namespace TrabajoPracticoDAL
{
    public class NacionalidadDAL
    {

        public void InsertarNacionalidad(NacionalidadBE nacionalidad)
        {
            using (SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Nacionalidad_Insertar",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@Nacionalidad", nacionalidad.Nacionalidad);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        public List<NacionalidadBE>ObtenerTodasLasNacionalidades()
        {
            var lista = new List<NacionalidadBE>();
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Nacionalidad_ObtenerTodas",conexion))
            {
                comando.CommandType=CommandType.StoredProcedure;
                conexion.Open();
                using(SqlDataReader reader = comando.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        lista.Add(new NacionalidadBE
                        {
                            IdNacionalidad = reader.GetInt32(0),
                            Nacionalidad = reader.GetString(1)
                        });
                    }
                }
            }
            return lista;
        }
        public void ModificarNacionalidad(NacionalidadBE nacionalidad)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Nacionalidad_Modificar",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@IdNacionalidad", nacionalidad.IdNacionalidad);
                comando.Parameters.AddWithValue("@Nacionalidad", nacionalidad.Nacionalidad);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        public void EliminarNacionalidad(int idNacionalidad)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Nacionalidad_Eliminar",conexion))
            {
                comando.CommandType=CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@IdNacionalidad", idNacionalidad);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public Dictionary<string,int>ObtenerCantidadPersonasPorNacionalidad()
        {
            var resultado = new Dictionary<string,int>();
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Nacionalidad_CantidadPersonas",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                using(SqlDataReader reader = comando.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        string nacionalidad = reader.GetString(0);
                        int cantidad = reader.GetInt32(1);
                        resultado.Add(nacionalidad,cantidad);
                    }
                }
            }
            return resultado;
        }

        public string ObtenerNacionalidadConMasPersonas()
        {
            string resultado = "";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Nacionalidad_ConMasPersonas",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                object valor = comando.ExecuteScalar();
                if(valor!=null && valor != DBNull.Value)
                    resultado = valor.ToString();
            }
            return resultado;
        }
        public string ObtenerNacionalidadConMenosPersonas()
        {
            string resultado = "";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Nacionalidad_ConMenosPersonas",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                object valor = comando.ExecuteScalar();
                if(valor!=null && valor != DBNull.Value)
                    resultado = valor.ToString();
            }
            return resultado;
        }
        public Dictionary<string, double> ObtenerPromedioEdadPorNacionalidad()
        {
            var resultado = new Dictionary<string, double>();
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Nacionaldiad_PromedioEdad",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                using(SqlDataReader reader = comando.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        string nacionalidad = reader.GetString(0);
                        double promedio = reader.GetDouble(1);
                        resultado.Add(nacionalidad,promedio);
                    }
                }
            }
            return resultado;

        }
    }
}