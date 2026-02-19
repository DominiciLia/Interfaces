using AccesoDatos;
using System.Data;

namespace LogicaNegocio
{
    public class propietarioController
    {
        public DataTable ListarPropietarios()
        {

            return propietario.ObtenerPropietario();
        }

        public int CrearPropietario (int Id_Propietario,string NombrePropietario,string ApellidoPropietario,string CallePropietario,string CiudadPropietario,string EstadoPropietario,string C_P_Propietario,string TeléfonoPropietario,string CódigoDeÁrea_Propietario,string NúmeroPropietario, string R_F_C_DelPropietario)
        {
            propietario Propietario = new propietario
            {
                Id_Propietario= Id_Propietario,
                NombrePropietario = NombrePropietario,
                ApellidoPropietario= ApellidoPropietario,
                CallePropietario = CallePropietario,
                CiudadPropietario = CiudadPropietario,
                EstadoPropietario = EstadoPropietario,
                C_P_Propietario = C_P_Propietario,
                TeléfonoPropietario = TeléfonoPropietario,
                CódigoDeÁrea_Propietario = CódigoDeÁrea_Propietario,
                NúmeroPropietario = NúmeroPropietario,
                R_F_C_DelPropietario = R_F_C_DelPropietario
            };

            return Propietario.Guardar();

        }

        public int ActualizarObra(int Id_Propietario, string NombrePropietario, string ApellidoPropietario, string CallePropietario, string CiudadPropietario, string EstadoPropietario, string C_P_Propietario, string TeléfonoPropietario, string CódigoDeÁrea_Propietario, string NúmeroPropietario, string R_F_C_DelPropietario)
        {
            propietario Propietario = new propietario
            {
                Id_Propietario = Id_Propietario,
                NombrePropietario = NombrePropietario,
                ApellidoPropietario = ApellidoPropietario,
                CallePropietario = CallePropietario,
                CiudadPropietario = CiudadPropietario,
                EstadoPropietario = EstadoPropietario,
                C_P_Propietario = C_P_Propietario,
                TeléfonoPropietario = TeléfonoPropietario,
                CódigoDeÁrea_Propietario = CódigoDeÁrea_Propietario,
                NúmeroPropietario = NúmeroPropietario,
                R_F_C_DelPropietario = R_F_C_DelPropietario
            };


            return Propietario.Actualizar();

        }

        public int EliminarPropietario(int Id_Propietario)
        {

            return propietario.Eliminar(Id_Propietario);

        }




    }

}
