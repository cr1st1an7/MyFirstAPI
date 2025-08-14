using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionCitasMedicas.Server.DTOs.Cita
{
    public class CitaListaDTO
    {
        [Required]
        [JsonPropertyName("nombre")]
        public string NombrePaciente { get; set; }
        [Required]
        [JsonPropertyName("apellido")]
        public string ApellidoPaciente { get; set; }
        [Required]
        public string DNI { get; set; }
        [Required]
        public string Telefono { get; set; }
        [Required]
        public string NombreMedicoConEspecialidad { get; set; }
        [Required]
        public DateTime FechaHora { get; set; }

    }
}
