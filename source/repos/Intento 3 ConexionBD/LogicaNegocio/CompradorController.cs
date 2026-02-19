using AccesoDatos;
using System.Data;

namespace LogicaNegocio
{
    public class CompradorController
    {

        public DataTable ListarCompradores()
        {

            return Comprador.ObtenerComprador();
        }

        public int CrearComprador(int Id_Comprador, string NombreComprador, string ApellidoComprador, string CalleComprador, string CiudadComprador, string EstadoComprador, string C_P_Comprador, string TeléfonoComprador, string CódigoDeÁrea_Comprador, string NúmeroComprador)
        {
            Comprador comprador = new Comprador
            {
                Id_Comprador = Id_Comprador,
                NombreComprador = NombreComprador,
                ApellidoComprador = ApellidoComprador,
                CalleComprador = CalleComprador,
                CiudadComprador = CiudadComprador,
                EstadoComprador = EstadoComprador,
                C_P_Comprador = C_P_Comprador,
                TeléfonoComprador = TeléfonoComprador,
                CódigoDeÁrea_Comprador = EstadoComprador,
                NúmeroComprador = NúmeroComprador
            };

            return comprador.Guardar();

        }

        public int ActualizarComprador(int Id_Comprador, string NombreComprador, string ApellidoComprador, string CalleComprador, string CiudadComprador, string EstadoComprador, string C_P_Comprador, string TeléfonoComprador, string CódigoDeÁrea_Comprador, string NúmeroComprador)
        {
            Comprador comprador = new Comprador
            {
                Id_Comprador = Id_Comprador,
                NombreComprador = NombreComprador,
                ApellidoComprador = ApellidoComprador,
                CalleComprador = CalleComprador,
                CiudadComprador = CiudadComprador,
                EstadoComprador = EstadoComprador,
                C_P_Comprador = C_P_Comprador,
                TeléfonoComprador = TeléfonoComprador,
                CódigoDeÁrea_Comprador = EstadoComprador,
                NúmeroComprador = NúmeroComprador
            };

            return comprador.Actualizar();

        }

        public int EliminarComprador(int Id_Comprador)
        {
            return Comprador.Eliminar(Id_Comprador);

        }

    }
}
