using System;
using System.Collections.Generic;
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
            {
                string comandoSQL = "INSERT INTO Nacionalidad (Nacionalidad) VALUES (@Nacionalidad)";

                using (SqlCommand comando = new SqlCommand(comandoSQL, conexion))
                {
                    comando.Parameters.AddWithValue("@Nacionalidad", nacionalidad.Nacionalidad);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public List<NacionalidadBE>ObtenerTodasLasNacionalidades()
        {
            List<NacionalidadBE> listaNacionalidades = new List<NacionalidadBE>();
            string comandoSQL = "SELECT IdNacionalidad, Nacionalidad FROM Nacionalidad";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    conexion.Open();
                    using(SqlDataReader reader = comando.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            NacionalidadBE nacionalidad = new NacionalidadBE();
                            nacionalidad.IdNacionalidad = reader.GetInt32(0);
                            nacionalidad.Nacionalidad=reader.GetString(1);
                            listaNacionalidades.Add(nacionalidad);
                        }
                    }
                }
            }
            return listaNacionalidades;
        }
        public void ModificarNacionalidad(NacionalidadBE nacionalidad)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "UPDATE Nacionalidad SET Nacionalidad = @Nacionalidad WHERE IdNacionalidad = @IdNacionalidad";
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    comando.Parameters.AddWithValue("@Nacionalidad", nacionalidad.Nacionalidad);
                    comando.Parameters.AddWithValue("@IdNacionalidad", nacionalidad.IdNacionalidad);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public void EliminarNacionalidad(int idNacionalidad)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "DELETE FROM Nacionalidad WHERE IdNacionalidad = @IdNacionalidad";
                using (SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    comando.Parameters.AddWithValue("@IdNacionalidad", idNacionalidad);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public Dictionary<string,int>ObtenerCantidadPersonasPorNacionalidad()
        {
            Dictionary<string, int> resultado = new Dictionary<string, int>();
            string comandoSQL = "SELECT N.Nacionalidad, COUNT(P.NroDePersona) AS Cantidad " + 
                                "FROM Nacionalidad N " +
                                "INNER JOIN Persona P ON N.IdNacionalidad = P.IdNacionalidad " +
                                "GROUP BY N.Nacionalidad " +
                                "ORDER BY Cantidad DESC";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    conexion.Open();
                    using(SqlDataReader reader = comando.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            string nacionalidad = reader.GetString(0);
                            int cantidad = reader.GetInt32(1);
                            resultado.Add(nacionalidad, cantidad);
                        }
                    }
                }
            }
            return resultado;
        }

        public string ObtenerNacionalidadConMasPersonas()
        {
            string resultado = "";
            string comandoSQL = "SELECT TOP 1 N.Nacionalidad " +
                                "FROM Nacionalidad N " +
                                "INNER JOIN Persona P ON N.IdNacionalidad = P.IdNacionalidad " +
                                "GROUP BY N.Nacionalidad " +
                                "ORDER BY COUNT(P.NroDePersona) DESC";
            using (SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(comandoSQL, conexion))
                {
                    conexion.Open();
                    object valor = comando.ExecuteScalar();
                    if (valor != null && valor != DBNull.Value)
                    {
                        resultado = valor.ToString();
                    }
                }
            }
            return resultado;

        }
        public string ObtenerNacionalidadConMenosPersonas()
        {
            string resultado = "";
            string comandoSQL = "SELECT TOP 1 N.Nacionalidad " +
                                "FROM Nacionalidad N " +
                                "INNER JOIN Persona P ON N.IdNacionalidad = P.IdNacionalidad " +
                                "GROUP BY N.Nacionalidad " +
                                "ORDER BY COUNT(P.NroDePersona) ASC";
            using (SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(comandoSQL, conexion))
                {
                    conexion.Open();
                    object valor = comando.ExecuteScalar();
                    if (valor != null && valor != DBNull.Value)
                    {
                        resultado = valor.ToString();
                    }
                }
            }
            return resultado;
        }
        public Dictionary<string ,double>ObtenerPromedioEdadPorNacionalidad()
        {
            Dictionary<string, double> resultado = new Dictionary<string, double>();
            string comandoSQL = "SELECT N.Nacionalidad , AVG(CAST(P.Edad AS FLOAT)) AS PromedioEdad " +
                                "FROM Nacionalidad N " +
                                "INNER JOIN Persona P ON N.IdNacionalidad = P.IdNacionalidad " +
                                "GROUP BY N.Nacionalidad";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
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
            }
            return resultado;
        }

    }
}