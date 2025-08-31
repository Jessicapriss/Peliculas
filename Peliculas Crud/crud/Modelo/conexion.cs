using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Modelo
{
    public class conexion
    {
        private static string servidor = "LAB03-DS-EQ22\\SQLEXPRESS";
        private static string basedeDatos = "Peliculas";
    

    public static SqlConnection Conectar()
        {
            string cadena =
                $"Data Source={servidor}; Initial Catalog={basedeDatos}; Integrated Security= true;";

            SqlConnection con = new SqlConnection(cadena);

            con.Open();
            return con;
        }

    
    }
}
