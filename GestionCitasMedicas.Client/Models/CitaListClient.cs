using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionCitasMedicas.Client.Models
{
    public class CitaListClient
    {
        [Required]
        [JsonPropertyName("nombre")]
        public string NombrePaciente { get; set; }

        [Required]
        [JsonPropertyName("apellido")]
        public string ApellidoPaciente { get; set; }

        [Required]
        [JsonPropertyName("dni")]
        public string DNI { get; set; }

        [Required]
        [JsonPropertyName("telefono")]
        public string Telefono { get; set; }

        [Required]
        [JsonPropertyName("nombreMedicoConEspecialidad")]
        public string NombreMedicoConEspecialidad { get; set; }

        [Required]
        [JsonPropertyName("fechahora")]
        public DateTime FechaHora { get; set; }
    }
}
