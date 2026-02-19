using AccesoDatos;
using System;
using System.Data;

namespace LogicaNegocio
{
    public class VentasController
    {
        public DataTable ListarVentas()
        {

            return Ventas.ObtenerVentas();
        }

        public int CrearVenta(int NumeroDeFactura, decimal Precio, decimal Impuesto, decimal PagoTotal, string FirmaDelVendedor, DateTime Fecha)
        {
            Ventas Venta = new Ventas
            {
              NumeroDeFactura = NumeroDeFactura,
              Precio = Precio,
              Impuesto = Impuesto,
              PagoTotal = PagoTotal,
              FirmaDelVendedor = FirmaDelVendedor,
              Fecha = Fecha
            };

            return Venta.Guardar();

        }

        public int ActualizarVenta(int NumeroDeFactura, decimal Precio, decimal Impuesto, decimal PagoTotal, string FirmaDelVendedor, DateTime Fecha)
        {
            Ventas Venta = new Ventas
            {
                NumeroDeFactura = NumeroDeFactura,
                Precio = Precio,
                Impuesto = Impuesto,
                PagoTotal = PagoTotal,
                FirmaDelVendedor = FirmaDelVendedor,
                Fecha = Fecha
            };

            return Venta.Actualizar();

        }

        public  int EliminarVenta(int idNumFactura)
        {

            return Ventas.Eliminar(idNumFactura);

        }



    }
}
