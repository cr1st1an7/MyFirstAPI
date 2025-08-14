using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Models
{
    public class Medico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Especialidad { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string? CorreoElectronico { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Telefono { get; set; }

        public ICollection<Cita> Citas { get; set; } = new List<Cita>();

        public string NombreConEspecialidad
        {
            get
            {
                return $"{Nombre} ({Especialidad})";
            }
        }
    }
}