using System;
using System.Data;
using System.Data.OleDb;

namespace DataBaseConnection
{
    internal class DataBaseConnection
    {
        private static DataBaseConnection instance = null;

        private OleDbConnection connection;

        private string ConnectionString = "Data Source=LILY\\SQLEXPRESS;Initial Catalog=GaleriaFactura;Integrated Security=True;";


        private DataBaseConnection()
        {
            connection = new OleDbConnection(ConnectionString);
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
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    using (OleDbDataAdapter da = new OleDbDataAdapter(command))
                    {

                        da.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al ejecutar la consulta" + ex.Message);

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
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    rowsAffected = command.ExecuteNonQuery();

                }
            }
            catch (Exception ex)

            {
                Console.WriteLine("Error al ejecutar la consulta" + ex.Message);
            }

            finally
            {
                CloseConnection();

            }

            return rowsAffected;
        } 
    }
}