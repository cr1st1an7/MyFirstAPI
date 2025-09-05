using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Client.Models.Citas
{
    public class RegistrarCita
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
