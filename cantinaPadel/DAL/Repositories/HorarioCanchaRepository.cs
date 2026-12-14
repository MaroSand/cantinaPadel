using cantinaPadel.Models;
using Microsoft.EntityFrameworkCore;

namespace cantinaPadel.DAL.Repositories
{
    public class HorarioCanchaRepository : IHorarioCanchaRepository
    {
        public List<HorarioCancha> ObtenerPorDia(string diaSemana, bool activo = true)
        {
            using var ctx = new AppDbContext();
            return ctx.HorariosCancha
                .AsNoTracking()
                .Where(h => h.DiaSemana == diaSemana && h.Activo == activo)
                .OrderBy(h => h.HoraInicio)
                .ToList();
        }

        public HorarioCancha? ObtenerPorFranja(string diaSemana, TimeSpan horaInicio, TimeSpan horaFin)
        {
            using var ctx = new AppDbContext();
            return ctx.HorariosCancha
                .AsNoTracking()
                .FirstOrDefault(h => h.DiaSemana == diaSemana
                                  && h.HoraInicio == horaInicio
                                  && h.HoraFin == horaFin
                                  && h.Activo);
        }
    }
}