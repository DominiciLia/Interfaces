using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Actividad_Form_Login
{
    public partial class Form1 : Form
    {
        int i = 0;
        static string ConexionBD = ("Data Source=LILY\\SQLEXPRESS;Initial Catalog=Datos_Usuario;Integrated Security=True;");
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Crear_Click(object sender, EventArgs e)
        {


            String UsuarioAgregar = "INSERT INTO Login (Usuario,Contraseña) VALUES (@Usu, @Contra)";

            using (SqlConnection Conexion = new SqlConnection(ConexionBD))
            {

                Conexion.Open();

                SqlCommand AgregarDatos = new SqlCommand(UsuarioAgregar, Conexion);

                AgregarDatos.Parameters.AddWithValue("@Usu", Txt_Usuario.Text);
                AgregarDatos.Parameters.AddWithValue("@Contra", Txt_Contraseña.Text);

                AgregarDatos.ExecuteNonQuery();
                Txt_Usuario.Text = "";
                Txt_Contraseña.Text = "";

                MessageBox.Show("Usuario creado exitosamente");


            }
        }

        private void btn_Ojo_Click(object sender, EventArgs e)
        {
            if (Txt_Contraseña.PasswordChar == '*')
            {
                Txt_Contraseña.PasswordChar = '\0';
            }
        }

        private void Btn_OjoCerrrado_Click(object sender, EventArgs e)
        {
            if (Txt_Contraseña.PasswordChar == '\0')
            {
                Txt_Contraseña.PasswordChar = '*';
            }
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            
            using (SqlConnection Conexion = new SqlConnection(ConexionBD))
            {
                Conexion.Open();

                String Confirmar = $"Select * from Login where Usuario = '{Txt_Usuario.Text}'  and Contraseña = '{Txt_Contraseña.Text}'";
                SqlCommand command = new SqlCommand(Confirmar, Conexion);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows == true)
                {
                    FrmBienvenido FrmBienvenido = new FrmBienvenido(Txt_Usuario.Text);
                    this.Hide();
                    FrmBienvenido.Show();

                }

                else 
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                    i++;
                }

            }

            if (i == 3)
            {
                lbl_Cargar.Text = "Espere 30 segundos para volverlo a intentar";
                Timer_barraprogreso.Start();
                Txt_Contraseña.ReadOnly = true;
                Txt_Usuario.ReadOnly = true;
            }
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar.Increment(1);
            if (progressBar.Value == 99)
            {
                MessageBox.Show("Ya puede volver a intentarlo");
                Timer_barraprogreso.Stop();
                Txt_Contraseña.ReadOnly=false;
                Txt_Usuario.ReadOnly=false;
                i = 0;
                progressBar.Value = 0;
                lbl_Cargar.Text = "";
            }
        }

        private void Btn_Cancelar_Click(object sender, EventArgs e)
        {
          
            Application.Exit();
        }
    }
}
