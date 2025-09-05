using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Server.DTOs.UsuariosAdmin
{
    public class CrearUsuariosDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        public string Rol { get; set; } = "Admin"; // por defecto Admin



        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string Contraseña { get; set; }
    }
}
