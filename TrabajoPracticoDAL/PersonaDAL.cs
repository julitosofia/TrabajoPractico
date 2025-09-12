using System;
using System.Collections.Generic;
using System.Data;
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
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Persona_Insertar",conexion))
            {
                comando.CommandType=CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@NroDePersona", persona.NroDePersona);
                comando.Parameters.AddWithValue("@Nombre", persona.Nombre);
                comando.Parameters.AddWithValue("@Apellido", persona.Apellido);
                comando.Parameters.AddWithValue("@Edad", persona.Edad);
                comando.Parameters.AddWithValue("@Sexo",persona.Sexo);
                comando.Parameters.AddWithValue("@IdNacionalidad", persona.IdNacionalidad);
                comando.Parameters.AddWithValue("@IdProfesion", persona.IdProfesion);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        public void ModificarPersona(PersonaBE persona)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Persona_Modificar",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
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

        public void EliminarPersona(int nroDePersona)
        {
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Persona_Eliminar",conexion))
            {
                comando.CommandType=CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@NroDePersona", nroDePersona);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public double ObtenerPromedioEdad()
        {
            double promedio = 0;
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Persona_PromedioEdad",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                object resultado = comando.ExecuteScalar();
                if(resultado !=null && resultado != DBNull.Value)
                    promedio = Convert.ToDouble(resultado);
            }
            return promedio;
        }
        public Tuple<int,int>ObtenerEdadesMinMax()
        {
            int edadMinima = 0;
            int edadMaxima = 0;
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Persona_EdadesMinMax",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                using(SqlDataReader reader = comando.ExecuteReader())
                {
                    if(reader.Read())
                    {
                        edadMinima = reader.GetInt32(0);
                        edadMaxima= reader.GetInt32(1);
                    }
                }
            }
            return Tuple.Create(edadMinima, edadMaxima);
        }
        public List<PersonaBE>ObtenerTodasLasPersonas()
        {
            var lista = new List<PersonaBE>();
            using(SqlConnection conexion = ConexionDAL.ObtenerConexion())
            using(SqlCommand comando = new SqlCommand("sp_Persona_ObtenerTodas",conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                using(SqlDataReader reader = comando.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        lista.Add(new PersonaBE
                        {
                            NroDePersona = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Apellido = reader.GetString(2),
                            Edad = reader.GetInt32(3),
                            Sexo = reader.GetString(4),
                            IdNacionalidad = new NacionalidadBE { IdNacionalidad=reader.GetInt32(5)},
                            IdProfesion = new ProfesionBE { IdProfesion=reader.GetInt32(6)}
                        });
                    }
                }
            }
            return lista;
        }

    }
}