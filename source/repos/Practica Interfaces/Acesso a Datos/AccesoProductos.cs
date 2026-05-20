using Dapper;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acesso_a_Datos
{
    public class AccesoProductos : IRepository<Producto>
    {
        ConexionBDD conexionBDD = new ConexionBDD();


        public void Delete(int id)
        {
            using (var connection = conexionBDD.ObtenerConexion())
            {
                string sql = "DELETE FROM Producto WHERE ProductoID = @Id";

                connection.Execute(sql, new { Id = id });
            }
        }

        public List<Producto> GetAll()
        {
            List<Producto> lista = new List<Producto>();

            using (var connection = conexionBDD.ObtenerConexion())
            {
                string sql = "SELECT * FROM  Producto";
                return connection.Query<Producto>(sql).ToList();
            }

        }

        public void Save(Producto producto)
        {
            using (var connection = conexionBDD.ObtenerConexion())
            {
                var sql = "INSERT INTO Producto  (NombreProducto, ClienteID, Cantidad, Precio) VALUES (@NombreProducto, @ClienteID, @Cantidad, @Precio)";
                var filasAfectadas = connection.Execute(sql, producto);
            }
        }


        public Producto Search(int id)
        {

            using (var connection = conexionBDD.ObtenerConexion())
            {
                string query = "SELECT * FROM Producto WHERE ProductoID = @Id";

                return connection.QueryFirstOrDefault<Producto>(query, new { Id = id });
            }

        }
        
        public void Update(Producto producto)
        {

            using (var connection = conexionBDD.ObtenerConexion())
            {
                string query = @" UPDATE Producto
                 SET NombreProducto = @NombreProducto,
                 ClienteID = @ClienteID,
                 Cantidad = @Cantidad,
                 Precio= @Precio
                 WHERE ProductoID = @ProductoID";

                connection.Execute(query,producto);

            }
        }
    }
}
