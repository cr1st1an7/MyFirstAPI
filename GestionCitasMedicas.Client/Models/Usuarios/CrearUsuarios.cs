using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Client.Models.Usuarios
{
    public class CrearUsuarios
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string Contraseña { get; set; }

        public string Rol { get; set; } = "Admin"; 
    }
}
