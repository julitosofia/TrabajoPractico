using System;
using System.Collections.Generic;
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
            using (SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSql = "INSERT INTO Profesion (Profesion) VALUES (@Profesion)";

                using (SqlCommand comando = new SqlCommand(comandoSql, conexion))
                {
                    comando.Parameters.AddWithValue("@Profesion", profesion.Profesion);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public int ObtenerProximoIdProfesion()
        {
            int proximoId = 1;
            string comandoSQL = "SELECT ISNULL(MAX(IdProfesion),0) + 1 FROM Profesion";

            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    conexion.Open();
                    proximoId=(int)comando.ExecuteScalar();
                }
            }
            return proximoId;
        }
        public Dictionary<string,int>ObtenerCantidadPersonasPorProfesion()
        {
            Dictionary<string, int> resultado = new Dictionary<string, int>();
            string comandoSQL = "SELECT PR.Profesion, COUNT(P.NroDePersona) AS Cantidad " +
                                "FROM Profesion PR " +
                                "INNER JOIN Persona P ON PR.IdProfesion = P.IdProfesion " +
                                "GROUP BY PR.Profesion " +
                                "ORDER BY Cantidad DESC";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(comandoSQL, conexion))
                {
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
            }
            return resultado;
        }
        public void ModificarProfesion(ProfesionBE profesion)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "UPDATE Profesion SET Profesion = @Profesion WHERE IdProfesion = @IdProfesion";
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    comando.Parameters.AddWithValue("@Profesion", profesion.Profesion);
                    comando.Parameters.AddWithValue("@IdProfesion", profesion.IdProfesion);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public void EliminarProfesion(int idProfesion)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "DELETE FROM Profesion WHERE IdProfesion = @IdProfesion";
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    comando.Parameters.AddWithValue("@IdProfesion", idProfesion);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public string ObtenerProfesionConMasPersonas()
        {
            string resultado = "";
            string comandoSQL = "SELECT TOP 1 PR.Profesion " +
                                "FROM Profesion PR " +
                                "INNER JOIN Persona P ON PR.IdProfesion = P.IdProfesion " +
                                "GROUP BY PR.Profesion " +
                                "ORDER BY COUNT(P.NroDePersona) DESC";
            using (SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    conexion.Open();
                    object valor = comando.ExecuteScalar();
                    if (valor != null && valor !=DBNull.Value)
                    {
                        resultado = valor.ToString();
                    }
                }
            }
            return resultado;
        }
        public string ObtenerProfesionConMenosPersonas()
        {
            string resultado = "";
            string comandoSQL = "SELECT TOP 1 PR.Profesion " + 
                                "FROM Profesion PR " +
                                "INNER JOIN Persona P ON PR.IdProfesion = P.IdProfesion " + 
                                "GROUP BY PR.Profesion " +
                                "ORDER BY COUNT(P.NroDePersona) ASC";
            using (SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    conexion.Open();
                    object valor = comando.ExecuteScalar();
                    if(valor!=null && valor !=DBNull.Value)
                    {
                        resultado = valor.ToString();
                    }
                }
            }
            return resultado;
        }

        public List<ProfesionBE>ObtenerTodasLasProfesiones()
        {
            List<ProfesionBE> listaProfesiones = new List<ProfesionBE>();
            string comandoSQL = "SELECT IdProfesion, Profesion FROM Profesion";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    conexion.Open();
                    using(SqlDataReader reader = comando.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            ProfesionBE profesion = new ProfesionBE();
                            profesion.IdProfesion = reader.GetInt32(0);
                            profesion.Profesion = reader.GetString(1);
                            listaProfesiones.Add(profesion);
                        }
                    }
                }
            }
            return listaProfesiones;
        }

    }
}