using cantinaPadel.Models;
using Microsoft.EntityFrameworkCore;

namespace cantinaPadel.DAL.Repositories
{
    public class TurnoDíaRepository : ITurnoDíaRepository
    {
        public bool EstaDisponible(int idCancha, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            using var ctx = new AppDbContext();
            return !ctx.InstanciasTurno.Any(i =>
                i.IdCancha == idCancha &&
                i.Fecha == fecha.Date &&
                i.Estado == InstanciaTurno.EstadoActiva &&
                i.HorarioCancha.HoraInicio < horaFin &&
                horaInicio < i.HorarioCancha.HoraFin);
        }

        public void RegistrarAlquiler(TurnoReservado turno, List<InstanciaTurno> instancias)
        {
            using var ctx = new AppDbContext();
            using var tx = ctx.Database.BeginTransaction();

            ctx.TurnosReservados.Add(turno);

            foreach (var instancia in instancias)
            {
                instancia.TurnoReservado = turno;
                if (instancia.HorarioCancha != null)
                    ctx.HorariosCancha.Attach(instancia.HorarioCancha);
                ctx.InstanciasTurno.Add(instancia);
            }

            ctx.SaveChanges();
            tx.Commit();
        }

        public List<InstanciaTurno> ObtenerInstanciasPorFecha(DateTime fecha, int? idCancha = null)
        {
            using var ctx = new AppDbContext();

            var query = ctx.InstanciasTurno
                .Include(i => i.HorarioCancha)
                .Include(i => i.Cancha)
                    .ThenInclude(c => c.Producto)
                .Include(i => i.TurnoReservado)
                    .ThenInclude(t => t.Cliente)
                        .ThenInclude(c => c.Persona)
                .Where(i => i.Fecha == fecha.Date
                         && i.Estado == InstanciaTurno.EstadoActiva
                         && i.TurnoReservado.Estado == TurnoReservado.EstadoActivo);

            if (idCancha.HasValue && idCancha.Value > 0)
                query = query.Where(i => i.IdCancha == idCancha.Value);

            return query
                .OrderBy(i => i.Cancha.Nombre)
                .ThenBy(i => i.HorarioCancha.HoraInicio)
                .ToList();
        }

        public List<InstanciaTurno> ObtenerInstanciasPorCliente(int idCliente, bool incluirCancelados = false)
        {
            using var ctx = new AppDbContext();

            var query = ctx.InstanciasTurno
                .Include(i => i.HorarioCancha)
                .Include(i => i.Cancha)
                    .ThenInclude(c => c.Producto)
                .Include(i => i.TurnoReservado)
                    .ThenInclude(t => t.Cliente)
                        .ThenInclude(c => c.Persona)
                .Where(i => i.TurnoReservado.IdCliente == idCliente);

            if (!incluirCancelados)
            {
                query = query.Where(i =>
                    i.Estado == InstanciaTurno.EstadoActiva &&
                    i.TurnoReservado.Estado == TurnoReservado.EstadoActivo);
            }

            return query
                .OrderByDescending(i => i.Fecha)
                    .ThenBy(i => i.HorarioCancha.HoraInicio)
                .ToList();
        }

        public InstanciaTurno? ObtenerInstanciaPorId(int idInstancia)
        {
            using var ctx = new AppDbContext();
            return ctx.InstanciasTurno
                .Include(i => i.HorarioCancha)
                .Include(i => i.Cancha)
                .Include(i => i.TurnoReservado)
                    .ThenInclude(t => t.Cliente)
                        .ThenInclude(c => c.Persona)
                .FirstOrDefault(i => i.IdInstancia == idInstancia);
        }

        public void CancelarInstancia(int idInstancia, int idEmpleadoCancelo)
        {
            using var ctx = new AppDbContext();
            var instancia = ctx.InstanciasTurno
                .Include(i => i.TurnoReservado)
                .FirstOrDefault(i => i.IdInstancia == idInstancia);

            if (instancia == null) return;

            instancia.Estado = InstanciaTurno.EstadoCancelada;
            instancia.FechaHoraCancelacion = DateTime.Now;
            instancia.IdEmpleadoCancelo = idEmpleadoCancelo;

            // "Por dia" tiene una sola instancia. Si se cancela, no se deja la cabecera del turno como "Activo"
            if (instancia.TurnoReservado.Modalidad == TurnoReservado.ModalidadPorDia)
                instancia.TurnoReservado.Estado = TurnoReservado.EstadoCancelado;

            ctx.SaveChanges();
        }

        public void CancelarTurnoDesdeInstancia(int idInstancia, DateTime fechaDesde, int idEmpleadoCancelo)
        {
            using var ctx = new AppDbContext();
            var instancia = ctx.InstanciasTurno
                .Include(i => i.TurnoReservado)
                    .ThenInclude(t => t.Instancias)
                .FirstOrDefault(i => i.IdInstancia == idInstancia);

            if (instancia == null) return;

            var fechaHoraCancelacion = DateTime.Now;
            if (instancia.TurnoReservado.Modalidad == TurnoReservado.ModalidadPorDia)
            {
                instancia.Estado = InstanciaTurno.EstadoCancelada;
                instancia.FechaHoraCancelacion = fechaHoraCancelacion;
                instancia.IdEmpleadoCancelo = idEmpleadoCancelo;
                instancia.TurnoReservado.Estado = TurnoReservado.EstadoCancelado;
            }
            else
            {
                foreach (var futura in instancia.TurnoReservado.Instancias.Where(i =>
                    i.Fecha >= fechaDesde.Date &&
                    i.Estado == InstanciaTurno.EstadoActiva))
                {
                    futura.Estado = InstanciaTurno.EstadoCancelada;
                    futura.FechaHoraCancelacion = fechaHoraCancelacion;
                    futura.IdEmpleadoCancelo = idEmpleadoCancelo;
                }

                instancia.TurnoReservado.Estado = instancia.TurnoReservado.Instancias.Any(i =>
                    i.Estado == InstanciaTurno.EstadoActiva)
                    ? TurnoReservado.EstadoActivo
                    : TurnoReservado.EstadoCancelado;
            }

            ctx.SaveChanges();
        }
    }
}
