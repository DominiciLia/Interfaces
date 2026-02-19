using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class propietario
    {
        public int Id_Propietario { get; set; }
        public string NombrePropietario { get; set; }
        public string ApellidoPropietario { get; set; }
        public string CallePropietario { get; set; }
        public string CiudadPropietario { get; set; }
        public string EstadoPropietario { get; set; }
        public string C_P_Propietario { get; set; }
        public string TeléfonoPropietario { get; set; }
        public string CódigoDeÁrea_Propietario { get; set; }
        public string NúmeroPropietario { get; set; }
        public string R_F_C_DelPropietario { get; set; }


        public static DataTable ObtenerPropietario()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = "Select * From propietario";
            return db.ExecuteQuery(query);

        }

        public int Guardar()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $"Insert Into propietario ( Id_Propietario, NombrePropietario, ApellidoPropietario, CallePropietario, CiudadPropietario, EstadoPropietario, C_P_Propietario,TeléfonoPropietario, CódigoDeÁrea_Propietario, NúmeroPropietario, R_F_C_DelPropietario ) VALUES(  {Id_Propietario}, '{NombrePropietario}', '{ApellidoPropietario}', '{CallePropietario}', '{CiudadPropietario}', '{EstadoPropietario}', '{C_P_Propietario}', '{TeléfonoPropietario}', '{CódigoDeÁrea_Propietario}', '{NúmeroPropietario}', '{R_F_C_DelPropietario}')";
            return db.ExecuteNonQuery(query);

        }

        public int Actualizar()
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $"UPDATE propietario SET Id_Propietario ={Id_Propietario}, NombrePropietario={NombrePropietario}, ApellidoPropietario={ApellidoPropietario}, CallePropietario={CallePropietario}, CiudadPropietario={CiudadPropietario}, EstadoPropietario={EstadoPropietario}, C_P_Propietario={C_P_Propietario},TeléfonoPropietario={TeléfonoPropietario}, CódigoDeÁrea_Propietario={CódigoDeÁrea_Propietario}, NúmeroPropietario={NúmeroPropietario}, R_F_C_DelPropietario={R_F_C_DelPropietario}) WHERE Id_Propietario = {Id_Propietario}";
            return db.ExecuteNonQuery(query);

        }

        public static int Eliminar(int Id_Propietario)
        {
            DataBaseConnection db = DataBaseConnection.GetInstance();
            string query = $" DELETE FROM propietario WHERE Id_Propietario = {Id_Propietario}";
            return db.ExecuteNonQuery(query);

        }
    }

}

