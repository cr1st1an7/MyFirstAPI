using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Models
{
    public class Cita
    {
        public int Id { get; set; }

        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha y hora son obligatorias")]
        public DateTime FechaHora { get; set; }

        public enum EstadoCita
        {
            PROGRAMADA,
            CANCELADA,
            COMPLETADA
        }

        [Required]
        public EstadoCita Estado { get; set; } = EstadoCita.PROGRAMADA;

        
        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        
        public int MedicoId { get; set; }
        public Medico? Medico { get; set; }
    }
}
