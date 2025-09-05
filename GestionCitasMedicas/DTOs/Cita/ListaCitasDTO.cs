using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Server.DTOs.Cita
{
    public class ListaCitasDTO
    {
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }

        public string Medico { get; set; }
        public string Estado { get; set; }
    }
}
