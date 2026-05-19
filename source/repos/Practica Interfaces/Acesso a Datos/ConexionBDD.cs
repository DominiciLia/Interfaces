using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acesso_a_Datos
{
    public class ConexionBDD
    {
        private string CadenaConexion = "Data Source = LILY\\SQLEXPRESS;Initial Catalog = Ventas; Integrated Security = True;";

        public SqlConnection ObtenerConexion()
        {
            SqlConnection Conexion = new SqlConnection(CadenaConexion);
            Conexion.Open();
            return Conexion;
        }
    }
}
