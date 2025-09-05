using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Models
{
    public class Cita
    {
        [Key]
        public int Id { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan Hora { get; set; }

        public enum EstadoCita
        {
            PROGRAMADA,
            CANCELADA,
            COMPLETADA
        }

        public EstadoCita Estado { get; set; } = EstadoCita.PROGRAMADA;

        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }

        public int MedicoId { get; set; }
        public Medico Medico { get; set; }
    }
}