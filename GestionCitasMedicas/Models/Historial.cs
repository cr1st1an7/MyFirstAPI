using GestionCitasMedicas.Models;
using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Server.Models
{
    public class Historial
    {
        [Key]
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [StringLength(500)]
        public string? Diagnostico { get; set; }

        [StringLength(500)]
        public string? Tratamiento { get; set; }

        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }

        public int MedicoId { get; set; }
        public Medico Medico { get; set; }
    }
}