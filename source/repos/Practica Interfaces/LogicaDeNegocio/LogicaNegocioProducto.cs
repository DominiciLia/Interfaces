using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;
using Acesso_a_Datos;

namespace LogicaDeNegocio
{
    public class LogicaNegocioProducto
    {
        AccesoProductos AccesoProductos = new AccesoProductos();
        public List<Producto> Leer()
        {
            return AccesoProductos.GetAll();
        }


        public void Insertar(Producto producto)
        {
            if (producto == null)
            {
                throw new Exception("El producto no puede estar vacío");
            }

            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
            {
                throw new Exception("El nombre del producto es obligatorio");
            }

            if (producto.ClienteID <= 0)
            {
                throw new Exception("Debe seleccionar un cliente válido");
            }

            if (producto.Cantidad < 0)
            {
                throw new Exception("La cantidad no puede ser negativa");
            }

            if (producto.precio <= 0)
            {
                throw new Exception("El precio debe ser mayor que 0");
            }

            AccesoProductos.Save(producto);
        }

        public void Actualizar(Producto producto)
        {
            if (producto.ProductoID <= 0)
            {
                throw new Exception("ID inválido");
            }

            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
            {
                throw new Exception("El nombre del producto es obligatorio");
            }

            if (producto.ClienteID <= 0)
            {
                throw new Exception("Debe seleccionar un cliente válido");
            }

            if (producto.Cantidad < 0)
            {
                throw new Exception("Cantidad inválida");
            }

            if (producto.precio <= 0)
            {
                throw new Exception("Precio inválido");
            }

            AccesoProductos.Update(producto);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
            {
                throw new Exception("ID inválido");
            }

            AccesoProductos.Delete(id);
        }

        // BUSCAR PRODUCTO
        public Producto Buscar(int id)
        {
            if (id <= 0)
            {
                throw new Exception("ID inválido");
            }

            return AccesoProductos.Search(id);
        }
    }
}


