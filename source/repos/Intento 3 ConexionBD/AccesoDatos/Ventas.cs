using AccesoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public  class Ventas
    {
        public int NumeroDeFactura {  get; set; }
        public decimal Precio { get; set; }
        public decimal Impuesto { get; set; }
        public decimal PagoTotal { get; set; }
        public string FirmaDelVendedor { get; set; }
        public DateTime Fecha { get; set; }

        public static DataTable ObtenerVentas()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = "Select * From Ventas";
            return db.ExecuteQuery(query);

        }

        public int Guardar()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $"Insert Into Ventas (NumeroDeFactura, Precio, Impuesto, PagoTotal, FirmaDelVendedor,Fecha ) VALUES( {NumeroDeFactura},{Precio},{Impuesto},{PagoTotal},'{FirmaDelVendedor}','{Fecha:yyyy-MM-dd}')";
            return db.ExecuteNonQuery(query);

        }

        public int Actualizar()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $"UPDATE Ventas SET NumeroDeFactura ={NumeroDeFactura},Precio ={Precio},Impuesto={Impuesto}, PagoTotal= {PagoTotal}, FirmaDelVendedor = '{FirmaDelVendedor}',Fecha = '{Fecha}') WHERE NumeroDeFactura = {NumeroDeFactura}";
            return db.ExecuteNonQuery(query);

        }

        public static int Eliminar(int idNumFactura)
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $" DELETE FROM  Ventas WHERE NumeroDeFactura = {idNumFactura}";
            return db.ExecuteNonQuery(query);

        }

    }
}








