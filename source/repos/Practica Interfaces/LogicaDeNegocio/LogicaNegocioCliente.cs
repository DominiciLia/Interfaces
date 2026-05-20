using Acesso_a_Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDeNegocio
{
    public class LogicaNegocioCliente
    {

        AcessoClientes accesoClientes = new AcessoClientes();

        public List<Cliente> Leer()
        {
            return accesoClientes.GetAll();
        }

        public void Insertar(Cliente cliente)
        {
            if (cliente == null)
            {
                throw new Exception("El cliente no puede estar vacío");
            }

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                throw new Exception("El nombre es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(cliente.Apellido))
            {
                throw new Exception("El apellido es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(cliente.Ciudad))
            {
                throw new Exception("La ciudad es obligatoria");
            }

            accesoClientes.Save(cliente);
        }

        public void Actualizar(Cliente cliente)
        {
            if (cliente.ClienteID <= 0)
            {
                throw new Exception("ID inválido");
            }

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                throw new Exception("El nombre es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(cliente.Apellido))
            {
                throw new Exception("El apellido es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(cliente.Ciudad))
            {
                throw new Exception("La ciudad es obligatoria");
            }

            accesoClientes.Update(cliente);
        }

    
        public void Eliminar(int id)
        {
            if (id <= 0)
            {
                throw new Exception("ID inválido");
            }

            accesoClientes.Delete(id);
        }

       
        public Cliente Buscar(int id)
        {
            if (id <= 0)
            {
                throw new Exception("ID inválido");
            }

            return accesoClientes.Search(id);
        }
    }
}


