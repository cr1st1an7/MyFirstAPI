using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Server.DTOs.Cita
{
    public class RegistrarCitaDTO
    {
        public int MedicoId { get; set; }
        public int PacienteId { get; set; }

        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan Hora { get; set; }

        public string? Observaciones { get; set; }
    }
}
