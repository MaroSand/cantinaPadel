using cantinaPadel.Models;

namespace cantinaPadel.DAL.Repositories
{
    public interface ITurnoDíaRepository
    {
        bool EstaDisponible(int idCancha, DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin);

        // Inserta el turno y sus instancias en una sola operación
        void RegistrarAlquiler(TurnoReservado turno, List<InstanciaTurno> instancias);

        List<InstanciaTurno> ObtenerInstanciasPorFecha(DateTime fecha, int? idCancha = null);

        // Todos los turnos del cliente (cualquier fecha/cancha). Por default solo los activos
        // con incluirCancelados=true trae también los cancelados, para poder ver el historial completo del cliente
        List<InstanciaTurno> ObtenerInstanciasPorCliente(int idCliente, bool incluirCancelados = false);

        InstanciaTurno? ObtenerInstanciaPorId(int idInstancia);

        void CancelarInstancia(int idInstancia, int idEmpleadoCancelo);

        void CancelarTurnoDesdeInstancia(int idInstancia, DateTime fechaDesde, int idEmpleadoCancelo);
    }
}
