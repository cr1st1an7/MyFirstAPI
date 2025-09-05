using GestionCitasMedicas.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Server.Models
{
    [Index(nameof(NombreUsuario), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(100)]
        public string Contraseña { get; set; }

        [StringLength(20)]
        public string Rol { get; set; } // "Admin", "Paciente", "Medico"

        public Paciente? Paciente { get; set; }
        public Medico? Medico { get; set; }
    }
}