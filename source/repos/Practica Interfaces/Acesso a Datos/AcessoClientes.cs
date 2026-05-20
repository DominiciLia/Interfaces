using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;
using System.Data.SqlClient;
using Dapper;

namespace Acesso_a_Datos
{
    public class AcessoClientes : IRepository<Cliente>
    {
        ConexionBDD conexionBDD = new ConexionBDD();

        public void Delete(int id)
        {
            using (var connection = conexionBDD.ObtenerConexion())
            {
                string eliminarProductos =
                    "DELETE FROM Producto WHERE ClienteID = @Id";

                connection.Execute(eliminarProductos, new { Id = id });

                string eliminarCliente =
                    "DELETE FROM Cliente WHERE ClienteID = @Id";

                connection.Execute(eliminarCliente, new { Id = id });
            }
        }

        public List<Cliente> GetAll()
        {
            List<Cliente> lista = new List<Cliente>();

            using (var connection = conexionBDD.ObtenerConexion())
            {
                string sql = "SELECT * FROM  Cliente";
                return connection.Query<Cliente>(sql).ToList();
            }

        }

        public void Save(Cliente Cliente)
        {
            using (var connection = conexionBDD.ObtenerConexion())
            {
                var sql = "INSERT INTO Cliente (Nombre, Apellido, Ciudad) VALUES (@Nombre, @Apellido, @Ciudad)";
                var filasAfectadas = connection.Execute(sql, Cliente);
            }
        }

                
        public Cliente Search(int id)
        {

            using (var connection = conexionBDD.ObtenerConexion())
            {
                string query = "SELECT * FROM Cliente WHERE @ClienteID = @ClienteID";

                return connection.QueryFirstOrDefault<Cliente>(query, new { Id = id });
            }


            }

        public void Update(Cliente cliente)
        {

            using (var connection = conexionBDD.ObtenerConexion())
            {
                string query = @" UPDATE cliente
                 SET Nombre = @Nombre,
                 Apellido = @Apellido,
                 Ciudad = @Ciudad
                 WHERE ClienteID = @ClienteID";

                connection.Execute(query, cliente);

            }
        }
    }
}
