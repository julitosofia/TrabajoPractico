using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using TrabajoPracticoBE;

namespace TrabajoPracticoDAL
{
    public class ProfesionDAL
    {
        public void InsertarProfesion(ProfesionBE profesion)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand("sp_Profesion_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@Profesion", profesion.Profesion);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        public int ObtenerProximoIdProfesion()
        {
            int proximoId = 1;
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Profesion_ProximoId",conexion))
            {
                comando.CommandType=CommandType.StoredProcedure;
                conexion.Open();
                object resultado = comando.ExecuteScalar();
                if(resultado != null && resultado != DBNull.Value)
                    proximoId = Convert.ToInt32(resultado);
            }
            return proximoId;
        }
        public Dictionary<string,int>ObtenerCantidadPersonasPorProfesion()
        {
            var resultado = new Dictionary<string,int>();
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Profesion_CantidadPersonas",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                using(SqlDataReader reader = comando.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        string profesion = reader.GetString(0);
                        int cantidad = reader.GetInt32(1);
                        resultado.Add(profesion, cantidad);
                    }
                }
            }
            return resultado;
        }
        public void ModificarProfesion(ProfesionBE profesion)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Profesion_Modificar",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@IdProfesion", profesion.IdProfesion);
                comando.Parameters.AddWithValue("@Profesion", profesion.Profesion);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        public void EliminarProfesion(int idProfesion)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Profesion_Eliminar",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@IdProfesion", idProfesion);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        public string ObtenerProfesionConMasPersonas()
        {
            string resultado = "";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Profesion_ConMasPersonas",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                object valor = comando.ExecuteScalar();
                if(valor != null && valor != DBNull.Value)
                    resultado = valor.ToString();
            }
            return resultado;
        }
        public string ObtenerProfesionConMenosPersonas()
        {
            string resultado = "";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Profesion_ConMenosPersonas",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                object valor = comando.ExecuteScalar();
                if(valor != null && valor != DBNull.Value)
                    resultado = valor.ToString();
            }
            return resultado;
        }

        public List<ProfesionBE>ObtenerTodasLasProfesiones()
        {
            var lista = new List<ProfesionBE>();
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Profesion_ObtenerTodas",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                using(SqlDataReader reader = comando.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        lista.Add(new ProfesionBE
                        {
                            IdProfesion = reader.GetInt32(0),
                            Profesion = reader.GetString(1)
                        });
                    }
                }
            }
            return lista;
        }

    }
}