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
    public partial class Frmpropietario : Form
    {
        private propietarioController controller;

        
        public Frmpropietario()
        {
            InitializeComponent();
            controller = new propietarioController();
            CargarPropietario();
        }

        private void Frmpropietario_Load(object sender, EventArgs e)
        {

        }
        private void CargarPropietario()
        {
            DataTable dt = controller.ListarPropietarios();
            dataGridView1.DataSource = dt;
        }

       
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow Fila = dataGridView1.Rows[e.RowIndex];

                TxTPropietario.Text = Fila.Cells["Id_Propietario"].Value.ToString();
                TxtNombre.Text = Fila.Cells["NombrePropietario"].Value.ToString();
                TxtApellido.Text = Fila.Cells["ApellidoPropietario"].Value.ToString();
                TxtCalle.Text = Fila.Cells["CallePropietario"].Value.ToString();
                TxtCiudad.Text = Fila.Cells["CiudadPropietario"].Value.ToString();
                TxtEstado.Text = Fila.Cells["EstadoPropietario"].Value.ToString();
                TxtCP.Text = Fila.Cells["C_P_Propietario"].Value.ToString();
                TxtTelefono.Text = Fila.Cells["TeléfonoPropietario"].Value.ToString();
                TxtNumerodeArea.Text = Fila.Cells["CódigoDeÁrea_Propietario"].Value.ToString();
                TxtNumero.Text = Fila.Cells["NúmeroPropietario"].Value.ToString();
                Txt_RFC.Text = Fila.Cells["R_F_C_DelPropietario"].Value.ToString();

            }
        }

        private void Btn_Insertar_Click(object sender, EventArgs e)
        {
            int Id_Propietario = Convert.ToInt32(TxTPropietario.Text);
            string NombrePropietario = TxtNombre.Text;
            string ApellidoPropietario = TxtApellido.Text;
            string CallePropietario = TxtCalle.Text;
            string CiudadPropietario = TxtCiudad.Text;
            string EstadoPropietario = TxtEstado.Text;
            string C_P_Propietario = TxtCP.Text;
            string TeléfonoPropietario = TxtTelefono.Text;
            string CódigoDeÁrea_Propietario = TxtNumerodeArea.Text;
            string NúmeroPropietario = TxtNumero.Text;
            string R_F_C_DelPropietario = Txt_RFC.Text;



            int FilasAfectadas = controller.CrearPropietario(Id_Propietario, NombrePropietario, ApellidoPropietario, CallePropietario, CiudadPropietario, EstadoPropietario, C_P_Propietario, TeléfonoPropietario, CódigoDeÁrea_Propietario, NúmeroPropietario, R_F_C_DelPropietario);

            if (FilasAfectadas > 0)
            {
                MessageBox.Show("Comprador insertado con exito");
                CargarPropietario();
            }
        }

        private void Btn_Nuevo_Click(object sender, EventArgs e)
        {
            TxTPropietario.Text = "";
            TxtNombre.Text = "";
            TxtApellido.Text = "";
            TxtCalle.Text = "";
            TxtCiudad.Text = "";
            TxtEstado.Text = "";
            TxtCP.Text = "";
            TxtTelefono.Text = "";
            TxtNumerodeArea.Text = "";
            TxtNumero.Text = "";
            Txt_RFC.Text = "";

        }

        private void Btn_Terminar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Terminaste de Ingresar Todos Los datos!!");
            Application.Exit();

        }
    }
}
