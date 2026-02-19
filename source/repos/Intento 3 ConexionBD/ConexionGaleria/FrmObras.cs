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
    public partial class FrmObras : Form
    {
        private ObrasFController controller;

        public FrmObras()
        {
            InitializeComponent();
            controller = new ObrasFController();
            CargarObras();
        }

        private void CargarObras()
        {
            DataTable dt = controller.ListarObras();
            dataGridView1.DataSource = dt;
        }
        private void FrmObras_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow Fila = dataGridView1.Rows[e.RowIndex];

                Txt_Id.Text = Fila.Cells["Id_Obra"].Value.ToString();
                Txt_Titulo.Text = Fila.Cells["TituloObra"].Value.ToString();
                Txt_Nombre.Text = Fila.Cells["NombreArtista"].Value.ToString();
                Txt_Apellido.Text = Fila.Cells["ApellidoArtista"].Value.ToString();

            }
        }

        private void Btn_Nuevo_Click(object sender, EventArgs e)
        {
            Txt_Id.Text = "";
            Txt_Titulo.Text = "";
            Txt_Nombre.Text = "";
            Txt_Apellido.Text = "";
        }

        private void Btn_Crear_Click(object sender, EventArgs e)
        {

            int Id_Obra = Convert.ToInt32(Txt_Id.Text);
            string TituloObra = Txt_Titulo.Text;
            string NombreArtista = Txt_Nombre.Text;
            string ApellidoArtista = Txt_Apellido.Text;

            int FilasAfectadas = controller.CrearObra(Id_Obra, TituloObra, NombreArtista, ApellidoArtista);

            if (FilasAfectadas > 0)
            {
                MessageBox.Show("Producto insertado con exito");
                CargarObras();
            }
        }
    

        

        private void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Txt_Id.Text);
            int filasAfectadas= controller.EliminarObra(id);

            if (filasAfectadas > 0)
            {
                MessageBox.Show("Producto Eliminado con exito");
                CargarObras();
            }
        }

        private void Btn_SiguienteFrm_Click(object sender, EventArgs e)
        {
            FrmVentas FormVenta = new FrmVentas();
            this.Hide();
            FormVenta.Show();
        }
    }
}
