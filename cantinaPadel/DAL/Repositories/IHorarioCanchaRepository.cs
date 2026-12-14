using cantinaPadel.Models;

namespace cantinaPadel.DAL.Repositories
{
    public interface IHorarioCanchaRepository
    {
        List<HorarioCancha> ObtenerPorDia(string diaSemana, bool activo = true);
        HorarioCancha? ObtenerPorFranja(string diaSemana, TimeSpan horaInicio, TimeSpan horaFin);
    }
}