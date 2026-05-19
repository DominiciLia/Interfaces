using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Producto
    {
        public int ProductoID { get; set; }

        public string NombreProducto { get; set; }

        public int ClienteID { get; set; }

        public int  Cantidad {  get; set; }

        public decimal precio { get; set; }

    }
}
