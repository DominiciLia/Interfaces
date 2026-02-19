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
    public partial class FrmComprador : Form
    {

        private CompradorController controller;

        public FrmComprador()
        {
            InitializeComponent();
            controller = new CompradorController();
            CargarCompradores();
        }

        private void CargarCompradores()
        {
            DataTable dt = controller.ListarCompradores();
            dataGridView1.DataSource = dt;
        }

        private void FrmComprador_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btn_Seguir_Click(object sender, EventArgs e)
        {
            Frmpropietario FormPropietario = new Frmpropietario();
            this.Hide();
            FormPropietario.Show();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Fila = dataGridView1.Rows[e.RowIndex];

                TxtIDComprador.Text = Fila.Cells["Id_Comprador"].Value.ToString();
                TxtNombre.Text = Fila.Cells["NombreComprador"].Value.ToString();
                TxtApellido.Text = Fila.Cells["ApellidoComprador"].Value.ToString();
                TxtCalle.Text = Fila.Cells["CalleComprador"].Value.ToString();
                TxtCiudad.Text = Fila.Cells["CiudadComprador"].Value.ToString();
                TxtEstado.Text = Fila.Cells["EstadoComprador"].Value.ToString();
                TxtCP.Text = Fila.Cells["C_P_Comprador"].Value.ToString();
                TxtTelefono.Text = Fila.Cells["TeléfonoComprador"].Value.ToString();
                TxtNumerodeArea.Text = Fila.Cells["CódigoDeÁrea_Comprador"].Value.ToString();
                TxtNumero.Text = Fila.Cells["NúmeroComprador"].Value.ToString();
            }
        }

        private void Btn_Nuevo_Click(object sender, EventArgs e)
        {
            TxtIDComprador.Text = "";
            TxtNombre.Text = "";
            TxtApellido.Text = "";
            TxtCalle.Text = "";
            TxtCiudad.Text = "";
            TxtEstado.Text = "";
            TxtCP.Text = "";
            TxtTelefono.Text = "";
            TxtNumerodeArea.Text = "";
            TxtNumero.Text = "";

            
        }

        private void Btn_Insertar_Click(object sender, EventArgs e)
        {
            int Id_Comprador = Convert.ToInt32(TxtIDComprador.Text);
            string NombreComprador = TxtNombre.Text;
            string ApellidoComprador = TxtApellido.Text;
            string CalleComprador = TxtCalle.Text;
            string CiudadComprador = TxtCiudad.Text;
            string EstadoComprador = TxtEstado.Text;
            string C_P_Comprador = TxtCP.Text;
            string TeléfonoComprador = TxtTelefono.Text;
            string CódigoDeÁrea_Comprador = TxtNumerodeArea.Text;
            string NúmeroComprador = TxtNumero.Text;



            int FilasAfectadas = controller.CrearComprador(Id_Comprador, NombreComprador, ApellidoComprador, CalleComprador, CiudadComprador, EstadoComprador, C_P_Comprador, TeléfonoComprador, CódigoDeÁrea_Comprador, NúmeroComprador);

            if (FilasAfectadas > 0)
            {
                MessageBox.Show("Comprador insertado con exito");
                CargarCompradores();
            }
        }

        private void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(TxtIDComprador.Text);
            int filasAfectadas = controller.EliminarComprador(id);

            if (filasAfectadas > 0)
            {
                MessageBox.Show("Comprador Eliminado con exito");
                CargarCompradores();
            }
        }
    }
}
