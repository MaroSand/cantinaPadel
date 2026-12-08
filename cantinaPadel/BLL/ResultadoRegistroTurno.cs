namespace cantinaPadel.BLL
{
    public sealed class ResultadoRegistroTurno
    {
        public bool Registrado { get; }
        public IReadOnlyList<DateTime> FechasDisponibles { get; }
        public IReadOnlyList<DateTime> FechasSolapadas { get; }
        public IReadOnlyList<DateTime> FechasRegistradas { get; }

        internal ResultadoRegistroTurno(
            bool registrado,
            IEnumerable<DateTime> fechasDisponibles,
            IEnumerable<DateTime> fechasSolapadas,
            IEnumerable<DateTime> fechasRegistradas)
        {
            Registrado = registrado;
            FechasDisponibles = fechasDisponibles.Select(fecha => fecha.Date).ToArray();
            FechasSolapadas = fechasSolapadas.Select(fecha => fecha.Date).ToArray();
            FechasRegistradas = fechasRegistradas.Select(fecha => fecha.Date).ToArray();
        }
    }
}
