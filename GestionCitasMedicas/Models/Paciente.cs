using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string DNI { get; set; }

        public string? CorreoElectronico { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Telefono { get; set; }

        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}
