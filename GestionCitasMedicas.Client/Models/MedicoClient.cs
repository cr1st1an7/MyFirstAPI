using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionCitasMedicas.Client.Models
{
    public class MedicoClient
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [JsonPropertyName("nombreMedicoConEspecialidad")]
        public string NombreConEspecialidad { get; set; }
    }
}
