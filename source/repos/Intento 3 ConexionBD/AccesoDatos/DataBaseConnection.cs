using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AccesoDatos
{
    internal class DataBaseConnection
    {
        private static DataBaseConnection instance = null;

        private SqlConnection connection;

        private string ConnectionString = "Data Source=LILY\\SQLEXPRESS;Initial Catalog=GaleriaFactura;Integrated Security=True;";


        private DataBaseConnection()
        {
            connection = new SqlConnection(ConnectionString);
        }


        //Metodos

        public static DataBaseConnection GetInstance()
        {
            if (instance == null)

            {
                instance = new DataBaseConnection();
            }
            return instance;

        }

        public void OpenConnection()
        {
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();

            }

        }

        public void CloseConnection()
        {

            if (connection.State == ConnectionState.Open)
            {
                connection.Close();

            }

        }

        public DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(command))
                    {

                        da.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar la consulta" + ex.Message);

            }

            finally
            {
                CloseConnection();

            }
            return dt;

        }

        public int ExecuteNonQuery(string query)
        {
            int rowsAffected = 0;

            try
            {
                OpenConnection();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    rowsAffected = command.ExecuteNonQuery();

                }
            }
            catch (Exception ex)

            {
                
                MessageBox.Show("Error al ejecutar la consulta" + ex.Message);
            }

            finally
            {
                CloseConnection();

            }

            return rowsAffected;
        } 
    }
}