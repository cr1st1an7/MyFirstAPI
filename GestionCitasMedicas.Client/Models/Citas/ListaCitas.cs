using System.ComponentModel.DataAnnotations;

namespace GestionCitasMedicas.Client.Models.Citas
{
    public class ListaCitas
    {
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public string Medico { get; set; }
        public string Estado { get; set; }
    }
}
