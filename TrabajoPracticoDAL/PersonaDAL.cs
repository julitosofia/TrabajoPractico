using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using TrabajoPracticoBE;

namespace TrabajoPracticoDAL
{
    public class PersonaDAL
    {
        public void InsertarPersona(PersonaBE persona)
        {
            using (SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "INSERT INTO Persona (NroDePersona,Nombre,Apellido,Edad,Sexo,IdNacionalidad,IdProfesion)" +
                                    "VALUES (@NroDePersona, @Nombre , @Apellido , @Edad , @Sexo , @IdNacionalidad , @IdProfesion)";
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    comando.Parameters.AddWithValue("@NroDePersona", persona.NroDePersona);
                    comando.Parameters.AddWithValue("@Nombre", persona.Nombre);
                    comando.Parameters.AddWithValue("@Apellido", persona.Apellido);
                    comando.Parameters.AddWithValue("@Edad", persona.Edad);
                    comando.Parameters.AddWithValue("@Sexo", persona.Sexo);
                    comando.Parameters.AddWithValue("@IdNacionalidad", persona.IdNacionalidad);
                    comando.Parameters.AddWithValue("@IdProfesion", persona.IdProfesion);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        public void ModificarPersona(PersonaBE persona)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "UPDATE Persona SET Nombre = @Nombre, Apellido = @Apellido , " +
                                    "Edad = @Edad, Sexo = @Sexo, IdNacionalidad = @IdNacionalidad, " +
                                    "IdProfesion = @IdProfesion WHERE NroDePersona = @NroDePersona";
                using (SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    comando.Parameters.AddWithValue("@NroDePersona", persona.NroDePersona);
                    comando.Parameters.AddWithValue("@Nombre", persona.Nombre);
                    comando.Parameters.AddWithValue("@Apellido", persona.Apellido);
                    comando.Parameters.AddWithValue("@Edad", persona.Edad);
                    comando.Parameters.AddWithValue("@Sexo", persona.Sexo);
                    comando.Parameters.AddWithValue("@IdNacionalidad",persona.IdNacionalidad);
                    comando.Parameters.AddWithValue("@IdProfesion", persona.IdProfesion);

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void EliminarPersona(int nroDePersona)
        {
            using (SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "DELETE FROM Persona WHERE NroDePersona = @NroDePersona";
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    comando.Parameters.AddWithValue("@NroDePersona", nroDePersona);
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public double ObtenerPromedioEdad()
        {
            double promedio = 0;
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "SELECT AVG(CAST(Edad AS FLOAT)) FROM Persona";
                using(SqlCommand comando = new SqlCommand (comandoSQL,conexion))
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    if(resultado!=DBNull.Value && resultado !=null)
                    {
                        promedio = Convert.ToDouble(resultado);
                    }
                }
            }
            return promedio;
        }
        public Tuple<int,int>ObtenerEdadesMinMax()
        {
            int edadMinima = 0;
            int edadMaxima = 0;

            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                string comandoSQL = "SELECT MIN(Edad), MAX(Edad) FROM Persona";
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    conexion.Open();
                    using(SqlDataReader reader = comando.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            edadMinima=reader.GetInt32(0);
                            edadMaxima=reader.GetInt32(1);
                        }
                    }
                }
            }
            return Tuple.Create(edadMinima,edadMaxima);
        }
        public List<PersonaBE>ObtenerTodasLasPersonas()
        {
            List<PersonaBE> listaPersonas = new List<PersonaBE>();
            string comandoSQL = "SELECT NroDePersona, Nombre,Apellido,Edad,Sexo,IdNacionalidad,IdProfesion FROM Persona";
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            {
                using(SqlCommand comando = new SqlCommand(comandoSQL,conexion))
                {
                    conexion.Open();
                    using(SqlDataReader reader = comando.ExecuteReader())
                    {
                        while(reader.Read())
                        {
                            PersonaBE persona = new PersonaBE();
                            persona.NroDePersona = reader.GetInt32(0);
                            persona.Nombre = reader.GetString(1);
                            persona.Apellido = reader.GetString(2);
                            persona.Edad = reader.GetInt32(3);
                            persona.Sexo = reader.GetString(4);
                            persona.IdNacionalidad = reader.GetInt32(5);
                            persona.IdProfesion = reader.GetInt32(6);
                            listaPersonas.Add(persona);
                        }
                    }
                }
            }
            return listaPersonas;
        }

    }
}