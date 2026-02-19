using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlTypes;
using System.Runtime.Remoting.Messaging;

namespace AccesoDatos
{
    public class ObrasF
    {
        public int Id_Obra { get; set; }
        public string TituloObra { get; set; }
        public string NombreArtista { get; set; }
        public string ApellidoArtista { get; set; }


        public static DataTable ObtenerObras()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = "Select * From ObrasF";
            return db.ExecuteQuery(query);

        }

        public int Guardar()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $"Insert Into  ObrasF (Id_Obra, TituloObra, NombreArtista, ApellidoArtista ) VALUES( {Id_Obra},'{TituloObra}','{NombreArtista}', '{ApellidoArtista}') ";
            return db.ExecuteNonQuery(query);

        }

        public int Actualizar()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $"UPDATE ObrasF SET Id_Obra ={Id_Obra},TituloObra ='{TituloObra}',NombreArtista='{NombreArtista}', ApellidoArtista= '{ApellidoArtista}' WHERE Id_Obra = {Id_Obra}";
            return db.ExecuteNonQuery(query);

        }

        public static int Eliminar(int Id_Obra)
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $" DELETE FROM  ObrasF WHERE Id_Obra = {Id_Obra}";
            return db.ExecuteNonQuery(query);

        }

    }
}


