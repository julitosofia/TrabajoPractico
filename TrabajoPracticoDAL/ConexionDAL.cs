using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace TrabajoPracticoDAL
{
    public class ConexionDAL
    {
        private static string cadenaConexion = "Data Source=BILARDO;Initial Catalog=TrabajoPractico;Integrated Security=True;";

        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            return conexion;
        }
    }
}