using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionCitasMedicas.Server.DTOs.Medico
{
    public class MedicoListaDTO
    {
        public int Id { get; set; }

        [Required]
        [JsonPropertyName("nombreMedicoConEspecialidad")]
        public string NombreConEspecialidad { get; set; }
    }
}
