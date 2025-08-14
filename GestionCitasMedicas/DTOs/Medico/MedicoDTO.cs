using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Server.DTOs.Medico
{
    public class MedicoDTO
    {
        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Especialidad { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string? CorreoElectronico { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Telefono { get; set; }
    }
}
