using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Server.DTOs.Medico
{
    public class UpdateMedicoDTO
    {
        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Nombre { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string? CorreoElectronico { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Telefono { get; set; }
    }
}
