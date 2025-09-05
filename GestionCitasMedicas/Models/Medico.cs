using GestionCitasMedicas.Server.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class Medico
    {
        [Key]
        public int Id { get; set; }

        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(100)]
        public string Especialidad { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string Telefono { get; set; }

        public string NombreConEspecialidad => $"{Nombre} ({Especialidad})";

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
        public ICollection<Historial> Historiales { get; set; } = new List<Historial>();
    }
}