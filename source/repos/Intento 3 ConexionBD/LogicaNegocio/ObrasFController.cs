using System.Data;
using AccesoDatos;

namespace LogicaNegocio
{
    public class ObrasFController
    {
        public DataTable ListarObras()
        {

            return ObrasF.ObtenerObras();
        }

        public int CrearObra(int Id_Obra, string TituloObra, string NombreArtista, string ApellidoArtista)
        {
            ObrasF Obra = new ObrasF
            {
                Id_Obra = Id_Obra,
                TituloObra = TituloObra,
                NombreArtista = NombreArtista,
                ApellidoArtista = ApellidoArtista
            };

            return Obra.Guardar();

        }

        public int ActualizarObra(int Id_Obra, string TituloObra, string NombreArtista, string ApellidoArtista)
        {
            ObrasF Obra = new ObrasF
            {
                Id_Obra = Id_Obra,
                TituloObra = TituloObra,
                NombreArtista = NombreArtista,
                ApellidoArtista = ApellidoArtista
            };

            return Obra.Actualizar();

        }

        public int EliminarObra(int Id_Obra)
        {

            return ObrasF.Eliminar(Id_Obra);

        }



    }
}
