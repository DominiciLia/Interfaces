namespace Insertar_datos_ejercicio_parte_7
{

    using System.Data.SqlClient;
    using System.Data;

    public partial class Form1 : Form
    {
        SqlConnection conexion = new SqlConnection("Data Source=LILY\\SQLEXPRESS;Initial Catalog=Fase7_Ejercicios;Integrated Security=True;");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void Btn_guardar_Click(object sender, EventArgs e)
        {
            conexion.Open();

            string Nombre = Txb_Nombre.Text;
            int Edad = Convert.ToInt32(Txt_Edad.Text);

            string cadena = "Insert into Clientes(Nombre,Edad) Values('" + Nombre + "', " + Edad + ")";

            SqlCommand commandInsert = new SqlCommand(cadena, conexion);

            commandInsert.ExecuteNonQuery();
            Lbl_Mensaje.Text = "Los datos se guardaron correctamente.";
            conexion.Close();

        }



        private void btn_Mostrar_Click(object sender, EventArgs e)
        {
            Listbox_Mostrar.Items.Clear();
            try {
                SqlCommand command = new SqlCommand("Select * from Clientes", conexion);
                conexion.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        string dato = $"Nombre: {reader["Nombre"]}, Edad: {reader["Edad"].ToString()}";
                        //MessageBox.Show(reader["Edad"].ToString());
                        this.Listbox_Mostrar.Items.Add(dato);
                    }
                }
                conexion.Close();
            }
            catch(Exception ex) { 
                MessageBox.Show(ex.Message);
            }

            
        }

        private void Btn_Mostrar2_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conexion = new SqlConnection("Data Source=LILY\\SQLEXPRESS;Initial Catalog=Fase7_Ejercicios;Integrated Security=True;");
                DataTable dato = new DataTable();
                SqlDataAdapter Dt = new SqlDataAdapter("select * from clientes", conexion);
                Dt.Fill(dato);
                dgvDatos.DataSource = dato;
                //List_Mostrar2.Items.Clear();
                //foreach (DataRow dr in dato.Rows)
                //{
                //    string view = $"Nombre: { ["Nombre"]}, Edad: { ["Edad"]}.ToString()}");
                //    List_Mostrar2.Items.Add(view);
                    
                    
                //}
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }





        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        
    }
}
