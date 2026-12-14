using cantinaPadel.Models;

namespace cantinaPadel.DAL.Repositories
{
    public interface ICanchaRepository
    {
        List<Cancha> ObtenerTodas(bool? activa = true);
        Cancha? ObtenerPorId(int idCancha);
        List<Cancha> ObtenerActivas();
        bool ExisteNombre(string nombre, int? idCanchaExcluir = null);
        void Agregar(Cancha cancha);
        void Modificar(Cancha cancha);
        void CambiarEstado(int idCancha, bool nuevoEstado);
    }
}