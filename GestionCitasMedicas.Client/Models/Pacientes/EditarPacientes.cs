using System.Text.Json.Serialization;

namespace GestionCitasMedicas.Client.Models.Pacientes
{
    public class EditarPacientes
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }

        // Datos de usuario
        [JsonPropertyName("nombreUsuario")]
        public string NombreUsuario { get; set; }

        [JsonPropertyName("contraseña")]
        public string Contraseña { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }


        // Datos de paciente
        [JsonPropertyName("nombre")]
        public string Nombre { get; set; }

        [JsonPropertyName("apellido")]
        public string Apellido { get; set; }

        [JsonPropertyName("dni")]
        public string DNI { get; set; }

        [JsonPropertyName("telefono")]
        public string Telefono { get; set; }
    }
}
