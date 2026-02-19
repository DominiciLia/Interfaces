using LogicaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexionGaleria
{
    public partial class FrmVentas : Form
    {
        private VentasController controller;
        public FrmVentas()
        {
            InitializeComponent();
            controller = new VentasController();
            cargarventas();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void FrmVentas_Load(object sender, EventArgs e)
        {

        }

        private void cargarventas()
        {
            DataTable dt = controller.ListarVentas();
            dataGridView1.DataSource = dt;

        }


        private void LblImpuesto_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Fila = dataGridView1.Rows[e.RowIndex];

                TxtNumeroFactura.Text = Fila.Cells["NumeroDeFactura"].Value.ToString();
                TxtPrecio.Text = Fila.Cells["Precio"].Value.ToString();
                TxtImpuesto.Text = Fila.Cells["Impuesto"].Value.ToString();
                TxtPagoTotal.Text = Fila.Cells["PagoTotal"].Value.ToString();
                TxtFirmaDelVendedor.Text = Fila.Cells["FirmaDelVendedor"].Value.ToString();
                TxtFecha.Text = Fila.Cells["Fecha"].Value.ToString();
            }
        }

        private void Btn_Nuevo_Click(object sender, EventArgs e)
        {
            TxtNumeroFactura.Text = "";
            TxtPrecio.Text = "";
            TxtImpuesto.Text = "";
            TxtPagoTotal.Text = "";
            TxtFirmaDelVendedor.Text = "";
            TxtFecha.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int NumeroDeFactura = Convert.ToInt32(TxtNumeroFactura.Text);
            decimal Precio = Convert.ToDecimal(TxtPrecio.Text);
            decimal Impuesto = Convert.ToDecimal(TxtImpuesto.Text);
            decimal PagoTotal = Convert.ToDecimal(TxtPagoTotal.Text);
            string FirmaDelVendedor = TxtFirmaDelVendedor.Text;
            //DateTime Fecha = DateTime.Parse(TxtFecha.Text);


            int FilasAfectadas = controller.CrearVenta(NumeroDeFactura, Precio, Impuesto, PagoTotal, FirmaDelVendedor, DtpFecha.Value);

            if (FilasAfectadas > 0)
            {
                MessageBox.Show("Producto insertado con exito");
                cargarventas();
            }


        }

        private void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(TxtNumeroFactura.Text);
            int filasAfectadas = controller.EliminarVenta(id);

            if (filasAfectadas > 0)
            {
                MessageBox.Show("Producto Eliminado con exito");
                cargarventas();
            }
        }

        private void Btn_Seguir_Click(object sender, EventArgs e)
        {
            FrmComprador FormComprador = new FrmComprador();
            this.Hide();
            FormComprador.Show();
        }
    }
}


          
            
       
    

