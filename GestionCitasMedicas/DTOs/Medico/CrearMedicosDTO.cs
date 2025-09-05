using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Server.DTOs.Medico
{
    public class CrearMedicosDTO
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(100)]
        public string Especialidad { get; set; }

        [Required]
        [StringLength(100)]
        public string? Email { get; set; }

        [Required]
        [StringLength(20)]
        public string Telefono { get; set; }

        //Datos de Usuario
        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string Contraseña { get; set; }
    }
}
