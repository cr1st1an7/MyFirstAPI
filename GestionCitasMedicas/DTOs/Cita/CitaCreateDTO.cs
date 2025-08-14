using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionCitasMedicas.Server.DTOs.Cita
{
    public class CitaCreateDTO
    {
        // Datos del paciente
        [Required]
        [JsonPropertyName("nombre")]
        public string NombrePaciente { get; set; }

        [Required]
        [JsonPropertyName("apellido")]
        public string ApellidoPaciente { get; set; }

        [Required]
        public string DNI { get; set; }

        public string? CorreoElectronico { get; set; }

        [Required]
        public string Telefono { get; set; }



        // Datos de la cita
        [Required]
        public int MedicoId { get; set; }
        public string? Descripcion { get; set; }

        [Required]
        public DateTime FechaHora { get; set; }
    }
}
