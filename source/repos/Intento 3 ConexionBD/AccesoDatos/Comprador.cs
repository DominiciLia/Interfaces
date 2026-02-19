using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class Comprador
    {
        public int Id_Comprador { get; set; }
        public string NombreComprador { get; set; }
        public string ApellidoComprador { get; set; }
        public string CalleComprador { get; set; }
        public string CiudadComprador { get; set; }
        public string EstadoComprador { get; set; }
        public string C_P_Comprador { get; set; }
        public string TeléfonoComprador { get; set; }
        public string CódigoDeÁrea_Comprador { get; set; }
        public string NúmeroComprador { get; set; }


        public static DataTable ObtenerComprador()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = "Select * From Comprador";
            return db.ExecuteQuery(query);

        }

        public int Guardar()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $"Insert Into Comprador (Id_Comprador, NombreComprador, ApellidoComprador, CalleComprador, CiudadComprador,EstadoComprador,C_P_Comprador,TeléfonoComprador,CódigoDeÁrea_Comprador,NúmeroComprador ) VALUES( {Id_Comprador},'{NombreComprador}','{ApellidoComprador}','{CalleComprador}','{CiudadComprador}','{EstadoComprador}','{C_P_Comprador}', '{TeléfonoComprador}','{CódigoDeÁrea_Comprador}','{NúmeroComprador}')";
            return db.ExecuteNonQuery(query);

        }

        public int Actualizar()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $"UPDATE Comprador SET Id_Comprador = {Id_Comprador},NombreComprador = '{NombreComprador}', ApellidoComprador ='{ApellidoComprador}', CalleComprador ='{CalleComprador}', CiudadComprador ='{CiudadComprador}',EstadoComprador='{EstadoComprador}',C_P_Comprador='{C_P_Comprador}',TeléfonoComprador = '{TeléfonoComprador}',CódigoDeÁrea_Comprador = '{CódigoDeÁrea_Comprador}',NúmeroComprador ='{NúmeroComprador}') WHERE Id_Comprador = {Id_Comprador}";
            return db.ExecuteNonQuery(query);

        }

        public static int Eliminar(int Id_Comprador)
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $" DELETE FROM  Comprador WHERE Id_Comprador = {Id_Comprador}";
            return db.ExecuteNonQuery(query);

        }
    }
}
