using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cantinaPadel.Models
{
    [Table("horarios_cancha")]
    public class HorarioCancha
    {
        [Key]
        [Column("id_horario")]
        public int IdHorario { get; set; }

        [Column("dia_semana")]
        [Required]
        public string DiaSemana { get; set; } = string.Empty;

        [Column("hora_inicio")]
        public TimeSpan HoraInicio { get; set; }

        [Column("hora_fin")]
        public TimeSpan HoraFin { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        public static readonly string[] DiasValidos =
        {
            "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo"
        };

        // Si HoraFin <= HoraInicio, el horario "cruza la medianoche": arranca un día y termina de madrugada del día siguiente, pero sigue
        // perteneciendo al DiaSemana elegido (ej: lunes de 8 a 2 sigue siendo el turno del lunes)
        public bool CruzaMedianoche => HoraFin <= HoraInicio;

        // HoraFin "estirada" +24hs cuando cruza medianoche, solo para comparar rangos. No se persiste así en la bd pq queda el valor de reloj real (02:00)
        public TimeSpan HoraFinNormalizada => CruzaMedianoche ? HoraFin.Add(TimeSpan.FromHours(24)) : HoraFin;

    }
}