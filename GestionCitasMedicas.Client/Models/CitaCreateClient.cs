using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionCitasMedicas.Client.Models
{
    public class CitaCreateClient
    {
        // Datos del paciente
        [Required]
        [JsonPropertyName("nombre")]
        public string NombrePaciente { get; set; }

        [Required]
        [JsonPropertyName("apellido")]
        public string ApellidoPaciente { get; set; }

        [Required]
        [JsonPropertyName("dni")]
        public string DNI { get; set; }

        [JsonPropertyName("correoElectronico")]
        public string? CorreoElectronico { get; set; }

        [Required]
        [JsonPropertyName("telefono")]
        public string Telefono { get; set; }



        // Datos de la cita
        [Required]
        [JsonPropertyName("medicoId")]
        public int MedicoId { get; set; }

        [JsonPropertyName("descripcion")]
        public string? Descripcion { get; set; }

        [Required]
        [JsonPropertyName("fechaHora")]
        public DateTime FechaHora { get; set; }
    }
}
